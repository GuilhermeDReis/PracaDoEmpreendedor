using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using NHibernate;
using System.Web;
using NHibernate.Criterion;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Erp;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework.DAL;
using System.Collections;
using NHibernate.Mapping;

namespace FEESC.Model.BLL.Siatu
{
    public class AtividadeEconomicaCNAEBLL : GenericBLL<AtividadeEconomicaCNAECDL>
    {
        /// <summary>
        /// Método feito para uso da Praça do Empreendedor
        /// </summary>
        /// <param name="numConsulta"></param>
        /// <returns></returns>
        public List<AtividadeEconomicaCNAECDL> RetornaAtivEconPorNumConsultaParaBicim(string numConsulta)
        {
            var sql = @"select cn.*
                          from siatublu.atividade_economica_cnae cn
                         where cn.id_atividade_economica_cnae in
                               (select c.id_cnae
                                  from feesc.ca_sefaz_cnae c
                                 where c.id_sefaz =
                                       (select id_sefaz
                                          from feesc.ca_consulta t
                                         inner join feesc.ca_sefaz s
                                            on s.id = t.id_sefaz
                                         where t.numero_consulta = '" + numConsulta + @"'
                                           and ((t.id_tipo_consulta_imob = 2 and t.id_situacao = 7 and
                                               s.id_situacao = 7) or (t.id_situacao = 35))))
                         order by cn.descricao";

            return (List<AtividadeEconomicaCNAECDL>)ExecutaSqlQuery(sql);
        }

        /// <summary>
        /// Método feito para uso da Praça do Empreendedor
        /// </summary>
        /// <param name="numConsulta"></param>
        /// <returns></returns>
        public List<AtividadeEconomicaCNAECDL> RetornaAtivEconPorNumConsulta(string numConsulta)
        {
            var sql = @"select cn.*
                          from siatublu.atividade_economica_cnae cn
                         where cn.id_atividade_economica_cnae in
                               (select c.id_cnae
                                  from feesc.ca_sefaz_cnae c
                                 where c.id_sefaz = (select id_sefaz
                                                       from feesc.ca_consulta t
                                                      inner join feesc.ca_sefaz s
                                                         on s.id = t.id_sefaz
                                                      where t.numero_consulta = '" + numConsulta + @"'
                                                        and t.id_tipo_consulta_imob = 2
                                                        and t.id_situacao = 7
                                                        and s.id_situacao = 7))
                         order by cn.descricao";

            return (List<AtividadeEconomicaCNAECDL>)ExecutaSqlQuery(sql);
        }

        /// <summary>
        /// Método feito para uso da Praça do Empreendedor
        /// </summary>
        /// <param name="cmc"></param>
        /// <returns></returns>
        public List<AtividadeEconomicaCNAECDL> RetornaAtivEconPorCmcPessoaPjContrib(string cmc)
        {
            var sql = @"select ativcn.*
                          from siatublu.atividade_economica_cnae ativcn
                         inner join siatublu.pessoa_pj_cont_ativ_cnae contcn
                            on ativcn.id_atividade_economica_cnae =
                               contcn.id_atividade_economica_cnae
                         inner join siatublu.pessoa_pj_contribuinte contrib
                            on contcn.id_pessoa_pj_contribuinte = contrib.id_pessoa_pj_contribuinte
                         where contrib.cmc = '" + cmc + @"'";

            return (List<AtividadeEconomicaCNAECDL>)ExecutaSqlQuery(sql);
        }

        /// <summary>
        /// Retorna somente os CNAEs adqueados para construção do zoneamento passado como parâmetro
        /// </summary>
        /// <param name="zona">Zona a ser pesquisada</param>
        /// <returns>CNAEs adqueados</returns>
        public IList<AtividadeEconomicaCNAECDL> RetornaCNAEporZoneamento(IList<CaZonaCDL> zonas)
        {
            string strZonas = string.Empty;
            if (zonas != null)
            {
                foreach (CaZonaCDL zona in zonas)
                {
                    strZonas += "'" + zona.Cdzona + "', ";
                }
                strZonas = strZonas.Remove(strZonas.LastIndexOf(", "));

                string sql = @"SELECT DISTINCT cnae.* " +
                              "FROM ca_adequacao_ativ_zona adequacao JOIN gn_integra_cnae_secretaria integra " +
                                   "ON (    adequacao.id_atividade = integra.id_ativ_secretaria " +
                                   "AND adequacao.id_secretaria = integra.id_secretaria  ) " +
                                   "INNER JOIN ca_zona zona ON (zona.ID = adequacao.id_zona) " +
                                   "INNER JOIN siatublu.atividade_economica_cnae cnae " +
                                   "ON (cnae.id_atividade_economica_cnae = integra.id_cnae) " +
                             "WHERE adequacao.situacao = 'A' " +
                                   "AND adequacao.id_secretaria = 1 " +
                                   "AND cnae.ATIVO = 'S' and cnae.DATA_DESATIVACAO is null " +
                                   "AND zona.cdzona in (" + strZonas + ")";
                IQuery query = this.CurrentSession.
                    CreateSQLQuery(sql.ToString()).
                    AddEntity(typeof(AtividadeEconomicaCNAECDL));
                return query.List<AtividadeEconomicaCNAECDL>();
            }
            else
                return new List<AtividadeEconomicaCNAECDL>(); //Retorna uma lista vazia
        }

        public List<string> RetornaCNAEPorIdPessoa(string IdPessoa)
        {
            String sql = @" SELECT PEPJCO.ID_PESSOA_PJ_CONTRIBUINTE AS ID_PESSOA,
                                   PEPJCO.CMC,
                                   PEPJACN.PRINCIPAL,
                                   ATECCN.CODIGO,
                                   ATECCN.DESCRICAO
                              FROM SIATUBLU.ATIVIDADE_ECONOMICA_CNAE ATECCN,
                                   SIATUBLU.PESSOA_PJ_CONT_ATIV_CNAE PEPJACN,
                                   SIATUBLU.PESSOA_PJ_CONTRIBUINTE   PEPJCO
                             WHERE ATECCN.ID_ATIVIDADE_ECONOMICA_CNAE = PEPJACN.ID_ATIVIDADE_ECONOMICA_CNAE
                               AND PEPJACN.ID_PESSOA_PJ_CONTRIBUINTE = PEPJCO.ID_PESSOA_PJ_CONTRIBUINTE ";
            sql += " AND PEPJCO.ID_PESSOA_PJ_CONTRIBUINTE = " + IdPessoa;

            IList listCNAE = CurrentSession.CreateSQLQuery(sql)
                                .AddScalar("ID_PESSOA", NHibernateUtil.Int64)
                                .AddScalar("CMC", NHibernateUtil.Int64)
                                .AddScalar("PRINCIPAL", NHibernateUtil.String)
                                .AddScalar("CODIGO", NHibernateUtil.String)
                                .AddScalar("DESCRICAO", NHibernateUtil.String)
                                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                                .List();

            List<string> listaRetorno = new List<string>();
            foreach (Hashtable reg in listCNAE)
            {
                listaRetorno.Add((String)reg["CODIGO"]);
            }

            return listaRetorno;
        }

        public IList<AtividadeEconomicaCNAECDL> ListaCNAEPorPessoa(int idPessoa)
        {
            String SQLquery = @" SELECT ATECCN.*
                              FROM SIATUBLU.ATIVIDADE_ECONOMICA_CNAE ATECCN,
                                   SIATUBLU.PESSOA_PJ_CONT_ATIV_CNAE PEPJACN,
                                   SIATUBLU.PESSOA_PJ_CONTRIBUINTE   PEPJCO
                             WHERE ATECCN.ID_ATIVIDADE_ECONOMICA_CNAE = PEPJACN.ID_ATIVIDADE_ECONOMICA_CNAE
                               AND PEPJACN.ID_PESSOA_PJ_CONTRIBUINTE = PEPJCO.ID_PESSOA_PJ_CONTRIBUINTE ";
            SQLquery += " AND PEPJCO.ID_PESSOA_PJ_CONTRIBUINTE = " + idPessoa; ;

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(AtividadeEconomicaCNAECDL));

            IList<AtividadeEconomicaCNAECDL> list = query.List<AtividadeEconomicaCNAECDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public List<string> RetornaAtividadePorIdPessoa(string IdPessoa)
        {
            String sql = @"SELECT unique pepjco.id_pessoa_pj_contribuinte AS id_pessoa, " +
                           "        pepjco.cmc, " +
                           "        LPAD (TRIM (fisegr.codigo), 2, '0') " +
                           "        || LPAD (TRIM (fise.codigo), 2, '0') " +
                           "           AS codigo_fis, " +
                           "        fise.descricao AS descricao_fis, " +
                           "        fise.aliquota " + //,
                //"        pepjacn.principal " +
                           "   FROM siatublu.ativ_cnae_fiscaliz_servico atv, " +
                           "        siatublu.atividade_economica_cnae ateccn, " +
                           "        siatublu.fiscaliz_servico fise, " +
                           "        siatublu.fiscaliz_servico_grupo fisegr, " +
                           "        siatublu.pessoa_pj_cont_ativ_cnae pepjacn, " +
                           "        siatublu.pessoa_pj_contribuinte pepjco " +
                           "  WHERE ateccn.ID_ATIVIDADE_ECONOMICA_CNAE = ATV.ID_ATIVIDADE_ECONOMICA_CNAE " +
                           "        AND ATV.ID_FISCALIZ_SERVICO = fise.id_fiscaliz_servico " +
                           "        AND fise.id_fiscaliz_servico_grupo = fisegr.id_fiscaliz_servico_grupo " +
                           "        AND ateccn.id_atividade_economica_cnae = pepjacn.id_atividade_economica_cnae " +
                           "        AND pepjacn.id_pessoa_pj_contribuinte = pepjco.id_pessoa_pj_contribuinte    " +
                           "        AND pepjco.id_pessoa_pj_contribuinte = " + IdPessoa;

            IList lista = CurrentSession.CreateSQLQuery(sql)
                            .AddScalar("ID_PESSOA", NHibernateUtil.Int64)
                            .AddScalar("CMC", NHibernateUtil.Int64)
                            .AddScalar("CODIGO_FIS", NHibernateUtil.String)
                            .AddScalar("DESCRICAO_FIS", NHibernateUtil.String)
                            .AddScalar("ALIQUOTA", NHibernateUtil.Double)
                // .AddScalar("PRINCIPAL", NHibernateUtil.String)
                            .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                            .List();

            List<string> ilistaRestorno = new List<string>();
            foreach (Hashtable reg in lista)
            {
                ilistaRestorno.Add((String)reg["CODIGO_FIS"]);
            }

            return ilistaRestorno;

        }

        public AtividadeEconomicaCNAECDL RetornaCNAEporFiscalizServico(FiscalizServicoCDL fiscaliz)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("FiscalizServico", fiscaliz));
            AtividadeEconomicaCNAECDL Cnae = criteria.UniqueResult<AtividadeEconomicaCNAECDL>();
            return Cnae;
        }

        public IList<AtividadeEconomicaCNAECDL> RetornaListaCNAEporFiscalizServico(FiscalizServicoCDL fiscaliz)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("FiscalizServico", fiscaliz));
            return criteria.List<AtividadeEconomicaCNAECDL>();
        }

        public IList<AtividadeEconomicaCNAECDL> listaCnaePrimarioPessoa(int idPessoa)
        {
            String SQLquery = @" select cnae.* from siatublu.pessoa_pj_cont_ativ_cnae pcc
                inner join siatublu.pessoa_pj_contribuinte pc
                      on pcc.id_pessoa_pj_contribuinte = pc.id_pessoa_pj_contribuinte      
                inner join siatublu.atividade_economica_cnae cnae
                      on cnae.id_atividade_economica_cnae = pcc.id_atividade_economica_cnae
                where pc.id_pessoa_pj_contribuinte = " + idPessoa +
                " and pcc.principal = 'S'";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(AtividadeEconomicaCNAECDL));

            IList<AtividadeEconomicaCNAECDL> list = query.List<AtividadeEconomicaCNAECDL>();
            if (list.Count > 0)
                return list;
            else
                return null;
        }

        public IList<AtividadeEconomicaCNAECDL> listaCnaeSecundarioPessoa(int idPessoa)
        {
            String SQLquery = @"select cnae.* from siatublu.pessoa_pj_cont_ativ_cnae pcc
                inner join siatublu.pessoa_pj_contribuinte pc
                      on pcc.id_pessoa_pj_contribuinte = pc.id_pessoa_pj_contribuinte      
                inner join siatublu.atividade_economica_cnae cnae
                      on cnae.id_atividade_economica_cnae = pcc.id_atividade_economica_cnae
                where pc.id_pessoa_pj_contribuinte = " + idPessoa +
                " and pcc.principal = 'N'";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(AtividadeEconomicaCNAECDL));

            IList<AtividadeEconomicaCNAECDL> list = query.List<AtividadeEconomicaCNAECDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public AtividadeEconomicaCNAECDL RetornaCnaePeloCodigo(string cdCnae)
        {
            string sql = "SELECT * FROM SIATUBLU.ATIVIDADE_ECONOMICA_CNAE CNAE WHERE TRIM(CNAE.CODIGO) LIKE '" + cdCnae.Trim() + "'";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(AtividadeEconomicaCNAECDL));
            return query.UniqueResult<AtividadeEconomicaCNAECDL>();

        }

        public IList<AtividadeEconomicaCNAECDL> RetornaCnaesAtivos()
        {
            string sql = "select * from siatublu.atividade_economica_cnae cnae where cnae.ATIVO = 'S' and cnae.DATA_DESATIVACAO is null";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(AtividadeEconomicaCNAECDL));
            return query.List<AtividadeEconomicaCNAECDL>();
        }

        public IList<AtividadeEconomicaCNAECDL> RetornaCnaesAtivosPorId(IList<int> pIds)
        {
            StringBuilder sb = new StringBuilder();
            if (pIds != null)
            {
                foreach (int id in pIds)
                    sb.Append(id.ToString() + ", ");
                if (pIds.Count > 0)
                    sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);

                string sql = @"SELECT *
                                  FROM siatublu.atividade_economica_cnae cnae
                                 WHERE cnae.ativo = 'S'
                                   AND cnae.data_desativacao IS NULL
                                   AND cnae.id_atividade_economica_cnae IN (" + sb.ToString() + ")";
                IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(AtividadeEconomicaCNAECDL));
                return query.List<AtividadeEconomicaCNAECDL>();
            }
            else
                return null;
        }
        public IList<Hashtable> RetornaCnaesAtoCodigo(int codigo) 
        {
            string sql = @"select *
      from siatublu.atividade_economica_cnae cnae
      inner join vs_ato ato
       on (cnae.id_atividade_economica_cnae = ato.id_atividade_economica_cnae) where codigo = "+codigo+" ";
            IQuery query = Singleton<AtividadeEconomicaCNAEBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            var lista = query.SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap).List<Hashtable>();
            return lista;
        }
    }
}