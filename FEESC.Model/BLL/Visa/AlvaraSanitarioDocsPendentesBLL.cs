using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.BLL;
using NHibernate;
using System.Diagnostics;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Fluxo;
using System.Web.Security;

namespace FEESC.Model.BLL.Visa
{
    public class AlvaraSanitarioDocsPendentesBLL : GenericBLL<AlvaraSanitarioDocsPendentesCDL>
    {
        /// <summary>
        /// Retorna uma lista com os alvarás que estão com documentos pendentes.
        /// É utilizado pela página Processos do Coordenador.
        /// </summary>
        /// <returns></returns>
        public IList<AlvaraSanitarioDocsPendentesCDL> RetornaAlvarasDocumentoPendente(bool somenteDocPendente, int idBairro, int idSetor, int idFiscal, bool somenteDocAguardAnalise, bool somenteNaoEnviadoParaFiscais)
        {
            var sql = @"
                        select  a.id,
                                a.data_validade,
                                a.exercicio,
                                a.numero_alvara,
                                a.data_emissao,
                                a.data_peticao,
                                a.razao_social,
                                a.id_processo,
                                p.numero,
                                p.exercicio,
                                pe.cpf_cnpj,
                                pe.cmc,
                                initcap(tp.nome),
                                documentacao_pendente,
                                vads.id_setor
                        from    vs_alvara_sanitario a
                        inner join siatublu.processo p on p.id_processo = a.id_processo
                        inner join vs_tipo_processo tp on tp.id = a.id_tipo_processo
                        inner join siatublu.pessoa pe on pe.id_pessoa = a.id_pessoa
                        inner join vs_analise_documentacao vad on vad.id_processo = a.id_processo
                        inner join vs_analise_doc_setor vads on vads.id_analise_documentacao = vad.id
                        where   a.ativo = 'S'
                        and     vads.id_setor = " + idSetor;
            

            if (idBairro > 0)
            {
                sql += " and a.id_bairro = " + idBairro;
            }

            if (somenteDocAguardAnalise)
            {
                sql += @"
                    and   (
                        select  count(*)
                        from    vs_doc_processo doc
                        where   doc.id_processo = p.id_processo
                        and     exists (
                                    select  1
                                    from    vs_doc_processo_upload x
                                    where   x.id_doc_processo = doc.id
                                    and     x.descricao_deferido is null
                                    and     nvl(x.deferido, 0) = 0)
                    ) > 0 ";
            }

            if (somenteNaoEnviadoParaFiscais)
            {
                sql += @" and not exists(
                                    select 1  
                                    from VS_ALVARA_SANITARIO_ANALISE x 
                                    where a.id = x.id_alvara_sanitario) ";
            }

            /*if (somenteDocPendente)
                sql += @" 
                    and     a.data_emissao is null 
                    and     nvl(a.documentacao_pendente, 1) = 1 ";
             * 
            if (idFiscal > 0 && !somenteNaoEnviadoParaFiscais)
            {
                sql += @" and exists(
                                  select 1
                                  from VS_ALVARA_SANITARIO_ANALISE x
                                  where a.id = x.id_alvara_sanitario
                                  and x.id_fiscal = " + idFiscal + ") ";
            }
            */

            sql += " order by a.data_peticao ";

            var list = CurrentSession.CreateSQLQuery(sql).List();
            var ret = new List<AlvaraSanitarioDocsPendentesCDL>();

            foreach (object[] row in list)
            {
                var alv = new AlvaraSanitarioDocsPendentesCDL();
                alv.Id = int.Parse(row[0].ToString());
                if (row[1] != null)
                    alv.DataValidade = DateTime.Parse(row[1].ToString());
                alv.Exercicio = int.Parse(row[2].ToString());
                alv.NumeroAlvara = int.Parse(row[3].ToString());
                if (row[4] != null)
                    alv.DataEmissao = DateTime.Parse(row[4].ToString());
                if (row[5] != null)
                    alv.DataPeticao = DateTime.Parse(row[5].ToString());
                alv.RazaoSocial = row[6].ToString();

                var proc = new ProcessoCDL();
                proc.Id = int.Parse(row[7].ToString());
                proc.Numero = int.Parse(row[8].ToString());
                proc.Exercicio = int.Parse(row[9].ToString());

                alv.Processo = proc;

                if (row[10] != null)
                    alv.CpfCnpj = row[10].ToString();
                if (row[11] != null)
                    alv.Cmc = row[11].ToString();

                if (row[12] != null)
                    alv.TipoProcesso = row[12].ToString();

                alv.DocumentacaoPendente = row[13] == null || int.Parse(row[13].ToString()) == 1;
                alv.IdSetor = int.Parse(row[14].ToString());

                ret.Add(alv);
            }

            return ret;
        }

        /// <summary>
        /// Este método foi feito em especial para a página Documentos Pendentes, pois ela não
        /// passa todos os parâmetros, então foi tratado para ter um método adaptado para a mesma.
        /// </summary>
        /// <param name="somenteDocPendente"></param>
        /// <param name="idBairro"></param>
        /// <param name="idSetor"></param>
        /// <param name="somenteDocAguardAnalise"></param>
        /// <returns></returns>
        public IList<AlvaraSanitarioDocsPendentesCDL> RetornaAlvarasDocumentoPendente(bool somenteDocPendente, int idBairro, int idSetor, bool somenteDocAguardAnalise)
        {
            return RetornaAlvarasDocumentoPendente(somenteDocAguardAnalise, idBairro, idSetor, 0, somenteDocAguardAnalise, false);
        }

        public bool VerificaSePodeConcluirDocumentacao(int idProcesso)
        {
            string sql = "select count(*) from vs_doc_processo a where id_processo = "+ idProcesso +" and status = 1";
            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql)) == 0;
        }

        public bool VerificaSeDocumentacaoDeferida(int idProcesso)
        {
            var documentos = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcesso(idProcesso);
            foreach (var documento in documentos)
            {
                var sql = @"
                            select  count(*)
                            from    vs_doc_processo a
                            where   a.id = " + documento.Id + @"
                            and     ((
                                    select  count(*)
                                    from    vs_doc_processo_upload
                                    where   id_doc_processo = a.id
                                    and     deferido = 1) = 1
                            or      not exists (
                                    select  1
                                    from    vs_doc_processo_upload
                                    where   id_doc_processo = a.id))";
                var ok = int.Parse(CurrentSession.CreateSQLQuery(sql).UniqueResult().ToString()) == 1;
                if (!ok)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
