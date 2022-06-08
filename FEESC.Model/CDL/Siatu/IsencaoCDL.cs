using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu {
    public class IsencaoCDL : GenericCDL {
        private ViImovelCDL _Imovel;
        private IsencaoTipoCDL _isencaoTipo;
        private string _periodoIndeterminado;
        private int _exercicioInicial;
        private int _exercicioFinal;
        private double _percentualMobiliario;
        private double _rendaSalarioMinimo;
        private double _valorRenda;
        private double _percentualVenalTerreno;
        private double _percentualVenalConstrucao;
        private string _taxas;
        private DateTime _dataHora;
        private string _observacoes;


        public ViImovelCDL Imovel {
            get { return _Imovel; }
            set { _Imovel = value; }
        }

        public IsencaoTipoCDL IsencaoTipo {
            get { return _isencaoTipo; }
            set { _isencaoTipo = value; }
        }

        public string PeriodoIndeterminado {
            get { return _periodoIndeterminado; }
            set { _periodoIndeterminado = value; }
        }

        public int ExercicioInicial {
            get { return _exercicioInicial; }
            set { _exercicioInicial = value; }
        }

        public int ExercicioFinal {
            get { return _exercicioFinal; }
            set { _exercicioFinal = value; }
        }

        public double PercentualMobiliario {
            get { return _percentualMobiliario; }
            set { _percentualMobiliario = value; }
        }

        public double RendaSalarioMinimo {
            get { return _rendaSalarioMinimo; }
            set { _rendaSalarioMinimo = value; }
        }

        public double ValorRenda {
            get { return _valorRenda; }
            set { _valorRenda = value; }
        }

        public double PercentualVenalTerreno {
            get { return _percentualVenalTerreno; }
            set { _percentualVenalTerreno = value; }
        }

        public double PercentualVenalConstrucao {
            get { return _percentualVenalConstrucao; }
            set { _percentualVenalConstrucao = value; }
        }

        public string Taxas {
            get { return _taxas; }
            set { _taxas = value; }
        }

        public DateTime DataHora {
            get { return _dataHora; }
            set { _dataHora = value; }
        }

        public string Observacoes {
            get { return _observacoes; }
            set { _observacoes = value; }
        }
    }
}
