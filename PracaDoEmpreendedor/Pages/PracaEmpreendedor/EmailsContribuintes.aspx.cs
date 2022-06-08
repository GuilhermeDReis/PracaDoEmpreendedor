using DevExpress.Web;
using FEESC.Componentes.Generico;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class EmailsContribuintes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("E-MAILS DAS EMPRESAS CONTRIBUINTES");
        }

        protected void callbackDownloadArquivoComEmails_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            try
            {
                var indices = new List<int>();
                if (chkTipoAtividade.SelectedValues.Count > 0)
                {
                    foreach (var item in chkTipoAtividade.SelectedValues)
                    {
                        if (item.Equals("0"))
                        {
                            indices = new List<int> { 7001, 3801, 1101, 4901, 9999 };
                            break;
                        }
                        else
                            indices.Add(Convert.ToInt32(item));
                    }
                }
                else
                    throw new ArgumentException("Nenhuma das opções do tipo da atividade foi informada na tela de e-mails das empresas contribuintes.");

                var qntEmpresasComEmail = Singleton<PessoaPjContribuinteBLL>.Instance
                    .RetornaQuantEmpresasComEmail(Convert.ToBoolean(cbxTipoEmpresa.SelectedIndex), indices);
                var qntEmpresasSemEmail = Singleton<PessoaPjContribuinteBLL>.Instance
                    .RetornaQuantEmpresasSemEmail(Convert.ToBoolean(cbxTipoEmpresa.SelectedIndex), indices);
                var mensagem = "Obs: Foram adicionados " + qntEmpresasComEmail + " e-mails de empresas MEI no arquivo. <br/> Atualmente existem "
                    + qntEmpresasSemEmail + " empresas deste tipo que não possuem e-mail cadastrado.";

                Master.FPopupMensagem1.ApresentarMensagemCallback(mensagem, "Informação", 600, FPopupMensagem.TipoMensagemFPopup.Informacao, callbackDownloadArquivoComEmails);
                callbackDownloadArquivoComEmails.JSProperties.Add("cpTpAtividade", indices);
                callbackDownloadArquivoComEmails.JSProperties.Add("cpTpEmpresa", Convert.ToBoolean(cbxTipoEmpresa.SelectedIndex));
                e.Result = "ok";
            }
            catch (Exception ex)
            {
                var tk = Global.Log(ex);
                Master.FPopupMensagem1.ApresentarMensagemCallback("Ocorreu um erro ao tentar buscar os e-mail ou ao fazer o arquivo de e-mails. Código: " + tk.Token, "Erro", 550, FPopupMensagem.TipoMensagemFPopup.Erro, callbackDownloadArquivoComEmails);
                e.Result = "erro";
            }
        }
    }
}