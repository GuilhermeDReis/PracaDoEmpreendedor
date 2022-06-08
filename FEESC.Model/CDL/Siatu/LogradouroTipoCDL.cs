using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class LogradouroTipoCDL : GenericCDL
    {
        private string _sigla;
        private string _descricao;

        public override string ToString() {
            return Descricao;
        }

        public string Sigla {
            get { return _sigla; }
            set { _sigla = value; }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }
    }
}
