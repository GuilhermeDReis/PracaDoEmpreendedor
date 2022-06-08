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
    public class ViParcelaAbertaRefisBLL : GenericBLL<ViParcelaAbertaRefisCDL>
    {

        public IList<ViParcelaAbertaRefisCDL> GetParcelaAbertaRefisPorParcelamento(int idTributo, int idParcelamento)
        {
            String SQLquery = @" select v.* from siatublu.vi_parcela_aberta_refis v";
            if ((idTributo == 16) || (idTributo == 173))
                SQLquery += " where v.id_iss_parcelamento=" + idParcelamento.ToString();
            else
                SQLquery += " where v.id_da_parcelamento=" + idParcelamento.ToString();
            SQLquery += "order by v.nro_parcela";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViParcelaAbertaRefisCDL));

            IList<ViParcelaAbertaRefisCDL> list = query.List<ViParcelaAbertaRefisCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public IList<LancamentoCDL> GetLancamentosParcelamento(int idTributo, int idParcelamento)
        {
            String SQLquery;
            if ((idTributo == 16) || (idTributo == 173))
            {
                SQLquery = @" select l.* from siatublu.vi_lancamento l,siatublu.iss_parc_lanc ipl";
                SQLquery += " where l.id_lancamento = ipl.id_lancamento and ipl.id_iss_parcelamento=" + idParcelamento.ToString();
            }
            else
            {
                SQLquery = @" select l.* from siatublu.vi_lancamento l,siatublu.da_parc_lanc dpl";
                SQLquery += " where l.id_lancamento = dpl.id_lancamento and dpl.id_da_parcelamento=" + idParcelamento.ToString();
            }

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

        public LancamentoCDL GetLancamentoParcelamento(int idTributo, int idParcelamento)
        {
            String SQLquery;
            if ((idTributo == 16) || (idTributo == 173))
            {
                SQLquery = @" select l.* from siatublu.vi_lancamento l,siatublu.iss_parc_lanc ipl";
                SQLquery += " where l.id_lancamento = ipl.id_lancamento and ipl.id_iss_parcelamento=" + idParcelamento.ToString() + " and rownum<=1";
            }
            else
            {
                SQLquery = @" select l.* from siatublu.vi_lancamento l,siatublu.da_parc_lanc dpl";
                SQLquery += " where l.id_lancamento = dpl.id_lancamento and dpl.id_da_parcelamento=" + idParcelamento.ToString() + " and rownum<=1";
            }

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(LancamentoCDL));

            return query.UniqueResult<LancamentoCDL>(); ;
        }
    }
}
