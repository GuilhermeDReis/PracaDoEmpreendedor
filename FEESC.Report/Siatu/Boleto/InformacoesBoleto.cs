using System;
using System.Data.OleDb;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using NHibernate;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Cartografia.Consultas;
using DevExpress.XtraReports;
using System.Linq;
using System.Web.UI;
using FEESC.Model.BLL.ITBI;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class InformacoesBoleto : DevExpress.XtraReports.UI.XtraReport
    {
        public byte[] LogoBanco { get; set; }

        private ParansBancoFichaCompCDL _paransBanco;

        public ParansBancoFichaCompCDL ParansBanco
        {
            get
            {
                if (_paransBanco == null)
                {
                    _paransBanco = ObterParansBanco();
                }
                return _paransBanco;
            }
            set { _paransBanco = value; }
        }

        public int IdIssParcelamento { get; set; }

        LancamentoCDL lancamentoBoleto;
        TributoCDL tributoBoleto;
        DaParcelamentoCDL daParcBoleto;
        IList<DocArrecadacaoCDL> docArrecadacaoBoleto = new List<DocArrecadacaoCDL>();
        ViParcRefisAbertoPessoaCDL parcelamentoBoleto;
        string CadastrosParcelamento;
        IDictionary<int, int> parc = new Dictionary<int, int>();
        bool ParcelamentoDA = false;
        string ListaExercicios = "";
        ParcelaCDL parcelaSelecionada = null;

        public InformacoesBoleto(LancamentoCDL lancamento, TributoCDL tributo, DocArrecadacaoCDL docArrecadacao, ParcelaCDL parcela)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto.Add(docArrecadacao);
            parc.Add(docArrecadacao.Id, parcela.Id);
            parcelaSelecionada = parcela;
            InitializeComponent();
        }

        public InformacoesBoleto(LancamentoCDL lancamento, TributoCDL tributo, List<DocArrecadacaoCDL> docArrecadacao, DaParcelamentoCDL pDaParcelamento, IDictionary<int, int> parcela, string listaExercicios)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto = docArrecadacao.ToList();
            daParcBoleto = pDaParcelamento;
            ParcelamentoDA = pDaParcelamento != null;
            parc = parcela;
            ListaExercicios = listaExercicios;
            InitializeComponent();
        }

        public InformacoesBoleto(LancamentoCDL lancamento, TributoCDL tributo, DocArrecadacaoCDL docArrecadacao, ViParcRefisAbertoPessoaCDL parcelamento, ParcelaCDL parcela)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto.Add(docArrecadacao);
            parcelamentoBoleto = parcelamento;
            parc.Add(docArrecadacao.Id, parcela.Id);
            parcelaSelecionada = parcela;
            InitializeComponent();
        }

        public InformacoesBoleto(LancamentoCDL lancamento, TributoCDL tributo, IList<DocArrecadacaoCDL> docArrecadacao, IDictionary<int, int> parcela)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto = docArrecadacao.ToList();
            parc = parcela;
            InitializeComponent();
        }

        public InformacoesBoleto(LancamentoCDL lancamento, TributoCDL tributo, IList<DocArrecadacaoCDL> docArrecadacao, ViParcRefisAbertoPessoaCDL parcelamento, IDictionary<int, int> parcela, DaParcelamentoCDL pDaParcelamento)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto = docArrecadacao.ToList();
            daParcBoleto = pDaParcelamento;
            parc = parcela;
            InitializeComponent();
        }


        public InformacoesBoleto(LancamentoCDL lancamento, TributoCDL tributo, IList<DocArrecadacaoCDL> docArrecadacao, ViParcRefisAbertoPessoaCDL parcelamento, IDictionary<int, int> parcela, DaParcelamentoCDL pDaParcelamento, byte[] ImagemBanco)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto = docArrecadacao.ToList();
            daParcBoleto = pDaParcelamento;
            parc = parcela;
            LogoBanco = ImagemBanco;
            InitializeComponent();
        }

        public InformacoesBoleto(LancamentoCDL lancamento, TributoCDL tributo, List<DocArrecadacaoCDL> docArrecadacao, DaParcelamentoCDL pDaParcelamento, IDictionary<int, int> parcela)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto = docArrecadacao.ToList();
            daParcBoleto = pDaParcelamento;
            ParcelamentoDA = pDaParcelamento != null;
            parc = parcela;
            InitializeComponent();
        }

        public InformacoesBoleto(LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, DaParcelamentoCDL pDaParcelamento, int parcela, bool parcelamentoDA, string listaExercicios)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = lancamento.Tributo;
            docArrecadacaoBoleto.Add(docArrecadacao);
            daParcBoleto = pDaParcelamento;
            parc.Add(docArrecadacao.Id, parcela);
            ParcelamentoDA = parcelamentoDA;
            ListaExercicios = listaExercicios;
            InitializeComponent();
        }



        private void InformacoesBoleto_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            string SacadoNome = "";
            string SacadoEndereco = "";
            string SacadoCPF_CNPJ = "";
            string execs = "";
            if (lancamentoBoleto.Pessoa != null)
            {
                SacadoNome = lancamentoBoleto.Pessoa.Nome.ToString();
                if (lancamentoBoleto.Pessoa.EnderecoFisico != null)
                    SacadoEndereco = lancamentoBoleto.Pessoa.EnderecoFisico.ToString();
                else
                    SacadoEndereco = lancamentoBoleto.Pessoa.EnderecoCorrespondencia.ToString();

                SacadoCPF_CNPJ = lancamentoBoleto.Pessoa.CpfCnpj.ToString();
                xrCadastro.Text = "";
                if (lancamentoBoleto.Pessoa.Cmc != null)
                    xrCadastro.Text = lancamentoBoleto.Pessoa.Cmc.ToString();
            }
            else if ((lancamentoBoleto.Imovel != null) || (lancamentoBoleto.IdItbi != null))
            {
                ViPessoaTodasCDL Pessoa;
                if (lancamentoBoleto.IdItbi != null)
                {
                    Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Singleton<ItbiBLL>.Instance.GetAdquirentePrincialItbi((int)lancamentoBoleto.IdItbi));

                    if (Pessoa.EnderecoFisico != null)
                        SacadoEndereco = Pessoa.EnderecoFisico.ToString();
                    else if (Pessoa.EnderecoCorrespondencia != null)
                        SacadoEndereco = Pessoa.EnderecoCorrespondencia.ToString();
                }
                else
                {
                    Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamentoBoleto.Imovel.IdPessoaProprietDireito);
                    ViEnderecoExtensoCDL Endimovel = Singleton<ViEnderecoExtensoBLL>.Instance.SelectByKey(lancamentoBoleto.Imovel.IdEnderecoFisico);
                    SacadoEndereco = Endimovel.EnderecoComplemento + " " + Endimovel.BairroCep + " " + Endimovel.MunicipioEstado;
                }

                SacadoNome = Pessoa.Nome.ToString();

                SacadoCPF_CNPJ = Pessoa.CpfCnpjFormatado.ToString();
            }
            xrNome.Text = SacadoNome;
            xrCPF_CNPJ.Text = SacadoCPF_CNPJ;
            xrEndereco.Text = SacadoEndereco;
            xrOrigem.Text = tributoBoleto.Sigla;
            xrOrigem2.Text = tributoBoleto.Sigla;

            xrInstrucao.Text = "PAGAMENTO À VISTA COM DESCONTO \n" +
                          "Para quitação total com os devidos descontos, favor dirigir-se ao setor de Cobrança da Prefeitura solicitando uma guia de recolhimento \n" +
                          "pagável em qualquer agência bancária.\n" +
                          "\n" +
                          "PAGAMENTO APÓS O VENCIMENTO \n" +
                          "Pagável em qualquer banco até o vencimento, após vencimento, solicite uma nova guia no setor de Cobrança da Prefeitura \n" +
                          "ou pelo email cobranca@blumenau.sc.gov.br. ";


            xrTermo.Text = "";
            xrNotificacao.Text = "";
            CadastrosParcelamento = null;
            if (parcelamentoBoleto != null)
            {
                execs = ParcelamentoRefis(execs);
                xrLblExecFiscal.Visible = true;
                xrExecucaoFiscal.Visible = true;
                xrExecucaoFiscal.Text = execs;
            }
            else if (daParcBoleto != null)
            {
                DaParcelamento(lancamentoBoleto);
                xrLblExecFiscal.Visible = false;
                xrExecucaoFiscal.Visible = false;
            }
            else if (IdIssParcelamento > 0)
            {
                ParcelamentoISSHomologado();
            }
        }

        private void DaParcelamento(LancamentoCDL lancamento)
        {
            if (!ParcelamentoDA)
                xrLabel7.Text = "Nº Guia ITBI";
            DaParcConfissaoCDL conf = Singleton<DaParcConfissaoBLL>.Instance.GetParcConfissaoParcelamento(daParcBoleto.Id);
            xrTermo.Text = string.Concat(conf.Numero.ToString(), "/", conf.Exercicio.ToString());

            if (lancamento.IdItbi.HasValue)
                xrNotificacao.Text = lancamento.IdItbi.ToString();

            if (ParcelamentoDA)
            {
                xrNotificacao.Text = ListaExercicios;
                xrLabel3.Text = "PARCELAMENTO DE DÍVIDA ATIVA";
                xrLabel2.Visible = false;
            }

            if (lancamentoBoleto.Imovel != null)
                xrCadastro.Text = lancamentoBoleto.Imovel.NumeroCadastro.ToString();
        }

        private void ParcelamentoISSHomologado()
        {
            var parcConfissao = Singleton<ISSParcConfissaoBLL>.Instance.RetornaConfissaoPorISSParcelamento(IdIssParcelamento);
            if (parcConfissao != null)
            {
                xrNotificacao.Text = parcConfissao.Id.ToString();
                xrTermo.Text = parcConfissao.Numero + "/" + parcConfissao.Exercicio;
                xrLabel3.Text = "PARCELAMENTO DE ISS";
            }

            xrLblExecFiscal.Visible = false;
            xrExecucaoFiscal.Visible = false;
        }

        private string ParcelamentoRefis(string execs)
        {
            xrTermo.Text = parcelamentoBoleto.Confissao;
            xrNotificacao.Text = parcelamentoBoleto.Exercicios;
            if (lancamentoBoleto.Imovel != null)
            {
                CadastrosParcelamento = parcelamentoBoleto.NumeroCadastro;
                xrCadastro.Text = parcelamentoBoleto.NumeroCadastro;
            }

            if (parcelamentoBoleto.IdTributo != 16)
            {
                IList<ExecucaoFiscalCDL> execucao = Singleton<ExecucaoFiscalBLL>.Instance.RetornoExecucaoFiscalDAParcelamento(parcelamentoBoleto.Id);
                if (execucao.Count > 0)
                {
                    foreach (var item in execucao)
                    {
                        if (execs == "")
                            execs = item.NroProcessoJudicial;
                        else
                            execs += "," + item.NroProcessoJudicial;
                    }
                }
            }
            return execs;
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int nro_parcela = parc[docArrecadacaoBoleto[0].Id];
            if (parcelaSelecionada != null)
                nro_parcela = parcelaSelecionada.NroParcela;

            if (docArrecadacaoBoleto.Count > 0)
            {
                if (docArrecadacaoBoleto.Count == 1)
                {
                    PreencherDadosSubReportBoleto(xrBoleto1, docArrecadacaoBoleto[0]);
                    DetailMain.Controls.Add(xrBoleto1);
                }
                else if (docArrecadacaoBoleto.Count == 2)
                {
                    PreencherDadosSubReportBoleto(xrBoleto1, docArrecadacaoBoleto[0]);
                    DetailMain.Controls.Add(xrBoleto1);

                    PreencherDadosSubReportBoleto(xrBoleto2, docArrecadacaoBoleto[1]);
                    DetailMain.Controls.Add(xrBoleto2);
                }
                else
                {
                    PreencherDadosSubReportBoleto(xrBoleto1, docArrecadacaoBoleto[0]);
                    DetailMain.Controls.Add(xrBoleto1);

                    PreencherDadosSubReportBoleto(xrBoleto2, docArrecadacaoBoleto[1]);
                    DetailMain.Controls.Add(xrBoleto2);

                    docArrecadacaoBoleto.RemoveAt(0);
                    docArrecadacaoBoleto.RemoveAt(0);

                    int vertical = 0;
                    foreach (DocArrecadacaoCDL doc in docArrecadacaoBoleto)
                    {
                        DetailBoleto.Controls.Add(RetornarNovoSubReportBoleto(doc, vertical));
                        vertical += 30;
                    }
                }
            }
            else
            {
                return;
            }
        }

        private void PreencherDadosSubReportBoleto(XRSubreport xrBoleto, DocArrecadacaoCDL doc)
        {
            xrBoleto.ReportSource = ObterNovoBoletoFEESC(doc).GetXtraReport();
            xrBoleto.LeftF = 30;
        }

        private XRSubreport RetornarNovoSubReportBoleto(DocArrecadacaoCDL doc, int vertical)
        {
            XRSubreport xrBoleto = new XRSubreport();
            xrBoleto.ReportSource = ObterNovoBoletoFEESC(doc).GetXtraReport();
            xrBoleto.LeftF = 30;
            xrBoleto.TopF = vertical + 30;
            return xrBoleto;
        }

        private IBoletoFEESC ObterNovoBoletoFEESC(DocArrecadacaoCDL doc)
        {
            IBoletoFEESC boleto;
            if (ParansBanco.Banco.Codigo == "237")//Bradesco
            {
                boleto = new Boleto2016();
            }
            else
            {
                boleto = new BoletoNovo();
            }
            boleto.CadastrosParcelamento = CadastrosParcelamento;
            boleto.InformacoesParcelamento = parcelamentoBoleto;
            boleto.Imagem = LogoBanco;
            boleto.GerarBoleto(ParansBanco, lancamentoBoleto, doc, parcelamentoBoleto != null, parc[doc.Id]);
            boleto.InserirImagem(LogoBanco);
            return boleto;
        }

        private ParansBancoFichaCompCDL ObterParansBanco()
        {
            if (tributoBoleto == null)
            {
                return null;
            }
            return Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(tributoBoleto, DateTime.Now.Year);
        }
    }
}
