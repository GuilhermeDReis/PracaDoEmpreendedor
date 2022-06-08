using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework;
using System.Collections;

namespace FEESC.Model.BLL.Siatu {
    public class ImovelUnidadeHabiteseBLL : GenericBLL<ImovelUnidadeHabiteseCDL> {

        public IList<ImovelUnidadeHabiteseCDL> SelectHabitese(int IdImovelUnidade) {
            ViImovelUnidadeCDL ViImovelUnidade = Singleton<ViImovelUnidadeBLL>.Instance.SelectByKey(IdImovelUnidade);

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("ImovelUnidade", ViImovelUnidade));
            criteria.AddOrder(Order.Asc("DataHabitese"));
            return criteria.List<ImovelUnidadeHabiteseCDL>();
        }
    }
}
