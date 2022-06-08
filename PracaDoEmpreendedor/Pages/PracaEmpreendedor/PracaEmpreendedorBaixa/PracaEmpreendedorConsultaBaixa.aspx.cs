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
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa
{
    public partial class PracaEmpreendedorConsultaBaixa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var parToken = Request.Params["tkn"];
            var parExcaption = Request.Params["msgexc"];
            var parMsg = Request.Params["msg"];

            if (!string.IsNullOrEmpty(parMsg))
            {
                
            }

            Master.SetTituloFuncao("CONSULTA DE BOLETINS DE BAIXA");

            var cnpj = Regex.Replace(tbxCnpj.Text, @"\D", "");
            fSqlAnaliseBaixa.SelectCommand =
                Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornaSqlAnaliseDocBaixa(null, tbxProcesso.Text
                , rblFiltroNovosCmgConcl.Value.ToString()
                , Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id
                , cnpj
                , spinCmc.Text);

            cbxUsuario.DataSource = Singleton<SisGrupoUsuarioBLL>.Instance.SelectByKey(74).Usuarios;
            cbxUsuario.DataBind();
        }

        protected void gridBoletinsBaixa_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gridBoletinsBaixa.DataBind();
        }

        protected void gridBoletinsBaixa_CustomColumnDisplayText(object sender, DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName.Equals("BOLETIM_INFORMACAO_CNPJ"))
            {
                e.DisplayText = Convert.ToUInt64(e.Value).ToString(@"00\.000\.000\/0000\-00");
            }

            if (e.Column.FieldName.Equals("BOLETIM_INFORMACAO_STATUS"))
            {
                var processo = gridBoletinsBaixa.GetRowValues(e.VisibleRowIndex, "PROCESSO_ID");
                var status = gridBoletinsBaixa.GetRowValues(e.VisibleRowIndex, "BOLETIM_INFORMACAO_STATUS");

                var lancamentosEmAberto = Singleton<LancamentoBLL>.Instance.VerificaSeTemLancamentoEmAbertoPorIdProcesso(Convert.ToInt32(processo));

                if (lancamentosEmAberto && status.ToString().Equals("2"))
                {
                    e.DisplayText = "Aguardando Pagamento";
                }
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

        protected void gridBoletinsBaixa_CustomButtonInitialize(object sender, DevExpress.Web.ASPxGridViewCustomButtonEventArgs e)
        {
            var statusBoletim = Convert.ToInt32(gridBoletinsBaixa.GetRowValues(e.VisibleIndex, "BOLETIM_INFORMACAO_STATUS"));

            if (e.ButtonID.Equals("cancelar"))
            {
                if (statusBoletim == 4 || statusBoletim == 5)
                    e.Visible = DevExpress.Utils.DefaultBoolean.False;
            }
            else if (e.ButtonID.Equals("analisar_baixa"))
            {
                if (statusBoletim == 4 || statusBoletim == 5)
                    e.Text = "Visualizar BICIM";

                if (statusBoletim == 8)

                    e.Text = "Download da Certidão";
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
                if (statusBoletim == 5)
                    e.Visible = DevExpress.Utils.DefaultBoolean.False;
        }

        protected void gridBoletinsBaixa_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("RESPONSAVEL_NOME"))
            {
                var idResponsavelAnalise = e.GetListSourceFieldValue(e.ListSourceRowIndex, "BOLETIM_INFORMACAO_ID_RESP_ANL");

                if (idResponsavelAnalise != null && !idResponsavelAnalise.ToString().Equals(""))
                {
                    var usuario = Singleton<SisUsuarioBLL>.Instance.SelectByKey(Convert.ToInt32(idResponsavelAnalise));
                    if (usuario != null)
                        e.Value = usuario.Nome;
                }
            }
        }

        protected void callbackAssumirAnaliseDocumentacao_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            e.Result = AssumirAnaliseDeDocumentacao(Convert.ToInt32(e.Parameter));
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

        protected void callbackVisualizarMotivoCancBicim_Callback(object sender, CallbackEventArgsBase e)
        {
            var idBoletim = Convert.ToInt32(gridBoletinsBaixa.GetRowValues(Convert.ToInt32(e.Parameter), "BOLETIM_INFORMACAO_ID"));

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

        protected void gridBoletinsBaixa_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            if (gridBoletinsBaixa.VisibleRowCount < 0 || e.VisibleIndex < 0)
                return;

            var status = (EnumBcBoletimStatus)Convert.ToInt32(gridBoletinsBaixa.GetRowValues(e.VisibleIndex, "BOLETIM_INFORMACAO_STATUS"));

            switch (status)
            {
                case EnumBcBoletimStatus.Cancelado:
                    {
                        e.Row.BackColor = (Color)new WebColorConverter().ConvertFrom("#FFEFD5");
                        e.Row.ForeColor = Color.Black;
                        break;
                    }
                case EnumBcBoletimStatus.EmpreendimentoBaixado:
                    {
                        e.Row.BackColor = (Color)new WebColorConverter().ConvertFrom("#D3D3D3");
                        e.Row.ForeColor = Color.Black;
                        break;
                    }
                case EnumBcBoletimStatus.AguardandoParecerDA:
                    {
                        e.Row.BackColor = (Color)new WebColorConverter().ConvertFrom("#FFDEAD");
                        break;
                    }
                case EnumBcBoletimStatus.AguardandoParecerEF:
                    {
                        e.Row.BackColor = (Color)new WebColorConverter().ConvertFrom("#D8BFD8");
                        break;
                    }
                case EnumBcBoletimStatus.AguardandoEnvioDocumentos:
                    {
                        e.Row.BackColor = (Color)new WebColorConverter().ConvertFrom("#87CEEB");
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

                        var processo = gridBoletinsBaixa.GetRowValues(e.VisibleIndex, "PROCESSO_ID");

                        var lancamentosEmAberto = Singleton<LancamentoBLL>.Instance.VerificaSeTemLancamentoEmAbertoPorIdProcesso(Convert.ToInt32(processo));

                        if (lancamentosEmAberto)
                        {
                            e.Row.BackColor = Color.Tomato;
                        }

                        break;
                    }
            }





        }

        protected void gridBoletinsBaixa_HtmlRowPrepared1(object sender, ASPxGridViewTableRowEventArgs e)
        {

        }
    }
}