namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    [Serializable]
    public class ViLancamentoTaxaCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _idPessoa;

        public int IdPessoa
        {
            get { return _idPessoa; }
            set { _idPessoa = value; }
        }

        private int _exercicio;

        public int Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }

        private double _valorLancamento;

        public double ValorLancamento
        {
            get { return _valorLancamento; }
            set { _valorLancamento = value; }
        }

        private string _processo;

        public string Processo
        {
            get { return _processo; }
            set { _processo = value; }
        }

        private string _descricaoTaxa;

        public string DescricaoTaxa
        {
            get { return _descricaoTaxa; }
            set { _descricaoTaxa = value; }
        }
    }
}
