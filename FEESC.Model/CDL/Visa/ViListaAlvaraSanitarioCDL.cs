using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;


namespace FEESC.Model.CDL.Visa
{

    [Serializable]
    public class ViListaAlvaraSanitarioCDL : GenericCDL
    {
        private int _idAlvara;

        public int IdAlvara
        {
            get { return _idAlvara; }
            set { _idAlvara = value; }
        }

        private int _exercicio;

        public int Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }

        private string _cpf_cnpj;

        public string CPF_CNPJ
        {
            get { return _cpf_cnpj; }
            set { _cpf_cnpj = value; }
        }

        private string _nome_tipo_processo;

        public string NomeTipoProcesso
        {
            get { return _nome_tipo_processo; }
            set { _nome_tipo_processo = value; }
        }
        private string _dataPeticao;

        public string DataPeticao
        {
            get { return _dataPeticao; }
            set { _dataPeticao = value; }
        }
        private string _dataValidade;

        public string DataValidade
        {
            get { return _dataValidade; }
            set { _dataValidade = value; }
        }
        private string _dataEmissao;

        public string DataEmissao
        {
            get { return _dataEmissao; }
            set { _dataEmissao = value; }
        }
        private string _num_processo;

        public string NumProcesso
        {
            get { return _num_processo; }
            set { _num_processo = value; }
        }
        private string _numeroAlvara;

        public string NumAlvara
        {
            get { return _numeroAlvara; }
            set { _numeroAlvara = value; }
        }
        private string _razao_social;

        public string RazaoSocial
        {
            get { return _razao_social; }
            set { _razao_social = value; }
        }
        private int _cmc;

        public int Cmc
        {
            get { return _cmc; }
            set { _cmc = value; }
        }
        private string _situacao_alvara;

        public string SituacaoAlvara
        {
            get { return _situacao_alvara; }
            set { _situacao_alvara = value; }
        }
        private string _ativo;

        public string Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }
    }
}
