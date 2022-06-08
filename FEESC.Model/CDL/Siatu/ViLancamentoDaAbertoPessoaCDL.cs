namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    [Serializable]
    public class ViLancamentoDaAbertoPessoaCDL : FEESC.Framework.CDL.GenericCDL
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
        private string _exercicio;

        public string Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }
        private DateTime _dataEmissao;

        public DateTime DataEmissao
        {
            get { return _dataEmissao; }
            set { _dataEmissao = value; }
        }
        private DateTime _dataAceite;

        public DateTime DataAceite
        {
            get { return _dataAceite; }
            set { _dataAceite = value; }
        }
        private double _valorPrincipal;

        public double ValorPrincipal
        {
            get { return _valorPrincipal; }
            set { _valorPrincipal = value; }
        }
        private double _valorPrincipalAtualizado;

        public double ValorPrincipalAtualizado
        {
            get { return _valorPrincipalAtualizado; }
            set { _valorPrincipalAtualizado = value; }
        }
        private double _correcao;

        public double Correcao
        {
            get { return _correcao; }
            set { _correcao = value; }
        }
        private double _juros;

        public double Juros
        {
            get { return _juros; }
            set { _juros = value; }
        }
        private double _jurosFiscais;

        public double JurosFiscais
        {
            get { return _jurosFiscais; }
            set { _jurosFiscais = value; }
        }
        private double _multa;

        public double Multa
        {
            get { return _multa; }
            set { _multa = value; }
        }
        private double _multaInfracao;

        public double MultaInfracao
        {
            get { return _multaInfracao; }
            set { _multaInfracao = value; }
        }
        private double _subtotal;

        public double Subtotal
        {
            get { return _subtotal; }
            set { _subtotal = value; }
        }
        private double _desconto;

        public double Desconto
        {
            get { return _desconto; }
            set { _desconto = value; }
        }
        private double _total;

        public double Total
        {
            get { return _total; }
            set { _total = value; }
        }
        private double _valorPago;

        public double ValorPago
        {
            get { return _valorPago; }
            set { _valorPago = value; }
        }

        private double _aliquota;

        public double Aliquota
        {
            get { return _aliquota; }
            set { _aliquota = value; }
        }

        private int _idImovel;

        public int IdImovel
        {
            get { return _idImovel; }
            set { _idImovel = value; }
        }
        private int _idPessoa;

        public int IdPessoa
        {
            get { return _idPessoa; }
            set { _idPessoa = value; }
        }
        private int _pessoaTipo;

        public int PessoaTipo
        {
            get { return _pessoaTipo; }
            set { _pessoaTipo = value; }
        }

        private int _idLancamentoSituacaoMotivo;

        public int IdLancamentoSituacaoMotivo
        {
            get { return _idLancamentoSituacaoMotivo; }
            set { _idLancamentoSituacaoMotivo = value; }
        }

        private string _motivo;

        public string Motivo
        {
            get { return _motivo; }
            set { _motivo = value; }
        }

        private string _numero_cadastro;

        public string Numero_Cadastro
        {
            get { return _numero_cadastro; }
            set { _numero_cadastro = value; }
        }
    }
}
