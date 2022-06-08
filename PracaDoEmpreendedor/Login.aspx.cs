using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //DateTime dataAtual = DateTime.Now;
            //DateTime data = new DateTime(2018, 01, 22);
            //DateTime data2 = new DateTime(2017, 12, 22, 23, 59, 59);

            //if (dataAtual >= data2 && dataAtual < data) // Testa para ser aplicado na virada !!
            //{
            //    Response.Redirect("PaginaTeste.html");
            //    return;
            //}
        }

        protected void Login1_LoggedIn(object sender, EventArgs e)
        {
            FormsAuthentication.RedirectFromLoginPage(Login1.UserName, Login1.RememberMeSet);
        }
    }
}