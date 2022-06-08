using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using FEESC.Framework.BLL;

namespace FEESC.Model.BLL.Cartografia.ClasseBase
{
    public class BaseConsultaAtivFaemaBLL: GenericBLL<BaseConsultaAtivFaemaCDL>
    {
        public IList<BaseConsultaAtivFaemaCDL> retornaAtividadesConsulta(int pidConsulta ) {
            string sql = string.Format("SELECT * FROM CA_CONSULTA_ATIV_FAEMA WHERE ID_CONSULTA = {0}", pidConsulta.ToString());
            return this.ExecutaSqlQuery(sql);
        }
    }
}
