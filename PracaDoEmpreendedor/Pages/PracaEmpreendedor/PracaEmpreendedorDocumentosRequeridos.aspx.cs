using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedorDocumentosRequeridos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("DOCUMENTOS REQUERIDOS");
        }

        protected void gridDocsRequeridos_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var idDocumento = e.NewValues["Documento.Id"];
            e.NewValues.Remove("Documento.Id");
            e.NewValues.Add("Documento", Singleton<DocumentoBLL>.Instance.SelectByKey(idDocumento));
            e.NewValues.Add("Baixa", false);
        }

        protected void gridDocsRequeridos_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            var idDocumento = e.NewValues["Documento.Id"];
            e.NewValues.Remove("Documento.Id");
            e.OldValues.Remove("Documento.Id");
            e.NewValues.Add("Documento", Singleton<DocumentoBLL>.Instance.SelectByKey(idDocumento));
            e.NewValues.Add("Baixa", false);
        }

        protected void gridDocumentos_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            e.NewValues.Add("Aplicacao", 1);
            e.NewValues.Add("Fisico", false);
        }

        protected void gridDocumentos_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            e.NewValues.Add("Aplicacao", 1);
            e.NewValues.Add("Fisico", false);
        }

        protected void gridBoletinsBaixa_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var idDocumento = e.NewValues["Documento.Id"];
            e.NewValues.Remove("Documento.Id");
            e.NewValues.Add("Documento", Singleton<DocumentoBLL>.Instance.SelectByKey(idDocumento));
            e.NewValues.Add("Tipo", 1);
            e.NewValues.Add("Baixa", true);
        }

        protected void gridBoletinsBaixa_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            var idDocumento = e.NewValues["Documento.Id"];
            e.NewValues.Remove("Documento.Id");
            e.OldValues.Remove("Documento.Id");
            e.NewValues.Add("Documento", Singleton<DocumentoBLL>.Instance.SelectByKey(idDocumento));
            e.NewValues.Add("Tipo", 1);
            e.NewValues.Add("Baixa", true);
        }
    }
}