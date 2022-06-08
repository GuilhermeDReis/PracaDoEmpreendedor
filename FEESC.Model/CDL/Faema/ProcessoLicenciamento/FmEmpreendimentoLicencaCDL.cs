using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.Model.CDL.Faema.ProcessoLicenciamento
{
    public class FmEmpreendimentoLicencaCDL : GenericCDL
    {
        private Boolean _ativo;
        public Boolean Ativo {
            get { return _ativo; }
            set { _ativo = value; }
        }

        private CaTipoConsultaImobCDL _tipoConsulta;
        public CaTipoConsultaImobCDL TipoConsulta {
            get { return _tipoConsulta; }
            set { _tipoConsulta = value; }
        }

        private String _descricao;
        public String Descricao {
            get { return _descricao; }
            set { _descricao = value; }
        }
    }
}
