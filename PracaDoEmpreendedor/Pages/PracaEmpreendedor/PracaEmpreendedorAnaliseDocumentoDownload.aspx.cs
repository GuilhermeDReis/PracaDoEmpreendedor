using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedorAnaliseDocumentoDownload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(Convert.ToInt32(Request.Params["a"]));

            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + arquivo.Descricao.Replace(" ", "_"));
            Response.AddHeader("Content-Length", arquivo.Arquivo.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(arquivo.Arquivo);
            Response.End();
        }
    }
}