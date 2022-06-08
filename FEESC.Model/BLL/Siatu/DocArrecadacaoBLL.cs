//     Versão de Tempo de Execução:2.0.50727.3082
//
//     As alterações ao arquivo poderão causar comportamento incorreto e serão perdidas se
//     o código for gerado novamente.
// </auto-generated>
//------------------------------------------------------------------------------

namespace FEESC.Model.BLL
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL;
    using NHibernate;
    using System.Data;
    using FEESC.Model.CDL.Siatu;
    using FEESC.Framework.DAL;
    using FEESC.Model.BLL.Siatu;
    using FEESC.Framework;
    using FEESC.Model.CDL.IFe;
    using FEESC.Model.BLL.IFe;
    using FEESC.Model.BLL.Siatu;
    using FEESC.Model.CDL.Visa;
    using FEESC.Model.BLL.Visa;
    using FEESC.Model;
    using System.Data.OracleClient;

    public class DocArrecadacaoBLL : GenericBLL<DocArrecadacaoCDL>
    {
        public void GeraDocArrecadacao(DateTime PDataVenc, int PIdCarne, int PIdUsuario, int PIdImovel, DateTime PDataCorrecao)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();

            command.CommandText = "siatublu.PR_ITBI_DOC_ARRECADACAO";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param = command.CreateParameter();

            param.ParameterName = "PDataVenc";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = PDataVenc.ToString("dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdCarne";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = PIdCarne;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdUsuario";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = PIdUsuario;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdImovel";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = PIdImovel;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataCorrecao";
            param.DbType = DbType.Date;
            param.Direction = ParameterDirection.Input;
            param.Value = PDataCorrecao;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }

        public DateTime DataPgtoGuia(int pIdLancamento)
        {
            String sQuery = @"select a.data_pagamento DATA
                              from SIATUBLU.doc_arrecadacao da
                               inner join SIATUBLU.arrecadacao a
                                   on a.numero_controle = da.numero_controle
                                 inner join SIATUBLU.guia_lancamento gl on gl.id_guia=da.id_guia  
                              where gl.id_lancamento = " + pIdLancamento.ToString();
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddScalar("DATA", NHibernateUtil.String);
            String data;
            if (query.UniqueResult() != null)
                data = (string)query.UniqueResult();
            else data = "Data de pagamento não localizada";
            return Convert.ToDateTime(data.ToString());
        }

        public IList<DocArrecadacaoCDL> GetDocArrecadacaoByLancamento(int idLancamento)
        {
            string sql = @"SELECT DA.*
                      FROM siatublu.LANCAMENTO L
                    INNER JOIN siatublu.CARNE_LANCAMENTO CL
                        ON CL.ID_LANCAMENTO = L.ID_LANCAMENTO
                    INNER JOIN siatublu.CARNE C
                        ON C.ID_CARNE = CL.ID_CARNE
                    INNER JOIN siatublu.PARCELA P
                        ON P.ID_CARNE = C.ID_CARNE
                    INNER JOIN siatublu.PARCELA_DOC_ARRECADACAO PDA
                        ON PDA.ID_PARCELA = P.ID_PARCELA
                    INNER JOIN siatublu.DOC_ARRECADACAO DA
                        ON DA.ID_DOC_ARRECADACAO = PDA.ID_DOC_ARRECADACAO
                    INNER JOIN siatublu.DOC_ARRECADACAO_ORIGEM DO
                        ON DO.ID_DOC_ARRECADACAO_ORIGEM = DA.ID_DOC_ARRECADACAO_ORIGEM
                      LEFT JOIN SIATUBLU.ARRECADACAO A
                        ON A.NUMERO_CONTROLE = DA.NUMERO_CONTROLE
                    WHERE l.id_lancamento = " + idLancamento;

            return CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(DocArrecadacaoCDL)).List<DocArrecadacaoCDL>();
        }

        public static DateTime NextDiaUtil(DateTime data)
        {
            if (data.DayOfWeek == DayOfWeek.Saturday)
            {
                data = data.AddDays(2);
                return NextDiaUtil(data);
            }
            else if (data.DayOfWeek == DayOfWeek.Sunday)
            {
                data = data.AddDays(1);
                return NextDiaUtil(data);
            }
            else
                return data;
        }

        public DateTime PrevDiaUtil(DateTime pdata)
        {
            string d = pdata.Date.Day.ToString() + "/" + pdata.Date.Month.ToString() + "/" + pdata.Date.Year.ToString();
            String sQuery = @"select SIATUBLU.PK_SIATU.PREV_DIA_UTIL('" + d.ToString() + "')data from dual";
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddScalar("DATA", NHibernateUtil.String);

            String data = (string)query.UniqueResult();
            return Convert.ToDateTime(data.ToString());
        }

        public DateTime NextDiaUtilSiatu(DateTime pdata)
        {
            string d = pdata.Date.Day.ToString() + "/" + pdata.Date.Month.ToString() + "/" + pdata.Date.Year.ToString();
            String sQuery = @"select SIATUBLU.PK_SIATU.NEXT_DIA_UTIL('" + d.ToString() + "')data from dual";
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddScalar("DATA", NHibernateUtil.String);

            String data = (string)query.UniqueResult();
            return Convert.ToDateTime(data.ToString());
        }
        public static double ToReal(double pVlrImposto, DateTime pDataLancamento)
        {
            String sQuery = string.Concat("select SIATUBLU.PK_SIATU.TO_REAL(", pVlrImposto.ToString().Replace(",", "."), ", '", pDataLancamento.ToString("dd/MM/yyyy"), "') VALOR from dual");
            IQuery query = ConnectionFactory.Instance().
                 Session.
                 GetCurrentSession().
                 CreateSQLQuery(sQuery)
                     .AddScalar("VALOR", NHibernateUtil.Double);

            return (double)query.UniqueResult();
        }

        public static double ToUfir(double? pVlrImposto, DateTime pDataLancamento)
        {
            String sQuery = string.Concat("select SIATUBLU.PK_SIATU.TO_UFIR(", pVlrImposto.ToString().Replace(",", "."), ", '", pDataLancamento.ToString("dd/MM/yyyy"), "') VALOR from dual");
            IQuery query = ConnectionFactory.Instance().
                 Session.
                 GetCurrentSession().
                 CreateSQLQuery(sQuery)
                     .AddScalar("VALOR", NHibernateUtil.Double);

            return (double)query.UniqueResult();
        }

        public DateTime LastDiaUtilMes(DateTime pdata)
        {
            string d = pdata.Date.Day.ToString() + "/" + pdata.Date.Month.ToString() + "/" + pdata.Date.Year.ToString();
            String sQuery = @"select SIATUBLU.PK_SIATU.LAST_DIA_UTIL_MES('" + d.ToString() + "')data from dual";
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddScalar("DATA", NHibernateUtil.String);

            String data = (string)query.UniqueResult();
            return DateTime.Parse(data.ToString());
        }

        public DateTime DiaUtilMes(DateTime pdata)
        {
            string d = pdata.Date.Day.ToString() + "/" + pdata.Date.Month.ToString() + "/" + pdata.Date.Year.ToString();
            String sQuery = @"select SIATUBLU.PK_SIATU.GET_DIA_UTIL_MES('" + d.ToString() + "')data from dual";
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddScalar("DATA", NHibernateUtil.String);

            String data = (string)query.UniqueResult();
            return DateTime.Parse(data.ToString());
        }

        public double GetReducaoJurosMulta(int qtdParcelas, int idTributo)
        {
            String sQuery = @"select REDUCAO from siatublu.PARC_REDUCAO_MULTA WHERE " + qtdParcelas.ToString() +
                " BETWEEN PARCELA_INICIAL AND PARCELA_FINAL AND EXERCICIO =  to_char(SYSDATE,'YYYY')  AND ID_TRIBUTO = " + idTributo.ToString();
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddScalar("REDUCAO", NHibernateUtil.Int32);

            double reducao = 0;
            if (query.UniqueResult() != null)
                reducao = (int)query.UniqueResult();
            return (reducao / 100);
        }

        public double GetReducaoJurosMulta(int qtdParcelas, int idTributo, int exercicio)
        {
            String sQuery = @"select REDUCAO from siatublu.PARC_REDUCAO_MULTA WHERE " + qtdParcelas.ToString() +
                " BETWEEN PARCELA_INICIAL AND PARCELA_FINAL AND EXERCICIO =  " + exercicio.ToString() + " AND ID_TRIBUTO = " + idTributo.ToString();
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sQuery)
                    .AddScalar("REDUCAO", NHibernateUtil.Int32);

            double reducao = 0;
            if (query.UniqueResult() != null)
                reducao = (int)query.UniqueResult();
            return (reducao / 100);
        }

        public DocArrecadacaoCDL RetornaMaxIdDocArrecadacaoGuiaPorIdLancamento(int idLancamento)
        {
            string sql = @"SELECT da.*
                             FROM siatublu.vi_doc_arrecadacao da
                            INNER JOIN siatublu.guia_lancamento gl
                               ON gl.id_guia = da.ID_GUIA
                            WHERE gl.id_lancamento = " + idLancamento + @"
                              and da.id_doc_arrecadacao = (select max(vd.id_doc_arrecadacao) 
                                                             from siatublu.vi_doc_arrecadacao vd
                                                            INNER JOIN siatublu.guia_lancamento sgl
                                                               ON sgl.id_guia = vd.ID_GUIA
                                                            WHERE sgl.id_lancamento = " + idLancamento + ")";

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(DocArrecadacaoCDL));

            DocArrecadacaoCDL retorno = (DocArrecadacaoCDL)query.UniqueResult<DocArrecadacaoCDL>();

            return retorno;

        }

        public DocArrecadacaoCDL RetornaDocArrecadacaoPorIdLancamento(int idLancamento)
        {
            string sql = @"select da. *
                              from siatublu.parcela p, siatublu.parcela_doc_arrecadacao pdaa, siatublu.vi_doc_arrecadacao da
                             where pdaa.id_parcela = p.id_parcela
                               and pdaa.id_parcela_doc_arrecadacao =
                                   (select max(pda.id_parcela_doc_arrecadacao)
                                      from siatublu.parcela_doc_arrecadacao pda
                                     where pda.id_parcela = p.id_parcela)
                               and pdaa.id_doc_arrecadacao = da.id_doc_arrecadacao      
                               and p.id_carne = (select c.id_carne
                       from siatublu.carne_lancamento c
                      where c.id_lancamento = " + idLancamento + ")";

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(DocArrecadacaoCDL));

            DocArrecadacaoCDL retorno = (DocArrecadacaoCDL)query.UniqueResult<DocArrecadacaoCDL>();

            return retorno;

        }

        public DocArrecadacaoCDL RetornaDocArrecadacaoPorIdLancamentoIdParcela(int idLancamento, int idParcela)
        {
            string sql = @"select da. *
                              from siatublu.parcela p, siatublu.parcela_doc_arrecadacao pdaa, siatublu.vi_doc_arrecadacao da
                             where pdaa.id_parcela = p.id_parcela
                               and pdaa.id_parcela_doc_arrecadacao =
                                   (select max(pda.id_parcela_doc_arrecadacao)
                                      from siatublu.parcela_doc_arrecadacao pda
                                     where pda.id_parcela = p.id_parcela)
                               and pdaa.id_doc_arrecadacao = da.id_doc_arrecadacao      
                               and p.id_carne = (select c.id_carne
                       from siatublu.carne_lancamento c
                      where c.id_lancamento = " + idLancamento + ") and p.id_parcela = " + idParcela;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(DocArrecadacaoCDL));

            DocArrecadacaoCDL retorno = (DocArrecadacaoCDL)query.UniqueResult<DocArrecadacaoCDL>();

            return retorno;

        }

        public IList<DocArrecadacaoCDL> RetornaListaDocArrecadacaoPorIdLancamento(int idLancamento)
        {
            string sql = @"select da. *
                              from siatublu.parcela p, siatublu.parcela_doc_arrecadacao pdaa, siatublu.vi_doc_arrecadacao da
                             where pdaa.id_parcela = p.id_parcela
                               and pdaa.id_parcela_doc_arrecadacao =
                                   (select max(pda.id_parcela_doc_arrecadacao)
                                      from siatublu.parcela_doc_arrecadacao pda
                                     where pda.id_parcela = p.id_parcela)
                               and pdaa.id_doc_arrecadacao = da.id_doc_arrecadacao      
                               and p.id_carne = (select c.id_carne
                       from siatublu.carne_lancamento c
                      where c.id_lancamento = " + idLancamento + ")";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).AddEntity(typeof(DocArrecadacaoCDL));

            IList<DocArrecadacaoCDL> lista = query.List<DocArrecadacaoCDL>();
            if (lista.Count > 0)
                return lista;
            else return null;
        }

        public IList<DocArrecadacaoCDL> RetornaDocArrecadacaoParcDA(int idParcelamento)
        {
            IList<DocArrecadacaoCDL> lista = new List<DocArrecadacaoCDL>();
            string sql = @"select doc.* from siatublu.parcela p, siatublu.parcela_doc_arrecadacao pdaa,
                            siatublu.vi_doc_arrecadacao doc, siatublu.da_parcelamento dp 
                           where p.id_da_parcelamento = dp.id_da_parcelamento
                            and p.id_parcela = pdaa.id_parcela
                            and pdaa.id_doc_arrecadacao = doc.id_doc_arrecadacao
                            and dp.id_da_parcelamento =" + idParcelamento;
            IQuery query = this.CurrentSession.CreateSQLQuery(sql.ToString()).AddEntity(typeof(DocArrecadacaoCDL));

            lista = query.List<DocArrecadacaoCDL>();
            if (lista.Count > 0)
            {
                return lista;
            }
            else
            {
                return null;
            }
        }


        public IList<DocArrecadacaoCDL> RetornaDocArrecadacaoParcItbi(int pIdItbi, int? pIdUsuarioSiatu, int pIdSistemaOrigemArrecadacao, Boolean ehRenovar)
        {
            IList<DocArrecadacaoCDL> ListDocArrec = new List<DocArrecadacaoCDL>();
            IList<ParcelaCDL> parcelas = new List<ParcelaCDL>();
            LancamentoSiatuCDL lancItbi = Singleton<LancamentoSiatuBLL>.Instance.GetLancamentoITBI(pIdItbi);
            if (ehRenovar)
            {
                parcelas = Singleton<ParcelaBLL>.Instance.GetParcelasItbiDaParcelamento(pIdItbi, lancItbi.Id);
            }
            else
            {
                parcelas = Singleton<ParcelaBLL>.Instance.GetParcelasItbiCarne(pIdItbi);
            }
            //IList<ParcelaCDL> parcelas = Singleton<ParcelaBLL>.Instance.GetParcelasItbiDaParcelamento(pIdItbi, lancItbi.Id);

            ITransaction transacao = CurrentSession.BeginTransaction();

            if (ehRenovar)
            {
                try
                {
                    foreach (ParcelaCDL parc in parcelas)
                    {
                        ListDocArrec.Add(EmitiParcelaCarne(lancItbi, parc, 3, pIdUsuarioSiatu, pIdSistemaOrigemArrecadacao, transacao, true));
                    }
                    transacao.Commit();
                    return ListDocArrec;
                }
                catch (Exception e)
                {
                    transacao.Rollback();
                    if (e.InnerException != null)
                        throw new Exception(e.InnerException.Message.ToString());
                    else
                        throw new Exception(e.Message.ToString());
                }
            }
            else
            {
                try
                {
                    foreach (ParcelaCDL parc in parcelas)
                    {
                        ListDocArrec.Add(EmitiParcelaCarne(lancItbi, parc, 2, pIdUsuarioSiatu, pIdSistemaOrigemArrecadacao, transacao, false));
                    }
                    transacao.Commit();
                    return ListDocArrec;
                }
                catch (Exception e)
                {
                    transacao.Rollback();
                    if (e.InnerException != null)
                        throw new Exception(e.InnerException.Message.ToString());
                    else
                        throw new Exception(e.Message.ToString());
                }
            }

            return ListDocArrec;

        }
        /// <summary>
        /// Método para gerar documentos de arrecadação das paracela sendo que a data 
        /// de venciemto será a data de vencimento em que a parcela foi gerada.
        /// </summary>
        /// <param name="Lancamento"></param>
        /// <param name="Parcela"></param>
        /// <param name="pTipoCarne"></param>
        /// <param name="transacao"></param>
        /// <returns></returns>
        public DocArrecadacaoCDL EmitiParcelaCarne(
                                     LancamentoSiatuCDL Lancamento,
                                     ParcelaCDL Parcela,
                                     int pTipoCarne,
                                     int? pIdUsuarioSiatu,
                                     int pIdSistemaOrigemArrecadacao,
                                     ITransaction transacao,
                                     Boolean ehRenovar)
        {
            string idDocArrecadacaoGerado = "";

            /*    if (Parcela.IdDaParcelamento == null)
                {
                    Parcela.IdDaParcelamento = Parcela.Carne.Id;
                }*/

            if (ehRenovar)
            {
                idDocArrecadacaoGerado =
                    GeraDocArrecadacao(
                                       Parcela.Id.ToString(),
                                       Parcela.DataVencimento,
                                       Parcela.IdDaParcelamento,
                    //(Parcela.IdDaParcelamento == null ? Parcela.IdDaParcelamento : Parcela.Carne.Id),
                                       Lancamento.Tributo.Id,
                                       (Lancamento.IdPessoa != null ? Lancamento.IdPessoa : 0), // nullo
                                       (Lancamento.IdImovel != null ? Lancamento.IdImovel : 0), // nullo
                                       pTipoCarne,
                                       "N",
                                       true,
                                       pIdUsuarioSiatu, // nullo
                                       0,
                                       pIdSistemaOrigemArrecadacao,
                                       transacao);
                if (int.Parse(idDocArrecadacaoGerado) > 0)
                {
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                    return doc;
                }
                else
                    return null;
            }
            else
            {
                idDocArrecadacaoGerado =
                    GeraDocArrecadacao(
                                       Parcela.Id.ToString(),
                                       Parcela.DataVencimento,
                                       Parcela.Carne.Id,
                    //(Parcela.IdDaParcelamento == null ? Parcela.IdDaParcelamento : Parcela.Carne.Id),
                                       Lancamento.Tributo.Id,
                                       (Lancamento.IdPessoa != null ? Lancamento.IdPessoa : 0), // nullo
                                       (Lancamento.IdImovel != null ? Lancamento.IdImovel : 0), // nullo
                                       pTipoCarne,
                                       "N",
                                       true,
                                       pIdUsuarioSiatu, // nullo
                                       0,
                                       pIdSistemaOrigemArrecadacao,
                                       transacao);
                if (int.Parse(idDocArrecadacaoGerado) > 0)
                {
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                    return doc;
                }
                else
                    return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdPessoa"></param>
        /// <param name="pIdTributo"></param>
        /// <param name="pIdImovel"></param>
        /// <param name="Parcela"></param>
        /// <param name="pTipoCarne"></param>
        /// <param name="pIdUsuarioSiatu"></param>
        /// <param name="pIdSistemaOrigemArrecadacao"></param>
        /// <param name="transacao"></param>
        /// <param name="ehRenovar"></param>
        /// <returns></returns>
        public DocArrecadacaoCDL EmitiParcelaMulta(
                                     int idLancamento,
                                     int idParcela,
                                     int pTipoCarne,
                                     int? pIdUsuarioSiatu,
                                     int pIdSistemaOrigemArrecadacao,
                                     ITransaction transacao,
                                     Boolean ehRenovar)
        {
            string idDocArrecadacaoGerado = "";

            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
            ParcelaCDL parcela = Singleton<ParcelaBLL>.Instance.SelectByKey(idParcela);

            idDocArrecadacaoGerado =
                GeraDocArrecadacao(
                                   parcela.Id.ToString(),
                                   parcela.DataVencimento,
                                   parcela.IdMultaParcelamento,
                                   lancamento.IdTributo,
                                   (lancamento.Pessoa != null ? lancamento.Pessoa.Id : 0),
                                   (lancamento.IdImovel.HasValue ? lancamento.IdImovel.Value : 0),
                                   pTipoCarne,
                                   "N",
                                   true,
                                   pIdUsuarioSiatu,
                                   0,
                                   pIdSistemaOrigemArrecadacao,
                                   transacao);
            if (int.Parse(idDocArrecadacaoGerado) > 0)
            {
                DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                return doc;
            }
            else
                return null;

        }

        public DocArrecadacaoCDL EmitiParcela(string pidLancamento,
                                     DateTime? pDataVenc,
                                     DateTime? pDataGeracao,
                                     string pObs,
                                     double? pVlrAbatimento,
                                     double? pPercentual,
                                     double? pVlrPrincipal,
                                     double? pCorrecaoDA,
                                     double? pJurosDA,
                                     double? pMultaDA,
                                     double? pDesconto,
                                     double? pValorTotal,
                                     double? pValorPagoFicha,
                                     int? pIdLancamento,
                                     int? pIdTributo,
                                     int? pIdPessoa, int pIdParcela, string dataposterior,
                                     int? pIdUsuarioSIATU,
                                     int pIdSistemaOrigemArrecadacao

            )
        {
            ITransaction transacao;

            bool criouNovaTransacao;

            if (CurrentSession.Transaction == null)
            {
                criouNovaTransacao = true;
                transacao = CurrentSession.BeginTransaction();
            }
            else
            {
                criouNovaTransacao = false;
                transacao = CurrentSession.Transaction;
            }

            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(pIdLancamento);
            ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(pIdParcela);

            try
            {
                string idDocArrecadacaoGerado = "";
                int tipoCarne = 0;
                string parcela = "";
                int carne = 0;
                int idTributo = 0;
                string taxasDiversas = "";
                idTributo = lancamento.Tributo.Id;

                if (lancamento.CarneLancamento.Count > 0)
                {
                    tipoCarne = 2;
                    taxasDiversas = "N";
                    parcela = parc.Id.ToString();
                    carne = parc.Carne.Id;


                    if (dataposterior != null)
                    {
                        if ((Convert.ToDateTime(dataposterior) >= DateTime.Today) && (Convert.ToDateTime(dataposterior) <= DateTime.Today.AddDays(30)))
                        {
                            pDataVenc = Convert.ToDateTime(dataposterior);
                        }
                        else
                        {
                            if (DateTime.Now.Date < parc.DataVencimento.Date)
                                pDataVenc = parc.DataVencimento.Date;
                            else
                                pDataVenc = System.DateTime.Now.Date.AddDays(30).Date;
                        }
                    }
                    else
                    {
                        if (DateTime.Now.Date < parc.DataVencimento.Date)
                            pDataVenc = parc.DataVencimento.Date;
                        else
                            pDataVenc = System.DateTime.Now.Date.AddDays(30).Date;
                    }

                    Singleton<DocArrecadacaoBLL>.Instance.CurrentSession.Clear();
                    idDocArrecadacaoGerado =
                           GeraDocArrecadacao(
                                               parcela,
                                               DocArrecadacaoBLL.NextDiaUtil(pDataVenc.Value),
                                               carne,
                                               idTributo,
                                               pIdPessoa,
                                               null,
                                               tipoCarne,//modalidade
                                               taxasDiversas,
                                               true,
                                               pIdUsuarioSIATU,
                                               0,
                                               pIdSistemaOrigemArrecadacao,
                                               transacao);

                }
                if (int.Parse(idDocArrecadacaoGerado) > 0)
                {
                    if (criouNovaTransacao)
                        transacao.Commit();
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                    return doc;
                }
                else
                    return null;
            }
            catch (Exception e)
            {
                if (criouNovaTransacao)
                    transacao.Rollback();

                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public IList<DocArrecadacaoCDL> EmitirParcelas(string pidLancamento,
                                     DateTime? pDataVenc,
                                     DateTime? pDataGeracao,
                                     string pObs,
                                     double? pVlrAbatimento,
                                     double? pPercentual,
                                     double? pVlrPrincipal,
                                     double? pCorrecaoDA,
                                     double? pJurosDA,
                                     double? pMultaDA,
                                     double? pDesconto,
                                     double? pValorTotal,
                                     double? pValorPagoFicha,
                                     int? pIdLancamento,
                                     int? pIdTributo,
                                     int? pIdPessoa, IList<int> ListapIdParcela, string dataposterior, int tipoOperacao,
                                     int? pIdUsuarioSiatu,
                                     int pIdOrigemSistemaArrecadacao)
        {
            var transacao = CurrentSession.BeginTransaction();

            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(pIdLancamento);
            // ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(pIdParcela);
            IList<DocArrecadacaoCDL> documentosGerados = new List<DocArrecadacaoCDL>();
            int tipoCarne = 0;
            int carne = 0;
            int idTributo = 0;
            string taxasDiversas = "";
            idTributo = lancamento.Tributo.Id;

            try
            {
                if (tipoOperacao == 1)//modo guia de recolhimento
                {
                    string idDocArrecadacaoGerado = "";
                    string parcela = "";

                    if (lancamento.CarneLancamento.Count > 0)
                    {
                        tipoCarne = 2;
                        taxasDiversas = "N";
                        for (int i = 0; i < ListapIdParcela.Count; i++)
                        {
                            if (i == 0)
                                parcela = ListapIdParcela[i].ToString();
                            else
                                parcela += "," + ListapIdParcela[i].ToString();
                        }

                        //parcela = parc.Id.ToString();
                        ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(ListapIdParcela[0]);
                        carne = parc.Carne.Id;


                        if (dataposterior != null)
                        {
                            if ((Convert.ToDateTime(dataposterior) >= DateTime.Today) && (Convert.ToDateTime(dataposterior) <= DateTime.Today.AddDays(30)))
                            {
                                pDataVenc = Convert.ToDateTime(dataposterior);
                            }
                            else
                            {
                                if (DateTime.Now.Date < parc.DataVencimento.Date)
                                    pDataVenc = parc.DataVencimento.Date;
                                else
                                    pDataVenc = System.DateTime.Now.Date.AddDays(30).Date;
                            }
                        }
                        else
                        {
                            if (DateTime.Now.Date < parc.DataVencimento.Date)
                                pDataVenc = parc.DataVencimento.Date;
                            else
                                pDataVenc = System.DateTime.Now.Date.AddDays(30).Date;
                        }

                        Singleton<DocArrecadacaoBLL>.Instance.CurrentSession.Clear();
                        idDocArrecadacaoGerado =
                               GeraDocArrecadacao(
                                                   parcela,
                                                   DocArrecadacaoBLL.NextDiaUtil(pDataVenc.Value),
                                                   carne,
                                                   idTributo,
                                                   pIdPessoa,
                                                   null,
                                                   tipoCarne,//modalidade
                                                   taxasDiversas,
                                                   true,
                                                   pIdUsuarioSiatu,
                                                   0,
                                                   pIdOrigemSistemaArrecadacao,
                                                   transacao);

                    }
                    if (int.Parse(idDocArrecadacaoGerado) > 0)
                    {
                        transacao.Commit();
                        DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                        documentosGerados.Add(doc);
                    }
                }
                else//modo carnê
                {
                    string idDocArrecadacaoGerado = "";
                    bool ehIssHomologado = lancamento.Tributo.Id == 16;
                    bool ehDividaAtiva = Singleton<TributoBLL>.Instance.EhDividaAtiva(lancamento.Tributo.Id);

                    if (ehIssHomologado || ehDividaAtiva || lancamento.CarneLancamento.Count > 0)
                    {
                        tipoCarne = ehIssHomologado ? 4 : ehDividaAtiva ? 3 : 2;
                        taxasDiversas = "N";
                        for (int i = 0; i < ListapIdParcela.Count; i++)
                        {
                            ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(ListapIdParcela[i]);
                            carne = ehIssHomologado ? parc.IdIssParcelamento.Value : ehDividaAtiva ? parc.IdDaParcelamento.Value : parc.Carne.Id;

                            if (dataposterior != null)
                            {
                                if ((Convert.ToDateTime(dataposterior) >= DateTime.Today) && (Convert.ToDateTime(dataposterior) <= DateTime.Today.AddDays(30)))
                                {
                                    pDataVenc = Convert.ToDateTime(dataposterior);
                                }
                                else
                                {
                                    if (DateTime.Now.Date <= parc.DataVencimento.Date)
                                        pDataVenc = parc.DataVencimento.Date;
                                    else
                                        pDataVenc = System.DateTime.Now.Date.AddDays(30).Date;
                                }
                            }
                            else if (ehIssHomologado || ehDividaAtiva)
                            {
                                pDataVenc = parc.DataVencimento.Date;
                            }
                            else
                            {
                                if (DateTime.Now.Date < parc.DataVencimento.Date)
                                    pDataVenc = parc.DataVencimento.Date;
                                else
                                    pDataVenc = System.DateTime.Now.Date.AddDays(30).Date;
                            }

                            Singleton<DocArrecadacaoBLL>.Instance.CurrentSession.Clear();
                            idDocArrecadacaoGerado =
                                   GeraDocArrecadacao(
                                                       ListapIdParcela[i].ToString(),
                                                       DocArrecadacaoBLL.NextDiaUtil(pDataVenc.Value),
                                                       carne,
                                                       idTributo,
                                                       pIdPessoa,
                                                       null,
                                                       tipoCarne,//modalidade
                                                       taxasDiversas,
                                                       true,
                                                       null,
                                                       0,
                                                       pIdOrigemSistemaArrecadacao,
                                                       transacao);


                            if (int.Parse(idDocArrecadacaoGerado) > 0)
                            {
                                DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                                documentosGerados.Add(doc);
                            }
                        }
                        transacao.Commit();
                    }
                }
                return documentosGerados;
            }
            catch (Exception e)
            {
                transacao.Rollback();
                throw e;
            }
        }

        public DocArrecadacaoCDL EmitiParcelaRefis(int idPessoa, int idParcela, int idTributo,
            int tipoCarne, int idParcelamento, bool unificado, int idUsuario, int pIdSistemaOrigemArrecadacao)
        {
            ITransaction transacao = CurrentSession.BeginTransaction();
            ParcelaCDL parc = Singleton<ParcelaBLL>.Instance.SelectByKey(idParcela);

            try
            {
                string idDocArrecadacaoGerado = "";
                DateTime pDataVenc;

                if (DateTime.Today.Date <= parc.DataVencimento.Date)
                    pDataVenc = parc.DataVencimento.Date;
                else
                    pDataVenc = LastDiaUtilMes(System.DateTime.Today.Date);


                Singleton<DocArrecadacaoBLL>.Instance.CurrentSession.Clear();
                idDocArrecadacaoGerado =
                       GeraDocArrecadacao(idParcela.ToString(),
                                           pDataVenc,
                                           idParcelamento,
                                           idTributo,
                                           idPessoa,
                                           null,
                                           tipoCarne,//modalidade
                                           "N",
                                           true,
                                           idUsuario,
                                           0,
                                           pIdSistemaOrigemArrecadacao,
                                           transacao);

                if (int.Parse(idDocArrecadacaoGerado) > 0)
                {
                    transacao.Commit();
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                    return doc;
                }
                else
                    return null;
            }
            catch (Exception e)
            {
                transacao.Rollback();
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public DocArrecadacaoCDL EmitiParcelaDA(int idPessoa, string ListaIdParcela, int idTributo, DateTime pDataVenc,
            int tipoCarne, int idParcelamento, int idUsuario, int pIdSistemaOrigemArrecadacao)
        {
            ITransaction transacao = CurrentSession.BeginTransaction();

            try
            {
                string idDocArrecadacaoGerado = "";

                Singleton<DocArrecadacaoBLL>.Instance.CurrentSession.Clear();
                idDocArrecadacaoGerado =
                       GeraDocArrecadacao(ListaIdParcela,
                                           pDataVenc,
                                           idParcelamento,
                                           idTributo,
                                           idPessoa,
                                           null,
                                           tipoCarne,//modalidade
                                           "N",
                                           true,
                                           idUsuario,
                                           0,
                                           pIdSistemaOrigemArrecadacao,
                                           transacao);

                if (int.Parse(idDocArrecadacaoGerado) > 0)
                {
                    transacao.Commit();
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                    return doc;
                }
                else
                    return null;
            }
            catch (Exception e)
            {
                transacao.Rollback();
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public DocArrecadacaoCDL EmitiGuia(string pidLancamento,
                                      DateTime? pDataVenc,
                                      DateTime? pDataGeracao,
                                      string pObs,
                                      double? pVlrAbatimento,
                                      double? pPercentual,
                                      double? pVlrPrincipal,
                                      double? pCorrecaoDA,
                                      double? pJurosDA,
                                      double? pMultaDA,
                                      double? pDesconto,
                                      double? pValorTotal,
                                      double? pValorPagoFicha,
                                      int? pIdLancamento,
                                      int? pIdTributo,
                                      int? pIdPessoa,
                                      int? pIdUsuarioSIATU,
                                      int pIdSistemaOrigemArrecadacao
                                        )
        {

            ITransaction transacao = CurrentSession.BeginTransaction();
            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(pIdLancamento);
            try
            {
                ///data vencimento do doc de arrecadacao

                string idDocArrecadacaoGerado = "";
                int tipoCarne = 0;
                string parcela = "";
                int carne = 0;
                int idTributo = 0;
                string taxasDiversas = "";
                idTributo = lancamento.Tributo.Id;
                string dia = "";
                string mes = "";
                string ano = Convert.ToString(DateTime.Today.Year);
                Int32 qtdemeses = 0;
                DateTime xDataVenc;

                if ((lancamento.CarneLancamento.Count > 0) && (lancamento.IdTributo != 170))
                {
                    tipoCarne = 2;
                    taxasDiversas = "N";
                    parcela = lancamento.CarneLancamento[0].Carne.Parcela[0].Id.ToString();
                    carne = lancamento.CarneLancamento[0].Carne.Id;
                    //Se for tributo ISS PRODAM
                    /*
                     A forma de calcular os juros do ISS é do dia 11 (primeiro dia útil após o vencimento 
                     *  da guia do mês de competência)  até o dia 10 do mês seguinte,  deixando que o contribuinte 
                     *  informe a data de previsão de pagamento ( para fins do cálculo dos juros / novo vencimento 
                     *  da guia). Sendo a taxa de juros 1%a.m., lembrando que no exercício (ano) seguinte deve
                     *  calcular a correção. Não iniciado
                     */
                    if (idTributo == 26)
                    {
                        IfIssDocCDL DocIfISS = Singleton<IfIssDocBLL>.Instance.SelectByKey(lancamento.IfIssDoc);

                        //Qtde de meses para cálculo dos juros futuros                       
                        qtdemeses = (DateTime.Today.Month - DocIfISS.DataVencimento.Date.Month) + (12 * (DateTime.Today.Year - DocIfISS.DataVencimento.Date.Year));

                        if (DocIfISS.DataVencimento >= DateTime.Today)
                        {
                            pDataVenc = DocIfISS.DataVencimento;
                        }
                        else if (qtdemeses == -1)//Se for o mesmo mês que está declarando o vencimento é para o próximo mês no dia 10 
                        {
                            mes = Convert.ToString((DocIfISS.DataVencimento.Date.Month) + 1);
                            //Altera para dia 10 segundo regra de Albio
                            dia = Convert.ToString(DocIfISS.DataVencimento.Date.Day);
                            pDataVenc = Convert.ToDateTime(dia + "/" + mes + "/" + ano);
                            //pDataVenc = DocIfISS.DataVencimento.Date.AddDays(30).Date;                            
                        }
                        else if (qtdemeses >= 1)
                        {
                            xDataVenc = DocIfISS.DataVencimento.Date.AddDays(qtdemeses * 30).Date;
                            dia = Convert.ToString(DateTime.Today.Date.Day);
                            ano = Convert.ToString(xDataVenc.Date.Year);

                            if (Convert.ToInt32(dia) > 10)
                            {
                                mes = Convert.ToString(xDataVenc.Date.AddDays(30).Month);
                                if (mes == "12")
                                {
                                    ano = Convert.ToString(xDataVenc.Date.Year + 1);
                                }
                            }
                            else
                            {
                                mes = Convert.ToString(xDataVenc.Date.Month);
                            }


                            //Altera para dia 10 segundo regra de Albio
                            dia = Convert.ToString(DocIfISS.DataVencimento.Date.Day);
                            pDataVenc = Convert.ToDateTime(dia + "/" + mes + "/" + ano);
                        }

                    }
                    else
                    {
                        if (DateTime.Now.Date < lancamento.CarneLancamento[0].Carne.Parcela[0].DataVencimento.Date)
                            pDataVenc = lancamento.CarneLancamento[0].Carne.Parcela[0].DataVencimento.Date;
                        else
                            pDataVenc = System.DateTime.Now.Date.AddDays(30).Date;

                        if (lancamento.Tributo.Id == 89)
                        {
                            AlvaraSanitarioLancamentoCDL al = new AlvaraSanitarioLancamentoCDL();
                            al.Lancamento = lancamento;
                            IList<AlvaraSanitarioLancamentoCDL> alanc = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.SelectByFilter(al);

                            if (alanc.Count > 0)
                            {
                                AlvaraSanitarioCDL alvara = new AlvaraSanitarioCDL();
                                LicencaTransporteCDL licenca = new LicencaTransporteCDL();

                                if (alanc[0].AlvaraSanitario != null)
                                    alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(alanc[0].AlvaraSanitario.Id);

                                if (alanc[0].LicencaTransporte != null)
                                    licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(alanc[0].LicencaTransporte.Id);

                                if (alvara.Pessoa != null)
                                    pDataVenc = alvara.DataPeticao;
                                else
                                    pDataVenc = licenca.DataPeticao;
                            }
                            //para lançamentos que não sejam de alvará ou licença de transporte
                            else
                                pDataVenc = lancamento.DataEmissao;
                        }
                        else if (lancamento.IdTributo == 172)
                        {
                            tipoCarne = 1;//guia de recolhimento
                            if (lancamento.DataEmissao.AddDays(30).CompareTo(DateTime.Now) <= 0)
                                pDataVenc = DateTime.Now.AddDays(1);
                            else
                                pDataVenc = lancamento.DataEmissao.AddDays(30);
                            pDataVenc = NextDiaUtilSiatu(pDataVenc.Value);
                        }
                    }
                    if ((pDataVenc.Value.Year > DateTime.Now.Year) && (lancamento.Tributo.Id == 89) || (lancamento.Exercicio > DateTime.Now.Year))
                    {
                        if (DateTime.Now.Month == 12)
                        {
                            int d = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
                            pDataVenc = Convert.ToDateTime(d + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year);
                            pDataVenc = PrevDiaUtil(pDataVenc.Value);
                        }
                    }
                    else
                        pDataVenc = DocArrecadacaoBLL.NextDiaUtil(pDataVenc.Value);

                    Singleton<DocArrecadacaoBLL>.Instance.CurrentSession.Clear();
                    idDocArrecadacaoGerado =
                           GeraDocArrecadacao(
                                               parcela,
                                               pDataVenc.Value,
                                               carne,
                                               idTributo,
                                               pIdPessoa,
                                               null,
                                               tipoCarne,//modalidade
                                               taxasDiversas,
                                               true,
                                               pIdUsuarioSIATU,
                                               0,
                                               pIdSistemaOrigemArrecadacao,
                                               transacao);

                }
                else
                    if (lancamento.GuiaLancamento.Count > 0)
                    {
                        tipoCarne = 6;//taxas diversas                    
                        taxasDiversas = "S";
                        carne = lancamento.GuiaLancamento[0].Guia.Id;
                        GuiaCDL guia = new GuiaCDL();
                        if (lancamento.IdTributo.HasValue && lancamento.IdTributo.Value.Equals(170)) //PROCON
                        {
                            tipoCarne = 1;//guia de recolhimento
                            //  GuiaCDL guia = new GuiaCDL();
                            guia.DataGeracao = DateTime.Now;
                            guia.Observacoes = "Guia Multa PROCON PORTAL";
                            guia.VlrAbatimento = 0;
                            Singleton<GuiaBLL>.Instance.Insert(guia);

                            GuiaLancamentoCDL guiaLancamento = new GuiaLancamentoCDL();
                            guiaLancamento.JurosDa = 0;
                            guiaLancamento.MultaDa = 0;
                            guiaLancamento.Percentual = 100;
                            guiaLancamento.VlrAbatimento = 0;
                            guiaLancamento.VlrPagoFicha = 0;
                            guiaLancamento.VlrPrincipal =
                                Singleton<UfirBLL>.Instance.ConverteRealParaUfir(lancamento.ValorSaldo, lancamento.DataEmissao.Year);
                            guiaLancamento.VlrTotal = guiaLancamento.VlrPrincipal;
                            guiaLancamento.Guia = guia;
                            guiaLancamento.Lancamento = lancamento;
                            Singleton<GuiaLancamentoBLL>.Instance.Insert(guiaLancamento);

                            if (lancamento.Multa.DataEmissao.AddDays(30).CompareTo(DateTime.Now) <= 0)
                                pDataVenc = DateTime.Now.AddDays(1);
                            else
                                pDataVenc = lancamento.Multa.DataEmissao.AddDays(30);

                            if (lancamento.DataEmissao.Year != pDataVenc.Value.Year)
                            {
                                if (lancamento.DataEmissao.AddDays(30) >= DateTime.Now)
                                    pDataVenc = lancamento.Multa.DataEmissao.AddDays(30);
                            }

                            pDataVenc = NextDiaUtilSiatu(pDataVenc.Value);
                        }
                        else
                        {
                            guia = lancamento.GuiaLancamento[0].Guia;
                            if (DateTime.Now.Date < lancamento.DataEmissao.Date.AddDays(30).Date)
                                pDataVenc = lancamento.DataEmissao.Date.AddDays(30).Date;
                            else
                                pDataVenc = System.DateTime.Now.Date.AddDays(30).Date;

                            if (pDataVenc.Value.Year > DateTime.Now.Year)
                            {
                                if (DateTime.Now.Month == 12)
                                {
                                    int d = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
                                    pDataVenc = Convert.ToDateTime(d + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year);
                                    pDataVenc = PrevDiaUtil(pDataVenc.Value);
                                }
                            }
                            else
                                pDataVenc = DocArrecadacaoBLL.NextDiaUtil(pDataVenc.Value);
                        }

                        Singleton<DocArrecadacaoBLL>.Instance.CurrentSession.Clear();
                        idDocArrecadacaoGerado =
                                 GeraDocArrecadacaoGuia(
                                                        lancamento.Id.ToString(),
                                                        pDataVenc.Value,
                                                        guia.Id,
                                                        idTributo,
                                                        pIdPessoa,
                                                        null,
                                                        tipoCarne,//modalidade
                                                        taxasDiversas,
                                                        true,
                                                        pIdUsuarioSIATU,
                                                        pIdSistemaOrigemArrecadacao,
                                                        0,
                                                        transacao);
                    }
                if (int.Parse(idDocArrecadacaoGerado) > 0)
                {
                    transacao.Commit();
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                    return doc;
                }
                else
                    return null;
            }
            catch (Exception e)
            {
                transacao.Rollback();
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        /// <summary>
        /// Criado para a emissão online de guias. Não altera a data de vencimento.
        /// </summary>
        /// <param name="pidLancamento"></param>
        /// <param name="pDataVenc"></param>
        /// <param name="pDataGeracao"></param>
        /// <param name="pObs"></param>
        /// <param name="pVlrAbatimento"></param>
        /// <param name="pPercentual"></param>
        /// <param name="pVlrPrincipal"></param>
        /// <param name="pCorrecaoDA"></param>
        /// <param name="pJurosDA"></param>
        /// <param name="pMultaDA"></param>
        /// <param name="pDesconto"></param>
        /// <param name="pValorTotal"></param>
        /// <param name="pValorPagoFicha"></param>
        /// <param name="pIdLancamento"></param>
        /// <param name="pIdTributo"></param>
        /// <param name="pIdPessoa"></param>
        /// <returns></returns>
        public DocArrecadacaoCDL EmitirGuia(string pidLancamento,
                                      DateTime? pDataVenc,
                                      DateTime? pDataGeracao,
                                      string pObs,
                                      double? pVlrAbatimento,
                                      double? pPercentual,
                                      double? pVlrPrincipal,
                                      double? pCorrecaoDA,
                                      double? pJurosDA,
                                      double? pMultaDA,
                                      double? pDesconto,
                                      double? pValorTotal,
                                      double? pValorPagoFicha,
                                      int? pIdLancamento,
                                      int? pIdTributo,
                                      int? pIdPessoa,
                                      int? pIdUsuarioSIATU,
                                      int pIdSistemaOrigemArrecadacao
            )
        {

            ITransaction transacao = CurrentSession.BeginTransaction();
            LancamentoCDL lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(pIdLancamento);
            try
            {
                ///data vencimento do doc de arrecadacao

                string idDocArrecadacaoGerado = "";
                int tipoCarne = 0;
                string parcela = "";
                int carne = 0;
                int idTributo = 0;
                string taxasDiversas = "";
                idTributo = lancamento.Tributo.Id;
                string dia = "";
                string mes = "";
                string ano = Convert.ToString(DateTime.Today.Year);
                Int32 qtdemeses = 0;
                DateTime xDataVenc;

                if (lancamento.GuiaLancamento.Count > 0)
                {
                    tipoCarne = 6;//taxas diversas                    
                    taxasDiversas = "S";
                    carne = lancamento.GuiaLancamento[0].Guia.Id;

                    pDataVenc = DocArrecadacaoBLL.NextDiaUtil(pDataVenc.Value);

                    Singleton<DocArrecadacaoBLL>.Instance.CurrentSession.Clear();
                    idDocArrecadacaoGerado =
                             GeraDocArrecadacaoGuia(
                                                    lancamento.Id.ToString(),
                                                    pDataVenc.Value,
                                                    lancamento.GuiaLancamento[0].Guia.Id,
                                                    idTributo,
                                                    pIdPessoa,
                                                    null,
                                                    tipoCarne,//modalidade
                                                    taxasDiversas,
                                                    true,
                                                    pIdUsuarioSIATU,
                                                    pIdSistemaOrigemArrecadacao,
                                                    0,
                                                    transacao);
                }
                if (int.Parse(idDocArrecadacaoGerado) > 0)
                {
                    transacao.Commit();
                    DocArrecadacaoCDL doc = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(int.Parse(idDocArrecadacaoGerado));
                    return doc;
                }
                else
                    return null;
            }
            catch (Exception e)
            {
                transacao.Rollback();
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public string GeraDocArrecadacaoGuia(string PIdLancamentos,
                                       DateTime? pdatavenc,
                                       int? pidGuia,
                                       int? pidtributo,
                                       int? pidpessoa,
                                       int? pidimovel,
                                       int? pmodalidade,
                                       string pTaxaDiversas,
                                       bool pfichacompensacao,
                                       int? pidusuario,
                                       int pIdOrigemSistemaArrecadacao,
                                       double pvlrabatimento,
                                       ITransaction transacao)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);

            command.CommandText = "PK_FEESC.GeraDocArrecadacaoGuia";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PIdLancamentos";
            param.DbType = DbType.String;
            param.Size = 100;
            param.Direction = ParameterDirection.Input;
            /* if (PIdLancamentos.Length > 0)
                 param.Value = PIdLancamentos;
             else PASSAR SOMENTE                             */
            param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataVenc";
            param.DbType = DbType.Date;
            param.Direction = ParameterDirection.Input;
            param.Value = pdatavenc;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdGuia";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pidGuia;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdTributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pidtributo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdPessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (pidpessoa > 0)
                param.Value = pidpessoa;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdImovel";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (pidimovel > 0)
                param.Value = pidimovel;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PModalidade";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pmodalidade;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PTaxaDiversas";
            param.DbType = DbType.String;
            param.Size = 5;
            param.Direction = ParameterDirection.Input;
            param.Value = pTaxaDiversas;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdUsuario";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (pidusuario.HasValue)
            {
                if (pidusuario > 0)
                    param.Value = pidusuario.Value;
                else
                    param.Value = DBNull.Value;
            }
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            //Parâmetro qie identifica o sistema que está gerando o documento de arrecadação
            param = command.CreateParameter();
            param.ParameterName = "PIdDocArrecadacaoOrigem";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (pIdOrigemSistemaArrecadacao > 0)
                param.Value = pIdOrigemSistemaArrecadacao;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "PListaDocGerados";
            paramRet.DbType = DbType.String;
            paramRet.Size = 256;
            paramRet.Value = DBNull.Value;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "pError";
            paramErro.DbType = DbType.String;
            paramErro.Value = DBNull.Value;
            paramErro.Size = 256;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);

            command.ExecuteNonQuery();
            string fretorno = "";
            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            else
                fretorno = paramRet.Value.ToString();
            return fretorno;

        }

        /// <summary>
        /// 
        /// </summary>        
        /// <param name="pIdOrigemSistemaArrecadacao"> Consultar tabela DOC_ARRECADACAO_ORIGEM do SIATU. </param>        
        /// <returns></returns>
        public string GeraDocArrecadacao(string PIdParcelas,
                                       DateTime? pdatavenc,
                                       int? pidCarne,
                                       int? pidtributo,
                                       int? pidpessoa,
                                       int? pidimovel,
                                       int? ptipoCarne,
                                       string pTaxaDiversas,
                                       bool pfichacompensacao,
                                       int? pidusuario,
                                       double pvlrabatimento,
                                       int pIdOrigemSistemaArrecadacao,
                                       ITransaction transacao)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);

            command.CommandText = "PK_FEESC.GeraDocArrecadacao";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PIdParcelas";
            param.DbType = DbType.String;
            param.Size = 100;
            param.Direction = ParameterDirection.Input;
            if (PIdParcelas.Length > 0)
                param.Value = PIdParcelas;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataVenc";
            param.DbType = DbType.Date;
            param.Direction = ParameterDirection.Input;
            param.Value = pdatavenc;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdCarne";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pidCarne;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdTributo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pidtributo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdPessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (pidpessoa > 0)
                param.Value = pidpessoa;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdImovel";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (pidimovel > 0)
                param.Value = pidimovel;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PTipoCarne";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = ptipoCarne;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PTaxaDiversas";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = pTaxaDiversas;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdUsuario";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (pidusuario.HasValue)
            {
                if (pidusuario > 0)
                    param.Value = pidusuario;
                else
                    param.Value = DBNull.Value;
            }
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            //Parâmetro qie identifica o sistema que está gerando o documento de arrecadação
            param = command.CreateParameter();
            param.ParameterName = "PIdDocArrecadacaoOrigem";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            if (pIdOrigemSistemaArrecadacao > 0)
                param.Value = pIdOrigemSistemaArrecadacao;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);


            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "PListaDocGerados";
            paramRet.DbType = DbType.StringFixedLength;
            paramRet.Size = 256;
            paramRet.Value = DBNull.Value;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "pError";
            paramErro.DbType = DbType.String;
            paramErro.Value = DBNull.Value;
            paramErro.Size = 256;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);

            command.ExecuteNonQuery();
            string fretorno = "";
            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            else
                fretorno = paramRet.Value.ToString();

            return fretorno;
        }

        public int InserirCarneAndCarneLancamento(string pidLancamento,
                                      DateTime? pDataVenc,
                                      DateTime? pDataGeracao,
                                      string pObs,
                                      double? pVlrAbatimento,
                                      double? pPercentual,
                                      double? pVlrPrincipal,
                                      double? pCorrecaoDA,
                                      double? pJurosDA,
                                      double? pMultaDA,
                                      double? pDesconto,
                                      double? pValorTotal,
                                      double? pValorPagoFicha,
                                      int? pIdLancamento,
                                      ITransaction transacao
                                      )
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);

            command.CommandText = "pk_feesc.InserirCarneAndCarneLancamento";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PDataGeracao";
            param.DbType = DbType.Date;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataGeracao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataVencimento";
            param.DbType = DbType.Date;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataVenc;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PObs";
            param.DbType = DbType.String;
            param.Size = 256;
            param.Direction = ParameterDirection.Input;
            param.Value = pObs;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pVlrAbatimento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pVlrAbatimento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pPercentual";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pPercentual;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pValorPrincipal";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pVlrPrincipal;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pCorrecaoDA";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pCorrecaoDA;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pJurosDa";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pJurosDA;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pMultaDA";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pMultaDA;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pDesconto";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pDesconto;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pValorTotal";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pValorTotal;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pValorPagoFicha";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pValorPagoFicha;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancamento;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "pIdCarne";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }

        public int InseriGuiaAndGuiaLancamento(string pidLancamento,
                                      DateTime? pDataVenc,
                                      DateTime? pDataGeracao,
                                      string pObs,
                                      double? pVlrAbatimento,
                                      double? pPercentual,
                                      double? pVlrPrincipal,
                                      double? pCorrecaoDA,
                                      double? pJurosDA,
                                      double? pMultaDA,
                                      double? pDesconto,
                                      double? pValorTotal,
                                      double? pValorPagoFicha,
                                      int? pIdLancamento,
                                      ITransaction transacao
                                      )
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);

            command.CommandText = "pk_feesc.InserirGuiaAndGuiaLancamento";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PDataGeracao";
            param.DbType = DbType.Date;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataGeracao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataVencimento";
            param.DbType = DbType.Date;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataVenc;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PObs";
            param.DbType = DbType.String;
            param.Size = 256;
            param.Direction = ParameterDirection.Input;
            param.Value = pObs;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pVlrAbatimento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pVlrAbatimento;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pPercentual";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pPercentual;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pValorPrincipal";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pVlrPrincipal;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pCorrecaoDA";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pCorrecaoDA;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pJurosDa";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pJurosDA;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pMultaDA";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pMultaDA;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pDesconto";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pDesconto;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pValorTotal";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pValorTotal;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pValorPagoFicha";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pValorPagoFicha;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancamento;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "pIdGuia";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPessoa"></param>
        /// <param name="pExercicio"></param>
        /// <param name="pDataLancamento"></param>
        /// <param name="pDataVencPrim"></param>
        /// <param name="pIdUsuario"></param>
        /// <param name="transacao"></param>
        /// <returns>Retorna ID carne</returns>
        public int GeraLancamentoMobiliario(int idPessoa,
                                            int pExercicio,
                                            DateTime pDataLancamento,
                                            DateTime pDataVencPrim,
                                            int pIdUsuario,
                                            ITransaction transacao)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);

            command.CommandText = "siatublu.PK_ISS_TLL.lancamento_mobiliario";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PIdPessoa";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idPessoa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PExercicio";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pExercicio;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataLancamento";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataLancamento.ToString(@"dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataVencPrim";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataVencPrim.ToString(@"dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PIdUsuario";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdUsuario;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "retorno";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.ReturnValue;
            command.Parameters.Add(paramRet);

            command.ExecuteNonQuery();

            return Convert.ToInt32(paramRet.Value);
        }

        public bool GetDiffDate(DateTime dataRef,
                                DateTime dataVenc,
                                int maxDias,
                                ITransaction transacao)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);

            command.CommandText = "siatublu.PK_SIATU.GET_DIFF_DATE_INTEGER";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PDataRef";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dataRef.ToString(@"dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataVenc";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dataVenc.ToString(@"dd/MM/yyyy");
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PMaxDias";
            param.DbType = DbType.Int32;
            param.Size = 256;
            param.Direction = ParameterDirection.Input;
            param.Value = maxDias;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "retorno";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.ReturnValue;
            command.Parameters.Add(paramRet);

            command.ExecuteScalar();

            return Convert.ToBoolean(paramRet.Value);
        }

        public int InseriGuia(DateTime pDataVenc,
                                     DateTime pDataGeracao,
                                     string pObs,
                                     double? pVlrAbatimento,
                                     ITransaction transacao)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);

            command.CommandText = "pk_feesc.InserirGuiaSiatu";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "PDataGeracao";
            param.DbType = DbType.Date;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataGeracao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PDataVencimento";
            param.DbType = DbType.Date;
            param.Direction = ParameterDirection.Input;
            param.Value = pDataVenc;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "PObs";
            param.DbType = DbType.String;
            param.Size = 256;
            param.Direction = ParameterDirection.Input;
            param.Value = pObs;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pVlrAbatimento";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pVlrAbatimento;
            command.Parameters.Add(param);

            IDbDataParameter paramRet = command.CreateParameter();
            paramRet.ParameterName = "PIdGuia";
            paramRet.DbType = DbType.Int32;
            paramRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramRet);

            command.ExecuteNonQuery();

            return int.Parse(paramRet.Value.ToString());
        }



        public void InseriGuiaLancamento(int pIdGuia,
                                 double pPercentual,
                                 double pValorPrincipal,
                                 double pCorrecaoDA,
                                 double pJurosDa,
                                 double pMultaDA,
                                 double pDesconto,
                                 double pValorTotal,
                                 double pValorPagoFicha,
                                 int pIdLancamento,
                                    ITransaction transacao)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);

            command.CommandText = "pk_feesc.InserirGuiaLancSiatu";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "pIdGuia";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdGuia;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pPercentual";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pPercentual;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pValorPrincipal";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pValorPrincipal;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pCorrecaoDA";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pCorrecaoDA;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pJurosDa";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pJurosDa;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pMultaDA";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pMultaDA;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pDesconto";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pDesconto;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pValorTotal";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pValorTotal;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pValorPagoFicha";
            param.DbType = DbType.Double;
            param.Direction = ParameterDirection.Input;
            param.Value = pValorPagoFicha;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pIdLancamento";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdLancamento;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }

        public void AtualizaPercentualGuia(int pIdGuia,
                                    ITransaction transacao)
        {

            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transacao != null)
                transacao.Enlist(command);

            command.CommandText = "pk_feesc.pr_Atualiza_Percentual_Guia";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "pIdGuia";
            param.DbType = DbType.Int16;
            param.Direction = ParameterDirection.Input;
            param.Value = pIdGuia;
            command.Parameters.Add(param);
        }
    }
}
