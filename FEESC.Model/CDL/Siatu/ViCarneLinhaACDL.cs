namespace FEESC.Model.CDL.Siatu
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    
    [Serializable]
    public class ViCarneLinhaACDL : FEESC.Framework.CDL.GenericCDL
    {
        private String _LINHA_A;
        private int _ID_IMOVEL;
        private int _EXERCICIO;
        private String _NOME_CONTRIBUINTE;
        private int _NUMERO_CADASTRO;
        private String _INSCRICAO_CADASTRAL;
        private String _LOGRADOURO_IMOVEL;
        private String _NUMERO_IMOVEL;
        private String _COMPLEMENTO_IMOVEL;
        private String _CAIXA_POSTAL_IMOVEL;
        private String _BAIRRO_IMOVEL;
        private String _CEP_IMOVEL;
        private String _CIDADE_IMOVEL;
        private String _UF_IMOVEL;
        private String _LOGRADOURO_ENTREGA;
        private String _NUMERO_ENTREGA;
        private String _COMPLEMENTO_ENTREGA;
        private String _CAIXA_POSTAL_ENTREGA;
        private String _BAIRRO_ENTREGA;
        private String _CEP_ENTREGA;
        private String _CIDADE_ENTREGA;
        private String _UF_ENTREGA;
        private String _AREA_TERRENO;
        private String _FRACAO_IDEAL;
        private int _ZONA_FISCAL;
        private int _SETOR;
        private String _VALOR_VENAL_TERRENO;
        private String _VALOR_VENAL_PREDIAL;
        private String _VALOR_VENAL_IMOVEL;
        private String _VALOR_IMPOSTO_TERRENO;
        private String _VALOR_IMPOSTO_PREDIAL;
        private String _TAXA_ILUMINACAO;
        private String _VALOR_IMPOSTO_TOTAL;
        private String _TESTADA_PRINCIPAL;
        private String _SITUACAO;
        private String _TOPOGRAFIA;
        private String _PEDOLOGIA;
        private String _QUOTA_INUNDACAO;
        private String _GEOMETRIA;
        private String _NOME_PROPRIETARIO;
        private String _TOTAL_GERAL_IMPOSTO;
        private String _TOTAL_AREA_UNIDADES;
        private String _MENSAGEM;
        private String _CPF_CNPJ_NOME_CONTRIBUINTE;
        private String _DESCONTO_BOM_PAGADOR;
        private String _NOTIFICACAO_CODIGO_BARRAS;
        private String _INSTRUCAO_GUIA;
        private String _AGENCIA_CEDENTE;
        private String _COD_BANCO_FICHA;
        private String _NOME_BANCO;
        private String _DESCONTO_NOTA_BLU;
        private String _OBSERVACOES_PREDIAIS;


        public String LINHA_A
        {
            get { return _LINHA_A; }
            set { _LINHA_A = value; }
        }
        public int ID_IMOVEL
        {
            get { return _ID_IMOVEL; }
            set { _ID_IMOVEL = value; }
        }
        public int EXERCICIO
        {
            get { return _EXERCICIO; }
            set { _EXERCICIO = value; }
        }
        public String NOME_CONTRIBUINTE
        {
            get { return _NOME_CONTRIBUINTE; }
            set { _NOME_CONTRIBUINTE = value; }
        }
        public int NUMERO_CADASTRO
        {
            get { return _NUMERO_CADASTRO; }
            set { _NUMERO_CADASTRO = value; }
        }
        public String INSCRICAO_CADASTRAL
        {
            get { return _INSCRICAO_CADASTRAL; }
            set { _INSCRICAO_CADASTRAL = value; }
        }
        public String LOGRADOURO_IMOVEL
        {
            get { return _LOGRADOURO_IMOVEL; }
            set { _LOGRADOURO_IMOVEL = value; }
        }
        public String NUMERO_IMOVEL
        {
            get { return _NUMERO_IMOVEL; }
            set { _NUMERO_IMOVEL = value; }
        }
        public String COMPLEMENTO_IMOVEL
        {
            get { return _COMPLEMENTO_IMOVEL; }
            set { _COMPLEMENTO_IMOVEL = value; }
        }
        public String CAIXA_POSTAL_IMOVEL
        {
            get { return _CAIXA_POSTAL_IMOVEL; }
            set { _CAIXA_POSTAL_IMOVEL = value; }
        }
        public String BAIRRO_IMOVEL
        {
            get { return _BAIRRO_IMOVEL; }
            set { _BAIRRO_IMOVEL = value; }
        }
        public String CEP_IMOVEL
        {
            get { return _CEP_IMOVEL; }
            set { _CEP_IMOVEL = value; }
        }
        public String CIDADE_IMOVEL
        {
            get { return _CIDADE_IMOVEL; }
            set { _CIDADE_IMOVEL = value; }
        }
        public String UF_IMOVEL
        {
            get { return _UF_IMOVEL; }
            set { _UF_IMOVEL = value; }
        }
        public String LOGRADOURO_ENTREGA
        {
            get { return _LOGRADOURO_ENTREGA; }
            set { _LOGRADOURO_ENTREGA = value; }
        }
        public String NUMERO_ENTREGA
        {
            get { return _NUMERO_ENTREGA; }
            set { _NUMERO_ENTREGA = value; }
        }
        public String COMPLEMENTO_ENTREGA
        {
            get { return _COMPLEMENTO_ENTREGA; }
            set { _COMPLEMENTO_ENTREGA = value; }
        }
        public String CAIXA_POSTAL_ENTREGA
        {
            get { return _CAIXA_POSTAL_ENTREGA; }
            set { _CAIXA_POSTAL_ENTREGA = value; }
        }
        public String BAIRRO_ENTREGA
        {
            get { return _BAIRRO_ENTREGA; }
            set { _BAIRRO_ENTREGA = value; }
        }
        public String CEP_ENTREGA
        {
            get { return _CEP_ENTREGA; }
            set { _CEP_ENTREGA = value; }
        }
        public String CIDADE_ENTREGA
        {
            get { return _CIDADE_ENTREGA; }
            set { _CIDADE_ENTREGA = value; }
        }
        public String UF_ENTREGA
        {
            get { return _UF_ENTREGA; }
            set { _UF_ENTREGA = value; }
        }
        public String AREA_TERRENO
        {
            get { return _AREA_TERRENO; }
            set { _AREA_TERRENO = value; }
        }
        public String FRACAO_IDEAL
        {
            get { return _FRACAO_IDEAL; }
            set { _FRACAO_IDEAL = value; }
        }
        public int ZONA_FISCAL
        {
            get { return _ZONA_FISCAL; }
            set { _ZONA_FISCAL = value; }
        }
        public int SETOR
        {
            get { return _SETOR; }
            set { _SETOR = value; }
        }
        public String VALOR_VENAL_TERRENO
        {
            get { return _VALOR_VENAL_TERRENO; }
            set { _VALOR_VENAL_TERRENO = value; }
        }
        public String VALOR_VENAL_PREDIAL
        {
            get { return _VALOR_VENAL_PREDIAL; }
            set { _VALOR_VENAL_PREDIAL = value; }
        }
        public String VALOR_VENAL_IMOVEL
        {
            get { return _VALOR_VENAL_IMOVEL; }
            set { _VALOR_VENAL_IMOVEL = value; }
        }
        public String VALOR_IMPOSTO_TERRENO
        {
            get { return _VALOR_IMPOSTO_TERRENO; }
            set { _VALOR_IMPOSTO_TERRENO = value; }
        }
        public String VALOR_IMPOSTO_PREDIAL
        {
            get { return _VALOR_IMPOSTO_PREDIAL; }
            set { _VALOR_IMPOSTO_PREDIAL = value; }
        }
        public String TAXA_ILUMINACAO
        {
            get { return _TAXA_ILUMINACAO; }
            set { _TAXA_ILUMINACAO = value; }
        }
        public String VALOR_IMPOSTO_TOTAL
        {
            get { return _VALOR_IMPOSTO_TOTAL; }
            set { _VALOR_IMPOSTO_TOTAL = value; }
        }
        public String TESTADA_PRINCIPAL
        {
            get { return _TESTADA_PRINCIPAL; }
            set { _TESTADA_PRINCIPAL = value; }
        }
        public String SITUACAO
        {
            get { return _SITUACAO; }
            set { _SITUACAO = value; }
        }
        public String TOPOGRAFIA
        {
            get { return _TOPOGRAFIA; }
            set { _TOPOGRAFIA = value; }
        }
        public String PEDOLOGIA
        {
            get { return _PEDOLOGIA; }
            set { _PEDOLOGIA = value; }
        }
        public String QUOTA_INUNDACAO
        {
            get { return _QUOTA_INUNDACAO; }
            set { _QUOTA_INUNDACAO = value; }
        }
        public String GEOMETRIA
        {
            get { return _GEOMETRIA; }
            set { _GEOMETRIA = value; }
        }
        public String NOME_PROPRIETARIO
        {
            get { return _NOME_PROPRIETARIO; }
            set { _NOME_PROPRIETARIO = value; }
        }
        public String TOTAL_GERAL_IMPOSTO
        {
            get { return _TOTAL_GERAL_IMPOSTO; }
            set { _TOTAL_GERAL_IMPOSTO = value; }
        }
        public String TOTAL_AREA_UNIDADES
        {
            get { return _TOTAL_AREA_UNIDADES; }
            set { _TOTAL_AREA_UNIDADES = value; }
        }
        public String MENSAGEM
        {
            get { return _MENSAGEM; }
            set { _MENSAGEM = value; }
        }
        public String CPF_CNPJ_NOME_CONTRIBUINTE
        {
            get { return _CPF_CNPJ_NOME_CONTRIBUINTE; }
            set { _CPF_CNPJ_NOME_CONTRIBUINTE = value; }
        }
        public String DESCONTO_BOM_PAGADOR
        {
            get { return _DESCONTO_BOM_PAGADOR; }
            set { _DESCONTO_BOM_PAGADOR = value; }
        }
        public String NOTIFICACAO_CODIGO_BARRAS
        {
            get { return _NOTIFICACAO_CODIGO_BARRAS; }
            set { _NOTIFICACAO_CODIGO_BARRAS = value; }
        }
        public String INSTRUCAO_GUIA
        {
            get { return _INSTRUCAO_GUIA; }
            set { _INSTRUCAO_GUIA = value; }
        }
        public String AGENCIA_CEDENTE
        {
            get { return _AGENCIA_CEDENTE; }
            set { _AGENCIA_CEDENTE = value; }
        }
        public String COD_BANCO_FICHA
        {
            get { return _COD_BANCO_FICHA; }
            set { _COD_BANCO_FICHA = value; }
        }
        public String NOME_BANCO
        {
            get { return _NOME_BANCO; }
            set { _NOME_BANCO = value; }
        }
        public String DESCONTO_NOTA_BLU
        {
            get { return _DESCONTO_NOTA_BLU; }
            set { _DESCONTO_NOTA_BLU = value; }
        }

        public String OBSERVACOES_PREDIAIS
        {
            get { return _OBSERVACOES_PREDIAIS; }
            set { _OBSERVACOES_PREDIAIS = value; }
        }
    }
}
