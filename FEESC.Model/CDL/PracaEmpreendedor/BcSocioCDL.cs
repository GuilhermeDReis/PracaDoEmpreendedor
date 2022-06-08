using FEESC.Framework.CDL;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.PracaEmpreendedor
{
    public class BcSocioCDL : FEESC.Framework.CDL.GenericCDL
    {
        private BcBoletimInformacaoCDL _boletimInformacao;

        private string _nome;

        private string _cpf;

        private string _nomeMae;

        private System.DateTime _dataNascimento;

        private string _rg;

        private string _orgaoExpedidor;

        private string _telefone;

        private int? _idLogradouro;

        private int? _idBairro;

        private int? _idMunicipio;

        private int? _idEstado;

        private string _descLogradouro;

        private string _numero;

        private string _descBairro;

        private string _complemento;

        private string _cep;

        private double _participacao;

        private bool _socioAdministrador;

        private int? _idQualificacao;

        private string _email;

        private bool _apenasAdministrador;

        public virtual BcBoletimInformacaoCDL BoletimInformacao
        {
            get
            {
                return this._boletimInformacao;
            }
            set
            {
                this._boletimInformacao = value;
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

        public virtual string Cpf
        {
            get
            {
                return this._cpf;
            }
            set
            {
                this._cpf = value;
            }
        }

        public virtual string CpfFormatado
        {
            get
            {
                if (string.IsNullOrEmpty(Cpf))
                    return "";
                string mask = Cpf.Length == 11 ? @"000\.000\.000\-00" : @"00\.000\.000\/0000\-00";
                return Convert.ToDouble(Cpf).ToString(mask);
            }
        }

        public virtual string NomeMae
        {
            get
            {
                return this._nomeMae;
            }
            set
            {
                this._nomeMae = value;
            }
        }

        public virtual System.DateTime DataNascimento
        {
            get
            {
                return this._dataNascimento;
            }
            set
            {
                this._dataNascimento = value;
            }
        }

        public virtual string Rg
        {
            get
            {
                return this._rg;
            }
            set
            {
                this._rg = value;
            }
        }

        public virtual string OrgaoExpedidor
        {
            get
            {
                return this._orgaoExpedidor;
            }
            set
            {
                this._orgaoExpedidor = value;
            }
        }

        public virtual string Telefone
        {
            get
            {
                return this._telefone;
            }
            set
            {
                this._telefone = value;
            }
        }

        public virtual int? IdLogradouro
        {
            get
            {
                return this._idLogradouro;
            }
            set
            {
                this._idLogradouro = value;
            }
        }

        public virtual int? IdBairro
        {
            get
            {
                return this._idBairro;
            }
            set
            {
                this._idBairro = value;
            }
        }

        public virtual int? IdMunicipio
        {
            get
            {
                return this._idMunicipio;
            }
            set
            {
                this._idMunicipio = value;
            }
        }

        public virtual int? IdEstado
        {
            get
            {
                return this._idEstado;
            }
            set
            {
                this._idEstado = value;
            }
        }

        public virtual string DescLogradouro
        {
            get
            {
                return this._descLogradouro;
            }
            set
            {
                this._descLogradouro = value;
            }
        }

        public virtual string Numero
        {
            get
            {
                return this._numero;
            }
            set
            {
                this._numero = value;
            }
        }

        public virtual string DescBairro
        {
            get
            {
                return this._descBairro;
            }
            set
            {
                this._descBairro = value;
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

        public virtual string Cep
        {
            get
            {
                return this._cep;
            }
            set
            {
                this._cep = value;
            }
        }

        public virtual double Participacao
        {
            get
            {
                return this._participacao;
            }
            set
            {
                this._participacao = value;
            }
        }

        public virtual bool SocioAdministrador
        {
            get
            {
                return this._socioAdministrador;
            }
            set
            {
                this._socioAdministrador = value;
            }
        }

        public virtual int? IdQualificacao
        {
            get
            {
                return this._idQualificacao;
            }
            set
            {
                this._idQualificacao = value;
            }
        }

        public virtual string Email
        {
            get
            {
                return this._email;
            }
            set
            {
                this._email = value;
            }
        }

        public virtual bool ApenasAdministrador
        {
            get
            {
                return this._apenasAdministrador;
            }
            set
            {
                this._apenasAdministrador = value;
            }
        }
    }
}
