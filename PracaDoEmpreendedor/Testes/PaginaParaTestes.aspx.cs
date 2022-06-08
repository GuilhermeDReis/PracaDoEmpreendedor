using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;

namespace PracaDoEmpreendedor.Testes
{
    public partial class PaginaParaTestes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var idpessoaPJC = 0;
            //var pessoaPJC = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(idpessoaPJC);
            var pessoaPJC = new PessoaPjContribuinteCDL();



            var json = Singleton<FmAnaliseProcessoBLL>.Instance.jsonIntegracao(46319, pessoaPJC);

        }
    }
}