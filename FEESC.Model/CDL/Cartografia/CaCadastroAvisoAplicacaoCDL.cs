using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Cartografia
{
    public class CaCadastroAvisoAplicacaoCDL : FEESC.Framework.CDL.GenericCDL
    {
        public virtual CaCadastroAvisoCDL Aviso { get; set; }
        public virtual SisAplicacaoCDL Aplicacao { get; set; }
    }
}
