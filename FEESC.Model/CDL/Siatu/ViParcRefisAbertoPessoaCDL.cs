namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    [Serializable]
    public class ViParcRefisAbertoPessoaCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _idTributo;

        public int IdTributo
        {
            get { return _idTributo; }
            set { _idTributo = value; }
        }
        private string _tributo;

        public string Tributo
        {
            get { return _tributo; }
            set { _tributo = value; }
        }
        private string _confissao;

        public string Confissao
        {
            get { return _confissao; }
            set { _confissao = value; }
        }
        private string _exercicios;

        public string Exercicios
        {
            get { return _exercicios; }
            set { _exercicios = value; }
        }
        private string _numerocadastro;

        public string NumeroCadastro
        {
            get { return _numerocadastro; }
            set { _numerocadastro = value; }
        }
        private DateTime _dataGeracao;

        public DateTime DataGeracao
        {
            get { return _dataGeracao; }
            set { _dataGeracao = value; }
        }

        private int _idpessoa;

        public int IdPessoa
        {
            get { return _idpessoa; }
            set { _idpessoa = value; }
        }

        private int _qtdParcelas;

        public int QtdParcelas
        {
            get { return _qtdParcelas; }
            set { _qtdParcelas = value; }
        }

        private double _amortizacao;

        public double Amortizacao
        {
            get { return _amortizacao; }
            set { _amortizacao = value; }
        }

        private double _totalParcelado;

        public double TotalParcelado
        {
            get { return _totalParcelado; }
            set { _totalParcelado = value; }
        }

        private DateTime _dataVenc1Parcela;

        public DateTime DataVenc1Parcela
        {
            get { return _dataVenc1Parcela; }
            set { _dataVenc1Parcela = value; }
        }

        private double _abatimento;

        public double VlrAbatimento
        {
            get { return _abatimento; }
            set { _abatimento = value; }
        }
    }
}

