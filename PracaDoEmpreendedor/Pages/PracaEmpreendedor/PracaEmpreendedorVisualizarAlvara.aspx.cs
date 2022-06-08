using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Report.Siatu.Alvara;
using PracaDoEmpreendedor.WSEmissaoAlvara;
//using PracaDoEmpreendedor.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedorVisualizarAlvara : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var cmc = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["cmc"]);
            var alvaraProvisorio = Convert.ToBoolean(Request.Params["prov"]);

            var idBcBoletim = Convert.ToInt32(Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idBcBoletim"]));

            var cmcEncrypt = Singleton<ClassUCrypt>.Instance.Encrypt(cmc);

            var pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaPorCmc(cmc);

            int idLancamento = 0;
            if (pessoa.SituacaoAlvara.Contains("INSCRITO DE OFÍCIO"))
            {
                var ultimoLancamentoAlvara = Singleton<LancamentoBLL>.Instance.RetornaUltimoLancamentoEmitidoPorIdTributoIdPessoaIdOrigemLanc(3, pessoa.Id, 1);

                if (ultimoLancamentoAlvara != null)
                    idLancamento = ultimoLancamentoAlvara.Id;
                else
                {
                    var exception = new InvalidOperationException(string.Format("Não foi possível gerar o alvará para o contribuinte CMC: {0}, pois não existe lançamentos referentes.", pessoa.Cmc));

                    var token = Global.Log(exception);
                    throw exception;
                }
            }

            var service = new Alvara();

            byte[] content = null;
            //SIMULAÇÂO de como é emitido no siatu para mei
            if (alvaraProvisorio)
            {
                content = service.EmitirAlvaraProvisorioPorPessoaEExercicio(pessoa.Id, null, null, null, 2, DateTime.Now.Year);
            }
            else
            {
                content = service.EmitirAlvaraPorPessoaEExercicio(pessoa.Id, null, null, null, 2, DateTime.Now.Year);
            }
            //SIMULAÇÂO de como é emitido no siatu para mei
            //byte[] content = service.EmitirAlvaraProvisorioPorPessoaEExercicio(pessoa.Id, null, null, null, 2, DateTime.Now.Year);
            //byte[] content = service.EmitirAlvaraPorBoletim(pessoa.Id, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id, null, null, 2, idLancamento, alvaraProvisorio, idBcBoletim);
            //byte[] content = service.EmitirAlvaraPorPessoaEExercicio(pessoa.Id, null,null,null,2,2019);
            

            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Alvará-" + pessoa.Nome.Replace(" ", "_") + ".pdf");
            Response.AddHeader("Content-Length", content.Length + "");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(content);
            Response.End();
        }
    }
}