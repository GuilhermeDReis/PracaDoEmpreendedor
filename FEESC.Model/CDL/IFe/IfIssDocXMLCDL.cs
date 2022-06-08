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
    [XmlRoot(ElementName = "PedidoQuitaGuia")]
    public class IfIssDocXmlCDL
    {
        private Cabecalho _cabecalho;
        private BaixaManual _baixaManual;
        private List<Guia> _guia;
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

        [XmlElement(ElementName = "Guia")]   //1  
        public List<Guia> Guia
        {
            get { return _guia; }
            set { _guia = value; }
        }

        [XmlElement(ElementName = "BaixaManual")]   //1  
        public BaixaManual BaixaManual
        {
            get { return _baixaManual; }
            set { _baixaManual = value; }
        }
    }


    [Serializable]
    [XmlRoot(ElementName = "Guia")]
    public class Guia
    {
        private string _numeroGuia;
        private Double _valorPago;
        private string _dataPagamento;
        private string _xmlns;

        [XmlAttribute(AttributeName = "Xmlns")]
        public string Xmlns
        {
            get { return _xmlns; }
            set { _xmlns = value; }
        }

        [XmlElement(ElementName = "NumeroGuia")]
        public string NumeroGuia
        {
            get { return this._numeroGuia; }
            set { this._numeroGuia = value; }
        }

        [XmlElement(ElementName = "DataPagamento")]
        public string DataPagamento
        {
            get { return this._dataPagamento; }
            set { this._dataPagamento = value; }
        }

        [XmlElement(ElementName = "ValorPago")]
        public Double ValorPago
        {
            get { return this._valorPago; }
            set { this._valorPago = value; }
        }
    }

    [Serializable]
    [XmlRoot(ElementName = "BaixaManual")]
    public class BaixaManual
    {

        private string _baixaManual;
        private string _xmlns;

        [XmlAttribute(AttributeName = "Xmlns")]
        public string Xmlns
        {
            get { return _xmlns; }
            set { _xmlns = value; }
        }

        //[XmlAttribute(AttributeName = "BaixaManual")]
        [XmlText]
        public string Baixa_Manual
        {
            get { return this._baixaManual; }
            set { this._baixaManual = value; }
        }
    }
}
