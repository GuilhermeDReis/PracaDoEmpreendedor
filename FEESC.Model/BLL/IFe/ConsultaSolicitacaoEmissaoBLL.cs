using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.BLL.IFe;
using FEESC.Model.CDL.IFe;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Visa;
using NHibernate;
using NHibernate.Criterion;

namespace FEESC.Model.BLL.IFe
{
    public class ConsultaSolicitacaoEmissaoBLL
    {
        public ConsultaSolicitacaoEmissaoCDL CriaXML(string dataEmitentesNFSe)
        {
            ConsultaSolicitacaoEmissaoCDL ObjXml = new ConsultaSolicitacaoEmissaoCDL();


           // string ontem = System.DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd"); //Devido Sábado e Domingo - 4

            ObjXml.xmlns = new XmlSerializerNamespaces();
            ObjXml.Xmlns = "http://nfse.blumenau.sc.gov.br";
            ObjXml.Cabecalho = new CabecalhoConsultaNFe();
            ObjXml.Cabecalho.Versao = "1";
            ObjXml.Cabecalho.Xmlns = string.Empty;
            ObjXml.Cabecalho.dataInicio = Convert.ToDateTime(dataEmitentesNFSe).ToString("yyyy-MM-dd");
            ObjXml.Cabecalho.dataFim = System.DateTime.Today.ToString("yyyy-MM-dd");            
           // ObjXml.Cabecalho.dataInicio = "2011-01-01";
           // ObjXml.Cabecalho.dataFim = "2011-03-24";
            ObjXml.Cabecalho.status = "3";

            return ObjXml;
        }

    }


}


