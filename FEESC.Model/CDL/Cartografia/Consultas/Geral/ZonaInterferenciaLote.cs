using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.Cartografia.Consultas.Geral
{
    [Serializable]
    public class ZonaInterferenciaLote
    {
        private int _idZonaInterferencia;
        private int _idImovelLote;
        private string _detalhe;
        private int _idSituacao;
        private bool _possuiDesenhoCartografia;
        private int _idDetalheInterferencia;

        public int IdDetalheInterferencia
        {
            get { return _idDetalheInterferencia; }
            set { _idDetalheInterferencia = value; }
        }

        public bool PossuiDesenhoCartografia
        {
            get { return _possuiDesenhoCartografia; }
            set { _possuiDesenhoCartografia = value; }
        }

        public int IdSituacao
        {
            get { return _idSituacao; }
            set { _idSituacao = value; }
        }

        public string Detalhe
        {
            get { return _detalhe; }
            set { _detalhe = value; }
        }

        public int IdImovelLote
        {
            get { return _idImovelLote; }
            set { _idImovelLote = value; }
        }


        public int IdZonaInterferencia
        {
            get { return _idZonaInterferencia; }
            set { _idZonaInterferencia = value; }
        }


        public ZonaInterferenciaLote(int pIdZonaInterferencia, int pidImovelLote, string pDetalhe)
        {
            _detalhe = pDetalhe;
            _idZonaInterferencia = pIdZonaInterferencia;
            _idImovelLote = pidImovelLote;
            _possuiDesenhoCartografia = true;
        }

        public ZonaInterferenciaLote(int pIdZonaInterferencia, int pidImovelLote, string pDetalhe, int pSituacao)
        {
            _detalhe = pDetalhe;
            _idImovelLote = pidImovelLote;
            _idZonaInterferencia = pIdZonaInterferencia;
            _idSituacao = pSituacao;
            _possuiDesenhoCartografia = true;
        }

        public ZonaInterferenciaLote(int pIdZonaInterferencia, int pidImovelLote, string pDetalhe, int? pSituacao, int pIdDetalheInterferencia)
        {
            _detalhe = pDetalhe;
            _idImovelLote = pidImovelLote;
            _idZonaInterferencia = pIdZonaInterferencia;
            if (pSituacao.HasValue)
                _idSituacao = pSituacao.Value;
            _possuiDesenhoCartografia = true;
            _idDetalheInterferencia = pIdDetalheInterferencia;
        }


    }
}
