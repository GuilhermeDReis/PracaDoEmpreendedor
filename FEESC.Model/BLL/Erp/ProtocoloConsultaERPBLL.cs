using System;
using System.Data;
using System.Configuration;
using System.Web;
using FEESC.Framework.DAL;
using NHibernate;
using System.Data.Common;
using NHibernate.Criterion;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Erp;
using FEESC.Framework.BLL;

namespace FEESC.Model.BLL.ERP
{
    public class ProtocoloConsultaERPBLL : GenericBLL<ProtocoloConsultaERPCDL>
    {
        public ProtocoloConsultaERPCDL RetornaProtocoloPorChaveUnica(int chaveUnica)
        {
            string sql = "SELECT * FROM ERP.erp$_protocolo_consulta_v T WHERE T.CHAVE_UNICA = " + chaveUnica;

            return ExecutaSqlQueryUniqueResultEntity(sql);
        }
    } 
}
