using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages
{
    public partial class DownloadXlsxEmailsContribuintes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var stream = Session["FEESC_ARQUIVO_EXPORTADO_XLSX_ENVIO_EMAIL_EMPRESARIAL"] as MemoryStream;

            Session["FEESC_ARQUIVO_EXPORTADO_XLSX_ENVIO_EMAIL_EMPRESARIAL"] = null;

            byte[] rel = stream.ToArray();
            stream.Flush();
            stream.Close();

            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Emails_dos_contribuintes");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/vnd.ms-excel";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}