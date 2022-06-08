using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl
{
    public partial class UCBoletimSocios : System.Web.UI.UserControl
    {
        public PracaEmpreendedorAnaliseDocumento Pagina { get { return Page as PracaEmpreendedorAnaliseDocumento; } }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void odsSocios_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idBoletimInformacao"] = Pagina.RetornarIdBoletim();
        }

        protected void gvSocios_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("PARTICIPACAO"))
            {
                var participacao = Convert.ToDouble(gvSocios.GetRowValues(e.ListSourceRowIndex, "Participacao"));
                e.Value = participacao + "%";
            }
        }
    }
}