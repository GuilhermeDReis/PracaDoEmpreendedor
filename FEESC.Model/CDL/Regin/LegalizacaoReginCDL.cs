using FEESC.Framework.CDL;
using FEESC.Model.Enums;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin
{
    public class LegalizacaoReginCDL : GenericCDL
    {
        public string CpfCnpj { get; set; }
        public EnumNaturezaJuridica NaturezaJuridica { get; set; }
        public string RazaoSocial {get;set;}
        public string SimplesNacional {get;set;}
        public string NumeroProtocoloViabilidade { get; set; }
        public DateTime DataInicioAtividade { get; set; }
        public string CnpjMatriz { get; set; }
        public string TipoUnidadeAuxiliar { get; set; }
        public string Telefone { get; set; }
        public ProtocoloReginCDL ProtocoloRegin  { get; set; }

    }


}
