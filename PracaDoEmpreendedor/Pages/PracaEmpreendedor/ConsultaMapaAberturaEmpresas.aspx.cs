using DevExpress.Web;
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
    public partial class ConsultaMapaAberturaEmpresas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("E-MAILS DAS EMPRESAS CONTRIBUINTES");
        }

        protected void callbackPanelMapa_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            List<BcBoletimTipoServico> tiposDeServico = null;

            if (!rdbListTipoServico.Items.FindByValue(0).Selected)
            {
                tiposDeServico = new List<BcBoletimTipoServico>();

                var tiposDeServicoSelecionados = rdbListTipoServico.SelectedItems.Cast<ListEditItem>();

                foreach (var tipoDeServico in tiposDeServicoSelecionados)
                    tiposDeServico.Add((BcBoletimTipoServico)Convert.ToInt32(tipoDeServico.Value));

            }

            bool ehMe = false, ehMei = false;

            if (!rdbListTipoEmpresa.Items.FindByValue(0).Selected)
            {
                ehMei = rdbListTipoEmpresa.Items.FindByValue(1).Selected;
                ehMe = rdbListTipoEmpresa.Items.FindByValue(2).Selected;
            }

            hfListaContribuintes.Set("lista", Singleton<BcBoletimInformacaoBLL>.Instance.RetornaStringContribuintesParaMapaGoogle(tiposDeServico, ehMe, ehMei, dateEditInicio.Date, dateEditFim.Date));
        }

        protected void dateEditFim_Init(object sender, EventArgs e)
        {
            dateEditFim.Date = DateTime.Now;
        }

        protected void dateEditInicio_Init(object sender, EventArgs e)
        {
            dateEditInicio.MaxDate = DateTime.Now;
            dateEditInicio.Date = DateTime.Now.AddDays(-30);
        }
    }
}