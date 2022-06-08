using DevExpress.Export;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.BLL.PracaEmpreendedor;
using System.Linq;
using System.Web.Script.Serialization;
using Newtonsoft.Json;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.Estatisticas
{
    public partial class ControleAdministrativo : System.Web.UI.Page
    {
        public IList<EstatisticaAdmPracaEmpreendedor> Lista { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("CONTROLE ADMINISTRATIVO");
            CarregaListaParaComboUsuarios();
            CarregaListaComboStatus();
        }

        private void CarregaListaParaComboUsuarios()
        {
            var usuarios = Singleton<UsuarioBLL>.Instance.RetornaUsuarioParaCombobox();

            string json = JsonConvert.SerializeObject(usuarios.Reverse());
            hfusuario.Set("jsonUsuario", json);
        }
        private void CarregaListaComboStatus()
        {
            var listaStatus = RetornaListaStatusProcessoBicimaraCOMBO();

            string json = JsonConvert.SerializeObject(listaStatus);
            hfusuario.Set("jsonStatusProcesso", json);
        }

        private IList<object> RetornaListaStatusProcessoBicimaraCOMBO()
        {
            var obj = new List<object>();
            var i = 0;
            obj.Add(new { NOME = "TODOS", ID = i });

            foreach (var e in Enum.GetValues(typeof(EnumBcBoletimStatus)))
            {
                var en = (EnumBcBoletimStatus)e;
                obj.Add(new { NOME = en.GetStringValue(), ID = (int)en });
            }

            return obj;
        }



        private void CarregaLista(string dataini, string datafim, string situacao, string idUsuario)
        {
            var l = Singleton<BcBoletimInformacaoBLL>.Instance.RetornaEstatisticasPorUsuario(dataini, datafim, situacao, idUsuario).Select(x => new EstatisticaAdmPracaEmpreendedor
            {
                Id = Convert.ToInt32(x["ID_USUARIO"]),
                Nome = Convert.ToString(x["N"]),
                QuantidadeProcessos = Convert.ToInt32(x["Q"])
            });

            Lista = l.ToList();
        }

        private void CarregaGrid()
        {
            gridResultado.DataSource = Lista;
            gridResultado.DataBind();
        }

        protected void gridResultado_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            //DS: DEserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();
            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameters);
            var inicio = dict["Dataini"] == null ? new DateTime(1900, 01, 01).ToString() : dict["Dataini"];
            var fim = dict["Datafim"] == null ? new DateTime(1900, 01, 01).ToString() : dict["Datafim"];
            var situacao = dict["Situacao"] == null ? "" : dict["Situacao"];
            var idUsuario = dict["IdUsuario"] == null ? "" : dict["IdUsuario"];

            CarregaLista(inicio.ToString(), fim.ToString(), situacao.ToString(), idUsuario.ToString());
            CarregaGrid();
        }

        protected void callbackPanelFiltrar_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {

        }
    }

        public class EstatisticaAdmPracaEmpreendedor
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public int QuantidadeProcessos { get; set; }
        }
}