using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedorAnaliseDocumento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("INFORMAÇÕES DO BICIM");

            var idBoletim = RetornarIdBoletim();
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Convert.ToInt32(idBoletim));
            CarregarInformacoesBoletim(boletim);

            ASPxPageControl1.ClientSideEvents.ActiveTabChanged = @"
            function (s, e) {
                if (s.GetActiveTabIndex() == 1) {
                    AtualizarHistoricoDeDocumentos(" + RetornarIdBoletim() + @");
                }
            }";
        }

        public int RetornarIdBoletim()
        {
            var idBoletim = Request.Params["b"];
            if (string.IsNullOrEmpty(idBoletim))
                return -1;
            
            return Convert.ToInt32(idBoletim);
        }

        public int RetornarIdAnaliseDocumentacao()
        {
            var idAnalise = Request.Params["ad"];
            if (string.IsNullOrEmpty(idAnalise))
                return -1;

            return Convert.ToInt32(idAnalise);
        }

        private void CarregarInformacoesBoletim(BcBoletimInformacaoCDL boletim)
        {
            UCInfoBoletim.Carregar(boletim);
            UCContador.Carregar(boletim);
            UCEncerrarAnaliseBoletim.Carregar(boletim);
        }
    }
}