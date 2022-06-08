using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.ITBI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NHibernate;
using FEESC.Framework.DAL;

namespace FEESC.Model.BLL.ITBI
{
    public class ViItbiBLL : GenericBLL<ViItbiCDL>
    {



        public static double ToReal(double ValorDeclarado, DateTime Data)
        {
            String sQuery = string.Concat("select SIATUBLU.PK_SIATU.TO_REAL(", ValorDeclarado.ToString().Replace(",", "."), ", '", Data.ToString("dd/MM/yyyy"), "') VALOR from dual");
            IQuery query = ConnectionFactory.Instance().
                 Session.
                 GetCurrentSession().
                 CreateSQLQuery(sQuery)
                     .AddScalar("VALOR", NHibernateUtil.Double);

            return (double)query.UniqueResult();
        }

        public int RetornaItbiPorNroCadastro(string nroCadastro)
        {
            string sql = @"  select max(it.id_itbi) as id_itbi
                                  from siatublu.imovel     i,
                                 siatublu.vi_itbi    it,
                                 SIATUBLU.LANCAMENTO L
                                 where it.id_imovel = it.id_imovel
                                   AND It.ID_ITBI = L.ID_ITBI
                                   and (it.id_situacao not in (21) OR
                                       (L.ID_LANCAMENTO_SITUACAO_MOTIVO <> 2 and
                                       it.id_situacao_itbi <> 61))
                                   and i.numero_cadastro = " + nroCadastro;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("id_itbi", NHibernateUtil.Int32);

            if (query.UniqueResult() != null)
            {
                return (int)query.UniqueResult();
            }

            else
            {
                return 0;
            }

        }

        public int RetornaSituacaoSeplanItbi(int idItbi)
        {
            string sql = @" select vi.status_registro from siatublu.vi_itbi vi where vi.id_itbi = " + idItbi.ToString();

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("status_registro", NHibernateUtil.Int32);

            return (int)query.UniqueResult();
        }

        public int RetornaSituacaoItbi(int idItbi)
        {
            string sql = @" select IT.ID_SITUACAO_ITBI from siatublu.itbi iT where IT.id_itbi = = " + idItbi.ToString();

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("ID_SITUACAO_ITBI", NHibernateUtil.Int32);

            return (int)query.UniqueResult();
        }

        public static int RetornaNumCadastroPorItbi(int IdItbi)
        {
            string sql = " select i.numero from siatublu.itbi i " +
                         " where i.id_itbi = " + IdItbi;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("NUMERO", NHibernateUtil.Int32);

            //return (int)query.UniqueResult();
            return 2; // exemplo/ depois tirar
        }

        public string RetornaNaturezaTransmissao(int IdItbi)
        {
            string sql = " select it.descricao " +
            "        from siatublu.vi_itbi  vi, " +
            "        siatublu.VI_ITBI_PERC_NAT_TRANSMISSAO VT, " +
            "        siatublu.ITBI_NATUREZA_TRANSMISSAO    IT " +
            "        where vi.id_percentual_nat_trans = vt.ID_PERCENTUAL_NAT_TRANS " +
            "        and vt.ID_ITBI_NATUREZA_TRANSMISSAO = it.id_itbi_natureza_transmissao " +
            "        and vi.id_itbi = " + IdItbi;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("DESCRICAO", NHibernateUtil.String);

            return (string)query.UniqueResult();
        }

        public double RetornaPercentualAliquota(int IdItbi)
        {
            string sql = " select vt.PR_NORMAL" +
            "        from siatublu.vi_itbi  vi, " +
            "        siatublu.VI_ITBI_PERC_NAT_TRANSMISSAO VT, " +
            "        siatublu.ITBI_NATUREZA_TRANSMISSAO    IT " +
            "        where vi.id_percentual_nat_trans = vt.ID_PERCENTUAL_NAT_TRANS " +
            "        and vt.ID_ITBI_NATUREZA_TRANSMISSAO = it.id_itbi_natureza_transmissao " +
            "        and vi.id_itbi = " + IdItbi;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddScalar("PR_NORMAL", NHibernateUtil.Double);

            return (double)query.UniqueResult();
        }
    }
}
