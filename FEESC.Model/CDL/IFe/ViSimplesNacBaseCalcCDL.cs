namespace FEESC.Model.CDL.IFe
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using System.Collections;

    public class ViSimplesNacBaseCalcCDL : GenericCDL
    {
        private string _cpfCnpj;
        private string _incidencia;
        private decimal _baseCalculo;
        private DateTime _competenciaConstanteGuia;       

        public string CpfCnpj
        {
            get { return _cpfCnpj; }
            set { _cpfCnpj = value; }
        }

        public string Incidencia
        {
            get { return _incidencia; }
            set { _incidencia = value; }
        }

        public decimal BaseCalculo
        {
            get { return _baseCalculo; }
            set { _baseCalculo = value; }
        }

        public DateTime CompetenciaConstanteGuia
        {
            get { return _competenciaConstanteGuia; }
            set { _competenciaConstanteGuia = value; }
        }
    }
}
