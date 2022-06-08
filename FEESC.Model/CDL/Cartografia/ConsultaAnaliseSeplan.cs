using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.Cartografia
{
    /// <summary>
    /// Análise das consulta sem desenho cartografico
    /// </summary>
    public class ConsultaAnaliseSeplan
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private int _idBairro;

        public int IdBairro
        {
            get { return _idBairro; }
            set { _idBairro = value; }
        }
        private string _bairro;

        public string Bairro
        {
            get { return _bairro; }
            set { _bairro = value; }
        }
        private int _idLogradouro;

        public int IdLogradouro
        {
            get { return _idLogradouro; }
            set { _idLogradouro = value; }
        }
        private string _logradouro;

        public string Logradouro
        {
            get { return _logradouro; }
            set { _logradouro = value; }
        }
        private string _numero;

        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }
        private string _numeroConsulta;

        public string NumeroConsulta
        {
            get { return _numeroConsulta; }
            set { _numeroConsulta = value; }
        }

        private string _inscricaoCadastral;

        public string InscricaoCadastral
        {
            get { return _inscricaoCadastral; }
            set { _inscricaoCadastral = value; }
        }

    }
}
