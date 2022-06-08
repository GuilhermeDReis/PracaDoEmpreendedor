namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    [Serializable]
    public class ViLancamentoCarneCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _idLancamento;

        public int IdLancamento
        {
            get { return _idLancamento; }
            set { _idLancamento = value; }
        }
      
        private int _numeroCadastro;

        public int NumeroCadastro
        {
            get { return _numeroCadastro; }
            set { _numeroCadastro = value; }
        }
        private double _totalAberto;

        public double TotalAberto
        {
            get { return _totalAberto; }
            set { _totalAberto = value; }
        }

        private int _exercicio;

        public int Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }

        private int _idTributo;

        public int IdTributo
        {
            get { return _idTributo; }
            set { _idTributo = value; }
        }

        private int _idItbi;

        public int IdItbi
        {
            get { return _idItbi; }
            set { _idItbi = value; }
        }

        private string _origem;

        public string Origem
        {
            get { return _origem; }
            set { _origem = value; }
        }

        private int _idOrigem;

        public int IdOrigem
        {
            get { return _idOrigem; }
            set { _idOrigem = value; }
        }
    }
}
