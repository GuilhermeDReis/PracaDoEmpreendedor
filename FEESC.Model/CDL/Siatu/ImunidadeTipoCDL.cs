using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu {
    public class ImunidadeTipoCDL : GenericCDL {
        private int _codigo;
        private string _descricao;

        public override string ToString() {
            return Descricao;
        }

        public int Codigo {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public string Descricao {
            get { return _descricao; }
            set { _descricao = value; }
        }
    }
}
