using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa
{
    public partial class UCContador : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(BcBoletimInformacaoCDL boletim)
        {
            tbxNome.Text = boletim.NomeContador;
            tbxCpfCnpj.Text = boletim.CpfCnpjContadorFormatado;
            tbxEmail.Text = boletim.EmailContador;
            tbxTelefone.Text = boletim.TelefoneContador;
        }
    }
}