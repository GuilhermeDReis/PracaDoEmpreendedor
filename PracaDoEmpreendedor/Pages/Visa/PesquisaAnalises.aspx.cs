using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using PracaDoEmpreendedor;
using PracaDoEmpreendedor.AnaliseDocumentosVisa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace PracaDoEmpreendedor.Pages.Visa
{
    public partial class PesquisaAnalises : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("ANÁLISE DE DOCUMENTAÇÃO");

            try
            {
                AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();

                var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
                var tbProcesso = flFiltro.FindControl("tbProcesso") as ASPxTextBox;
                var rbEncerradas = flFiltro.FindControl("rbEncerradas") as ASPxRadioButton;
                var cbDataConcDe = flFiltro.FindControl("cbDataConcDe") as ASPxDateEdit;
                var cbDataConcAte = flFiltro.FindControl("cbDataConcAte") as ASPxDateEdit;


                var tkAtos = flFiltro.FindControl("tkAtos") as ASPxTokenBox;
                tkAtos.DataSource = servico.RetornaTodosAtos();
                tkAtos.DataBind();

                gvAnalises.DataSource =
                    servico.RetornaProcessosComAnalises(
                    tkAtos.Value.ToString(),
                    tbProcesso.Text,
                    rbEncerradas.Checked,
                    (DateTime?)cbDataConcDe.Value,
                    (DateTime?)cbDataConcAte.Value,
                    new DateTime(2015, 2, 18),
                    DateTime.Now);

                gvAnalises.DataBind();
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                Master.MostrarAvisoPostback("Ocorreu um erro ao tentar carregar a página. Erro:" + token);
                return;
            }
        }

        protected void cbpMenuLateral_Callback(object sender, CallbackEventArgsBase e)
        {

        }

        protected void gvAnalises_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {

        }

        protected void gvAnalises_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            if (e.VisibleIndex == -1)
                return;

            if (gvAnalises.GetRowValues(e.VisibleIndex, "SegundaAnalise").ToString().Equals("S"))
                e.Row.BackColor = System.Drawing.Color.FromArgb(250, 74, 74);

            if (gvAnalises.GetRowValues(e.VisibleIndex, "Destacar").ToString().Equals("S"))
                e.Row.BackColor = System.Drawing.Color.FromArgb(129, 193, 249);

            string analise = Singleton<ClassUCrypt>.Instance.Encrypt(gvAnalises.GetRowValues(e.VisibleIndex, "IdAnalise").ToString());

            if (String.IsNullOrEmpty(analise))
                return;

            string processoId = Singleton<ClassUCrypt>.Instance.Encrypt(gvAnalises.GetRowValues(e.VisibleIndex, "IdProcesso").ToString());

            string idTipoProc = Singleton<ClassUCrypt>.Instance.Encrypt(gvAnalises.GetRowValues(e.VisibleIndex, "IdTipoProcesso").ToString());

            var btnVisualizar = gvAnalises.FindRowCellTemplateControl(e.VisibleIndex, gvAnalises.Columns["Ação"] as GridViewDataColumn, "bntVisualizar") as ASPxButton;

            btnVisualizar.ClientSideEvents.Click = @"function(s, e) { window.open('AnaliseDetalhes.aspx?idProcVisa=" + processoId + "&idTipoProcessoVisa=" + idTipoProc + "&idAnaliseVisa=" + analise + "');}";

        }

        protected void pnGrid_Callback(object sender, CallbackEventArgsBase e)
        {

        }
    }
}