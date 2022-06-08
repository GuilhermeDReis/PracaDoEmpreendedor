using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl
{
    public partial class UCBoletimDocumentos : System.Web.UI.UserControl
    {
        private PracaEmpreendedorAnaliseDocumento Pagina { get { return Page as PracaEmpreendedorAnaliseDocumento; } }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void odsDocumentos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idBoletim"] = Pagina.RetornarIdBoletim();
        }

        protected void gvDocumentos_CustomButtonCallback(object sender, DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID != "visualizar" && e.ButtonID != "parecer")
                return;

            if (e.ButtonID == "visualizar")
            {
                var idBcBoletimDocumento = Convert.ToInt32(gvDocumentos.GetRowValues(e.VisibleIndex, "Id"));

                var arquivoExisteNoBanco = Singleton<BcBoletimDocumentoBLL>.Instance.VerificaSeArquivoExisteNoBanco(idBcBoletimDocumento);

                if (!arquivoExisteNoBanco)
                {
                    Pagina.Master.MostrarAvisoCallback("Este arquivo não foi enviado, solicite novamente ao contribuinte!", gvDocumentos);
                    return;
                }

                VisualizarArquivo(idBcBoletimDocumento);
            }
            else if (e.ButtonID == "parecer")
            {

            }
        }

        private void VisualizarArquivo(int idDocumento)
        {
            var documento = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(idDocumento);
            if (!documento.IdUltimoUpload.HasValue)
            {
                Pagina.Master.MostrarAvisoCallback("Não foi enviado nenhum arquivo para este documento!", gvDocumentos);
                return;
            }

            var docUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(documento.IdUltimoUpload.Value);
            ASPxWebControl.RedirectOnCallback("~/Pages/PracaEmpreendedor/PracaEmpreendedorAnaliseDocumentoDownload.aspx?a=" + docUpload.IdArquivo);
        }

        protected void cpParecer_Callback(object sender, CallbackEventArgsBase e)
        {
            var index = Convert.ToInt32(e.Parameter);

            var documento = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(Convert.ToInt32(gvDocumentos.GetRowValues(index, "Id")));

            labelDocumento.Text = documento.Documento.Descricao;
            memoParecer.Text = "";
            ASPxRadioButtonList1.Value = null;

            Session["PracaEmpreendedorAnaliseDocumento_IdDocumentoParecer"] = documento.Id;
        }

        protected void cbGravarParecer_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<BcBoletimDocumentoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var id = Convert.ToInt32(Session["PracaEmpreendedorAnaliseDocumento_IdDocumentoParecer"]);

                var doc = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(id);

                var situacao = (EnumDeferidoBcBoletimDocumento)Convert.ToInt32(ASPxRadioButtonList1.Value);

                if (situacao == EnumDeferidoBcBoletimDocumento.Indeferido && string.IsNullOrEmpty(memoParecer.Text.Trim()))
                {
                    e.Result = "Obrigatório informar um parecer quando a situação for Indeferido!";
                    return;
                }

                doc.Deferido = situacao;

                Singleton<BcBoletimDocumentoBLL>.Instance.Update(doc);

                var docUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(doc.IdUltimoUpload.Value);
                docUpload.Parecer = memoParecer.Text;

                docUpload.Deferido = situacao == EnumDeferidoBcBoletimDocumento.Deferido ?
                    EnumDeferidoBcBoletimDocumentoUpload.Deferido :
                    EnumDeferidoBcBoletimDocumentoUpload.Indeferido;

                Singleton<BcBoletimDocumentoUploadBLL>.Instance.Update(docUpload);

                e.Result = "ok";

                trans.Commit();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                trans.Rollback();
                e.Result = "Ocorreu um erro ao gravar o parecer! Token: " + token.Token;
            }
        }

        protected void gvDocumentos_CustomButtonInitialize(object sender, DevExpress.Web.ASPxGridViewCustomButtonEventArgs e)
        {
            var situacao = (EnumDeferidoBcBoletimDocumento)gvDocumentos.GetRowValues(e.VisibleIndex, "Deferido");
            if (e.ButtonID == "parecer")
            {
                e.Visible = situacao ==
                    EnumDeferidoBcBoletimDocumento.AguardandoAnalise
                    ? DevExpress.Utils.DefaultBoolean.True
                    : DevExpress.Utils.DefaultBoolean.False;
            }
            if (e.ButtonID == "visualizar")
            {
                e.Visible = situacao != EnumDeferidoBcBoletimDocumento.AguardandoEnvio
                    ? DevExpress.Utils.DefaultBoolean.True
                    : DevExpress.Utils.DefaultBoolean.False;
            }
        }

        protected void gvDocumentos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            var idUltimoUpload = e.GetListSourceFieldValue(e.ListSourceRowIndex, "IdUltimoUpload");
            if (idUltimoUpload == null)
                return;

            var docUlt = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(Convert.ToInt32(idUltimoUpload));
            e.Value = docUlt.Observacao;
        }

        protected void gvDocumentos_HtmlRowPrepared(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex != -1)
            {
                var deferido = (EnumDeferidoBcBoletimDocumento)gvDocumentos.GetRowValues(e.VisibleIndex, "Deferido");

                if (deferido == EnumDeferidoBcBoletimDocumento.AguardandoAnalise)
                {
                    e.Row.BackColor = (Color)new WebColorConverter().ConvertFrom("#bbdefb");
                }
            }
        }
    }
}