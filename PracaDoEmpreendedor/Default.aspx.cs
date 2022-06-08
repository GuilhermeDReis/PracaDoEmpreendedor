using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL;
using FEESC.Model.BLL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace PracaDoEmpreendedor
{
    public partial class Default : System.Web.UI.Page
    {

        //public int QuantBoletinsAguardandoAnaliseSemAnalista { get; set; }
        //public int QuantBoletinsAguardandoAnaliseDoUsuarioLogado { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            #region Horario de Férias

            //DS: Configurações de FERIAS
            var listaConfiguracoes = CarregaDoxmlConfiguracoesPorPeriodo();

            foreach (var conf in listaConfiguracoes)
            {
                if (conf.NomeConfig.Equals("HorarioFerias"))
                {
                    if (VerificaData(conf.DataSaida, conf.DataVolta))
                    {
                        Response.Redirect(conf.Pagina.ToString());
                        return;
                    }
                }
            }
            #endregion

            var textInfo = new CultureInfo("pt-BR", false).TextInfo;
            lblNomePessoaLogada.Text = "Olá " + textInfo.ToTitleCase(Global.UsuarioLogado.Nome.ToLower());

            DefineLabelsBoletinsParaAnalise();
        }

        public void DefineLabelsBoletinsParaAnalise()
        {
            var quantBoletinsAguardAnaliseSemAnalista = Singleton<BcBoletimInformacaoBLL>.Instance.RetornaQuantidadeDeBoletinsAguardAnaliseESemResponsavel();

            if (quantBoletinsAguardAnaliseSemAnalista == 0)
                hlNovosBoletinsAnalise.Text = "Não existe nenhum novo boletim para análise";
            else
            {
                if (quantBoletinsAguardAnaliseSemAnalista == 1)
                    hlNovosBoletinsAnalise.Text = "Existe 1 novo boletim para análise";
                else
                    hlNovosBoletinsAnalise.Text = "Existem " + quantBoletinsAguardAnaliseSemAnalista + " novos boletins para análise";
            }

            var quantBoletimAguardAnaliseDoUsuarioLogado = Singleton<BcBoletimInformacaoBLL>.Instance.RetornaQuantidadeDeBoletinsAguardandoAnalisePorUsuario(Global.UsuarioLogado.Id);

            if (quantBoletimAguardAnaliseDoUsuarioLogado == 0)
                hlBoletinsParaAnalise.Text = "Você não tem nenhum boletim aguardando análise";
            else
            {
                if (quantBoletimAguardAnaliseDoUsuarioLogado == 1)
                    hlBoletinsParaAnalise.Text = "Existe 1 boletim aguardando sua análise";
                else
                    hlBoletinsParaAnalise.Text = "Existem " + quantBoletimAguardAnaliseDoUsuarioLogado + " boletins aguardando sua análise";
            }
        }



        public bool VerificaData(DateTime dataSaida, DateTime dataVolta)
        {
            var retorno = false;

            if (DateTime.Now >= dataSaida && DateTime.Now < dataVolta)
            {
                retorno = true;
            }

            return retorno;
        }

        private IEnumerable<PreConfiguracaoXml> CarregaDoxmlConfiguracoesPorPeriodo()
        {
            //IList<string> ListaMenusInativos = new List<string>();
            List<PreConfiguracaoXml> listaConfiguracoesXml = new List<PreConfiguracaoXml>();

            XDocument xmlDoc = XDocument.Load(Server.MapPath("~/pre_configuracoes.xml"), LoadOptions.PreserveWhitespace);
            if (xmlDoc != null)
            {
                XElement elmMenu = xmlDoc.Element("Configuracoes");
                if (elmMenu != null && elmMenu.HasElements)
                {
                    foreach (XElement elmTitulo in elmMenu.Elements("Tipo"))
                    {
                        try
                        {
                            if (elmTitulo.Attribute("Configuracao").Value == "HorarioFerias" && elmTitulo.Attribute("Sistema").Value == "Praca")
                            {
                                foreach (XElement elmSubTitulo in elmTitulo.Elements("Acao"))
                                {
                                    if (!string.IsNullOrEmpty(elmSubTitulo.Attribute("dataSaida").Value) && !string.IsNullOrEmpty(elmSubTitulo.Attribute("dataVolta").Value))
                                    {
                                        var dataSaida = Convert.ToDateTime(elmSubTitulo.Attribute("dataSaida").Value);
                                        var dataVolta = Convert.ToDateTime(elmSubTitulo.Attribute("dataVolta").Value);
                                        var pagina = elmSubTitulo.Attribute("pagina").Value;

                                        listaConfiguracoesXml.Add(new PreConfiguracaoXml(elmTitulo.Attribute("Configuracao").Value, dataSaida, dataVolta, pagina));
                                    }
                                }
                            }
                        }
                        catch { continue; }
                    }
                }
            }
            return listaConfiguracoesXml;
        }

    }

    public class PreConfiguracaoXml
    {
        public string NomeConfig { get; set; }
        public DateTime DataSaida { get; set; }
        public DateTime DataVolta { get; set; }
        public string Pagina { get; set; }

        public PreConfiguracaoXml(string nomeConfig, DateTime dataSaida, DateTime dataVolta, string pagina)
        {
            NomeConfig = nomeConfig;
            DataSaida = dataSaida;
            DataVolta = dataVolta;
            Pagina = pagina;
        }
    }
}