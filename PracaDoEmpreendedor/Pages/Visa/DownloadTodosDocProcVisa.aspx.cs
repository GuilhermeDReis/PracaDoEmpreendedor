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
    public partial class DownloadTodosDocProcVisa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var idProc = Convert.ToInt32(Request["idProcessoVisa"]);
            var tipoMerge = (EnumTipoMerge)Convert.ToInt32(Request["fd"]);

            AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();

            var listaDocs = servico.RetornaTodosArquivosProcesso(idProc);

            List<MemoryStream> lista = new List<MemoryStream>();

            var mem = new MemoryStream();

            foreach (var item in listaDocs)
            {
                var memoryCache = new MemoryStream(item);
                lista.Add(memoryCache);
            }

            mem = ImpressoesVisa.MergePdfs(lista, tipoMerge);

            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Documentos.zip");
            Response.AddHeader("Content-Length", rel.Length + "");

            Response.ContentType = "application/" + (tipoMerge == EnumTipoMerge.pdf ? "pdf" : "zip");

            Response.BinaryWrite(rel);
            Response.End();
        }
    }
}