namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    [Serializable]
    public class ViParcelaCarneCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _idLancamento;
        private int _nroParcela;
        private DateTime _dataVencimento;
        private DateTime _dataPagamento;
        private double _valorParcela;
        private double _valorPago;
        private double _saldoParcela;
        private double _valorAutenticado;
        private int _idCarne;
        private int _idTipoParcelamento;        

        public int IdLancamento
        {
            get { return _idLancamento; }
            set { _idLancamento = value; }
        }

        public int NroParcela
        {
            get { return _nroParcela; }
            set { _nroParcela = value; }
        }

        public DateTime DataVencimento
        {
            get { return _dataVencimento; }
            set { _dataVencimento = value; }
        }

        public DateTime DataPagamento
        {
            get { return _dataPagamento; }
            set { _dataPagamento = value; }
        }


        public double ValorParcela
        {
            get { return _valorParcela; }
            set { _valorParcela = value; }
        }

        public double ValorPago
        {
            get { return _valorPago; }
            set { _valorPago = value; }
        }
                
        public double SaldoParcela
        {
            get { return _saldoParcela; }
            set { _saldoParcela = value; }
        }

        public double ValorAutenticado
        {
            get { return _valorAutenticado; }
            set { _valorAutenticado = value; }
        }

        public int IdCarne
        {
            get { return _idCarne; }
            set { _idCarne = value; }
        }

        public int IdTipoParcelamento
        {
            get { return _idTipoParcelamento; }
            set { _idTipoParcelamento = value; }
        }



    }
}
