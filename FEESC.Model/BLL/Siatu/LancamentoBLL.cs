using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Framework;
using NHibernate;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.ERP;
using FEESC.Model.CDL;
using FEESC.Framework.List;
using NHibernate.Criterion;
using System.Data;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.Visa;
using System.Drawing;
using NHibernate.Criterion;
using System.Linq;


namespace FEESC.Model.BLL.Siatu
{
    public class LancamentoBLL : GenericBLL<LancamentoCDL>
    {
        public bool VerificaSeTemLancamentoEmAbertoPorIdProcesso(int idProcesso)
        {
            var sql = @"select count(*)
                          from siatublu.lancamento
                         where id_processo = " + idProcesso + @"
                           and id_lancamento_situacao_motivo = 1
                           and id_lancamento_situacao = 1";

            var result = Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));

            return result > 0;
        }

        public LancamentoCDL RetornaLancamentoPorIdCarne(int idCarne)
        {
            var sql = @"select *
                          from siatublu.vi_lancamento
                         where id_lancamento in (select id_lancamento
                                                   from siatublu.carne_lancamento
                                                  where id_carne = " + idCarne + @")
                         order by 1 desc";

            var result = ExecutaSqlQuery(sql);

            if (result != null && result.Count > 0)
                return result[0];

            return null;
        }

        public double GetValorJuroAtualizadoUfir(DateTime pDataJurosAte, DateTime pDataJurosApartir, double pValor)
        {
            string sql = string.Concat(" SELECT ROUND(siatublu.pk_juros_e_multa.getJuros('", pDataJurosAte.ToString("dd/MM/yyyy"), "', '", pDataJurosApartir.ToString("dd/MM/yyyy"), "', ", pValor.ToString().Replace(',', '.'), "),6)JUROS FROM DUAL");
            return Convert.ToDouble(CurrentSession.CreateSQLQuery(sql).UniqueResult());
        }

        public double GetValorJuroAtualizados(DateTime pDataJurosAte, DateTime pDataJurosApartir, double pValor)
        {
            string sql = string.Concat(" SELECT ROUND(siatublu.pk_juros_e_multa.getJuros('", pDataJurosAte.ToString("dd/MM/yyyy"), "', '", pDataJurosApartir.ToString("dd/MM/yyyy"), "', ", pValor.ToString().Replace(',', '.'), "),2)JUROS FROM DUAL");
            return Convert.ToDouble(CurrentSession.CreateSQLQuery(sql).UniqueResult());
        }

        public double GetValorMultaAtualizados(int pIdTributo, DateTime pDataJurosAte, DateTime pDataJurosApartir, double pValor)
        {
            string sql = string.Concat(" SELECT ROUND(siatublu.pk_juros_e_multa.GetMultaAtraso(", pIdTributo.ToString(), ", '", pDataJurosAte.ToString("dd/MM/yyyy"), "', '", pDataJurosApartir.ToString("dd/MM/yyyy"), "', ", pValor.ToString().Replace(',', '.'), "),2) MULTA FROM DUAL");
            return Convert.ToDouble(CurrentSession.CreateSQLQuery(sql).UniqueResult());
        }

        public int RetornaIdUltimoLancamentoDeAlvaraPago(int idPessoa)
        {
            var sql = @"select *
                          from (select id_lancamento
                                  from siatublu.vi_lancamento
                                 where id_pessoa = {0}
                                   and id_tributo = 3
                                   and id_origem_lancamento = 1
                                   and id_lancamento_situacao_motivo = 2
                                 order by 1 desc)
                         where rownum = 1";

            var list = ExecutaSqlQueryAsHashtable(String.Format(sql, idPessoa));

            if (list != null && list.Count > 0)
                return Convert.ToInt32(list[0]["ID_LANCAMENTO"]);

            return 0;
        }

        public bool VerificaSeLancamentoDeAlvaraJaExiste(int idPessoa, int exercicio)
        {
            var sql = @"SELECT count(*)
                          FROM siatublu.LANCAMENTO l
                         WHERE l.exercicio = " + exercicio + @"
                           AND l.id_pessoa = " + idPessoa + @"
                           AND l.id_tributo = 3
                           AND ((l.id_lancamento_situacao = 1) OR
                               (L.ID_LANCAMENTO_SITUACAO = 2 AND
                               (L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (2, 19, 20, 25, 102) OR
                               L.ID_LANCAMENTO_SITUACAO_MOTIVO IS NULL)))
                           AND l.id_origem_lancamento = 1";

            var count = Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));

            return count > 0;
        }

        public List<LancamentoCDL> RetornaLancamentosDeAlvaraEmAbertoPorIdPessoa(int idPessoa, bool emDividaAtiva)
        {
            var tributos = emDividaAtiva ? " in (3,4) " : " = 3 ";

            var sql =string.Format(@"select *
                          from siatublu.vi_lancamento
                         where id_tributo {0}
                           and nvl(id_origem_lancamento, 1) = 1
                           and id_lancamento_situacao_motivo = 1
                           and id_pessoa = {1}", tributos, idPessoa );

            return (List<LancamentoCDL>)ExecutaSqlQuery(sql);
        }

        public IList<LancamentoCDL> RetornaLancamentoPendentePorIdPessoa(int idPessoa)
        {
            var sql = @"SELECT *
                          FROM (SELECT l.*,
                                       l.id_pessoa id_pessoa_pj_contrib,
                                       TO_NUMBER(NULL) AS numero_cadastro
                                  FROM siatublu.lancamento l
                                 WHERE l.id_pessoa = {0}
                                UNION
                                SELECT l.*,
                                       i.id_pessoa_propriet_fato id_pessoa_pj_contrib,
                                       i.numero_cadastro
                                  FROM siatublu.lancamento l, siatublu.imovel i
                                 WHERE l.id_imovel = i.id_imovel
                                   AND i.id_pessoa_propriet_fato = {0}
                                UNION
                                SELECT l.*,
                                       i.id_pessoa_propriet_direito id_pessoa_pj_contrib,
                                       i.numero_cadastro
                                  FROM siatublu.lancamento l, siatublu.imovel i
                                 WHERE l.id_imovel = i.id_imovel
                                   AND i.id_pessoa_propriet_direito = {0}
                                   AND i.id_pessoa_propriet_fato IS NULL) t,
                               siatublu.tributo trib,
                               siatublu.lancamento_situacao s,
                               siatublu.lancamento_situacao_motivo m
                         WHERE t.id_lancamento_situacao = s.id_lancamento_situacao
                           AND t.id_lancamento_situacao_motivo = m.id_lancamento_situacao_motivo(+)
                           AND t.id_tributo = trib.id_tributo
                           AND t.id_lancamento_situacao = 1";

            var sqlformatado = string.Format(sql, idPessoa);

            return (List<LancamentoCDL>)ExecutaSqlQuery(sqlformatado);
        }


        public bool VerificaSeTemAlgumLancamentoPendentePorIdPessoa(int idPessoa)
        {
            var sql = @"SELECT count(t.id_lancamento) ""QUANT_LANC""
                          FROM (SELECT l.*,
                                       l.id_pessoa id_pessoa_pj_contrib,
                                       TO_NUMBER(NULL) AS numero_cadastro
                                  FROM siatublu.lancamento l
                                 WHERE l.id_pessoa = {0}
                                UNION
                                SELECT l.*,
                                       i.id_pessoa_propriet_fato id_pessoa_pj_contrib,
                                       i.numero_cadastro
                                  FROM siatublu.lancamento l, siatublu.imovel i
                                 WHERE l.id_imovel = i.id_imovel
                                   AND i.id_pessoa_propriet_fato = {0}
                                UNION
                                SELECT l.*,
                                       i.id_pessoa_propriet_direito id_pessoa_pj_contrib,
                                       i.numero_cadastro
                                  FROM siatublu.lancamento l, siatublu.imovel i
                                 WHERE l.id_imovel = i.id_imovel
                                   AND i.id_pessoa_propriet_direito = {0}
                                   AND i.id_pessoa_propriet_fato IS NULL) t,
                               siatublu.tributo trib,
                               siatublu.lancamento_situacao s,
                               siatublu.lancamento_situacao_motivo m
                         WHERE t.id_lancamento_situacao = s.id_lancamento_situacao
                           AND t.id_lancamento_situacao_motivo = m.id_lancamento_situacao_motivo(+)
                           AND t.id_tributo = trib.id_tributo
                           AND t.id_lancamento_situacao = 1";

            var list = ExecutaSqlQueryAsHashtable(String.Format(sql, idPessoa));

            if (list != null && list.Count > 0)
            {
                if (list[0]["QUANT_LANC"] != null)
                {
                    var quantLancamentos = Convert.ToInt32(list[0]["QUANT_LANC"]);

                    if (quantLancamentos > 0)
                        return true;

                }
            }

            return false;
        }

        public LancamentoCDL RetornaUltimoLancamentoEmitidoPorIdTributoIdPessoaIdOrigemLanc(int idTributo, int idPessoa, int idOrigemLancamento)
        {
            var sql = @"select *
                          from (select *
                                  from siatublu.vi_lancamento
                                 where id_tributo = {0}
                                   and id_pessoa = {1}
                                   and id_origem_lancamento = {2}
                                 order by 1 desc)
                         where rownum = 1";

            var list = ExecutaSqlQuery(String.Format(sql, idTributo, idPessoa, idOrigemLancamento));

            if (list != null && list.Count > 0)
                return list[0];
            else
                return null;
        }

        public LancamentoCDL RetornaLancamentoPorIdMulta(int idMulta)
        {
            var sql = @"select * from siatublu.vi_lancamento where id_multa = " + idMulta;

            IList<LancamentoCDL> list = ExecutaSqlQuery(sql);

            if (list != null && list.Count > 0)
                return list[0];
            else
                return null;
        }

        //Método que pode ser alterado para aceitar parâmetros
        public string GetQueryMultasParcelamentoFAEMA()
        {
            return @"select unique PESS.CPF_CNPJ, L.ID_LANCAMENTO, L.DATA_EMISSAO, M.NUMERO_MULTA, 
                           P.ID_PARCELA, P.DATA_VENCIMENTO, SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA,MP.DATA_GERACAO) VALOR_PARCELA,
                           to_date('01/'||to_char(P.DATA_VENCIMENTO, 'MM')||'/1') Mes, to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                            T.DESCRICAO TRIBUTO
                         from siatublu.LANCAMENTO L
                            INNER JOIN siatublu.MULTA M ON M.ID_MULTA = L.ID_MULTA
                            INNER JOIN siatublu.MULTA_PARC_LANC MPL ON MPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                            INNER JOIN siatublu.MULTA_PARCELAMENTO MP ON 
                            MP.ID_MULTA_PARCELAMENTO = MPL.ID_MULTA_PARCELAMENTO
                            INNER JOIN siatublu.PARCELA P ON P.ID_MULTA_PARCELAMENTO = MP.ID_MULTA_PARCELAMENTO
                            INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA=M.ID_PESSOA
                            INNER JOIN SIATUBLU.TRIBUTO T ON T.ID_TRIBUTO = L.ID_TRIBUTO
                     WHERE L.ID_TRIBUTO in (168,169,172)
                     AND L.ID_LANCAMENTO_SITUACAO_MOTIVO=8
                     AND MP.ID_MULTA_PARC_SITUACAO=1
                     AND P.DATA_PAGAMENTO is null
                     
                     UNION ALL
                     
                     select unique PESS.CPF_CNPJ, L.ID_LANCAMENTO, L.DATA_EMISSAO, 0 NUMERO_MULTA, 
                           P.ID_PARCELA, P.DATA_VENCIMENTO,SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA,DP.DATA_GERACAO) VALOR_PARCELA,
                           to_date('01/'||to_char(P.DATA_VENCIMENTO, 'MM')||'/1') Mes, to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                            T.DESCRICAO TRIBUTO, P.DATA_VENCIMENTO DATA_VENC
                         from siatublu.LANCAMENTO L
                              INNER JOIN siatublu.Da_Parc_Lanc dpl ON dpl.id_lancamento = L.ID_LANCAMENTO
                              INNER JOIN siatublu.Da_Parcelamento dp on dp.id_da_parcelamento = dpl.id_da_parcelamento
                            INNER JOIN siatublu.PARCELA P ON P.ID_DA_PARCELAMENTO = dp.id_da_parcelamento
                            INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA= L.ID_PESSOA
                            INNER JOIN SIATUBLU.TRIBUTO T ON T.ID_TRIBUTO = L.ID_TRIBUTO
                     WHERE L.ID_TRIBUTO in (168,169,172)
                     AND L.ID_LANCAMENTO_SITUACAO_MOTIVO=8
                     AND DP.ID_DA_PARC_SITUACAO=1
                     AND P.DATA_PAGAMENTO is null
                     
                     ORDER BY DATA_VENC";
        }

        /// <summary>
        /// SQL PARA IPTU e ISS/TLL
        /// </summary>
        /// <param name="exercicioDe"></param>
        /// <param name="exercicioAte"></param>
        /// <param name="idsTributo"></param>
        /// <returns></returns>
        private string GetSqlUnionRelatorioParcelamentoIPTUISS(int exercicioDe, int exercicioAte, params int[] idsTributo)
        {
            return string.Format(@"select
                                   P.ID_PARCELA,      
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NOT NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, C.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PAGO,
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, C.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PARCELA,
                                   to_date('01/' || to_char(P.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                   to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,       
                                   T.SIGLA TRIBUTO, t.id_tributo,
                                   PES.CPF_CNPJ CONTRIBUINTE, P.DATA_VENCIMENTO DATA_VENC
                              from siatublu.LANCAMENTO L
                              LEFT JOIN siatublu.IMOVEL I
                                ON I.ID_IMOVEL = L.ID_IMOVEL
                              LEFT JOIN siatublu.PESSOA PES
                                ON PES.ID_PESSOA = I.ID_PESSOA_PROPRIET_DIREITO
                             INNER JOIN siatublu.Carne_Lancamento CL
                                ON CL.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN siatublu.CARNE C
                                ON C.ID_CARNE = CL.ID_CARNE
                             INNER JOIN siatublu.PARCELA P
                                ON P.ID_CARNE = C.ID_CARNE
                             INNER JOIN SIATUBLU.TRIBUTO T
                                ON T.ID_TRIBUTO = L.ID_TRIBUTO
                             WHERE l.id_lancamento_situacao_motivo <> (121)
                               and (exists (select 0
                                              from siatublu.parcela pp
                                             where pp.id_parcela = p.id_parcela
                                                  --and pp.data_pagamento is null
                                               and pp.tipo_parcela = 1
                                               AND NOT EXISTS (select 0
                                                      from siatublu.parcela pp
                                                     where pp.id_CARNE = p.id_CARNE
                                                       and pp.tipo_parcela <> 1)))
                               AND ((p.tipo_parcela = 1 AND NOT EXISTS
                                    (SELECT 1
                                        FROM siatublu.parcela p2
                                       WHERE p2.id_carne = p.id_carne
                                         AND p2.tipo_parcela = 2)) OR
                                   (p.tipo_parcela = 2 AND EXISTS
                                    (SELECT 1
                                        FROM siatublu.parcela p2
                                       WHERE p2.id_carne = p.id_carne
                                         AND p2.tipo_parcela = 2)))
                               AND P.ID_PARCELA = (SELECT MAX(PP.ID_PARCELA)
                                                     FROM siatublu.PARCELA PP
                                                    WHERE PP.ID_CARNE = P.ID_CARNE)     
                               AND L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (1, 2)
                               AND L.ID_TRIBUTO IN ({0})
                               AND L.EXERCICIO BETWEEN {1} AND {2} ",
                              idsTributo != null && idsTributo.Any() ? string.Join(",", idsTributo) : "0",
                              exercicioDe, exercicioAte);
        }

        /// <summary>
        /// SQL PARA: <para></para>
        /// ALVARÁ VIGILÂNCIA SANITÁRIA 89
        ///ISS/TLL 3 <para></para>
        ///TAXAS FAEMA 172 <para></para>
        ///ITBI 22 <para></para>
        ///MULTAS VIGILÂNCIA SANITÁRIA 247 <para></para>
        ///IPTU 1<para></para>
        ///TAXA DE CEMITÉRIO 23<para></para>
        ///EDITAL DO E.I.V 250<para></para>
        ///HABITAÇÃO - SEMUDES 410<para></para>
        ///PRÓ FAMÍLIA 249<para></para>
        ///AUTO DE INFRAÇÃO 24
        /// </summary>
        /// <param name="exercicioDe"></param>
        /// <param name="exercicioAte"></param>
        /// <param name="idsTributo"></param>
        /// <returns></returns>
        private string GetSqlUnionRelatorioParcelamentoOutrasTaxas(int exercicioDe, int exercicioAte,
            params int[] idsTributo)
        {
            return string.Format(@"select 
                                   P.ID_PARCELA,       
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NOT NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, C.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PAGO,
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, C.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PARCELA,
                                   to_date('01/' || to_char(P.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                   to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                                   T.SIGLA TRIBUTO,  T.ID_TRIBUTO,         
                                   CASE
                                     WHEN L.ID_PESSOA IS NOT NULL THEN
                                      PES.CPF_CNPJ
                                     WHEN L.ID_PERPET_SOLICITACAO IS NOT NULL THEN
                                      PESS1.CPF_CNPJ
                                     ELSE
                                      (SELECT DISTINCT P.CPF_CNPJ
                                         FROM siatublu.IMOVEL_PROPRIETARIO IP
                                        INNER JOIN siatublu.PESSOA P
                                           ON P.ID_PESSOA = IP.ID_PESSOA
                                        WHERE IP.PRINCIPAL = 'S'
                                          AND IP.ID_IMOVEL = L.ID_IMOVEL)
                                   END CONTRIBUINTE, P.DATA_VENCIMENTO DATA_VENC
                              from siatublu.LANCAMENTO L
                              LEFT JOIN siatublu.IMOVEL I
                                ON I.ID_IMOVEL = L.ID_IMOVEL
                              LEFT JOIN siatublu.PESSOA PES
                                ON PES.ID_PESSOA = I.ID_PESSOA_PROPRIET_DIREITO

                              LEFT JOIN SIATUBLU.PERPET_SOLICITACAO PS
                                ON PS.ID_PERPET_SOLICITACAO = L.ID_PERPET_SOLICITACAO
                              LEFT JOIN SIATUBLU.PROCESSO PROC1
                                ON PROC1.ID_PROCESSO = PS.ID_PROCESSO
                              LEFT JOIN SIATUBLU.PESSOA PESS1
                                ON PESS1.ID_PESSOA = PROC1.ID_PESSOA

                             INNER JOIN siatublu.Carne_Lancamento CL
                                ON CL.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN siatublu.CARNE C
                                ON C.ID_CARNE = CL.ID_CARNE
                             INNER JOIN siatublu.PARCELA P
                                ON P.ID_CARNE = C.ID_CARNE
                             INNER JOIN SIATUBLU.TRIBUTO T
                                ON T.ID_TRIBUTO = L.ID_TRIBUTO
                             WHERE L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (1, 2)
                               and (exists (select 0
                                              from siatublu.parcela pp
                                             where pp.id_parcela = p.id_parcela                      
                                               and pp.tipo_parcela <> 1))
                               AND ((p.tipo_parcela = 1 AND NOT EXISTS
                                    (SELECT 1
                                        FROM siatublu.parcela p2
                                       WHERE p2.id_carne = p.id_carne
                                         AND p2.tipo_parcela = 2)) OR
                                   (p.tipo_parcela = 2 AND EXISTS
                                    (SELECT 1
                                        FROM siatublu.parcela p2
                                       WHERE p2.id_carne = p.id_carne
                                         AND p2.tipo_parcela = 2)))                 
                               AND L.ID_TRIBUTO IN ({0})
                               AND L.EXERCICIO BETWEEN {1} AND {2}",
                              idsTributo != null && idsTributo.Any() ? string.Join(",", idsTributo) : "0",
                              exercicioDe, exercicioAte);
        }

        /// <summary>
        /// SQL PARA <para></para>
        /// ISS/TLL - DIVIDA ATIVA 4 
        /// IPTU - DIVIDA ATIVA 2<para></para>
        /// MULTA OBRAS E POSTURAS EM DÍVIDA ATIVA 167<para></para>
        /// MULTA PROCON EM DÍVIDA ATIVA 171<para></para>
        /// AUTO DE INFRACAO - DIVIDA ATIVA 20<para></para>
        /// MULTA FAEMA EM DÍVIDA ATIVA 169<para></para>
        /// ISS HOMOLOGADO -  DÍVIDA ATIVA 19
        /// </summary>
        /// <param name="exercicioDe"></param>
        /// <param name="exercicioAte"></param>
        /// <param name="idsTributo"></param>
        /// <returns></returns>
        public string GetSqlUnionRelatorioParcelamentoTaxasDA(int exercicioDe, int exercicioAte, params int[] idsTributo)
        {
            return string.Format(@"select 
                                   P.ID_PARCELA,       
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NOT NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, DP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PAGO,
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, DP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PARCELA,
                                   to_date('01/' || to_char(P.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                   to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                                   T.SIGLA TRIBUTO, T.ID_TRIBUTO,     
                                   CASE
                                     WHEN L.ID_PESSOA IS NOT NULL THEN
                                      PES.CPF_CNPJ
                                     ELSE
                                      (SELECT P.CPF_CNPJ
                                         FROM siatublu.IMOVEL_PROPRIETARIO IP
                                        INNER JOIN siatublu.PESSOA P
                                           ON P.ID_PESSOA = IP.ID_PESSOA
                                        WHERE IP.PRINCIPAL = 'S'
                                          AND IP.ID_IMOVEL = L.ID_IMOVEL)
                                   END CONTRIBUINTE, P.DATA_VENCIMENTO DATA_VENC
                              from siatublu.LANCAMENTO L
                              LEFT JOIN siatublu.PESSOA PES
                                ON PES.ID_PESSOA = L.ID_PESSOA
                              LEFT JOIN siatublu.IMOVEL I
                                ON I.ID_IMOVEL = L.ID_IMOVEL
                             INNER JOIN siatublu.DA_PARC_LANC DPL
                                ON DPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN siatublu.Da_Parcelamento DP
                                ON DP.ID_DA_PARCELAMENTO = DPL.ID_DA_PARCELAMENTO
                             INNER JOIN siatublu.PARCELA P
                                ON P.ID_DA_PARCELAMENTO = DP.ID_DA_PARCELAMENTO
                             INNER JOIN SIATUBLU.TRIBUTO T
                                ON T.ID_TRIBUTO = L.ID_TRIBUTO
                             WHERE 
                             L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (8, 2)
                             AND L.ID_TRIBUTO in ({0})
                             AND L.EXERCICIO BETWEEN {1} AND {2}",
                             idsTributo != null && idsTributo.Any() ? string.Join(",", idsTributo) : "0",
                             exercicioDe, exercicioAte);
        }

        /// <summary>
        /// SQL PARA ISS HOMOLOGADO 16 - ISS CONSTRUÇÃO 348 - ITBI NOTIFICAÇÃO 173
        /// </summary>
        /// <param name="exercicioDe"></param>
        /// <param name="exercicioAte"></param>
        /// <param name="idsTributo"></param>
        /// <returns></returns>
        public string GetSqlUnionRelatorioParcelamentoISSITBI(int exercicioDe, int exercicioAte, params int[] idsTributo)
        {
            return string.Format(@"select
                                   P.ID_PARCELA,       
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NOT NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, IP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PAGO,
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NULL THEN
                                         SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, IP.DATA_GERACAO) 
                                     ELSE
                                      0
                                   END VALOR_PARCELA,
                                   to_date('01/' || to_char(P.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                   to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio, 
                                   T.SIGLA TRIBUTO, T.ID_TRIBUTO,
                                   CASE
                                     WHEN L.ID_PESSOA IS NOT NULL THEN
                                      PES.CPF_CNPJ
                                     ELSE
                                      (SELECT P.CPF_CNPJ
                                         FROM siatublu.IMOVEL_PROPRIETARIO IP
                                        INNER JOIN siatublu.PESSOA P
                                           ON P.ID_PESSOA = IP.ID_PESSOA
                                        WHERE IP.PRINCIPAL = 'S'
                                          AND IP.ID_IMOVEL = L.ID_IMOVEL)
                                   END CONTRIBUINTE, P.DATA_VENCIMENTO DATA_VENC
                              from siatublu.LANCAMENTO L
                              LEFT JOIN siatublu.PESSOA PES
                                ON PES.ID_PESSOA = L.ID_PESSOA
                              LEFT JOIN siatublu.IMOVEL I
                                ON I.ID_IMOVEL = L.ID_IMOVEL
                             INNER JOIN siatublu.ISS_PARC_LANC IPL
                                ON IPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN siatublu.ISS_Parcelamento IP
                                ON IP.ID_ISS_PARCELAMENTO = IPL.ID_ISS_PARCELAMENTO
                             INNER JOIN siatublu.PARCELA P
                                ON P.ID_ISS_PARCELAMENTO = IP.ID_ISS_PARCELAMENTO
                             INNER JOIN SIATUBLU.TRIBUTO T
                                ON T.ID_TRIBUTO = L.ID_TRIBUTO
                             WHERE 
                              L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (8, 2)
                             AND L.ID_TRIBUTO in ({0})
                             AND L.EXERCICIO BETWEEN {1} AND {2}",
                             idsTributo != null && idsTributo.Any() ? string.Join(",", idsTributo) : "0",
                             exercicioDe, exercicioAte);
        }

        public string GetSqlUnionRelatorioParcelamentoContribMelhoria(int exercicioDe, int exercicioAte)
        {
            return string.Format(@"select
                                   P.ID_PARCELA,      
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NOT NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, CP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PAGO,
                                    CASE
                                     WHEN P.DATA_PAGAMENTO IS NULL THEN
                                        SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, CP.DATA_GERACAO) 
                                     ELSE
                                      0
                                   END VALOR_PARCELA,
                                   to_date('01/' || to_char(P.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                   to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                                   T.SIGLA TRIBUTO, T.ID_TRIBUTO,
                                   CASE
                                     WHEN L.ID_PESSOA IS NOT NULL THEN
                                      PES.CPF_CNPJ
                                     ELSE
                                      (SELECT P.CPF_CNPJ
                                         FROM siatublu.IMOVEL_PROPRIETARIO IP
                                        INNER JOIN siatublu.PESSOA P
                                           ON P.ID_PESSOA = IP.ID_PESSOA
                                        WHERE IP.PRINCIPAL = 'S'
                                          AND IP.ID_IMOVEL = L.ID_IMOVEL)
                                   END CONTRIBUINTE, P.DATA_VENCIMENTO DATA_VENC
                              from siatublu.LANCAMENTO L
                              LEFT JOIN siatublu.PESSOA PES
                                ON PES.ID_PESSOA = L.ID_PESSOA
                              LEFT JOIN siatublu.IMOVEL I
                                ON I.ID_IMOVEL = L.ID_IMOVEL

                             INNER JOIN siatublu.Contribmelh_Parcelamento CP
                                ON CP.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN siatublu.PARCELA P
                                ON P.ID_CONTRIBMELH_PARCELAMENTO = CP.ID_CONTRIBMELH_PARCELAMENTO
                             INNER JOIN SIATUBLU.TRIBUTO T
                                ON T.ID_TRIBUTO = L.ID_TRIBUTO
                             WHERE 
                              L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (8, 2)
                             AND L.ID_TRIBUTO in (46)
                             AND L.EXERCICIO BETWEEN {0} AND {1}", exercicioDe, exercicioAte);
        }

        public string GetSqlUnionRelatorioParcelamentoTaxasDiversas(int exercicioDe, int exercicioAte)
        {
            return string.Format(@"select
                                   P.ID_PARCELA,      
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NOT NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, TXP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PAGO,
                                    CASE
                                     WHEN P.DATA_PAGAMENTO IS NULL THEN
                                       SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, TXP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PARCELA,
                                   to_date('01/' || to_char(P.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                   to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                                   T.SIGLA TRIBUTO,  T.ID_TRIBUTO, 
                                   CASE
                                     WHEN L.ID_PESSOA IS NOT NULL THEN
                                      PES.CPF_CNPJ
                                     ELSE
                                      (SELECT P.CPF_CNPJ
                                         FROM siatublu.IMOVEL_PROPRIETARIO IP
                                        INNER JOIN siatublu.PESSOA P
                                           ON P.ID_PESSOA = IP.ID_PESSOA
                                        WHERE IP.PRINCIPAL = 'S'
                                          AND IP.ID_IMOVEL = L.ID_IMOVEL)
                                   END CONTRIBUINTE, P.DATA_VENCIMENTO DATA_VENC
                              from siatublu.LANCAMENTO L
                              LEFT JOIN siatublu.PESSOA PES
                                ON PES.ID_PESSOA = L.ID_PESSOA
                              LEFT JOIN siatublu.IMOVEL I
                                ON I.ID_IMOVEL = L.ID_IMOVEL

                             INNER JOIN siatublu.Taxa_Parc_Lanc TPL
                                ON TPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN siatublu.Taxa_Parcelamento TXP
                                ON TXP.ID_TAXA_PARCELAMENTO = TPL.ID_TAXA_PARCELAMENTO
                             INNER JOIN siatublu.PARCELA P
                                ON P.ID_TAXA_PARCELAMENTO = TXP.ID_TAXA_PARCELAMENTO
                             INNER JOIN SIATUBLU.TRIBUTO T
                                ON T.ID_TRIBUTO = L.ID_TRIBUTO
                             WHERE 
                              L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (8, 2)
                             AND L.ID_TRIBUTO in (21)
                             AND L.EXERCICIO BETWEEN {0} AND {1}", exercicioDe, exercicioAte);
        }

        /// <summary>
        /// SQL PARA MULTA FAEMA - 168 <para></para>MULTA PROCON - 170 <para></para>MULTA OBRAS E POSTURAS - 166
        /// </summary>
        /// <param name="exercicioDe"></param>
        /// <param name="exercicioAte"></param>
        /// <param name="idsTributo"></param>
        /// <returns></returns>
        public string GetSqlUnionRelatorioParcelamentoMultas(int exercicioDe, int exercicioAte, params int[] idsTributo)
        {
            return string.Format(@"select
                                   P.ID_PARCELA,      
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NOT NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, MP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PAGO,
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NULL THEN
                                        SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, MP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PARCELA,
                                   to_date('01/' || to_char(P.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                   to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,
                                   T.SIGLA TRIBUTO, T.ID_TRIBUTO,            
                                   CASE
                                     WHEN L.ID_PESSOA IS NOT NULL THEN
                                      PES.CPF_CNPJ
                                     ELSE
                                      (SELECT P.CPF_CNPJ
                                         FROM siatublu.IMOVEL_PROPRIETARIO IP
                                        INNER JOIN siatublu.PESSOA P
                                           ON P.ID_PESSOA = IP.ID_PESSOA
                                        WHERE IP.PRINCIPAL = 'S'
                                          AND IP.ID_IMOVEL = L.ID_IMOVEL)
                                   END CONTRIBUINTE, P.DATA_VENCIMENTO DATA_VENC
                              from siatublu.LANCAMENTO L
                              LEFT JOIN siatublu.PESSOA PES
                                ON PES.ID_PESSOA = L.ID_PESSOA
                              LEFT JOIN siatublu.IMOVEL I
                                ON I.ID_IMOVEL = L.ID_IMOVEL

                             INNER JOIN siatublu.MULTA_Parc_Lanc MPL
                                ON MPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN siatublu.MULTA_Parcelamento MP
                                ON MP.ID_MULTA_PARCELAMENTO = MPL.ID_MULTA_PARCELAMENTO
                             INNER JOIN siatublu.PARCELA P
                                ON P.ID_MULTA_PARCELAMENTO = MP.ID_MULTA_PARCELAMENTO
                             INNER JOIN SIATUBLU.TRIBUTO T
                                ON T.ID_TRIBUTO = L.ID_TRIBUTO
                             WHERE  
                              L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (8, 2)
                             AND L.ID_TRIBUTO in ({0})
                             AND L.EXERCICIO BETWEEN {1} AND {2}",
                             idsTributo != null && idsTributo.Any() ? string.Join(",", idsTributo) : "0",
                             exercicioDe, exercicioAte);
        }

        public string GetSqlUnionRelatorioParcelamentoLicencaObras(int exercicioDe, int exercicioAte)
        {
            return string.Format(@"select
                                   P.ID_PARCELA,      
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NOT NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, HP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PAGO,
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NULL THEN
                                        SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, HP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PARCELA,
                                   to_date('01/' || to_char(P.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                   to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,     
                                   T.SIGLA TRIBUTO, T.ID_TRIBUTO,    
                                   PESS.CPF_CNPJ CONTRIBUINTE, P.DATA_VENCIMENTO DATA_VENC
                              from siatublu.LANCAMENTO L
                             INNER JOIN siatublu.TAXA TX ON TX.ID_TAXA =L.ID_TAXA
                              INNER JOIN siatublu.PROCESSO PRO ON PRO.ID_PROCESSO = TX.ID_PROCESSO
                              INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA = PRO.ID_PESSOA

                             INNER JOIN siatublu.Aprov_Habitacao_Parc_Lanc HPL
                                ON HPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN siatublu.Aprov_Habitacao_Parcelamento HP
                                ON HP.ID_APROV_HABITACAO_PARC = HPL.ID_APROV_HABITACAO_PARC
                             INNER JOIN siatublu.PARCELA P
                                ON P.ID_APROV_HABITACAO_PARC= HP.ID_APROV_HABITACAO_PARC
                             INNER JOIN SIATUBLU.TRIBUTO T
                                ON T.ID_TRIBUTO = L.ID_TRIBUTO
                             WHERE 
                              L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (8, 2)
                             AND L.ID_TRIBUTO in (349)
                             AND L.EXERCICIO BETWEEN {0} AND {1}", exercicioDe, exercicioAte);
        }

        public string GetSqlUnionRelatorioParcelamentoCompensacaoUrbanistica(int exercicioDe, int exercicioAte)
        {
            return string.Format(@"select
                                   P.ID_PARCELA,      
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NOT NULL THEN
                                      SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, CUP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PAGO,
                                   CASE
                                     WHEN P.DATA_PAGAMENTO IS NULL THEN
                                        SIATUBLU.PK_SIATU.TO_REAL(P.VALOR_PARCELA, CUP.DATA_GERACAO)
                                     ELSE
                                      0
                                   END VALOR_PARCELA,
                                   to_date('01/' || to_char(P.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                   to_char(P.DATA_VENCIMENTO, 'YYYY') exercicio,     
                                   T.SIGLA TRIBUTO, T.ID_TRIBUTO,            
                                   PESS.CPF_CNPJ CONTRIBUINTE, P.DATA_VENCIMENTO DATA_VENC
                              from siatublu.LANCAMENTO L
                            INNER JOIN siatublu.TAXA TX ON TX.ID_TAXA =L.ID_TAXA
                              INNER JOIN siatublu.PROCESSO PRO ON PRO.ID_PROCESSO = TX.ID_PROCESSO
                              INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA = PRO.ID_PESSOA

                             INNER JOIN siatublu.Comp_Urbanistica_Parc_Lanc CUPL
                                ON CUPL.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN siatublu.Comp_Urbanistica_Parcelamento CUP
                                ON CUP.ID_COMP_URBANISTICA_PARC = CUPL.ID_COMP_URBANISTICA_PARC
                             INNER JOIN siatublu.PARCELA P
                                ON P.ID_COMP_URBANISTICA_PARC = CUP.ID_COMP_URBANISTICA_PARC
                             INNER JOIN SIATUBLU.TRIBUTO T
                                ON T.ID_TRIBUTO = L.ID_TRIBUTO
                             WHERE  
                              L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (8, 2)
                             AND L.ID_TRIBUTO in (486)
                             AND L.EXERCICIO BETWEEN {0} AND {1}", exercicioDe, exercicioAte);
        }

        public string GetQueryRelatorioConsultaParcelamento(IList<int> tributos, int exercicioDe, int exercicioAte)
        {
            if (tributos == null || !tributos.Any()) { return string.Empty; }
            StringBuilder sqlUnions = new StringBuilder();
            int[] tributosSql = tributos.Where(x => x.Equals(1) || x.Equals(3)).ToArray();
            if (tributosSql.Any())
            {
                sqlUnions.AppendLine(GetSqlUnionRelatorioParcelamentoIPTUISS(exercicioDe, exercicioAte, tributosSql));
            }
            tributosSql =
                tributos.Where(x => x.Equals(1) || x.Equals(3) || x.Equals(89) || x.Equals(172) || x.Equals(22) ||
                    x.Equals(247) || x.Equals(23) || x.Equals(250) || x.Equals(410) || x.Equals(249) || x.Equals(24)).
                    ToArray();
            if (tributosSql.Any())
            {
                if (sqlUnions.Length > 0) { sqlUnions.AppendLine(" UNION ALL "); }
                sqlUnions.AppendLine(GetSqlUnionRelatorioParcelamentoOutrasTaxas(exercicioDe, exercicioAte, tributosSql));
            }
            tributosSql = tributos.Where(x => x.Equals(4) || x.Equals(2) || x.Equals(167) || x.Equals(171) ||
                x.Equals(20) || x.Equals(169) || x.Equals(19)).ToArray();
            if (tributosSql.Any())
            {
                if (sqlUnions.Length > 0) { sqlUnions.AppendLine(" UNION ALL "); }
                sqlUnions.AppendLine(GetSqlUnionRelatorioParcelamentoTaxasDA(exercicioDe, exercicioAte, tributosSql));
            }
            tributosSql = tributos.Where(x => x.Equals(16) || x.Equals(348) || x.Equals(173)).ToArray();
            if (tributosSql.Any())
            {
                if (sqlUnions.Length > 0) { sqlUnions.AppendLine(" UNION ALL "); }
                sqlUnions.AppendLine(GetSqlUnionRelatorioParcelamentoISSITBI(exercicioDe, exercicioAte, tributosSql));
            }
            if (tributos.Any(x => x.Equals(46)))
            {
                if (sqlUnions.Length > 0) { sqlUnions.AppendLine(" UNION ALL "); }
                sqlUnions.AppendLine(GetSqlUnionRelatorioParcelamentoContribMelhoria(exercicioDe, exercicioAte));

            }
            if (tributos.Any(x => x.Equals(21)))
            {
                if (sqlUnions.Length > 0) { sqlUnions.AppendLine(" UNION ALL "); }
                sqlUnions.AppendLine(GetSqlUnionRelatorioParcelamentoTaxasDiversas(exercicioDe, exercicioAte));
            }
            tributosSql = tributos.Where(x => x.Equals(168) || x.Equals(170) || x.Equals(166)).ToArray();
            if (tributosSql.Any())
            {
                if (sqlUnions.Length > 0) { sqlUnions.AppendLine(" UNION ALL "); }
                sqlUnions.AppendLine(GetSqlUnionRelatorioParcelamentoMultas(exercicioDe, exercicioAte, tributosSql));
            }
            if (tributos.Any(x => x.Equals(349)))
            {
                if (sqlUnions.Length > 0) { sqlUnions.AppendLine(" UNION ALL "); }
                sqlUnions.AppendLine(GetSqlUnionRelatorioParcelamentoLicencaObras(exercicioDe, exercicioAte));
            }
            if (tributos.Any(x => x.Equals(486)))
            {
                if (sqlUnions.Length > 0) { sqlUnions.AppendLine(" UNION ALL "); }
                sqlUnions.AppendLine(GetSqlUnionRelatorioParcelamentoCompensacaoUrbanistica(exercicioDe, exercicioAte));
            }

            return sqlUnions.ToString();
        }
        public string GetQueryRelatorioConsultaGuia(DateTime? dtVencDe, DateTime? dtVencAte, IList<int> tributos = null)
        {
            string sql1 = @"/*GUIAS EMITIDAS NAO PAGAS*/
                    select DISTINCT G.ID_GUIA,
                            --L.ID_LANCAMENTO,
                            DA.DATA_EMISSAO,                
                            DA.DATA_VENCIMENTO,
                            0 VLR_AUTENTICADO,                
                            SIATUBLU.PK_SIATU.TO_REAL(DA.VLR_TOTAL, G.DATA_GERACAO) VALOR_PARCELA,
                            to_date('01/' || to_char(DA.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                            to_char(DA.DATA_VENCIMENTO, 'YYYY') exercicio,
                            T.ID_TRIBUTO,
                            T.DESCRICAO TRIBUTO,
                            DA.DATA_VENCIMENTO DATA_VENC,
                            TO_NUMBER(PES.CMC) NUMERO_CADASTRO,
                            CASE
                              WHEN L.ID_PESSOA IS NOT NULL THEN
                                PES.CPF_CNPJ
                              WHEN L.ID_PERPET_SOLICITACAO IS NOT NULL THEN 
                                PESS1.CPF_CNPJ   
                              WHEN L.ID_TAXA IS NOT NULL THEN
                                PESS.CPF_CNPJ
                              ELSE
                               (SELECT DISTINCT P.CPF_CNPJ
                                  FROM siatublu.IMOVEL_PROPRIETARIO IP
                                 INNER JOIN siatublu.PESSOA P
                                    ON P.ID_PESSOA = IP.ID_PESSOA
                                 WHERE IP.PRINCIPAL = 'S'
                                   AND IP.ID_IMOVEL = L.ID_IMOVEL)
                            END CONTRIBUINTE
                      from siatublu.LANCAMENTO L
                      LEFT JOIN siatublu.PESSOA PES
                        ON PES.ID_PESSOA = L.ID_PESSOA
                      LEFT JOIN siatublu.IMOVEL I
                        ON I.ID_IMOVEL = L.ID_IMOVEL
                      LEFT JOIN SIATUBLU.TAXA T ON T.ID_TAXA=L.ID_TAXA
                        LEFT JOIN SIATUBLU.PROCESSO PROC ON PROC.ID_PROCESSO=T.ID_PROCESSO
                        LEFT JOIN SIATUBLU.PESSOA PESS ON PESS.ID_PESSOA=PROC.ID_PESSOA
         
                     LEFT JOIN SIATUBLU.PERPET_SOLICITACAO PS ON PS.ID_PERPET_SOLICITACAO = L.ID_PERPET_SOLICITACAO
                        LEFT JOIN SIATUBLU.PROCESSO PROC1 ON PROC1.ID_PROCESSO= PS.ID_PROCESSO
                        LEFT JOIN SIATUBLU.PESSOA PESS1 ON PESS1.ID_PESSOA=PROC1.ID_PESSOA
            
                     INNER JOIN siatublu.GUIA_LANCAMENTO GL
                        ON GL.ID_LANCAMENTO = L.ID_LANCAMENTO
                     INNER JOIN siatublu.GUIA G
                        ON G.ID_GUIA = GL.ID_GUIA
                     INNER JOIN siatublu.DOC_ARRECADACAO DA
                        ON DA.ID_GUIA = G.ID_GUIA
                     INNER JOIN SIATUBLU.TRIBUTO T
                        ON T.ID_TRIBUTO = L.ID_TRIBUTO        
                   
                     WHERE L.ID_LANCAMENTO_SITUACAO = 1
                       AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                       AND NOT EXISTS (SELECT 0
                              FROM SIATUBLU.DA_PARC_LANC DPL
                                INNER JOIN SIATUBLU.DA_PARCELAMENTO DP ON DP.ID_DA_PARCELAMENTO=DPL.ID_DA_PARCELAMENTO AND DP.ID_DA_PARC_SITUACAO=1 
                             WHERE DPL.ID_LANCAMENTO = L.ID_LANCAMENTO)
                       AND G.ID_GUIA =
                           (SELECT MAX(GL1.ID_GUIA)
                              FROM SIATUBLU.GUIA_LANCAMENTO GL1
                             WHERE GL1.ID_LANCAMENTO = L.ID_LANCAMENTO)
                       AND DA.DATA_VENCIMENTO BETWEEN TRUNC(SYSDATE)+1 AND TRUNC(SYSDATE)+ 30";
            if (tributos.Any())
                sql1 += " AND L.ID_TRIBUTO IN (" + string.Join(",", tributos) + ")  UNION ";
            string sql2 = @"                       
                        /*GUIAS EMITIDAS PAGAS*/
                               select DISTINCT G.ID_GUIA,
                               -- L.ID_LANCAMENTO,
                                DA.DATA_EMISSAO,                              
                                DA.DATA_VENCIMENTO,
                                A.VLR_AUTENTICADO,                
                                SIATUBLU.PK_SIATU.TO_REAL(DA.VLR_TOTAL, G.DATA_GERACAO) VALOR_PARCELA,
                                to_date('01/' || to_char(DA.DATA_VENCIMENTO, 'MM') || '/1') Mes,
                                to_char(DA.DATA_VENCIMENTO, 'YYYY') exercicio,
                                T.ID_TRIBUTO,
                                T.DESCRICAO TRIBUTO,
                                DA.DATA_VENCIMENTO DATA_VENC,
                                TO_NUMBER(PES.CMC) NUMERO_CADASTRO,
                                CASE
                                  WHEN L.ID_PESSOA IS NOT NULL THEN
                                    PES.CPF_CNPJ
                                  WHEN L.ID_PERPET_SOLICITACAO IS NOT NULL THEN 
                                    PESS1.CPF_CNPJ   
                                  WHEN L.ID_TAXA IS NOT NULL THEN
                                    PESS.CPF_CNPJ
                                  ELSE
                                   (SELECT DISTINCT P.CPF_CNPJ
                                      FROM siatublu.IMOVEL_PROPRIETARIO IP
                                     INNER JOIN siatublu.PESSOA P
                                        ON P.ID_PESSOA = IP.ID_PESSOA
                                     WHERE IP.PRINCIPAL = 'S'
                                       AND IP.ID_IMOVEL = L.ID_IMOVEL)
                                END CONTRIBUINTE
                          from siatublu.LANCAMENTO L
                          LEFT JOIN siatublu.PESSOA PES
                            ON PES.ID_PESSOA = L.ID_PESSOA
                          LEFT JOIN siatublu.IMOVEL I
                            ON I.ID_IMOVEL = L.ID_IMOVEL
                          LEFT JOIN SIATUBLU.TAXA T ON T.ID_TAXA=L.ID_TAXA
                            LEFT JOIN SIATUBLU.PROCESSO PROC ON PROC.ID_PROCESSO=T.ID_PROCESSO
                            LEFT JOIN SIATUBLU.PESSOA PESS ON PESS.ID_PESSOA=PROC.ID_PESSOA
         
                         LEFT JOIN SIATUBLU.PERPET_SOLICITACAO PS ON PS.ID_PERPET_SOLICITACAO = L.ID_PERPET_SOLICITACAO
                            LEFT JOIN SIATUBLU.PROCESSO PROC1 ON PROC1.ID_PROCESSO= PS.ID_PROCESSO
                            LEFT JOIN SIATUBLU.PESSOA PESS1 ON PESS1.ID_PESSOA=PROC1.ID_PESSOA
            
                         INNER JOIN SIATUBLU.GUIA_LANCAMENTO GL
                            ON GL.ID_LANCAMENTO = L.ID_LANCAMENTO
                         INNER JOIN siatublu.GUIA G
                            ON G.ID_GUIA = GL.ID_GUIA
                         INNER JOIN siatublu.DOC_ARRECADACAO DA
                            ON DA.ID_GUIA = G.ID_GUIA
                         INNER JOIN SIATUBLU.TRIBUTO T
                            ON T.ID_TRIBUTO = L.ID_TRIBUTO
         
                         lefT JOIN SIATUBLU.ARRECADACAO A ON A.NUMERO_CONTROLE = DA.NUMERO_CONTROLE
            
                         WHERE L.ID_LANCAMENTO_SITUACAO IN (1,2)
                            AND L.ID_LANCAMENTO_SITUACAO_MOTIVO IN (1,2)
                            AND NOT EXISTS (SELECT 0
                                  FROM SIATUBLU.DA_PARC_LANC DPL
                                    INNER JOIN SIATUBLU.DA_PARCELAMENTO DP ON DP.ID_DA_PARCELAMENTO=DPL.ID_DA_PARCELAMENTO AND DP.ID_DA_PARC_SITUACAO=1 
                                 WHERE DPL.ID_LANCAMENTO = L.ID_LANCAMENTO)
                           AND G.ID_GUIA =
                               (SELECT MAX(GL1.ID_GUIA)
                                  FROM SIATUBLU.GUIA_LANCAMENTO GL1
                                 WHERE GL1.ID_LANCAMENTO = L.ID_LANCAMENTO) ";

            if (tributos.Any())
                sql2 += " AND L.ID_TRIBUTO IN (" + string.Join(",", tributos) + ")";

            //"AND DA.DATA_VENCIMENTO between TRUNC(SYSDATE)- 30 and TRUNC(SYSDATE) + 30";
            if (dtVencDe.HasValue)
            {
                sql2 += " AND DA.DATA_VENCIMENTO between '" + dtVencDe.Value.ToShortDateString() + "'";
                sql2 += " and " + (dtVencAte.HasValue ? "'" + dtVencAte.Value.ToShortDateString() + "'" : " TRUNC(SYSDATE) + 30 ");
            }
            else if (dtVencAte.HasValue)
            {
                sql2 += " AND DA.DATA_VENCIMENTO between TRUNC(SYSDATE)- 30 and '" + dtVencAte.Value.ToShortDateString() + "'";
            }
            else
            {
                sql2 += " AND DA.DATA_VENCIMENTO between TRUNC(SYSDATE)- 30 and TRUNC(SYSDATE) + 30 ";
            }
            return sql2;
        }


        public IList<LancamentoCDL> RetornaLancamentosPorProcesso(int idProcesso)
        {
            string sql = "select * from siatublu.vi_lancamento where id_processo = " + idProcesso + "order by exercicio";

            return ExecutaSqlQuery(sql);
        }

        public string GetLancamentosByFiltro(int? exercicio, int? idSituacao, int? idMotivo, int? idTributo, DateTime? dataDe, DateTime? dataAte)
        {

            string sql = @"WITH LANCAMENTOS_FAEMA AS
                            (SELECT L.ID_LANCAMENTO ID,
                                     L.ID_TRIBUTO,
                                     L.DATA_ACEITE,
                                     L.EXERCICIO,
                                     L.VALOR_LANCADO,
                                     L.VALOR_ATUALIZADO,
                                     L.VALOR_SALDO,
                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                     L.ID_LANCAMENTO_SITUACAO,
                                     (L.SITUACAO_LANCAMENTO ||'/'||
                                      L.SITUACAO_MOTIVO) LANC_SITUACAO,
                                     L.ID_PESSOA
                                FROM SIATUBLU.VI_LANCAMENTO L
                                LEFT JOIN FEESC.GN_LANCAMENTO_PROCESSO GL
                                  ON GL.ID_LANCAMENTO = L.ID_LANCAMENTO
                                LEFT JOIN FEESC.GN_PROCESSO G
                                  ON G.ID = GL.ID_GN_PROCESSO
                                LEFT JOIN FEESC.SW_FISC_TIPO_PROCESSO TP
                                  ON TP.ID = G.ID_TIPO_PROCESSO
                                LEFT JOIN FEESC.SW_VIEW_ASSUNTO_ERP ERP
                                  ON ERP.CODIGO_ASSUNTO = TP.ID_ASSUNTO_ERP
                                 AND ERP.CODIGO_GRUPO = TP.ID_GRUPO_PROT_ERP
                                LEFT JOIN SIATUBLU.PROCESSO P
                                  ON P.ID_PROCESSO = G.ID_PROCESSO                            
  
                               WHERE L.ID_TRIBUTO IN (168, 169, 172, 367)
  
                              UNION ALL
  
                              SELECT L.ID_LANCAMENTO ID,
                                     L.ID_TRIBUTO,
                                     L.DATA_ACEITE,
                                     L.EXERCICIO,
                                     L.VALOR_LANCADO,
                                     L.VALOR_ATUALIZADO,
                                     L.VALOR_SALDO,
                                     L.ID_LANCAMENTO_SITUACAO_MOTIVO,
                                     L.ID_LANCAMENTO_SITUACAO,
                                     (L.SITUACAO_LANCAMENTO ||'/'||
                                     L.SITUACAO_MOTIVO) LANC_SITUACAO,
                                     L.ID_PESSOA
                                FROM SIATUBLU.VI_LANCAMENTO L
                                LEFT JOIN SIATUBLU.FAEMA_TAXA FT
                                  ON FT.ID_FAEMA_TAXA = L.ID_FAEMA_TAXA
                                LEFT JOIN SIATUBLU.PROCESSO P
                                  ON P.ID_PROCESSO = FT.ID_PROCESSO
  
                                LEFT JOIN SIATUBLU.TAXA T
                                  ON T.ID_TAXA = L.ID_TAXA
                                LEFT JOIN SIATUBLU.PROCESSO P1
                                  ON P1.ID_PROCESSO = T.ID_PROCESSO
                               WHERE L.ID_TRIBUTO IN (168, 169, 172, 367))
 
                             SELECT UNIQUE LF.*, PESS.CPF_CNPJ,
                                          CASE
                                             WHEN LF.ID_TRIBUTO in(169,367) THEN
                                              siatublu.PK_JUROS_E_MULTA.getJuros(SYSDATE,
                                                                        LF.DATA_ACEITE,
                                                                        LF.VALOR_ATUALIZADO)
                                             ELSE
                                              0
                                          END JUROS
                              FROM LANCAMENTOS_FAEMA LF 
                              INNER JOIN SIATUBLU.PESSOA PESS ON PESS.ID_PESSOA = LF.ID_PESSOA ";
            if (idTributo.HasValue)
            {
                sql += " WHERE LF.ID_TRIBUTO = " + idTributo.Value;
            }
            else
            {
                sql += " WHERE LF.ID_TRIBUTO IN (168,169,172, 367) ";
            }
            if (idSituacao.HasValue)
            {
                sql += " AND LF.ID_LANCAMENTO_SITUACAO = " + idSituacao.Value;
            }
            if (idMotivo.HasValue)
            {
                sql += " AND LF.ID_LANCAMENTO_SITUACAO_MOTIVO = " + idMotivo.Value;
            }
            if (exercicio.HasValue)
            {
                sql += " AND LF.EXERCICIO = " + exercicio.Value;
            }
            if (dataDe.HasValue && dataAte.HasValue)
            {
                sql += string.Format(" AND trunc(LF.DATA_ACEITE) between '{0}' and '{1}'", dataDe.Value.ToShortDateString(), dataAte.Value.ToShortDateString());
            }
            else if (dataDe.HasValue)
            {
                sql += string.Format(" AND trunc(LF.DATA_ACEITE) between '{0}' and trunc(sysdate)", dataDe.Value.ToShortDateString());
            }
            else if (dataAte.HasValue)
            {
                sql += string.Format(" AND trunc(LF.DATA_ACEITE) between '01/01/1920' and {0}", dataAte.Value.ToShortDateString());
            }
            return sql;
        }

        public IList<LancamentoCDL> GetLancamentosByProcessoSiatu(int idProcessoSiatu)
        {
            string sql = @"select * from siatublu.vi_lancamento where id_processo =" + idProcessoSiatu;
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoCDL));
            return query.List<LancamentoCDL>();
        }

        public LancamentoCDL GetLancamentoIdLancamento(int idLancamento)
        {
            string sql = @"SELECT L.*                         
                           FROM SIATUBLU.VI_LANCAMENTO L                             
                           WHERE L.ID_LANCAMENTO=" + idLancamento.ToString();
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoCDL));
            return query.UniqueResult<LancamentoCDL>();
        }

        public LancamentoCDL GetLancamentoProcon(string numeroMulta, string cpfcnpj)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(@"SELECT LANC.*
                             FROM siatublu.VI_LANCAMENTO LANC
                             LEFT JOIN siatublu.PROCESSO PROC ON PROC.ID_PROCESSO=LANC.ID_PROCESSO
                             LEFT JOIN ERP.ERP$_PROTOCOLO_CONSULTA_V V on PROC.CHAVE_ERP_PROTOCOLO = V.chave_unica
                             INNER JOIN siatublu.LANCAMENTO_SITUACAO LS ON LS.ID_LANCAMENTO_SITUACAO = LANC.ID_LANCAMENTO_SITUACAO
                             INNER JOIN siatublu.LANCAMENTO_SITUACAO_MOTIVO LSM ON LSM.ID_LANCAMENTO_SITUACAO_MOTIVO = 
                                LANC.ID_LANCAMENTO_SITUACAO_MOTIVO
                             INNER JOIN siatublu.PESSOA PESS ON PESS.ID_PESSOA = LANC.ID_PESSOA
                             INNER JOIN SIATUBLU.MULTA M ON M.ID_MULTA = LANC.ID_MULTA
                             WHERE LANC.ID_TRIBUTO = 170 
                             AND LANC.ID_LANCAMENTO_SITUACAO_MOTIVO = 1 ");

            if (string.IsNullOrWhiteSpace(cpfcnpj))
            {
                throw new ArgumentNullException("O parâmetro 'cpfcnpj' não pode ser nulo!");
            }
            if (string.IsNullOrEmpty(numeroMulta))
            {
                throw new ArgumentNullException("O parâmetro 'numeroMulta' não pode ser nulo!");
            }
            sql.AppendLine(" AND PESS.CPF_CNPJ = '" + cpfcnpj + "'");
            sql.AppendLine(" AND M.NUMERO_MULTA = " + numeroMulta);
            sql.AppendLine(" ORDER BY LANC.ID_LANCAMENTO DESC");

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista != null && lista.Count > 0)
            {
                return lista[0];
            }
            return null;
        }

        public IList<LancamentoCDL> GetLancamentoIdImovelLista(int idImovel) // osvaldo
        {
            string sql = @"select * from SIATUBLU.VI_LANCAMENTO l 
                              where l.ID_ITBI =" + idImovel.ToString();
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public int RetornaQtdParPorLancamento(int idLancamento)
        {
            string sql = " SELECT COUNT(p.id_parcela) AS QTDPARCELAS " +
                         "   FROM siatublu.LANCAMENTO       L, " +
                         "        siatublu.CARNE_LANCAMENTO CL, " +
                         "        siatublu.CARNE            C, " +
                         "        siatublu.PARCELA          P " +
                         "  WHERE L.ID_LANCAMENTO = CL.ID_LANCAMENTO " +
                         "    AND CL.ID_CARNE = C.ID_CARNE " +
                         "    AND C.ID_CARNE = P.ID_CARNE " +
                         "    AND L.ID_LANCAMENTO = " + idLancamento;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("QTDPARCELAS", NHibernateUtil.Int32);

            return (int)query.UniqueResult();
        }


        public int RetornaExeParcela(int idLancamento)
        {
            string sql = @" SELECT MAX(EXTRACT(YEAR FROM p.data_vencimento)) as exercicio
                            FROM siatublu.LANCAMENTO       L,
                                 siatublu.CARNE_LANCAMENTO CL,
                                 siatublu.CARNE            C,
                                 siatublu.PARCELA          P
                           WHERE L.ID_LANCAMENTO = CL.ID_LANCAMENTO
                             AND CL.ID_CARNE = C.ID_CARNE
                             AND C.ID_CARNE = P.ID_CARNE
                             AND L.ID_LANCAMENTO = " + idLancamento;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("exercicio", NHibernateUtil.Int32);

            return (int)query.UniqueResult();
        }

        public String RetornaDataVenPrimeiraParcela(int idLancamento)
        {
            string sql = @" SELECT to_char(p.data_vencimento) as DATAVENCIMENTO 
                          FROM siatublu.LANCAMENTO       L, 
                               siatublu.CARNE_LANCAMENTO CL, 
                               siatublu.CARNE            C, 
                               siatublu.PARCELA          P 
                          WHERE L.ID_LANCAMENTO = CL.ID_LANCAMENTO 
                           AND CL.ID_CARNE = C.ID_CARNE 
                           AND C.ID_CARNE = P.ID_CARNE 
                           AND L.ID_LANCAMENTO = " + idLancamento +
                           " and p.nro_parcela = 1 ";

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("DATAVENCIMENTO", NHibernateUtil.String);

            return (String)query.UniqueResult();
        }

        public LancamentoCDL GetLancamentoITBI(int idItbi)
        {
            string sql = @"SELECT L.*                         
                           FROM SIATUBLU.VI_LANCAMENTO L
                             INNER JOIN SIATUBLU.ITBI I ON I.ID_ITBI = L.ID_ITBI AND L.ID_LANCAMENTO_SITUACAO = 1
                           WHERE L.ID_ITBI=" + idItbi.ToString() +
                          " and l.ID_LANCAMENTO_SITUACAO = 1";
            IQuery query = this.CurrentSession.
                 CreateSQLQuery(sql.ToString()).
                 AddEntity(typeof(LancamentoCDL));
            return query.UniqueResult<LancamentoCDL>();
        }
        public IList<LancamentoCDL> RetornaLancamentosProcon(int idPessoa)
        {
            string sql = @"SELECT L.*
                           FROM SIATUBLU.VI_LANCAMENTO L
                           WHERE L.ID_TRIBUTO = 170
                               AND L.ID_PESSOA = " + idPessoa.ToString() +
                           @" AND L.ID_LANCAMENTO_SITUACAO = 1";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        /// <summary>
        /// Retona os lanlamentos da pessoa e de todos os processos em que ela tem permissão
        /// </summary>
        /// <param name="idPessoa"> Pessoa Logada</param>
        /// <returns></returns>
        public IList<LancamentoCDL> RetornaLancProcessoFAEMA(int idPessoa)
        {
            string sql = @"SELECT L.*
                           FROM SIATUBLU.VI_LANCAMENTO L
                           WHERE L.ID_TRIBUTO IN (172, 170, 386)
                               AND L.ID_PESSOA = " + idPessoa.ToString() +
                           @" AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                            UNION ALL
                            SELECT L.*
                              FROM SIATUBLU.VI_LANCAMENTO L
                             INNER JOIN FEESC.GN_LANCAMENTO_PROCESSO GLP
                                ON GLP.ID_LANCAMENTO = L.ID_LANCAMENTO
                             INNER JOIN FEESC.GN_PERMISSAO_VISUALIZACAO_PROC GPV
                                ON GPV.ID_GN_PROCESSO = GLP.ID_GN_PROCESSO
                               AND GPV.ID_PESSOA = " + idPessoa.ToString() +
                            @" WHERE L.ID_TRIBUTO IN (172, 170, 386)
                               AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public LancamentoCDL RetornaLancamentoPorProcesso(int idProcesso)
        {
            string sql = "select * from siatublu.vi_lancamento where id_processo = " + idProcesso;

            return ExecutaSqlQueryUniqueResultEntity(sql);
        }

        public IList<LancamentoCDL> GetLancamentosMultaFAEMAMultaDA(int idPessoa)
        {
            string sql = String.Format(@"SELECT L.* 
                                         FROM SIATUBLU.VI_LANCAMENTO L 
                                         WHERE L.ID_TRIBUTO IN (168,169) 
                                         AND L.ID_LANCAMENTO_SITUACAO = 1
                                         AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                                         AND L.ID_PESSOA= " + idPessoa.ToString());

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public IList<LancamentoCDL> GetLancamentosISSDAPessoa(int idPessoa)
        {
            //if (DateTime.Now.Date.Month <= 04)
            //{
            //verifica de pessoa esta em DA
            if (GetLancamentosISSDAExercicioAnterior(idPessoa) != null)
            {
                string sqlDa = String.Format(@"select l.*
                                                   from siatublu.vi_lancamento l
                                                   WHERE L.ID_TRIBUTO = 4                                           
                                                         AND L.ID_LANCAMENTO_SITUACAO = 1
                                                         AND L.ID_PESSOA = " + idPessoa.ToString() +
                                                     @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 1)
                                                   UNION 
                                                   select l.*
                                                   from siatublu.vi_lancamento l
                                                   WHERE L.ID_TRIBUTO = 4                                           
                                                         AND L.ID_LANCAMENTO_SITUACAO = 2
                                                         AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 2
                                                         AND L.ID_PESSOA =  " + idPessoa.ToString() +
                                                     @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 1)
                                                         ORDER BY 3 DESC ");

                IQuery query = this.CurrentSession.CreateSQLQuery(sqlDa.ToString()).AddEntity(typeof(LancamentoCDL));

                IList<LancamentoCDL> lista = query.List<LancamentoCDL>();

                if (lista.Count > 0)
                    return lista;
                else return null;
            }
            else return null;
            //}
            //else return null;

        }
        public IList<LancamentoCDL> GetLancamentosISSPessoa(int idPessoa)
        {
            IList<LancamentoCDL> lista = new List<LancamentoCDL>();
            string sql = String.Format(@"select l.*
                                         from siatublu.vi_lancamento l
                                         WHERE L.ID_TRIBUTO = 3
                                           AND L.ID_ORIGEM_LANCAMENTO = 1
                                           AND L.ID_LANCAMENTO_SITUACAO = 1
                                           AND L.ID_PESSOA = " + idPessoa.ToString() +
                                           @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 5)
                                         UNION 
                                         select l.*
                                          from siatublu.vi_lancamento l
                                         WHERE L.ID_TRIBUTO = 3
                                           AND L.ID_ORIGEM_LANCAMENTO = 1
                                           AND L.ID_LANCAMENTO_SITUACAO = 2
                                           AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 2
                                           AND L.ID_PESSOA =  " + idPessoa.ToString() +
                                           @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 5)
                                            ORDER BY 3 DESC ");

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));
            IList<LancamentoCDL> lista1 = query.List<LancamentoCDL>();
            if (lista1.Count > 0)
                lista.Add(lista1[0]);
            //verifica se no exercicio anterior esta em DA e pago
            IList<LancamentoCDL> listaAux = GetLancamentosISSDAPessoa(idPessoa);
            if (listaAux != null)
                lista.Add(listaAux[0]);
            else if (lista1.Count > 1)
                lista.Add(lista1[1]);

            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public IList<LancamentoCDL> GetLancamentosISSDAExercicioAnterior(int idPessoa)
        {
            string sql = String.Format(@"select l.*
                                         from siatublu.vi_lancamento l
                                         WHERE L.ID_TRIBUTO = 3
                                           AND L.ID_ORIGEM_LANCAMENTO = 1
                                           AND L.ID_LANCAMENTO_SITUACAO = 2
                                           AND L.ID_LANCAMENTO_SITUACAO_MOTIVO = 11
                                           AND L.ID_PESSOA = " + idPessoa.ToString() +
                                           @" AND L.EXERCICIO >= (EXTRACT(YEAR FROM SYSDATE) - 1)
                                         ORDER BY 3 DESC");


            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> lista = query.List<LancamentoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;

        }

        public void CancelaLancamentoSIATU(int idAlvaraSanitario,
                                           int idLicencaTransporte,
                                           int idAutorizacaoVacinacao,
                                           DateTime dataParecer,
                                           string Observacao)
        {
            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
            ITransaction transc = CurrentSession.BeginTransaction();
            try
            {
                if (idAlvaraSanitario > 0)
                {
                    AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlvaraSanitario);
                    IList<AlvaraSanitarioLancamentoCDL> lancAlvara = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosAlvara(alvara);
                    if (lancAlvara.Count > 0)
                    {
                        Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                        foreach (AlvaraSanitarioLancamentoCDL lanc in lancAlvara)
                        {
                            CancelaLancamentoSIATU(DateTime.Now,
                                null, null,
                                Observacao,
                                lanc.Lancamento.Id,
                                2, 161,//INATIVO/ISENÇÃO VISA
                                alvara.Processo.Id,
                                int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                                transc);
                        }
                    }
                }
                else
                    if (idLicencaTransporte > 0)
                    {
                        LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(idLicencaTransporte);
                        IList<AlvaraSanitarioLancamentoCDL> lancLicenca = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentosLicenca(licenca);
                        if (lancLicenca.Count > 0)
                        {
                            Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                            foreach (AlvaraSanitarioLancamentoCDL lanc in lancLicenca)
                            {
                                CancelaLancamentoSIATU(DateTime.Now,
                                null, null,
                                Observacao,
                                lanc.Lancamento.Id,
                                2, 161,//INATIVO/ISENÇÃO VISA
                                licenca.Processo.Id,
                                int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                                transc);
                            }
                        }
                    }
                    else
                        if (idAutorizacaoVacinacao > 0)
                        {
                            VsAutorizacaoVacinacaoCDL autorizacao = Singleton<VsAutorizacaoVacinacaoBLL>.Instance.SelectByKey(idAutorizacaoVacinacao);
                            LancamentoCDL lanc = Singleton<LancamentoBLL>.Instance.RetornaLancamentoPorProcesso(autorizacao.Processo.Id);
                            if (lanc != null)
                            {
                                Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                                CancelaLancamentoSIATU(DateTime.Now,
                                null, null,
                                Observacao,
                                lanc.Id,
                                2, 161,//INATIVO/ISENÇÃO VISA
                                autorizacao.Processo.Id,
                                int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu.ToString()),
                                transc);
                            }
                        }
                        else
                            throw new Exception("Nenhum Alvará ou Licença de transporete selecionada.");
                transc.Commit();
            }
            catch (Exception e)
            {
                transc.Rollback();
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public bool CancelaLancamentoBICIM(DateTime pDataOcorrencia,
                                           DateTime? pDataInicio,
                                           DateTime? PDataFim,
                                           string pObservacao,
                                           int pIdLancamento,
                                           int pIdLancSituacao,
                                           int pIdLancSituacaoMotivo,
                                           int pIdProcesso, 
                                           int pidUsuario,
                                           ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.CancelaLancamentoSIATU";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "pDataOcorrencia";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataOcorrencia;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pDataInicio";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (pDataInicio != null)
                param.Value = pDataInicio;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataFim";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (PDataFim != null)
                param.Value = PDataFim;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pObservacao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = pObservacao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacao";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacaoMotivo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacaoMotivo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdProcesso";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = null;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pidUsuario";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pidUsuario;
            command.Parameters.Add(param);

            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "pError";
            paramErro.DbType = DbType.String;
            paramErro.Size = 1000;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);

            command.ExecuteNonQuery();

            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            return true;
        }

        public bool CancelaLancamentoSIATU(DateTime pDataOcorrencia,
                                           DateTime? pDataInicio,
                                           DateTime? PDataFim,
                                           string pObservacao,
                                           int pIdLancamento,
                                           int pIdLancSituacao,
                                           int pIdLancSituacaoMotivo,
                                           int pIdProcesso,
                                           int pidUsuario,
                                           ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.CancelaLancamentoSIATU";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "pDataOcorrencia";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataOcorrencia;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pDataInicio";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (pDataInicio != null)
                param.Value = pDataInicio;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataFim";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            if (PDataFim != null)
                param.Value = PDataFim;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pObservacao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = pObservacao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacao";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancSituacaoMotivo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancSituacaoMotivo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdProcesso";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pidUsuario";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pidUsuario;
            command.Parameters.Add(param);

            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "pError";
            paramErro.DbType = DbType.String;
            paramErro.Size = 1000;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);

            command.ExecuteNonQuery();

            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            return true;
        }

        public void GeraLancamentoAlvara(int exercicio, DateTime dataVencimento, DateTime dataLancamento, int idPessoa, ITransaction trans)
        {
            var command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();

            if (trans != null)
                trans.Enlist(command);

            command.CommandText = "SIATUBLU.PK_ISS_TLL.LANCAMENTO_MOBILIARIO_PORTAL";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PDATAVENCPRIM";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dataVencimento.ToString("dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDATALANCAMENTO";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dataLancamento.ToString("dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PEXERCICIO";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIDPESSOA";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }

        public int GeraLancamentoSiatu(DateTime dataEmissao, int exercicio, double valorLancamento,
                 int idPessoa, int idProcesso, int idTributo, ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.gera_lancamento_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_data_emissao";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = dataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_exercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor_lancamento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valorLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_pessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_processo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (idProcesso > 0)
            {
                param.Value = idProcesso;
            }
            else
            {
                param.Value = DBNull.Value;
            }
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_tributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTributo;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "r_id_lancamento";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            param = command.CreateParameter();
            param.ParameterName = "v_id_multa";
            param.DbType = DbType.Int32;
            param.Value = DBNull.Value;
            param.Direction = ParameterDirection.Input;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }

        /// <summary>
        /// Override do método de geração de lançamento, adicionado o parâmetro idMulta
        /// Autor: Diego Paulin
        /// </summary>
        /// <param name="dataEmissao"></param>
        /// <param name="exercicio"></param>
        /// <param name="valorLancamento"></param>
        /// <param name="idPessoa"></param>
        /// <param name="idProcesso"></param>
        /// <param name="idTributo"></param>
        /// <param name="idMulta"></param>
        /// <param name="transc"></param>
        /// <returns></returns>
        public int GeraLancamentoSiatu(DateTime dataEmissao, int exercicio, double valorLancamento,
                 int idPessoa, int idProcesso, int idTributo, int idMulta, ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.gera_lancamento_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_data_emissao";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = dataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_exercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor_lancamento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valorLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_pessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_processo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_tributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTributo;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "r_id_lancamento";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            param = command.CreateParameter();
            param.ParameterName = "v_id_multa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idMulta;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }
        /// <summary>
        /// Override do método de geração de lançamento, adicionado o parâmetro idTribTxDiversa
        /// Autor: Diego Paulin
        /// </summary>
        /// <param name="dataEmissao"></param>
        /// <param name="exercicio"></param>
        /// <param name="valorLancamento"></param>
        /// <param name="idPessoa"></param>
        /// <param name="idProcesso"></param>
        /// <param name="idTributo"></param>
        /// <param name="idMulta"></param>
        /// <param name="idTribTxDiversa"></param>
        /// <param name="transc"></param>
        /// <returns></returns>
        public int GeraLancamentoSiatu(DateTime dataEmissao, int exercicio, double valorLancamento,
                 int idPessoa, int idProcesso, int idTributo, int idMulta, int idTribTxDiversa, ITransaction transc)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "pk_feesc.gera_lancamento";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_data_emissao";
            param.DbType = DbType.DateTime;
            param.Direction = ParameterDirection.Input;
            param.Value = dataEmissao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_exercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = exercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor_lancamento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valorLancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_pessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_processo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_tributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTributo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_trib_tx_diversa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idTribTxDiversa;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "r_id_lancamento";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            param = command.CreateParameter();
            param.ParameterName = "v_id_multa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (idMulta == 0)
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }


        public void GeraLancamentoComponenteVisa(int lancamento, double valor, double percentual,
                    string descricao, int idReceita, ITransaction transc)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();

            if (transc != null)
                transc.Enlist(command);

            command.CommandText = "pk_feesc.gera_lancto_componente_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "v_id_lancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = lancamento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_valor";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = valor;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_percentual";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = percentual;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_descricao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            if (descricao.Length > 100)
                descricao = descricao.Substring(0, 99);
            param.Value = descricao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "v_id_receita_conta";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idReceita;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }


        public IList<LancamentoCDL> GetLancamentoImovel(int idImovel)
        {

            ViImovelCDL imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());
            LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Imovel", imovel));
            criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
            criteria.AddOrder(Order.Desc("DataEmissao"));
            IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;

        }

        public LancamentoCDL GetLancamentoPorImovel(int idImovel)
        {

            string sql = @"select i.id_itbi
                              from siatublu.lancamento l, siatublu.itbi i
                             where l.id_itbi = i.id_itbi
                               and l.id_lancamento = " + idImovel;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(LancamentoCDL));

            LancamentoCDL lista = query.UniqueResult<LancamentoCDL>();

            return lista;

        }

        public IList<LancamentoCDL> GetLancamentoPessoaVisa(int idPessoa)
        {

            ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
            LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO
            //TRIBUTO VIGILANCIA SANITARIA
            TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(89);
            TributoCDL tributo1 = Singleton<TributoBLL>.Instance.SelectByKey(21);
            TributoCDL tributo2 = Singleton<TributoBLL>.Instance.SelectByKey(247);
            TributoCDL tributo3 = Singleton<TributoBLL>.Instance.SelectByKey(172);
            List<TributoCDL> trib = new List<TributoCDL>();
            trib.Add(tributo);
            trib.Add(tributo1);
            trib.Add(tributo2);
            trib.Add(tributo3);
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Pessoa", pessoa));
            criteria.Add(Expression.In("Tributo", trib));
            criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
            criteria.AddOrder(Order.Desc("Id"));

            IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;

        }

        public IList<LancamentoCDL> GetLancamentoPessoaFaema(int idPessoa)
        {

            ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
            LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO
            //TRIBUTO FAEMA
            TributoCDL tributo1 = Singleton<TributoBLL>.Instance.SelectByKey(21);
            TributoCDL tributo3 = Singleton<TributoBLL>.Instance.SelectByKey(172);
            List<TributoCDL> trib = new List<TributoCDL>();
            trib.Add(tributo3);
            trib.Add(tributo1);
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Pessoa", pessoa));
            criteria.Add(Expression.In("Tributo", trib));
            criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
            criteria.AddOrder(Order.Desc("Id"));

            IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;

        }


        public IList<LancamentoCDL> GetLancamentoPessoa(int idPessoa, int idTributo)
        {
            try
            {
                ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
                LancamentoSituacaoCDL lancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);//ATIVO            
                TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(idTributo);
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Eq("Pessoa", pessoa));
                criteria.Add(Expression.Eq("Tributo", tributo));
                criteria.Add(Expression.Eq("LancamentoSituacao", lancamentoSituacao));
                criteria.AddOrder(Order.Desc("Id"));
                Singleton<LancamentoBLL>.Instance.CurrentSession.Clear();
                IList<LancamentoCDL> list = criteria.List<LancamentoCDL>();
                if (list.Count > 0)
                    return list;
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }

        }


        public int GeraCarneLancamentoProdam(int idLancamento,
                                             DateTime dataVecimento,
                                             DateTime dataEmissao,
                                             String Observacao,
                                             double valor)
        {

            {

                ITransaction transacao = this.CurrentSession.BeginTransaction();
                try
                {
                    //Geração carne do lançamento

                    Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(idLancamento.ToString(),
                               dataVecimento.Date, dataEmissao, Observacao, 0, 100, Convert.ToDouble(valor), 0, 0, 0, 0,
                               Convert.ToDouble(valor), 0, idLancamento, transacao);

                    transacao.Commit();
                    return 1; //OK
                }
                catch (Exception ex)
                {
                    transacao.Rollback();
                    return 0; //Erro
                    throw new Exception(ex.Message, ex.InnerException);
                }
            }
        }


        public int GeraGuiaDoLancamento(int idLancamento,
                                          DateTime dataVecimento,
                                          DateTime dataEmissao,
                                          String Observacao,
                                          double valor)
        {

            {

                ITransaction transacao = this.CurrentSession.BeginTransaction();
                try
                {
                    //Geração 
                    Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(idLancamento.ToString(),
                              dataVecimento.Date, dataEmissao, Observacao, 0, 100, Convert.ToDouble(valor), 0, 0, 0, 0,
                              Convert.ToDouble(valor), 0, idLancamento, transacao);

                    transacao.Commit();
                    return 1; //OK
                }
                catch (Exception ex)
                {
                    transacao.Rollback();
                    return 0; //Erro
                    throw new Exception(ex.Message, ex.InnerException);
                }
            }
        }



        //Busca lancamento a partir do concurso público

        public LancamentoCDL RetornaLancamentoPorConPub(int idConcursoPublico)
        {
            string sql = @" SELECT lanc.* " +
                          "  FROM siatublu.VI_LANCAMENTO lanc " +
                          " WHERE lanc.ID_CONCURSO_PUBLICO = " + idConcursoPublico;
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(LancamentoCDL));
            return query.UniqueResult<LancamentoCDL>();
        }


        public void GeraParclancRefis(int fidLancamento,
                               int fidTributo,
                               int fidDaParcelamento,
                               double fvjuros,
                               double fvmulta,
                               double fvalorSimples,
                               double fvtotal,
                               double fAbatimento,
                            ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_GeraParclancRefis";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "fidLancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidLancamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidTributo;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidDaParcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidDaParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvjuros";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvjuros;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvmulta";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvmulta;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvalorSimples";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvalorSimples;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvtotal";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvtotal;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fAbatimento";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fAbatimento;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }


        public int GeraRefisParcelamento(int fqtdParcela,
                            double fvalorTotal,
                            DateTime fdataVenc,
                            DateTime fdataparcelamento,
                            int fidPessoa,
                            int fidTributo,
                            int fidUsuario,
                            string fNomeUsuario,
                            double fdescontoJuros,
                            double fdescontoMulta,
                            double fVlrAbatimento,
                            int idCobranca,
                            ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_GeraParcelamentoRefis";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "fqtdParcela";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fqtdParcela;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fvalorTotal";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fvalorTotal;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdataVenc";
                param.DbType = DbType.DateTime;
                param.Direction = ParameterDirection.Input;
                param.Value = fdataVenc;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdataParcelamento";
                param.DbType = DbType.DateTime;
                param.Direction = ParameterDirection.Input;
                param.Value = fdataparcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidPessoa";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidPessoa;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = fidTributo;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidUsuario";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                if (fidUsuario == 0)
                    param.Value = DBNull.Value;
                else
                    param.Value = fidUsuario;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdescontoJuros";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fdescontoJuros;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fdescontoMulta";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fdescontoMulta;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fAbatimento";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = fVlrAbatimento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fNomeUsuario";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (fNomeUsuario == null)
                    param.Value = DBNull.Value;
                else
                    param.Value = fNomeUsuario;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "fidCobranca";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idCobranca;
                command.Parameters.Add(param);

                IDbDataParameter paramRet = command.CreateParameter();
                paramRet.ParameterName = "fidDaParcelamento";
                paramRet.DbType = DbType.Int32;
                paramRet.Direction = ParameterDirection.Output;
                command.Parameters.Add(paramRet);

                command.ExecuteNonQuery();

                return int.Parse(paramRet.Value.ToString());
            }
            catch (Exception e)
            {
                return 0;
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public void AtualizaPercentualParcRefis(int idDaParcelamento, int idTributo, ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_AtualizaPercentualParcRefis";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "idDaParcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idDaParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "idTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idTributo;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();

            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public void AtualizaParcelaComSelic(int idDaParcelamento, int idTributo)
        {
            ITransaction transc = this.CurrentSession.BeginTransaction();
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_lanc_saldo.pr_atualiza_parcela_com_selic";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pIdDaParcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idDaParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pIdTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idTributo;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();
                transc.Commit();
            }
            catch (Exception ex)
            {
                transc.Rollback();
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public void ClassContabilProgem(int idLancamento, int IdReceitaConta, double pValor, ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "siatublu.pk_class_contabil.pr_ControleClassContabilProgem";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pidlancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idLancamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pidReceitaConta";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = IdReceitaConta;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pValor";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = pValor;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public int LiberaCampoAbatimento(int idUsuario)
        {
            IQuery query = ConnectionFactory.Instance().Session.GetCurrentSession().
           CreateSQLQuery("SELECT siatublu.pk_lanc_saldo.LiberaAbatimentoRenovar(?) as ok from dual")
          .AddScalar("ok", NHibernateUtil.Int32)
          .SetInt32(0, idUsuario);
            object res = query.UniqueResult();
            if (res != null)
            {
                return (int)res;
            }
            else
            {
                return 0;
            }
        }

        public string SqlRetornaCadastrosDividasDA(int idTributo, int idPessoa)
        {
            var sql = @"
                select distinct 
                       i.numero_cadastro,
                       i.id_imovel 
                  from siatublu.lancamento l,
                       siatublu.lancamento_situacao ls,
                       siatublu.lancamento_situacao_motivo lsm,
                       siatublu.PESSOA P,
                       siatublu.imovel i,
                       siatublu.pessoa pi,
                       siatublu.multa m,
                       siatublu.LANC_CONTRIBUICAO_MELHORIA lcm,
                       table(siatublu.pk_lanc_saldo.fc_retorna_valores_da(l.id_lancamento,
                                                                           l.id_tributo,
                                                                           trunc(sysdate))) t
                 where l.id_lancamento_situacao = ls.id_lancamento_situacao
                   and l.id_lancamento_situacao_motivo = lsm.id_lancamento_situacao_motivo
                   and l.id_tributo = " + idTributo + @"
                   and l.id_pessoa = p.id_pessoa(+)
                   and l.id_imovel = i.id_imovel(+)
                   and i.id_pessoa_propriet_direito = pi.id_pessoa(+)
                   and p.id_pessoa = m.id_multa(+)
                   and LCM.ID_LANC_CONTRIBUICAO_MELHORIA(+) = L.ID_LANC_CONTRIBUICAO_MELHORIA
                   and ((p.id_pessoa = " + idPessoa + @") or (pi.id_pessoa = " + idPessoa + @"))
                   and l.ID_LANCAMENTO_SITUACAO = 1
                   and l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                   and (((l.ID_LANCAMENTO_SITUACAO = 1) AND
                       (l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1)) or
                       (l.id_lancamento in
                       (select distinct l.id_lancamento
                            from siatublu.lancamento l, siatublu.da_parc_lanc dl, siatublu.da_parcelamento p
                           where l.id_lancamento = dl.id_lancamento
                             and dl.id_da_parcelamento = p.id_da_parcelamento
                             and (p.id_tipo_parcelamento = 1)
                             and p.data_geracao < TO_DATE('28/03/2002', 'DD/MM/YYYY'))))
                   AND (NOT EXISTS
                        (SELECT 0
                           FROM siatublu.DA_PARCELAMENTO P, siatublu.DA_PARC_LANC DP
                          WHERE P.ID_DA_PARCELAMENTO = DP.ID_DA_PARCELAMENTO
                            AND L.ID_LANCAMENTO = DP.ID_LANCAMENTO
                            AND P.ID_DA_PARC_SITUACAO != 4
                            AND P.ID_TIPO_PARCELAMENTO NOT IN (3, 5)
                            AND p.DATA_GERACAO > TO_DATE('28/03/2002', 'DD/MM/YYYY')))";
            return sql;
        }


        public string SqlRetornaLancamentosCadastroDividasDA(int idTributo, int idPessoa, int idImovel)
        {
            var sql = @"
                    select i.numero_cadastro,
                           (m.numero_multa || '/' || m.exercicio) nro_multa,
                           (LCM.NUMERO_EDITAL || '/' || LCM.EXERCICIO_EDITAL) nro_edital,
                           t.notificacao,
                           l.id_lancamento,
                           l.exercicio,
                           t.principal,
                           t.principal_atualizado,
                           t.juros,
                           t.multa,
                           t.correcao,
                           t.desconto,
                           t.total,
                           t.subtotal,
                           t.data_emissao,
                           ls.descricao situacao,
                           lsm.descricao motivo,
                           i.id_imovel
                      from siatublu.lancamento l,
                           siatublu.lancamento_situacao ls,
                           siatublu.lancamento_situacao_motivo lsm,
                           siatublu.PESSOA P,
                           siatublu.imovel i,
                           siatublu.pessoa pi,
                           siatublu.multa m,
                           siatublu.LANC_CONTRIBUICAO_MELHORIA lcm,
                           table(siatublu.pk_lanc_saldo.fc_retorna_valores_da(l.id_lancamento,
                                                                               l.id_tributo,
                                                                               trunc(sysdate))) t
                     where l.id_lancamento_situacao = ls.id_lancamento_situacao
                       and l.id_lancamento_situacao_motivo = lsm.id_lancamento_situacao_motivo
                       and l.id_tributo = " + idTributo + @"
                       and l.id_pessoa = p.id_pessoa(+)
                       and l.id_imovel = i.id_imovel(+)
                       and i.id_pessoa_propriet_direito = pi.id_pessoa(+)
                       and p.id_pessoa = m.id_multa(+)
                       and LCM.ID_LANC_CONTRIBUICAO_MELHORIA(+) = L.ID_LANC_CONTRIBUICAO_MELHORIA
                       and ((p.id_pessoa = " + idPessoa + @") or (pi.id_pessoa = " + idPessoa + @"))
                       and l.ID_LANCAMENTO_SITUACAO = 1
                       and l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1
                       and (((l.ID_LANCAMENTO_SITUACAO = 1) AND
                           (l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1)) or
                           (l.id_lancamento in
                           (select distinct l.id_lancamento
                                from siatublu.lancamento l, siatublu.da_parc_lanc dl, siatublu.da_parcelamento p
                               where l.id_lancamento = dl.id_lancamento
                                 and dl.id_da_parcelamento = p.id_da_parcelamento
                                 and (p.id_tipo_parcelamento = 1)
                                 and p.data_geracao < TO_DATE('28/03/2002', 'DD/MM/YYYY'))))
                       AND (NOT EXISTS
                            (SELECT 0
                               FROM siatublu.DA_PARCELAMENTO P, siatublu.DA_PARC_LANC DP
                              WHERE P.ID_DA_PARCELAMENTO = DP.ID_DA_PARCELAMENTO
                                AND L.ID_LANCAMENTO = DP.ID_LANCAMENTO
                                AND P.ID_DA_PARC_SITUACAO != 4
                                AND P.ID_TIPO_PARCELAMENTO NOT IN (3, 5)
                                AND p.DATA_GERACAO > TO_DATE('28/03/2002', 'DD/MM/YYYY')))";
            if (idImovel > 0)
            {
                sql += " and i.id_imovel = " + idImovel;
            }
            sql += " order by l.exercicio";
            return sql;
        }



        public string SqlRetornaParcelamentoDividasDA(int idTributo, int idPessoa)
        {
            var sql = @"select * from siatublu.VI_PARC_DA_ABERTO_PESSOA v
                      where v.id_tipo_parcelamento <> 5 and v.id_pessoa = " + idPessoa + @"
                       and v.id_tributo = " + idTributo;
            return sql;
        }

        public string SqlRetornaParcelamentoDividasIssHomologado(int idTributo, int idPessoa)
        {
            var sql = @"select * from siatublu.VI_PARC_ISS_HOMOLOG_ABERTO v
                      where v.id_tipo_parcelamento <> 5 and v.id_pessoa = " + idPessoa + @"
                       and v.id_tributo = " + idTributo;
            return sql;
        }

        public LancamentoCDL RetornaLancamentosPorItbi(int idItbi)
        {
            string sql = @"select l.* from siatublu.itbi i, siatublu.vi_lancamento l
                           where i.id_itbi = l.id_itbi
                           and l.ID_LANCAMENTO_SITUACAO_MOTIVO = 1 
                           and  i.id_itbi =  " + idItbi;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(LancamentoCDL));

            return query.UniqueResult<LancamentoCDL>();
        }

        public SituacaoMotivoLancamento GetSituacaoMotivoLancamentoByGnProcesso(int idGnProcesso)
        {
            string sql = @"select unique (case when 
                            l.id_lancamento_situacao = 1 
                            and l.id_lancamento_situacao_motivo = 1 then
                                0
                            when 
                            l.id_lancamento_situacao = 2 
                            and l.id_lancamento_situacao_motivo = 2 then
                                1
                             when
                             l.id_lancamento_situacao = 2 
                             and l.id_lancamento_situacao_motivo = 4 then
                                2
                            end) situacao_pagamento
                                from gn_processo gp
                                inner join siatublu.lancamento l 
                                on l.id_processo = gp.id_processo
                                where gp.id = " + idGnProcesso;
            IQuery consulta = CurrentSession.CreateSQLQuery(sql);
            object situacao = consulta.UniqueResult();
            if (situacao == null)
            {
                return SituacaoMotivoLancamento.NaoEncontrado;
            }
            return (SituacaoMotivoLancamento)int.Parse(situacao.ToString());
        }

        public bool ExisteLancamentoSituacaoMotivoPorProcesso(int idGnProcesso, int idSituacao, int idMotivo)
        {
            string sql = string.Format(@"select count(glp.id) From gn_lancamento_processo glp
                                inner join siatublu.lancamento l
                                on l.id_lancamento = glp.id_lancamento
                                where glp.id_gn_processo = {0}
                                and l.id_lancamento_situacao = {1}
                                and l.id_lancamento_situacao_motivo = {2}", idGnProcesso, idSituacao, idMotivo);
            return Convert.ToInt32(CurrentSession.CreateSQLQuery(sql).UniqueResult()) > 0;
        }

        /// <summary>
        /// Retona o primeiro lancamento para identificar o tributo e a pessoa.
        /// </summary>
        /// <param name="pidIMultaParcelamento"></param>
        /// <returns></returns>
        public LancamentoCDL GetLancamentoMultaParcelamento(int pidIMultaParcelamento)
        {
            LancamentoCDL lancamento = null;
            string sql = string.Format(@"select unique l.*
                                           from siatublu.vi_lancamento l
                                          inner join siatublu.MULTA_PARC_LANC mpl
                                             on mpl.ID_LANCAMENTO = l.ID_LANCAMENTO
                                          inner join siatublu.parcela p
                                             on p.ID_MULTA_PARCELAMENTO = mpl.ID_MULTA_PARCELAMENTO
                                          where mpl.id_multa_parcelamento = {0}", pidIMultaParcelamento);
            try
            {
                lancamento = ExecutaSqlQuery(sql)[0];
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
            return lancamento;
        }


        public void PrCancelaLancClassContabil(int idLancamento, ITransaction transaction)
        {
            var command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transaction != null)
                transaction.Enlist(command);
            command.CommandText = "siatublu.PK_CLASS_CONTABIL.PR_CANCELA_LANC_CLASS_CONTABIL";
            command.CommandType = CommandType.StoredProcedure;

            var paramLancamento = command.CreateParameter();
            paramLancamento.ParameterName = "pidlancamento";
            paramLancamento.DbType = DbType.Int32;
            paramLancamento.Direction = ParameterDirection.Input;
            paramLancamento.Value = idLancamento;
            command.Parameters.Add(paramLancamento);

            var paramTipooper = command.CreateParameter();
            paramTipooper.ParameterName = "ptipooper";
            paramTipooper.DbType = DbType.Int32;
            paramTipooper.Direction = ParameterDirection.Input;
            paramTipooper.Value = 4;
            command.Parameters.Add(paramTipooper);

            var paramTagTela = command.CreateParameter();
            paramTagTela.ParameterName = "tag_tela";
            paramTagTela.DbType = DbType.String;
            paramTagTela.Value = "DividasDA.aspx";
            paramTagTela.Direction = ParameterDirection.Input;
            command.Parameters.Add(paramTagTela);

            command.ExecuteNonQuery();
        }

        public void PrCancelaClassContabil(int idLancamento, ITransaction transaction)
        {
            var command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transaction != null)
                transaction.Enlist(command);
            command.CommandText = "siatublu.PK_CLASS_CONTABIL.PR_CANCELA_CLASS_CONTABIL";
            command.CommandType = CommandType.StoredProcedure;

            var paramLancamento = command.CreateParameter();
            paramLancamento.ParameterName = "pidlancamento";
            paramLancamento.DbType = DbType.Int32;
            paramLancamento.Direction = ParameterDirection.Input;
            paramLancamento.Value = idLancamento;
            command.Parameters.Add(paramLancamento);

            var paramTipooper = command.CreateParameter();
            paramTipooper.ParameterName = "ptipooper";
            paramTipooper.DbType = DbType.Int32;
            paramTipooper.Direction = ParameterDirection.Input;
            paramTipooper.Value = 4;
            command.Parameters.Add(paramTipooper);

            command.ExecuteNonQuery();
        }


    }

    public enum SituacaoMotivoLancamento
    {
        AtivoEmAberto = 0,
        InativoPaga = 1,
        InativoCancelada = 2,
        NaoEncontrado = 3
    }
}