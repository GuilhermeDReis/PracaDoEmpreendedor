using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Model.CDL.Faema.ProcessoLicenciamento
{
    public class FmComplementacaoProcessoCDL : GenericCDL
    {
        private GnProcessoCDL _processo;
        private FmTipoSolicitacaoProcessoCDL _tipoSolicitacao;
        private String _descAtivRealizada;
        private String _porte;
        private String _potencial;
        private String _deferido;
        private String _parecerProcesso;
        private FmModalidadeProcessoCDL _modalidade;
        private EnderecoCDL _endereco;
        private EnderecoCDL _enderecoRequerente;
        private string _razaoSocialRequerente;
        private string _matriculaImovel;
        private string _numeroINCRA;
        private int? _quantidadeArvores;
        private double _areaUtilizada;
        private double _areaTotalLote;
        private int? _numeroCadastroIBAMA;
        private char? _haveraReutilziacaoMadeira;
        private char? _isPequenoProdutor;
        private string _descricaoFinalidadeOutros;
        private string _infoAdicional;
        private string _complementoAdicional;


        private string _emailRequerente;

        public string EmailRequerente
        {
            get { return _emailRequerente; }
            set { _emailRequerente = value; }
        }

        private string _emailSolicitante;

        public string EmailSolicitante
        {
            get { return _emailSolicitante; }
            set { _emailSolicitante = value; }
        }


        public string ComplementoAdicional
        {
            get { return _complementoAdicional; }
            set { _complementoAdicional = value; }
        }


        public string InformacaoAdicional
        {
            get { return _infoAdicional; }
            set { _infoAdicional = value; }
        }

        public string DescricaoFinalidadeOutros
        {
            get { return _descricaoFinalidadeOutros; }
            set { _descricaoFinalidadeOutros = value; }
        }

        public bool? IsPequenoProdutor
        {
            get
            {
                if (_isPequenoProdutor.HasValue)
                {
                    return _isPequenoProdutor.Value.Equals('1');
                }
                return null;
            }
            set
            {
                if (value.HasValue)
                {
                    _isPequenoProdutor = value.Value ? '1' : '0';
                }
                else
                {
                    _isPequenoProdutor = null;
                }
            }
        }

        public bool? HaveraReutilizacaoMadeira
        {
            get
            {
                if (_haveraReutilziacaoMadeira.HasValue)
                {
                    return _haveraReutilziacaoMadeira.Value.Equals('1');
                }
                return null;
            }
            set
            {
                if (value.HasValue)
                {
                    _haveraReutilziacaoMadeira = value.Value ? '1' : '0';
                }
                else
                {
                    _haveraReutilziacaoMadeira = null;
                }
            }
        }

        public int? NumeroCadastroIBAMA
        {
            get { return _numeroCadastroIBAMA; }
            set { _numeroCadastroIBAMA = value; }
        }

        public double AreaTotalLote
        {
            get { return _areaTotalLote; }
            set { _areaTotalLote = value; }
        }

        public double AreaUtilizada
        {
            get { return _areaUtilizada; }
            set { _areaUtilizada = value; }
        }

        public int? QuantidadeArvores
        {
            get { return _quantidadeArvores; }
            set { _quantidadeArvores = value; }
        }

        public string NumeroINCRA
        {
            get { return _numeroINCRA; }
            set { _numeroINCRA = value; }
        }

        public string MatriculaImovel
        {
            get { return _matriculaImovel; }
            set { _matriculaImovel = value; }
        }

        public EnderecoCDL Endereco
        {
            get { return _endereco; }
            set { _endereco = value; }
        }

        public FmModalidadeProcessoCDL Modalidade
        {
            get { return _modalidade; }
            set { _modalidade = value; }
        }

        public String Deferido
        {
            get { return _deferido; }
            set { _deferido = value; }
        }

        public String ParecerProcesso
        {
            get { return _parecerProcesso; }
            set { _parecerProcesso = value; }
        }


        public String Porte
        {
            get { return _porte; }
            set { _porte = value; }
        }

        public String Potencial
        {
            get { return _potencial; }
            set { _potencial = value; }
        }

        public FmTipoSolicitacaoProcessoCDL TipoSolicitacao
        {
            get { return _tipoSolicitacao; }
            set { _tipoSolicitacao = value; }
        }

        public GnProcessoCDL Processo
        {
            get { return _processo; }
            set { _processo = value; }
        }

        public String DescAtivRealizada
        {
            get { return _descAtivRealizada; }
            set { _descAtivRealizada = value; }
        }

        public EnderecoCDL EnderecoRequerente
        {
            get { return _enderecoRequerente; }
            set { _enderecoRequerente = value; }
        }

        public string RazaoSocialRequerente
        {
            get { return _razaoSocialRequerente; }
            set { _razaoSocialRequerente = value; }
        }
    }
}
