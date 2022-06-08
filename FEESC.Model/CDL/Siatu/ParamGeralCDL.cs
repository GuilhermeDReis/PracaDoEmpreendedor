using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class ParamGeralCDL : GenericCDL
    {
        private int _exercicio;
        private string _nomePrefeito;
        private string _nomeSecretPlanejamento;
        private string _nomeSecretFinancas;
        private string _executandoBuscaGuiasNfse;
        private string _numVersaoDesIf;
        private string _endatendiptu ;
        private DateTime _dtcontestariptuin;
        private DateTime _dtcontestariptufim; 
       

       
        public int Exercicio
        {
            get { return _exercicio; }
            
            set { _exercicio = value;}
        }

        public string NomePrefeito
        {
            get { return _nomePrefeito; }
            set { _nomePrefeito = value; }
        }

        public string NomeSecretPlanejamento
        {
            get { return _nomeSecretPlanejamento; }
            set { _nomeSecretPlanejamento = value; }
        }

        public string NomeSecretFinancas
        {
            get { return _nomeSecretFinancas; }
            set { _nomeSecretFinancas = value; }
        }


        public string ExecutandoBuscaGuiasNfse
        {
            get { return _executandoBuscaGuiasNfse; }
            set { _executandoBuscaGuiasNfse = value; }
        }

        public string NumVersaoDesIf
        {
            get { return _numVersaoDesIf; }

            set { _numVersaoDesIf = value; }
        }
        public string endatendiptu
        {
            get { return _endatendiptu; }
            set { _endatendiptu = value;}
        }
        public DateTime dtcontestariptuin
        {
            get { return _dtcontestariptuin; }
            set { _dtcontestariptuin = value; }
        }
        public DateTime dtcontestariptufim
        {
            get { return _dtcontestariptufim; }
            set { _dtcontestariptufim = value; }
        }
      
    }
}

