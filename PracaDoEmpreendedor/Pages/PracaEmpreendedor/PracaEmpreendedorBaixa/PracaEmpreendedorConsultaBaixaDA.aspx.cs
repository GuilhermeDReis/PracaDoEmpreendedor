using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using NHibernate;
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
    public partial class PracaEmpreendedorConsultaBaixaDA : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("CONSULTA DE BOLETINS DE BAIXA - Dívida Ativa");

            var cnpj = Regex.Replace(tbxCnpj.Text, @"\D", "");
            fSqlAnaliseBaixaDA.SelectCommand =
                Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornaSqlAnaliseDocBaixa((int)EnumBcBoletimStatus.AguardandoParecerDA, null
                , rblFiltroNovosCmgConcl.Value.ToString()
                , Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id
                , cnpj
                , spinCmc.Text);

            //cbxUsuario.DataSource = Singleton<SisGrupoUsuarioBLL>.Instance.SelectByKey(74).Usuarios;
            //cbxUsuario.DataBind();
            LimparCamposParecer();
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
        }

        //protected void callbackEnviarParaUsuario_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        //{
        //    var idBoletim = Convert.ToInt32(e.Parameter);
        //    var idUsuario = Convert.ToInt32(cbxUsuario.Value);

        //    var boletimInf = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

        //    boletimInf.IdResponsavelAnalise = idUsuario;

        //    var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

        //    try
        //    {
        //        Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletimInf);
        //        trans.Commit();

        //        var cnpj = Convert.ToUInt64(boletimInf.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");

        //        e.Result = "Boletim de informações para " + boletimInf.RazaoSocial + " (" + cnpj + ") foi enviado para " + cbxUsuario.Text;
        //    }
        //    catch (Exception ex)
        //    {
        //        trans.Rollback();
        //        var token = Global.Log(ex);
        //        e.Result = "erro|" + token.Token;
        //    }
        //}

        protected void gridBoletinsBaixa_CustomButtonInitialize(object sender, DevExpress.Web.ASPxGridViewCustomButtonEventArgs e)
        {
            var statusBoletim = Convert.ToInt32(gridBoletinsBaixa.GetRowValues(e.VisibleIndex, "BOLETIM_INFORMACAO_STATUS"));

            if (e.ButtonID.Equals("cancelar"))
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

            if (e.Column.FieldName.Equals("PARECER_TEXTO"))
            {

                var idAnalise = Convert.ToInt32(gridBoletinsBaixa.GetRowValues(e.ListSourceRowIndex, "ID"));

                var analise = Singleton<BcBoletimAnaliseParecerBLL>.Instance.RetornaUltimoParecerPorIdAnalise(idAnalise, (int)EnumBcBoletimTipoParecer.ParecerDividaAtiva);


                if (analise != null)
                {
                    //if (usuario != null)
                    e.Value = analise.Parecer;
                }
            }
        }

        //protected void callbackAssumirAnaliseDocumentacao_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        //{
        //    e.Result = AssumirAnaliseDeDocumentacao(Convert.ToInt32(e.Parameter));
        //}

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

        public void LimparCamposParecer()
        {
            memoParecer.Text = string.Empty;
        }

        protected void CallbackGravarParecer_Callback(object source, CallbackEventArgs e)
        {
            var trans = Singleton<BcBoletimAnaliseParecerBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                string[] ids = e.Parameter.Split('|');

                var textoParecer = ids[0];
                var idAnalise = Convert.ToInt32(ids[1]);

                GravaParecer(idAnalise, textoParecer, trans);

                //var bicim = Singleton<BcBoletimInformacaoBLL>.Instance.RetornaBoletimPorAnaliseDocumentacao(idAnalise);
                //bicim.DataEncerramento = DateTime.Now;
                //UpdateStatusBicim(bicim, EnumBcBoletimStatus.EmpreendimentoBaixado);

                trans.Commit();

                e.Result = "Parecer Gravado Com sucesso!";

                gridBoletinsBaixa.DataBind();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                e.Result = "erro:" + token.Token;
            }
        }

        protected void CallbackFinalizarProcesso_Callback(object source, CallbackEventArgs e)
        {
            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                //string[] ids = e.Parameter.Split('|');

                var idBoletim = hfRowIndex.Get("idBoletim");

                var bicim = Singleton<BcBoletimInformacaoBLL>.Instance.RetornaBoletimPorAnaliseDocumentacao(Convert.ToInt32(idBoletim));
                
                bicim.DataEncerramento = DateTime.Now;
                
                UpdateStatusBicim(bicim, EnumBcBoletimStatus.EmpreendimentoBaixado);

                trans.Commit();

                e.Result = "Processo Finalizado com sucesso!";

                gridBoletinsBaixa.DataBind();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                e.Result = "erro:" + token.Token;
            }
        }

        private void UpdateStatusBicim(BcBoletimInformacaoCDL bicim, EnumBcBoletimStatus status)
        {
            bicim.Status = EnumBcBoletimStatus.EmpreendimentoBaixado;

            Singleton<BcBoletimInformacaoBLL>.Instance.Update(bicim);
        }

        private string GravaParecer(int idAnalise, string textoParecer, ITransaction trans)
        {
            try
            {
                // fazer gravar parecer do tipo divida ativa
                var parecer = new BcBoletimAnaliseParecerCDL();
                parecer.IdAnaliseDocumentacao = idAnalise;
                //parecer.IdPessoaParecer = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id;
                parecer.TipoParecer = EnumBcBoletimTipoParecer.ParecerDividaAtiva;
                parecer.Parecer = textoParecer;

                Singleton<BcBoletimAnaliseParecerBLL>.Instance.Insert(parecer);

                LimparCamposParecer();

                return "Parecer Divida Ativa gravado com sucesso...";
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                return "erro:" + token.Token;
            }
        }

        protected void gridBoletinsBaixa_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            if (gridBoletinsBaixa.VisibleRowCount < 0 || e.VisibleIndex < 0)
                return;

            var status = (EnumBcBoletimStatus)Convert.ToInt32(gridBoletinsBaixa.GetRowValues(e.VisibleIndex, "BOLETIM_INFORMACAO_STATUS"));

            switch (status)
            {
                case EnumBcBoletimStatus.EmpreendimentoBaixado:
                    {
                        e.Row.BackColor = (Color)new WebColorConverter().ConvertFrom("#FF6347");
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
                        break;
                    }
            }
        }

        protected void callbackEnviarParaEF_Callback(object source, CallbackEventArgs e)
        {
            var idBoletim = hfIdEnviarParaUsuario.Get("idBoletim");

            e.Result = AguardarParecerDoSetoretor(EnumBcBoletimStatus.AguardandoParecerEF, idBoletim.ToString());
        }

        private string AguardarParecerDoSetoretor(EnumBcBoletimStatus status, string idBoletim)
        {
            var retorno = string.Empty;

            var trans = Singleton<BcAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
           
            try
            {
                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Convert.ToInt32(idBoletim));
                
                boletim.Status = status;

                Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);

                trans.Commit();

                retorno = "O processo foi enviado com sucesso!";
            }
            catch (Exception ex)
            {
                trans.Rollback();
                retorno = string.Format("erro ao alterar status do processo - {0}", ex.Message);
            }

            return retorno;
        }
    }
}