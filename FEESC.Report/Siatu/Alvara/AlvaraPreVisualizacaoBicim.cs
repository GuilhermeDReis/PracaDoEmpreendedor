using FEESC.Framework;
using FEESC.Model.BLL.Cartografia;
using FEESC.Model.BLL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.SiatuWeb;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace FEESC.Report.Siatu.Alvara
{
    public partial class AlvaraPreVisualizacaoBicim : DevExpress.XtraReports.UI.XtraReport
    {
        private BcBoletimInformacaoCDL BcBoletimInformacao;
        private int Exercicio;
        private bool EhMei;
        private int IdPessoaCaracteristica;
        private int IdNaturezaJuridica;
        private int? IdTituloAlvara;
        private string AreaUtilizada;

        private AlvaraPreVisualizacaoBicim()
        {
            InitializeComponent();
        }

        public AlvaraPreVisualizacaoBicim(BcBoletimInformacaoCDL bcBoletimInformacao, int exercicio, bool ehMei, int idPessoaCaracteristica, int idNaturezaJuridica, int? idTituloAlvara)
        {
            if (bcBoletimInformacao == null)
                throw new Exception("O parâmetro bcBoletimInformacao não pode ser nulo!");

            InitializeComponent();

            if (exercicio != 0)
                Exercicio = exercicio;
            else
                Exercicio = DateTime.Now.Year;

            EhMei = ehMei;
            IdPessoaCaracteristica = idPessoaCaracteristica;
            IdNaturezaJuridica = idNaturezaJuridica;
            BcBoletimInformacao = bcBoletimInformacao;

            IdTituloAlvara = idTituloAlvara;

            if (idTituloAlvara.HasValue)
            {
                var tituloAlvara = Singleton<TituloAlvaraBLL>.Instance.SelectByKey(idTituloAlvara.Value);
                if (tituloAlvara != null)
                    lblTitulo.Text = tituloAlvara.Descricao;

            }

            AlterarVisibilidadeQuestoesEstacionamento(false); //deixar sempre visible = false; chamado-1806

            //AdicionarQuestoesDeEstacionamentoPorBoletim(bcBoletimInformacao);
           AreaUtilizada =  RetornaAreaUtilizada(bcBoletimInformacao);
        }

        private string RetornaAreaUtilizada(BcBoletimInformacaoCDL bcBoletimInformacao)
        {
            var idSefaz = bcBoletimInformacao.Consulta.Sefaz.Id;

            string retorno = string.Empty;

            var respostas = Singleton<CaRespostaEstacionamentoBLL>.Instance.RetornaRespostasPorIdCaSefaz(idSefaz);

            if (respostas.Count == 0)
            {
                 var pessoa = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaContribuintePorCmc(BcBoletimInformacao.Cmc);
                 
                return RetornaAreaUtilizada(pessoa.Id);
            }

            var idsQuestoes = respostas.Select(item => item.IdCaQuestionarioEstac).Distinct().ToList<int>();

            var questoes = new List<CaQuestionarioEstacionamentoCDL>();

            foreach (var idQuestao in idsQuestoes)
                questoes.Add(Singleton<CaQuestionarioEstacionamentoBLL>.Instance.SelectByKey(idQuestao));

            foreach (var questao in questoes)
            {
                var resposta = respostas.Where(item => item.IdCaQuestionarioEstac == questao.Id).ToList()[0];

                if (Singleton<CaQuestionarioEstacionamentoBLL>.Instance.VerificaSePerguntaEhSomatoria(questao.Id))
                {
                    retorno = resposta.Resposta.ToString();
                }               
            }

            return retorno;
        }


        private string RetornaAreaUtilizada(int idPessoaPjContribuinte)
        {
            string retorno = string.Empty;

            var questoes = Singleton<PessoaQuestEstacionamentoBLL>.Instance.RetornaPessoaQuestsPorIdPjContribuinte(idPessoaPjContribuinte);
            
            if (questoes.Count > 0)
            {
                //AlterarVisibilidadeQuestoesEstacionamento(false); //deixar sempre "visible = false"; chamado-1806

                questoes = questoes.OrderBy(item => item.PerguntaSomatoria).ToList();

                foreach (var questao in questoes)
                {
                    if (questao.PerguntaSomatoria)
                        retorno = questao.Resposta.ToString();
                }
            }
            else
            {
                retorno = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaAreaUtilizadaPorIdPessoa(idPessoaPjContribuinte).ToString();
            }

            return retorno;
        }

        //private void AdicionarQuestoesDeEstacionamentoPorBoletim(BcBoletimInformacaoCDL bcBoletimInformacao)
        //{
        //    var idSefaz = bcBoletimInformacao.Consulta.Sefaz.Id;

        //    var respostas = Singleton<CaRespostaEstacionamentoBLL>.Instance.RetornaRespostasPorIdCaSefaz(idSefaz);

        //    AlterarVisibilidadeQuestoesEstacionamento(false); //deixar sempre visible = false; chamado-1806

        //    if (respostas.Count == 0)
        //    {
        //        return;
        //    }

        //    //if (respostas.Count > 0)
        //    //    AlterarVisibilidadeQuestoesEstacionamento(false); //deixar sempre visible = false; chamado-1806
        //    //else
        //    //    return;

        //    var idsQuestoes = respostas.Select(item => item.IdCaQuestionarioEstac).Distinct().ToList<int>();

        //    var questoes = new List<CaQuestionarioEstacionamentoCDL>();

        //    foreach (var idQuestao in idsQuestoes)
        //        questoes.Add(Singleton<CaQuestionarioEstacionamentoBLL>.Instance.SelectByKey(idQuestao));

        //    foreach (var questao in questoes)
        //    {
        //        var resposta = respostas.Where(item => item.IdCaQuestionarioEstac == questao.Id).ToList()[0];

        //        if (Singleton<CaQuestionarioEstacionamentoBLL>.Instance.VerificaSePerguntaEhSomatoria(questao.Id))
        //        {
        //            lblAreaUtilizada.Text = resposta.Resposta;
        //        }
        //        else
        //        {
        //            var texto = questao.DescricaoPergunta + ": " + resposta.Resposta;
        //            txtQuestEstacionamento.Text += texto.ToUpper() + " m² \n";
        //        }
        //    }
        //}

        public void AlterarVisibilidadeQuestoesEstacionamento(bool visible)
        {
            rowQuestEstacionamento.Visible = visible;
            lblQuestEstacionamento.Visible = visible;
            txtQuestEstacionamento.Visible = visible;
        }

        public static string UcriptExercicio(string exercicio)
        {
            using (System.Security.Cryptography.MD5 md5Hash = System.Security.Cryptography.MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(exercicio));

                StringBuilder sBuilder = new StringBuilder();

                for (int i = 0; i < 2; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }

                return sBuilder.ToString();
            }
        }

        public static string UcriptPessoa(string codigo)
        {
            using (System.Security.Cryptography.MD5 md5Hash = System.Security.Cryptography.MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(codigo));

                StringBuilder sBuilder = new StringBuilder();

                for (int i = 0; i < 5; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }

                return sBuilder.ToString();
            }
        }

        private void Alvara_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

            lblAreaUtilizada.Text = AreaUtilizada;
            lblDataDeEmissao.Text = String.Format(lblDataDeEmissao.Text, DateTime.Now.ToString(@"dd/MM/yyyy"));

            IList<Hashtable> atividades = null;

            if (BcBoletimInformacao.Consulta != null)
                atividades = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaCnaesPreVisualizacaoAlvaraBicim(BcBoletimInformacao.Id, BcBoletimInformacao.Consulta.Id);
            else
                atividades = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaInformacoesAlvaraAtividadeEconomicaPorCmcContribuinte(BcBoletimInformacao.Cmc);

            IList<AtoCDL> atos = new List<AtoCDL>();

            if (BcBoletimInformacao.Consulta != null)
                atos = Singleton<AtoBLL>.Instance.RetornaAtosPorIdConsultaBoletimInformacao(BcBoletimInformacao.Consulta.Id);
            else
                atos = Singleton<AtoBLL>.Instance.RetornaAtosContribuintePorCmc(BcBoletimInformacao.Cmc);

            string htmlAtvPrim = string.Empty;
            var htmlAtvSec = new StringBuilder();

            if (!IdTituloAlvara.HasValue && atos != null && atos.Any())
                lblTitulo.Text = "DE INSTALAÇÃO E LOCALIZAÇÃO";

            if (atividades != null)
            {
                foreach (var item in atividades)
                {
                    int idCnae = Convert.ToInt32(item["CNAE_ID"]);

                    var descricaoCnaeMei = "";

                    if (EhMei)
                    {
                        if (BcBoletimInformacao.Consulta != null)
                            descricaoCnaeMei = Singleton<CaAtividadeMeiBLL>.Instance.RetornaDescricaoCnaeMeiPorIdAtividadeEconCnaeIdSefaz(idCnae, BcBoletimInformacao.Consulta.Sefaz.Id);
                        else
                            descricaoCnaeMei = Singleton<CaAtividadeMeiBLL>.Instance.RetornaDescricaoCnaeMeiPorIdAtividadeEconCnaeECmc(idCnae, BcBoletimInformacao.Cmc);

                        if (!String.IsNullOrEmpty(descricaoCnaeMei))
                            descricaoCnaeMei = "MEI: " + descricaoCnaeMei + "<br/>";
                    }

                    var codigoCnaeFormatado = string.Format("{0:0000-0/00}", Convert.ToInt32(item["CNAE_CODIGO"]));
                    var html = string.Format(@"<span style='font-size:8,25pt; font-family: arial'>" + descricaoCnaeMei + "CNAE: {0} - {1}, <b>{2}</b>",
                        codigoCnaeFormatado,
                        item["CNAE_DESCRICAO"],
                        item["ATIVIDADE_AUXILIAR_CODIGO"]);

                    if (item["CNAE_EXECUTA_ATIVIDADE_LOCAL"] != null && item["CNAE_EXECUTA_ATIVIDADE_LOCAL"].Equals("1"))
                        html += ", Executa atividade no cliente";

                    if (atos != null)
                        foreach (var ato in atos.Where(x => x.CnaeId == idCnae))
                            html += string.Format("<br/>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp Ato: {0}", ato.CodigoDesc);

                    html += @"</span>";

                    if (item["PRIMARIO"].Equals("1") || item["PRIMARIO"].Equals("S"))
                    {
                        htmlAtvPrim = html;
                    }
                    else
                    {
                        if (htmlAtvSec.Length > 0)
                            htmlAtvSec.Append("<br/>");

                        htmlAtvSec.Append(html);
                    }
                }
            }

            if (EhMei ||
                (BcBoletimInformacao.TipoServico != BcBoletimTipoServico.Inclusao &&
                Singleton<IsencaoBLL>.Instance.VerificarSePessoaEhIsentaDaTaxaDoAlvaraPorCmc(BcBoletimInformacao.Cmc, Exercicio)))
                xrDataPagamento.Text = "ISENTO";

            xrLexercicio.Text = Exercicio.ToString();

            xrLValidade.Text = "30/04/" + (Exercicio + 1);

            xrAtvPrimaria.Html = htmlAtvPrim;
            xrAtvSecuntadarias.Html = htmlAtvSec.ToString();
            xrlConcedido.Text += BcBoletimInformacao.RazaoSocial.ToUpper();
            xrlEndEstabelecimento.Text = Singleton<BcBoletimInformacaoBLL>.Instance.RetornaEnderecoCompletoDoBoletim(BcBoletimInformacao);
            xrCMC.Text = BcBoletimInformacao.Cmc;
            xrlCNPJ.Text = Convert.ToUInt64(BcBoletimInformacao.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            xrLInicioAtv.Text = BcBoletimInformacao.DataAbertura.ToString("dd/MM/yyyy");

            if (EhMei)
                xrRegimeTributacao.Text += "MEI";

            if (BcBoletimInformacao.TipoServico == BcBoletimTipoServico.Inclusao)
                if (xrRegimeTributacao.Text.Any())
                    xrRegimeTributacao.Text += " / Simples Nacional";
                else
                    xrRegimeTributacao.Text += "Simples Nacional";

            if (!xrRegimeTributacao.Text.Any())
                xrRegimeTributacao.Text = "Normal";

            var naturezaJuridica = Singleton<PessoaNaturezaJuridicaBLL>.Instance.SelectByKey(IdNaturezaJuridica);
            if (naturezaJuridica != null)
                xrNaturezaJuridica.Text = string.Format("{0} - {1}", naturezaJuridica.Codigo, naturezaJuridica.Descricao);

            var pessoaCaracteristica = Singleton<PessoaCaracteristicaBLL>.Instance.SelectByKey(IdPessoaCaracteristica);
            if (pessoaCaracteristica != null)
                xrTipoEmpresa.Text = pessoaCaracteristica.Descricao;

            if (BcBoletimInformacao.TipoServico != BcBoletimTipoServico.Inclusao)
            {
                var codBanco = Singleton<PessoaLancamentoAlvaraBLL>.Instance.RetornaCodAlvaraPorCmcDaPessoa(BcBoletimInformacao.Cmc, int.Parse(xrLexercicio.Text));

                if (!String.IsNullOrEmpty(codBanco))
                    xrCodValida.Text = codBanco.ToString().ToUpper();

            }
            
            //var pessoa = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaContribuintePorCmc(BcBoletimInformacao.Cmc);
            
            //AdicionarAreasAdicionaisPorPessoaPjContribuinte(pessoa.Id);
        }

       

    }
}
