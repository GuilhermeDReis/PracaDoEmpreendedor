namespace FEESC.Model.CDL.IFe {
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Model.CDL.Siatu;
    
    public class IfDevolucaoCreditoCDL : FEESC.Framework.CDL.GenericCDL {

        private string _cpfCnpj;
        private int _exercicio;
        private Int64 _numeroCadastro;
        private string _cmc;
        private decimal _valorDevolucao;
        private string _enviado;
        private ViPessoaTodasCDL _pessoa;
        private LancamentoCDL _lancamento;
        private IfIndicacaoCreditoCDL _ifIndicacaoCredito;
        private ViImovelCDL _imovel;

        public string CpfCnpj
        {
            get { return _cpfCnpj; }
            set { _cpfCnpj = value; }
        }

        public int Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }

        public Int64 NumeroCadastro
        {
            get { return _numeroCadastro; }
            set { _numeroCadastro = value; }
        }

        public string Cmc
        {
            get { return _cmc; }
            set { _cmc = value; }
        }

        public decimal ValorDevolucao
        {
            get { return _valorDevolucao; }
            set { _valorDevolucao = value; }
        }

        public string Enviado
        {
            get { return _enviado; }
            set { _enviado = value; }
        }

        public ViImovelCDL Imovel
        {
            get { return _imovel; }
            set { _imovel = value; }
        }

        public LancamentoCDL Lancamento
        {
            get { return _lancamento; }
            set { _lancamento = value; }
        }

        public IfIndicacaoCreditoCDL IfIndicacaoCredito
        {
            get { return _ifIndicacaoCredito; }
            set { _ifIndicacaoCredito = value; }
        }

        public ViPessoaTodasCDL Pessoa
        {
            get { return _pessoa; }
            set { _pessoa = value; }
        }
        
    }
}
