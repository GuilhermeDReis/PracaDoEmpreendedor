using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Siatu
{
    public class ViParcelaGuiaBLL : GenericBLL<ViParcelaGuiaCDL>
    {
        public IList<ViParcelaGuiaCDL> GetParcelasGuiaLancamento(int idLancamento)
        {
            String SQLquery = @" select v.*
                                 from SIATUBLU.VI_PARCELA_GUIA v
                                 where v.id_lancamento = " + idLancamento.ToString();
            IQuery query = ConnectionFactory.Instance().
                Session.GetCurrentSession().CreateSQLQuery(SQLquery).AddEntity(typeof(ViParcelaGuiaCDL));
            IList<ViParcelaGuiaCDL> list = query.List<ViParcelaGuiaCDL>();
            if (list.Count > 0)
                return list;
            else return null;
        }

        public ViParcelaGuiaCDL GetLancamento(int idLancamento)
        {
            String SQLquery = @" select v.*
                                 from SIATUBLU.VI_PARCELA_GUIA v
                                 where v.DATA_PAGAMENTO is not null 
                                   and v.id_lancamento = " + idLancamento.ToString();
            IQuery query = ConnectionFactory.Instance().
                Session.GetCurrentSession().CreateSQLQuery(SQLquery).AddEntity(typeof(ViParcelaGuiaCDL));
            IList<ViParcelaGuiaCDL> list = query.List<ViParcelaGuiaCDL>();
            if (list.Count > 0)
                return list[0];
            else
                return null;
        }


    }
}
