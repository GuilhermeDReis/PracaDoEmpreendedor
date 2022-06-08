using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class ViEnderecoExtensoCDL : GenericCDL
    {
        private string _enderecoComplemento;
        private string _bairroCep;
        private string _municipioEstado;
        private string _bairro;
        private string _cep;

        public string EnderecoComplemento
        {
            get { return _enderecoComplemento; }
            set { _enderecoComplemento = value; }
        }

        public string BairroCep
        {
            get { return _bairroCep; }
            set { _bairroCep = value; }
        }

        public string MunicipioEstado
        {
            get { return _municipioEstado; }
            set { _municipioEstado = value; }
        }

        public string Bairro
        {
            get { return _bairro; }
            set { _bairro = value; }
        }

        public string Cep
        {
            get { return _cep; }
            set { _cep = value; }
        }
    }
}
