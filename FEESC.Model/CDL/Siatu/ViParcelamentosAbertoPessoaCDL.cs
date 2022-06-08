namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    [Serializable]
    public class ViParcelamentosAbertoPessoaCDL : FEESC.Framework.CDL.GenericCDL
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
        private string _tipo;

        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }
        private string _confissao;

        public string Confissao
        {
            get { return _confissao; }
            set { _confissao = value; }
        }
        private double _realtotal;

        public double RealTotal
        {
            get { return _realtotal; }
            set { _realtotal = value; }
        }

        private double _saldoparcela;

        public double SaldoParcela
        {
            get { return _saldoparcela; }
            set { _saldoparcela = value; }
        }

        private int _idpessoa;

        public int IdPessoa
        {
            get { return _idpessoa; }
            set { _idpessoa = value; }
        }
        private int _numerocadastro;

        public int NumeroCadastro
        {
            get { return _numerocadastro; }
            set { _numerocadastro = value; }
        }
        private string _exercicios;

        public string Exercicios
        {
            get { return _exercicios; }
            set { _exercicios = value; }
        }       
    }
}
