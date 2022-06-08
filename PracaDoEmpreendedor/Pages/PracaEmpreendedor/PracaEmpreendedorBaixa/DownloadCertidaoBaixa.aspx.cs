using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Framework;
using FEESC.Report.BICIM;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.PracaEmpreendedor;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class DownloadCertidaoBaixa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var cmc = Request.Params["cmc"];

            var pessoaPjContribuinte = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaContribuintePorCmc(cmc);

            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            var certidaoDeBaixa = new CertidaoDeBaixaDeInscMunicipal(pessoaPjContribuinte, trans);

            var mem = new MemoryStream();

            certidaoDeBaixa.ExportToPdf(mem);

            var nomeEmpresa = pessoaPjContribuinte.Nome.Contains(" ") ? pessoaPjContribuinte.Nome.Replace(" ", "_") : pessoaPjContribuinte.Nome;

            var nomeArquivo = string.Format("Certidao_de_Baixa_{0}.PDF", nomeEmpresa);


            BaixarCertidao(nomeArquivo, mem.ToArray());

        }

        private void BaixarCertidao(string fileName, byte[] certidao)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.AddHeader("Content-Length", certidao.Length.ToString());
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(certidao);
            Response.End();
        }
    }
}