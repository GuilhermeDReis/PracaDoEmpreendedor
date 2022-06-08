namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    [Serializable]
    public class ViParcelaAbertaRefisCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _nroParcela;

        public int NroParcela
        {
            get { return _nroParcela; }
            set { _nroParcela = value; }
        }
        private DateTime _dataVencimento;

        public DateTime DataVencimento
        {
            get { return _dataVencimento; }
            set { _dataVencimento = value; }
        }
        private double _valorParcela;

        public double ValorParcela
        {
            get { return _valorParcela; }
            set { _valorParcela = value; }
        }
        private double _total;

        public double Total
        {
            get { return _total; }
            set { _total = value; }
        }

        private double _selicMes;

        public double SelicMes
        {
            get { return _selicMes; }
            set { _selicMes = value; }
        }
        private DateTime _dataGeracao;

        public DateTime DataGeracao
        {
            get { return _dataGeracao; }
            set { _dataGeracao = value; }
        }
        private int _idDaParcelamento;

        public int IdDaParcelamento
        {
            get { return _idDaParcelamento; }
            set { _idDaParcelamento = value; }
        }
        private int _idIssParcelamento;

        public int IdIssParcelamento
        {
            get { return _idIssParcelamento; }
            set { _idIssParcelamento = value; }
        }

    }
}
