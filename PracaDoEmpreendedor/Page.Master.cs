using DevExpress.Web;
using FEESC.Componentes.Generico;
using FEESC.Framework;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor
{
    public partial class Page : System.Web.UI.MasterPage
    {
        private static List<SisEstruturaPracaCDL> menuCarregado = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Timeout = 120;
            if (!MemoryCache.Default.Contains("LogradourosAtivoCache"))
            {
                var policy = new CacheItemPolicy
                {
                    SlidingExpiration = TimeSpan.FromDays(5)
                };
                MemoryCache.Default.Add("LogradourosAtivoCache", Singleton<LogradouroBLL>.Instance
                    .GetLogradouroDictionary(), policy);
            }

            if (!System.Web.HttpContext.Current.User.Identity.IsAuthenticated)
            {
                labelBarra2.Visible = false;
                return;
            }

            string nomeUsuarioLogado = Global.UsuarioLogado.Nome;

            LoginName1.FormatString = nomeUsuarioLogado;

            if (menuCarregado == null)
                menuCarregado = Singleton<SisEstruturaPracaBLL>.Instance.RetornaPrincipaisEstruturas();

            if (menuControl.Items.Count == 0)
                CarregarMenu();

            if (string.IsNullOrEmpty(lbTituloFuncao.Text))
            {
                ASPxPanel1.ClientVisible = false;
            }
        }

      

        public void CarregarMenu()
        {
            foreach (var menu in menuCarregado)
            {
                var menuItem = new DevExpress.Web.MenuItem();

                menuItem.Text = menu.Titulo;
                menuItem.NavigateUrl = menu.Url;

                menuControl.Items.Add(menuItem);

                CarregarMenusFilhos(menu.Id, menuItem);
            }
        }

        public void CarregarMenusFilhos(int idMenuPai, DevExpress.Web.MenuItem menuItemPai)
        {
            var menusFilhos = Singleton<SisEstruturaPracaBLL>.Instance.RetornaEstruturasFilhas(idMenuPai);

            if (menusFilhos.Count > 0)
            {
                foreach (var menuFilho in menusFilhos)
                {
                    var menuItem = new DevExpress.Web.MenuItem();

                    menuItem.Text = menuFilho.Titulo;
                    menuItem.NavigateUrl = menuFilho.Url;

                    menuItemPai.Items.Add(menuItem);

                    CarregarMenusFilhos(menuFilho.Id, menuItemPai);
                }
            }
        }

        protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
        {
            LimparMenu();
        }

        protected void callbackPanelMenu_Callback(object sender, CallbackEventArgsBase e)
        {
            if (e.Parameter.Equals("horizontal"))
            {
                menuControl.SeparatorHeight = new Unit(40);
                menuControl.Orientation = Orientation.Horizontal;
                menuControl.ItemStyle.Width = new Unit(150);
            }
            else if (e.Parameter.Equals("vertical"))
            {
                menuControl.SeparatorHeight = new Unit(0);
                menuControl.Orientation = Orientation.Vertical;
                menuControl.ItemStyle.Width = new Unit(165);
            }
        }

        public void LimparMenu()
        {
            menuCarregado = null;
            menuControl.Items.Clear();
        }

        public void SetTituloFuncao(string titulo)
        {
            lbTituloFuncao.Text = titulo;
            ASPxPanel1.ClientVisible = !string.IsNullOrEmpty(titulo);
        }

        public void MostrarAvisoPostback(string msg)
        {
            FPopupAvisoCallback1.MostraAvisoPopupPostback(msg);
        }

        public void MostrarAvisoCallback(string msg, ASPxWebControl control)
        {
            FPopupAvisoCallback1.MostraAvisoPopupCallback(msg, control);
        }

        public FPopupAvisoBarra FPopupAvisoBarra1
        {
            get
            {
                return FPopupAvisoBarraMaster;
            }
        }

        public FPopupMensagem FPopupMensagem1
        {
            get
            {
                return FPopupMensagemMaster;
            }
        }
    }
}