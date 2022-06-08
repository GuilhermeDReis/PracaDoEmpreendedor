using System;
using System.Data;
using System.Configuration;
using System.Web;
using FEESC.Framework.DAL;
using NHibernate;
using System.Data.Common;
using NHibernate.Criterion;
using FEESC.Model.CDL.Erp;
using System.Collections.Generic;
using FEESC.Framework.BLL;

namespace FEESC.Model.BLL.Erp
{
    public class PercursoErpBLL : GenericBLL<PercursoErpCDL>
    {

        public IList<PercursoErpCDL> GetPercursoByChaveUnica(int? chaveUnica)
        {            
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("ChaveUnica", chaveUnica));
            criteria.AddOrder(Order.Asc("Sequencia"));
            IList<PercursoErpCDL> lista = criteria.List<PercursoErpCDL>();
            return lista;
        }

    }
}
