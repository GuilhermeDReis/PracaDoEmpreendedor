using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;


namespace FEESC.Model.CDL.Visa
{

    [Serializable]
    public class ViProcessoArquitetonicoCDL : GenericCDL
    {
        private int _id;
        private string numero_alvara;
        private string numero_processo;
        private string cpf_cnpj;
        private string nome;
        private string cmc;
        private string situacao_alvara;
        private int id_pessoa;
        private int id_processo;

        public string Numero_alvara
        {
            get { return numero_alvara; }
            set { numero_alvara = value; }
        }

        public string Numero_processo
        {
            get { return numero_processo; }
            set { numero_processo = value; }
        }

        public string Situacao_alvara
        {
            get { return situacao_alvara; }
            set { situacao_alvara = value; }
        }

        public string Cmc
        {
            get { return cmc; }
            set { cmc = value; }
        }

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public string Cpf_cnpj
        {
            get { return cpf_cnpj; }
            set { cpf_cnpj = value; }
        }

        public int Id_pessoa
        {
            get { return id_pessoa; }
            set { id_pessoa = value; }
        }

        public int Id_processo
        {
            get { return id_processo; }
            set { id_processo = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
    }
}
