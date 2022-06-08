using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl
{
    public partial class UCContador : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void Carregar(BcBoletimInformacaoCDL boletim)
        {
            tbxNomeContador.Text = boletim.NomeContador;
            tbxCnpjCpfContador.Text = boletim.CpfCnpjContadorFormatado;
            tbxTelContador.Text = boletim.TelefoneContador;
            tbxEmailContador.Text = boletim.EmailContador;
        }
    }
}