using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Framework.DAL;
using System.Data;
using FEESC.Framework.CDL;
using FEESC.Framework;

namespace FEESC.Model.BLL.Siatu
{
    public class ViParcRefisAbertoPessoaBLL : GenericBLL<ViParcRefisAbertoPessoaCDL>
    {

        public IList<ViParcRefisAbertoPessoaCDL> GetParcelamentosAbertoPorPessoa(int idPessoa)
        {
            String SQLquery = @" select v.* from siatublu.VI_PARC_REFIS_ABERTO_PESSOA v
                                    where v.id_pessoa = " + idPessoa.ToString() + " order by v.tributo,v.id_da_parcelamento";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViParcRefisAbertoPessoaCDL));

            IList<ViParcRefisAbertoPessoaCDL> list = query.List<ViParcRefisAbertoPessoaCDL>();
            if (list != null)
                return list;
            else
                return null;
        }


        public bool VerificaLancamentoJaParcelado(int idLancamento)
        {
            String SQLquery = @" select l.* from siatublu.lancamento L,siatublu.da_parc_lanc dpl
                                    where dpl.id_lancamento=l.id_lancamento and L.ID_LANCAMENTO=" + idLancamento;

            /*IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> list = query.List<LancamentoCDL>();*/

            IQuery query = Singleton<ConsultaBLL>.Instance.CurrentSession.CreateSQLQuery(SQLquery);
            IList<object> lista = query.List<object>();
            return lista.Count > 0;

        }

        public IList<LancamentoCDL> RetornaLancamentosDoParcelamento(int idParcelamento, int idTributo)
        {
            String SQLquery;
            if (idTributo == 16)
                SQLquery = @" select l.* from siatublu.VI_LANCAMENTO l
                                    where exists (select 0 from siatublu.iss_parcelamento dp,siatublu.iss_parc_lanc dpl
                                                   where dp.id_iss_parcelamento = dpl.id_iss_parcelamento
                                                     and dpl.id_lancamento = l.id_lancamento
                                                     and dp.id_iss_parcelamento = " + idParcelamento.ToString() + ")";

            else
                SQLquery = @" select l.* from siatublu.VI_LANCAMENTO l
                                    where exists (select 0 from siatublu.da_parcelamento dp,siatublu.da_parc_lanc dpl
                                                   where dp.id_da_parcelamento = dpl.id_da_parcelamento
                                                     and dpl.id_lancamento = l.id_lancamento
                                                     and dp.id_da_parcelamento = " + idParcelamento.ToString() + ")";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(LancamentoCDL));

            IList<LancamentoCDL> list = query.List<LancamentoCDL>();
            if (list != null)
                return list;
            else
                return null;
        }
    }
}
