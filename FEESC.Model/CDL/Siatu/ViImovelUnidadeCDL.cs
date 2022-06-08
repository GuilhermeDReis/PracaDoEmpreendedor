namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    [Serializable]
    public class ViImovelUnidadeCDL : FEESC.Framework.CDL.GenericCDL
    {
        private ViImovelCDL _imovel;
        private String _ativo;
        private String _tipologia;
        private String _tipoUso;
        private Double _areaConstruida;
        private String _estrutura;
        private String _revestimentoExterno;
        private String _pinturaExterna;
        private String _cobertura;
        private String _esquadrias;
        private int _unidadeAvaliacao;
        private String _complementoContribuinte;
        private int _anoCadastro;
        private int _anoUltimaReforma;
        private Double _areaRealCartografia;
        private Double _fracaoIdealCartografia;
        private String _padraoAcabamento;
        private String _ocupacao;
        private String _materialPredominante;
        private double _areaTributavelCartografia;
        private int _pavNumeroTotal;
        private int _pavNumeroUnidade;
        private int _pavNumeroLocalizacaoUnid;
        private int _anoConstrucao;
        private string _numeroProjeto;
        private double _areaReal;
        private double _fracaoIdeal;
        private double _pontuacao;
        private string _numeroHidrometroSAMAE;
        private string _numeroContadorCELESC;
        private string _statusRecadastramento;
        private int _numeroCadastroAnterior;
        private string _localizacao;
        private string _regimeUtilizacao;
        private string _localizacaoUnidadeLote;
        private string _disposicao;
        private string _estadoConservacao;
        private string _situacaoAvaliacao;
        private ViEnderecoCDL _enderecoFisico;

        public String Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }


        public string EnderecoFisicoImovel
        {
            get
            {
                return Imovel.LogradouroImovel
                       + ", " + Imovel.BairroImovel
                       + ", " + Imovel.NumeroImovel
                       + ", " + Imovel.ComplementoImovel
                       + ", " + Imovel.CepImovel;
            }
        }

        public ViImovelCDL Imovel
        {
            get { return _imovel; }
            set { _imovel = value; }
        }

        public double AreaTributavelCartografia
        {
            get { return _areaTributavelCartografia; }
            set { _areaTributavelCartografia = value; }
        }

        public String MaterialPredominante
        {
            get { return _materialPredominante; }
            set { _materialPredominante = value; }
        }

        public String Ocupacao
        {
            get { return _ocupacao; }
            set { _ocupacao = value; }
        }

        public String PadraoAcabamento
        {
            get { return _padraoAcabamento; }
            set { _padraoAcabamento = value; }
        }

        public Double FracaoIdealCartografia
        {
            get { return _fracaoIdealCartografia; }
            set { _fracaoIdealCartografia = value; }
        }


        public Double AreaRealCartografia
        {
            get { return _areaRealCartografia; }
            set { _areaRealCartografia = value; }
        }

        public int AnoUltimaReforma
        {
            get { return _anoUltimaReforma; }
            set { _anoUltimaReforma = value; }
        }

        public int AnoCadastro
        {
            get { return _anoCadastro; }
            set { _anoCadastro = value; }
        }

        public String ComplementoContribuinte
        {
            get { return _complementoContribuinte; }
            set { _complementoContribuinte = value; }
        }

        public int UnidadeAvaliacao
        {
            get { return _unidadeAvaliacao; }
            set { _unidadeAvaliacao = value; }
        }

        public String Esquadrias
        {
            get { return _esquadrias; }
            set { _esquadrias = value; }
        }

        public String Cobertura
        {
            get { return _cobertura; }
            set { _cobertura = value; }
        }

        public String PinturaExterna
        {
            get { return _pinturaExterna; }
            set { _pinturaExterna = value; }
        }

        public String RevestimentoExterno
        {
            get { return _revestimentoExterno; }
            set { _revestimentoExterno = value; }
        }

        public String Estrutura
        {
            get { return _estrutura; }
            set { _estrutura = value; }
        }

        public Double AreaConstruida
        {
            get { return _areaConstruida; }
            set { _areaConstruida = value; }
        }

        public String TipoUso
        {
            get { return _tipoUso; }
            set { _tipoUso = value; }
        }

        public String Tipologia
        {
            get { return _tipologia; }
            set { _tipologia = value; }
        }

        public int PavNumeroTotal
        {
            get { return _pavNumeroTotal; }
            set { _pavNumeroTotal = value; }
        }

        public int PavNumeroUnidade
        {
            get { return _pavNumeroUnidade; }
            set { _pavNumeroUnidade = value; }
        }

        public int PavNumeroLocalizacaoUnid
        {
            get { return _pavNumeroLocalizacaoUnid; }
            set { _pavNumeroLocalizacaoUnid = value; }
        }

        public int AnoConstrucao
        {
            get { return _anoConstrucao; }
            set { _anoConstrucao = value; }
        }

        public string NumeroProjeto
        {
            get { return _numeroProjeto; }
            set { _numeroProjeto = value; }
        }

        public double AreaReal
        {
            get { return _areaReal; }
            set { _areaReal = value; }
        }

        public double FracaoIdeal
        {
            get { return _fracaoIdeal; }
            set { _fracaoIdeal = value; }
        }

        public double Pontuacao
        {
            get { return _pontuacao; }
            set { _pontuacao = value; }
        }

        public string NumeroHidrometroSAMAE
        {
            get { return _numeroHidrometroSAMAE; }
            set { _numeroHidrometroSAMAE = value; }
        }

        public string NumeroContadorCELESC
        {
            get { return _numeroContadorCELESC; }
            set { _numeroContadorCELESC = value; }
        }

        public string StatusRecadastramento
        {
            get { return _statusRecadastramento; }
            set { _statusRecadastramento = value; }
        }

        public int NumeroCadastroAnterior
        {
            get { return _numeroCadastroAnterior; }
            set { _numeroCadastroAnterior = value; }
        }

        public string Localizacao
        {
            get { return _localizacao; }
            set { _localizacao = value; }
        }

        public string RegimeUtilizacao
        {
            get { return _regimeUtilizacao; }
            set { _regimeUtilizacao = value; }
        }

        public string LocalizacaoUnidadeLote
        {
            get { return _localizacaoUnidadeLote; }
            set { _localizacaoUnidadeLote = value; }
        }

        public string Disposicao
        {
            get { return _disposicao; }
            set { _disposicao = value; }
        }

        public string EstadoConservacao
        {
            get { return _estadoConservacao; }
            set { _estadoConservacao = value; }
        }

        public string SituacaoAvaliacao
        {
            get { return _situacaoAvaliacao; }
            set { _situacaoAvaliacao = value; }
        }

        public ViEnderecoCDL EnderecoFisico
        {
            get { return _enderecoFisico; }
            set { _enderecoFisico = value; }
        }

        public string DisplayCartografia
        {
            get { if(!string.IsNullOrEmpty(_imovel.NumeroImovel))
                return "Rua: " + _imovel.LogradouroImovel + " - " + _imovel.NumeroImovel + " - " + _tipoUso + " - " + _tipologia + " - Inscrição Cadastral: " + _imovel.InscricaoCadastral + " - "; 
            else
                return "Rua " + _imovel.LogradouroImovel + " - sem número - " + _tipoUso + " - " + _tipologia + " - Inscrição Cadastral: " + _imovel.InscricaoCadastral + " - "; 
            }
        }
    }
}
