using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Visa;
using PracaDoEmpreendedor.AnaliseDocumentosVisa;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace PracaDoEmpreendedor.Pages.Visa
{
    public partial class AnaliseDetalhes : System.Web.UI.Page
    {
        string idProcesso { get { return Convert.ToString(Session["idProcVisa"]); } set { Session["idProcVisa"] = value; } }
        string idTipoProcesso { get { return Convert.ToString(Session["idTipoProcessoVisa"]); } set { Session["idTipoProcessoVisa"] = value; } }
        string idAnalise { get { return Convert.ToString(Session["idAnaliseVisa"]); } set { Session["idAnaliseVisa"] = value; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                idProcesso = Singleton<ClassUCrypt>.Instance.Decrypt(Request["idProcVisa"]);
                idTipoProcesso = Singleton<ClassUCrypt>.Instance.Decrypt(Request["idTipoProcessoVisa"]);
                idAnalise = Singleton<ClassUCrypt>.Instance.Decrypt(Request["idAnaliseVisa"]);
                var callbackId = Page.Request.Params["__CALLBACKID"];
                var eventTarget = Page.Request.Params["__EVENTTARGET"];

                var EhCallbackDeAcao = !string.IsNullOrEmpty(callbackId) && callbackId.Contains("$cbAcaoGrid");

                if (!EhCallbackDeAcao)
                {
                    AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
                    gvDocumentos.DataSource = servico.RetornaDocumentosProcessoPorIdProc(Convert.ToInt32(idProcesso));
                    gvDocumentos.DataBind();
                    gvAtos.DataSource = servico.RetornaAtosDoProcesso(Convert.ToInt32(idProcesso), Convert.ToInt32(idTipoProcesso));
                    gvAtos.DataBind();

                    if (idTipoProcesso == "61")
                    {
                        gvAtosInseridos.DataSource = servico.RetornaAtosDoProcessoDeInclusaoAtividade(Convert.ToInt32(idProcesso));
                        gvAtosInseridos.DataBind();
                    }

                    if (idTipoProcesso == "2" || idTipoProcesso == "3" || idTipoProcesso == "7")
                    {
                        gvTecnicos.DataSource = servico.RetornaTecnicosDoAlvara(Convert.ToInt32(idProcesso));
                        gvTecnicos.DataBind();
                    }

                    if (idTipoProcesso == "10")
                    {
                        gvInclusos.DataSource = servico.RetornaTecnicosDaInclusaoDeRt(Convert.ToInt32(idProcesso));
                        gvInclusos.DataBind();
                    }

                    if (idProcesso == "42")
                    {
                        gvRetirados.DataSource = servico.RetornaTecnicosDaBaixaDeRt(Convert.ToInt32(idProcesso));
                        gvRetirados.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                Master.MostrarAvisoPostback("Ocorreu um erro ao tentar carregar a página. Erro:" + token);
                return;
            }
        }

        protected void cbpDadosProcesso_Load(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(idProcesso))
                    return;

                AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
                if (servico == null)
                    return;
                var dadosProc = servico.RetornaDadosProcesso(Convert.ToInt32(idProcesso));
                var requerente = servico.RetornaContatosPessoa(dadosProc.IdPessoaRequerenteProcesso);
                rdpProcesso.HeaderText = "Processo " + dadosProc.NumeroProcesso + "/" + dadosProc.ExercicioProcesso + " - " + dadosProc.NomeTipoProcesso;
                lbRequerente.Text = "Requerente: " + requerente.nome;
                lbEndereco.Text = servico.RetornaEnderecoPessoa(dadosProc.IdPessoaRequerenteProcesso);
                lbDataPeticao.Text = "Data de petição: " + dadosProc.DataPeticao;
                lbContatoReq.Text = "Contato do requerente: " + requerente.telefone + "/" + requerente.email;
                if (dadosProc.IdPessoaContador != null && dadosProc.IdPessoaContador > 0)
                {
                    var contador = servico.RetornaContatosPessoa(dadosProc.IdPessoaRequerenteProcesso);
                    lbContatoContador.Text = "Contato do contador " + contador.nome + ": " + contador.telefone + "/" + contador.email;
                }
            }
            catch (Exception ex)
            {
                return;
            }

        }

        protected void gvDocumentos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            //fsqlDocumentos.CodigoSql = 47;
            //fsqlDocumentos.AdicionarParametro("IdProcesso", processo.Id); //Código Sql = 47 / Retorna lista de DocProcessoCDL por IdProcesso
            gvDocumentos.DataBind();
        }

        protected void gvDocumentos_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "DataEnvio")
            {
                string dataEnvio = e.GetListSourceFieldValue(e.ListSourceRowIndex, "DATA_ENVIO_DOCS").ToString();
                if (String.IsNullOrWhiteSpace(dataEnvio))
                    e.Value = "Não enviado";
                else
                    e.Value = string.Format("{0:dd/MM/yyyy}", dataEnvio);
            }
        }

        protected void hlConcAnalise_Load(object sender, EventArgs e)
        {
            try
            {
                bool visible = false;
                AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
                var analisesPendentes = servico.RetornaAnalisesPendentes();
                foreach (var item in analisesPendentes)
                    if (item.IdAnalise == Convert.ToInt32(idAnalise))
                        visible = true;
                hlConcAnalise.ClientVisible = visible;
            }
            catch (Exception ex)
            {
                return;
            }
        }

        protected void cbDownloadTodos_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {

        }

        public List<string> RetornaLinhasGrid()
        {
            List<string> lista = new List<string>();
            for (int i = 0; i <= gvDocumentos.VisibleRowCount - 1; i++)
            {
                string linha = "";
                var id = gvDocumentos.GetRowValues(i, "IdDocumentoProcesso");
                if (String.IsNullOrEmpty(id.ToString()))
                    continue;
                var rblStatus = gvDocumentos.FindRowCellTemplateControl(i, gvDocumentos.DataColumns["Situacao"], "rblSituacao") as ASPxRadioButtonList;
                if (rblStatus == null)
                    continue;
                var status = rblStatus.Value;
                if (status == null)
                    status = 0;
                linha = id + ";" + status;
                lista.Add(linha);
            }
            return lista;
        }

        protected void cbAcaoGrid_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<VsSolicitacaoDocSetorBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
                var analise = servico.VerificaAnaliseConcluida(Convert.ToInt32(idAnalise));
                if(analise)
                {
                    e.Result = "Cancelar";
                    cbAcaoGrid.JSProperties["cpMensagemErro"] = "Este processo já está concluido.";
                    trans.Rollback();
                    return;
                }
                if (e.Parameter.Contains(';'))
                {
                    string[] parametros = e.Parameter.Split(';');
                    if (!String.IsNullOrEmpty(parametros[0]) && parametros[0].Equals("AdicionarObs"))
                    {
                        var resposta = servico.AdicionarObservacaoDocumentoProcesso(Convert.ToInt32(parametros[1]),
                            Convert.ToString(parametros[2]),
                            Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu));

                        if (resposta.Equals("sucesso"))
                            cbAcaoGrid.JSProperties["cpMensagem"] = "Observação salva com sucesso.";
                        else
                            cbConcluir.JSProperties["cpMensagemErro"] = "Ocorreu um erro ao tentar salvar a Observação.\nErro: " + resposta;
                    }
                }
                else if (e.Parameter.Equals("Salvar"))
                {
                    var lista = RetornaLinhasGrid();
                    //AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
                    var resultado = servico.AtualizaDocumentos(lista.ToArray());
                    if (resultado.Equals("sucesso"))
                    {
                        cbAcaoGrid.JSProperties["cpMensagem"] = "Salvo com sucesso.";
                    }
                    else
                    {
                        throw new Exception(resultado);
                    }
                }
                else if (e.Parameter.Equals("Cancelar"))
                {
                    e.Result = "Cancelar";
                    return;
                }
            }
            catch (Exception ex)
            {
                cbAcaoGrid.JSProperties["cpMensagemErro"] = "Ocorreu um erro ao salvar as alterações.</br>Erro: " + ex.Message;
            }
        }

        protected void cbConcluir_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            try
            {
                AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
                string resultado = servico.FinalizarAnalise(Convert.ToInt32(cbxAnaliseStats.Value) == 0, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id, memoObsConcAnalise.Text, Convert.ToInt32(idAnalise));
                if (resultado.Split(';')[0].Equals("sucesso"))
                    cbConcluir.JSProperties["cpMensagem"] = resultado.Split(';')[1].Equals("true") ? "Processso enviado para fiscalização com sucesso." : "Processo devolvido ao requerente para reenvio de arquivos com sucesso.";
                else
                    cbConcluir.JSProperties["cpMensagemErro"] = "Ocorreu um erro ao tentar concluir a análise.";
            }
            catch (Exception ex)
            {
                return;
            }
        }

        protected void cbpConcAnalise_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            var list = RetornaLinhasGrid();
            foreach (var item in list)
                if (Convert.ToInt32(item.Split(';')[1]) == 2)
                {
                    memoObsConcAnalise.ClientVisible = true;
                    cbxAnaliseStats.Value = 1;
                    cbxAnaliseStats.ClientEnabled = false;
                    break;
                }
        }

        protected void gvAtos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtos.DataBind();
        }

        protected void gvAtosInseridos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosInseridos.DataBind();
        }

        protected void pAtosInseridos_Init(object sender, EventArgs e)
        {
            pAtosInseridos.ClientVisible = !String.IsNullOrEmpty(idTipoProcesso) && idTipoProcesso == "61";
        }

        protected void gvTecnicos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvTecnicos.DataBind();
        }

        protected void gvInclusos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvInclusos.DataBind();
        }

        protected void gvRetirados_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvRetirados.DataBind();
        }

        protected void pInclusos_Load(object sender, EventArgs e)
        {
            pInclusos.ClientVisible = !String.IsNullOrEmpty(idTipoProcesso) && idTipoProcesso == "10";
        }

        protected void pRetirados_Load(object sender, EventArgs e)
        {
            pRetirados.ClientVisible = !String.IsNullOrEmpty(idTipoProcesso) && idTipoProcesso == "42";
        }

        protected void cbDownloadArq_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(e.Parameter))
                {
                    throw new Exception("Não existe arquivo para ser exibido."); 
                }

                var idArq = Convert.ToInt32(e.Parameter);
                if (idArq > 0)
                    ASPxWebControl.RedirectOnCallback("~/Pages/Visa/DownloadArquivoVisa.aspx?idArquivoVisa=" + idArq);

            }
            catch (Exception ex)
            {
                Master.MostrarAvisoCallback(ex.Message, cbDownloadArq);
            }


            
        }

        protected void cbDownloadTodosArq_Callback(object source, CallbackEventArgs e)
        {
            try
            {
                ASPxWebControl.RedirectOnCallback("~/Pages/Visa/DownloadTodosDocProcVisa.aspx?idProcessoVisa=" + idProcesso + "&fd=" + e.Parameter);
            }
            catch (Exception ex)
            {
                Master.MostrarAvisoCallback(ex.Message, cbDownloadTodosArq);
            }
        }

        protected void cbpRespTecs_Load(object sender, EventArgs e)
        {
            cbpRespTecs.ClientVisible = !String.IsNullOrEmpty(idTipoProcesso) && (idTipoProcesso == "2" || idTipoProcesso == "3" || idTipoProcesso == "7");
        }

        protected void rblSituacao_Init(object sender, EventArgs e)
        {
            ASPxRadioButtonList link = (sender as ASPxRadioButtonList);
            GridViewDataItemTemplateContainer container = link.NamingContainer as GridViewDataItemTemplateContainer;
            //string dataEnvio = Convert.ToString(gvDocumentos.GetRowValues(container.VisibleIndex, "DataEnvio"));
            var situacao = Convert.ToInt32(gvDocumentos.GetRowValues(container.VisibleIndex, "Situacao"));
            link.Value = situacao;
            if (situacao == 4)
            {
                link.ClientEnabled = false;
            }
            else
            {
                link.ClientEnabled = true;
            }
        }
        protected void txtNomeDocumento_Init(object sender, EventArgs e)
        {
            var txt = (sender as ASPxLabel);
            GridViewDataItemTemplateContainer container = txt.NamingContainer as GridViewDataItemTemplateContainer;
            int situacao = Convert.ToInt32(gvDocumentos.GetRowValues(container.VisibleIndex, "Situacao"));
            string nomeDoc = Convert.ToString(gvDocumentos.GetRowValues(container.VisibleIndex, "NomeDocumento"));
            txt.Value = nomeDoc;
            if (situacao == 4)
            {
                txt.Value += " (Não Enviado)";
            }
        }
        protected void txtObservacao_Init(object sender, EventArgs e)
        {
            var txt = (sender as ASPxLabel);
            GridViewDataItemTemplateContainer container = txt.NamingContainer as GridViewDataItemTemplateContainer;
            string nomeUsuario = Convert.ToString(gvDocumentos.GetRowValues(container.VisibleIndex, "NomeUsuarioObservacao"));
            string nomeDoc = Convert.ToString(gvDocumentos.GetRowValues(container.VisibleIndex, "Observacao"));
            txt.Value = nomeDoc;
            if (!string.IsNullOrWhiteSpace(nomeUsuario))
            {
                txt.Value += " (" + nomeUsuario + ")";
            }
        }

        protected void cbpObsDocSetor_Callback(object sender, CallbackEventArgsBase e)
        {
            if (!String.IsNullOrEmpty(e.Parameter))
            {
                AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
                var docProc = servico.RetornaDocumentoProcessoPorId(Convert.ToInt32(e.Parameter));
                memoObservacaoDoc.Text = docProc.Observacao;
                btnSalvarObsDoc.ClientSideEvents.Click = "function (s, e) { cbAcaoGrid.PerformCallback('AdicionarObs;" + docProc.IdDocumentoProcesso + ";' + memoObservacaoDoc.GetValue());popupObsDoc.Hide(); }";
            }
        }

        protected void cbpListaArquivosDoc_Callback(object sender, CallbackEventArgsBase e)
        {
            if (!String.IsNullOrWhiteSpace(e.Parameter))
            {
                AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
                gvArquivosDocumentoProcesso.DataSource = servico.RetornarTodosArquivosDocumentoProcesso(Convert.ToInt32(e.Parameter));
                gvArquivosDocumentoProcesso.DataBind();
            }
        }

        protected void gvDocumentos_CustomButtonInitialize(object sender, ASPxGridViewCustomButtonEventArgs e)
        {
            if (e.ButtonID.Equals("btnDownloadArq"))
            {
                var arqCMSDK = Convert.ToString(gvDocumentos.GetRowValues(e.VisibleIndex, "IdArquivoCMSDK"));
                if (!String.IsNullOrEmpty(arqCMSDK) && Convert.ToInt32(arqCMSDK) > 0)
                {
                    Master.FPopupAvisoBarra1.ApresentarMensagemPostback("Alguns documentos do processo foram anexados no ERP e não estão disponíveis para consulta através do sistema VISA.\n Caso o documento não possa ser localizado no ERP, indefira a análise e solicite que o arquivo seja enviado novamente.", 15000, Color.Yellow, Color.Gray);
                    e.Image.IconID = "actions_close_16x16office2013";
                    e.Enabled = false;
                }
            }
            else if (e.ButtonID.Equals("btnVerTodos"))
            {
                var arqCMSDK = Convert.ToString(gvDocumentos.GetRowValues(e.VisibleIndex, "IdArquivoCMSDK"));
                if (!String.IsNullOrEmpty(arqCMSDK) && Convert.ToInt32(arqCMSDK) > 0)
                {
                    e.Image.IconID = "actions_close_16x16office2013";
                    e.Enabled = false;
                }

            }
        }

        protected void odsHistoricoIndeferimentos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idProcesso"] = idProcesso;
        }

        //protected void cbpListaArqDoc_Callback(object sender, CallbackEventArgsBase e)
        //{
        //    if (!String.IsNullOrEmpty(e.Parameter))
        //    {
        //        AnaliseDocumentosSoapClient servico = new AnaliseDocumentosSoapClient();
        //        var listaArquivos = servico.RetornaTodosArquivosDocumentoProcesso(Convert.ToInt32(e.Parameter));
        //        memoObservacaoDoc.Text = docProc.Observacao;
        //        btnSalvarObsDoc.ClientSideEvents.Click = "function (s, e) { cbAcaoGrid.PerformCallback('AdicionarObs;" + docProc.IdDocumentoProcesso + ";' + memoObservacaoDoc.GetValue());popupObsDoc.Hide(); }";
        //    }
        //}
    }
}