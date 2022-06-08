using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    public class ImovelProprietarioCDL : GenericCDL
    {
        private string _principal;
        private ViImovelCDL _Imovel;
        private ViPessoaTodasCDL _Pessoa;
        private double _percentual;
//        private double _percentual2;

        public double Percentual {
            get { return _percentual; }
            set { _percentual = value; }
        }

        public ViPessoaTodasCDL Pessoa {
            get { return _Pessoa; }
            set { _Pessoa = value; }
        }

        public ViImovelCDL Imovel {
            get { return _Imovel; }
            set { _Imovel = value; }
        }

        public string Principal {
            get { return _principal; }
            set { _principal = value; }
        }
    }
}
