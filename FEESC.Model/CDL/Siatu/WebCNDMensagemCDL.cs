using System;
using System.Data;
using System.Configuration;
using System.Web;

namespace FEESC.Model.CDL.Siatu
{
    public class WebCNDMensagemCDL : FEESC.Framework.CDL.GenericCDL {

        private String _descricao;

        public override string ToString() {
            return Descricao;
        }

        public String Descricao {
            get { return _descricao; }
            set { _descricao = value; }
        }
    }
}
