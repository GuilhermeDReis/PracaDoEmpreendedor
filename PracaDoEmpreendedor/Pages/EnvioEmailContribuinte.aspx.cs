using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.SiatuWeb;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.SiatuWeb;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages
{
    public partial class EnvioEmailContribuinte : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("CONTATOS");

#if !DEBUG
            var usuarioLogado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            //IVO DICKMANN / LEONARDO DE JESUS / TUANE BRÜNING WESSLER
            if (usuarioLogado != null && usuarioLogado.Id != 766 && usuarioLogado.Id != 768 && usuarioLogado.Id != 665)
                Response.Redirect("~/Default.aspx");
#endif

            /*if (Singleton<FeescEnvioEmailEmpresarialBLL>.Instance.VerificaSeEstaEnviandoEmails())
            {
                btEnviar.ClientSideEvents.Click =
                    @"function(s, e) {
                          ApresentarMensagemPopup('O sistema está enviando outros e-mails no momento, tente novamente mais tarde', 'Aviso', 500, 'aviso');
                      }";
            }*/

        }

        protected void callbackEnviarEmails_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<FeescEnvioEmailEmpreFiltroBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var filtro = Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL"] as FeescEnvioEmailEmpreFiltroCDL;
                var pessoas = Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL_PESSOAS"] as List<PessoaEnvioEmailContribuinte>;

                /*filtro.Texto = memoDescricao.Text;
                filtro.Assunto = tbxAssunto.Text;*/

                Singleton<FeescEnvioEmailEmpreFiltroBLL>.Instance.Insert(filtro);

                var listaDeEmailsParaEnviar = new List<FeescEnvioEmailEmpresarialCDL>();

                foreach (var pessoa in pessoas)
                {
                    var emailEmpresarial = new FeescEnvioEmailEmpresarialCDL();
                    emailEmpresarial.IdFeescEnvioEmailEmpFiltro = filtro.Id;
                    emailEmpresarial.IdPessoa = pessoa.Id;
                    emailEmpresarial.SituacaoEnvio = EnumSituacaoEnvioEmailEmpresarial.AguardandoEnvio;
                    emailEmpresarial.Email = pessoa.Email;
                    emailEmpresarial.Nome = pessoa.Nome;

                    Singleton<FeescEnvioEmailEmpresarialBLL>.Instance.Insert(emailEmpresarial);

                    listaDeEmailsParaEnviar.Add(emailEmpresarial);
                }

                trans.Commit();

#if !DEBUG
                Global.IniciarEnvioDeEmails(filtro, listaDeEmailsParaEnviar);
#endif

                e.Result = "Os e-mails estão sendo enviados, você receberá um e-mail de aviso quando o sistema terminar de enviar todos!";
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                e.Result = "Erro na tentativa de envio de e-mails. Token: " + tk.Token;
            }

            Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL"] = null;
            Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL_PESSOAS"] = null;
        }

        protected void callbackPanelFiltrar_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            List<BcBoletimTipoServico> tiposDeServico = new List<BcBoletimTipoServico>();
            for (int i = 0; i < cbxListTipoDeServico.SelectedItems.Count; i++)
                tiposDeServico.Add((BcBoletimTipoServico)Convert.ToInt32(cbxListTipoDeServico.SelectedItems[i].Value));

            List<int> intTiposDeServ = new List<int>();
            foreach (int tipo in tiposDeServico)
                intTiposDeServ.Add(Convert.ToInt32(tipo));

            var filtro = new FeescEnvioEmailEmpreFiltroCDL();

            filtro.IdUsuarioEnvio = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id;
            //filtro.AnexarAlvara = cbxAnexarAlvaraVigente.Checked;
            filtro.DataInicio = dateEditDataInicio.Value != null ? (DateTime?)dateEditDataInicio.Date : null;
            filtro.DataFim = dateEditDataFinal.Value != null ? (DateTime?)dateEditDataFinal.Date : null;
            filtro.DataDeEnvio = DateTime.Now;
            filtro.TipoPessoa = (EnumTipoPessoaEmailEmpresarial)Convert.ToInt32(rdbListTipoPessoa.Value);
            filtro.TiposDeServico = String.Join(", ", intTiposDeServ);

            if (Convert.ToInt32(rdbListTipoEmpresa.Value) != -1)
                filtro.TipoDaEmpresa = (EnumTipoEmpresaEmailEmpresarial)Convert.ToInt32(rdbListTipoEmpresa.Value);
            else
                filtro.TipoDaEmpresa = EnumTipoEmpresaEmailEmpresarial.Todos;

            List<PessoaEnvioEmailContribuinte> listPessoas = Singleton<PessoaBLL>.Instance.RetornaPessoasParaEnvioContribuinte(
                    filtro.TipoDaEmpresa,
                    filtro.TipoPessoa,
                    filtro.DataInicio,
                    filtro.DataFim,
                    tiposDeServico);

            gridContribuintesQueReceberaoEmail.DataSource = listPessoas;
            gridContribuintesQueReceberaoEmail.DataBind();

            Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL"] = filtro;
            Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL_PESSOAS"] = listPessoas;
        }

        protected void gridContribuintesQueReceberaoEmail_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            var idPessoa = Convert.ToInt32(e.Parameters);

            var pessoas = Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL_PESSOAS"] as List<PessoaEnvioEmailContribuinte>;

            var novaLista = pessoas.Where(item => item.Id != idPessoa).ToList();

            Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL_PESSOAS"] = novaLista;

            gridContribuintesQueReceberaoEmail.DataSource = novaLista;
            gridContribuintesQueReceberaoEmail.DataBind();
        }

        protected void callbackPanelConfirmacaoEnvioEmail_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            var pessoas = Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL_PESSOAS"] as List<PessoaEnvioEmailContribuinte>;

            if (pessoas.Count > 0)
            {
                lblConfirmacaoEnvioDeEmails.Text = String.Format(lblConfirmacaoEnvioDeEmails.Text, pessoas.Count);
                btConfirmar.ClientEnabled = true;
            }
            else
            {
                lblConfirmacaoEnvioDeEmails.Text = "Não foi encontrado nenhum contribuinte que se encaixa no filtro selecionado!";
                btConfirmar.ClientEnabled = false;
            }
        }

        protected void gridContribuintesQueReceberaoEmail_PageIndexChanged(object sender, EventArgs e)
        {
            AtualizarGrid();
        }

        protected void callbackExportarParaExcel_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            AtualizarGrid();

            var stream = new MemoryStream();

            ASPxGridViewExporter1.WriteXls(stream);

            Session["FEESC_ARQUIVO_EXPORTADO_XLSX_ENVIO_EMAIL_EMPRESARIAL"] = stream;
        }

        private void AtualizarGrid()
        {
            gridContribuintesQueReceberaoEmail.DataSource = Session["FEESC_FILTRO_ENVIO_EMAIL_EMPRESARIAL_PESSOAS"] as List<PessoaEnvioEmailContribuinte>;
            gridContribuintesQueReceberaoEmail.DataBind();
        }

        protected void gridContribuintesQueReceberaoEmail_BeforeColumnSortingGrouping(object sender, DevExpress.Web.ASPxGridViewBeforeColumnGroupingSortingEventArgs e)
        {
            AtualizarGrid();
        }
    }
}