using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa
{
    public partial class UCAtividadesEconomicas : System.Web.UI.UserControl
    {
        private int _idBoletim;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(int idBoletim)
        {
            _idBoletim = idBoletim;
        }

        protected void odsAtivCnae_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idBoletimInformacao"] = _idBoletim;
        }
    }
}