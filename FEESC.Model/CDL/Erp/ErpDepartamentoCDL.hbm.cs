using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Erp
{

    public class ErpDepartamentoCDL : GenericCDL
    {
        private string _departamento;

        public virtual string Departamento
        {
            get { return this._departamento; }
            set { this._departamento = value; }
        }

        public override string ToString()
        {
            return _departamento;
        }
    }
}
