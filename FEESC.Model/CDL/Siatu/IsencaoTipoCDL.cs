using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu {
    public class IsencaoTipoCDL : GenericCDL {
        private string _tipoIsencao;
        private int _codigo;
        private string _descricao;

        public override string ToString()
        {
 	         return Descricao;
        }

        public string TipoIsencao {
            get { return _tipoIsencao; }
            set { _tipoIsencao = value; }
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
