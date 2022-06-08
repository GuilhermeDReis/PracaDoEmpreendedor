using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework.DAL;

namespace FEESC.Model.BLL.Siatu
{
        public class ViCarneLinhaABLL : GenericBLL<ViCarneLinhaACDL>
    {

        public IList<ViCarneLinhaACDL> SelectCarneLinhaAporIDImovel(int IdImovel)
        {
            string sql = @"select *  from siatublu.vi_carne_linha_a vicla where vicla.ID_IMOVEL = " + IdImovel;

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sql)
                    .AddEntity(typeof(ViCarneLinhaACDL));

            IList<ViCarneLinhaACDL> list = query.List<ViCarneLinhaACDL>();
            if (list != null)
                return list;
            else
                return null;        
        }

        
    }
}
