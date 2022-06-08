using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;


namespace FEESC.Model.CDL.Cartografia
{
    public class ViEnderecoCartografia
    {        
        private int _logradouroID;
        private int _bairroID;
        private int _id;
        private string _bairro;
        private string _logradouro;
        private string _numero;
        private string _cep;
        private string _tipoLogradouro;

        public int Id
        {
            get
            {
                return _id;
            }
            set
            {
                if (_id == value)
                    return;
                _id = value;
            }
        }

        public ViEnderecoCartografia (){

         
        }

        public string Cep
        {
            get
            {
                return _cep;
            }
            set
            {
                if (_cep == value)
                    return;
                _cep = value;
            }
        }
        public string TipoLogradouro
        {
            get
            {
                return _tipoLogradouro;
            }
            set
            {
                if (_tipoLogradouro == value)
                    return;
                _tipoLogradouro = value;
            }
        }
        
        public int LogradouroID
        {
            get
            {
                return _logradouroID;
            }
            set
            {
                if (_logradouroID == value)
                    return;
                _logradouroID = value;
            }
        }
        public int BairroID
        {
            get
            {
                return _bairroID;
            }
            set
            {
                if (_bairroID == value)
                    return;
                _bairroID = value;
            }
        }
        public string Bairro
        {
            get
            {
                return _bairro;
            }
            set
            {
                if (_bairro == value)
                    return;
                _bairro = value;
            }
        }
        public string Logradouro
        {
            get
            {
                return _logradouro;
            }
            set
            {
                if (_logradouro == value)
                    return;
                _logradouro = value;
            }
        }
        public string Numero
        {
            get
            {
                return _numero;
            }
            set
            {
                if (_numero == value)
                    return;
                _numero = value;
            }
        }

    }
}
