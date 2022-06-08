namespace FEESC.Model.BLL.IFe
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL;
    using FEESC.Model.CDL.IFe;
    using NHibernate.Criterion;
    using NHibernate;
    using System.Data;
    using FEESC.Framework.DAL;
    


    public class ViPessoaProdamBLL : GenericBLL<ViPessoaProdamCDL>
    {
        public bool RetornaSeTemRegistro()
        {
            string sql = "SELECT count(*) QTD from SIATUBLU.VI_PESSOA_PRODAM";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql);
            Int32 count = Convert.ToInt32(query.UniqueResult());
            if (count > 0)
            {
                return true;
            }
            else
                return false;
        }
    }


}

