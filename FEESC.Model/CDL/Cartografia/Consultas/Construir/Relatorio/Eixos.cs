using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.Cartografia.Consultas.Construir.Relatorio
{
    public class Eixos
    {        
        private string _largura_vi;

        public string Largura_vi
        {
            get { return _largura_vi; }
            set { _largura_vi = value; }
        }
        private string _passeio_es;

        public string Passeio_es
        {
            get { return _passeio_es; }
            set { _passeio_es = value; }
        }
        private string _passeio_di;

        public string Passeio_di
        {
            get { return _passeio_di; }
            set { _passeio_di = value; }
        }
        private string _pista_roda;

        public string Pista_roda
        {
            get { return _pista_roda; }
            set { _pista_roda = value; }
        }
        private string _largura_i;

        public string Largura_i
        {
            get { return _largura_i; }
            set { _largura_i = value; }
        }
        private string _largura_p;

        public string Largura_p
        {
            get { return _largura_p; }
            set { _largura_p = value; }
        }

        public Eixos() { }

        public Eixos(string pLargura_i, string pLargura_p, string pLargura_vi,
                                    string pLogmetrica, string pPasseio_di, string pPasseio_es, string pPista_roda)
        {                        
            _largura_i = pLargura_i;
            _largura_p = pLargura_p;
            _largura_vi = pLargura_vi;
            _passeio_di = pPasseio_di;
            _passeio_es = pPasseio_es;
            _pista_roda = pPista_roda;
        }
    }
}
