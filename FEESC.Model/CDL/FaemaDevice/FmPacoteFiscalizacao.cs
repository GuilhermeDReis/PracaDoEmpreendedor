using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Faema;

namespace FEESC.Model.CDL.FaemaDevice
{
    public class FmPacoteFiscalizacao
    {
        List<FmFiscalizacaoDCDL> _fiscalizacoes;
        List<FmFiscOcorrenciaDCDL> _ocorrencias;
        List<FmFiscalizacaoRespostaDCDL> _fiscalizacaoRespostas;
        List<FmAcaoFiscalizacaoDCDL> _fiscalizacaoAcoes;
        List<FmFiscDeterminacaoAcaoDCDL> _determinacoes;
        List<FmFiscDispLegalOcorDCDL> _dispositivosLegais;
        List<FmFiscAcaoCategoriaDCDL> _acaoCategoria;
        List<FmFiscAcaoFatoGeradorDCDL> _acaoFatoGerador;

        public List<FmFiscAcaoFatoGeradorDCDL> AcaoFatoGerador
        {
            get { return _acaoFatoGerador; }
            set { _acaoFatoGerador = value; }
        }


        public List<FmFiscAcaoCategoriaDCDL> AcaoCategoria
        {
            get { return _acaoCategoria; }
            set { _acaoCategoria = value; }
        }

        public List<FmFiscalizacaoDCDL> Fiscalizacoes
        {
            get { return _fiscalizacoes; }
            set { _fiscalizacoes = value; }
        }

        public List<FmFiscOcorrenciaDCDL> Ocorrencias
        {
            get { return _ocorrencias; }
            set { _ocorrencias = value; }
        }

        public List<FmFiscalizacaoRespostaDCDL> FiscalizacaoRespostas
        {
            get { return _fiscalizacaoRespostas; }
            set { _fiscalizacaoRespostas = value; }
        }

        public List<FmAcaoFiscalizacaoDCDL> FiscalizacaoAcoes
        {
            get { return _fiscalizacaoAcoes; }
            set { _fiscalizacaoAcoes = value; }
        }
        
        public List<FmFiscDeterminacaoAcaoDCDL> Determinacoes
        {
            get { return _determinacoes; }
            set { _determinacoes = value; }
        }

        public List<FmFiscDispLegalOcorDCDL> DispositivosLegais
        {
            get { return _dispositivosLegais; }
            set { _dispositivosLegais = value; }
        }

        public FmPacoteFiscalizacao() {
            _fiscalizacoes = new List<FmFiscalizacaoDCDL>();
            _ocorrencias = new List<FmFiscOcorrenciaDCDL>();
            _fiscalizacaoRespostas = new List<FmFiscalizacaoRespostaDCDL>();
            _fiscalizacaoAcoes = new List<FmAcaoFiscalizacaoDCDL>();
            _determinacoes = new List<FmFiscDeterminacaoAcaoDCDL>();
            _dispositivosLegais = new List<FmFiscDispLegalOcorDCDL>();
            _acaoCategoria = new List<FmFiscAcaoCategoriaDCDL>();
            _acaoFatoGerador = new List<FmFiscAcaoFatoGeradorDCDL>();
        }
    }
}
