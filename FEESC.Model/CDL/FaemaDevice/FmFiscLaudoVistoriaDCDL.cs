using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.FaemaDevice
{
    public class FmFiscLaudoVistoriaDCDL
    {
        private int _id;
        private int _numero;
        private int _exercicio;
        private DateTime _dataCriacao;
        private int _bairro;
        private int _logradouro;
        private string _complemento;
        private string _cpfCnpj;
        private string _nome;
        private string _laudo;
        private int _sisUsuario;
        private string _numEnd;
        private string _cep;
        private int _situacao;
        private string _telefone;
        private string _idsUsuarioFiscal;

        public string IdsUsuarioFiscal
        {
            get { return _idsUsuarioFiscal; }
            set { _idsUsuarioFiscal = value; }
        }

        public string Telefone
        {
            get { return _telefone; }
            set { _telefone = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int Situacao
        {
            get { return _situacao; }
            set { _situacao = value; }
        }

        public string NumEnd
        {
            get { return _numEnd; }
            set { _numEnd = value; }
        }
        public string Cep
        {
            get { return _cep; }
            set { _cep = value; }
        }

        public virtual int Numero
        {
            get { return this._numero; }
            set { this._numero = value; }
        }

        public virtual int Exercicio
        {
            get
            { return this._exercicio; }
            set
            { this._exercicio = value; }
        }

        public virtual DateTime DataCriacao
        {
            get
            { return this._dataCriacao; }
            set
            { this._dataCriacao = value; }
        }

        public virtual int Bairro
        {
            get
            { return this._bairro; }
            set
            { this._bairro = value; }
        }

        public virtual int Logradouro
        {
            get
            {
                return this._logradouro;
            }
            set
            {
                this._logradouro = value;
            }
        }

        public virtual string Complemento
        {
            get
            {
                return this._complemento;
            }
            set
            {
                this._complemento = value;
            }
        }

        public virtual string CpfCnpj
        {
            get
            {
                return this._cpfCnpj;
            }
            set
            {
                this._cpfCnpj = value;
            }
        }

        public virtual string Nome
        {
            get
            {
                return this._nome;
            }
            set
            {
                this._nome = value;
            }
        }

        public virtual string Laudo
        {
            get
            {
                return this._laudo;
            }
            set
            {
                this._laudo = value;
            }
        }

        public virtual int Usuario
        {
            get
            {
                return this._sisUsuario;
            }
            set
            {
                this._sisUsuario = value;
            }
        }

    }
}
