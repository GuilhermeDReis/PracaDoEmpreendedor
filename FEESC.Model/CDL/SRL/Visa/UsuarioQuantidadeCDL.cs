using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.Visa
{
    [Serializable]
    public class UsuarioQuantidadeCDL
    {
        private string _login;
        private int _quantidade;
        private string _nome;
        private int _idUsuario;

        public string Login
        {
            get { return _login; }
            set { _login = value; }
        }

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        public int IdUsuario
        {
            get { return _idUsuario; }
            set { _idUsuario = value; }
        }

        public int Quantidade
        {
            get { return _quantidade; }
            set { _quantidade = value; }
        }
    }
}
