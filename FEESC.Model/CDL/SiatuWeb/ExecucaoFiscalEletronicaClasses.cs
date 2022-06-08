namespace FEESC.Model.CDL.SiatuWeb
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using System.IO;
    using System.Xml;
    using System.Collections;

    [Serializable]
    [XmlRoot(ElementName = "MessageId")]
    public class MessageId 
    {
        private String _serviceId;
        private String _version;
        private String _msgDesc;
        private String _code;
        private String _fromAddress;
        private String _toAddress;
        private string _date;

        public MessageId() 
        {
        }

        public MessageId(String serviceId, String version, String msgDesc, String code,
                         String fromAddress, String toAddress, String date)
        {
            this._serviceId = serviceId;
            this._version = version;
            this._msgDesc = msgDesc;
            this._code = code;
            this._fromAddress = fromAddress;
            this._toAddress = toAddress;
            this._date = date;
        }

        [XmlElement(ElementName = "ServiceId")]
        public string ServiceId
        {
            get { return _serviceId; }
            set { _serviceId = value; }
        }

        [XmlElement(ElementName = "Version")]
        public string Version
        {
            get { return _version; }
            set { _version = value; }
        }

        [XmlElement(ElementName = "MsgDesc")]
        public string MsgDesc
        {
            get { return _msgDesc; }
            set { _msgDesc = value; }
        }

        [XmlElement(ElementName = "Code")]
        public string Code
        {
            get { return _code; }
            set { _code = value; }
        }

        [XmlElement(ElementName = "FromAddress")]
        public string FromAddress
        {
            get { return _fromAddress; }
            set { _fromAddress = value; }
        }

        [XmlElement(ElementName = "ToAddress")]
        public string ToAddress
        {
            get { return _toAddress; }
            set { _toAddress = value; }
        }

        [XmlElement(ElementName = "Date")]
        public string Date
        {
            get { return _date; }
            set { _date = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Mensagem")]
    public class Mensagem
    {
        private String _codigo;
        private String _descricao;

        [XmlElement(ElementName = "Codigo")]
        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        [XmlElement(ElementName = "Descricao")]
        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }    
    }
    [Serializable]
    [XmlRoot(ElementName = "Resposta")]
    public class Resposta
    {
        private Mensagem _mensagem;
        private String _desafio;
        private String _protocolo;
        private String _dataHora;

        [XmlElement(ElementName = "Mensagem")]
        public Mensagem Mensagem
        {
            get { return _mensagem; }
            set { _mensagem = value; }
        }

        [XmlElement(ElementName = "Desafio")]
        public string Desafio
        {
            get { return _desafio; }
            set { _desafio = value; }
        }
    
        [XmlElement(ElementName = "Protocolo")]
        public string Protocolo
        {
            get { return _protocolo; }
            set { _protocolo = value; }
        }

        [XmlElement(ElementName = "DataHora")]
        public string DataHora
        {
            get { return _dataHora; }
            set { _dataHora = value; }
        }
    }



    public enum PessoaTipo
    {
        Fisica, Juridica, Outros
    }


    public enum PessoaGenero
    {
        Masculino, Feminino
    }

    [Serializable]
    [XmlRoot(ElementName = "Endereco")]
    public class Endereco
    {
        private string _logradouro;
        private string _numero;
        private string _complemento;
        private string _bairro;
        private string _municipio;
        private string _uf;
        private string _cep;

        [XmlAttribute(AttributeName = "Logradouro")]
        public string Logradouro
        {
            get { return _logradouro; }
            set { _logradouro = value; }
        }
        [XmlAttribute(AttributeName = "Numero")]
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }
        [XmlAttribute(AttributeName = "Complemento")]
        public string Complemento
        {
            get { return _complemento; }
            set { _complemento = value; }
        }
        [XmlAttribute(AttributeName = "Bairro")]
        public string Bairro
        {
            get { return _bairro; }
            set { _bairro = value; }
        }
        [XmlAttribute(AttributeName = "Municipio")]
        public string Municipio
        {
            get { return _municipio; }
            set { _municipio = value; }
        }
        [XmlAttribute(AttributeName = "UF")]
        public string UF
        {
            get { return _uf; }
            set { _uf = value; }
        }
        [XmlAttribute(AttributeName = "CEP")]
        public string CEP
        {
            get { return _cep; }
            set { _cep = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Documento")]
    public class PessoaDocumento
    {
        private string _tipo;
        private string _orgaoExpedidor;
        private string _numero;

        [XmlAttribute(AttributeName = "Tipo")]
        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }

        [XmlAttribute(AttributeName = "OrgaoExpedidor")]
        public string OrgaoExpedidor
        {
            get { return _orgaoExpedidor; }
            set { _orgaoExpedidor = value; }
        }

        [XmlAttribute(AttributeName = "Numero")]
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Telefone")]
    public class PessoaTelefone
    {
        private string _numero;

        [XmlAttribute(AttributeName = "Numero")]
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Pessoa")]
    public class Pessoa
    {
        private string _nome;
        private PessoaGenero _pessoaGenero;
        private PessoaTipo _pessoaTipo;
        private string _eMail;
        private Endereco _endereco;
        private List<PessoaDocumento> _documento;
        private PessoaTelefone _telefone;
        //private bool generoFieldSpecified;

        [XmlAttribute(AttributeName = "Nome")]
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        [XmlAttribute(AttributeName = "Genero")]
        public PessoaGenero PessoaGenero
        {
            get { return _pessoaGenero; }
            set { _pessoaGenero = value; }
        }

        [XmlAttribute(AttributeName = "TipoPessoa")]
        public PessoaTipo PessoaTipo
        {
            get { return _pessoaTipo; }
            set { _pessoaTipo = value; }
        }

        [XmlAttribute(AttributeName = "EMail")]
        public string EMail
        {
            get { return _eMail; }
            set { _eMail = value; }
        }

        [XmlElement(ElementName = "Endereco")]
        public Endereco Endereco
        {
            get { return _endereco; }
            set { _endereco = value; }
        }

        [XmlElement(ElementName = "Documento")]
        public List<PessoaDocumento> Documento
        {
            get { return _documento; }
            set { _documento = value; }
        }

        [XmlElement(ElementName = "Telefone")]
        public PessoaTelefone Telefone
        {
            get { return _telefone; }
            set { _telefone = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Parte")]
    public class Parte
    {
        private Pessoa _pessoa;
        //private CitacaoType citacaoField;
        private string _parteID;
        private string _requerBacenJud;
        private string _tipo;
        private string _nome;

        [XmlElement(ElementName = "Pessoa")]
        public Pessoa Pessoa
        {
            get { return _pessoa; }
            set { _pessoa = value; }
        }

        [XmlAttribute(AttributeName = "ParteID")]
        public string ParteID
        {
            get { return _parteID; }
            set { _parteID = value; }
        }

        [XmlAttribute(AttributeName = "RequerBacenJud")]
        public string RequerBacenJud
        {
            get { return _requerBacenJud; }
            set { _requerBacenJud = value; }
        }   
        
        [XmlAttribute(AttributeName = "Tipo")]
        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }
        
        [XmlAttribute(AttributeName = "Nome")]
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "PartesList")]
    public class PartesAtivaPassiva
    {
        private List<Parte> _partes;

        [XmlElement(ElementName = "Parte")]
        public List<Parte> Partes
        {
            get { return _partes; }
            set { _partes = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Partes")]
    public class Partes
    {
        private PartesAtivaPassiva _partesAtivas;
        private PartesAtivaPassiva _partesPassivas;

        [XmlElement(ElementName = "PartesAtivas")]
        public PartesAtivaPassiva PartesAtivas
        {
            get { return _partesAtivas; }
            set { _partesAtivas = value; }
        }

        [XmlElement(ElementName = "PartesPassivas")]
        public PartesAtivaPassiva PartesPassivas
        {
            get { return _partesPassivas; }
            set { _partesPassivas = value; }
        }    
    }

    [Serializable]
    [XmlRoot(ElementName = "TermoInscricao")]
    public class TermoInscricao
    {
        private string _credTributario;
        private string _numero;
        private string _data;
        private string _valor;

        [XmlAttribute(AttributeName = "CredTributario")]
        public string CredTributario
        {
            get { return _credTributario; }
            set { _credTributario = value; }
        }

        [XmlAttribute(AttributeName = "Numero")]
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        [XmlAttribute(AttributeName = "Data")]
        public string Data
        {
            get { return _data; }
            set { _data = value; }
        }

        [XmlAttribute(AttributeName = "Valor")]
        public string Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "TermoInscricaoList")]
    public class TermoInscricaoList
    {
        private List<TermoInscricao> _listaTermoInscricao;

        [XmlElement(ElementName = "TermoInscricao")]
        public List<TermoInscricao> ListaTermoInscricao
        {
            get { return _listaTermoInscricao; }
            set { _listaTermoInscricao = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "CDA")]
    public class CDA
    {
        private string _numero;
        private string _numeroAntigo;
        private string _numeroNovo;
        private string _data;
        private string _valor;
        private string _dataAtualizacao;
        private string _valorAtualizado;
        private string _nomeDocumento;
        private TermoInscricaoList _termoInscricaoList;
        private string _situacao;

        [XmlAttribute(AttributeName = "Numero")]
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        [XmlAttribute(AttributeName = "NumeroAntigo")]
        public string NumeroAntigo
        {
            get { return _numeroAntigo; }
            set { _numeroAntigo = value; }
        }

        [XmlAttribute(AttributeName = "NumeroNovo")]
        public string NumeroNovo
        {
            get { return _numeroNovo; }
            set { _numeroNovo = value; }
        }

        [XmlAttribute(AttributeName = "Data")]
        public string Data
        {
            get { return _data; }
            set { _data = value; }
        }

        [XmlAttribute(AttributeName = "Valor")]
        public string Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }

        [XmlAttribute(AttributeName = "DataAtualizacao")]
        public string DataAtualizacao
        {
            get { return _dataAtualizacao; }
            set { _dataAtualizacao = value; }
        }

        [XmlAttribute(AttributeName = "ValorAtualizado")]
        public string ValorAtualizado
        {
            get { return _valorAtualizado; }
            set { _valorAtualizado = value; }
        }

        [XmlAttribute(AttributeName = "NomeDocumento")]
        public string NomeDocumento
        {
            get { return _nomeDocumento; }
            set { _nomeDocumento = value; }
        }

        [XmlElement(ElementName = "TermosInscricao")]
        public TermoInscricaoList TermoInscricaoList
        {
            get { return _termoInscricaoList; }
            set { _termoInscricaoList = value; }
        }

        [XmlAttribute(AttributeName = "Situacao")]
        public string Situacao
        {
            get { return _situacao; }
            set { _situacao = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "CDAsList")]
    public class CDAsList
    {
        private List<CDA> _listaCda;

        [XmlElement(ElementName = "CDA")]
        public List<CDA> ListaCDA
        {
            get { return _listaCda; }
            set { _listaCda = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "OutrosAssuntos")]
    public class OutrosAssuntos {
        private List<String> _assunto;

        [XmlElement(ElementName = "Assunto")]
        public List<String> Assunto
        {
            get { return _assunto; }
            set { _assunto = value; }
        }
    }
        
    [Serializable]
    [XmlRoot(ElementName = "Processo")]
    public class Processo
    {
        private Partes _partes;
        private CDAsList _cdas;
        //private DocumentoType[] documentosField;
        private string _tipo;
        private string _foro;
        private string _valorCausa;
        private string _nomePeticaoInicial;
        //private AreaPeticaoType areaField;
        //private bool areaFieldSpecified;
        private string _competencia;
        private string _procedimento;
        private string _dataValorCausa;
        private string _classe;
        private string _assuntoPrincipal;
        private OutrosAssuntos _outrosAssuntos;

        [XmlElement(ElementName = "Classe")]
        public string Classe
        {
            get { return _classe; }
            set { _classe = value; }
        }

        [XmlElement(ElementName = "AssuntoPrincipal")]
        public string AssuntoPrincipal
        {
            get { return _assuntoPrincipal; }
            set { _assuntoPrincipal = value; }
        }

        [XmlElement(ElementName = "OutrosAssuntos")]
        public OutrosAssuntos OutrosAssuntos
        {
            get { return _outrosAssuntos; }
            set { _outrosAssuntos = value; }
        }     

        [XmlElement(ElementName = "Partes")]
        public Partes Partes
        {
            get { return _partes; }
            set { _partes = value; }
        }
                
        [XmlElement(ElementName = "CDAs")]
        public CDAsList CDAs
        {
            get { return _cdas; }
            set { _cdas = value; }
        }
       
        [XmlAttribute(AttributeName = "Tipo")]
        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }

        [XmlAttribute(AttributeName = "Foro")]  
        public string Foro
        {
            get { return _foro; }
            set { _foro = value; }
        }

        [XmlAttribute(AttributeName = "ValorCausa")]
        public string ValorCausa
        {
            get { return _valorCausa; }
            set { _valorCausa = value; }
        }

        [XmlAttribute(AttributeName = "NomePeticaoInicial")]
        public string NomePeticaoInicial
        {
            get { return _nomePeticaoInicial; }
            set { _nomePeticaoInicial = value; }
        }

        [XmlAttribute(AttributeName = "Competencia")]
        public string Competencia
        {
            get { return _competencia; }
            set { _competencia = value; }
        }

        [XmlAttribute(AttributeName = "Procedimento")]
        public string Procedimento
        {
            get { return _procedimento; }
            set { _procedimento = value; }
        }

        [XmlAttribute(AttributeName = "DataValorCausa")]
        public string DataValorCausa
        {
            get { return _dataValorCausa; }
            set { _dataValorCausa = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Peticao")]
    public class Peticao
    {
        private string _processo;
        private string _foro;
        private string _nomePeticao;
        private string _competencia;
        private string _procedimento;
        private string _dataValorCausa;
        private string _classe;
        private string _assuntoPrincipal;
        private string _Tipo;
        private OutrosAssuntos _outrosAssuntos;

        [XmlElement(ElementName = "Tipo")]
        public string Tipo
        {
            get { return _Tipo; }
            set { _Tipo = value; }
        }
        
        [XmlElement(ElementName = "Classe")]
        public string Classe
        {
            get { return _classe; }
            set { _classe = value; }
        }

        [XmlElement(ElementName = "AssuntoPrincipal")]
        public string AssuntoPrincipal
        {
            get { return _assuntoPrincipal; }
            set { _assuntoPrincipal = value; }
        }

        [XmlElement(ElementName = "OutrosAssuntos")]
        public OutrosAssuntos OutrosAssuntos
        {
            get { return _outrosAssuntos; }
            set { _outrosAssuntos = value; }
        }

        [XmlAttribute(AttributeName = "Processo")]
        public string Processo
        {
            get { return _processo; }
            set { _processo = value; }
        }

        [XmlAttribute(AttributeName = "Foro")]
        public string Foro
        {
            get { return _foro; }
            set { _foro = value; }
        }

        [XmlAttribute(AttributeName = "NomePeticao")]
        public string NomePeticao
        {
            get { return _nomePeticao; }
            set { _nomePeticao = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "ExclusaoCDA")]
    public class ExclusaoCDA
    {
        private CDAsList _cdas;
        public CDAsList CDAs
        {
            get { return _cdas; }
            set { _cdas = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "SubstituicaoCDA")]
    public class SubstituicaoCDA
    {
        private CDAsList _cdas;       
        public CDAsList CDAs
        {
            get { return _cdas; }
            set { _cdas = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "SuspensaoProcesso")]
    public class SuspensaoProcesso
    {
        private string _dtTerminoSuspensao;
        private CDAsList _cdas;
        
        [XmlAttribute(AttributeName = "dtTerminoSuspensao")]
        public string DtTerminoSuspensao
        {
            get { return _dtTerminoSuspensao; }
            set { _dtTerminoSuspensao = value; }
        }

        public CDAsList CDAs
        {
            get { return _cdas; }
            set { _cdas = value; }
        }
        
    }

    [Serializable]
    [XmlRoot(ElementName = "ExtincaoProcesso")]
    public class ExtincaoProcesso
    {
        private CDAsList _cdas;
        public CDAsList CDAs
        {
            get { return _cdas; }
            set { _cdas = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "ProsseguimentoFeito")]
    public class ProsseguimentoFeito
    {
        private CDAsList _cdas;
        public CDAsList CDAs
        {
            get { return _cdas; }
            set { _cdas = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "CDA")]
    public class SituacaoCDA
    {
        private string _numero;
        private string _situacao;

        [XmlAttribute(AttributeName = "Numero")]
        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        [XmlElement(ElementName = "Situacao")]
        public string Situacao
        {
            get { return _situacao; }
            set { _situacao = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "AlteracaoParte")]
    public class AlteracaoParte
    {
        private Pessoa _pessoa;
        private string _parteID;

        [XmlElement(ElementName = "Pessoa")]
        public Pessoa Pessoa
        {
            get { return _pessoa; }
            set { _pessoa = value; }
        }

        [XmlAttribute(AttributeName = "ParteID")]
        public string ParteID
        {
            get { return _parteID; }
            set { _parteID = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Pedidos")]
    public class Pedidos
    {
        private AlteracaoParte _alteracaoParte;
        private SubstituicaoCDA _substituicaoCDA;
        private ExclusaoCDA _exclusaoCDA;
        private SuspensaoProcesso _suspensaoProcesso;
        private ProsseguimentoFeito _prosseguimentoFeito;
        private ExtincaoProcesso _extincaoProcesso;

        [XmlElement(ElementName = "AlteracaoParte")]
        public AlteracaoParte AlteracaoParte
        {
            get { return _alteracaoParte; }
            set { _alteracaoParte = value; }
        }        

        [XmlElement(ElementName = "SuspensaoProcesso")]
        public SuspensaoProcesso SuspensaoProcesso
        {
            get { return _suspensaoProcesso; }
            set { _suspensaoProcesso = value; }
        }        
         
        [XmlElement(ElementName = "SubstituicaoCDA")]
        public SubstituicaoCDA SubstituicaoCDA
        {
            get { return _substituicaoCDA; }
            set { _substituicaoCDA = value; }
        }

        [XmlElement(ElementName = "ExclusaoCDA")]
        public ExclusaoCDA ExclusaoCDA
        {
            get { return _exclusaoCDA; }
            set { _exclusaoCDA = value; }
        }

        [XmlElement(ElementName = "ExtincaoProcesso")]
        public ExtincaoProcesso ExtincaoProcesso
        {
            get { return _extincaoProcesso; }
            set { _extincaoProcesso = value; }
        }

        [XmlElement(ElementName = "ProsseguimentoFeito")]
        public ProsseguimentoFeito ProsseguimentoFeito
        {
            get { return _prosseguimentoFeito; }
            set { _prosseguimentoFeito = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Documentos")]
    public class Documentos
    {

        private List<Documento> _documento;
        
        public Documentos() 
        {
            _documento = new List<Documento>();
        }

        [XmlElement(ElementName = "Documento")]
        public List<Documento> Documento
        {
            get { return _documento; }
            set { _documento = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "ConfirmacaoRecebimento")]
    public class ConfirmacaoRecebimento
    {
        private String _cdAto;

        [XmlElement(ElementName = "cdAto")]
        public String cdAto
        {
            get { return _cdAto; }
            set { _cdAto = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Comarca")]
    public class Comarca
    {
        private String _cdComarca;

        [XmlElement(ElementName = "cdComarca")]
        public String cdComarca
        {
            get { return _cdComarca; }
            set { _cdComarca = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "ForoVara")]
    public class ForoVara
    {
        private String _cdForo;
        private String _cdVara;

        [XmlElement(ElementName = "cdForo")]
        public String cdForo
        {
            get { return _cdForo; }
            set { _cdForo = value; }
        }

        [XmlElement(ElementName = "cdVara")]
        public String cdVara
        {
            get { return _cdVara; }
            set { _cdVara = value; }
        }

    }

    [Serializable]
    [XmlRoot(ElementName = "Documento")]
    public class Documento
    {
        private string _tipo;
        private string _nome;      

        [XmlAttribute(AttributeName = "Tipo")]
        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }

        [XmlAttribute(AttributeName = "Nome")]
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }
    }


    
    [Serializable]
    [XmlRoot(ElementName = "MessageBody")]
    public class MessageBody {
        private String _desafioAssinado; 
        private Resposta _resposta;
        private Processo _processo;
        private Peticao _peticao;
        private PartesAtivaPassiva _partesAtivaPassiva;
        private Pedidos _pedidos;
        private Documentos _documentos;
        private String _tipo;
        private ConfirmacaoRecebimento _confirmacaoRecebimento;
        private Comarca _comarca;
        private ForoVara _foroVara;
        private String _cdato;

        [XmlElement(ElementName = "Peticao")]
        public Peticao peticao
        {
            get { return _peticao; }
            set { _peticao = value; }
        }

        [XmlElement(ElementName = "Partes")]
        public PartesAtivaPassiva partesAtivaPassiva
        {
            get { return _partesAtivaPassiva; }
            set { _partesAtivaPassiva = value; }
        }

        [XmlElement(ElementName = "Pedidos")]
        public Pedidos Pedidos
        {
            get { return _pedidos; }
            set { _pedidos = value; }
        }

        [XmlElement(ElementName = "Documentos")]
        public Documentos Documentos
        {
            get { return _documentos; }
            set { _documentos = value; }
        }

        [XmlElement(ElementName = "DesafioAssinado")]
        public string DesafioAssinado
        {
            get { return _desafioAssinado; }
            set { _desafioAssinado = value; }
        }

        [XmlElement(ElementName = "Resposta")]
        public Resposta Resposta
        {
            get { return _resposta; }
            set { _resposta = value; }
        }

        [XmlElement(ElementName = "Processo")]
        public Processo Processo
        {
            get { return _processo; }
            set { _processo = value; }
        }

        [XmlElement(ElementName = "Tipo")]
        public String Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }

        [XmlElement(ElementName = "ConfirmacaoRecebimento")]
        public ConfirmacaoRecebimento confirmacaoRecebimento
        {
            get { return _confirmacaoRecebimento; }
            set { _confirmacaoRecebimento = value; }
        }

        [XmlElement(ElementName = "Comarca")]
        public Comarca comarca
        {
            get { return _comarca; }
            set { _comarca = value; }
        }


        [XmlElement(ElementName = "ForoVara")]
        public ForoVara foroVara
        {
            get { return _foroVara; }
            set { _foroVara = value; }
        }

       [XmlElement(ElementName = "cdAto")]
        public string cdAto
        {
            get { return _cdato; }
            set { _cdato = value; }
        }
    }
   
    [Serializable]
    [XmlRoot(ElementName = "Message")]
    public class Message {
        private MessageId _messageId;
        private MessageBody _messageBody;

        public Message() {
        }
        
        public Message(MessageId messageId, MessageBody messageBody) {
            this._messageId = messageId;
            this._messageBody = messageBody;
        }

        [XmlElement(ElementName = "MessageId")]
        public MessageId MessageId
        {
            get { return _messageId; }
            set { _messageId = value; }
        }

        [XmlElement(ElementName = "MessageBody")]
        public MessageBody MessageBody
        {
            get { return _messageBody; }
            set { _messageBody = value; }
        }
    }

}
