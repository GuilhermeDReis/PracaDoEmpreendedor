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
    public class ViCarneLinhaBBLL : GenericBLL<ViCarneLinhaBCDL>
    {
        public IList<ViCarneLinhaBCDL> SelectCarneLinhaBporIDImovel(int IdImovel)
        {
            string sql = @"select * from siatublu.vi_carne_linha_b viclb where viclb.ID_IMOVEL = " + IdImovel + " and viclb.exercicio = " + DateTime.Now.Year.ToString();
// pra teste            string sql = @"select * from siatublu.vi_carne_linha_b viclb where viclb.ID_IMOVEL in(16373,231088,53178  ) and viclb.exercicio = " + DateTime.Now.Year.ToString();
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sql)
                    .AddEntity(typeof(ViCarneLinhaBCDL));

            IList<ViCarneLinhaBCDL> list = query.List<ViCarneLinhaBCDL>();
            if (list != null)
                return list;
            else
                return null;
        }
    }
}
