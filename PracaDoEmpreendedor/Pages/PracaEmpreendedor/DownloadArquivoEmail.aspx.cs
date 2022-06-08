using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class DownloadArquivoEmail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var tpEmpresa = Convert.ToBoolean(Request.Params["tpEmpresa"]);
            var tpAtividade = Request.Params["tpAtividade"];
            string[] indices;

            if (tpAtividade.Contains(','))
                indices = tpAtividade.Split(',');
            else
                indices = new string[] { tpAtividade };

            var listEmails = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaListaDeEmailsDosContribuintes(tpEmpresa, indices);

            var emails = String.Join(" \r\n", listEmails);

            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=emails_contribuintes.txt");
            Response.ContentType = "application/txt";
            Response.Write(emails);
            Response.End();

        }
    }
}