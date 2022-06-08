using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu {
    public class ImunidadeCDL : GenericCDL {
        private ViImovelCDL _Imovel;
        private ImunidadeTipoCDL _imunidadeTipo;
        private int _exercicioInicial;
        private int _exercicioFinal;
        private string _valorVenalTerreno;
        private string _valorVenalConstrucao;
        private string _taxas;
        private DateTime _dataHora;


        public ViImovelCDL Imovel {
            get { return _Imovel; }
            set { _Imovel = value; }
        }

        public ImunidadeTipoCDL ImunidadeTipo {
            get { return _imunidadeTipo; }
            set { _imunidadeTipo = value; }
        }

        public int ExercicioInicial {
            get { return _exercicioInicial; }
            set { _exercicioInicial = value; }
        }

        public int ExercicioFinal {
            get { return _exercicioFinal; }
            set { _exercicioFinal = value; }
        }

        public string ValorVenalTerreno {
            get { return _valorVenalTerreno; }
            set { _valorVenalTerreno = value; }
        }

        public string ValorVenalConstrucao {
            get { return _valorVenalConstrucao; }
            set { _valorVenalConstrucao = value; }
        }
        
        public string Taxas {
            get { return _taxas; }
            set { _taxas = value; }
        }

        public DateTime DataHora {
            get { return _dataHora; }
            set { _dataHora = value; }
        }
    }
}
