namespace FEESC.Model.CDL.IFe {

    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    public class ViCadastroCadinProdamCDL : GenericCDL
    {
        private Int64 _numeroDocumento;//long
        private int _tipoDocumento;

        public Int64 NumeroDocumento
        {
            get { return _numeroDocumento; }
            set { _numeroDocumento = value; }
        }        

        public int TipoDocumento
        {
            get { return _tipoDocumento; }
            set { _tipoDocumento = value; }
        }
    }
}
