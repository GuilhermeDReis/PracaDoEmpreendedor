using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;

namespace FEESC.Model.BLL.Siatu
{
    public class WebCNDFinalidadeBLL : GenericBLL<WebCNDFinalidadeCDL>
    {
        public IList<WebCNDFinalidadeCDL> SelectFinalidadesByOrigem(string IndOrigem) {
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Eq("IndOrigem", IndOrigem));
                criteria.AddOrder(Order.Asc("Descricao"));
                return criteria.List<WebCNDFinalidadeCDL>();
        }
    }
}
