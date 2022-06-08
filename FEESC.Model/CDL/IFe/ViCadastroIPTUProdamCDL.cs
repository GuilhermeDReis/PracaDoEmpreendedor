namespace FEESC.Model.CDL.IFe {

    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    public class ViCadastroIPTUProdamCDL : GenericCDL
    {
        private int _numeroCadastro;

        public int NumeroCadastro
        {
            get { return _numeroCadastro; }
            set { _numeroCadastro = value; }
        }
        private string _inscricaoCadastral;
        
        public string InscricaoCadastral
        {
            get { return _inscricaoCadastral; }
            set { _inscricaoCadastral = value; }
        }
        private int _anoExercicio;

        public int AnoExercicio
        {
            get { return _anoExercicio; }
            set { _anoExercicio = value; }
        }
        private string _statusImovel;

        public string StatusImovel
        {
            get { return _statusImovel; }
            set { _statusImovel = value; }
        }
        private string _valorIptu;

        public string ValorIptu
        {
            get { return _valorIptu; }
            set { _valorIptu = value; }
        }
        private string _cpfCnpj;

        public string CpfCnpj
        {
            get { return _cpfCnpj; }
            set { _cpfCnpj = value; }
        }
        private string _nomeProprietario;

        public string NomeProprietario
        {
            get { return _nomeProprietario; }
            set { _nomeProprietario = value; }
        }
        private string _tipoLogradouro;

        public string TipoLogradouro
        {
            get { return _tipoLogradouro; }
            set { _tipoLogradouro = value; }
        }
        private string _logradouro;

        public string Logradouro
        {
            get { return _logradouro; }
            set { _logradouro = value; }
        }
        private string _numeroEndereco;

        public string NumeroEndereco
        {
            get { return _numeroEndereco; }
            set { _numeroEndereco = value; }
        }
        private string _complementoEndereco;

        public string ComplementoEndereco
        {
            get { return _complementoEndereco; }
            set { _complementoEndereco = value; }
        }
        private string _bairro;

        public string Bairro
        {
            get { return _bairro; }
            set { _bairro = value; }
        }
        private string _cidade;

        public string Cidade
        {
            get { return _cidade; }
            set { _cidade = value; }
        }
        private string _uf;

        public string Uf
        {
            get { return _uf; }
            set { _uf = value; }
        }
        private string _cep;

        public string Cep
        {
            get { return _cep; }
            set { _cep = value; }
        }
        private int _codigoCidade;

        public int CodigoCidade
        {
            get { return _codigoCidade; }
            set { _codigoCidade = value; }
        }
    }
}
