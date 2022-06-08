using System;

namespace FEESC.Model.CDL.Cartografia
{
    public class CaCadastroAvisoCDL : Framework.CDL.GenericCDL
    {
        public virtual string Descricao { get; set; }
        public virtual byte[] Conteudo { get; set; }
        public virtual DateTime DataInicial { get; set; }
        public virtual DateTime DataFinal { get; set; }
    }
}
