using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Erp
{

    public class ErpAssuntoCDL : GenericCDL
    {
        private string _assunto;

        public virtual string Assunto
        {
            get { return this._assunto; }
            set { this._assunto = value; }
        }

        public override string ToString()
        {
            return _assunto;
        }
    }
}
