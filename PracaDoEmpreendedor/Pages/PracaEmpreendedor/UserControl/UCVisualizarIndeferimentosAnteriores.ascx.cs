using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl
{
    public partial class UCVisualizarIndeferimentosAnteriores : System.Web.UI.UserControl
    {
        private PracaEmpreendedorAnaliseDocumento Pagina { get { return Page as PracaEmpreendedorAnaliseDocumento; } }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void callbackVisualizarIndeferimentosAnteriores_Callback(object sender, CallbackEventArgsBase e)
        {
            var idBoletim = !String.IsNullOrEmpty(e.Parameter) ? Convert.ToInt32(e.Parameter) : Pagina.RetornarIdBoletim();

            gridIndeferimentosAnteriores.DataSource = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornaIndeferimentosPorIdBoletimInformacao(idBoletim);
            gridIndeferimentosAnteriores.DataBind();
        }
    }
}