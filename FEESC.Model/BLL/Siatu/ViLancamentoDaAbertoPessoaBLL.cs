using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Framework.DAL;

namespace FEESC.Model.BLL.Siatu
{
    public class ViLancamentoDaAbertoPessoaBLL : GenericBLL<ViLancamentoDaAbertoPessoaCDL>
    {

        public IList<ViLancamentoDaAbertoPessoaCDL> GetLancamentosDAPorPessoa(int idPessoa)
        {
            String SQLquery = @" select v.* from siatublu.vi_lancamento_DA_aberto_pessoa v
                                    where v.id_pessoa = " + idPessoa.ToString() + "order by v.numero_cadastro,v.exercicio";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViLancamentoDaAbertoPessoaCDL));

            IList<ViLancamentoDaAbertoPessoaCDL> list = query.List<ViLancamentoDaAbertoPessoaCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public IList<TributoCDL> GetTributosLancamentosDAPorPessoa(int idPessoa)
        {
            String SQLquery = @" select t.* from siatublu.tributo t
                                where t.id_tributo in (select distinct v.id_tributo from siatublu.vi_lancamento_DA_aberto_pessoa v
                                    where v.id_pessoa = " + idPessoa.ToString()+") order by t.sigla";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(TributoCDL));

            IList<TributoCDL> list = query.List<TributoCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public IList<TributoCDL> GetTributosDividasTributariasPorPessoa(int idPessoa)
        {
            String SQLquery = @" select t.* from siatublu.tributo t
                                where t.id_tributo in (select distinct v.id_tributo from siatublu.vi_dividas_tributarias_pessoa v
                                    where v.id_pessoa = " + idPessoa.ToString() + ") ";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(TributoCDL));

            IList<TributoCDL> list = query.List<TributoCDL>();
            if (list != null)
                return list;
            else
                return null;
        }
    }
}
