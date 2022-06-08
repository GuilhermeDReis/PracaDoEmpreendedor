using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework.Util.Zip;
using FEESC.Model.CDL.Bombeiro;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Erp;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia.Sefaz;

namespace FEESC.Model.CDL.Cartografia.Secretaria
{
    [Serializable]
    public class CaSefazCDL : FEESC.Framework.CDL.GenericCDL
    {
        // SOMENTE DADOS HISTÓRICOS PARA CONSULTA, NÃO SÃO FK DA TABELA PESSOA DO SIATU
        //private int _idPessoaRequerente;
        //private int _idPessoaContador;

        /*public virtual int IdPessoaRequerente
        {
            get
            {return this._idPessoaRequerente;}
            set
            {this._idPessoaRequerente = value;}
        } */
        /*
        public virtual int IdPessoaContador
        {
            get
            { return this._idPessoaContador;}
            set
            {this._idPessoaContador = value;}
        }*/
        /*******************************************************************************/

        private int _idRequerente;
        private int _idSolicitante;
        
        private IList<CaSefazCnaeSelecionadoCDL> _cnaeSelecionados;
        private int _qtdMaquina;
        private int _qtdVeiculo;

        private string _email;
        private string _numeroConsulta;
        private System.DateTime _dataConsulta;
        private string _parecer;
        private string _tipoVeiculo;
        private string _tipoMaquina;
        private string _descricaoAtividade;
        private string _objetoSocial;
        private bool _matriz;
        private bool _consultaAvaliada;
        private string _municipio;
        private bool _ehContador;
        private CaReginTipoEmpresaCDL _tipoEmpresa;
        private CaReginTipoInscricaoCDL _tipoInscricao;
        private double _areaUtilizada;
        private string _numeroIptu;
        private string _cep;
        private string _uf;
        private string _tipoLogradouro;
        private string _empresa1;
        private string _empresa2;
        private string _empresa3;
        private CaSefazCDL _consultaAnterior;
        private CaSituacaoCDL _situacao;
        

        private IList<CaConsultaCDL> _consulta;
        private Char _adequacao;
        private Int32 _numeroFuncionarios;
        private Int32 _diasTrabalhadosNoMes;
        private string _bairro;
        private string _logradouro;
        private string _complemento;
        private string _pontoReferencia;
        private string _numero;
        private IList<CaReginSocioCDL> _listaSocioRegin;
        private string _hash;
        private string _saltNumber;
        private int idBairro;
        private int idLogradouro;
        private string _cpfCnpjRequerente;
        private string _nomeRequerente;

        private string _cpfCnpjContador;
        private string _nomeContador;

        private int _idEndereco;
        private LancamentoCDL _lancamento;

        private bool _matriz_Eh_Constituida;
        private bool _matriz_Em_SC;
        private bool _atividade_Altera_Objeto_Social;
        private string _matriz_CNPJ;
        private string _matriz_NIRE;
        private string _numeroProtocoloREGIN;

        private string _CNPJ;
        private string _NIRE;
        private string _inscricaoMunicipal;
        private string _inscricaoEstadual;
        private bool _adequacaoCnaeLayer;
        private string _usuario_Parecer;


        public int IdSolicitante
        {
            get { return _idSolicitante; }
            set { _idSolicitante = value; }
        }

        public int IdRequerente
        {
            get { return _idRequerente; }
            set { _idRequerente = value; }
        }


        private SisUsuarioCDL _usuarioAvaliacao;
        public SisUsuarioCDL UsuarioAvaliacao
        {
            get { return _usuarioAvaliacao; }
            set { _usuarioAvaliacao = value; }
        }

        public string Usuario_Parecer
        {
            get { return _usuario_Parecer; }
            set { _usuario_Parecer = value; }
        }

        public bool AdequacaoCnaeLayer
        {
            get { return _adequacaoCnaeLayer; }
            set { _adequacaoCnaeLayer = value; }
        }

        private IList<BbAtividadeSefazCDL> _listaAtividadeBombeiros;

        public IList<BbAtividadeSefazCDL> ListaAtividadeBombeiros
        {
            get { return _listaAtividadeBombeiros; }
            set { _listaAtividadeBombeiros = value; }
        }


        public string CNPJ
        {
            get
            {
                return _CNPJ;
            }
            set
            {
                if (_CNPJ == value)
                    return;
                _CNPJ = value;
            }
        }
        public string NIRE
        {
            get
            {
                return _NIRE;
            }
            set
            {
                if (_NIRE == value)
                    return;
                _NIRE = value;
            }
        }
        public string InscricaoMunicipal
        {
            get
            {
                return _inscricaoMunicipal;
            }
            set
            {
                if (_inscricaoMunicipal == value)
                    return;
                _inscricaoMunicipal = value;
            }
        }
        public string InscricaoEstadual
        {
            get
            {
                return _inscricaoEstadual;
            }
            set
            {
                if (_inscricaoEstadual == value)
                    return;
                _inscricaoEstadual = value;
            }
        }


        public string NumeroProtocoloREGIN
        {
            get
            {
                return _numeroProtocoloREGIN;
            }
            set
            {
                if (_numeroProtocoloREGIN == value)
                    return;
                _numeroProtocoloREGIN = value;
            }
        }

        public bool Matriz_Eh_Constituida
        {
            get
            {
                return _matriz_Eh_Constituida;
            }
            set
            {
                if (_matriz_Eh_Constituida == value)
                    return;
                _matriz_Eh_Constituida = value;
            }
        }

        public bool Matriz_Em_SC
        {
            get
            {
                return _matriz_Em_SC;
            }
            set
            {
                if (_matriz_Em_SC == value)
                    return;
                _matriz_Em_SC = value;
            }
        }

        public bool Atividade_Altera_Objeto_Social
        {
            get
            {
                return _atividade_Altera_Objeto_Social;
            }
            set
            {
                if (_atividade_Altera_Objeto_Social == value)
                    return;
                _atividade_Altera_Objeto_Social = value;
            }
        }

        public string Matriz_CNPJ
        {
            get
            {
                return _matriz_CNPJ;
            }
            set
            {
                if (_matriz_CNPJ == value)
                    return;
                _matriz_CNPJ = value;
            }
        }

        public string Matriz_NIRE
        {
            get
            {
                return _matriz_NIRE;
            }
            set
            {
                if (_matriz_NIRE == value)
                    return;
                _matriz_NIRE = value;

            }
        }

        public string ObjetoSocial
        {
            get
            {
                return _objetoSocial;
            }
            set
            {
                if (_objetoSocial == value)
                    return;
                _objetoSocial = value;
            }
        }

        public LancamentoCDL Lancamento
        {
            get { return _lancamento; }
            set { _lancamento = value; }
        }

        public string SituacaoLancamento {
            get {
                if (_lancamento != null)
                {
                    return _lancamento.LancamentoSituacaoMotivo.Descricao;
                }
                else
                    return string.Empty;
            }
        }

        public int IdEndereco
        {
            get
            {
                return _idEndereco;
            }
            set
            {
                if (_idEndereco == value)
                    return;
                _idEndereco = value;
            }
        }

        public CaSefazCDL()
        {

        }

        public string CpfCnpjContador
        {
            get
            {
                return _cpfCnpjContador;
            }
            set
            {
                if (_cpfCnpjContador == value)
                    return;
                _cpfCnpjContador = value;
            }
        }
        public string NomeContador
        {
            get
            {
                return _nomeContador;
            }
            set
            {
                if (_nomeContador == value)
                    return;
                _nomeContador = value;
            }
        }

        public string CpfCnpjRequerente
        {
            get
            {
                return _cpfCnpjRequerente;
            }
            set
            {
                if (_cpfCnpjRequerente == value)
                    return;
                _cpfCnpjRequerente = value;
            }
        }
        public string NomeRequerente
        {
            get
            {
                return _nomeRequerente;
            }
            set
            {
                if (_nomeRequerente == value)
                    return;
                _nomeRequerente = value;
            }
        }

        public int IdBairro
        {
            get
            {
                return idBairro;
            }
            set
            {
                if (idBairro == value)
                    return;
                idBairro = value;
            }
        }
        public int IdLogradouro
        {
            get
            {
                return idLogradouro;
            }
            set
            {
                if (idLogradouro == value)
                    return;
                idLogradouro = value;
            }
        }

        public string SaltNumber
        {
            get
            {
                return _saltNumber;
            }
            set
            {
                if (_saltNumber == value)
                    return;
                _saltNumber = value;
            }
        }

        public string Hash
        {
            get
            {
                return _hash;
            }
            set
            {
                if (_hash == value)
                    return;
                _hash = value;
            }
        }

        public IList<CaReginSocioCDL> ListaSocioRegin
        {
            get
            {
                return _listaSocioRegin;
            }
            set
            {
                if (_listaSocioRegin == value)
                    return;

                _listaSocioRegin = value;
            }
        }

        public string Numero
        {
            get
            {
                return _numero;
            }
            set
            {
                if (_numero == value)
                    return;
                _numero = value;
            }
        }

        public string Bairro
        {
            get
            {
                return _bairro;
            }
            set
            {
                if (_bairro == value)
                    return;
                _bairro = value;
            }
        }
        public string Logradouro
        {
            get
            {
                return _logradouro;
            }
            set
            {
                if (_logradouro == value)
                    return;
                _logradouro = value;
            }
        }
        public string Complemento
        {
            get
            {
                return _complemento;
            }
            set
            {
                if (_complemento == value)
                    return;
                _complemento = value;
            }
        }
        public string PontoReferencia
        {
            get
            {
                return _pontoReferencia;
            }
            set
            {
                if (_pontoReferencia == value)
                    return;
                _pontoReferencia = value;
            }
        }

        public Int32 NumeroFuncionarios
        {
            get
            {
                return _numeroFuncionarios;
            }
            set
            {
                if (_numeroFuncionarios == value)
                    return;
                _numeroFuncionarios = value;
            }
        }

        public Int32 DiasTrabalhadosNoMes
        {
            get
            {
                return _diasTrabalhadosNoMes;
            }
            set
            {
                if (_diasTrabalhadosNoMes == value)
                    return;
                _diasTrabalhadosNoMes = value;
            }
        }

        public Char Adequacao
        {
            get
            {
                return _adequacao;
            }
            set
            {
                if (_adequacao == value)
                    return;
                _adequacao = value;
            }
        }

        public IList<CaConsultaCDL> Consulta
        {
            get
            {
                return _consulta;
            }
            set
            {
                if (_consulta == value)
                    return;
                _consulta = value;
            }
        }

        public virtual IList<CaSefazCnaeSelecionadoCDL> CnaeSelecionados
        {
            get { return _cnaeSelecionados; }
            set { _cnaeSelecionados = value; }
        }

        public virtual int QtdMaquina
        {
            get
            {
                return this._qtdMaquina;
            }
            set
            {
                this._qtdMaquina = value;
            }
        }

        public virtual int QtdVeiculo
        {
            get
            {
                return this._qtdVeiculo;
            }
            set
            {
                this._qtdVeiculo = value;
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

        public virtual string NumeroConsulta
        {
            get
            {
                return this._numeroConsulta;
            }
            set
            {
                this._numeroConsulta = value;
            }
        }

        public virtual System.DateTime DataConsulta
        {
            get
            {
                return this._dataConsulta;
            }
            set
            {
                this._dataConsulta = value;
            }
        }

        public virtual string Parecer
        {
            get
            {
                return this._parecer;
            }
            set
            {
                this._parecer = value;
            }
        }

        public virtual string TipoVeiculo
        {
            get
            {
                return this._tipoVeiculo;
            }
            set
            {
                this._tipoVeiculo = value;
            }
        }

        public virtual string TipoMaquina
        {
            get
            {
                return this._tipoMaquina;
            }
            set
            {
                this._tipoMaquina = value;
            }
        }

        public virtual string DescricaoAtividade
        {
            get
            {
                return this._descricaoAtividade;
            }
            set
            {
                this._descricaoAtividade = value;
            }
        }

        public virtual bool Matriz
        {
            get
            {
                return this._matriz;
            }
            set
            {
                this._matriz = value;
            }
        }

        public string MatrizDesc {
            get {
                if (Matriz)
                    return "Sim";
                return "Não";
            }
        }

        public virtual bool ConsultaAvaliada
        {
            get
            {
                return this._consultaAvaliada;
            }
            set
            {
                this._consultaAvaliada = value;
            }
        }

        public virtual string Municipio
        {
            get
            {
                return this._municipio;
            }
            set
            {
                this._municipio = value;
            }
        }

        public virtual bool EhContador
        {
            get
            {
                return this._ehContador;
            }
            set
            {
                this._ehContador = value;
            }
        }

        public virtual CaReginTipoEmpresaCDL TipoEmpresa
        {
            get
            {
                return this._tipoEmpresa;
            }
            set
            {
                this._tipoEmpresa = value;
            }
        }

        public string DescricaoTipoEmpresa
        {
            get
            {
                if (_tipoEmpresa != null)
                    return _tipoEmpresa.Descricao;
                else
                    return string.Empty;
            }
        }

        public virtual CaReginTipoInscricaoCDL TipoInscricao
        {
            get
            {
                return this._tipoInscricao;
            }
            set
            {
                this._tipoInscricao = value;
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

        public virtual string NumeroIptu
        {
            get
            {
                return this._numeroIptu;
            }
            set
            {
                this._numeroIptu = value;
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

        public virtual string Uf
        {
            get
            {
                return this._uf;
            }
            set
            {
                this._uf = value;
            }
        }

        public virtual string TipoLogradouro
        {
            get
            {
                return this._tipoLogradouro;
            }
            set
            {
                this._tipoLogradouro = value;
            }
        }

        public virtual string Empresa1
        {
            get
            {
                return this._empresa1;
            }
            set
            {
                this._empresa1 = value;
            }
        }

        public virtual string Empresa2
        {
            get
            {
                return this._empresa2;
            }
            set
            {
                this._empresa2 = value;
            }
        }

        public virtual string Empresa3
        {
            get
            {
                return this._empresa3;
            }
            set
            {
                this._empresa3 = value;
            }
        }

        public virtual CaSefazCDL ConsultaAnterior
        {
            get
            {
                return this._consultaAnterior;
            }
            set
            {
                this._consultaAnterior = value;
            }
        }

        public virtual CaSituacaoCDL Situacao
        {
            get
            {
                return this._situacao;
            }
            set
            {
                this._situacao = value;
            }
        }

        

        public String TextoDescricaoAtividade
        {
            get
            {
                /*if (_descricaoAtividade != null)
                {
                    string descricao = _descricaoAtividade;
                    return descricao;
                }
                else
                    return string.Empty;*/
                return _descricaoAtividade;
            }
        }

        public String TextoTipoMaquina
        {
            get
            {
                if (_tipoMaquina != null)
                {
                    string descricao = _tipoMaquina;
                    return descricao;
                }
                else
                    return string.Empty;
            }
        }

        public String TextoTipoVeiculo
        {
            get
            {
                if (_tipoVeiculo != null)
                {
                    string descricao = _tipoVeiculo;
                    return descricao;
                }
                else
                    return string.Empty;
            }
        }

        public String DescricaoSituacao
        {
            get
            {
                if (_situacao != null)
                {
                    return _situacao.Descricao;
                }
                else
                    return string.Empty;
            }
        }

        public string DescricaoMatriz
        {
            get
            {
                if (_matriz)
                {
                    return "Matriz";
                }
                else
                    return "Filial";
            }
        }

        public string descRequerente
        {
            get
            {
                if (_idRequerente > 0)
                {
                    try
                    {                        
                        return Singleton<ViPessoaTodasBLL>.Instance.SelecaoPorAtributo(_idRequerente, "Nome", ViPessoaTodasBLL.NomeClasse()).ToString();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
                else
                    return string.Empty;
            }
        }

        public string descRequerenteCpfCnpj
        {
            get
            {
                if (_idRequerente > 0)
                {
                    try
                    {
                        return Singleton<ViPessoaTodasBLL>.Instance.SelecaoPorAtributo(_idRequerente, "CpfCnpj", ViPessoaTodasBLL.NomeClasse()).ToString();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
                else
                    return string.Empty;
            }
        }

        public string descContador
        {
            get
            {
                if (_idSolicitante > 0)
                {
                    try
                    {
                        return Singleton<ViPessoaTodasBLL>.Instance.SelecaoPorAtributo(_idSolicitante, "Nome", ViPessoaTodasBLL.NomeClasse()).ToString();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
                else
                    return string.Empty;
            }
        }

        public string descContadorCpfCnpj
        {
            get
            {
                if (_idSolicitante > 0)
                {
                    try
                    {
                        return Singleton<ViPessoaTodasBLL>.Instance.SelecaoPorAtributo(_idSolicitante, "CpfCnpj", ViPessoaTodasBLL.NomeClasse()).ToString();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
                else
                    return string.Empty;
            }
        }


        public string RequerenteERP {
            get {
                if (_idRequerente > 0)
                {
                    string retorno = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(_idRequerente).ToString();
                    if (!string.IsNullOrEmpty(retorno))
                        return retorno;
                    else
                        return "Sem registro";
                }
                else
                    return string.Empty;
            }
        }

        public string ContadorERP
        {
            get
            {
                if (_idSolicitante > 0)
                {
                    string retorno = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(_idSolicitante).ToString();
                    if (!string.IsNullOrEmpty(retorno))
                        return retorno;
                    else
                        return "Sem registro";
                }
                else
                    return string.Empty;
            }
        }

        private Nullable<Double> _tonelagemVeiculo;
        public Nullable<Double> TonelagemVeiculo
        {
            get { return _tonelagemVeiculo; }
            set { _tonelagemVeiculo = value; }
        }

        private Nullable<Int32> _numeroSocios;
        public Nullable<Int32> NumeroSocios
        {
            get { return _numeroSocios; }
            set { _numeroSocios = value; }
        }

        private Nullable<Int32> _numeroEmpregados;
        public Nullable<Int32> NumeroEmpregados
        {
            get { return _numeroEmpregados; }
            set { _numeroEmpregados = value; }
        }

        public CaNaturezaJuridicaCDL NaturezaJuridica { get; set; }

        public bool EhMei { get; set; }
    }
}
