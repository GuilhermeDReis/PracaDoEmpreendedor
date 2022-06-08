using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa
{
    public partial class UCDocumentos : System.Web.UI.UserControl
    {
        private int _idBoletim;
        private int _idAnalise;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        public void CarregarInformacoes(int idBoletim, int idAnalise)
        {
            _idBoletim = idBoletim;
            _idAnalise = idAnalise;
            UCUpload.DefineIdBoletim(_idBoletim);
        }
        /// <summary>
        /// Metodo acessado de fora (por PracaEmpreendedorAnaliseBaixa), dependendo do status do processo, pode alterar a visibilidade de alguns controles.
        /// </summary>
        /// <param name="status"></param>
        public void DefineControlesVisiveisPorStatus(EnumBcBoletimStatus status)
        {
            DefineVisibilidadeControle(btDeferirDocumentoFisico, false);

            switch (status)
            {
                case EnumBcBoletimStatus.AguardandoEnvioDocumentos:
                    break;
                case EnumBcBoletimStatus.AguardandoAnaliseDocumentos:
                    break;
                case EnumBcBoletimStatus.AguardandoRetificacaoDocumentos:

                    DefineVisibilidadeControle(btDeferirDocumentoFisico, true);
                    break;
                case EnumBcBoletimStatus.EmpreendimentoInscrito:
                    break;
                case EnumBcBoletimStatus.Cancelado:
                    break;
                case EnumBcBoletimStatus.SalvoComoRascunho:
                    break;
                case EnumBcBoletimStatus.AguardandoAnalise:
                    break;
                case EnumBcBoletimStatus.EmpreendimentoBaixado:
                    break;
                case EnumBcBoletimStatus.AguardandoParecerDA:
                    break;
                case EnumBcBoletimStatus.AguardandoParecerEF:
                    break;
                default:
                    break;
            }
        }

        private void DefineVisibilidadeControle(Control controle, bool statusVisible)
        {
            controle.Visible = statusVisible;
        }

        protected void odsDocumentos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idBoletim"] = _idBoletim;
        }

        protected void gvDocumentos_CustomButtonCallback(object sender, DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID != "visualizar" && e.ButtonID != "parecer")
                return;

            if (e.ButtonID == "visualizar")
            {
                VisualizarArquivo(Convert.ToInt32(gvDocumentos.GetRowValues(e.VisibleIndex, "Id")));
            }
            else if (e.ButtonID == "parecer")
            {

            }

            if (e.ButtonID == "pareceres")
            {
                VisualizarArquivo(Convert.ToInt32(gvDocumentos.GetRowValues(e.VisibleIndex, "Id")));
            }
        }

        private void VisualizarArquivo(int idDocumento)
        {
            //var documento = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(idDocumento);
            var docUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(idDocumento);
            if (docUpload == null)
            {
                (Page as PracaEmpreendedorAnaliseBaixa).Master.MostrarAvisoCallback("Não foi enviado nenhum arquivo para este documento!", gvDocumentos);
                return;
            }

            //verificar se conteudo do arquivo esta vindo nulo
            var arquivo = Singleton<ArquivoBLL>.Instance.SelectByKey(docUpload.IdArquivo);
            if (arquivo.Arquivo == null)
            {
                (Page as PracaEmpreendedorAnaliseBaixa).Master.MostrarAvisoCallback("Houve algum erro no Upload deste documento, favor solicitar novo envio. Se o erro persistir favor contactar a manutenção do sistema!!", gvDocumentos);
                return;
            }

            ASPxWebControl.RedirectOnCallback("~/Pages/PracaEmpreendedor/PracaEmpreendedorAnaliseDocumentoDownload.aspx?a=" + docUpload.IdArquivo);
        }

        protected void cpParecer_Callback(object sender, CallbackEventArgsBase e)
        {
            var index = Convert.ToInt32(e.Parameter);

            var docUp = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(Convert.ToInt32(gvDocumentos.GetRowValues(index, "Id")));
            var documento = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(docUp.BoletimDocumento.Id);


            //var documento = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(Convert.ToInt32(gvDocumentos.GetRowValues(index, "Id")));
            //var documento = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(docUp.BoletimDocumento.Id);

            labelDocumento.Text = documento.Documento.Descricao;
            memoParecer.Text = "";
            ASPxRadioButtonList1.Value = null;

            Session["PracaEmpreendedorAnaliseDocumento_IdDocumentoParecer"] = documento.Id;
            Session["PracaEmpreendedorAnaliseDocumento_IdDocumentoUpload"] = docUp.Id;
        }

        protected void cbGravarParecer_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<BcBoletimDocumentoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                // com a nova alteração este id é o do documentoUpload
                var id = Convert.ToInt32(Session["PracaEmpreendedorAnaliseDocumento_IdDocumentoParecer"]);

                var documentoUploadId = Convert.ToInt32(Session["PracaEmpreendedorAnaliseDocumento_IdDocumentoUpload"]);

                var docUp = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(documentoUploadId);

                var doc = Singleton<BcBoletimDocumentoBLL>.Instance.SelectByKey(id);

                var situacao = (EnumDeferidoBcBoletimDocumento)Convert.ToInt32(ASPxRadioButtonList1.Value);

                if (situacao == EnumDeferidoBcBoletimDocumento.Indeferido && string.IsNullOrEmpty(memoParecer.Text.Trim()))
                {
                    e.Result = "Obrigatório informar um parecer quando a situação for Indeferido!";
                    return;
                }

                doc.Deferido = situacao;

                Singleton<BcBoletimDocumentoBLL>.Instance.Update(doc);

                //var docUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.SelectByKey(doc.IdUltimoUpload.Value);
                docUp.Parecer = memoParecer.Text;
                docUp.Deferido = (EnumDeferidoBcBoletimDocumentoUpload)situacao;

                Singleton<BcBoletimDocumentoUploadBLL>.Instance.Update(docUp);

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
            //var situacao = (EnumDeferidoBcBoletimDocumentoUpload)gvDocumentos.GetRowValues(e.VisibleIndex, "Deferido");
            if (e.ButtonID == "parecer")
            {
                //e.Visible = situacao ==
                //    EnumDeferidoBcBoletimDocumentoUpload.AguardandoAnalise
                //    ? DevExpress.Utils.DefaultBoolean.True
                //    : DevExpress.Utils.DefaultBoolean.False;
                e.Visible = DevExpress.Utils.DefaultBoolean.False;
            }
            //if (e.ButtonID == "visualizar")
            //{
            //    e.Visible = situacao != EnumDeferidoBcBoletimDocumentoUpload.AguardandoEnvio
            //        ? DevExpress.Utils.DefaultBoolean.True
            //        : DevExpress.Utils.DefaultBoolean.False;
            //}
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

        protected void cpExibePareceres_Callback(object sender, CallbackEventArgsBase e)
        {
            var lista = Singleton<BcBoletimAnaliseParecerBLL>.Instance.RetornaPareceresPorAnalise(_idAnalise, 1); // tipo parecer 1 = analise documentação

            var table = new HtmlGenericControl("table");
            table.Style.Add("width", "100%");
            //table.Style.Add("background-color", "#d0f5f5");
            HtmlGenericControl tr = null;
            HtmlGenericControl td = null;
            HtmlGenericControl br = null;

            var idsAspxMemo = string.Empty;
            var idsAspxCombo = string.Empty;
            var nomedoarquivo = string.Empty;

            //foreach (var item in lista)
            //{
             for (int i = 0; i < lista.Count; i++)
			{
			 
                tr = new HtmlGenericControl("tr");
                td = new HtmlGenericControl("td");
                br = new HtmlGenericControl("br");

                td.Style.Add("width", "350");
               // td.Style.Add("background-color", "#f0f5f5");


                var labelDocumento = new ASPxLabel();
                labelDocumento.ID = "label_docs_env_analise_" + i;
                labelDocumento.Text = lista[i].Parecer;
                labelDocumento.Font.Bold = true;
                labelDocumento.Theme = "MetropolisBlue";
                labelDocumento.Width = Unit.Pixel(350);
                labelDocumento.Wrap = DevExpress.Utils.DefaultBoolean.True;

                var labelDataParecer = new ASPxLabel();
                labelDataParecer.ID = "label_dataParecer_" + i;
                labelDataParecer.Text = string.Format("DATA DO PARECER: {0}", lista[i].DataParecer.ToShortDateString()); 
                labelDataParecer.Font.Bold = true;
                labelDataParecer.Theme = "MetropolisBlue";
                // labelDataParecer.Width = Unit.Pixel(350);
                labelDataParecer.Wrap = DevExpress.Utils.DefaultBoolean.True;

                td.Controls.Add(labelDocumento);
                td.Controls.Add(labelDataParecer);
                //td.Controls.Add(br);
                tr.Controls.Add(td);

                td = new HtmlGenericControl("td");
                              
                tr.Controls.Add(td);

                //td.Controls.Add(cbTipoDocumento);


                table.Controls.Add(tr);

                if (i < lista.Count - 1)
                {
                    tr = new HtmlGenericControl("tr");
                    td = new HtmlGenericControl("td");
                    td.Attributes.Add("colspan", "2");
                    td.Style.Add("padding-top", "5px");
                    var hr = new HtmlGenericControl("hr");
                    td.Controls.Add(hr);
                    tr.Controls.Add(td);
                    table.Controls.Add(tr);
                }
            }

            cpExibePareceres.Controls.Add(table);
        }
    }
}