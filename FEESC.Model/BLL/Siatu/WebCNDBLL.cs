using System;
using System.Data;
using System.Data.Common;
using System.Configuration;
using System.Web;
using NHibernate;
using FEESC.Framework.CDL;
using FEESC.Framework.DAL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using System.Collections;
using FEESC.Framework.Util;
using FEESC.Framework;
using System.Text;
using System.Data.OracleClient;
using NHibernate.Criterion;

namespace FEESC.Model.BLL.Siatu
{

    public class ExceptionWebCND : Exception { }

    public class eRequerenteNaoInformado : ExceptionWebCND
    {
        public override string Message
        {
            get { return "Requerente deve ser informado."; }
        }
    }

    public class eRequerenteComDebitos : ExceptionWebCND
    {
        public override string Message
        {
            get { return "Foram encontradas pendências para o Requerente."; }
        }
    }

    public class eCertidaoPositiva : ExceptionWebCND
    {
        public override string Message
        {
            get { return "Foram encontradas pendências."; }
        }
    }

    public class eServicoIndisponivel : ExceptionWebCND
    {
        public override string Message
        {
            get { return "Serviço indisponível no momento."; }
        }
    }

    public enum WebCNDMensagem
    {
        MSG_CPF_INVALIDO = 1, //"CPF inválido."
        MSG_CNPJ_INVALIDO = 2, //"CNPJ inválido."
        MSG_CPF_CNPJ_NAO_ENCONTRADO = 3, //"CPF/CNPJ não encontrado. Para realizar seu cadastro clique em <a href=\"http://e-governo.blumenau.sc.gov.br/bas$/bas$_cadastrogeral_web.asp?cd_programa=11133&amp&acesso_direto=Sim\">solicitação de cadastro/recadastramento."
        MSG_DUPLICADO = 4, //"Favor comparecer na Praça do Cidadão..." 
        MSG_CERTIDAO_POSITIVA = 4, //"Favor comparecer na Praça do Cidadão..." 
        MSG_REQUERENTE_COM_DEBITO = 4, //"Favor comparecer na Praça do Cidadão..." 
        MSG_ERRO_BANCO = 5, //"Problema no banco de dados";
        MSG_IMOVEL_NAO_INFORMADO = 6, //"Número de Cadastro não informado."
        MSG_IMOVEL_NAO_ENCONTRADO = 7, //"Imóvel não encontrado."
        MSG_REQUERENTE_NAO_INFORMADO = 8, //"CPF/CNPJ do Requerente não informado."
        MSG_REQUERENTE_INVALIDO = 9, //"CPF/CNPJ do Requerente inválido."
        MSG_CODIGO_DIF_IMAGEM = 10, //"O código informado difere da imagem."
        MSG_ASSINATURA_DIGITAL_INVALIDA = 11, //"Informe a Assinatura Digital com 10 dígitos."
        MSG_DATA_EMISSAO_INVALIDA = 12, //"Informe uma Data de Emissão válida."
        MSG_CERTIDAO_NAO_ENCONTRADA = 13, //"Nenhuma Certidão encontrada com os dados informados."
        MSG_SERVICO_INDISPONIVEL = 14 //"Serviço indisponível no momento."
    }

    public class WebCNDBLL : GenericBLL<WebCNDCDL>
    {

        public WebCNDCDL SelectConfirmacao(String NumeroCND, String AssinaturaDigital, DateTime DataEmissao)
        {
            DateTime DataEmissao2 = new DateTime(DataEmissao.Year, DataEmissao.Month, DataEmissao.Day, 23, 59, 59);

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("NumeroCND", NumeroCND));
            criteria.Add(Expression.Like("AssinaturaDigital", AssinaturaDigital.ToUpper() + "%"));
            criteria.Add(Expression.Between("DataEmissao", DataEmissao, DataEmissao2));
            IList<WebCNDCDL> list = criteria.List<WebCNDCDL>();
            if (list.Count > 0)
                return list[0];
            else
                return null;
        }

        public IList ConsultaDebitosCND(string CpfCnpjPessoa, int IdImovel, out int IdTipoCertidao)
        {
            /*IList lista = CurrentSession.CreateSQLQuery("select id_lancamento, data_emissao from lancamento where id_lancamento_situacao = 1 and id_imovel=:id_imovel")
                                                        .AddScalar("id_lancamento", NHibernateUtil.Int32)
                                                        .AddScalar("data_emissao", NHibernateUtil.DateTime)
                                                        .SetInt32("id_imovel", NumeroCadastro)
                                                        .List();*/
            string idsPessoa = "0";

            String textoSQL = "SELECT ORIGEM, ID_TRIBUTO, ID_PESSOA, ID_IMOVEL, SIGLA, " +
                              "   ID_LANCAMENTO, EXERCICIO, ID_LANCAMENTO_SITUACAO_MOTIVO, " +
                              "   ID_PARCELA, NRO_PARCELA, DATA_VENCIMENTO, DATA_PAGAMENTO, " +
                              "   VALOR_PARCELA, EH_DIVIDA_ATIVA, NOTIFICACAO, TERMO, " +
                              "   NUMERO_CADASTRO, NRO_PROCESSO_JUDICIAL, ID_ORIGEM " +
                              "FROM siatublu.VI_CERTIDAO WHERE ";
            if (IdImovel != 0)
            {
                textoSQL += "ID_IMOVEL = " + IdImovel.ToString();
            }
            else
            {
                // seleciona id_pessoa ativos (caso mesmo CPF/CNPJ com diferente CMC)
                IList<ViPessoaTodasCDL> listaPes = Singleton<ViPessoaTodasBLL>.Instance.SelectAtivo(CpfCnpjPessoa);
                idsPessoa = "";
                foreach (ViPessoaTodasCDL pes in listaPes)
                    idsPessoa += pes.Id.ToString() + ",";
                idsPessoa = idsPessoa.Substring(0, idsPessoa.Length - 1);

                textoSQL += "ID_PESSOA IN (" + idsPessoa + ")";
            }
            textoSQL += " ORDER BY EXERCICIO, SIGLA, DATA_VENCIMENTO, ID_LANCAMENTO, NRO_PARCELA";

            IList lista = CurrentSession.CreateSQLQuery(textoSQL)
                            .AddScalar("ORIGEM", NHibernateUtil.String)
                            .AddScalar("ID_TRIBUTO", NHibernateUtil.Int64)
                            .AddScalar("ID_PESSOA", NHibernateUtil.Int64)
                            .AddScalar("ID_IMOVEL", NHibernateUtil.Int64)
                            .AddScalar("SIGLA", NHibernateUtil.String)
                            .AddScalar("ID_LANCAMENTO", NHibernateUtil.Int64)
                            .AddScalar("EXERCICIO", NHibernateUtil.Int64)
                            .AddScalar("ID_LANCAMENTO_SITUACAO_MOTIVO", NHibernateUtil.Int64)
                            .AddScalar("ID_PARCELA", NHibernateUtil.Int64)
                            .AddScalar("NRO_PARCELA", NHibernateUtil.Int64)
                            .AddScalar("DATA_VENCIMENTO", NHibernateUtil.DateTime)
                            .AddScalar("DATA_PAGAMENTO", NHibernateUtil.DateTime)
                            .AddScalar("VALOR_PARCELA", NHibernateUtil.Double)
                            .AddScalar("EH_DIVIDA_ATIVA", NHibernateUtil.String)
                            .AddScalar("NOTIFICACAO", NHibernateUtil.String)
                            .AddScalar("TERMO", NHibernateUtil.String)
                            .AddScalar("NUMERO_CADASTRO", NHibernateUtil.String)
                            .AddScalar("NRO_PROCESSO_JUDICIAL", NHibernateUtil.String)
                            .AddScalar("ID_ORIGEM", NHibernateUtil.Int64)
                            .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                            .List();

            IdTipoCertidao = 0;
            if (lista.Count == 0)
                IdTipoCertidao = 1; // "Certidão Negativa de Débito"
            else
            {
                //bool Positiva = false;
                //bool PositivaEfeitoNegativa = false;
                //bool ExigibilidadeSuspensa = false;
                //bool Negativa = false;

                //foreach (Hashtable reg in lista)
                //{

                //****** Regra de negócio migrada para PK_DIVIDA_ATIVA para uso comum entre Siatu e Portal - José 16/04/2012 *****
                string ret = "1";
                if (IdImovel == 0)
                {
                    IList<ViPessoaTodasCDL> listaPes = Singleton<ViPessoaTodasBLL>.Instance.SelectAtivo(CpfCnpjPessoa);
                    foreach (ViPessoaTodasCDL pes in listaPes)
                    {
                        ITransaction transacao = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

                        IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                        if (transacao != null)
                            transacao.Enlist(command);
                        command.CommandText = "Siatublu.PK_DIVIDA_ATIVA.Fc_retorna_situacao_cnd";
                        command.CommandType = CommandType.StoredProcedure;

                        IDbDataParameter param;
                        param = command.CreateParameter();
                        param.ParameterName = "pidimovel";
                        param.DbType = DbType.Int32;
                        param.Direction = ParameterDirection.Input;
                        param.Value = IdImovel;
                        command.Parameters.Add(param);

                        param = command.CreateParameter();
                        param.ParameterName = "pidpessoa";
                        param.DbType = DbType.String;
                        param.Direction = ParameterDirection.Input;
                        param.Value = pes.Id.ToString();
                        command.Parameters.Add(param);

                        IDbDataParameter paramOut = command.CreateParameter();
                        paramOut.ParameterName = "Resultado";
                        paramOut.DbType = DbType.String;
                        paramOut.Size = 10;
                        paramOut.Direction = ParameterDirection.Output;
                        command.Parameters.Add(paramOut);

                        command.ExecuteNonQuery();

                        transacao.Commit();

                        if (paramOut.Value.ToString() == "0")
                        {
                            ret = "0";
                            break;
                        }
                        else if (Convert.ToInt32(paramOut.Value) > 1)
                        {
                            ret = paramOut.Value.ToString();
                        }

                    }
                }
                else
                {
                    ITransaction transacao = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

                    IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                    if (transacao != null)
                        transacao.Enlist(command);
                    command.CommandText = "Siatublu.PK_DIVIDA_ATIVA.Fc_retorna_situacao_cnd";
                    command.CommandType = CommandType.StoredProcedure;

                    IDbDataParameter param;
                    param = command.CreateParameter();
                    param.ParameterName = "pidimovel";
                    param.DbType = DbType.Int32;
                    param.Direction = ParameterDirection.Input;
                    param.Value = IdImovel;
                    command.Parameters.Add(param);

                    param = command.CreateParameter();
                    param.ParameterName = "pidpessoa";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = idsPessoa;
                    command.Parameters.Add(param);

                    IDbDataParameter paramOut = command.CreateParameter();
                    paramOut.ParameterName = "Resultado";
                    paramOut.DbType = DbType.String;
                    paramOut.Size = 10;
                    paramOut.Direction = ParameterDirection.Output;
                    command.Parameters.Add(paramOut);

                    command.ExecuteNonQuery();

                    transacao.Commit();

                    ret = paramOut.Value.ToString();
                }

                if (ret == "0")
                    IdTipoCertidao = 2; // "Certidão Positiva de Débito"
                else
                {
                    if (ret == "2")
                        IdTipoCertidao = 4; // "Certidão Positiva de Débito com Exigibilidade Suspensa "
                    else
                    {
                        if (ret == "3")
                            IdTipoCertidao = 3;//"Certidão Positiva de Débito com efeito de Negativa"
                        else
                        {
                            // if (Negativa)
                            IdTipoCertidao = 1; // Negativa quando há IF_ISS_DOC com a ORIGEM igual a 2 ou 3 - OC:49432 - Ademir                                                         
                        }
                    }
                }

                //transacao.Commit();

                //    if ((Int64)reg["ID_LANCAMENTO_SITUACAO_MOTIVO"] == 24)
                //    { // Lançamento SUSPENSO
                //        if ((String)reg["EH_DIVIDA_ATIVA"] == "S")
                //            ExigibilidadeSuspensa = true;
                //    }
                //    else if ((String)reg["ORIGEM"] == "ORIGEM_IFISSDOC")
                //    {
                //        Negativa = true;
                //    }
                //    else if ((String)reg["ORIGEM"] == "LANCAMENTO" ||
                //        (String)reg["ORIGEM"] == "MULTA")
                //    {
                //        if ((Int64)reg["ID_TRIBUTO"] == 26)
                //        {
                //            if (LancNaoVencidos((Int64)reg["ID_ORIGEM"]))
                //            {
                //                Negativa = true;
                //            }
                //        }
                //        else
                //        {
                //            Positiva = true;
                //            break;
                //        }

                //    }
                //    else if ((String)reg["ORIGEM"] == "AJUIZADO")
                //    {
                //        Positiva = true;  //Conforme OC:49763. Emerson e Julio Franciscatto;
                //        break;
                //    }
                //    else if ((String)reg["ORIGEM"] == "PROCESSO_ADMINISTRATIVO")
                //    {
                //        ExigibilidadeSuspensa = true;  //Conforme OC:49628. Emerson e Julio Franciscatto;                        
                //    }
                //    else if ((String)reg["ORIGEM"] == "GUIA" &&
                //      (String)reg["EH_DIVIDA_ATIVA"] == "S")
                //    {
                //        if ((Int64)reg["ID_TRIBUTO"] == 26)
                //        {
                //            if (LancNaoVencidos((Int64)reg["ID_ORIGEM"]))
                //            {
                //                PositivaEfeitoNegativa = true;
                //                break;
                //            }
                //        }
                //        else
                //        {
                //            Positiva = true;
                //            break;
                //        }

                //    }
                //    else if ((String)reg["ORIGEM"] == "ISS_PARCELAMENTO")
                //    {
                //        if (IssNaoVencidos((Int64)reg["ID_ORIGEM"]))
                //        {
                //            PositivaEfeitoNegativa = true;
                //            break;
                //        }
                //    }
                //    else
                //    {
                //        if ((String)reg["ORIGEM"] == "CARNE")
                //        {
                //            if (reg["DATA_VENCIMENTO"] != null)
                //            // && DateTime.Compare((DateTime)reg["DATA_VENCIMENTO"], DateTime.Today) >= 0)
                //            {
                //                if (DateTime.Parse(reg["DATA_VENCIMENTO"].ToString()) < DateTime.Now)
                //                {

                //                    Positiva = true;
                //                    break;
                //                }
                //                // Se houver parcela unica do carne a vencer não é positiva
                //                //Se o tributo for ISS DES e não estiver vencido a CND deve ser Positiva com Efeito de Negativa!
                //                if (ExisteCarneParcelaUnicaNaoVencida((Int64)reg["ID_ORIGEM"])
                //                     || (CarneNaoVencidos((Int64)reg["ID_ORIGEM"])))
                //                {
                //                    ExigibilidadeSuspensa = false;
                //                    PositivaEfeitoNegativa = true;
                //                    break;
                //                }
                //                else
                //                {
                //                    ExigibilidadeSuspensa = false;
                //                    Positiva = true;
                //                    break;
                //                }
                //            }
                //            else
                //            {
                //                Positiva = true;
                //                break;
                //            }
                //        }
                //        else if (((Int64)reg["ID_TRIBUTO"] == 26) &&
                //                (DateTime.Compare((DateTime)reg["DATA_VENCIMENTO"], DateTime.Today) >= 0))
                //        {
                //            Negativa = true;
                //        }

                //        if ((String)reg["EH_DIVIDA_ATIVA"] == "S")
                //            ExigibilidadeSuspensa = true;
                //    }

                //    if (Positiva)
                //        IdTipoCertidao = 2; // "Certidão Positiva de Débito"
                //    else
                //    {
                //        if (ExigibilidadeSuspensa)
                //            IdTipoCertidao = 4; // "Certidão Positiva de Débito com Exigibilidade Suspensa "
                //        else
                //        {
                //            if (PositivaEfeitoNegativa)
                //                IdTipoCertidao = 3;//"Certidão Positiva de Débito com efeito de Negativa"
                //            else
                //            {
                //                // if (Negativa)
                //                IdTipoCertidao = 1; // Negativa quando há IF_ISS_DOC com a ORIGEM igual a 2 ou 3 - OC:49432 - Ademir                                                         
                //            }
                //        }
                //    }
                //}
                //}
            }
            return lista;

        }

        private Boolean CarneNaoVencidos(Int64 idCarne)
        {
            String sql = @" select sum(a.qtd + b.qtd) as qtd from
                            (SELECT DISTINCT count(c.id_carne) as qtd
                                       FROM siatublu.lancamento l,
                                            siatublu.carne_lancamento cl,
                                            siatublu.carne c,
                                            siatublu.parcela p
                                      WHERE l.id_lancamento = cl.id_lancamento
                                        AND cl.id_carne = c.id_carne
                                        AND p.id_carne = c.id_carne
                                        AND p.tipo_parcela <> 1
                                        AND c.id_carne = :pid_carne
                                        AND NOT EXISTS (
                                               SELECT *
                                                 FROM siatublu.parcela parc
                                                WHERE parc.id_parcela = p.id_parcela
                                                  AND parc.data_vencimento < TRUNC (SYSDATE)
                                                  AND parc.valor_pago IS NULL)) a,
                            (SELECT DISTINCT count(c.id_carne) as qtd
                                       FROM siatublu.if_iss_doc i,
                                            siatublu.lancamento l,
                                            siatublu.carne_lancamento cl,
                                            siatublu.carne c
                                      WHERE i.id_if_iss_doc = l.id_if_iss_doc
                                        AND l.id_lancamento = cl.id_lancamento
                                        AND cl.id_carne = c.id_carne
                                        AND c.id_carne = :pid_carne
                                        AND i.data_vencimento >= TRUNC (SYSDATE)) b ";

            Object quant = CurrentSession.CreateSQLQuery(sql)
                                .AddScalar("qtd", NHibernateUtil.Int32)
                                .SetInt64("pid_carne", idCarne)
                                .UniqueResult();
            if (Convert.ToInt32(quant) > 0)
                return true;
            else
                return false;
        }

        private Boolean LancNaoVencidos(Int64 idLanc)
        {
            String sql = @" SELECT COUNT(*) as qtd 
                              FROM SIATUBLU.IF_ISS_DOC I,
                                   SIATUBLU.LANCAMENTO L 
                             WHERE I.ID_IF_ISS_DOC = L.ID_IF_ISS_DOC 
                               AND L.ID_LANCAMENTO = :pid_lancamento
                               AND I.DATA_VENCIMENTO >= TRUNC(SYSDATE) ";

            Object quant = CurrentSession.CreateSQLQuery(sql)
                                .AddScalar("qtd", NHibernateUtil.Int32)
                                .SetInt64("pid_lancamento", idLanc)
                                .UniqueResult();
            if (Convert.ToInt32(quant) > 0)
                return true;
            else
                return false;
        }

        private Boolean IssNaoVencidos(Int64 idIss)
        {
            String sql = @" select count(*) as qtd
                              from siatublu.parcela p
                             where p.id_iss_parcelamento = :pid_iss
                               and not exists (select 0 from siatublu.parcela par 
                                                where p.id_parcela = par.id_parcela                    
                                                  and par.data_pagamento is null 
                                                  and par.data_vencimento < trunc(sysdate))
                               and p.data_vencimento >= trunc(sysdate)";

            Object quant = CurrentSession.CreateSQLQuery(sql)
                                .AddScalar("qtd", NHibernateUtil.Int32)
                                .SetInt64("pid_iss", idIss)
                                .UniqueResult();
            if (Convert.ToInt32(quant) > 0)
                return true;
            else
                return false;
        }

        private Boolean ExisteCarneParcelaUnicaNaoVencida(Int64 idCarne)
        {
            String textoSQL = @" select parc.* " +
                               " from siatublu.parcela parc " +
                               " where parc.id_carne = " + idCarne.ToString() +
                               "   and parc.data_vencimento >= trunc(sysdate) and parc.tipo_parcela = 1 " +
                               "  union all " +
                               " select parc.*  " +
                               "   from siatublu.parcela parc, siatublu.carne_lancamento cl, siatublu.lancamento l " +
                               "  where parc.ID_CARNE = cl.id_carne " +
                               "    and cl.id_lancamento = l.id_lancamento " +
                               "    and l.id_tributo in (22,173,174) and parc.data_vencimento >= trunc(sysdate) " +       ///ITBI
                               "    and parc.id_carne = " + idCarne.ToString();


            IQuery query = this.CurrentSession.
                CreateSQLQuery(textoSQL.ToString()).
                AddEntity(typeof(ParcelaCDL));

            if (query.List<ParcelaCDL>().Count > 0)
                return true;
            else
                return false;
        }

        private String GetTextoRegistroCND(Hashtable reg)
        {
            String texto = "Exercício: " + reg["EXERCICIO"].ToString() + "     Tributo: " + reg["SIGLA"].ToString();
            if (reg["NUMERO_CADASTRO"] != null)
                texto += "     Imóvel: " + reg["NUMERO_CADASTRO"].ToString();
            if ((Int64)reg["ID_TRIBUTO"] == 16 || (Int64)reg["ID_TRIBUTO"] == 19)
                if (reg["NOTIFICACAO"] != null)
                    texto += "     Notificação: " + reg["NOTIFICACAO"].ToString();
            if (reg["TERMO"] != null)
                if (reg["TERMO"] != null)
                    texto += "     Termo: " + reg["TERMO"].ToString();
            if ((String)reg["ORIGEM"] == "AJUIZADO" && reg["NRO_PROCESSO_JUDICIAL"] != null)
            {
                String str = reg["NRO_PROCESSO_JUDICIAL"].ToString();
                str = str.Substring(0, 3) + "." + str.Substring(3, 2) + "." + str.Substring(5, 6) + "-" + str.Substring(11, 1);
                texto += "     Nro Proc Judicial: " + str;
            }
            if ((String)reg["ORIGEM"] == "MULTA" && reg["NOTIFICACAO"] != null)
                texto += "     Multa: " + reg["NOTIFICACAO"].ToString();
            return texto;
        }

        private String GeraTextoDebitos(int IdTipoCertidao, IList lista)
        {
            String texto = "";
            if (IdTipoCertidao == 1) // "Certidão Negativa de Débito"
                return texto;
            else if (IdTipoCertidao == 2)
            {   // "Certidão Positiva de Débito"
                int IdLancamento = -1;
                foreach (Hashtable reg in lista)
                {
                    if (int.Parse(reg["ID_LANCAMENTO"].ToString()) != IdLancamento)
                        if ((String)reg["ORIGEM"] == "LANCAMENTO" ||
                            (String)reg["ORIGEM"] == "MULTA" ||
                            (String)reg["ORIGEM"] == "AJUIZADO" ||
                            (reg["DATA_VENCIMENTO"] != null && DateTime.Compare((DateTime)reg["DATA_VENCIMENTO"], DateTime.Today) < 0))
                        {
                            texto += GetTextoRegistroCND(reg) + "\n";
                            IdLancamento = int.Parse(reg["ID_LANCAMENTO"].ToString());
                        }
                }
            }
            else if (IdTipoCertidao == 3 || IdTipoCertidao == 4)
            {   // "Certidão Positiva de Débito com efeito de Negativa"
                // "Certidão Positiva de Débito com Exigibilidade Suspensa "
                int IdLancamento = 0;
                foreach (Hashtable reg in lista)
                {
                    if (int.Parse(reg["ID_LANCAMENTO"].ToString()) != IdLancamento)
                    {
                        texto += GetTextoRegistroCND(reg) + "\n";
                        IdLancamento = int.Parse(reg["ID_LANCAMENTO"].ToString());
                    }
                }
            }
            return texto;
        }

        private IList SelectImoveisPessoa(string CpfCnpjPessoa)
        {
            String textoSQL = "select id_imovel from siatublu.imovel_proprietario ip, siatublu.vi_pessoa_todas p " +
                              "where p.cpf_cnpj = :cpf_cnpj " +
                //"  and (p.id_pessoa_situacao_alvara is null OR p.id_pessoa_situacao_alvara in (1,7,9)) " +
                              "  and ip.id_pessoa = p.id_pessoa ";

            return CurrentSession.CreateSQLQuery(textoSQL)
                                        .AddScalar("id_imovel", NHibernateUtil.Int32)
                                        .SetString("cpf_cnpj", CpfCnpjPessoa)
                                        .List();
        }

        public int InsertCND(string CpfCnpjPessoa, int IdImovel, string CpfCnpjRequerente, int IdFinalidade, string Especial)
        {
            int IdTipoCertidao = 0;
            String textoCND = "";

            if (IdImovel != 0 && String.IsNullOrEmpty(CpfCnpjRequerente))
                throw new eRequerenteNaoInformado();

            // Certidao de Imovel deve validar Requerente
            /* ==> removida validação de Requerente em 22/02/2010
            if (IdImovel != 0)
            {
                int IdTipoCertidaoTmp;

                if (String.IsNullOrEmpty(CpfCnpjRequerente))
                    throw new eRequerenteNaoInformado();

                IList listaReq = (Singleton<WebCNDBLL>.Instance.ConsultaDebitosCND(CpfCnpjRequerente, 0, out IdTipoCertidaoTmp));
                if (IdTipoCertidaoTmp == 2) // Positiva
                    throw new eRequerenteComDebitos();

                IList listaImoveis = SelectImoveisPessoa(CpfCnpjRequerente);
                foreach (int IdImovelTmp in listaImoveis)
                {
                    ConsultaDebitosCND(null, IdImovelTmp, out IdTipoCertidaoTmp);
                    if (IdTipoCertidaoTmp == 2) // Positiva
                        throw new eRequerenteComDebitos();
                }
            }*/

            IList lista = ConsultaDebitosCND(CpfCnpjPessoa, IdImovel, out IdTipoCertidao);
            String textoDebitos = GeraTextoDebitos(IdTipoCertidao, lista);
            // Certidao de PF/PJ verificar imoveis da pessoa
            if (!String.IsNullOrEmpty(CpfCnpjPessoa))
            {
                IList listaImoveis = SelectImoveisPessoa(CpfCnpjPessoa);
                int IdTipoCertidaoTmp;
                String textoTmp;
                foreach (int IdImovelTmp in listaImoveis)
                {
                    lista = ConsultaDebitosCND(null, IdImovelTmp, out IdTipoCertidaoTmp);
                    textoTmp = GeraTextoDebitos(IdTipoCertidaoTmp, lista);
                    if (textoTmp != "")
                        textoDebitos += textoTmp;

                    if (IdTipoCertidaoTmp == 2)
                        IdTipoCertidao = 2;
                    else if (IdTipoCertidaoTmp == 4 && IdTipoCertidao != 2)
                        IdTipoCertidao = 4;
                    else if (IdTipoCertidaoTmp == 3 && IdTipoCertidao != 2 && IdTipoCertidao != 4)
                        IdTipoCertidao = 3;
                }
            }


            WebCNDFinalidadeCDL finalidadeCND = Singleton<WebCNDFinalidadeBLL>.Instance.SelectByKey(IdFinalidade);

            /* _Ademir_OC:49496
             * Criado limitador de caracteres na string devido o tamanho da coluna no oracle(4000 caracteres)
             * Para registros que ultrapassam este valor. ex:83846170000119
             */
            if (textoDebitos.Length > 3200)
                textoDebitos = textoDebitos.Substring(0, 3134) + " e outras...";

            if (IdTipoCertidao == 1) // "Certidão Negativa de Débito"
            {
                textoCND = textoCND + "Para fins de " + finalidadeCND.Descricao + ".";
                textoCND = textoCND + "\n\n";
                if (IdImovel == 0)
                    textoCND = textoCND + "Certificamos, nos termos do Artigo 2º do Decreto N° 9.101 de 29/01/2010, que inexiste débito impeditivo para a expedição desta Certidão em nome do contribuinte acima identificado, ressalvado ao Município de Blumenau o direito de cobrar qualquer importância que venha a ser apurada.";
                else
                    textoCND = textoCND + "Certificamos, nos termos do Artigo 5º do Decreto N° 9.101 de 29/01/2010, que inexiste débito impeditivo para a expedição desta Certidão referente ao imóvel acima identificado, ressalvado ao Município de Blumenau o direito de cobrar qualquer importância que venha a ser apurada.";
                textoCND = textoCND + "\n\n";

                textoCND = textoCND + "A presente Certidão Negativa de Débito, tem validade pelo prazo de 180 (cento e oitenta) dias, contados da data de sua expedição. Esta certidão refere-se a débitos municipais.";
            }
            else if (IdTipoCertidao == 2) // "Certidão Positiva de Débito"
            {
                if (Especial == "N")
                {
                    // Exceção para nao emitir Certidao Positiva
                    throw new eCertidaoPositiva();

                } //Controle para CND Especial Positiva. OC:49546 - Ademir
                else if (Especial == "P")
                {
                    textoCND = textoCND + "Para fins de " + finalidadeCND.Descricao + ".";
                    textoCND = textoCND + "\n\n";
                    if (IdImovel == 0)
                        textoCND = textoCND + "Certificamos que, nos termos do Artigo 4º do Decreto N° 9.101 de 29/01/2010, em nome e/ou endereço do contribuinte supra, consta(m) o(s) seguinte(s) débito(s) relacionados abaixo.";
                    else
                        textoCND = textoCND + "Certificamos que, nos termos do Artigo 4º do Decreto N° 9.101 de 29/01/2010, referente ao imóvel supra, consta(m) o(s) seguinte(s) débito(s) relacionados abaixo.";
                    textoCND = textoCND + "\n\n";
                    textoCND = textoCND + textoDebitos;
                }
                else
                {
                    textoCND = textoCND + "Para fins de " + finalidadeCND.Descricao + ".";
                    textoCND = textoCND + "\n\n";
                    if (IdImovel == 0)
                        textoCND = textoCND + "Certificamos, nos termos do Artigo 2º do Decreto N° 9.101 de 29/01/2010, que inexiste débito impeditivo para a expedição desta Certidão em nome do contribuinte acima identificado, ressalvado ao Município de Blumenau o direito de cobrar qualquer importância que venha a ser apurada.";
                    else
                        textoCND = textoCND + "Certificamos, nos termos do Artigo 5º do Decreto N° 9.101 de 29/01/2010, que inexiste débito impeditivo para a expedição desta Certidão referente ao imóvel acima identificado, ressalvado ao Município de Blumenau o direito de cobrar qualquer importância que venha a ser apurada.";
                    textoCND = textoCND + "\n\n";
                    textoCND = textoCND + "A presente Certidão Negativa de Débito, tem validade pelo prazo de 3 (Três) dias, contados da data de sua expedição. Esta certidão refere-se a débitos municipais.";
                }
            }
            else
            {
                // "Certidão Positiva de Débito com efeito de Negativa"
                // "Certidão Positiva de Débito - Exigibilidade Suspensa "
                textoCND = textoCND + "Para fins de " + finalidadeCND.Descricao + ".";
                textoCND = textoCND + "\n\n";
                if (IdImovel == 0)
                    textoCND = textoCND + "Certificamos, nos termos do Artigo 3º do Decreto N° 9.101 de 29/01/2010, que em nome e/ou endereço do contribuinte supra, consta a existência de débito, não vencido, a seguir relacionado(s).";
                else
                    textoCND = textoCND + "Certificamos, nos termos do Artigo 3º do Decreto N° 9.101 de 29/01/2010, que referente ao imóvel supra, consta a existência de débito, não vencido, a seguir relacionado(s).";
                textoCND = textoCND + "\n\n";
                textoCND = textoCND + textoDebitos;
                textoCND = textoCND + "\n";
                textoCND = textoCND + "A presente Certidão Positiva de Débito, com efeitos de Certidão Negativa de Débito, tem validade pelo prazo de 180 (cento e oitenta) dias, contados da data de sua expedição. " +
                  "Esta certidão refere-se a débitos municipais. Ressalvado ao Município de Blumenau o direito de cobrar qualquer importância que venha a ser apurada.";
            }

            Object IdWebCND = CurrentSession.GetNamedQuery("SQWebCNDNextval").UniqueResult();
            TipoWebCNDCDL tipoCND = Singleton<TipoWebCNDBLL>.Instance.SelectByKey(IdTipoCertidao);

            // Gera Numero CND
            String mes = DateTime.Today.Month.ToString();
            if (mes.Length == 1)
                mes = "0" + mes;
            String ano = DateTime.Today.Year.ToString();
            if (ano.Length == 4)
                ano = ano[2].ToString() + ano[3].ToString();
            string NumeroCND = IdWebCND.ToString() + mes + ano;
            NumeroCND = NumeroCND + FeescUtil.Modulo11(long.Parse(NumeroCND)).ToString();

            DateTime DataValidade = DateTime.Today.AddDays(180);
            // Controle para CND Especial
            if (Especial == "S")
            {
                DataValidade = DateTime.Today.AddDays(3);
                if (IdTipoCertidao == 2)
                {
                    tipoCND = Singleton<TipoWebCNDBLL>.Instance.SelectByKey(1);
                }
            }

            string sIds = "";
            // ID_PESSOA
            if (!String.IsNullOrEmpty(CpfCnpjPessoa))
            {
                IList<ViPessoaTodasCDL> listaPes = Singleton<ViPessoaTodasBLL>.Instance.SelectAtivo(CpfCnpjPessoa);
                sIds += listaPes[0].Id.ToString() + ", ";
            }
            else
                sIds += "null, ";

            // ID_IMOVEL
            if (IdImovel != 0)
                sIds += IdImovel.ToString() + ", ";
            else
                sIds += "null, ";

            // ID_REQUERENTE
            if (!String.IsNullOrEmpty(CpfCnpjRequerente))
            {
                IList<ViPessoaTodasCDL> listaPes = Singleton<ViPessoaTodasBLL>.Instance.SelectAtivo(CpfCnpjRequerente);
                sIds += listaPes[0].Id.ToString() + ", ";
            }
            else
                sIds += "null, ";


            OracleCommand command = (OracleCommand)this.CurrentSession.Connection.CreateCommand();
            command.CommandText =
              @"insert into siatublu.web_cnd (ID_WEB_CND, ID_PESSOA, ID_IMOVEL, ID_REQUERENTE, DATA_EMISSAO, DATA_VALIDADE, NUMERO_CND, ASSINATURA_DIGITAL, TEXTO_CND, ID_TIPO_WEB_CND, ID_WEB_CND_FINALIDADE, ESPECIAL)
            values (:ID_WEB_CND, " + sIds + " :DATA_EMISSAO, :DATA_VALIDADE, :NUMERO_CND, :ASSINATURA_DIGITAL, :TEXTO_CND, :ID_TIPO_WEB_CND, :ID_WEB_CND_FINALIDADE, :ESPECIAL)";
            command.CommandType = CommandType.Text;

            OracleParameter opId = new OracleParameter("ID_WEB_CND", OracleType.Int32);
            opId.Value = int.Parse(IdWebCND.ToString());
            command.Parameters.Add(opId);

            OracleParameter opDataEmissao = new OracleParameter("DATA_EMISSAO", OracleType.DateTime);
            opDataEmissao.Value = DateTime.Now;
            command.Parameters.Add(opDataEmissao);

            OracleParameter opDataValidade = new OracleParameter("DATA_VALIDADE", OracleType.DateTime);
            opDataValidade.Value = DataValidade;
            command.Parameters.Add(opDataValidade);

            OracleParameter opNumeroCND = new OracleParameter("NUMERO_CND", OracleType.VarChar);
            opNumeroCND.Value = NumeroCND;
            command.Parameters.Add(opNumeroCND);

            OracleParameter opAssinaturaDigital = new OracleParameter("ASSINATURA_DIGITAL", OracleType.VarChar);
            opAssinaturaDigital.Value = FeescUtil.GetCertificado(NumeroCND).ToUpper();
            command.Parameters.Add(opAssinaturaDigital);

            OracleParameter opTextoCND = new OracleParameter("TEXTO_CND", OracleType.VarChar);
            opTextoCND.Value = textoCND;
            command.Parameters.Add(opTextoCND);

            OracleParameter opTipoWebCND = new OracleParameter("ID_TIPO_WEB_CND", OracleType.Int32);
            opTipoWebCND.Value = tipoCND.Id;
            command.Parameters.Add(opTipoWebCND);

            OracleParameter opWebCNDFinalidade = new OracleParameter("ID_WEB_CND_FINALIDADE", OracleType.Int32);
            opWebCNDFinalidade.Value = finalidadeCND.Id;
            command.Parameters.Add(opWebCNDFinalidade);

            OracleParameter opEspecial = new OracleParameter("ESPECIAL", OracleType.VarChar);
            opEspecial.Value = Especial;
            command.Parameters.Add(opEspecial);

            command.ExecuteNonQuery();

            return int.Parse(IdWebCND.ToString());

        }
    }
}
