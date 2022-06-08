using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.Model.CDL.Faema.ProcessoLicenciamento
{
    public class FmCampoLicenciamentoCDL : GenericCDL
    {
        private CaCampoCDL _campo;       
        private GnProcessoCDL _processo;      

        private String _valor;
        private bool? _ativo;

        public bool? Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public GnProcessoCDL Processo
        {
            get { return _processo; }
            set { _processo = value; }
        }

        public CaCampoCDL Campo
        {
            get { return _campo; }
            set { _campo = value; }
        }
        
        public String Valor {
            get { return _valor; }
            set { _valor = value; }
        }
    }
}
