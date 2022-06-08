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
    using System.Data.OracleClient;

    public class ViCadastroCadinProdamBLL : GenericBLL<ViCadastroCadinProdamCDL>
    {
        public IList<ViCadastroCadinProdamCDL> RetornaCadastroCadin()
        {
            try
            {
                string sql = @" SELECT VCP.ID, VCP.TIPODOCUMENTO, VCP.NUMERODOCUMENTO FROM SIATUBLU.VI_CADASTROCADIN_PRODAM VCP ";

                IQuery query = this.CurrentSession.
                    CreateSQLQuery(sql).
                    AddEntity(typeof(ViCadastroCadinProdamCDL));

                return query.List<ViCadastroCadinProdamCDL>();
            }
            catch (Exception e)
            {
                string mes = e.Message;//recupera o erro!
                return new List<ViCadastroCadinProdamCDL>();
            }
        }
    }
}

