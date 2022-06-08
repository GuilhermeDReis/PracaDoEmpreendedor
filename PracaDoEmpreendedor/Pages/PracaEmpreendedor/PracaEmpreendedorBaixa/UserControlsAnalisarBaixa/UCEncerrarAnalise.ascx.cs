using DevExpress.Web;
using FEESC.Componentes.Generico;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Model.BLL;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.BICIM;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa
{
    public partial class UCEncerrarAnalise : System.Web.UI.UserControl
    {
        private BcBoletimInformacaoCDL _boletim;
        private BcAnaliseDocumentacaoCDL _analise;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(BcBoletimInformacaoCDL boletim, BcAnaliseDocumentacaoCDL analise)
        {
            _boletim = boletim;

            _analise = analise;

            if (_analise != null && _analise.DataConclusao.HasValue && _boletim.Status != EnumBcBoletimStatus.AguardandoRetificacaoDocumentos)
                btAbrirPopupEncerrarAnalise.ClientEnabled = false;

            if (_boletim.Status == EnumBcBoletimStatus.Cancelado)
                btAbrirPopupEncerrarAnalise.ClientEnabled = false;

        }

        protected void cbVerifcarPodeEncerar_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var resultado = Singleton<BcBoletimDocumentoBLL>.Instance.VerificarSePodeEncerrarAnalise(_boletim.Id);

            switch (resultado.Resultado)
            {
                case BcBoletimDocumentoBLL.RetornoVerificarEncerrar.Situacao.Cancelado:
                    {
                        e.Result = "cancelado";
                        return;
                    }
                //case BcBoletimDocumentoBLL.RetornoVerificarEncerrar.Situacao.AguardandoAnalise:
                //    {
                //        e.Result = "analise";
                //        return;
                //    }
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
        }

        protected void odsDocumentos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idBoletim"] = _boletim.Id;
        }

        protected void callbackCadastrarNovosDocs_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var listLinhasSelecionadas = gridAdicionarNovosDocs.GetSelectedFieldValues("Id");

            if (listLinhasSelecionadas == null || listLinhasSelecionadas.Count == 0)
            {
                (Page as PracaEmpreendedorAnaliseBaixa).Master.FPopupAvisoBarra1.ApresentarMensagemCallback("Selecione pelo menos 1 documento para adicionar ao boletim.", 4000, Color.Red, Color.White, callbackCadastrarNovosDocs);
                return;
            }

            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var boletim = _boletim;

                foreach (var linhaSelecionada in listLinhasSelecionadas)
                {
                    var boletimDocumento = new BcBoletimDocumentoCDL();

                    var idVsDocumento = Convert.ToInt32(linhaSelecionada.ToString());

                    boletimDocumento.BoletimInformacao = boletim;
                    boletimDocumento.Deferido = EnumDeferidoBcBoletimDocumento.AguardandoEnvio;
                    boletimDocumento.Documento = Singleton<DocumentoBLL>.Instance.SelectByKey(idVsDocumento);

                    Singleton<BcBoletimDocumentoBLL>.Instance.Insert(boletimDocumento);
                }

                trans.Commit();

                e.Result = "ok";
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log("Erro ao tentar cadastrar novos documentos para um boletim, id do boletim: " + _boletim.Id, ex);
                (Page as PracaEmpreendedorAnaliseBaixa).Master.FPopupMensagem1.ApresentarMensagemCallback("Ocorreu um erro ao tentar cadastrar novos documentos. Código: " + tk.Token, "Erro!", 430, FPopupMensagem.TipoMensagemFPopup.Erro, callbackCadastrarNovosDocs);
            }
        }

        //protected void gridDocumentosSolicitados_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        //{
        //    gridDocumentosSolicitados.DataBind();
        //}

        protected void btAbrirPopupEncerrarAnalise2_Click(object sender, EventArgs e)
        {
            EncerrarAnalise(EnumBcBoletimStatus.EmpreendimentoBaixado);
        }

        private bool VerificaSeTemEmailPreenchido()
        {
            List<string> emails = new List<string>();

            if (!string.IsNullOrEmpty(_boletim.Email))
            {
                emails.Add(_boletim.Email);
            }

            if (!string.IsNullOrEmpty(_boletim.EmailContador))
            {
                emails.Add(_boletim.EmailContador);
            }

            return emails.Count > 0;
        }

        public void EncerrarAnalise(EnumBcBoletimStatus status)
        {
            var trans = Singleton<BcAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
            RetornoMensagemEmail mensagemRetorno = new RetornoMensagemEmail();
            try
            {
                _analise.DataConclusao = DateTime.Now;
                _analise.Parecer = memoParecer.Text;

                var parecer = new BcBoletimAnaliseParecerCDL();
                parecer.IdAnaliseDocumentacao = _analise.Id;
                parecer.Parecer = memoParecer.Text;
                parecer.TipoParecer = EnumBcBoletimTipoParecer.ParecerAnaliseDocumentacao;

                if (rbListSituacao.Value.ToString().Equals("deferir"))
                {
                    _analise.Deferido = BcAnaliseDocumentacaoDeferido.Deferido;

                    // SE ESTIVER DEFERIDO , MAS FOR TRAMITADO PARA D.A. OU E.F SO FICA COMO EMPREENDIMENTO BAIXADO(8) DEPOIS DE REVCEBER O PARECER DESTES SETORES
                    _boletim.Status = status;//EnumBcBoletimStatus.EmpreendimentoBaixado;

                    PessoaPjContribuinteCDL pessoaPjContrib = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(_boletim.Cmc);

                    Singleton<BcAnaliseDocumentacaoBLL>.Instance.FazerServicoDeBaixa(_boletim.Processo.Id, pessoaPjContrib, dateEditDataEncerramento.Date, trans);

                    //Retirado boleto segundo acordado chamado 2055 em resposta de email do Emerson(praça do empreendedor).
                    //FEESC.Report.Siatu.Boleto.IBoletoFEESC boleto = null;

                    //if (_boletim.TipoServico == BcBoletimTipoServico.BaixaNormal)
                    //    boleto = GeraBoletoTaxaDiversaParaBaixaDeCmc(_boletim, pessoaPjContrib, 11, trans);
                    //else if (_boletim.TipoServico == BcBoletimTipoServico.BaixaRetroativa)
                    //    boleto = GeraBoletoTaxaDiversaParaBaixaDeCmc(_boletim, pessoaPjContrib, 8, trans);

                    //var certidaoDeBaixa = new CertidaoDeBaixaDeInscMunicipal(pessoaPjContrib, trans);

                    //Enviar email
                    //var mem = new MemoryStream();
                    //certidaoDeBaixa.ExportToPdf(mem);

                    //Verificar se está no Oradev?orablu para nao enviar email em testes.
                    var con = ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString;

                    if (!con.ToUpper().Contains("ORADEV") && cbEnviaEmail.Checked)
                    {
                        try
                        {
                            if (VerificaSeTemEmailPreenchido())
                            {
                                var mem = CriaAnexoEmailDeferir(pessoaPjContrib, trans);

                                new EmailPracaEmpreendedorBaixa(_boletim).EnviaEmailAoDeferirUmaAnalise(mem);
                            }
                            else
                            {
                                throw new Exception("O boletim deve ter pelo menos um email preenchido(email da emrpesa ou do contador).");
                            }
                        }
                        catch (Exception ex)
                        {
                            var tk = Global.Log("Erro ao tentar enviar email, id da análise: " + _analise.Id + " | id do boletim: " + _boletim.Id, ex);

                            mensagemRetorno.Token = tk.Token;
                            mensagemRetorno.MensagemException = ex.Message;
                            mensagemRetorno.MensagemParaUsuario = "houve algum erro no serviço de email durante o envio.";
                        }

                    }

                }
                else if (rbListSituacao.Value.ToString().Equals("indeferir"))
                {
                    _analise.Deferido = BcAnaliseDocumentacaoDeferido.Indeferido;
                    _boletim.Status = EnumBcBoletimStatus.AguardandoRetificacaoDocumentos;
                    var docsRequeridos = Singleton<BcDocumentoRequeridoBLL>.Instance.RetornaDocumentosRequeridosParaBoletimBaixa();

                    // RETIRADO CHAMADO 2577 -  erro ao enviar documentos de baixa
                    //cria novo bcDocumetno, somente porque para fazer upload precisa ter um BoletimDocumento com situação aguardando envio.
                    // na baixa foi retirada a função que fazia isso nos documentos ja existentes, aí o upload seria feito em cima deste boletimDocumento que estaria indeferido.

                    /// CriaNovoBoletimDocumentoParaFazerUpload(_boletim.TipoServico, docsRequeridos);

                    //Enviar email

                    //Verificar se está no Oradev?orablu para nao enviar email em testes.
                    var con = ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString;

                    if (!con.ToUpper().Contains("ORADEV") && cbEnviaEmail.Checked)
                    {
                        try
                        {
                            if (VerificaSeTemEmailPreenchido())
                            {
                                new EmailPracaEmpreendedorBaixa(_boletim).EnviaEmailQuandoAnaliseIndeferida(_analise.Parecer);
                            }
                            else
                            {
                                throw new Exception("O boletim deve ter pelo menos um email preenchido(email da emrpesa ou do contador).");
                            }
                        }
                        catch (Exception ex)
                        {
                            var tk = Global.Log("Erro ao tentar enviar email, id da análise: " + _analise.Id + " | id do boletim: " + _boletim.Id, ex);

                            mensagemRetorno.Token = tk.Token;
                            mensagemRetorno.MensagemException = ex.Message;
                            mensagemRetorno.MensagemParaUsuario = "houve algum erro no serviço de email durante o envio.";
                        } 

                    }
                }

                Singleton<BcAnaliseDocumentacaoBLL>.Instance.Update(_analise);
                Singleton<BcBoletimInformacaoBLL>.Instance.Update(_boletim);
                Singleton<BcBoletimAnaliseParecerBLL>.Instance.Insert(parecer);

                trans.Commit();

                if (mensagemRetorno != null)
                {
                    var msg = string.Format("Análise consluida com sucesso, mas {0}, Código do erro: {1}, erro: {2}", mensagemRetorno.MensagemParaUsuario, mensagemRetorno.Token, mensagemRetorno.MensagemException);
                    (Page as PracaEmpreendedorAnaliseBaixa).Master.FPopupMensagem1.ApresentarMensagemPostback(msg, "Envio de Email", 400, FPopupMensagem.TipoMensagemFPopup.Aviso);
                }

                var parametros = string.Format("?tkn='{0}'&msgexc='{1}'&msg='{2}'", mensagemRetorno.Token, mensagemRetorno.MensagemException, mensagemRetorno.MensagemParaUsuario);
                Response.Redirect(string.Format("../PracaEmpreendedorBaixa/PracaEmpreendedorConsultaBaixa.aspx{0}", parametros), false);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log("Erro ao tentar encerrar uma análise de baixa, id da análise: " + _analise.Id + " | id do boletim: " + _boletim.Id, ex);
                (Page as PracaEmpreendedorAnaliseBaixa).Master.FPopupMensagem1.ApresentarMensagemPostback("Ocorreu um erro ao tentar fazer a baixa de um CMC. Código: " + tk.Token, "Desculpe, erro!", 400, FPopupMensagem.TipoMensagemFPopup.Erro);
            }
        }

        public byte[] CriaAnexoEmailDeferir(PessoaPjContribuinteCDL pessoaPjContrib, ITransaction trans)
        {
            var certidaoDeBaixa = new CertidaoDeBaixaDeInscMunicipal(pessoaPjContrib, trans);

            var mem = new MemoryStream();
            certidaoDeBaixa.ExportToPdf(mem);

            return mem.ToArray();

        }


        private void CriaNovoBoletimDocumentoParaFazerUpload(BcBoletimTipoServico tipoServiço, IList<BcDocumentoRequeridoCDL> documentosRequeridos)
        {
            var idsDocumentos = Singleton<BcBoletimDocumentoBLL>.Instance.RetornaListaDeIdsDeDocumentosParaCadaTipoDeServico(tipoServiço, documentosRequeridos);

            foreach (var item in idsDocumentos)
            {
                var boletimDocumento = new BcBoletimDocumentoCDL();

                boletimDocumento.BoletimInformacao = _boletim;
                boletimDocumento.Deferido = EnumDeferidoBcBoletimDocumento.AguardandoEnvio;
                boletimDocumento.Documento = Singleton<DocumentoBLL>.Instance.SelectByKey(item);

                Singleton<BcBoletimDocumentoBLL>.Instance.Insert(boletimDocumento);
            }

        }

        private FEESC.Report.Siatu.Boleto.IBoletoFEESC GeraBoletoTaxaDiversaParaBaixaDeCmc(BcBoletimInformacaoCDL boletim, PessoaPjContribuinteCDL pessoaPjContrib, int idTaxaDiversa, ITransaction trans)
        {
            var valor = Math.Round(Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversa(21, idTaxaDiversa), 6);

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

                var nomeResponsavelAnalise = Singleton<SisUsuarioBLL>.Instance.SelectByKey(boletim.IdResponsavelAnalise.Value).Nome;

                string observacoes = @"
Pagamento referente a Taxa Diversa: BAIXA DE CMC.
Atendente: " + nomeResponsavelAnalise.ToUpper() + @". INFORMAÇÕES: (47) 3381-6981. www.blumenau.sc.gov.br";

                FEESC.Report.Siatu.Boleto.IBoletoFEESC Boleto;
                if (paransBanco.Banco.Codigo == "237")//Bradesco
                {
                    Boleto = new FEESC.Report.Siatu.Boleto.Boleto2016() { Observacao = observacoes };
                }
                else
                {
                    Boleto = new FEESC.Report.Siatu.Boleto.Boleto() { Observacao = observacoes };

                }
                Boleto.Imagem = logo;
                //Boleto.GerarBoleto(paransBanco, Singleton<LancamentoBLL>.Instance.SelectByKey(lancamento.Id), docArrecadacao, false, null, observacoes);
                Boleto.GerarBoleto(paransBanco, Singleton<LancamentoBLL>.Instance.SelectByKey(lancamento.Id), docArrecadacao, false, null);

                return Boleto;
            }

            return null;
        }

        protected void btEncerrarAnaliseDeferindo_Click(object sender, EventArgs e)
        {
            EncerrarAnalise(EnumBcBoletimStatus.EmpreendimentoBaixado);
        }

        protected void bttramitarDA_Click(object sender, EventArgs e)
        {
            EncerrarAnalise(EnumBcBoletimStatus.AguardandoParecerDA);
        }

        protected void bttramitarEF_Click(object sender, EventArgs e)
        {
            EncerrarAnalise(EnumBcBoletimStatus.AguardandoParecerEF);
        }

    }

   
}