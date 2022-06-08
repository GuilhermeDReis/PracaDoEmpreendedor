using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Report.Siatu.Alvara;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedorPreVisualizarAlvara : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(Request.Params["idBoletim"]) ||
                String.IsNullOrEmpty(Request.Params["ehMei"]) ||
                String.IsNullOrEmpty(Request.Params["idPessoaCarac"]) ||
                String.IsNullOrEmpty(Request.Params["idNatJurid"]))
                throw new Exception("Parâmetros de URL inválidos!!!");

            var idBoletim = Convert.ToInt32(Request.Params["idBoletim"]);
            var ehMei = Convert.ToBoolean(Convert.ToInt32(Request.Params["ehMei"]));
            var idPessoaCaracteristica = Convert.ToInt32(Request.Params["idPessoaCarac"]);
            var idNaturezaJuridica = Convert.ToInt32(Request.Params["idNatJurid"]);

            int? idTituloAlvara = null;
            int aux = 0;

            if (!String.IsNullOrEmpty(Request.Params["idTitAlv"]) && int.TryParse(Request.Params["idTitAlv"], out aux))
                idTituloAlvara = Convert.ToInt32(Request.Params["idTitAlv"]);

            var boletimInformacao = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);

            var exercicio = DateTime.Now.Year;

            if (boletimInformacao.TipoServico != BcBoletimTipoServico.Inclusao && DateTime.Now.Month <= 4)
                exercicio -= 1;

            var alvaraPreVisualizacao = new AlvaraPreVisualizacaoBicim(boletimInformacao, exercicio, ehMei, idPessoaCaracteristica, idNaturezaJuridica, idTituloAlvara);

            alvaraPreVisualizacao.CreateDocument();

            var memoryStream = new MemoryStream();
            alvaraPreVisualizacao.ExportToPdf(memoryStream);

            byte[] alvaraPDF = memoryStream.ToArray();

            memoryStream.Flush();
            memoryStream.Close();

            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=PRÉ-Alvará-" + boletimInformacao.RazaoSocial.ToUpper().Replace(" ", "_") + ".pdf");
            Response.AddHeader("Content-Length", alvaraPDF.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(alvaraPDF);
            Response.End();
        }
    }
}