using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.Visa
{
    [Serializable]
    public class ProcessoVigilanciaSanitariaCDL
    {
        private string _tipoFiscalizacao;
        private int _idProcesso;
        private int _idPessoa;
        private int _idImovel;
        private int _idImovelUnidade;
        private string _numProcesso;
        private int _numero;
        private int _exercicio;
        private string _tipoProcesso;
        private string _cpfCnpj;
        private string _razaoSocial;
        private string _nomeFantasia;
        private int _idFiscalizacao;
        private int _idAlvaraSanitario;
        private int _idLicencaTransporte;
        private string _endereco;
        private string _cep;
        private DateTime _dataRetorno;

        public string TipoFiscalizacao
        {
            get { return _tipoFiscalizacao; }
            set { _tipoFiscalizacao = value; }
        }

        public int IdProcesso
        {
            get { return _idProcesso; }
            set { _idProcesso = value; }
        }

        public int IdPessoa
        {
            get { return _idPessoa; }
            set { _idPessoa = value; }
        }

        public int IdImovel
        {
            get { return _idImovel; }
            set { _idImovel = value; }
        }

        public int IdImovelUnidade
        {
            get { return _idImovelUnidade; }
            set { _idImovelUnidade = value; }
        }

        public string NumProcesso
        {
            get { return _numProcesso; }
            set { _numProcesso = value; }
        }
    
        public string TipoProcesso
        {
            get { return _tipoProcesso; }
            set { _tipoProcesso = value; }
        }

        public string CpfCnpj
        {
            get { return _cpfCnpj; }
            set { _cpfCnpj = value; }
        }
        
        public string RazaoSocial
        {
            get { return _razaoSocial; }
            set { _razaoSocial = value; }
        }

        public string NomeFantasia
        {
            get { return _nomeFantasia; }
            set { _nomeFantasia = value; }
        }

        public int IdFiscalizacao
        {
            get { return _idFiscalizacao; }
            set { _idFiscalizacao = value; }
        }

        public int IdAlvaraSanitario
        {
            get { return _idAlvaraSanitario; }
            set { _idAlvaraSanitario = value; }
        }

        public int IdLicencaTransporte
        {
            get { return _idLicencaTransporte; }
            set { _idLicencaTransporte = value; }
        }
        
        public string Endereco
        {
            get { return _endereco; }
            set { _endereco = value; }
        }

        public string CEP
        {
            get { return _cep; }
            set { _cep = value; }
        }

        public DateTime DataRetorno
        {
            get { return _dataRetorno; }
            set { _dataRetorno = value; }
        }

        public int Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        public int Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }
    }
}
