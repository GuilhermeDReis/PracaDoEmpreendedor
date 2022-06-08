using System;
using System.Data;
using System.Configuration;
using System.Web;

namespace FEESC.Model.CDL.Siatu {
    public class TipoWebCNDCDL : FEESC.Framework.CDL.GenericCDL {

        private int _Codigo;
        private String _Descricao;

        public override string ToString() {
            return Descricao;
        }

        public int Codigo {
            get { return _Codigo; }
            set { _Codigo = value; }
        }
        
        public String Descricao {
            get { return _Descricao; }
            set { _Descricao = value; }
        }

    }
}
