namespace FEESC.Model.CDL.IFe {
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Model.CDL.Siatu;

    public class IfCadinLogRetornoCDL : FEESC.Framework.CDL.GenericCDL
    {
        public DateTime DataOperacao { get; set; }
        public string DetalheExecucao { get; set; }
        public string MensagemExecucao { get; set; }
        public Int64 NumeroDocumento { get; set; }
        public int TipoDocumento { get; set; }
        public IfTabRetornoErroCDL IfTabRetornoErro { get; set; }
    }
}
