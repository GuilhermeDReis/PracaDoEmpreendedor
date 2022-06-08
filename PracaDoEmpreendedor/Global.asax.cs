using FEESC.Componentes.Log;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Framework.DAL;
using FEESC.Model.CDL.SiatuWeb;
using NHibernate;
using PracaDoEmpreendedor.EnvioDeEmailContribuinteEmpresarial;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace PracaDoEmpreendedor
{
    public class Global : System.Web.HttpApplication
    {
        private static FeescLog FeescLog { get { return FeescLog.Instance; } }
        private static TimerEnviaEmailContribEmpresarial TimerEnviaEmailContrib;

        public static SisUsuarioCDL UsuarioLogado
        {
            get
            {
                return Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            }
        }

        protected void Application_Start(object sender, EventArgs e)
        {
            AppSettings.AppAssembly = Assembly.GetExecutingAssembly();
            ConnectionFactory.Instance().AddAssembly(typeof(FEESC.Model.ModelCDL).Assembly);
            ConnectionFactory.Instance().BuildCDL();

            var _logServerPath = Server.MapPath("~") + "/logs_feesc/";
            FeescLog.AdicionarHandler(
                new FeescLogDatabase(ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString, "Praça do Empreendedor")
                );

            IniciarServicoIntegracaoRegin();
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {
            try
            {
                Exception ex = Server.GetLastError();

                Log(ex);
            }
            catch { }
        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {
            ISessionFactory sessionFactory = ConnectionFactory.Instance().Session;

            if (!sessionFactory.IsClosed)
                sessionFactory.Close();
        }

        public static LogToken Log(Exception ex)
        {
            return FeescLog.Log(ex);
        }

        public static LogToken Log(string mensagem, Exception ex)
        {
            return FeescLog.Log(mensagem, ex);
        }

        public static void IniciarEnvioDeEmails(FeescEnvioEmailEmpreFiltroCDL filtro, List<FeescEnvioEmailEmpresarialCDL> emailsParaEnviar)
        {
            if (TimerEnviaEmailContrib == null)
                TimerEnviaEmailContrib = new TimerEnviaEmailContribEmpresarial();

            TimerEnviaEmailContrib.Iniciar(filtro, emailsParaEnviar);
        }

        private static void IniciarServicoIntegracaoRegin()
        {
            System.Web.Hosting.HostingEnvironment.QueueBackgroundWorkItem(async (token) =>
            {
                while (!token.IsCancellationRequested)
                {
                    var session = ConnectionFactory.Instance().Session.OpenSession();
                    try
                    {
                        System.Diagnostics.Debug.WriteLine(String.Format("[{0}] Iniciando a execução do método", DateTime.Now.ToString("hh:mm:ss")));
                        FEESC.Framework.Singleton<FEESC.Model.BLL.Regin.Retorno.ProtocoloReginRespostaBLL>.Instance.ProcessarFilaRespostasPendentesLegalizacao(session);

                        System.Diagnostics.Debug.WriteLine(String.Format("[{0}] Execução concluída. Aguardando próxima iteração.", DateTime.Now.ToString("hh:mm:ss")));
                    }
                    catch (Exception ex)
                    {
                        Global.Log("ENVIO REGIN PRACA",ex);
                    }
                    finally
                    {
                        session.Close();
                    }

                    await System.Threading.Tasks.Task.Delay(1000 * 60 * 1, token);
                }

                System.Diagnostics.Debug.WriteLine(String.Format("[{0}] Encerrando...", DateTime.Now.ToString("hh:mm:ss")));
            });
        }
    }
}