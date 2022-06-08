namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using System.Collections;

    [Serializable]
    public class ViImovelCDL : FEESC.Framework.CDL.GenericCDL
    {

        private int _idLote;
        private int _idImovel;
        private int _idImovelLote;
        private int _idEnderecoFisico;
        private String _unidade;
        private int _numeroUnidadesAvaliacao;
        private int _idImovelPatrimonio;
        private String _patrimonio;
        private String _observacoes;
        private DateTime? _dataCadastro;
        private DateTime _dataUltimaAlteracao;
        private Double _ocupIrregularAreaTerreno;
        private Double _ocupIrregularTestada;
        private int _numeroCadastro;
        private String _inscricaoCadastral;
        private String _inscCadastralPesquisa;
        private String _logradouroImovel;
        private String _numeroImovel;
        private String _complementoImovel;
        private String _caixaPostalImovel;
        private String _bairroImovel;
        private String _cepImovel;
        private String _cidadeImovel;
        private String _ufImovel;
        private String _logradouroEntrega;
        private String _numeroEntrega;
        private String _caixaPostalEntrega;
        private String _complementoEntrega;
        private String _bairroEntrega;
        private String _cepEntrega;
        private String _cidadeEntrega;
        private String _ufEntrega;
        private int _idPessoaCartorio;
        private String _matriculaCartorio;
        private String _cpfCnpjCartorio;
        private String _cartorio;
        private int _idPessoaProprietDireito;
        private String _proprietarioDireito;
        private int _idPessoaProprietFato;
        private String _proprietarioFato;
        private String _cpfCnpjProprietarioDireito;
        private String _cpfCnpjProprietarioFato;
        private String _nomeCondominio;
        private int? _numeroBlocos;
        private String _cpfCnpjImobiliaria;
        private String _imobiliaria;
        private string _trdsiq;
        private string _ativo;
        private IList<ViImovelUnidadeCDL> _imovelUnidade;
        private int _idBairro;
        private int _idLogradouro;
        private string _siglaLogradouroTipo;
        private string _descricaoLogradouroTipo;
        private ViLoteCDL _instanciaLote;


        public ViLoteCDL InstanciaLote
        {
            get { return _instanciaLote; }
            set { _instanciaLote = value; }
        }

        public string PercentualAreaUrbana
        {
            get
            {
                if (_instanciaLote != null)
                    return _instanciaLote.PercentualAreaUrbana.ToString();
                else
                    return string.Empty;
            }
        }

        public string PercentualAreaRural
        {
            get
            {
                if (_instanciaLote != null)
                    return _instanciaLote.PercentualAreaRural.ToString();
                else
                    return string.Empty;
            }
        }

        public string AreaTerreno
        {
            get
            {
                if (_instanciaLote != null)
                    return _instanciaLote.AreaTerreno.ToString();
                else
                    return string.Empty;
            }
        }

        public int IdImovel
        {
            get { return _idImovel; }
            set { _idImovel = value; }
        }

        public string DescricaoLogradouroTipo
        {
            get { return _descricaoLogradouroTipo; }
            set { _descricaoLogradouroTipo = value; }
        }

        public string SiglaLogradouroTipo
        {
            get { return _siglaLogradouroTipo; }
            set { _siglaLogradouroTipo = value; }
        }


        public override string ToString()
        {
            return Trdsiq.ToString();
        }

        public IList<ViImovelUnidadeCDL> ImovelUnidade
        {
            get { return _imovelUnidade; }
            set { _imovelUnidade = value; }
        }

        public int IdEnderecoFisico
        {
            get { return _idEnderecoFisico; }
            set { _idEnderecoFisico = value; }
        }

        public String InscCadastralPesquisa
        {
            get { return _inscCadastralPesquisa; }
            set { _inscCadastralPesquisa = value; }
        }

        public string Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public string Trdsiq
        {
            get { return _trdsiq; }
            set { _trdsiq = value; }
        }

        public int IdLote
        {
            get { return _idLote; }
            set { _idLote = value; }
        }

        public int IdImovelLote
        {
            get { return _idImovelLote; }
            set { _idImovelLote = value; }
        }

        public String Unidade
        {
            get { return _unidade; }
            set { _unidade = value; }
        }

        public int NumeroUnidadesAvaliacao
        {
            get { return _numeroUnidadesAvaliacao; }
            set { _numeroUnidadesAvaliacao = value; }
        }

        public int IdImovelPatrimonio
        {
            get { return _idImovelPatrimonio; }
            set { _idImovelPatrimonio = value; }
        }

        public String Patrimonio
        {
            get { return _patrimonio; }
            set { _patrimonio = value; }
        }

        public String Observacoes
        {
            get { return _observacoes; }
            set { _observacoes = value; }
        }

        public DateTime? DataCadastro
        {
            get { return _dataCadastro; }
            set { _dataCadastro = value; }
        }

        public DateTime DataUltimaAlteracao
        {
            get { return _dataUltimaAlteracao; }
            set { _dataUltimaAlteracao = value; }
        }

        public Double OcupIrregularTestada
        {
            get { return _ocupIrregularTestada; }
            set { _ocupIrregularTestada = value; }
        }

        public Double OcupIrregularAreaTerreno
        {
            get { return _ocupIrregularAreaTerreno; }
            set { _ocupIrregularAreaTerreno = value; }
        }

        public int IdPessoaCartorio
        {
            get { return _idPessoaCartorio; }
            set { _idPessoaCartorio = value; }
        }

        public String Cartorio
        {
            get { return _cartorio; }
            set { _cartorio = value; }
        }

        public String MatriculaCartorio
        {
            get { return _matriculaCartorio; }
            set { _matriculaCartorio = value; }
        }

        public String CpfCnpjCartorio
        {
            get { return _cpfCnpjCartorio; }
            set { _cpfCnpjCartorio = value; }
        }

        public int IdPessoaProprietFato
        {
            get { return _idPessoaProprietFato; }
            set { _idPessoaProprietFato = value; }
        }

        public String CpfCnpjProprietarioFato
        {
            get { return _cpfCnpjProprietarioFato; }
            set { _cpfCnpjProprietarioFato = value; }
        }

        public String CaixaPostalEntrega
        {
            get { return _caixaPostalEntrega; }
            set { _caixaPostalEntrega = value; }
        }

        public int IdPessoaProprietDireito
        {
            get { return _idPessoaProprietDireito; }
            set { _idPessoaProprietDireito = value; }
        }

        public String CpfCnpjProprietarioDireito
        {
            get { return _cpfCnpjProprietarioDireito; }
            set { _cpfCnpjProprietarioDireito = value; }
        }

        public String UfEntrega
        {
            get { return _ufEntrega; }
            set { _ufEntrega = value; }
        }

        public String CidadeEntrega
        {
            get { return _cidadeEntrega; }
            set { _cidadeEntrega = value; }
        }

        public String CepEntrega
        {
            get { return _cepEntrega; }
            set { _cepEntrega = value; }
        }

        public String BairroEntrega
        {
            get { return _bairroEntrega; }
            set { _bairroEntrega = value; }
        }

        public String ComplementoEntrega
        {
            get { return _complementoEntrega; }
            set { _complementoEntrega = value; }
        }


        public String NumeroEntrega
        {
            get { return _numeroEntrega; }
            set { _numeroEntrega = value; }
        }

        public String LogradouroEntrega
        {
            get { return _logradouroEntrega; }
            set { _logradouroEntrega = value; }
        }

        public String UfImovel
        {
            get { return _ufImovel; }
            set { _ufImovel = value; }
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

        public String BairroImovel
        {
            get { return _bairroImovel; }
            set { _bairroImovel = value; }
        }

        public String CaixaPostalImovel
        {
            get { return _caixaPostalImovel; }
            set { _caixaPostalImovel = value; }
        }

        public String ComplementoImovel
        {
            get { return _complementoImovel; }
            set { _complementoImovel = value; }
        }

        public String NumeroImovel
        {
            get { return _numeroImovel; }
            set { _numeroImovel = value; }
        }

        public String LogradouroImovel
        {
            get { return _logradouroImovel; }
            set { _logradouroImovel = value; }
        }

        public String ProprietarioFato
        {
            get { return _proprietarioFato; }
            set { _proprietarioFato = value; }
        }

        public virtual int NumeroCadastro
        {
            get { return _numeroCadastro; }
            set { _numeroCadastro = value; }
        }

        public virtual string InscricaoCadastral
        {
            get { return _inscricaoCadastral; }
            set { _inscricaoCadastral = value; }
        }

        public virtual string ProprietarioDireito
        {
            get { return _proprietarioDireito; }
            set { _proprietarioDireito = value; }
        }

        public String NomeCondominio
        {
            get { return _nomeCondominio; }
            set { _nomeCondominio = value; }
        }

        public int? NumeroBlocos
        {
            get { return _numeroBlocos; }
            set { _numeroBlocos = value; }
        }

        public String CpfCnpjImobiliaria
        {
            get { return _cpfCnpjImobiliaria; }
            set { _cpfCnpjImobiliaria = value; }
        }

        public String Imobiliaria
        {
            get { return _imobiliaria; }
            set { _imobiliaria = value; }
        }
        public int IdBairro
        {
            get { return _idBairro; }
            set { _idBairro = value; }
        }

        public int IdLogradouro
        {
            get { return _idLogradouro; }
            set { _idLogradouro = value; }
        }

        public string DisplayCartografia
        {
            get
            {
                if (!string.IsNullOrEmpty(_numeroImovel))
                    return _numeroImovel + " - " + _proprietarioDireito + " - " + _unidade;
                else
                    return "Sem número - " + _proprietarioDireito + " - " + _unidade;
            }
        }

        public string NumeroLote
        {
            get
            {
                if (!string.IsNullOrEmpty(InscricaoCadastral))
                {
                    string[] lista = null;
                    int nro = 0;
                    if (!string.IsNullOrEmpty(InscricaoCadastral))
                    {
                        lista = InscricaoCadastral.Split('.');
                        if (lista.Length <= 1)
                            lista = InscricaoCadastral.Split(',');
                        nro = int.Parse(lista[4].ToString());
                    }
                    return nro.ToString();
                }
                else
                    return string.Empty;

            }
        }

        /// <summary>
        /// Formata a string de endereço conforme parametros de formatação informados. 
        /// <para/>tpl = Tipo logradouro, lgr = Logradouro imovel, nrm = numero, 
        /// <para />brr = Bairro, cpl = complemento, mnp = municipio, uf = estado,
        /// <para/>CP = cep
        /// </summary>
        /// <param name="format"></param>
        /// <returns></returns>
        public string ToString(string format)
        {
            format = format.Replace("tpl", DescricaoLogradouroTipo);
            format = format.Replace("lgr", LogradouroImovel);
            format = format.Replace("nrm", NumeroImovel);
            format = format.Replace("brr", BairroImovel);
            format = format.Replace("cpl", ComplementoImovel);
            format = format.Replace("mnp", CidadeImovel);
            format = format.Replace("uf", UfImovel);
            format = format.Replace("CP", CepImovel.Replace("-", string.Empty).Insert(5, "-"));
            return format;
        }
    }
}
