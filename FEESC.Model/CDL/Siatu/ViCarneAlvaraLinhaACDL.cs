namespace FEESC.Model.CDL.Siatu
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    [Serializable]
    public class ViCarneAlvaraLinhaACDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _id_pessoa;
        private int _numero_cadastro_cmc;
        private String _codigo_cobranca;
        private String _inicio_atividade;
        private String _validade;
        private String _atividade_principal;
        private String _atividade_secundaria;

        public String Atividade_secundaria1
        {
            get { return _atividade_secundaria; }
            set { _atividade_secundaria = value; }
        }


        public int Id_pessoa
        {
            get { return _id_pessoa; }
            set { _id_pessoa = value; }
        }

        public int Numero_cadastro_cmc
        {
            get { return _numero_cadastro_cmc; }
            set { _numero_cadastro_cmc = value; }
        }

        public string Codigo_cobranca
        {
            get { return _codigo_cobranca; }
            set { _codigo_cobranca = value; }
        }

        public string Inicio_atividade
        {
            get { return _inicio_atividade; }
            set { _inicio_atividade = value; }
        }
        public string Validade
        {
            get { return _validade; }
            set { _validade = value; }
        }
        public string Atividade_principal
        {
            get { return _atividade_principal; }
            set { _atividade_principal = value; }
        }
        public string Atividade_secundaria
        {
            get { return _atividade_secundaria; }
            set { _atividade_secundaria = value; }
        }
    }
}
