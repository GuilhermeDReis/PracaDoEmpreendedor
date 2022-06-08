using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.SiatuWeb
{
    [Serializable]
    public class UnidadeAvaliacaoPessoaCDL
    {
        private int _idImovelUnidade;
        private int _unidadeAvaliacao;
        private int _idPessoa;
        private string _cmc;
        private string _cpfCnpj;
        private string _nome;
        private string _nomeFantasia;

        public int IdImovelUnidade
        {
            get { return _idImovelUnidade; }
            set { _idImovelUnidade = value; }
        }

        public int UnidadeAvaliacao
        {
            get { return _unidadeAvaliacao; }
            set { _unidadeAvaliacao = value; }
        }

        public int IdPessoa
        {
            get { return _idPessoa; }
            set { _idPessoa = value; }
        }

        public string Cmc
        {
            get { return _cmc; }
            set { _cmc = value; }
        }

        public string CpfCnpj
        {
            get { return _cpfCnpj; }
            set { _cpfCnpj = value; }
        }

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }
    
        public string NomeFantasia
        {
            get { return _nomeFantasia; }
            set { _nomeFantasia = value; }
        }
    }
}
