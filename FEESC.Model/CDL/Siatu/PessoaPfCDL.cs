using System;

namespace FEESC.Model.CDL.Siatu
{
    public class PessoaPfCDL : FEESC.Framework.CDL.GenericCDL, IComparable
    {
        public virtual string Nome { get; set; }
        public virtual DateTime DataNascimento { get; set; }
        public virtual string CpfCnpj { get; set; }
        public virtual string NomeMae { get; set; }
        public virtual string Rg { get; set; }
        public virtual string OrgaoExpedidor { get; set; }
        public virtual string Email { get; set; }
        public virtual string Telefone { get; set; }
        public virtual string Fax { get; set; }
        public virtual string TituloInscricao { get; set; }
        public virtual string TituloZona { get; set; }
        public virtual bool ProfissionalLiberal { get; set; }
        public virtual string TituloSecao { get; set; }
        public virtual string MatriculaOrgaoRegistro { get; set; }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;

            PessoaPfCDL x = obj as PessoaPfCDL;

            if (this.NomeMae.CompareTo(x.NomeMae) != 0)
            {
                return this.NomeMae.CompareTo(x.NomeMae);
            }
            else if (this.Telefone.CompareTo(x.Telefone) != 0)
            {
                return this.Telefone.CompareTo(x.Telefone);
            }
            else if (this.Rg.CompareTo(x.Rg) != 0)
            {
                return this.Rg.CompareTo(x.Rg);
            }
            else if (this.Email.CompareTo(x.Email) != 0)
            {
                return this.Email.CompareTo(x.Email);
            }
            else if (this.OrgaoExpedidor.CompareTo(x.OrgaoExpedidor) != 0)
            {
                return this.OrgaoExpedidor.CompareTo(x.OrgaoExpedidor);
            }
            else if (this.DataNascimento.CompareTo(x.DataNascimento) != 0)
            {
                return this.DataNascimento.CompareTo(x.DataNascimento);
            }
            else if (this.Id.CompareTo(x.Id) != 0)
            {
                return this.Id.CompareTo(x.Id);
            }
            else
            {
                return 0;
            }
        }
    }
}
