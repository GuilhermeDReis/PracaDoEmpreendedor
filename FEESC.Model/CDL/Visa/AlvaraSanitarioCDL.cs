using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using NHibernate.Type;


namespace FEESC.Model.CDL.Visa
{

    [Serializable]
    public class AlvaraSanitarioCDL : GenericCDL
    {
        private ViPessoaTodasCDL _pessoa;
        private int _exercicio;
        private System.DateTime? _dataValidade;
        private System.DateTime? _dataEmissao;
        private System.DateTime? _dataPeticao;
        private bool _projetoAprovado;
        private ProcessoCDL _processo;
        private string _obs;
        private IList<AtoCDL> _atos;
        private IList<ResponsavelTecnicoCDL> _tecnicos;
        private IList<ResponsavelTecnicoCDL> _tecnicosBaixados;
        private IList<LancamentoCDL> _lancamentos;
        private ViImovelUnidadeCDL _imovelUnidade;
        private TipoProcessoCDL _tipoProcesso;
        private bool _documentacaoEntregue;
        private int _numeroAlvara;
        private string _razaosocial;
        private int _idBairro;
        private int _idLogradouro;
        private string _numeroparede;
        private string _descricaologradouro;
        private string _ehcovs;
        private string _ativo;
        //private int _id_processo_origem;
        private EnumStatusDocumentacaoAlvara _statusDocumentacao;
        private EnumStatusAlvara _status;
        private AlvaraSanitarioCDL _alvaraSanitarioAnterior;
        private bool _alvaraSanitarioAtual;
        private bool _documentacaoPendente;

        public bool AlvaraSanitarioAtual
        {
            get { return _alvaraSanitarioAtual; }
            set { _alvaraSanitarioAtual = value; }
        }

        public AlvaraSanitarioCDL AlvaraSanitarioAnterior
        {
            get { return _alvaraSanitarioAnterior; }
            set { _alvaraSanitarioAnterior = value; }
        }

        public EnumStatusAlvara Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public EnumStatusDocumentacaoAlvara StatusDocumentacao
        {
            get { return _statusDocumentacao; }
            set { _statusDocumentacao = value; }
        }

        public string Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public int NumeroAlvara
        {
            get { return _numeroAlvara; }
            set { _numeroAlvara = value; }
        }

        public bool DocumentacaoEntregue
        {
            get { return _documentacaoEntregue; }
            set { _documentacaoEntregue = value; }
        }

        public IList<LancamentoCDL> Lancamentos
        {
            get { return _lancamentos; }
            set { _lancamentos = value; }
        }

        public TipoProcessoCDL TipoProcesso
        {
            get { return _tipoProcesso; }
            set { _tipoProcesso = value; }
        }

        public ViImovelUnidadeCDL ImovelUnidade
        {
            get { return _imovelUnidade; }
            set { _imovelUnidade = value; }
        }

        public IList<AtoCDL> Atos
        {
            get { return _atos; }
            set { _atos = value; }
        }

        public IList<ResponsavelTecnicoCDL> Tecnicos
        {
            get { return _tecnicos; }
            set { _tecnicos = value; }
        }

        public bool ProjetoAprovado
        {
            get { return _projetoAprovado; }
            set { _projetoAprovado = value; }
        }

        public virtual System.DateTime? DataValidade
        {
            get
            {
                return this._dataValidade;
            }
            set
            {
                this._dataValidade = value;
            }
        }

        public virtual ViPessoaTodasCDL Pessoa
        {
            get
            {
                return this._pessoa;
            }
            set
            {
                this._pessoa = value;
            }
        }

        public virtual int Exercicio
        {
            get
            {
                return this._exercicio;
            }
            set
            {
                this._exercicio = value;
            }
        }

        public virtual System.DateTime? DataEmissao
        {
            get
            {
                return this._dataEmissao;
            }
            set
            {
                this._dataEmissao = value;
            }
        }

        public virtual System.DateTime? DataPeticao
        {
            get
            {
                return this._dataPeticao;
            }
            set
            {
                this._dataPeticao = value;
            }
        }

        public virtual ProcessoCDL Processo
        {
            get
            {
                return this._processo;
            }
            set
            {
                this._processo = value;
            }
        }

        public virtual string Obs
        {
            get
            {
                return this._obs;
            }
            set
            {
                this._obs = value;
            }
        }

        public bool AlvaraVencido()
        {
            return (DataValidade < DateTime.Today);
        }

        public bool AlvaraBaixado()
        {
            //return (TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa && DataEmissao != null);
            return (TipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa);
        }

        public bool AlvaraEmAndamento()
        {
            return (DataEmissao == null);
        }

        public bool AlvaraEmitido()
        {
            return (DataEmissao != null);
        }

        public bool PermiteRevalidacao()
        {
            if (DataValidade != null && DateTime.Now.AddDays(60) > this.DataValidade)
                return true;
            return false;
        }

        public bool AlvaraAprovado()
        {
            foreach (AtoCDL ato in Atos)
            {
                if (ato.RequerAnalise && !ProjetoAprovado)
                    return false;
            }
            return true;
        }

        public IList<ResponsavelTecnicoCDL> TecnicosBaixados
        {
            get { return _tecnicosBaixados; }
            set { _tecnicosBaixados = value; }
        }

        public String NroAlvaraAno
        {
            get { return _numeroAlvara.ToString("000000") + "/" + _exercicio; }
        }

        public string RazaoSocial
        {
            get
            {
                return this._razaosocial;
            }
            set
            {
                this._razaosocial = value;
            }
        }

        public int IdBairro
        {
            get { return _idBairro; }
            set { _idBairro = value; }
        }

        public int IdLogradouro
        {
            get { return _idLogradouro; }
            set { _idLogradouro = value; }
        }

        public string NumeroParede
        {
            get { return _numeroparede; }
            set { _numeroparede = value; }
        }

        public string DescricaoLogradouro
        {
            get { return _descricaologradouro; }
            set { _descricaologradouro = value; }
        }

        public string SituacaoAlvaraSanitario()
        {
            string situacao = "PESSOA SEM ALVARÁ";
            if (this.TipoProcesso.Id == 125)
            {
                situacao = "EM PROCESSO";
            }
            else if (this.DataValidade == null)
            {
                situacao = "ALVARÁ SEM DATA VALIDADE";
            }
            else if (this.DataValidade < DateTime.Now)
            {
                situacao = "ALVARÁ VENCIDO";
            }
            else if (this.DataValidade >= DateTime.Now)
            {
                situacao = "ALVARÁ NORMAL";
            }
            return situacao;
        }
        public string EhCovs
        {
            get { return _ehcovs; }
            set { _ehcovs = value; }
        }

        public bool DocumentacaoPendente
        {
            get { return _documentacaoPendente; }
            set { _documentacaoPendente = value; }
        }

        /*   public int IdProcessoOrigem
           {
               get { return _id_processo_origem; }
               set { _id_processo_origem = value; }
           }*/
    }

    public enum EnumStatusDocumentacaoAlvara
    {
        NaoInformado = 0,
        AguardandoDocumentacao = 1,
        DocumentacaoDeferida = 2
    }

    public class PersistentEnumStatusDocumentacaoAlvara : PersistentEnumType
    {
        public PersistentEnumStatusDocumentacaoAlvara()
            : base(typeof(EnumStatusDocumentacaoAlvara))
        {
        }
    }

    public enum EnumStatusAlvara
    {
        Pendente = 1,
        Deferido = 2,
        Indeferido = 3
    }

    public class PersistentEnumStatusAlvara : PersistentEnumType
    {
        public PersistentEnumStatusAlvara()
            : base(typeof(EnumStatusAlvara))
        {
        }
    }

    public enum enumTipoProcessoVisa
    {
        AlvaraSanitarioInicial = 2,
        AlvaraSanitarioRevalidacao = 3,
        AlvaraSanitarioBaixa = 7,
        AlvaraSanitarioInclusaoResponsavel = 10,
        AlvaraSanitarioBaixaResponsavelTecnico = 42,
        AlvaraSanitarioSegundaVia = 123,
        AlvaraSanitarioInclusaoAtividade = 61
    }
}
