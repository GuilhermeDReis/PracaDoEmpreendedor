using FEESC.Model.CDL.SiatuWeb;

namespace FEESC.Model.CDL.Cartografia.Sefaz
{
    public class CaNaturezaJuridicaCDL : FEESC.Framework.CDL.GenericCDL
    {
        public virtual PessoaNaturezaJuridicaCDL NaturezaJuridica { get; set; }

        public virtual CaTipoNaturezaJuridicaCDL Tipo { get; set; }

        public string Descricao
        {
            get
            {
                if (NaturezaJuridica != null)
                    return NaturezaJuridica.Descricao;
                
                return null;
            }
        }

        public string Codigo
        {
            get
            {
                if (NaturezaJuridica != null)
                    return NaturezaJuridica.Codigo;

                return null;
            }
        }

    }
}
