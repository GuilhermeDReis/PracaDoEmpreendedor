using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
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

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedorConsulta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("CONSULTA DE BOLETINS");

            if (!IsPostBack && !IsCallback)
                rblFiltroNovosCmgConcl.SelectedIndex = 0;

            var usuarioLogado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            if (!Singleton<SisGrupoUsuarioBLL>.Instance.VerificaUsuarioNoGrupo(usuarioLogado, 75) && rblFiltroNovosCmgConcl.Items.Count > 2)
            {
                rblFiltroNovosCmgConcl.Items.Remove(rblFiltroNovosCmgConcl.Items[2]);
                rblFiltroNovosCmgConcl.Width = Unit.Pixel(300);

                gvBoletins.Columns[12].Visible = false;
            }

            cbxUsuario.DataSource = Singleton<SisGrupoUsuarioBLL>.Instance.SelectByKey(74).Usuarios;
            cbxUsuario.DataBind();

            if ((Request.Params["__CALLBACKPARAM"] != null && (Request.Params["__CALLBACKPARAM"].Contains("ATUALIZAR_GRID") || Request.Params["__CALLBACKPARAM"].Contains("SORT") || Request.Params["__CALLBACKPARAM"].Contains("PAGERONCLICK")))
                || (!IsPostBack && !IsCallback))
            {
                fsqlBoletins.SelectCommand = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornaSqlAnaliseDocPorFiltro(
                    rblFiltroNovosCmgConcl.Value.ToString(),
                    usuarioLogado.Id,
                    tbxCfpCnpj.Text,
                    tbxNumConsulta.Text,
                    spinCmc.Text,
                    tbxProtocoloLegalizacao.Text,
                    tbxProtocoloViabilidade.Text);

                gvBoletins.DataBind();
            }
        }

        protected void gvBoletins_CustomButtonCallback(object sender, DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID == "analisarBICIM")
            {
                var idBoletimInf = Convert.ToInt32(gvBoletins.GetRowValues(e.VisibleIndex, "BC_INF_ID"));
                var idAnalise = Convert.ToInt32(gvBoletins.GetRowValues(e.VisibleIndex, "ID"));

                if (gvBoletins.GetRowValues(e.VisibleIndex, "BC_INF_ID_RESP_ANALISE") == null)
                    AssumirAnaliseDeDocumentacao(idBoletimInf);

                ASPxWebControl.RedirectOnCallback("PracaEmpreendedorAnaliseDocumento.aspx?b=" + idBoletimInf + "&ad=" + idAnalise);
            }
        }

        protected void callbackAssumirAnaliseDocumentacao_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Parameter))
                e.Result = AssumirAnaliseDeDocumentacao(Convert.ToInt32(e.Parameter));
            else
                e.Result = "Ocorreu um erro ao tentar assumir a análise de documentação.";
        }

        private string AssumirAnaliseDeDocumentacao(int idBoletimInformacao)
        {
            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var boletimInformacao = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletimInformacao);
                boletimInformacao.IdResponsavelAnalise = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id;
                Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletimInformacao);
                trans.Commit();
                return "Você assumiu a análise de documentacão.";
            }
            catch (Exception ex)
            {
                trans.Rollback();

                var token = Global.Log(ex);

                return "Ocorreu um erro ao tentar assumir a análise de documentação. Token: " + token.Token;
            }
        }

        protected void gvBoletins_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("RESPONSAVEL"))
            {
                int idResponsavelAnalise = 0;

                var idFieldResponsavelAnalise = e.GetListSourceFieldValue(e.ListSourceRowIndex, "BC_INF_ID_RESP_ANALISE");

                if (idFieldResponsavelAnalise != null && int.TryParse(idFieldResponsavelAnalise.ToString(), out idResponsavelAnalise))
                {
                    var usuario = Singleton<SisUsuarioBLL>.Instance.SelectByKey(Convert.ToInt32(idResponsavelAnalise));
                    if (usuario != null)
                        e.Value = usuario.Nome;
                }
            }
            else if (e.Column.FieldName.Equals("BC_INF_CNPJ_FORMATADO_CUSTOM_UNBOUND"))
            {
                var cnpj = e.GetListSourceFieldValue(e.ListSourceRowIndex, "BC_INF_CNPJ");
                e.Value = Convert.ToUInt64(cnpj).ToString(@"00\.000\.000\/0000\-00");
            }
        }

        protected void callbackEnviarParaUsuario_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var idBoletim = Convert.ToInt32(e.Parameter);
            var idUsuario = Convert.ToInt32(cbxUsuario.Value);

            var boletimInf = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

            boletimInf.IdResponsavelAnalise = idUsuario;

            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletimInf);
                trans.Commit();

                var cnpj = Convert.ToUInt64(boletimInf.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");

                e.Result = "Boletim de informações para " + boletimInf.RazaoSocial + " (" + cnpj + ") foi enviado para " + cbxUsuario.Text;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                e.Result = "erro|" + token.Token;
            }
        }

        protected void gvBoletins_HtmlRowPrepared(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (gvBoletins.VisibleRowCount < 0 || e.VisibleIndex < 0)
                return;

            var status = (EnumBcBoletimStatus)Convert.ToInt32(gvBoletins.GetRowValues(e.VisibleIndex, "BC_INF_STATUS"));

            switch (status)
            {
                case EnumBcBoletimStatus.AguardandoEnvioDocumentos:
                    {
                        e.Row.BackColor = (Color)new WebColorConverter().ConvertFrom("#b3e5fc");
                        break;
                    }
                case EnumBcBoletimStatus.AguardandoRetificacaoDocumentos:
                    {
                        e.Row.BackColor = (Color)new WebColorConverter().ConvertFrom("#fff59d");
                        break;
                    }
                case EnumBcBoletimStatus.AguardandoAnaliseDocumentos:
                    {
                        e.Row.BackColor = Color.LightGreen;
                        break;
                    }
            }
        }

        protected void callbackCancelarBicim_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var idBoletim = Convert.ToInt32(e.Parameter);

            var trans = Singleton<BcBoletimCanceladoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

                var boletimCancelado = new BcBoletimCanceladoCDL();

                boletimCancelado.BoletimInformacao = boletim;
                boletimCancelado.DataCancelamento = DateTime.Now;
                boletimCancelado.MotivoCancelamento = memoMotivoCancelamento.Text;
                boletimCancelado.IdUsuarioCancSiatuWeb = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id;

                Singleton<BcBoletimCanceladoBLL>.Instance.Insert(boletimCancelado);

                boletim.Status = EnumBcBoletimStatus.Cancelado;

                Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);

                trans.Commit();

                e.Result = "BICIM para " + boletim.RazaoSocial + " foi cancelado com sucesso.";
            }
            catch (Exception ex)
            {
                var tk = Global.Log(ex);
                trans.Rollback();
                e.Result = "Ocorreu um erro ao tentar cancelar o BICIM. Token: " + tk.Token;
            }
        }

        protected void gvBoletins_CustomButtonInitialize(object sender, DevExpress.Web.ASPxGridViewCustomButtonEventArgs e)
        {
            var statusBoletim = Convert.ToInt32(gvBoletins.GetRowValues(e.VisibleIndex, "BC_INF_STATUS"));
            var idBoletimInformacao = Convert.ToInt32(gvBoletins.GetRowValues(e.VisibleIndex, "BC_INF_ID"));

            if (e.ButtonID.Equals("cancelar"))
            {
                if (statusBoletim == 4 || statusBoletim == 5)
                    e.Visible = DevExpress.Utils.DefaultBoolean.False;
            }
            else if (e.ButtonID.Equals("deletar"))
            {
                if (statusBoletim == 4 || statusBoletim == 5)
                    e.Visible = DevExpress.Utils.DefaultBoolean.False;
            }
            else if (e.ButtonID.Equals("analisarBICIM"))
            {
                if (statusBoletim == 4 || statusBoletim == 5)
                    e.Text = "Visualizar BICIM";
            }
            else if (e.ButtonID.Equals("enviar_para_usuario"))
            {
                if (statusBoletim == 5)
                    e.Visible = DevExpress.Utils.DefaultBoolean.False;
            }
            else if (e.ButtonID.Equals("visualizar_motivo_cancelamento"))
            {
                if (statusBoletim == 5)
                    e.Visible = DevExpress.Utils.DefaultBoolean.Default;
                else
                    e.Visible = DevExpress.Utils.DefaultBoolean.False;
            }
            else if (e.ButtonID.Equals("assumir"))
            {
                if (statusBoletim == 5)
                    e.Visible = DevExpress.Utils.DefaultBoolean.False;
            }
            else if (e.ButtonID.Equals("visualizar_indeferimentos"))
            {
                e.Visible = Singleton<BcAnaliseDocumentacaoBLL>.Instance.VerificaSeExistemIndeferimentosPorIdBoletimInformacao(idBoletimInformacao) ?
                    DevExpress.Utils.DefaultBoolean.True :
                    DevExpress.Utils.DefaultBoolean.False;
            }
        }

        protected void callbackVisualizarMotivoCancBicim_Callback(object sender, CallbackEventArgsBase e)
        {
            var idBoletim = Convert.ToInt32(gvBoletins.GetRowValues(Convert.ToInt32(e.Parameter), "BC_INF_ID"));

            var boletimCancelado = Singleton<BcBoletimCanceladoBLL>.Instance.RetornaBoletimCanceladoPorIdBoletim(idBoletim);

            if (boletimCancelado != null)
            {
                if (boletimCancelado.IdUsuarioCancSiatuWeb.HasValue)
                    lblUsuarioCancelamento.Text = Singleton<SisUsuarioBLL>.Instance.SelectByKey(boletimCancelado.IdUsuarioCancSiatuWeb.Value).Nome;
                else if (boletimCancelado.IdPessoaCancPortal.HasValue)
                    lblUsuarioCancelamento.Text = Singleton<PessoaBLL>.Instance.SelectByKey(boletimCancelado.IdPessoaCancPortal.Value).Nome;

                lblDataCancelamento.Text = boletimCancelado.DataCancelamento.ToString(@"dd/MM/yyyy HH:mm");

                if (!String.IsNullOrEmpty(boletimCancelado.MotivoCancelamento))
                    lblMotivoCancelamento.Text = boletimCancelado.MotivoCancelamento;
                else
                    lblMotivoCancelamento.Text = "Não foi descrito nenhum motivo para o cancelamento deste BICIM.";
            }

        }

        protected void callbackDeletarBicim_Callback(object source, CallbackEventArgs e)
        {
            var idBoletim = Convert.ToInt32(e.Parameter);

            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

                boletim.Deletado = true;

                Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);

                trans.Commit();

                e.Result = "ok;Boletim deletado com sucesso.";
            }
            catch (Exception ex)
            {
                trans.Rollback();

                var tk = Global.Log(ex);

                e.Result = "erro;Erro ao tentar deletar boletim. Código: " + tk.Token;
            }
        }
    }
}