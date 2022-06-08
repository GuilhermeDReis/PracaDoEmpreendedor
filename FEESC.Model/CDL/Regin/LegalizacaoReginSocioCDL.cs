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
    public class LegalizacaoReginSocioCDL : GenericCDL
    {
        public LegalizacaoReginCDL LegalizacaoReginCDL { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string NomeMae { get; set; }
        public int Tipo { get; set; }
        public int PercentualParticipacao { get; set; }
        public string SocioAdministrador { get; set; }
        public string ApenasAdministrador { get; set; }
        public EQualificacao Qualificacao { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Rg { get; set; }
        public string OrgaoExpedidor { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public string LogradouroTipo { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string Municipio { get; set; }
        public string Estado { get; set; }
        public string Cep { get; set; }     

    }

    public class PersistentEnumQualificacao : PersistentEnumType
    {
        public PersistentEnumQualificacao()
            : base(typeof(EQualificacao))
        { }
    }
}
