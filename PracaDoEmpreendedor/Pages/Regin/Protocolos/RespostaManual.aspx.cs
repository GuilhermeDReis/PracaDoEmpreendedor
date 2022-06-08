using FEESC.Framework;
using FEESC.Model.BLL.Regin.Retorno;
using Newtonsoft.Json;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.Regin.Protocolos
{
    public partial class RespostaManual : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void protocoloRegin__callback_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<ProtocoloReginRespostaBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<ProtocoloReginRespostaBLL>.Instance.RegistrarRepostaManualProtocolo(
                    protocoloRegin__numero.Text,
                    protocoloRegin__justificativa.Text,
                    FEESC.Model.CDL.Regin.Retorno.EnumStatusAnalise.Deferido
                    );
                e.Result = JsonConvert.SerializeObject(new
                {
                    sucesso = true,
                    mensagem = "Protocolo " + protocoloRegin__numero.Text + " respondido. Em breve o protocolo será liberado no REGIN."
                });

                trans.Commit();
            }
            catch (ProtocoloReginNaoEncontradoException ex)
            {
                trans.Rollback();

                e.Result = JsonConvert.SerializeObject(new
                {
                    sucesso = false,
                    mensagem = ex.Message
                });
            }
            catch (ProtocoloReginException exProtocoloReginException)
            {
                trans.Rollback();

                e.Result = JsonConvert.SerializeObject(new
                {
                    sucesso = false,
                    mensagem = exProtocoloReginException.Message
                });
            }
            catch (Exception exGenerica)
            {
                trans.Rollback();

                var token = Global.Log(exGenerica);
                e.Result = JsonConvert.SerializeObject(new
                {
                    sucesso = false,
                    mensagem = "Ocorreu um erro ao responder ao protocolo. Código do erro: " + token.Token + "."
                });
            }
        }
    }

    public class ProtocoloReginNaoEncontradoException : Exception
    {
        public ProtocoloReginNaoEncontradoException(string mensagem)
            : base(mensagem)
        {

        }
    }

    public class ProtocoloReginException : Exception
    {
        public ProtocoloReginException(string mensagem)
            : base(mensagem)
        {

        }
    }
}