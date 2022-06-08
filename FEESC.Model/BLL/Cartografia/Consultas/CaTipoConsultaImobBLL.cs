using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Cartografia.Consultas;
using NHibernate;
using NHibernate.Criterion;

namespace FEESC.Model.BLL.Cartografia.Consultas
{
    public class CaTipoConsultaImobBLL: GenericBLL<CaTipoConsultaImobCDL>
    {

        public CaTipoConsultaImobCDL RetornaTipoConsultaEstabelecer()
        {
            ICriteria criterio = this.CreateCriteria();

            criterio.Add(Expression.Eq("Id", 2));

            return criterio.UniqueResult<CaTipoConsultaImobCDL>();

        }

        public CaTipoConsultaImobCDL RetornaTipoConsulta(Int32 idTipoConsulta) {
            return this.SelectByKey(idTipoConsulta);            
        }

    }
}
