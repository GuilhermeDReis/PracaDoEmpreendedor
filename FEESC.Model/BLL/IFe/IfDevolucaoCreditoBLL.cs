namespace FEESC.Model.BLL.IFe {
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL;
    using FEESC.Model.CDL.IFe;
    using NHibernate;
    using FEESC.Framework.DAL;
    using System.Data;
    using FEESC.Model.CDL.Siatu;
    using System.Collections;
    using NHibernate.Mapping;
    using System.Data.OracleClient;

    public class IfDevolucaoCreditoBLL : GenericBLL<IfDevolucaoCreditoCDL>
    {
        public IList<IfDevolucaoCreditoCDL> RetornaRegistros()
        {
            string sql = @"SELECT * " +
                          "  FROM SIATUBLU.IF_DEVOLUCAO_CREDITO ";

            IQuery query = this.CurrentSession.
              CreateSQLQuery(sql.ToString()).
              AddEntity(typeof(IfDevolucaoCreditoCDL));
            return (query.List<IfDevolucaoCreditoCDL>());            
        }
    }
}
