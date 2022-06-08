using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework;

namespace FEESC.Model.BLL.Siatu {
    public class ImunidadeBLL : GenericBLL<ImunidadeCDL> {

        public IList<ImunidadeCDL> SelectImunidades(int IdImovel) {
            String sql = "SELECT * FROM SIATUBLU.IMUNIDADE WHERE ID_IMOVEL=" + IdImovel.ToString();
            return CurrentSession.CreateSQLQuery(sql)
                .AddEntity(typeof(ImunidadeCDL))
                .List<ImunidadeCDL>();
        }
    }
}
