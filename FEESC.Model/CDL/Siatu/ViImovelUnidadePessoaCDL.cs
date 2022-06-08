namespace FEESC.Model.CDL.Siatu {

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using System.Collections;

    [Serializable]
    public class ViImovelUnidadePessoaCDL : FEESC.Framework.CDL.GenericCDL {

        private String _inscricaoCadastral;
        private int _numeroCadastro;
        private int _unidadeAvaliacao;
        private String _tipoUso;
        private String _tipologia;
        private Double _areaConstruida;
        private Double _areaReal;
        private Double _fracaoIdeal;
        private String _logradouroImovel;
        private String _numeroImovel;
        private String _complementoImovel;
        private String _bairroImovel;
        private String _cidadeImovel;
        private String _cepImovel;
        private String _imovelAtivo;
        private String _imovelUnidadeAtivo;            
        private int _idLote;
        private int _idImovel; //Unidade;
        private int _idImovelLote;
        private String _trdsiq;        
        private String _cpfCnpj;
        private String _cmc;
        private int _pessoaTipo;
        private String _temPessoaPjImovel;
        private String _temPessoaPjImovelUnidade;
        // private int _idImovel;   

        /*
        public int IdImovel
        {
            get { return _idImovel; }
            set { _idImovel = value; }
        }*/

        public string InscricaoCadastral
        {
            get { return _inscricaoCadastral; }
            set { _inscricaoCadastral = value; }
        }

        public int NumeroCadastro
        {
            get { return _numeroCadastro; }
            set { _numeroCadastro = value; }
        }

        public int UnidadeAvaliacao
        {
            get { return _unidadeAvaliacao; }
            set { _unidadeAvaliacao = value; }
        }

        public String TipoUso
        {
            get { return _tipoUso; }
            set { _tipoUso = value; }
        }

        public String Tipologia
        {
            get { return _tipologia; }
            set { _tipologia = value; }
        }

        public Double AreaConstruida
        {
            get { return _areaConstruida; }
            set { _areaConstruida = value; }
        }

        public Double FracaoIdeal
        {
            get { return _fracaoIdeal; }
            set { _fracaoIdeal = value; }
        }

        public Double AreaReal
        {
            get { return _areaReal; }
            set { _areaReal = value; }
        }

        public String LogradouroImovel
        {
            get { return _logradouroImovel; }
            set { _logradouroImovel = value; }
        }

        public String NumeroImovel
        {
            get { return _numeroImovel; }
            set { _numeroImovel = value; }
        }

        public String ComplementoImovel
        {
            get { return _complementoImovel; }
            set { _complementoImovel = value; }
        }

        public String BairroImovel
        {
            get { return _bairroImovel; }
            set { _bairroImovel = value; }
        }

        public String CidadeImovel
        {
            get { return _cidadeImovel; }
            set { _cidadeImovel = value; }
        }

        public String CepImovel
        {
            get { return _cepImovel; }
            set { _cepImovel = value; }
        }

        public String ImovelAtivo
        {
            get { return _imovelAtivo; }
            set { _imovelAtivo = value; }
        }

        public String ImovelUnidadeAtivo
        {
            get { return _imovelUnidadeAtivo; }
            set { _imovelUnidadeAtivo = value; }
        }

        public int IdLote
        {
            get { return _idLote; }
            set { _idLote = value; }
        }

        public int IdImovel //Unidade
        {
            get { return _idImovel; }
            set { _idImovel = value; }
        }

        public int IdImovelLote
        {
            get { return _idImovelLote; }
            set { _idImovelLote = value; }
        }

        public String Trdsiq
        {
            get { return _trdsiq; }
            set { _trdsiq = value; }
        }

        public String CpfCnpj
        {
            get { return _cpfCnpj; }
            set { _cpfCnpj = value; }
        }

        public String Cmc
        {
            get { return _cmc; }
            set { _cmc = value; }
        }

        public int PessoaTipo
        {
            get { return _pessoaTipo; }
            set { _pessoaTipo = value; }
        }

        public String TemPessoaPjImovel
        {
            get { return _temPessoaPjImovel; }
            set { _temPessoaPjImovel = value; }
        }

        public String TemPessoaPjImovelUnidade
        {
            get { return _temPessoaPjImovelUnidade; }
            set { _temPessoaPjImovelUnidade = value; }
        }

    }
}
