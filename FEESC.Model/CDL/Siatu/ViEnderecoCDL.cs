using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class ViEnderecoCDL : GenericCDL
    {
        private string _endereco;
        private string _numero;
        private string _complemento;
        private string _bairro;
        private string _cep;
        private string _municipio;
        private string _estado;
        private LogradouroCDL _objLogradouro;
        private BairroCDL _objBairro;

        public string Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        public string Municipio
        {
            get { return _municipio; }
            set { _municipio = value; }
        }
        public string Endereco
        {
            get { return _endereco; }
            set { _endereco = value; }
        }

        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        public string Complemento
        {
            get { return _complemento; }
            set { _complemento = value; }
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

        public override string ToString()
        {
            return Endereco + ", " + Numero + ", " + Bairro + ", CEP: " + Cep;
        }

        public BairroCDL ObjBairro
        {
            get { return _objBairro; }
            set { _objBairro = value; }
        }

        public LogradouroCDL ObjLogradouro
        {
            get { return _objLogradouro; }
            set { _objLogradouro = value; }
        }

    }
}
