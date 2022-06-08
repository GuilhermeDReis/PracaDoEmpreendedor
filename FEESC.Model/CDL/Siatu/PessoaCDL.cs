using System;

namespace FEESC.Model.CDL.Siatu
{
    public class PessoaCDL : FEESC.Framework.CDL.GenericCDL
    {
        public EnderecoCDL EnderecoCorrespondencia { get; set; }
        public EnderecoCDL EnderecoFisico { get; set; }
        public int? Tipo { get; set; }
        public virtual string CpfCnpj { get; set; }
        public virtual int? Cmc { get; set; }
        public virtual string Nome { get; set; }
        public virtual string NomeMae { get; set; }
        public virtual string NomeFantasia { get; set; }
        public virtual int PessoaTipo { get; set; }
        public virtual int? NumeroCadastro { get; set; }
        public virtual DateTime? DataCadastro { get; set; }
        public virtual string EnviadoProdam { get; set; }
        public virtual int IdPessoaCadastroUnico { get; set; }
    }
}
