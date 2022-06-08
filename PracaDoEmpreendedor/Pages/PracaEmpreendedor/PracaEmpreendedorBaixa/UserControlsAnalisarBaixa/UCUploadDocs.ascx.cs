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
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa
{
    public partial class UCUploadDocs : System.Web.UI.UserControl
    {
        private string sessionDocumentos = "_PRACA_EMP_BAIXA_LIST_DOCS";
        private string sessionBoletim = "_PRACA_EMP_BAIXA_ID_BOLETIM";

        public int IdBoletim { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void DefineIdBoletim(int _idboletim)
        {
            this.IdBoletim = _idboletim;
        }

        protected void uploadControlDocumentos_FileUploadComplete(object sender, FileUploadCompleteEventArgs e)
        {
            //Adiciona na lista de arquivos da Session, o arquivo que foi uploadzado
            if (Session[sessionDocumentos] == null)
                Session[sessionDocumentos] = new List<Arquivo>();

            (Session[sessionDocumentos] as List<Arquivo>).Add(new Arquivo()
            {
                Nome = e.UploadedFile.FileName,
                Bytes = e.UploadedFile.FileBytes
            });
        }

        protected void callbackPanelDocumentos_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {

            var idBoletim = Session[sessionBoletim] != null ? Convert.ToInt32(Session[sessionBoletim]) : 0;

            //Cria o conteúdo da Popup para preenchimento das observações dos documentos
            var arquivos = Session[sessionDocumentos] as List<Arquivo>;
            var documentosRequeridos = Singleton<BcDocumentoRequeridoBLL>.Instance.RetornaDocumentosRequeridosParaBoletimBaixaCombo(idBoletim);

            var table = new HtmlGenericControl("table");
            table.Style.Add("width", "100%");
            HtmlGenericControl tr = null;
            HtmlGenericControl td = null;
            HtmlGenericControl br = null;

            var idsAspxMemo = string.Empty;
            var idsAspxCombo = string.Empty;
            var nomedoarquivo = string.Empty;

            for (int i = 0; i < arquivos.Count; i++)
            {
                tr = new HtmlGenericControl("tr");
                td = new HtmlGenericControl("td");
                br = new HtmlGenericControl("br");

                td.Style.Add("width", "250");

                var x = arquivos[i].Nome.IndexOf(" ");

                nomedoarquivo = arquivos[i].Nome;

                if (x == -1)
                    nomedoarquivo = arquivos[i].Nome.Length >= 20 ? string.Format("{0}... .PDF", arquivos[i].Nome.Substring(0, 20)) : arquivos[i].Nome;

                var labelDocumento = new ASPxLabel();
                labelDocumento.ID = "label_docs_env_analise_" + i;
                labelDocumento.Text = nomedoarquivo;
                labelDocumento.Font.Bold = true;
                labelDocumento.Theme = "MetropolisBlue";
                labelDocumento.Width = Unit.Pixel(150);
                labelDocumento.Wrap = DevExpress.Utils.DefaultBoolean.True;

                //var cbTipoDocumento = new ASPxComboBox();
                //cbTipoDocumento.ID = "cbTipoDoc_" + i;
                //cbTipoDocumento.ClientInstanceName = "cbTipoDoc_" + i;
                //cbTipoDocumento.ValueField = "Documento.Id";
                //cbTipoDocumento.TextField = "Documento.Descricao";
                //cbTipoDocumento.Theme = "MetropolisBlue";
                //cbTipoDocumento.NullText = "Selecione o tipo de Documento";
                //cbTipoDocumento.Width = 200;
                //cbTipoDocumento.Height = 30;
                ////cbTipoDocumento.ValueType = typeof(Int32);
                //cbTipoDocumento.ValidationSettings.ValidationGroup = "docUpload";
                //cbTipoDocumento.ValidationSettings.RequiredField.IsRequired = true;
                //cbTipoDocumento.ValidationSettings.RequiredField.ErrorText = "Escolha um tipo de Documento(obrigatório!)";
                //cbTipoDocumento.ValidationSettings.ErrorDisplayMode = ErrorDisplayMode.ImageWithText;
                //cbTipoDocumento.ClientSideEvents.Validation = "function(s, e) { e.isValid = (s.GetValue() != null);}";
                //cbTipoDocumento.DataSource = documentosRequeridos;
                //cbTipoDocumento.DataBind();

                td.Controls.Add(labelDocumento);
                //td.Controls.Add(br);
                tr.Controls.Add(td);

                td = new HtmlGenericControl("td");

                var memo = new ASPxMemo();
                memo.ID = "memo_docs_env_analise_" + i;
                memo.ClientInstanceName = memo.ID;
                memo.NullText = "Escreva aqui a observação para o documento (NÃO OBRIGATÓRIO): '" + arquivos[i].Nome + "'";
                memo.Width = Unit.Pixel(450);
                memo.Height = Unit.Pixel(60);
                memo.MaxLength = 4000;
                memo.Theme = "MetropolisBlue";

                idsAspxMemo += memo.ID + "|";
                //idsAspxCombo += cbTipoDocumento.ID + "|";

                td.Controls.Add(memo);
                tr.Controls.Add(td);

                //td.Controls.Add(cbTipoDocumento);


                table.Controls.Add(tr);

                if (i < arquivos.Count - 1)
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

            idsAspxMemo = idsAspxMemo.Remove(idsAspxMemo.Length - 1);

            hiddenFieldMemoObservacoes.Set("ids", idsAspxMemo);
            hiddenFieldMemoObservacoes.Set("idsCombos", idsAspxCombo);

            callbackPanelDocumentos.Controls.Add(table);
        }
        
        protected void callbackEnviarParaAnalise_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();
            
            try
            {
                var idBoletim = IdBoletim;//Session[sessionBoletim] != null ? Convert.ToInt32(Session[sessionBoletim]) : 0;

                //Pega os documentos na Session e limpa a mesma
                var arquivos = Session[sessionDocumentos] as List<Arquivo>;
                Session[sessionDocumentos] = null;

                //Coloca o boletim para aguardando análise de documentos
                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);
                
                //Pega os ID's dos ASPxMemo onde são descritas as observações dos documentos
                var listIdsTextsMemos = e.Parameter.Split('|');

                var documento = Singleton<DocumentoBLL>.Instance.SelectByKey(784); // cria um boletim documetno com tipo de documento (Outros)
                //Cria os BcBoletimDocumentoCDL, ArquivoCDL e BcBoletimDocumentoUploadCDL
                for (int i = 0; i < arquivos.Count; i++)
                {
                    var boletimDocumento = new BcBoletimDocumentoCDL();
                    boletimDocumento.BoletimInformacao = boletim;
                    boletimDocumento.Deferido = EnumDeferidoBcBoletimDocumento.AguardandoAnalise;
                    boletimDocumento.Documento = documento;

                    Singleton<BcBoletimDocumentoBLL>.Instance.Insert(boletimDocumento);

                    var arquivoCdl = new ArquivoCDL();
                    arquivoCdl.Arquivo = arquivos[i].Bytes;
                    arquivoCdl.DataInclusao = DateTime.Now;
                    arquivoCdl.Formato = "PDF";

                    if (arquivos[i].Nome.Length > 100)
                        arquivoCdl.Descricao = arquivos[i].Nome.Substring(0, 96) + ".pdf";
                    else
                        arquivoCdl.Descricao = arquivos[i].Nome;

                    Singleton<ArquivoBLL>.Instance.Insert(arquivoCdl);

                    var documentoUpload = new BcBoletimDocumentoUploadCDL();
                    documentoUpload.DataEnvio = DateTime.Now;
                    documentoUpload.BoletimDocumento = boletimDocumento;
                    documentoUpload.Deferido = EnumDeferidoBcBoletimDocumentoUpload.AguardandoAnalise;
                    documentoUpload.IdArquivo = arquivoCdl.Id;

                    var textMemo = listIdsTextsMemos.Where(item => item.Contains("memo_docs_env_analise_" + i)).ToList()[0].Split(',')[1];
                    documentoUpload.Observacao = textMemo;

                    Singleton<BcBoletimDocumentoUploadBLL>.Instance.Insert(documentoUpload);

                    boletimDocumento.IdUltimoUpload = documentoUpload.Id;

                    Singleton<BcBoletimDocumentoBLL>.Instance.Update(boletimDocumento);
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log("Erro ao tentar enviar documentos para um boletim de baixa, ID do boletim: " + IdBoletim, ex);
                e.Result = "Ops! Desculpe, algo inesperado aconteceu, favor enviar os documentos novamente ou comunicar a Praça do Empreendedor. Código: " + tk.Token;
            }
        }
        
        protected void callbackLimparDocumentos_Callback(object source, CallbackEventArgs e)
        {
            Session[sessionDocumentos] = null;
            callbackPanelDocumentos.Controls.Clear();
        }

        private class Arquivo
        {
            public string Nome { get; set; }
            public byte[] Bytes { get; set; }
        }

    }
}