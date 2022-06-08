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
    public class ViParcelaCarneBLL : GenericBLL<ViParcelaCarneCDL>
    {
        public IList<ViParcelaCarneCDL> RetornarTodasAsParcelasDoLancamento(int idLancamento)
        {
            var sql = @"select * from siatublu.vi_parcela_carne where id_lancamento = " + idLancamento;
            return ExecutaSqlQuery(sql);
        }

        public IList<ViParcelaCarneCDL> GetParcelasLancamento(int idLancamento)
        {
            String SQLquery = @" select v4.*
                                 from SIATUBLU.VI_PARCELA_CARNE v4
                                 where v4.id_lancamento = " + idLancamento.ToString()
                                 + @"  and exists (select 0
                                          from SIATUBLU.vi_carne_parcelas_abertas v2
                                          where v4.ID_CARNE = v2.ID_CARNE
                                          and v4.ID_PARCELA = v2.ID_PARCELA)";
            IQuery query = ConnectionFactory.Instance().
                Session.GetCurrentSession().CreateSQLQuery(SQLquery).AddEntity(typeof(ViParcelaCarneCDL));
            IList<ViParcelaCarneCDL> list = query.List<ViParcelaCarneCDL>();
            if (list.Count > 0)
                return list;
            else return null;
        }

        public ViParcelaCarneCDL GetParcelaZeroOuUmPaga(int idLancamento)
        {
            String SQLquery = @"select DISTINCT v.*
                                from SIATUBLU.VI_PARCELA_CARNE v
                                 where v.DATA_PAGAMENTO is NOT null
                                   AND v.NRO_PARCELA IN (0, 1)
                                   and id_lancamento = " + idLancamento.ToString();

            IQuery query = ConnectionFactory.Instance().
                Session.GetCurrentSession().CreateSQLQuery(SQLquery).AddEntity(typeof(ViParcelaCarneCDL));
            IList<ViParcelaCarneCDL> list = query.List<ViParcelaCarneCDL>();
            if (list.Count > 0)
                return list[0];
            else
                return null;
        }
    }
}
