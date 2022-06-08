namespace FEESC.Model.CDL.IFe {
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Model.CDL.Siatu;

    public class IfSimplesNacLogRetornoCDL : FEESC.Framework.CDL.GenericCDL
    {
        public string Cmc { get; set; }
        public string CpfCnpj { get; set; }
        public decimal ValorBaseCalc { get; set; }
        public int Incidencia { get; set; }
        public decimal ValorEsperadoNotaBlu { get; set; }
        public PessoaCDL Pessoa { get; set; }
        public IfTabRetornoErroCDL IfTabRetornoErro { get; set; }
    }
}
