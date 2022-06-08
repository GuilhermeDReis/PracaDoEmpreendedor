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
    public class ConsultaGuiaProdamBLL
    {
        public ConsultaGuiaProdamCDL CriaXML(DateTime dataInicio, DateTime dataFim, int status)
        {
            ConsultaGuiaProdamCDL ObjXml = new ConsultaGuiaProdamCDL();


            //  string ontem = System.DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd"); //1 semana

            ObjXml.xmlns = new XmlSerializerNamespaces();
            ObjXml.Xmlns = "http://nfse.blumenau.sc.gov.br";
            ObjXml.Cabecalho = new CabecalhoConsultaGuia();
            ObjXml.Cabecalho.Versao = "1";
            ObjXml.Cabecalho.Xmlns = string.Empty;
            ObjXml.Cabecalho.dataInicio = dataInicio.ToString("yyyy-MM-dd");
            ObjXml.Cabecalho.dataFim = dataFim.ToString("yyyy-MM-dd");
            //teste
            //ObjXml.Cabecalho.dataInicio = "2015-01-15";
            //ObjXml.Cabecalho.dataFim = "2015-01-15";
            ObjXml.Cabecalho.status = status.ToString(); //"3";

            /*
             Status da guia (na consulta)
                0 : Normal
                1 : Cancelada
                2 : Quitada
                3 : Todas             
             */

            return ObjXml;
        }



    }


}


