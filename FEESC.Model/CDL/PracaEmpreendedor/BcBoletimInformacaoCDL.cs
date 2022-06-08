using FEESC.Framework.CDL;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Siatu;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace FEESC.Model.CDL.PracaEmpreendedor
{
    public class BcBoletimInformacaoCDL : FEESC.Framework.CDL.GenericCDL
    {
        public virtual CaConsultaCDL Consulta { get; set; }

        public string NumeroProtocoloLegalizacao { get; set; }

        public string NumeroProtocoloViabilidade { get; set; }

        public ProcessoCDL Processo { get; set; }

        private BcBoletimTipoServico _tipoServico;

        private string _razaoSocial;

        private string _razaoSocialAnterior;

        private string _nomeFantasia;

        private string _cpfCnpj;

        private string _cmc;

        private System.DateTime _dataAbertura;

        private System.DateTime? _dataEncerramento;

        private BcBoletimTipoEmpresa _tipo;

        private string _observacao;

        private int? _numeroEmpregados;

        private string _telefone;

        private string _email;

        private string _nomeContador;

        private string _emailContador;

        private string _telefoneContador;

        private int? _idResponsavelAnalise;

        private double _areaUtilizada;

        private int? _idPessoaCadastro;

        private int? _idLogradouroCorrespondencia;

        private int? _idBairroCorrespondencia;

        private string _numeroCorrespondencia;

        private string _complementoCorrespondencia;

        private string _cepCorrespondencia;

        private string _logradouroCorrespondencia;

        private string _bairroCorrespondencia;

        private int? _idEstadoCorrespondencia;

        private int? _idMunicipioCorrespondencia;

        private int? _idNaturezaJuridica;

        private bool? _ehMei;

        private bool? _emiteNotaBlu;

        private bool? _deletado;

        public virtual int? IdLogradouro { get; set; }
        public virtual int? IdBairro { get; set; }
        public virtual string Numero { get; set; }
        public virtual string Complemento { get; set; }
        public virtual string Cep { get; set; }
        public virtual int? IdPessoaContador { get; set; }
        public virtual string CpfCnpjContador { get; set; }
        public virtual EnumBcBoletimStatus Status { get; set; }
        public virtual DateTime DataCadastro { get; set; }

        public virtual BcBoletimTipoServico TipoServico
        {
            get
            {
                return this._tipoServico;
            }
            set
            {
                this._tipoServico = value;
            }
        }

        public virtual string RazaoSocial
        {
            get
            {
                return this._razaoSocial;
            }
            set
            {
                this._razaoSocial = value;
            }
        }

        public virtual string RazaoSocialAnterior
        {
            get
            {
                return this._razaoSocialAnterior;
            }
            set
            {
                this._razaoSocialAnterior = value;
            }
        }

        public virtual string NomeFantasia
        {
            get
            {
                return this._nomeFantasia;
            }
            set
            {
                this._nomeFantasia = value;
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

        public string CpfCnpjFormatado
        {
            get
            {
                if (string.IsNullOrEmpty(CpfCnpj))
                    return "";
                string mask = CpfCnpj.Length == 11 ? @"000\.000\.000\-00" : @"00\.000\.000\/0000\-00";
                return Convert.ToDouble(CpfCnpj).ToString(mask);
            }
        }

        public string CpfCnpjContadorFormatado
        {
            get
            {
                if (string.IsNullOrEmpty(CpfCnpjContador))
                    return "";
                string mask = CpfCnpjContador.Length == 11 ? @"000\.000\.000\-00" : @"00\.000\.000\/0000\-00";
                return Convert.ToDouble(CpfCnpjContador).ToString(mask);
            }
        }

        public virtual string Cmc
        {
            get
            {
                return this._cmc;
            }
            set
            {
                this._cmc = value;
            }
        }

        public virtual System.DateTime DataAbertura
        {
            get
            {
                return this._dataAbertura;
            }
            set
            {
                this._dataAbertura = value;
            }
        }

        public virtual System.DateTime? DataEncerramento
        {
            get
            {
                return this._dataEncerramento;
            }
            set
            {
                this._dataEncerramento = value;
            }
        }

        public virtual BcBoletimTipoEmpresa Tipo
        {
            get
            {
                return this._tipo;
            }
            set
            {
                this._tipo = value;
            }
        }

        public virtual string Observacao
        {
            get
            {
                return this._observacao;
            }
            set
            {
                this._observacao = value;
            }
        }

        public virtual int? NumeroEmpregados
        {
            get
            {
                return this._numeroEmpregados;
            }
            set
            {
                this._numeroEmpregados = value;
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

        public virtual string NomeContador
        {
            get
            {
                return this._nomeContador;
            }
            set
            {
                this._nomeContador = value;
            }
        }

        public virtual string EmailContador
        {
            get
            {
                return this._emailContador;
            }
            set
            {
                this._emailContador = value;
            }
        }

        public virtual string TelefoneContador
        {
            get
            {
                return this._telefoneContador;
            }
            set
            {
                this._telefoneContador = value;
            }
        }

        public virtual int? IdResponsavelAnalise
        {
            get
            {
                return this._idResponsavelAnalise;
            }
            set
            {
                this._idResponsavelAnalise = value;
            }
        }

        public virtual double AreaUtilizada
        {
            get
            {
                return this._areaUtilizada;
            }
            set
            {
                this._areaUtilizada = value;
            }
        }

        public virtual int? IdPessoaCadastro
        {
            get
            {
                return this._idPessoaCadastro;
            }
            set
            {
                this._idPessoaCadastro = value;
            }
        }

        public virtual int? IdLogradouroCorrespondencia
        {
            get
            {
                return this._idLogradouroCorrespondencia;
            }
            set
            {
                this._idLogradouroCorrespondencia = value;
            }
        }

        public virtual int? IdBairroCorrespondencia
        {
            get
            {
                return this._idBairroCorrespondencia;
            }
            set
            {
                this._idBairroCorrespondencia = value;
            }
        }

        public virtual string NumeroCorrespondencia
        {
            get
            {
                return this._numeroCorrespondencia;
            }
            set
            {
                this._numeroCorrespondencia = value;
            }
        }

        public virtual string ComplementoCorrespondencia
        {
            get
            {
                return this._complementoCorrespondencia;
            }
            set
            {
                this._complementoCorrespondencia = value;
            }
        }

        public virtual string CepCorrespondencia
        {
            get
            {
                return this._cepCorrespondencia;
            }
            set
            {
                this._cepCorrespondencia = value;
            }
        }

        public virtual string BairroCorrespondencia
        {
            get
            {
                return this._bairroCorrespondencia;
            }
            set
            {
                this._bairroCorrespondencia = value;
            }
        }

        public virtual string LogradouroCorrespondencia
        {
            get
            {
                return this._logradouroCorrespondencia;
            }
            set
            {
                this._logradouroCorrespondencia = value;
            }
        }

        public virtual int? IdMunicipioCorrespondencia
        {
            get
            {
                return this._idMunicipioCorrespondencia;
            }
            set
            {
                this._idMunicipioCorrespondencia = value;
            }
        }

        public virtual int? IdEstadoCorrespondencia
        {
            get
            {
                return this._idEstadoCorrespondencia;
            }
            set
            {
                this._idEstadoCorrespondencia = value;
            }
        }

        public virtual int? IdNaturezaJuridica
        {
            get
            {
                return this._idNaturezaJuridica;
            }
            set
            {
                this._idNaturezaJuridica = value;
            }
        }

        public virtual bool? EhMei
        {
            get
            {
                return this._ehMei;
            }
            set
            {
                this._ehMei = value;
            }
        }

        public virtual bool? EmiteNotaBlu
        {
            get
            {
                return this._emiteNotaBlu;
            }
            set
            {
                this._emiteNotaBlu = value;
            }
        }

        public virtual bool? Deletado
        {
            get
            {
                return this._deletado;
            }
            set
            {
                this._deletado = value;
            }
        }

        public string TipoServicoTexto
        {
            get
            {
                switch (TipoServico)
                {
                    case BcBoletimTipoServico.Alteracao: return "Alteração";
                    case BcBoletimTipoServico.AlterEnderecoEAtividade: return "Alter. de endereço e atividade";
                    case BcBoletimTipoServico.AlterRazaoSocialESocio: return "Alter. de razão social e sócios";
                    case BcBoletimTipoServico.Exclusao: return "Exclusão";
                    case BcBoletimTipoServico.Inclusao: return "Inclusão";
                    case BcBoletimTipoServico.Reativacao: return "Reativação";
                    case BcBoletimTipoServico.BaixaNormal: return "Baixa normal";
                    case BcBoletimTipoServico.BaixaRetroativa: return "Baixa retroativa";
                }

                return "";
            }
        }

        public string TipoEmpresaTexto
        {
            get
            {
                switch (Tipo)
                {
                    case BcBoletimTipoEmpresa.Filial: return "Filial";
                    case BcBoletimTipoEmpresa.Matriz: return "Matriz";
                    case BcBoletimTipoEmpresa.UnidadeAuxiliar: return "Unidade auxiliar";
                }

                return "";
            }
        }

        private Nullable<Int32> _totalPessoasEnvolvidas;
        public Nullable<Int32> TotalPessoasEnvolvidas
        {
            get { return _totalPessoasEnvolvidas; }
            set { _totalPessoasEnvolvidas = value; }
        }
    }

    public enum BcBoletimTipoServico
    {
        Inclusao = 1,
        Alteracao = 2,
        Exclusao = 3,
        AlterEnderecoEAtividade = 4,
        AlterRazaoSocialESocio = 5,
        Reativacao = 6,
        BaixaNormal = 7,
        BaixaRetroativa = 8,
        Metragem = 9
    }

    public class PersistentBcBoletimTipoServico : NHibernate.Type.PersistentEnumType
    {
        public PersistentBcBoletimTipoServico() :
            base(typeof(BcBoletimTipoServico)) { }
    }

    public enum BcBoletimTipoEmpresa
    {
        Matriz = 1,
        Filial = 2,
        UnidadeAuxiliar = 3,
    }

    public class PersistentBcBoletimTipoEmpresa : NHibernate.Type.PersistentEnumType
    {
        public PersistentBcBoletimTipoEmpresa() :
            base(typeof(BcBoletimTipoEmpresa)) { }
    }

    public enum EnumBcBoletimStatus
    {
        //[StringValue("Aguardando Envio de Documentos")]
        AguardandoEnvioDocumentos = 1,
        //[StringValue("Aguardando Analise de Documentos")]
        AguardandoAnaliseDocumentos = 2,
        //[StringValue("Aguardando Retificacao de Documentos")]
        AguardandoRetificacaoDocumentos = 3,
        //[StringValue("Empreendimento Inscrito")]
        EmpreendimentoInscrito = 4,
        //[StringValue("Cancelado")]
        Cancelado = 5,
        //[StringValue("Salvo Como Rascunho")]
        SalvoComoRascunho = 6,
        //[StringValue("Aguardando Analise")]
        AguardandoAnalise = 7,
        //[StringValue("Empreendimento Baixado")]
        EmpreendimentoBaixado = 8,
        //[StringValue("AguardandoParece rDA")]
        AguardandoParecerDA = 9,
        //[StringValue("AguardandoParecer EF")]
        AguardandoParecerEF = 10

    }

    public class PersistentEnumBcBoletimStatus : PersistentEnumType
    {
        public PersistentEnumBcBoletimStatus()
            : base(typeof(EnumBcBoletimStatus))
        {

        }
    }

    public static class ExtensionMethods
    {
        public static string GetStringValue(this Enum value)
        {
            string stringValue = value.ToString();
            Type type = value.GetType();
            FieldInfo fieldInfo = type.GetField(value.ToString());
            StringValue[] attrs = fieldInfo.
                GetCustomAttributes(typeof(StringValue), false) as StringValue[];
            if (attrs.Length > 0)
            {
                stringValue = attrs[0].Value;
            }
            return stringValue;
        }
    }

    public class StringValue : Attribute
    {
        public string Value { get; private set; }

        public StringValue(string value)
        {
            Value = value;
        }
    }
}
