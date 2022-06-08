using FEESC.Framework.CDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin
{
    public class LegalizacaoReginContadorCDL : GenericCDL
    {
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string Email {get;set;}
        public string Telefone {get;set;}
        public LegalizacaoReginCDL LegalizacaoReginCDL { get; set; }


    }
}
