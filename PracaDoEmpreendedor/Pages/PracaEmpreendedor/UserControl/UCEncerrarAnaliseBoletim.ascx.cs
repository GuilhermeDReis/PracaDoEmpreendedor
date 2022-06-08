using CodigoDeBarras;
using DevExpress.Web;
using DevExpress.XtraReports.UI;
using FEESC.Componentes.Generico;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL.Faema;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Regin.Retorno;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.SiatuWeb;
using FEESC.Model.Commands.Input.IntegracaoRegin;
using FEESC.Model.Commands.Output;
using FEESC.Model.Enums;
using FEESC.Model.Handlers;
using FEESC.Model.Interfaces.Commands;
using FEESC.Report.Siatu.Alvara;
using FEESC.Report.Siatu.Boleto;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NHibernate;
using PracaDoEmpreendedor.Pages.Siatu;
using PracaDoEmpreendedor.WSEmissaoAlvara;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl
{
    public partial class UCEncerrarAnaliseBoletim : System.Web.UI.UserControl
    {
        private PracaEmpreendedorAnaliseDocumento Pagina { get { return Page as PracaEmpreendedorAnaliseDocumento; } }

        private AmbienteDePublicacao Publicacao;

        protected void Page_Load(object sender, EventArgs e)
        {
            Publicacao = AmbientePublicacao.VerificaAmbientePublicacao();

            var analise = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(Pagina.RetornarIdBoletim());

            btPreVisualizarAlvara.ClientSideEvents.Click = btPreVisualizarAlvara.ClientSideEvents.Click.Replace("//replace", "idBoletim = " + Pagina.RetornarIdBoletim() + ";");

            lblAnaliseEncerrada.ClientVisible = analise.DataConclusao.HasValue;
            ASPxButton1.ClientEnabled = !analise.DataConclusao.HasValue;
            btVisualizarAlvara.ClientVisible = analise.DataConclusao.HasValue && analise.Deferido == BcAnaliseDocumentacaoDeferido.Deferido;

            var tipoServ = analise.BoletimInformacao.TipoServico;

            if (tipoServ != BcBoletimTipoServico.Inclusao && tipoServ != BcBoletimTipoServico.Exclusao)
            {
                var empresaEstaInscEmOficio =
                    Singleton<PessoaPjContribuinteBLL>.Instance.VerificaSePessoaEstaInscritaEmOficio(analise.BoletimInformacao.CpfCnpj);

                if (empresaEstaInscEmOficio)
                {
                    btVisualizarAlvara.ClientSideEvents.Click = @"
                    function(s, e) { 
                        ApresentarMensagemPopup('A empresa " + analise.BoletimInformacao.RazaoSocial + @" está inscrita em ofício', 'Aviso', 400, 'aviso'); 
                    }";
                }
            }

            ConfigurarRadioButtonDefIndefParecerFinal();
        }


        public void Carregar(BcBoletimInformacaoCDL boletim)
        {
            if (boletim.TipoServico != BcBoletimTipoServico.Inclusao)
            {
                var pessoaDoBoletim = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(boletim.Cmc);

                //cbPorteEmpresa.SelectedIndex = VerificaPorte();

                cbxEhME.Checked = pessoaDoBoletim.EhMe.HasValue && pessoaDoBoletim.EhMe.Value.Equals('S');
            }
        }

        //private int VerificaPorte()
        //{
        //    var retorno = -1;

        //    if (!cbxEhMei.Checked && !cbxEhME.Checked)
        //        retorno = -1;

        //    if (cbxEhMei.Checked)
        //        retorno = 0;

        //    if (cbxEhME.Checked)
        //        retorno = 1;

        //    return retorno;
        //}

        private void ConfigurarRadioButtonDefIndefParecerFinal()
        {
            var jsSelectIndexChanged = @"function(s, e) {
                                            if (s.GetValue() == '3' && memoParecer.GetText() == '') {
                                                memoParecer.SetText(textIndeferido);
                                            } else if (s.GetValue() == '2' && (memoParecer.GetText() == '' || memoParecer.GetText() == textIndeferido)) {
                                                memoParecer.SetText('');
                                            }
                                        }";

            rblDeferido.ClientSideEvents.SelectedIndexChanged = jsSelectIndexChanged;
        }

        protected void cbVerifcarPodeEncerar_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var idBoletim = Pagina.RetornarIdBoletim();

            var resultado = Singleton<BcBoletimDocumentoBLL>.Instance.VerificarSePodeEncerrarAnalise(idBoletim);

            switch (resultado.Resultado)
            {
                case BcBoletimDocumentoBLL.RetornoVerificarEncerrar.Situacao.AguardandoAnalise:
                    {
                        e.Result = "analise";
                        return;
                    }
                case BcBoletimDocumentoBLL.RetornoVerificarEncerrar.Situacao.Deferido:
                    {
                        e.Result = "deferido";
                        break;
                    }
                case BcBoletimDocumentoBLL.RetornoVerificarEncerrar.Situacao.Indeferido:
                    {
                        e.Result = "indeferido";
                        break;
                    }
            }

            var textoPadraoParaMemo = "Observe o parecer técnico informado para cada documento anexo.";

            var listaDeParecer = Singleton<BcBoletimDocumentoUploadBLL>.Instance.RetornaParecerDeDocsIndeferidos(Pagina.RetornarIdBoletim());

            if (listaDeParecer != null && listaDeParecer.Count > 0)
                e.Result += "&" + String.Join("\r\n", listaDeParecer);
            else
                e.Result += "&" + textoPadraoParaMemo;
        }

        protected void btAbrirPopupCadastramentoDeDados_Click(object sender, EventArgs e)
        {
            EncerrarAnalise();
        }

        protected void btEncerrarAnalise_Click(object sender, EventArgs e)
        {
            EncerrarAnalise();
        }

        private void EncerrarAnalise()
        {
            ICommandResult resultadoatualizacao = new RegistraAnaliseReginCommandResult(false, string.Empty, string.Empty, null);
            ICommandResult resultadoFinalizaProcesso = new RegistraAnaliseReginCommandResult(false, string.Empty, string.Empty, null); ;

            //REFATORAR ESTE MÉTODO , SEPARAR OS IFs DE TIPO DE SERVIÇO POR METODOS PARA NAO FICAR TAO GRANDE E FACILITAR NA MANUTENÇÃO.
            //Se possível implementar boletimDeInformação com polimorfismo e herança.

            var trans = Singleton<BcAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
            var idBoletim = Pagina.RetornarIdBoletim();
            var analise = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(idBoletim);
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletim);
            RetornoMensagemEmail mensagemRetorno = new RetornoMensagemEmail();

            var idPjContribuinte = "Não foi gerado ID, boletim foi indeferido, ou erro durante a execução do tipo de serviço";

            try
            {
                analise.DataConclusao = DateTime.Now;
                analise.Deferido = (BcAnaliseDocumentacaoDeferido)Convert.ToInt32(rblDeferido.Value);
                analise.Parecer = memoParecer.Text;

                Singleton<BcAnaliseDocumentacaoBLL>.Instance.Update(analise);

                PessoaPjContribuinteCDL pessoaPjContrib = null;

                int? idAtivEconomica = null;
                int? idAtivTributacao = null;
                char? regimeEmpresarial = null;
                int? idPessoaCaracters = null;
                char ehMe = cbxEhME.Checked ? 'S' : 'N';


                //Inserir ou atualizar pessoa no BICIM se a análise for deferida (OC - 691). Aqui também é gerado o CMC
                if (analise.Deferido == BcAnaliseDocumentacaoDeferido.Deferido)
                {
                    idAtivEconomica = Convert.ToInt32(gridLkpAtivEconomica.Value);
                    idAtivTributacao = Convert.ToInt32(gridLkpAtivTributacao.Value);
                    var idNaturezaJurd = Convert.ToInt32(gridLkpNaturezaJuridica.Value);
                    var alvaraProvisorio = cbxAlvaraProvisorio.Checked;
                    var ehMei = cbxEhMei.Checked;
                    regimeEmpresarial = Convert.ToChar(cbxRegimeEmpresarial.Value);
                    idPessoaCaracters = Convert.ToInt32(cbxCaracteristica.Value);
                    var porteEmpresa = DefinePorteEmpresa();

                    int? idTituloAlvara = null;
                    if (cbxTituloAlvara.Value != null)
                        idTituloAlvara = Convert.ToInt32(cbxTituloAlvara.Value);

                    #region Chamar serviço

                    switch (boletim.TipoServico)
                    {
                        case BcBoletimTipoServico.Inclusao:
                            {
                                pessoaPjContrib = new PessoaPjContribuinteCDL();
                                Singleton<BcAnaliseDocumentacaoBLL>.Instance.FazerServicoDeInclusao(
                                    boletim,
                                    pessoaPjContrib,
                                    Convert.ToInt32(idAtivEconomica),
                                    Convert.ToInt32(idAtivTributacao),
                                    idNaturezaJurd,
                                    alvaraProvisorio,
                                    ehMei,
                                    Convert.ToString(regimeEmpresarial),
                                    Convert.ToInt32(idPessoaCaracters),
                                    idTituloAlvara,
                                    ehMe,
                                   porteEmpresa,
                                    trans);
                                break;
                            }
                        case BcBoletimTipoServico.AlterEnderecoEAtividade:
                            {
                                pessoaPjContrib = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(boletim.Cmc);
                                Singleton<BcAnaliseDocumentacaoBLL>.Instance.FazerServicoDeAlteracaoDeEnderecoEAtividade(
                                    boletim,
                                    pessoaPjContrib,
                                    Convert.ToInt32(idAtivEconomica),
                                    Convert.ToInt32(idAtivTributacao),
                                    idNaturezaJurd,
                                    alvaraProvisorio,
                                    Convert.ToString(regimeEmpresarial),
                                    Convert.ToInt32(idPessoaCaracters),
                                    idTituloAlvara,
                                    ehMe,
                                    porteEmpresa,
                                    trans);
                                break;
                            }
                        case BcBoletimTipoServico.AlterRazaoSocialESocio:
                            {
                                pessoaPjContrib = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(boletim.Cmc);
                                Singleton<BcAnaliseDocumentacaoBLL>.Instance.FazerServicoDeAlteracaoDeRazaoSocialESocios(
                                    boletim,
                                    pessoaPjContrib,
                                    Convert.ToInt32(idAtivEconomica),
                                    Convert.ToInt32(idAtivTributacao),
                                    idNaturezaJurd,
                                    alvaraProvisorio,
                                    Convert.ToString(regimeEmpresarial),
                                    Convert.ToInt32(idPessoaCaracters),
                                    idTituloAlvara,
                                    ehMe,
                                    porteEmpresa);
                                break;
                            }
                        case BcBoletimTipoServico.Exclusao:
                            {
                                //EM CASO DE EXCLUSÃO, PREENCHER O CAMPO ID_PESSOA_SITUACAO_ALVARA COM ID 8 QUANDO FOR IMPLEMENTAR ESTE CASO DE EXCLUSÃO
                                break;
                            }
                        case BcBoletimTipoServico.Reativacao:
                            {
                                pessoaPjContrib = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(boletim.Cmc);
                                Singleton<BcAnaliseDocumentacaoBLL>.Instance.FazerServicoDeReativacao(
                                    boletim,
                                    pessoaPjContrib,
                                    Convert.ToInt32(idAtivEconomica),
                                    Convert.ToInt32(idAtivTributacao),
                                    idNaturezaJurd,
                                    alvaraProvisorio,
                                    ehMei,
                                    Convert.ToString(regimeEmpresarial),
                                    Convert.ToInt32(idPessoaCaracters),
                                    idTituloAlvara,
                                    ehMe,
                                    porteEmpresa,
                                    trans);
                                break;
                            }
                        case BcBoletimTipoServico.Metragem:
                            {
                                pessoaPjContrib = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(boletim.Cmc);
                                Singleton<BcAnaliseDocumentacaoBLL>.Instance.FazerServicoDeMetragem(boletim, pessoaPjContrib);
                                break;
                            }
                    }

                    #endregion Chamar serviço


                    //Boletim concluído
                    boletim.Status = EnumBcBoletimStatus.EmpreendimentoInscrito;
                    Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);

                    //#################################################################################################################################################
                    // verificar se legalização nao esta nulo, pois mesmo depois da liberação no oficial ainda haverao processos sem legalização regin
                    if (!string.IsNullOrEmpty(boletim.NumeroProtocoloLegalizacao) && boletim.NumeroProtocoloLegalizacao != "0")
                    {
                        //Atualizar analise Legalizacao regin
                        resultadoatualizacao = AtualizaRegistroAnaliseRegin(boletim.NumeroProtocoloLegalizacao, (int)analise.Deferido, analise.Parecer);
                        if (!resultadoatualizacao.Sucesso)
                            throw new Exception(string.Format(@"Não foi possível atualizar analises REGIN: {0}", resultadoatualizacao.MensagemErro));

                        //Encerrar analise REGIN                      
                        resultadoFinalizaProcesso = FinalizaProcessoRegin(boletim.NumeroProtocoloLegalizacao);
                        if (!resultadoFinalizaProcesso.Sucesso)
                            throw new Exception(string.Format(@"Não foi possível finalizar processo REGIN: {0}", resultadoFinalizaProcesso.MensagemErro));
                    }
                    
                    //#################################################################################################################################################

                    #region ServicoVISA
                    if (Publicacao == FEESC.Model.Enums.AmbienteDePublicacao.Orablu)
                    {

                        var json = Singleton<FmAnaliseProcessoBLL>.Instance.jsonIntegracao(boletim.Id, pessoaPjContrib);
                        var tabelaFeescjson = new JsonTableFeescCDL();
                        tabelaFeescjson.Status = "Certo";
                        tabelaFeescjson.json = json;
                        tabelaFeescjson.DataEnvio = DateTime.Now;
                        Singleton<jsonTableFeescBLL>.Instance.Insert(tabelaFeescjson);
                        try
                        {
                            using (var cliente = new HttpClient())
                            {
                                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.blumenau.sc.gov.br/visa/rest/visa/WSEmissaoAlvara");

                                httpWebRequest.ContentType = "application/json";
                                httpWebRequest.Method = "POST";
                                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                                {
                                    JObject objEric = new JObject();
                                    objEric.Add("JSON", json);
                                    streamWriter.Write(objEric);
                                    streamWriter.Flush();
                                    streamWriter.Close();
                                    if (Response.IsClientConnected)
                                    {
                                        tabelaFeescjson.Status = "Enviado";
                                    }
                                    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                                    {
                                        var result = streamReader.ReadToEnd();
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            tabelaFeescjson.MensagemErro = e.ToString();
                        }
                    }
                    #endregion
                }
                else if (analise.Deferido == BcAnaliseDocumentacaoDeferido.Indeferido)
                {
                    boletim.Status = EnumBcBoletimStatus.AguardandoRetificacaoDocumentos;
                    Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);
                }

                if (pessoaPjContrib != null)
                    idPjContribuinte = pessoaPjContrib.Id.ToString();

                #region Registrar LOG

                Singleton<BcLogBicimBLL>.Instance.GravarLogBicim(boletim.Id, idAtivEconomica, idAtivTributacao, idPessoaCaracters, regimeEmpresarial);

                #endregion

                var listAnexosParaEmail = new List<AnexoAnaliseDeferida>();

                if (analise.Deferido == BcAnaliseDocumentacaoDeferido.Deferido && pessoaPjContrib != null)
                {
                    var stream = new MemoryStream();

                    if (pessoaPjContrib.EhMei == null || pessoaPjContrib.EhMei.Equals("N"))
                    {
                        #region Boletos/Taxas

                        var temLancAlvaraParaEsseAno = Singleton<LancamentoBLL>.Instance.VerificaSeLancamentoDeAlvaraJaExiste(pessoaPjContrib.Id, DateTime.Now.Year);

                        if (boletim.TipoServico == BcBoletimTipoServico.Inclusao && !cbxEhME.Checked ||
                            (boletim.TipoServico == BcBoletimTipoServico.Reativacao && !temLancAlvaraParaEsseAno))
                            BoletoInclusao(trans, pessoaPjContrib, listAnexosParaEmail, stream);

                        if (boletim.TipoServico == BcBoletimTipoServico.AlterEnderecoEAtividade ||
                            boletim.TipoServico == BcBoletimTipoServico.AlterRazaoSocialESocio)
                        // || boletim.TipoServico == BcBoletimTipoServico.Metragem retirado devido ao chamado 1781- estava imprimindo boleto  anterior ao gerado com valor da metragem nova.
                        {
                            var lancsDeAlvaraEmAberto = Singleton<LancamentoBLL>.Instance.RetornaLancamentosDeAlvaraEmAbertoPorIdPessoa(pessoaPjContrib.Id, true);

                            if (lancsDeAlvaraEmAberto.Count > 0)
                            {
                                for (int i = 0; i < lancsDeAlvaraEmAberto.Count; i++)
                                    BoletoAlvaraPorLancamento(listAnexosParaEmail, pessoaPjContrib, lancsDeAlvaraEmAberto[i], boletim.TipoServico, trans);

                            }
                        }

                        if (boletim.TipoServico == BcBoletimTipoServico.AlterRazaoSocialESocio ||
                            (boletim.TipoServico == BcBoletimTipoServico.Reativacao && temLancAlvaraParaEsseAno))
                        {
                            var boletoTaxaDiversa = GerarTaxaDiversaQuandoAlteracao(boletim, pessoaPjContrib, trans);

                            var anexoParaEmail = new AnexoAnaliseDeferida();
                            anexoParaEmail.TipoArquivo = EnumEmailBicimTipoArquivo.BoletoTaxaDiversa;
                            anexoParaEmail.Arquivo = boletoTaxaDiversa;

                            listAnexosParaEmail.Add(anexoParaEmail);
                        }

                        if (((boletim.TipoServico == BcBoletimTipoServico.AlterEnderecoEAtividade && !temLancAlvaraParaEsseAno) ||
                            boletim.TipoServico == BcBoletimTipoServico.Metragem) &&
                            (ehMe.Equals('N') || ehMe.Equals('S') && pessoaPjContrib.DataAbertura.AddYears(1) <= DateTime.Now))
                        {
                            var dataVencPrim = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Now);

                            if (Singleton<DocArrecadacaoBLL>.Instance.GetDiffDate(DateTime.Now, dataVencPrim, 5, trans))
                                dataVencPrim = dataVencPrim.AddMonths(1);

                            var usuarioLogado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

                            int idCarne = Singleton<DocArrecadacaoBLL>.Instance.GeraLancamentoMobiliario(
                                pessoaPjContrib.Id,
                                DateTime.Now.Year,
                                DateTime.Now,
                                dataVencPrim,
                                Convert.ToInt32(usuarioLogado.IdUsuarioSiatu),
                                trans);

                            if (idCarne > 0)
                            {
                                var lancamento = Singleton<LancamentoBLL>.Instance.RetornaLancamentoPorIdCarne(idCarne);

                                if (lancamento.ValorLancamento >= 10)
                                {
                                    BoletoAlvaraPorLancamento(listAnexosParaEmail, pessoaPjContrib, lancamento, boletim.TipoServico, trans);
                                }
                                else
                                {
                                    Singleton<LancamentoBLL>.Instance.CancelaLancamentoBICIM(
                                        DateTime.Now,
                                        null,
                                        null,
                                        "Cancelamento feito pelo BICIM pois a taxa é menor que dez reais.",
                                        lancamento.Id,
                                        2,
                                        4,
                                        lancamento.Processo.Id,
                                        Convert.ToInt32(usuarioLogado.IdUsuarioSiatu),
                                        trans);
                                }
                            }
                        }

                        #endregion

                        //Da Commit para que pegue atualizados os dados da variável 'pessoaParaAlvara' corretamente, ou seja, com os dados atualizados, ja que ele é feito a partir de uma VI (qlqr coisa pergunta para o Jesus)
                        trans.Commit();

                        #region Alvarás

                        if (boletim.TipoServico == BcBoletimTipoServico.Inclusao && cbxEhME.Checked ||
                            boletim.TipoServico == BcBoletimTipoServico.AlterEnderecoEAtividade && listAnexosParaEmail.Count(item => item.TipoArquivo == EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv) == 0 ||
                            boletim.TipoServico == BcBoletimTipoServico.AlterRazaoSocialESocio && listAnexosParaEmail.Count(item => item.TipoArquivo == EnumEmailBicimTipoArquivo.Alvara) == 0)
                        {
                            var pessoaParaAlvara = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaPorCmc(boletim.Cmc);

                            int exercicio = 0;

                            if (boletim.TipoServico == BcBoletimTipoServico.Inclusao || DateTime.Now.Month > 4)
                                exercicio = DateTime.Now.Year;
                            else if (DateTime.Now.Month <= 4)
                                exercicio = DateTime.Now.Year - 1;

                            listAnexosParaEmail.Add(AnexarAlvara(exercicio, pessoaParaAlvara));
                            //(Exercicio == DateTime.Now.Year && DateTime.Now.Month <= 4 ? Exercicio : (Exercicio + 1));
                        }

                        if (boletim.TipoServico == BcBoletimTipoServico.Metragem && listAnexosParaEmail.Count(item => item.TipoArquivo == EnumEmailBicimTipoArquivo.BoletoTaxaDiversa) == 0)
                        {
                            var pessoaParaAlvara = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaPorCmc(boletim.Cmc);

                            int exercicio = 0;

                            if (boletim.TipoServico == BcBoletimTipoServico.Inclusao || DateTime.Now.Month > 4)
                                exercicio = DateTime.Now.Year;
                            else if (DateTime.Now.Month <= 4)
                                exercicio = DateTime.Now.Year - 1;

                            //VERIFICAR SE SERA ANEXADO ALVARÁ PARA METRAGEM COM TAXA PAGA.
                            //listAnexosParaEmail.Add(AnexarAlvara(exercicio, pessoaParaAlvara));
                        }

                        #endregion
                    }
                    else
                    {
                        //Da Commit para que pegue atualizados os dados da variável 'pessoaParaAlvara' corretamente, ou seja, com os dados atualizados, ja que ele é feito a partir de uma VI (qlqr coisa pergunta para o Jesus)
                        trans.Commit();

                        var pessoaParaAlvara = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaPorCmc(boletim.Cmc);

                        int exercicio = 0;

                        if (boletim.TipoServico == BcBoletimTipoServico.Inclusao || DateTime.Now.Month > 4)
                            exercicio = DateTime.Now.Year;
                        else if (DateTime.Now.Month <= 4)
                            exercicio = DateTime.Now.Year - 1;

                        listAnexosParaEmail.Add(AnexarAlvara(exercicio, pessoaParaAlvara));
                    }
                }

                if (!trans.WasCommitted)
                    trans.Commit();

                #region Envia email

                if (boletim != null && analise != null)
                {
                    try
                    {
                        if (analise.Deferido == BcAnaliseDocumentacaoDeferido.Indeferido)
                            new EmailPracaEmpreendedor(boletim).EnviaEmailQuandoAnaliseIndeferida();
                        else if (analise.Deferido == BcAnaliseDocumentacaoDeferido.Deferido)
                            new EmailPracaEmpreendedor(boletim).EnviaEmailQuandoAnaliseDeferida(listAnexosParaEmail);
                    }
                    catch (Exception ex)
                    {
                        var tk = Global.Log(string.Format("Erro ao tentar enviar email, id da análise: {0} ", analise.Id.ToString()), ex);

                        mensagemRetorno.Token = tk.Token;
                        mensagemRetorno.MensagemException = ex.Message;
                        mensagemRetorno.MensagemParaUsuario = "houve algum erro no serviço de email durante o envio.";
                    }

                }

                #endregion Envia email

                if (mensagemRetorno != null)
                {
                    var msg = string.Format("Análise concluida com sucesso, mas {0}, Código do erro: {1}, erro: {2}", mensagemRetorno.MensagemParaUsuario, mensagemRetorno.Token, mensagemRetorno.MensagemException);
                    (Page as PracaEmpreendedorAnaliseDocumento).Master.FPopupMensagem1.ApresentarMensagemPostback(msg, "Envio de Email", 400, FPopupMensagem.TipoMensagemFPopup.Aviso);
                }

                //var parametros = string.Format("?tkn='{0}'&msgexc='{1}'&msg='{2}'", mensagemRetorno.Token, mensagemRetorno.MensagemException, mensagemRetorno.MensagemParaUsuario);
                //Response.Redirect(string.Format("PracaEmpreendedorConsulta.aspx{0}", parametros), false);

                Response.Buffer = true;
                Response.Clear();

                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                Response.BinaryWrite(listAnexosParaEmail[0].Arquivo);

                Response.Flush();
                Response.End();

                //if (boletim.EmiteNotaBlu.HasValue && boletim.EmiteNotaBlu.Value)
                //    popupEmiteNotaBlu.ShowOnPageLoad = true;
                //else
                //Response.Redirect("PracaEmpreendedorConsulta.aspx", false);
            }
            catch (ThreadAbortException)
            {
                //ignorar
            }
            /*catch (EncerrarAnaliseException ex)
            {
                if (!trans.WasCommitted)
                    trans.Rollback();

                Pagina.Master.MostrarAvisoPostback(ex.Message);
            }*/
            catch (Exception ex)
            {
                var idAnalise = string.Empty;

                if (analise != null)
                    idAnalise = analise.Id.ToString();

                var acao = analise.Deferido == BcAnaliseDocumentacaoDeferido.Indeferido ? "Indeferimento" : "Deferimento";

                var mensagem = "Erro ao tentar encerrar uma análise!!! ID do boletim: " + Pagina.RetornarIdBoletim() + ", ID da análise: " + idAnalise + ", tipo de serviço: " + boletim.TipoServicoTexto + ", ID do PJ Contribuinte: " + idPjContribuinte + ", ação: " + acao;
                var token = Global.Log(mensagem, ex);

                string msgExtra = "";

                if (!trans.WasCommitted)
                    trans.Rollback();
                else
                    msgExtra = "Porém a análise foi concluída.";

                //A mensagem extra foi criada por que pode ser que aconteça de a PessoaPjContribuinteCDL ser inserida e a análise seja concluída e a transação comitada
                //porém ter dado algum erro depois do trans.Commit(); então a análise foi concluída, porém ocorreu algum erro após o commit

                Pagina.Master.MostrarAvisoPostback("Ocorreu um erro ao encerrar a análise! " + msgExtra + " Token: " + token.Token);

            }
        }

        public ICommandResult AtualizaRegistroAnaliseRegin(string numeroProtocoloLegalizacao, int situacao, string parecer)
        {
            var handler = Singleton<RegistraAnaliseReginHandler>.Instance;

            var command = new RegistraAnaliseReginCommand(numeroProtocoloLegalizacao);

            command.CodigoArea = 39;
            command.TipoAnalise = FEESC.Model.CDL.Regin.Retorno.TipoAnalise.Legalizacao;
            command.Justificativa = parecer;

            command.StatusAnalise = situacao != (Int32)BcAnaliseDocumentacaoDeferido.Indeferido ?
                                                            EnumStatusAnalise.Deferido :
                                                            EnumStatusAnalise.Indeferido;

            var resultado = handler.HandleAtualizaAnalise(command);

            return resultado;
        }

        public ICommandResult  FinalizaProcessoRegin(string numeroProtocoloLegaliacao)
        {
            var command = new FinalizaProtocoloReginCommand(numeroProtocoloLegaliacao);
            return Singleton<FinalizaProtocoloReginHandler>.Instance.Handle(command);
        }

        private void BoletoAlvaraPorLancamento(List<AnexoAnaliseDeferida> listAnexos, PessoaPjContribuinteCDL pessoa, LancamentoCDL lancamento, BcBoletimTipoServico tipoDeServico, ITransaction trans)
        {
            //void PegarLogo() {
            var paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
            var lg = paransBanco.Banco.Sigla + ".jpg";
            var s = Server.MapPath("~\\Images\\" + lg);
            var fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
            var sr = new BinaryReader(fs);
            var logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));
            //}

            var pessoaLogada = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            //TODO (AQUI PODE SER QUE NÃO RETORNE NENHUMA PARCELA, PODE SER QUE O LANÇAMENTO NÃO SEJA LIGADO A UM CARNE E SIM A UMA GUIA OU A UM DA)

            int? parcela = null;

            DocArrecadacaoCDL docArrecadacao = null;

            if (lancamento.Tributo.Id == 4)//GUIA
            {
                int exercicio = lancamento.Exercicio;
                DateTime dataVencimento = DateTime.Now.Date.AddDays(30);
                if (dataVencimento < new DateTime(exercicio, 4, 30))
                    dataVencimento = new DateTime(exercicio, 4, 30); //a menor data de vencimento deve ser 30 de abril do exercício atual
                else if (dataVencimento.Year > DateTime.Now.Year)
                    dataVencimento = new DateTime(DateTime.Now.Year, 12, 31); //a maior data de vencimento deve ser 31 de dezembro do exercício atual
                else
                    dataVencimento = DateTime.Now.Date.AddDays(30);

                int idGuia = Singleton<DocArrecadacaoBLL>.Instance.InseriGuia(dataVencimento,
                DateTime.Now.Date,
                "EMISSÃO DE " + lancamento.Tributo.Sigla,
                0,
                trans);

                var juros = Singleton<LancamentoBLL>.Instance.GetValorJuroAtualizadoUfir(dataVencimento, new DateTime(lancamento.Exercicio, 1, 1), lancamento.ValorLancamentoUfir);

                //juros = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(juros, DateTime.Now.Year);

                var multa = Singleton<MultaBLL>.Instance.GetMultaDANovo(lancamento.Tributo.Id, new DateTime(lancamento.Exercicio, 1, 1), 0, lancamento.ValorLancamentoUfir);
                var correcao = Singleton<Correcao>.Instance.GetCorrecao(DateTime.Now, new DateTime(lancamento.Exercicio, 1, 1), lancamento.ValorLancamentoUfir);
                var debitoAtualizado = lancamento.ValorLancamentoUfir + multa + juros;
                var reducao = multa * Convert.ToDouble(Singleton<MultaBLL>.Instance.RetornaReducaoMulta(DateTime.Now.Year, lancamento.Tributo.Id, 1));

                var totalReduzido = debitoAtualizado - reducao;

                Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaLancamento(
                    idGuia,
                    100,
                    lancamento.ValorLancamentoUfir,
                    correcao,
                    juros,
                    multa,
                    reducao,
                    totalReduzido,
                    0,
                    lancamento.Id,
                    trans);

                Singleton<DocArrecadacaoBLL>.Instance.AtualizaPercentualGuia(idGuia, trans);

                var idDocArrecadacaoGerado = Convert.ToInt32(
                        Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(
                                               "",
                                               dataVencimento,
                                               idGuia,
                                               lancamento.Tributo.Id,
                                               pessoa.Id,
                                               null,
                                               1,//modalidade
                                               "N",
                                               true,
                                               Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu),
                                               DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO,
                                               0,
                                               trans));

                docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado);
            }
            else if (lancamento.Tributo.Id == 3)
            {
                var parcelasDoUltimoLancAlvara = Singleton<ViParcelaCarneBLL>.Instance.GetParcelasLancamento(lancamento.Id);

                ViParcelaCarneCDL parcelaParaDoc;

                if (parcelasDoUltimoLancAlvara == null || parcelasDoUltimoLancAlvara.Count == 0)
                {
                    parcelaParaDoc = Singleton<ViParcelaCarneBLL>.Instance.RetornarTodasAsParcelasDoLancamento(lancamento.Id)[0];
                    if (parcelaParaDoc.SaldoParcela < 2)
                        return;
                    //throw new EncerrarAnaliseException("O Contribuinte " + pessoa.Nome + " apresenta o lançamento " + lancamento.Id + "/" + lancamento.Exercicio + " em aberto, o total do valor em aberto é: " + string.Format(CultureInfo.GetCultureInfo("pt-BR"), "{0:C}", lancamento.ValorLancamento));
                }
                else
                    parcelaParaDoc = parcelasDoUltimoLancAlvara[0];

                DateTime dataVencimento;
                if (parcelaParaDoc.DataVencimento >= DateTime.Now.Date)
                    dataVencimento = parcelaParaDoc.DataVencimento;
                else
                    dataVencimento = DateTime.Now.AddDays(5);

                docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacaoParcela(
                     parcelaParaDoc.IdLancamento,
                     pessoa.Id,
                     "EMISSÃO ISS ON-LINE",
                     parcelaParaDoc.Id,
                     dataVencimento.ToString("dd/MM/yyyy"),
                     Convert.ToInt32(pessoaLogada.IdUsuarioSiatu),
                     DocArrecadacaoOrigemCDL.ORIGEM_SIATU_WEB);

                parcela = 0;
            }

            //IBoletoFEESC boleto = null;
            //if (paransBanco.Banco.Codigo == "237")
            //    boleto = new Boleto2016();
            //else
            //    boleto = new BoletoNovo();

            //boleto.InserirImagem(logo);
            //boleto.GerarBoleto(paransBanco, lancamento, docArrecadacao, false, parcela);
            //boleto.GetXtraReport().CreateDocument();
            //boleto.GetXtraReport().ExportToPdf(stream);


            byte[] boletoApi = ApiSiatuDocumentos.Instance.RetornaPdfBoleto(new ParametrosGuiaPadraoMaxicredito()
            {
                DocArrecadacao = docArrecadacao,
                IdPessoa = pessoa.Id,
                CpfCnpj = pessoa.CpfCnpj,
                IdTributo = Convert.ToInt32(lancamento.IdTributo)
            });
            var stream = new MemoryStream();
            stream.Read(boletoApi, 0, boletoApi.Length);

            var anexoParaEmail = new AnexoAnaliseDeferida();
            anexoParaEmail.Arquivo = stream.GetBuffer();

            var descricao = string.Format("{0}-{1}-BOLETO-POR-LancamentoPraca.pdf",lancamento.Id, docArrecadacao.Id);

            Singleton<ArquivoBLL>.Instance.Insert(new ArquivoCDL() { Formato = "PDF", Descricao = "BOLETO_PRACA_EMPREENDEDOR.pdf", Arquivo = anexoParaEmail.Arquivo, DataInclusao = DateTime.Now });

            if (tipoDeServico == BcBoletimTipoServico.AlterEnderecoEAtividade)
                anexoParaEmail.TipoArquivo = EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv;
            else if (tipoDeServico == BcBoletimTipoServico.AlterRazaoSocialESocio)
                anexoParaEmail.TipoArquivo = EnumEmailBicimTipoArquivo.Alvara;
            else if (tipoDeServico == BcBoletimTipoServico.Metragem)
                anexoParaEmail.TipoArquivo = EnumEmailBicimTipoArquivo.BoletoMetragem;

            // alteração erro no anexo - chamado 2022052531
            // quando é do tipo EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv, será enviado uma URL no corpo do e-mail, ao invés do pdf anexado
            // quando não for do tipo EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv, anexa os arquivos normalmente
            if (anexoParaEmail.TipoArquivo != EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv || anexoParaEmail.TipoArquivo != EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao)
            {
                listAnexos.Add(anexoParaEmail);
            }
            
            Response.Buffer = true;
            Response.Clear();

            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

            Response.BinaryWrite(boletoApi);

            Response.Flush();

        }

        private void BoletoInclusao(ITransaction trans, PessoaPjContribuinteCDL pessoaPjContrib, List<AnexoAnaliseDeferida> listAnexosParaEmail, MemoryStream stream)
        {
            #region Boleto para inclusão

            var ultimoDiaMes = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Now);
            //Caso seja o ultimo dia do mês, evita que o boleto seja gerado com a data atual.
            if (DateTime.Now.Month != 12)
                if (DateTime.Now.Day == ultimoDiaMes.Day)
                    ultimoDiaMes = Singleton<DocArrecadacaoBLL>.Instance.LastDiaUtilMes(DateTime.Now.AddMonths(1));

            Singleton<LancamentoBLL>.Instance.GeraLancamentoAlvara(DateTime.Now.Year, ultimoDiaMes, DateTime.Now, pessoaPjContrib.Id, trans);
            var listLancamentos = Singleton<LancamentoBLL>.Instance.GetLancamentosISSPessoa(pessoaPjContrib.Id);

            if (listLancamentos != null && listLancamentos.Count > 0)
            {
                var lancamento = listLancamentos[0];

                var parcelas = Singleton<ViParcelaCarneBLL>.Instance.GetParcelasLancamento(lancamento.Id);

                var pessoaLogada = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

                var listDocArrecadacao = new List<DocArrecadacaoCDL>();

                foreach (var parcela in parcelas)
                {
                    listDocArrecadacao.Add(
                        Singleton<DocArrecadacaoBLL>.Instance.EmitiParcelaCarne(
                        Singleton<LancamentoSiatuBLL>.Instance.SelectByKey(lancamento.Id),
                        Singleton<ParcelaBLL>.Instance.SelectByKey(parcela.Id),
                        2,
                        Convert.ToInt32(pessoaLogada.IdUsuarioSiatu),
                        7,
                        trans,
                        false));
                }

                var tributo = Singleton<TributoBLL>.Instance.SelectByKey(3);

                //<Pegar logo>
                //ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(tributo, DateTime.Now.Year);
                //string lg = paransBanco.Banco.Sigla + ".jpg";
                //string s = Server.MapPath("~\\Images\\" + lg);
                //System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                //BinaryReader sr = new BinaryReader(fs);
                //byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));
                //</Pegar logo>

                //IBoletoFEESC boleto = null;
                var boletoReport = new XtraReport();
                for (int i = 0; i < parcelas.Count; i++)
                {
                    //if (paransBanco.Banco.Codigo == "237")
                    //{
                    //    boleto = new Boleto2016();
                    //}
                    //else
                    //{
                    //    boleto = new BoletoNovo();
                    //}
                    //boleto.InserirImagem(logo);
                    //boleto.GerarBoleto(paransBanco, lancamento, listDocArrecadacao[i], false, parcelas[i].NroParcela);
                    //boleto.GetXtraReport().CreateDocument();

                    //var boletoBicim = new BoletoBicim(boleto.GetXtraReport());
                    //boletoBicim.CreateDocument();
                    //boletoReport.Pages.Add(boletoBicim.Pages[0]);


                    var anexoParaEmail = new AnexoAnaliseDeferida();
                    anexoParaEmail.TipoArquivo = EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao;


                    byte[] bytesApi = ApiSiatuDocumentos.Instance.RetornaPdfBoleto(new ParametrosGuiaPadraoMaxicredito()
                   {
                       DocArrecadacao = listDocArrecadacao[i],
                       IdTributo = tributo.Id,
                       IdPessoa = lancamento.Pessoa != null ? lancamento.Pessoa.Id : pessoaPjContrib.Id,
                       CpfCnpj = pessoaPjContrib.CpfCnpj                      
                   });


                    anexoParaEmail.Arquivo = bytesApi;
                    listAnexosParaEmail.Add(anexoParaEmail);

                    Response.Buffer = true;
                    Response.Clear();

                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");

                    Response.BinaryWrite(bytesApi);

                    Response.Flush();
                    Response.End();

                }

                //boletoReport.ExportToPdf(stream);

                //var anexoParaEmail = new AnexoAnaliseDeferida();
                //anexoParaEmail.TipoArquivo = EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao;
                //anexoParaEmail.Arquivo = stream.GetBuffer();
                //listAnexosParaEmail.Add(anexoParaEmail);
            }
            #endregion Boleto para inclusão
        }

        private AnexoAnaliseDeferida AnexarAlvara(int exercicio, FEESC.Model.CDL.Visa.ViPessoaPfPjSiatuCDL pessoaParaAlvara)
        {
            var service = new Alvara();
            byte[] content;

            if (cbxAlvaraProvisorio.Checked)
                content = service.EmitirAlvaraProvisorioPorPessoaEExercicio(pessoaParaAlvara.Id, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id, null, null, 2, exercicio);
            else
                content = service.EmitirAlvaraPorPessoaEExercicio(pessoaParaAlvara.Id, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id, null, null, 2, exercicio);

            var anexoParaEmail = new AnexoAnaliseDeferida();
            anexoParaEmail.TipoArquivo = EnumEmailBicimTipoArquivo.Alvara;
            anexoParaEmail.Arquivo = content;

            return anexoParaEmail;
            //listAnexosParaEmail.Add(anexoParaEmail); comentado devido ao chamado 1781 - para retornar o anexo  ao inves de adicionar na lista aqui dentro (boas práticas).
        }

        /// <summary>
        /// Gera uma taxa (não é a taxa do alvará) quando o boletim for para alteração de razão social e/ou sócios
        /// </summary>
        /// <param name="boletim"></param>
        private byte[] GerarTaxaDiversaQuandoAlteracao(BcBoletimInformacaoCDL boletim, PessoaPjContribuinteCDL pessoaPjContrib, ITransaction trans)
        {
            //TODO
            var valor = Math.Round(Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversa(21, 11), 6);

            LancamentoSiatuCDL lancamento = new LancamentoSiatuCDL();
            lancamento.IdPessoa = pessoaPjContrib.Id;
            lancamento.Tributo = Singleton<TributoBLL>.Instance.SelectByKey(21);
            lancamento.ValorLancamento = valor;
            lancamento.Exercicio = DateTime.Now.Year;
            lancamento.DataEmissao = DateTime.Now.Date;
            lancamento.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(1);
            lancamento.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(1);

            Singleton<LancamentoSiatuBLL>.Instance.Insert(lancamento);

            Singleton<LancamentoSiatuBLL>.Instance.InseriLancClassContabil(lancamento.Id, 0, "");

            var tributoClassContabil = Singleton<TributoClassContabilBLL>.Instance.GetClassContabilTributo(DateTime.Now.Year, lancamento.Tributo);

            LancamentoComponenteCDL componente = new LancamentoComponenteCDL();
            componente.Descricao = tributoClassContabil.ContaReceitaPrincipal.Descricao;
            componente.IdLancamento = lancamento.Id;
            componente.Percentual = 100;
            componente.Valor = valor;
            componente.IdReceitaConta = tributoClassContabil.ContaReceitaPrincipal.Id;

            Singleton<LancamentoComponenteBLL>.Instance.Insert(componente);

            int exercicio = lancamento.Exercicio;
            DateTime dataVencimento = DateTime.Now.Date.AddDays(30);
            if (dataVencimento < new DateTime(exercicio, 4, 30))
                dataVencimento = new DateTime(exercicio, 4, 30); //a menor data de vencimento deve ser 30 de abril do exercício atual
            else if (dataVencimento.Year > DateTime.Now.Year)
                dataVencimento = new DateTime(DateTime.Now.Year, 12, 31); //a maior data de vencimento deve ser 31 de dezembro do exercício atual
            else
                dataVencimento = DateTime.Now.Date.AddDays(30);

            int idGuia = Singleton<DocArrecadacaoBLL>.Instance.InseriGuia(dataVencimento,
                DateTime.Now.Date,
                "EMISSÃO DE " + lancamento.Tributo.Sigla,
                0,
                trans);

            Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaLancamento(
                idGuia,
                0,
                lancamento.ValorLancamento,
                0, 0, 0, 0,
                lancamento.ValorLancamento,
                0,
                lancamento.Id,
                trans);

            Singleton<DocArrecadacaoBLL>.Instance.AtualizaPercentualGuia(idGuia, trans);

            var idDocArrecadacaoGerado = Convert.ToInt32(
                    Singleton<DocArrecadacaoBLL>.Instance.GeraDocArrecadacaoGuia(
                                           "",
                                           dataVencimento,
                                           idGuia,
                                           lancamento.Tributo.Id,
                                           pessoaPjContrib.Id,
                                           null,
                                           1,//modalidade
                                           "N",
                                           true,
                                           Convert.ToInt32(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu),
                                           DocArrecadacaoOrigemCDL.ORIGEM_PORTAL_CIDADAO,
                                           0,
                                           trans));

            var docArrecadacao = Singleton<DocArrecadacaoBLL>.Instance.SelectByKey(idDocArrecadacaoGerado);

            if (docArrecadacao != null)
            {
                var lanc = new DaParcelamentoCDL.Lancamento();
                lanc.IdLancamento = Convert.ToInt32(lancamento.Id);
                lanc.Exercicio = Convert.ToInt32(lancamento.Exercicio);
                lanc.PrincAtualizado = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(lancamento.ValorLancamento, DateTime.Now));
                lanc.Juros = 0;
                lanc.Multa = 0;
                lanc.Desconto = 0;
                lanc.Data = lancamento.DataEmissao;
                lanc.Total = Convert.ToDecimal(DocArrecadacaoBLL.ToReal(lancamento.ValorLancamento, DateTime.Now));

                var ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
                ListaLancamentos.Add(lanc);

                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);
                string lg = paransBanco.Banco.Sigla + ".JPG";
                string s = Server.MapPath("~\\Images\\" + lg);

                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));


                var nomeResponsavelAnalise = string.Empty;
                var atendente = string.Empty;

                if (boletim.IdResponsavelAnalise != null)
                {
                    nomeResponsavelAnalise = Singleton<SisUsuarioBLL>.Instance.SelectByKey(boletim.IdResponsavelAnalise.Value).Nome;
                    atendente = string.IsNullOrEmpty(nomeResponsavelAnalise) ? string.Empty : string.Format(". Atendente: {0}", nomeResponsavelAnalise);
                }

                string observacoes = string.Format(@"Pagamento referente a Taxa Diversa: ALTERAÇÃO DA RAZÃO SOCIAL E SÓCIOS {0} . INFORMAÇÕES: (47) 3381-6981. www.blumenau.sc.gov.br", atendente);

                FEESC.Report.Siatu.Boleto.IBoletoFEESC boleto;
                if (paransBanco.Banco.Codigo == "237")
                {
                    boleto = new FEESC.Report.Siatu.Boleto.Boleto2016() { Observacao = observacoes };
                }
                else
                {
                    boleto = new FEESC.Report.Siatu.Boleto.Boleto() { Observacao = observacoes };
                }
                boleto.InserirImagem(logo);
                boleto.GerarBoleto(paransBanco, Singleton<LancamentoBLL>.Instance.SelectByKey(lancamento.Id), docArrecadacao, false, null);

                MemoryStream mem = new MemoryStream();
                boleto.GetXtraReport().ExportToPdf(mem);
                return mem.ToArray();
            }

            return null;
        }

        protected void odsAtivEconomica_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Pagina.RetornarIdBoletim());

            var tipoPessoa = 0;

            if (boletim.CpfCnpj.Length == 11)
                tipoPessoa = 3;
            else if (boletim.CpfCnpj.Length == 14)
                tipoPessoa = 4;

            e.InputParameters["tipoPessoa"] = tipoPessoa;
        }

        protected void gridLkpAtivEconomica_Load(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = Unit.Pixel(485);
        }

        protected void gridLkpAtivTributacao_Load(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = Unit.Pixel(485);
        }

        protected void gridLkpNaturezaJuridica_Load(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = Unit.Pixel(485);
        }

        protected void cbDownloadRelatorio_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Pagina.RetornarIdBoletim());
            var pessoaPjContrib = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(boletim.Cmc);

            var ehMei = String.IsNullOrEmpty(pessoaPjContrib.EhMei) || (!String.IsNullOrEmpty(pessoaPjContrib.EhMei) && !pessoaPjContrib.EhMei.Equals("S"));
            var ehMe = pessoaPjContrib.EhMe.HasValue && pessoaPjContrib.EhMe.Value.Equals('S');
            var ultimoLancamentoAlvara = Singleton<LancamentoBLL>.Instance.RetornaUltimoLancamentoEmitidoPorIdTributoIdPessoaIdOrigemLanc(3, pessoaPjContrib.Id, 1);
            var viPessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.RetornaPessoaPorCmc(pessoaPjContrib.Cmc);

            if (!ehMei && boletim.TipoServico == BcBoletimTipoServico.Inclusao)
            {
                e.Result = "Não é possível emitir um alvará para este contribuinte, pois o mesmo não é MEI e seu tipo de serviço é de Inclusão";
                return;
            }
            else if (viPessoa != null && viPessoa.SituacaoAlvara.Contains("INSCRITO DE OFÍCIO"))
            {
                e.Result = "Não é possível emitir o alvará desse contribuinte, pois sua situação é \"Inscrito de ofício\".";
                return;
            }
            else if (ultimoLancamentoAlvara == null && !ehMe && !ehMei)
            {
                e.Result = "Não é possível emitir o alvará desse contribuinte, pois não existe lançamento referente ao alvará pago.";
                return;
            }

            var cmcCriptografado = Singleton<ClassUCrypt>.Instance.Encrypt(boletim.Cmc);

            e.Result = "ok;PracaEmpreendedorVisualizarAlvara.aspx?cmc=" + cmcCriptografado + "&prov=" + e.Parameter + "&idBcBoletim=" + new ClassUCrypt().Encrypt(boletim.Id.ToString());
        }

        protected void gridLkpNaturezaJuridica_Init(object sender, EventArgs e)
        {
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Pagina.RetornarIdBoletim());
            if (boletim.Consulta != null)
            {
                if (boletim.Consulta.Sefaz.NaturezaJuridica != null)
                    (sender as ASPxGridLookup).GridView.Selection.SelectRowByKey(boletim.Consulta.Sefaz.NaturezaJuridica.NaturezaJuridica.Id);
            }
            else if (boletim.IdNaturezaJuridica.HasValue)
                (sender as ASPxGridLookup).GridView.Selection.SelectRowByKey(boletim.IdNaturezaJuridica.Value);

        }

        protected void cbxEhMei_Init(object sender, EventArgs e)
        {
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Pagina.RetornarIdBoletim());
            if (boletim.Consulta != null)
                (sender as ASPxCheckBox).Checked = boletim.Consulta.Sefaz.EhMei;
            else if (boletim.EhMei.HasValue)
                (sender as ASPxCheckBox).Checked = boletim.EhMei.Value;
        }

        private void VerificarGridLookupAtivTributacao(ASPxGridLookup gridLookup)
        {
            var idBoletim = Pagina.RetornarIdBoletim();

            var eh9999 = Singleton<BcBoletimInformacaoBLL>.Instance.VerificaSeAtivTributacaoDaPessoaDoBoletimEh9999(idBoletim);

            if (eh9999)
            {
                gridLookup.ClientEnabled = false;
                gridLookup.GridView.Selection.SelectRowByKey(9999);
            }
            else
            {
                gridLookup.ClientEnabled = true;
                gridLookup.GridView.Selection.SelectRowByKey(null);
            }
        }

        protected void gridLkpAtivTributacao_Init(object sender, EventArgs e)
        {
            VerificarGridLookupAtivTributacao(sender as ASPxGridLookup);
        }

        public string DefinePorteEmpresa()
        {
            var retorno = string.Empty;
            retorno = cbPorteEmpresa.SelectedItem.Value.ToString();
            return retorno;

        }

        protected void cbPorteEmpresa_Init(object sender, EventArgs e)
        {
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Pagina.RetornarIdBoletim());
            if (boletim.Consulta != null)
            {
                if (boletim.Consulta.Sefaz.EhMei)
                    (sender as ASPxComboBox).SelectedIndex = 0;

            }
            else if (boletim.EhMei.HasValue)
            {
                if (boletim.EhMei == true)
                    (sender as ASPxComboBox).SelectedIndex = 0;
            }
        }
    }

    class EncerrarAnaliseException : Exception
    {
        public EncerrarAnaliseException(string msg)
            : base(msg)
        {

        }
    }
}