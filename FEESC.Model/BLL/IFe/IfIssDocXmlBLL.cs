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
using System.Collections;
using NHibernate.Mapping;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Model.BLL
{
    public class IfIssDocXmlBLL
    {
        public List<IfIssDocXmlCDL> XmlQuitaGuia()
        {
            IList<IfIssDocCDL> listaQuitaGuia = Singleton<IfIssDocBLL>.Instance.RetornaGuiasNaoEnviadas();
            IfIssDocXmlCDL ObjXmlQuitaGuiaRegular = new IfIssDocXmlCDL(); // alterado nome da variavel, e criado nova do mesmo tipo para regular/irregular
            IfIssDocXmlCDL ObjXmlQuitaGuiaIrregular = new IfIssDocXmlCDL();
            List<Guia> listaGuiaXml = new List<Guia>(); // duas listas, uma para cada situação
            List<Guia> listaGuiaXmlIrregular = new List<Guia>();
            DateTime DataTemp;

            ObjXmlQuitaGuiaRegular.xmlns = new XmlSerializerNamespaces();
            ObjXmlQuitaGuiaRegular.Xmlns = "http://nfse.blumenau.sc.gov.br";
            ObjXmlQuitaGuiaRegular.Cabecalho = new Cabecalho();
            ObjXmlQuitaGuiaRegular.Cabecalho.Versao = "1";
            ObjXmlQuitaGuiaRegular.Cabecalho.Xmlns = string.Empty;

            ObjXmlQuitaGuiaIrregular.xmlns = new XmlSerializerNamespaces();
            ObjXmlQuitaGuiaIrregular.Xmlns = "http://nfse.blumenau.sc.gov.br";
            ObjXmlQuitaGuiaIrregular.Cabecalho = new Cabecalho();
            ObjXmlQuitaGuiaIrregular.Cabecalho.Versao = "1";
            ObjXmlQuitaGuiaIrregular.Cabecalho.Xmlns = string.Empty;
            //USAR AS LINHAS ABAIXO QUANDO A DATA DE PAGAMENTO FOR INFERIOR A DATA DE EMISSÃO
            ObjXmlQuitaGuiaIrregular.BaixaManual = new BaixaManual();
            ObjXmlQuitaGuiaIrregular.BaixaManual.Xmlns = string.Empty;
            ObjXmlQuitaGuiaIrregular.BaixaManual.Baixa_Manual = "1";


            foreach (IfIssDocCDL ObjXml in listaQuitaGuia)
            {
                Guia cGuia = new Guia();
                bool regular = false;
                cGuia.Xmlns = string.Empty;
                cGuia.NumeroGuia = ObjXml.NumeroControle;                
                DataTemp = Convert.ToDateTime(ObjXml.DataPagamento);//Para DataPagamento continuar Nullable.
                cGuia.DataPagamento = DataTemp.ToString("dd-MM-yyyy"); 

                if (ObjXml.DataPagamento != null)
                {
                    if (ObjXml.DataPagamento < ObjXml.DataEmissao)
                    {
                        regular = false;
                    }
                    else if (ObjXml.DataPagamento >= ObjXml.DataEmissao)
                    {
                        regular = true;
                    }

                    cGuia.DataPagamento = Convert.ToDateTime(ObjXml.DataPagamento).ToString("yyyy-MM-dd");
                }
                else
                {
                    cGuia.DataPagamento = string.Empty;
                    regular = true;
                }

                double u = Singleton<UfirBLL>.Instance.GetUfirExercicio(ObjXml.DataEmissao.Year); 
                cGuia.ValorPago =   Math.Round(u * ObjXml.ValorPago,2);
                if (regular)
                {
                    listaGuiaXml.Add(cGuia);
                }
                else
                {
                    listaGuiaXmlIrregular.Add(cGuia);
                }
            }

            ObjXmlQuitaGuiaRegular.Guia = listaGuiaXml;
            ObjXmlQuitaGuiaIrregular.Guia = listaGuiaXmlIrregular;
            
            List<IfIssDocXmlCDL> lista = new List<IfIssDocXmlCDL>();
            lista.Add(ObjXmlQuitaGuiaRegular);
            lista.Add(ObjXmlQuitaGuiaIrregular);
            return lista;
        }
    }
}

