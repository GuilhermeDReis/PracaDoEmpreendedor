using PracaDoEmpreendedor.AnaliseDocumentosVisa;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.Visa
{
    public partial class DownloadArquivoVisa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
            var idArquivoVisa = Convert.ToInt32(Request["idArquivoVisa"]);
            byte[] arquivo = servico.RetornaArquivo(idArquivoVisa);
            if (arquivo == null)
            {
                Response.Clear();
                Response.Write("<html><body><script>alert('Arquivo inexistente'); history.go(-1);</script></body></html>");
                Response.Flush();
                Response.End();
            }
            byte[] rel = arquivo;
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=documento.pdf");
            Response.AddHeader("Content-Length", rel.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}