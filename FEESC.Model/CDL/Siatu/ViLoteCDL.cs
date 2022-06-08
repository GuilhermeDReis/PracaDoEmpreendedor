namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    [Serializable]
    public class ViLoteCDL : FEESC.Framework.CDL.GenericCDL
    {
        private Double _areaTerreno;
        private int _idZonaFiscalSetor;
        private int _zonaFiscal;
        private int _setor;
        private Double _testadaPrincipal;
        private Double _medidaTestada2;
        private Double _medidaTestada3;
        private Double _medidaTestada4;
        private String _situacao;
        private String _topografia;
        private String _pedologia;
        private String _quotaInundacao;
        private String _geometria;
        private String _calcada;
        private int _idQuadra;
        private String _viaPublicaProj;
        private int _idLoteLimite;
        private String _limite;
        private int _idLoteIrregularidade;
        private String _irregularidade;
        private int _idLoteOcupacao;
        private String _tipoOcupacao;
        private int _idLoteCalcada;
        private String _loteCalcada;
        private int _idLoteTipoInsercao;
        private String _tipoInsercao;
        private LogradouroCDL _logradouroTestada1;
        private LogradouroCDL _logradouroTestada2;
        private LogradouroCDL _logradouroTestada3;
        private LogradouroCDL _logradouroTestada4;
        private int _numeroInscricoes;
        private Double _percentualAreaRural;
        private Double _percentualAreaUrbana;
        private int _idLoteamento;
        private String _loteamento;
        private int? _loteamentoLote;
        private int? _loteamentoQuadra;
        private double _acumuloMetrico;

        public double AcumuloMetrico
        {
            get { return _acumuloMetrico; }
            set { _acumuloMetrico = value; }
        }

        public int? LoteamentoQuadra
        {
            get { return _loteamentoQuadra; }
            set { _loteamentoQuadra = value; }
        }

        public int? LoteamentoLote
        {
            get { return _loteamentoLote; }
            set { _loteamentoLote = value; }
        }

        public String Loteamento
        {
            get { return _loteamento; }
            set { _loteamento = value; }
        }

        public int IdLoteamento
        {
            get { return _idLoteamento; }
            set { _idLoteamento = value; }
        }

        public Double PercentualAreaUrbana
        {
            get { return _percentualAreaUrbana; }
            set { _percentualAreaUrbana = value; }
        }

        public Double PercentualAreaRural
        {
            get { return _percentualAreaRural; }
            set { _percentualAreaRural = value; }
        }

        public int NumeroInscricoes
        {
            get { return _numeroInscricoes; }
            set { _numeroInscricoes = value; }
        }

        public LogradouroCDL LogradouroTestada1
        {
            get { return _logradouroTestada1; }
            set { _logradouroTestada1 = value; }
        }
        public LogradouroCDL LogradouroTestada2
        {
            get { return _logradouroTestada2; }
            set { _logradouroTestada2 = value; }
        }
        public LogradouroCDL LogradouroTestada3
        {
            get { return _logradouroTestada3; }
            set { _logradouroTestada3 = value; }
        }
        public LogradouroCDL LogradouroTestada4
        {
            get { return _logradouroTestada4; }
            set { _logradouroTestada4 = value; }
        }

        public String TipoInsercao
        {
            get { return _tipoInsercao; }
            set { _tipoInsercao = value; }
        }

        public int IdLoteTipoInsercao
        {
            get { return _idLoteTipoInsercao; }
            set { _idLoteTipoInsercao = value; }
        }

        public String LoteCalcada
        {
            get { return _loteCalcada; }
            set { _loteCalcada = value; }
        }

        public int IdLoteCalcada
        {
            get { return _idLoteCalcada; }
            set { _idLoteCalcada = value; }
        }

        public String TipoOcupacao
        {
            get { return _tipoOcupacao; }
            set { _tipoOcupacao = value; }
        }

        public int IdLoteOcupacao
        {
            get { return _idLoteOcupacao; }
            set { _idLoteOcupacao = value; }
        }

        public String Irregularidade
        {
            get { return _irregularidade; }
            set { _irregularidade = value; }
        }

        public int IdLoteIrregularidade
        {
            get { return _idLoteIrregularidade; }
            set { _idLoteIrregularidade = value; }
        }

        public String Limite
        {
            get { return _limite; }
            set { _limite = value; }
        }

        public int IdLoteLimite
        {
            get { return _idLoteLimite; }
            set { _idLoteLimite = value; }
        }

        public String ViaPublicaProj
        {
            get { return _viaPublicaProj; }
            set { _viaPublicaProj = value; }
        }

        public int IdQuadra
        {
            get { return _idQuadra; }
            set { _idQuadra = value; }
        }

        public String Calcada
        {
            get { return _calcada; }
            set { _calcada = value; }
        }

        public String Geometria
        {
            get { return _geometria; }
            set { _geometria = value; }
        }

        public String QuotaInundacao
        {
            get { return _quotaInundacao; }
            set { _quotaInundacao = value; }
        }

        public String Pedologia
        {
            get { return _pedologia; }
            set { _pedologia = value; }
        }

        public String Topografia
        {
            get { return _topografia; }
            set { _topografia = value; }
        }

        public String Situacao
        {
            get { return _situacao; }
            set { _situacao = value; }
        }

        public Double MedidaTestada4
        {
            get { return _medidaTestada4; }
            set { _medidaTestada4 = value; }
        }

        public Double MedidaTestada3
        {
            get { return _medidaTestada3; }
            set { _medidaTestada3 = value; }
        }

        public Double MedidaTestada2
        {
            get { return _medidaTestada2; }
            set { _medidaTestada2 = value; }
        }

        public Double TestadaPrincipal
        {
            get { return _testadaPrincipal; }
            set { _testadaPrincipal = value; }
        }

        public int Setor
        {
            get { return _setor; }
            set { _setor = value; }
        }

        public int ZonaFiscal
        {
            get { return _zonaFiscal; }
            set { _zonaFiscal = value; }
        }

        public int IdZonaFiscalSetor
        {
            get { return _idZonaFiscalSetor; }
            set { _idZonaFiscalSetor = value; }
        }

        public Double AreaTerreno
        {
            get { return _areaTerreno; }
            set { _areaTerreno = value; }
        }
    }
}
