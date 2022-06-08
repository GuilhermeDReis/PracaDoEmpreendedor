using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.BLL;
using NHibernate;

namespace FEESC.Model.BLL.Siatu
{
    public class FiscalizServicoBLL : GenericBLL<FiscalizServicoCDL>
    {
        public IList<FiscalizServicoCDL> RetornaFiscalizServico(int id)
        {
            string sql = @"SELECT UNIQUE I.* " +
                          "  FROM SIATUBLU.FISCALIZ_SERVICO I " +
                          " WHERE I.ID_FISCALIZ_SERVICO = " + id.ToString();

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql).
                AddEntity(typeof(FiscalizServicoCDL));            
            IList<FiscalizServicoCDL> list = query.List<FiscalizServicoCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;
        }
    }
}
