using System;
using System.Security;
using System.Web.Security;
using System.Web;
using System.Configuration;
using NHibernate;
using System.Collections.Specialized;
using System.Collections;
using System.Text;
using System.Security.Cryptography;
using System.Web.Configuration;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;


namespace PracaDoEmpreendedor
{
    /// <summary>
    /// Classe UserManager
    /// </summary>
    public class UserManager : FEESC.Framework.BLL.UserManager
    {

        /* TODO: Se precisar utilizar outra regra de validação de usuário específica
         *       Descomentar o código abaixo
         */

        public override bool ValidateUser(string username, string password)
        {
            //O Exemplo é abaixo é para utilizar a validação de usuário do SIATU
            SisUsuarioCDL sis = Singleton<SisUsuarioBLL>.Instance.GetUsuario(username);
            if (sis != null)
            {
                if (Singleton<UsuarioBLL>.Instance.UsuarioSiatuValido(sis, password))
                {
                    sis.DataUltimoLogin = DateTime.Now;
                    Singleton<SisUsuarioBLL>.Instance.Update(sis);
                    Singleton<SisLogUsuarioBLL>.Instance.InsertLogUsuario(sis, HttpContext.Current);
                    return true;
                }
                else return false;
            }
            else
                return false;
        }

    }
}
