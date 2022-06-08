using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.Cartografia.Consultas.Geral
{
    [Serializable]
    public class RetornoPesquisaCartografica
    {
        private IList<int> _idZonas;
        private IList<ZonaInterferenciaLote> _zonasInterferencias;
        private IList<CaPatrimonioHistoricoCDL> _patrimonios;
        private int _idImovelLote;
        private int _idLote;
        private bool _possuiDesenhoCartografia;

        public IList<CaPatrimonioHistoricoCDL> Patrimonios
        {
            get { return _patrimonios; }
            set { _patrimonios = value; }
        }

        public bool PossuiDesenhoCartografia
        {
            get { return _possuiDesenhoCartografia; }
            set { _possuiDesenhoCartografia = value; }
        }

        public int IdLote
        {
            get { return _idLote; }
            set { _idLote = value; }
        }        

        public IList<int> IdZonas
        {
            get { return _idZonas; }
            set { _idZonas = value; }
        }        
             
        public int IdImovelLote
        {
            get { return _idImovelLote; }
            set { _idImovelLote = value; }
        }

        public IList<ZonaInterferenciaLote> ZonasInterferencias
        {
            get { return _zonasInterferencias; }
            set { _zonasInterferencias = value; }
        }


        public RetornoPesquisaCartografica() { }

        public RetornoPesquisaCartografica (int pidImovelLote, int pIdLote ) {            
            _idImovelLote = pidImovelLote;
            _idLote = pIdLote;
            _zonasInterferencias = new List<ZonaInterferenciaLote>();
            _idZonas = new List<int>();
            _possuiDesenhoCartografia = true;
        }

        public RetornoPesquisaCartografica(int pidImovelLote, string pDetalhe, int pidZona)
        {            
            _idImovelLote = pidImovelLote;
            _zonasInterferencias = new List<ZonaInterferenciaLote>();
            _possuiDesenhoCartografia = true;
        }
    }
}
