using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.IO;
using FEESC.Model.CDL.IFe;
using FEESC.Framework;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.SiatuWeb;
using FEESC.Model.CDL.Siatu;
using System.Xml;
using NHibernate.Mapping;

namespace FEESC.Model.CDL.IFe
{
    [Serializable]
    [XmlRoot(ElementName = "PedidoContribuinte")] //raiz    

    public class EnvioPessoaProdamCDL
    {
        private Cabecalho _cabecalho;
        private List<Contribuinte> _contribuinte;
        private string _xmlns;

        [XmlAttribute(AttributeName = "Xmlns")]
        public string Xmlns
        {
            get { return _xmlns; }
            set { _xmlns = value; }
        }

        [XmlNamespaceDeclarations()]
        public XmlSerializerNamespaces xmlns
        {
            get
            {
                XmlSerializerNamespaces xsn = new XmlSerializerNamespaces();
                xsn.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");
                xsn.Add("xsd", "http://www.w3.org/2001/XMLSchema");
                return xsn;
            }
            set
            {
                //xmlns = value;
            }
        }

        [XmlElement(ElementName = "Cabecalho")]   //1  
        public Cabecalho Cabecalho
        {
            get { return _cabecalho; }
            set { _cabecalho = value; }
        }

        [XmlElement(ElementName = "Contribuinte")]   //1  
        public List<Contribuinte> Contribuinte
        {
            get { return _contribuinte; }
            set { _contribuinte = value; }
        }
    }

    public class Cabecalho
    {
        private string _versao;

        [XmlAttribute(AttributeName = "Versao")]
        public string Versao
        {
            get { return _versao; }
            set { _versao = value; }
        }

        private string _xmlns;

        [XmlAttribute(AttributeName = "Xmlns")]
        public string Xmlns
        {
            get { return _xmlns; }
            set { _xmlns = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Contribuinte")] //raiz  
    public class Contribuinte
    {
        private string _codCtbuMobi;
        private string _codTipCtbuMobi;
        private string _nomRzaoSociCtbu;
        private CpfCnpj _cpf_cnpj;
        private Endereco _endereco;
        private string _dataInicioAtividade;
        private int _status;
        private Tributacao _tributacao;
        private string _orgaoPublico;
        private List<string> _atividade;
        private List<string> _cnae;
        private string _xmlns;
        private int _tipoContribuinte;
        private string _condominioResidencial;

        [XmlAttribute(AttributeName = "Xmlns")]
        public string Xmlns
        {
            get { return _xmlns; }
            set { _xmlns = value; }
        }

        [XmlElement(ElementName = "InscricaoMunicipal")]   //3
        public string CodCtbuMobi
        {
            get { return _codCtbuMobi; }
            set { _codCtbuMobi = value; }
        }

        [XmlElement(ElementName = "TipoInscricaoMunicipal")]   //4
        public string CodTipCtbuMobi
        {
            get { return _codTipCtbuMobi; }
            set { _codTipCtbuMobi = value; }
        }

        [XmlElement(ElementName = "RazaoSocial")] //5  
        public string NomRzaoSociCtbu
        {
            get { return _nomRzaoSociCtbu; }
            set { _nomRzaoSociCtbu = value; }
        }

        //tag CPFCNPJ
        [XmlElement(ElementName = "CPFCNPJ")]
        public CpfCnpj Cpf_Cnpj
        {
            get { return _cpf_cnpj; }
            set { _cpf_cnpj = value; }
        }

        //Tag Endereco
        [XmlElement(ElementName = "Endereco")]
        public Endereco Endereco
        {
            get { return _endereco; }
            set { _endereco = value; }
        }

        //Tag DataInicioAtividade
        [XmlElement(ElementName = "DataInicioAtividade")]
        public string DataInicioAtividade
        {
            get { return _dataInicioAtividade; }
            set { _dataInicioAtividade = value; }
        }

        //Tag Status
        [XmlElement(ElementName = "Status")]
        public int Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public Tributacao Tributacao
        {
            get { return _tributacao; }
            set { _tributacao = value; }
        }

        //Tag OrgaoPublico
        [XmlElement(ElementName = "OrgaoPublico")]
        public string OrgaoPublico
        {
            get { return _orgaoPublico; }
            set { _orgaoPublico = value; }
        }
        //Tag CondominioResidencial
        [XmlElement(ElementName = "CondominioResidencial")]
        public string CondominioResidencial
        {
            get { return _condominioResidencial; }
            set { _condominioResidencial = value; }
        }

        //Tag Atividade
        [XmlElement(ElementName = "Atividade")]
        public List<string> Atividade
        {
            get { return _atividade; }
            set { _atividade = value; }
        }

        [XmlElement(ElementName = "CNAE")] //16
        public List<string> Cnae
        {
            get { return _cnae; }
            set { _cnae = value; }
        }
        
        //Tag Tipo do contribuinte (Prestador ou Tomador)
        [XmlElement(ElementName = "TipoContribuinte")] //167
        public int TipoContribuinte
        {
            get { return _tipoContribuinte; }
            set { _tipoContribuinte = value; }
        }

        // FIM [XmlElement(ElementName = "Contribuinte")]   //2        
    }

    [Serializable]
    [XmlRoot(ElementName = "CPFCNPJ")] //nó 
    public class CpfCnpj
    {
        private string _cnpj;
        private string _xmlns;

        [XmlAttribute(AttributeName = "Xmlns")]
        public string Xmlns
        {
            get { return _xmlns; }
            set { _xmlns = value; }
        }

        [XmlElement(ElementName = "CNPJ")]   //1  
        public string Cnpj
        {
            get { return _cnpj; }
            set { _cnpj = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Endereco")] //nó 
    public class Endereco
    {
        private string _codTipLogCtbu;
        private string _txtNomeLogCtbu;
        private string _codNroImov;
        private string _txtCplmEndeCtbu;
        private string _nomBaiCtbu;
        private int _codigoMunicipio;
        private string _codCep;
        private string _uf;
        private string _xmlns;

        [XmlAttribute(AttributeName = "Xmlns")]
        public string Xmlns
        {
            get { return _xmlns; }
            set { _xmlns = value; }
        }

        [XmlElement(ElementName = "TipoLogradouro")] //7
        public string CodTipLogCtbu
        {
            get { return _codTipLogCtbu; }
            set { _codTipLogCtbu = value; }
        }

        [XmlElement(ElementName = "Logradouro")] //8
        public string TxtNomeLogCtbu
        {
            get { return _txtNomeLogCtbu; }
            set { _txtNomeLogCtbu = value; }
        }

        [XmlElement(ElementName = "NumeroEndereco")] //9
        public string CodNroImov
        {
            get { return _codNroImov; }
            set { _codNroImov = value; }
        }

        [XmlElement(ElementName = "ComplementoEndereco")] //10
        public string TxtCplmEndeCtbu
        {
            get { return _txtCplmEndeCtbu; }
            set { _txtCplmEndeCtbu = value; }
        }

        [XmlElement(ElementName = "Bairro")] //11
        public string NomBaiCtbu
        {
            get { return _nomBaiCtbu; }
            set { _nomBaiCtbu = value; }
        }

        [XmlElement(ElementName = "Cidade")] //12
        public int CodigoMunicipio
        {
            get { return _codigoMunicipio; }
            set { _codigoMunicipio = value; }
        }

        [XmlElement(ElementName = "UF")] //13
        public string Uf
        {
            get { return _uf; }
            set { _uf = value; }
        }

        [XmlElement(ElementName = "CEP")] //14

        public string CodCep
        {
            get { return _codCep; }
            set { _codCep = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "Tributacao")] //nó 
    public class Tributacao
    {
        private string _tipoTributacao;
        private string _dataIniTrib;
        private string _dataFimTrib;
        private string _xmlns;

        [XmlAttribute(AttributeName = "Xmlns")]
        public string Xmlns
        {
            get { return _xmlns; }
            set { _xmlns = value; }
        }

        [XmlElement(ElementName = "Opcao")] //15
        public string TipoTributacao
        {
            get { return _tipoTributacao; }
            set { _tipoTributacao = value; }
        }

        [XmlElement(ElementName = "DataInicio")] //16
        public string DataIniTrib
        {
            get { return _dataIniTrib; }
            set { _dataIniTrib = value; }
        }

        [XmlElement(ElementName = "DataFim")] //17
        public string DataFimTrib
        {
            get { return _dataFimTrib; }
            set { _dataFimTrib = value; }
        }
    }
}
