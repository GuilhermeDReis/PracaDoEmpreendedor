using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.ITBI
{
    public class ViItbiCDL : FEESC.Framework.CDL.GenericCDL
    {
        private string _zona;
        private string _numeroCadastro;
        private string _inscCadastral;
        private string _logradouro;
        private string _complemento;
        private string _bairro;
        private string _loteamento;
        private string _tituloAquisitivo;
        private double _valorDeclarado;
        private double _valorFinanciado;
        private double _valorTotal;
        private double _valorImposto;
        private string _cadastroIncra;
        private int _idCarne;
        private string _obsPrefeitura;
        private int _idImovel;
        private string _numero;
        private string _apenasSobreTerreno;
        private string _cohabSc;
        private int? _idPercentualNatTrans;
        private string _incideImposto;
        private DateTime _dataAvaliacao;
        private DateTime _dataInclusao;
        private string _processoErp;
        private int _mostrarComplemento;

        public int MostrarComplemento
        {
            get
            {
                return _mostrarComplemento;
            }
            set
            {
                _mostrarComplemento = value;
            }
        }

        public string ProcessoErp
        {
            get { return _processoErp; }
            set { _processoErp = value; }
        }

        public string Zona
        {
            get { return _zona; }
            set { _zona = value; }
        }

        public string NumeroCadastro
        {
            get { return _numeroCadastro; }
            set { _numeroCadastro = value; }
        }

        public string InscCadastral
        {
            get { return _inscCadastral; }
            set { _inscCadastral = value; }
        }

        public string Logradouro
        {
            get { return _logradouro; }
            set { _logradouro = value; }
        }

        public string Complemento
        {
            get { return _complemento; }
            set { _complemento = value; }
        }

        public string Bairro
        {
            get { return _bairro; }
            set { _bairro = value; }
        }

        public string Loteamento
        {
            get { return _loteamento; }
            set { _loteamento = value; }
        }

        public string TituloAquisitivo
        {
            get { return _tituloAquisitivo; }
            set { _tituloAquisitivo = value; }
        }

        public double ValorDeclarado
        {
            get { return _valorDeclarado; }
            set { _valorDeclarado = value; }
        }

        public double ValorFinanciado
        {
            get { return _valorFinanciado; }
            set { _valorFinanciado = value; }
        }

        public double ValorTotal
        {
            get { return _valorTotal; }
            set { _valorTotal = value; }
        }

        public double ValorImposto
        {
            get { return _valorImposto; }
            set { _valorImposto = value; }
        }

        public string CadastroIncra
        {
            get { return _cadastroIncra; }
            set { _cadastroIncra = value; }
        }

        public int IdCarne
        {
            get { return _idCarne; }
            set { _idCarne = value; }
        }

        public string ObsPrefeitura
        {
            get { return _obsPrefeitura; }
            set { _obsPrefeitura = value; }
        }

        public int IdImovel
        {
            get { return _idImovel; }
            set { _idImovel = value; }
        }

        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        public string ApenasSobreTerreno
        {
            get { return _apenasSobreTerreno; }
            set { _apenasSobreTerreno = value; }
        }

        public string CohabSc
        {
            get { return _cohabSc; }
            set { _cohabSc = value; }
        }

        public virtual int? IdPercentualNatTrans
        {
            get
            {
                return this._idPercentualNatTrans;
            }
            set
            {
                this._idPercentualNatTrans = value;
            }
        }

        public virtual string IncideImposto
        {
            get
            {
                return this._incideImposto;
            }
            set
            {
                this._incideImposto = value;
            }
        }

        public virtual System.DateTime DataAvaliacao
        {
            get
            {
                return this._dataAvaliacao;
            }
            set
            {
                this._dataAvaliacao = value;
            }
        }

        public virtual System.DateTime DataInclusao
        {
            get
            {
                return this._dataInclusao;
            }
            set
            {
                this._dataInclusao = value;
            }
        }
    }
}
