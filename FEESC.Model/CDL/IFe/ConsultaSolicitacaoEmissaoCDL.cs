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

namespace FEESC.Model.CDL.IFe
{
    
    [Serializable]
    [XmlRoot(ElementName = "PedidoConsultaSolicitacaoEmissao")] //raiz  

    public class ConsultaSolicitacaoEmissaoCDL
    {
        private CabecalhoConsultaNFe _cabecalho;
        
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

            }
        }

        public CabecalhoConsultaNFe Cabecalho
        {
            get { return _cabecalho; }
            set { _cabecalho = value; }
        }        
    }

    public class CabecalhoConsultaNFe
    {
        private string _versao;
        private string _xmlns;
        private string _dataInicio;
        private string _dataFim;
        private string _status;        

        [XmlAttribute(AttributeName = "Versao")]
        public string Versao
        {
            get { return _versao; }
            set { _versao = value; }
        }
        
        [XmlAttribute(AttributeName = "Xmlns")]
        public string Xmlns
        {
            get { return _xmlns; }
            set { _xmlns = value; }
        }
        
        [XmlElement(ElementName = "DataInicio")]
        public string dataInicio
        {
            get { return _dataInicio; }
            set { _dataInicio = value; }
        }

        [XmlElement(ElementName = "DataFim")]
        public string dataFim
        {
            get { return _dataFim; }
            set { _dataFim = value; }
        }

        [XmlElement(ElementName = "Status")]
        public string status
        {
            get { return _status; }
            set { _status = value; }
        }       
    }
}


