using FEESC.Framework;
using FEESC.Model;
using FEESC.Model.BLL;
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
    public partial class AlvaraLocalizFuncNovo : DevExpress.XtraReports.UI.XtraReport
    {
        public int IdLancamento { get; set; }
        public ViPessoaPfPjSiatuCDL Pessoa { get; set; }
        private bool EhAlvaraProvisorio { get; set; }
        private int Exercicio;//Exercício passado no construtor padrão

        public AlvaraLocalizFuncNovo()
        {
            InitializeComponent();
        }

        public AlvaraLocalizFuncNovo(int exercicio)
        {
            InitializeComponent();
            Exercicio = exercicio;
        }

        public AlvaraLocalizFuncNovo(int exercicio, BcBoletimInformacaoCDL bcBoletimInformacao)
        {
            InitializeComponent();
            Exercicio = exercicio;

            if (bcBoletimInformacao.TipoServico == BcBoletimTipoServico.AlterEnderecoEAtividade ||
                bcBoletimInformacao.TipoServico == BcBoletimTipoServico.Metragem ||
                bcBoletimInformacao.TipoServico == BcBoletimTipoServico.Inclusao)
                AdicionarAreasAdicionaisPorBoletim(bcBoletimInformacao);
        }

        private void AdicionarAreasAdicionaisPorPessoaPjContribuinte(int idPessoaPjContribuinte)
        {
            #region Modificado pra sempre usar a informação declarada no pf_contribuinte - chamado 4185
            //var questoes = Singleton<PessoaQuestEstacionamentoBLL>.Instance.RetornaPessoaQuestsPorIdPjContribuinte(idPessoaPjContribuinte);

            //if (questoes.Count > 0)
            //{
            //    AlterarVisibilidadeQuestoesEstacionamento(false); //deixar sempre visible = false; chamado-1806

            //    questoes = questoes.OrderBy(item => item.PerguntaSomatoria).ToList();

            //    foreach (var questao in questoes)
            //    {
            //        //NÃO É MAIS UTILIZADO CHAMADO - 1806
            //        //var texto = questao.Pergunta + ": " + questao.Resposta;
            //        //txtQuestEstacionamento.Text += texto.ToUpper() + " m²" + "\n";

            //        if (questao.PerguntaSomatoria)
            //            lblAreaUtilizada.Text = questao.Resposta;
            //    }
            //}
            //else
            //{
            //    lblAreaUtilizada.Text = Convert.ToString(Singleton<PessoaPjContribuinteBLL>.Instance.RetornaAreaUtilizadaPorIdPessoa(idPessoaPjContribuinte));
            //}
            #endregion

            lblAreaUtilizada.Text = Convert.ToString(Singleton<PessoaPjContribuinteBLL>.Instance.RetornaAreaUtilizadaPorIdPessoa(idPessoaPjContribuinte));

        }

        private void AdicionarAreasAdicionaisPorBoletim(BcBoletimInformacaoCDL bcBoletimInformacao)
        {
            var idSefaz = bcBoletimInformacao.Consulta.Sefaz.Id;

            var respostas = Singleton<CaRespostaEstacionamentoBLL>.Instance.RetornaRespostasPorIdCaSefaz(idSefaz);

            if (respostas.Count > 0)
                AlterarVisibilidadeQuestoesEstacionamento(false); //deixar sempre visible = false; chamado-1806'
            else
                return;

            var idsQuestoes = respostas.Select(item => item.IdCaQuestionarioEstac).Distinct().ToList<int>();

            var questoes = new List<CaQuestionarioEstacionamentoCDL>();

            foreach (var idQuestao in idsQuestoes)
                questoes.Add(Singleton<CaQuestionarioEstacionamentoBLL>.Instance.SelectByKey(idQuestao));

            foreach (var questao in questoes)
            {
                var resposta = respostas.Where(item => item.IdCaQuestionarioEstac == questao.Id).ToList()[0];

                if (Singleton<CaQuestionarioEstacionamentoBLL>.Instance.VerificaSePerguntaEhSomatoria(questao.Id))
                {
                    lblAreaUtilizada.Text = resposta.Resposta;
                }
                //else   // NÃO UTILIZA MAIS  -  CHAMADO-1806
                //{
                //    var texto = questao.DescricaoPergunta + ": " + resposta.Resposta;
                //    txtQuestEstacionamento.Text += texto.ToUpper() + " m² \n";
                //}
            }
        }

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

        //private void Alvara_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        //{   
        //    AlterarVisibilidadeQuestoesEstacionamento(false);

        //    IList<Hashtable> atividades = new List<Hashtable>();

        //    lblDataDeEmissao.Text = String.Format(lblDataDeEmissao.Text, DateTime.Now.ToString(@"dd/MM/yyyy"));

        //    var contribuinte = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(Pessoa.Id);

        //    if (contribuinte.TipoAlvara.HasValue && contribuinte.TipoAlvara.Value == 0)
        //        CriarComoAlvaraProvisorio();

        //    if (contribuinte.IdTituloAlvara.HasValue)
        //    {
        //        var tituloAlvara = Singleton<TituloAlvaraBLL>.Instance.SelectByKey(contribuinte.IdTituloAlvara.Value);
        //        if (tituloAlvara != null)
        //            lblTitulo.Text = tituloAlvara.Descricao;
        //    }

        //    if (Pessoa == null)
        //        Pessoa = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento).Pessoa;

        //    var pessoaEhMei = Singleton<PessoaPjContribuinteBLL>.Instance.VerificaSePessoaEhMei(Pessoa.Id);

        //    if (pessoaEhMei)
        //    {
        //        atividades = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaInformacoesAlvaraAtividadeEconomicaPorContribuinteMEI(Pessoa.Id, Pessoa.Cmc);
        //    }
        //    else
        //    {
        //        atividades = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaInformacoesAlvaraAtividadeEconomicaPorContribuinte(Pessoa.Id);
        //    }

        //    /*if (pessoaEhMei)
        //    {
        //        if (DateTime.Now > new DateTime(DateTime.Now.Year, 4, 30))
        //            Exercicio = DateTime.Now.Year;
        //        else
        //            Exercicio = DateTime.Now.Year - 1;
        //    }*/

        //    if (Pessoa != null)
        //    {
        //        var atos = Singleton<AtoBLL>.Instance.RetornaAtosContribuinte(Pessoa.Id);
        //        string htmlAtvPrim = string.Empty;
        //        var htmlAtvSec = new StringBuilder();

        //        if (!contribuinte.IdTituloAlvara.HasValue && atos != null && atos.Any())
        //            lblTitulo.Text = "DE INSTALAÇÃO E LOCALIZAÇÃO";

        //        if (atividades != null)
        //        {
        //            int idCnaePrimario = 0;

        //            var atividadesDoAlvara = new AtividadesDoAlvara(atividades, pessoaEhMei);

        //            //foreach (var item in atividades)
        //            //{
        //            //    atividadesDoAlvara.CnaePrimario = item["PRIMARIO"].Equals("S") || item["PRIMARIO"].Equals("1");
        //            //    atividadesDoAlvara.IdCnae=Convert.ToInt32(item["CNAE_ID"]);
        //            //    //var ehCnaePrimario = item["PRIMARIO"].Equals("S") || item["PRIMARIO"].Equals("1");

        //            //    //int idCnae = Convert.ToInt32(item["CNAE_ID"]);

        //            //    //var descricaoCnaeMei = "";

        //            //    if (pessoaEhMei)
        //            //    {
        //            //        if (!ehCnaePrimario && idCnaePrimario == idCnae)
        //            //        {
        //            //            descricaoCnaeMei = item["DESCRICAOMEI"].ToString(); //Singleton<CaAtividadeMeiBLL>.Instance.RetornaDescricaoCnaeMeiPorCmcIdAtividadeEconCnae(idCnae, Pessoa.Cmc);
        //            //            if (!String.IsNullOrEmpty(descricaoCnaeMei))
        //            //                descricaoCnaeMei = "MEI: " + descricaoCnaeMei + "<br/>";
        //            //        }
        //            //        else
        //            //        {
        //            //            descricaoCnaeMei = item["DESCRICAOMEI"].ToString(); // Singleton<CaAtividadeMeiBLL>.Instance.RetornaDescricaoCnaeMeiPorIdAtividadeEconCnae(idCnae, Pessoa.Id);
        //            //            if (!String.IsNullOrEmpty(descricaoCnaeMei))
        //            //                descricaoCnaeMei = "MEI: " + descricaoCnaeMei + "<br/>";
        //            //        }
        //            //    }

        //            //    var codigoCnaeFormatado = string.Format("{0:0000-0/00}", Convert.ToInt32(item["CNAE_CODIGO"]));

        //            //    var html = string.Format(@"<span style='font-size:8,25pt; font-family: arial'>" + descricaoCnaeMei + "CNAE: {0} - {1}, <b>{2}</b>",
        //            //        codigoCnaeFormatado,
        //            //        item["CNAE_DESCRICAO"],
        //            //        item["ATIVIDADE_AUXILIAR_CODIGO"]);

        //            //    if (item["CNAE_EXECUTA_ATIVIDADE_LOCAL"] != null && item["CNAE_EXECUTA_ATIVIDADE_LOCAL"].Equals("1"))
        //            //        html += ", Executa atividade no cliente";

        //            //    if (atos != null)
        //            //        foreach (var ato in atos.Where(x => x.CnaeId == idCnae))
        //            //            html += string.Format("<br/>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp Ato: {0}", ato.CodigoDesc);

        //            //    html += @"</span>";

        //            //    if (ehCnaePrimario)
        //            //    {
        //            //        idCnaePrimario = idCnae;
        //            //        htmlAtvPrim = html;
        //            //    }
        //            //    else
        //            //    {
        //            //        if (htmlAtvSec.Length > 0)
        //            //            htmlAtvSec.Append("<br/>");

        //            //        htmlAtvSec.Append(html);
        //            //    }
        //            //}
        //            htmlAtvPrim = (atividadesDoAlvara.AtividadePrimaria.ToHtml());
        //            htmlAtvSec.Append(atividadesDoAlvara.AtividadeSecundaria.ToHtml());
        //        }

        //        if (IdLancamento != 0)
        //        {
        //            var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);

        //            if (EhAlvaraProvisorio)
        //            {
        //                xrLValidade.Text = Pessoa.DataAbertura != null ? Pessoa.DataAbertura.AddDays(180).ToString("dd/MM/yyyy") : DateTime.Now.AddDays(180).ToString("dd/MM/yyyy");
        //                xrLexercicio.Text = Convert.ToString(DateTime.Parse(xrLValidade.Text).Year);
        //            }
        //            else
        //            {
        //                xrLValidade.Text = "30/04/" + (lancamento.Exercicio + 1).ToString();
        //                if (String.IsNullOrEmpty(xrLexercicio.Text))
        //                    xrLexercicio.Text = lancamento.Exercicio.ToString();
        //            }

        //            //var parcela = Singleton<ViParcelaCarneBLL>.Instance.GetParcelaZeroOuUmPaga(lancamento.Id);
        //            //xrDataPagamento.Text = parcela.DataPagamento.ToString("dd/MM/yyyy");

        //            if (lancamento.Tributo.EhDividaAtiva)
        //            {
        //                var dataPagamento = Singleton<ArrecadacaoBLL>.Instance.GetDataPagamentoUltimaArrecadacaoGuiaPorLancamento(lancamento.Id);

        //                if (!dataPagamento.HasValue)
        //                    dataPagamento = Singleton<ArrecadacaoBLL>.Instance.GetDataUltimaPagamentoArrecadacaoParcelaDAPorLancamento(lancamento.Id);

        //                xrDataPagamento.Text = dataPagamento.Value.ToString("dd/MM/yyyy");
        //            }
        //            else
        //            {
        //                ViParcelaCarneCDL parc = Singleton<ViParcelaCarneBLL>.Instance.GetParcelaZeroOuUmPaga(lancamento.Id);
        //                xrDataPagamento.Text = parc.DataPagamento.ToString("dd/MM/yyyy");
        //            }
        //        }
        //        else
        //        {
        //            if (pessoaEhMei || Singleton<IsencaoBLL>.Instance.VerificarSePessoaEhIsentaDaTaxaDoAlvara(Pessoa.Id, Exercicio != 0 ? Exercicio : DateTime.Now.Year))
        //                xrDataPagamento.Text = "ISENTO";

        //            if (EhAlvaraProvisorio)
        //            {
        //                DateTime anoValidade = DateTime.Now;
        //                xrLValidade.Text = anoValidade != null ? anoValidade.AddDays(180).ToString("dd/MM/yyyy") : DateTime.Now.AddDays(180).ToString("dd/MM/yyyy");
        //                xrLexercicio.Text = Convert.ToString(DateTime.Parse(xrLValidade.Text).Year);//Foi alterado para seguir o mesmo padrão do siatu chamado/1754
        //            }
        //            else
        //            {
        //                xrLValidade.Text = "30/04/" + (Exercicio + 1).ToString();
        //                if (String.IsNullOrEmpty(xrLexercicio.Text))
        //                    xrLexercicio.Text = Exercicio.ToString();
        //            }
        //        }

        //        xrAtvPrimaria.Html = htmlAtvPrim;
        //        xrAtvSecuntadarias.Html = htmlAtvSec.ToString();
        //        xrlConcedido.Text += Pessoa.Nome.ToUpper();
        //        xrlEndEstabelecimento.Text = Pessoa.EnderecoFisico;
        //        xrCMC.Text = Pessoa.Cmc;
        //        xrlCNPJ.Text = Pessoa.CpfCnpj;
        //        xrLInicioAtv.Text = Pessoa.DataAbertura.ToString("dd/MM/yyyy");

        //        if (contribuinte.IdNaturezaJuridica.HasValue)
        //        {
        //            var naturezaJuridica = Singleton<PessoaNaturezaJuridicaBLL>.Instance.SelectByKey(contribuinte.IdNaturezaJuridica.Value);
        //            xrNaturezaJuridica.Text = string.Format("{0} - {1}", naturezaJuridica.Codigo, naturezaJuridica.Descricao);
        //        }

        //        if (contribuinte.IdPessoaCaracteristica.HasValue)
        //            xrTipoEmpresa.Text = Singleton<PessoaCaracteristicaBLL>.Instance.SelectByKey(contribuinte.IdPessoaCaracteristica.Value).Descricao;


        //        if (!string.IsNullOrWhiteSpace(contribuinte.EhMei) && contribuinte.EhMei.Equals("S"))
        //            xrRegimeTributacao.Text += "MEI";

        //        if (!string.IsNullOrWhiteSpace(contribuinte.EhSimplesNacional) && contribuinte.EhSimplesNacional.Equals("S"))
        //            if (xrRegimeTributacao.Text.Any())
        //                xrRegimeTributacao.Text += " / Simples Nacional";
        //            else
        //                xrRegimeTributacao.Text += "Simples Nacional";

        //        if (!xrRegimeTributacao.Text.Any())
        //            xrRegimeTributacao.Text = "Normal";
        //    }

        //    var codBanco = Singleton<PessoaLancamentoAlvaraBLL>.Instance.RetornaCodAlvara(Pessoa.IdPessoa, int.Parse(xrLexercicio.Text));

        //    if (codBanco != "")
        //    {
        //        xrCodValida.Text = codBanco.ToString().ToUpper();
        //    }
        //    else
        //    {
        //        PessoaLancamentoAlvaraCDL par = new PessoaLancamentoAlvaraCDL();

        //        if (IdLancamento != 0)
        //        {
        //            par.IdLancamento = IdLancamento;
        //            LancamentoCDL l = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);
        //            par.Exercicio = l.Exercicio;
        //        }
        //        else
        //        {
        //            par.IdLancamento = 0;
        //            par.Exercicio = DateTime.Now.Year;
        //        }

        //        par.IdPessoa = Pessoa.IdPessoa;
        //        par.CodigoValidacao = UcriptPessoa(par.IdPessoa.ToString()) + UcriptExercicio(par.Exercicio.ToString()).ToUpper();

        //        Singleton<PessoaLancamentoAlvaraBLL>.Instance.Insert(par);

        //        xrCodValida.Text = par.CodigoValidacao;
        //    }

        //    if (string.IsNullOrEmpty(lblAreaUtilizada.Text))
        //    {
        //        AdicionarAreasAdicionaisPorPessoaPjContribuinte(Pessoa.Id);
        //    }
        //}

        private string RetornaDataValidade(bool mei, bool necessitaLicenciamentos, bool alvaraProvisorio, int exercicio, DateTime dataAberturaDaempresa)
        {
            var retorno = string.Empty;

            if (mei && necessitaLicenciamentos && dataAberturaDaempresa >= new DateTime(2020, 08, 19))
            {
                retorno = DateTime.Now.AddDays(120).ToString("dd/MM/yyyy");
            }
            else
            {
                if (EhAlvaraProvisorio)
                    retorno = DateTime.Now.AddDays(180).ToString("dd/MM/yyyy");
                else
                    retorno = "30/04/" + (exercicio + 1).ToString();
            }

            return retorno;
        }

        private void Alvara_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var contribuinte = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(Pessoa.Id);

            var pessoaEhMei = Singleton<PessoaPjContribuinteBLL>.Instance.VerificaSePessoaEhMei(Pessoa.Id);

            bool necessitaLicenciamentos = false;

            if (contribuinte.TipoAlvara.HasValue && contribuinte.TipoAlvara.Value == 0)
                CriarComoAlvaraProvisorio();

            if (contribuinte.IdTituloAlvara.HasValue)
            {
                var tituloAlvara = Singleton<TituloAlvaraBLL>.Instance.SelectByKey(contribuinte.IdTituloAlvara.Value);
                if (tituloAlvara != null)
                    lblTitulo.Text = tituloAlvara.Descricao;
            }

            if (Pessoa == null)
                Pessoa = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento).Pessoa;

            if (Pessoa != null)
            {
                var atividades = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaInformacoesAlvaraAtividadeEconomicaPorContribuinte(Pessoa.Id);
                //var atos = Singleton<AtoBLL>.Instance.RetornaAtosContribuinte(Pessoa.Id);
                string htmlAtvPrim = string.Empty;
                var htmlAtvSec = new StringBuilder();

                if (atividades != null)
                {
                    // CHAMADO - 3734 TESTAR VISIVEL PARA MEI

                    int idCnaePrimario = 0;

                    foreach (var item in atividades)
                    {
                        var ehCnaePrimario = item["PRIMARIO"].Equals("S");

                        var EAouSEDE = item["ATIVIDADE_AUXILIAR_CODIGO"];

                        int idCnae = Convert.ToInt32(item["CNAE_ID"]);

                        IList<Hashtable> retornoCnaeMei = new List<Hashtable>();

                        var descricaoCnaeMei = string.Empty;

                        if (pessoaEhMei)
                        {
                            if (!ehCnaePrimario && idCnaePrimario == idCnae)
                            {
                                retornoCnaeMei = Singleton<CaAtividadeMeiBLL>.Instance.RetornaDescricaoCnaeMeiPorCmcIdAtividadeEconCnae(idCnae, Pessoa.Cmc);

                                if (retornoCnaeMei != null)
                                {
                                    foreach (var cm in retornoCnaeMei)
                                    {
                                        // concatenar a descricao mei
                                        descricaoCnaeMei += string.Format("{0} / ", cm["DESCRICAO"]);
                                        //pegar os ids dos meis
                                        var cnaemei = Singleton<CaCnaeMeiBLL>.Instance.RetornaCnaeMeiPorIdCnaeTODOS(idCnae, cm["ID"].ToString());

                                        ///depois criar uma lista para inserir estas infos e concatenar para se precisar jogar no relatorio
                                        var info = Singleton<PlanilhaCnaeMeiBLL>.Instance.RetornaPorIdCnaeMEi(cnaemei.Id).FirstOrDefault();
                                        if ((info != null && info.VISA != null && info.VISA.Equals("PCR")) && !info.EA.Contains("S"))
                                        {
                                            necessitaLicenciamentos = true;
                                        }
                                    }

                                    descricaoCnaeMei += string.Format("#");

                                    if (!String.IsNullOrEmpty(descricaoCnaeMei))
                                        descricaoCnaeMei = "MEI: " + descricaoCnaeMei.Replace("/ #", "") + "<br/>";
                                }

                            }
                            else
                            {
                                retornoCnaeMei = Singleton<CaAtividadeMeiBLL>.Instance.RetornaDescricaoCnaeMeiPorIdAtividadeEconCnae(idCnae, Pessoa.Id);
                                if (retornoCnaeMei != null)
                                {
                                    foreach (var cm in retornoCnaeMei)
                                    {
                                        // concatenar a descricao mei
                                        descricaoCnaeMei += string.Format("{0} / ", cm["DESCRICAO"]);
                                        //pegar os ids dos meis
                                        var cnaemei = Singleton<CaCnaeMeiBLL>.Instance.RetornaCnaeMeiPorIdCnaeTODOS(idCnae, cm["ID"].ToString());

                                        ///depois criar uma lista para inserir estas infos e concatenar para se precisar jogar no relatorio
                                        FEESC.Model.CDL.Cartografia.Importacoes.PlanilhaCnaeMeiCDL info = null;
                                        if (cnaemei != null)
                                            info = Singleton<PlanilhaCnaeMeiBLL>.Instance.RetornaPorIdCnaeMEi(cnaemei.Id).FirstOrDefault();
                                       
                                        if ((info != null && info.VISA != null && info.VISA.Equals("PCR") && EAouSEDE.Equals("SD")) && !info.EA.Contains("S"))
                                        {
                                            necessitaLicenciamentos = true;
                                        }
                                    }
                                }

                                descricaoCnaeMei += string.Format("#");

                                if (!String.IsNullOrEmpty(descricaoCnaeMei))
                                    descricaoCnaeMei = "MEI: " + descricaoCnaeMei.Replace("/ #", "") + "<br/>";
                            }
                        }

                        var codigoCnaeFormatado = string.Format("{0:0000-0/00}", Convert.ToInt32(item["CNAE_CODIGO"]));
                        var html = string.Format(@"<span style='font-size:8,25pt; font-family: arial'>" + descricaoCnaeMei + "CNAE: {0} - {1}, <b>{2}</b>",
                            codigoCnaeFormatado,
                            item["CNAE_DESCRICAO"],
                            item["ATIVIDADE_AUXILIAR_CODIGO"]);

                        if (item["CNAE_EXECUTA_ATIVIDADE_LOCAL"] != null && item["CNAE_EXECUTA_ATIVIDADE_LOCAL"].Equals("1"))
                            html += ", Executa atividade no cliente";

                        //if (atos != null)
                        //    foreach (var ato in atos.Where(x => x.CnaeId == idCnae))
                        //        html += string.Format("<br/>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp Ato: {0}", ato.CodigoDesc);

                        html += @"</span>";

                        if (ehCnaePrimario)
                        {
                            idCnaePrimario = idCnae;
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


                // FAZER VERIFICAÇÃO DOS LICENCIAMENTOS
                if (!contribuinte.IdTituloAlvara.HasValue && necessitaLicenciamentos)
                    lblTitulo.Text = "DE INSTALAÇÃO E LOCALIZAÇÃO";

                if (IdLancamento != 0)
                {
                    var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);

                    if (String.IsNullOrEmpty(xrLexercicio.Text))
                        xrLexercicio.Text = lancamento.Exercicio.ToString();

                    //data de Validade
                    //xrLValidade.Text = RetornaDataValidade(pessoaEhMei, EhAlvaraProvisorio, lancamento.Exercicio);
                    xrRichText4.Text = RetornaDataValidade(pessoaEhMei, necessitaLicenciamentos, EhAlvaraProvisorio, lancamento.Exercicio, Pessoa.DataAbertura);

                    //var parcela = Singleton<ViParcelaCarneBLL>.Instance.GetParcelaZeroOuUmPaga(lancamento.Id);
                    //xrDataPagamento.Text = parcela.DataPagamento.ToString("dd/MM/yyyy");

                    if (lancamento.Tributo.EhDividaAtiva)
                    {
                        var dataPagamento = Singleton<ArrecadacaoBLL>.Instance.GetDataPagamentoUltimaArrecadacaoGuiaPorLancamento(lancamento.Id);

                        if (!dataPagamento.HasValue)
                            dataPagamento = Singleton<ArrecadacaoBLL>.Instance.GetDataUltimaPagamentoArrecadacaoParcelaDAPorLancamento(lancamento.Id);

                        xrDataPagamento.Text = dataPagamento.Value.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ViParcelaCarneCDL parc = Singleton<ViParcelaCarneBLL>.Instance.GetParcelaZeroOuUmPaga(lancamento.Id);
                        xrDataPagamento.Text = parc.DataPagamento.ToString("dd/MM/yyyy");
                    }
                }
                else
                {
                    if (pessoaEhMei ||
                        Singleton<IsencaoBLL>.Instance.VerificarSePessoaEhIsentaDaTaxaDoAlvara(Pessoa.Id, Exercicio != 0 ? Exercicio : DateTime.Now.Year))
                        xrDataPagamento.Text = "ISENTO";

                    if (String.IsNullOrEmpty(xrLexercicio.Text))
                        xrLexercicio.Text = Exercicio.ToString();

                    //data de Validade
                    xrRichText4.Text = RetornaDataValidade(pessoaEhMei, necessitaLicenciamentos, EhAlvaraProvisorio, Exercicio, Pessoa.DataAbertura);
                }

                xrAtvPrimaria.Html = htmlAtvPrim;
                xrAtvSecuntadarias.Html = htmlAtvSec.ToString();
                xrlConcedido.Text += Pessoa.Nome.ToUpper();
                xrlEndEstabelecimento.Text = Pessoa.EnderecoFisico;
                xrCMC.Text = Pessoa.Cmc;
                xrlCNPJ.Text = Pessoa.CpfCnpj;
                xrLInicioAtv.Text = Pessoa.DataAbertura.ToString("dd/MM/yyyy");
                //Data de emissão
                //lblDataDeEmissao.Text = String.Format(lblDataDeEmissao.Text, DateTime.Now.ToString(@"dd/MM/yyyy"));
                xrRichText2.Text = DateTime.Now.ToString(@"dd/MM/yyyy");

                if (contribuinte.IdNaturezaJuridica.HasValue)
                {
                    var naturezaJuridica = Singleton<PessoaNaturezaJuridicaBLL>.Instance.SelectByKey(contribuinte.IdNaturezaJuridica.Value);
                    xrNaturezaJuridica.Text = string.Format("{0} - {1}", naturezaJuridica.Codigo, naturezaJuridica.Descricao);
                }

                if (contribuinte.IdPessoaCaracteristica.HasValue)
                    xrTipoEmpresa.Text = Singleton<PessoaCaracteristicaBLL>.Instance.SelectByKey(contribuinte.IdPessoaCaracteristica.Value).Descricao;


                if (!string.IsNullOrWhiteSpace(contribuinte.EhMei) && contribuinte.EhMei.Equals("S"))
                    xrRegimeTributacao.Text += "MEI";

                if (!string.IsNullOrWhiteSpace(contribuinte.EhSimplesNacional) && contribuinte.EhSimplesNacional.Equals("S"))
                    if (xrRegimeTributacao.Text.Any())
                        xrRegimeTributacao.Text += " / Simples Nacional";
                    else
                        xrRegimeTributacao.Text += "Simples Nacional";

                if (!xrRegimeTributacao.Text.Any())
                    xrRegimeTributacao.Text = "Normal";
            }

            var codBanco = Singleton<PessoaLancamentoAlvaraBLL>.Instance.RetornaCodAlvara(Pessoa.IdPessoa, int.Parse(xrLexercicio.Text));

            if (codBanco != "")
            {
                xrCodValida.Text = codBanco.ToString().ToUpper();
            }
            else
            {
                PessoaLancamentoAlvaraCDL par = new PessoaLancamentoAlvaraCDL();

                if (IdLancamento != 0)
                {
                    par.IdLancamento = IdLancamento;
                    LancamentoCDL l = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);
                    par.Exercicio = l.Exercicio;
                }
                else
                {
                    par.IdLancamento = 0;
                    par.Exercicio = DateTime.Now.Year;
                }

                par.IdPessoa = Pessoa.IdPessoa;
                par.CodigoValidacao = UcriptPessoa(par.IdPessoa.ToString()) + UcriptExercicio(par.Exercicio.ToString()).ToUpper();

                Singleton<PessoaLancamentoAlvaraBLL>.Instance.Insert(par);

                xrCodValida.Text = par.CodigoValidacao;
            }

            //AdicionarQuestoesDeEstacionamentoPorPessoaPjContribuinte(Pessoa.Id);
            if (string.IsNullOrEmpty(lblAreaUtilizada.Text))
            {
                AdicionarAreasAdicionaisPorPessoaPjContribuinte(Pessoa.Id);
            }
        }


        public void CriarComoAlvaraProvisorio()
        {
            EhAlvaraProvisorio = true;
            var marca = this.Watermark;
            //marca.Image = Properties.Resources.ImagemAlvaraProvisorio;
            marca.ImageAlign = ContentAlignment.TopCenter;
            marca.ImageTransparency = 90;
        }
    }
}