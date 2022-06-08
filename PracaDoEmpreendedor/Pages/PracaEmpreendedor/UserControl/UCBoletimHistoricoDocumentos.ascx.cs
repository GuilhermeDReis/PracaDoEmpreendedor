using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl
{
    public partial class UCBoletimHistoricoDocumentos : System.Web.UI.UserControl
    {
        private PracaEmpreendedorAnaliseDocumento Pagina { get { return Page as PracaEmpreendedorAnaliseDocumento; } }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gridHistoricoDoumentos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            var idBoletim = Convert.ToInt32(e.Parameters);
            gridHistoricoDoumentos.DataSource = Singleton<BcBoletimDocumentoUploadBLL>.Instance.RetornaHistoricoDeDocumentosPorIdBoletim(idBoletim);
            gridHistoricoDoumentos.DataBind();
        }

        protected void gridHistoricoDoumentos_CustomButtonInitialize(object sender, DevExpress.Web.ASPxGridViewCustomButtonEventArgs e)
        {
            var situacao = (EnumDeferidoBcBoletimDocumento)gridHistoricoDoumentos.GetRowValues(e.VisibleIndex, "Deferido");
            if (e.ButtonID == "visualizar")
            {
                e.Visible = situacao != EnumDeferidoBcBoletimDocumento.AguardandoEnvio
                    ? DevExpress.Utils.DefaultBoolean.True
                    : DevExpress.Utils.DefaultBoolean.False;
            }
        }

        protected void gridHistoricoDoumentos_CustomButtonCallback(object sender, DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID == "visualizar")
                VisualizarArquivo(Convert.ToInt32(gridHistoricoDoumentos.GetRowValues(e.VisibleIndex, "IdArquivo")));
        }

        private void VisualizarArquivo(int idArquivo)
        {
            if (idArquivo == 0)
                Pagina.Master.MostrarAvisoCallback("Não foi enviado nenhum arquivo para este documento!", gridHistoricoDoumentos);

            ASPxWebControl.RedirectOnCallback("~/Pages/PracaEmpreendedor/PracaEmpreendedorAnaliseDocumentoDownload.aspx?a=" + idArquivo);
        }
    }
}