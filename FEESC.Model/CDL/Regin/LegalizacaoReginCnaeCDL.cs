using FEESC.Framework.CDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin
{
    public class LegalizacaoReginCnaeCDL : GenericCDL
    {
        public string Codigo { get; set; }
        public string Descricao { get; set; }
        public string AtividadePrimaria { get; set; }
        public LegalizacaoReginCDL LegalizacaoReginCDL { get; set; }

    }
}
