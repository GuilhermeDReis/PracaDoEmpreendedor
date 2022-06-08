using System;
using System.Data;
using System.Configuration;
using System.Web;

namespace FEESC.Model.CDL.Siatu
{
    public class WebCNDFinalidadeCDL: FEESC.Framework.CDL.GenericCDL {

        private String _descricao;
        private String _indOrigem;

        public override string ToString() {
            return Descricao;
        }

        public String IndOrigem {
            get { return _indOrigem; }
            set { _indOrigem = value; }
        }

        public String Descricao {
            get { return _descricao; }
            set { _descricao = value; }
        }

    }
}
