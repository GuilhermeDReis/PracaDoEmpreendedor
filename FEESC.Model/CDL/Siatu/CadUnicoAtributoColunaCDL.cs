namespace FEESC.Model.CDL.Siatu
{
    public class CadUnicoAtributoColunaCDL : FEESC.Framework.CDL.GenericCDL
    {
        public virtual string Tabela { get; set; }
        public virtual string Coluna { get; set; }
        public virtual string Classe { get; set; }
        public virtual string Propriedade { get; set; }
        public virtual int TipoPessoa { get; set; }
        public virtual int IdAtributo { get; set; }

        public virtual string DescricaoAtributo { get; set; }
    }
}
