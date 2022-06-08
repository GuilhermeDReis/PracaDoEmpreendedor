using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Framework;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class DownloadRelatorioConsulta : System.Web.UI.Page
    {
        public ConsultaCDL Consulta { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            var servicoConsulta = new WSServicoRelatorioConsulta.ServicoRelatorioConsulta();

            var msg = servicoConsulta.ValidaDataCorteLeiGrauDeImpacto(Request.Params["numConsulta"]);
            //chamado-1975 - Verifica Data de Cort grau de impacto
            if (!string.IsNullOrEmpty(msg))
            {
                DevExpressMessage.ShowMessage(msg);
                return;
            }

            var relatorio = servicoConsulta.EmitirRelatorioPorNumeroDaConsulta(Request.Params["numConsulta"]);

            Response.Clear();
            Response.AddHeader("Content-Disposition", "inline; filename=Relatório_consulta.pdf");
            Response.AddHeader("Content-Length", relatorio.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(relatorio);
            Response.Flush();
            Response.End();
        }
    }
}