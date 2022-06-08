using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Collections.Generic;
using System.Linq;
using FEESC.Model.BLL.ITBI;
using System;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class CarneHabitacao : DevExpress.XtraReports.UI.XtraReport
    {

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

        public byte[] LogoBanco { get; set; }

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

        public CarneHabitacao(LancamentoCDL lancamento, TributoCDL tributo, DocArrecadacaoCDL docArrecadacao, ParcelaCDL parcela)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto.Add(docArrecadacao);
            parc.Add(docArrecadacao.Id, parcela.Id);
            parcelaSelecionada = parcela;
            InitializeComponent();
        }

        public CarneHabitacao(LancamentoCDL lancamento, TributoCDL tributo, List<DocArrecadacaoCDL> docArrecadacao, DaParcelamentoCDL pDaParcelamento, IDictionary<int, int> parcela, string listaExercicios)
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

        public CarneHabitacao(LancamentoCDL lancamento, TributoCDL tributo, DocArrecadacaoCDL docArrecadacao, ViParcRefisAbertoPessoaCDL parcelamento, ParcelaCDL parcela)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto.Add(docArrecadacao);
            parcelamentoBoleto = parcelamento;
            parc.Add(docArrecadacao.Id, parcela.Id);
            parcelaSelecionada = parcela;
            InitializeComponent();
        }

        public CarneHabitacao(LancamentoCDL lancamento, TributoCDL tributo, IList<DocArrecadacaoCDL> docArrecadacao, IDictionary<int, int> parcela)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto = docArrecadacao.ToList();
            parc = parcela;
            InitializeComponent();
        }

        public CarneHabitacao(LancamentoCDL lancamento, TributoCDL tributo, IList<DocArrecadacaoCDL> docArrecadacao, ViParcRefisAbertoPessoaCDL parcelamento, IDictionary<int, int> parcela, DaParcelamentoCDL pDaParcelamento)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto = docArrecadacao.ToList();
            daParcBoleto = pDaParcelamento;
            parc = parcela;
            InitializeComponent();
        }

        public CarneHabitacao(LancamentoCDL lancamento, TributoCDL tributo, IList<DocArrecadacaoCDL> docArrecadacao, ViParcRefisAbertoPessoaCDL parcelamento, IDictionary<int, int> parcela, DaParcelamentoCDL pDaParcelamento, byte[] ImagemBanco)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto = docArrecadacao.ToList();
            daParcBoleto = pDaParcelamento;
            parc = parcela;
            LogoBanco = ImagemBanco;
            InitializeComponent();
        }

        public CarneHabitacao(LancamentoCDL lancamento, TributoCDL tributo, List<DocArrecadacaoCDL> docArrecadacao, DaParcelamentoCDL pDaParcelamento, IDictionary<int, int> parcela)
        {
            lancamentoBoleto = lancamento;
            tributoBoleto = tributo;
            docArrecadacaoBoleto = docArrecadacao.ToList();
            daParcBoleto = pDaParcelamento;
            ParcelamentoDA = pDaParcelamento != null;
            parc = parcela;
            InitializeComponent();
        }

        public CarneHabitacao(LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, DaParcelamentoCDL pDaParcelamento, int parcela, bool parcelamentoDA, string listaExercicios)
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
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int nro_parcela = parc[docArrecadacaoBoleto[0].Id];
            if (parcelaSelecionada != null)
                nro_parcela = parcelaSelecionada.NroParcela;

            ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(tributoBoleto, lancamentoBoleto.Exercicio);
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
                        DetailBoleto.Controls.Add(ObterNovoBoletoSubReport(doc, vertical));
                        vertical += 25;
                    }
                }
            }
            else
            {
                return;
            }
        }

        //private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        //{
        //    int vertical = 0;
        //    int nro_parcela = parc[docArrecadacaoBoleto[0].Id];
        //    if (parcelaSelecionada != null)
        //        nro_parcela = parcelaSelecionada.NroParcela;

        //    if (docArrecadacaoBoleto.Count > 0)
        //    {
        //        BoletoNovo boleto;
        //        if (docArrecadacaoBoleto.Count == 1)
        //        {
        //            boleto = new BoletoNovo();
        //            boleto.CadastrosParcelamento = CadastrosParcelamento;
        //            boleto.InformacoesParcelamento = parcelamentoBoleto;
        //            boleto.Imagem = _logoBanco;
        //            boleto.GeraBoleto(tributoBoleto, lancamentoBoleto, docArrecadacaoBoleto[0], parcelamentoBoleto != null, nro_parcela);
        //            boleto.InseriImagem(LogoBanco);
        //            xrBoleto1.ReportSource = boleto;
        //            xrBoleto1.LeftF = 30;
        //            DetailMain.Controls.Add(xrBoleto1);
        //        }
        //        else if (docArrecadacaoBoleto.Count == 2)
        //        {
        //            boleto = new BoletoNovo();
        //            boleto.CadastrosParcelamento = CadastrosParcelamento;
        //            boleto.InformacoesParcelamento = parcelamentoBoleto;
        //            boleto.Imagem = _logoBanco;
        //            boleto.GeraBoleto(tributoBoleto, lancamentoBoleto, docArrecadacaoBoleto[0], parcelamentoBoleto != null, parc[docArrecadacaoBoleto[0].Id]);
        //            boleto.InseriImagem(LogoBanco);
        //            xrBoleto1.ReportSource = boleto;
        //            xrBoleto1.LeftF = 30;
        //            DetailMain.Controls.Add(xrBoleto1);

        //            boleto = new BoletoNovo();
        //            boleto.CadastrosParcelamento = CadastrosParcelamento;
        //            boleto.InformacoesParcelamento = parcelamentoBoleto;
        //            boleto.Imagem = _logoBanco;
        //            boleto.GeraBoleto(tributoBoleto, lancamentoBoleto, docArrecadacaoBoleto[1], parcelamentoBoleto != null, parc[docArrecadacaoBoleto[1].Id]);
        //            boleto.InseriImagem(LogoBanco);
        //            xrBoleto2.ReportSource = boleto;
        //            xrBoleto2.LeftF = 30;
        //            DetailMain.Controls.Add(xrBoleto2);
        //        }
        //        else
        //        {
        //            XRSubreport xrBoleto;
        //            boleto = new BoletoNovo();
        //            boleto.CadastrosParcelamento = CadastrosParcelamento;
        //            boleto.InformacoesParcelamento = parcelamentoBoleto;
        //            boleto.Imagem = _logoBanco;
        //            boleto.GeraBoleto(tributoBoleto, lancamentoBoleto, docArrecadacaoBoleto[0], parcelamentoBoleto != null, parc[docArrecadacaoBoleto[0].Id]);
        //            boleto.InseriImagem(LogoBanco);
        //            xrBoleto1.ReportSource = boleto;
        //            xrBoleto1.LeftF = 30;
        //            DetailMain.Controls.Add(xrBoleto1);

        //            boleto = new BoletoNovo();
        //            boleto.CadastrosParcelamento = CadastrosParcelamento;
        //            boleto.InformacoesParcelamento = parcelamentoBoleto;
        //            boleto.Imagem = _logoBanco;
        //            boleto.GeraBoleto(tributoBoleto, lancamentoBoleto, docArrecadacaoBoleto[1], parcelamentoBoleto != null, parc[docArrecadacaoBoleto[1].Id]);
        //            boleto.InseriImagem(LogoBanco);
        //            xrBoleto2.ReportSource = boleto;
        //            xrBoleto2.LeftF = 30;
        //            DetailMain.Controls.Add(xrBoleto2);

        //            docArrecadacaoBoleto.RemoveAt(0);
        //            docArrecadacaoBoleto.RemoveAt(0);

        //            vertical = 0;
        //            foreach (DocArrecadacaoCDL doc in docArrecadacaoBoleto)
        //            {
        //                xrBoleto = new XRSubreport();
        //                boleto = new BoletoNovo();
        //                boleto.CadastrosParcelamento = CadastrosParcelamento;
        //                boleto.InformacoesParcelamento = parcelamentoBoleto;
        //                boleto.Imagem = _logoBanco;
        //                boleto.GeraBoleto(tributoBoleto, lancamentoBoleto, doc, parcelamentoBoleto != null, parc[doc.Id]);
        //                boleto.InseriImagem(LogoBanco);
        //                xrBoleto.ReportSource = boleto;
        //                xrBoleto.LeftF = 30;
        //                xrBoleto.TopF = vertical + 30;
        //                DetailBoleto.Controls.Add(xrBoleto);
        //                vertical += 30;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        return;
        //    }
        //}

        private XRSubreport ObterNovoBoletoSubReport(DocArrecadacaoCDL doc, int vertical)
        {
            XRSubreport xrBoleto = new XRSubreport();
            xrBoleto.ReportSource = ObterNovoBoletoFEESC(doc).GetXtraReport();
            xrBoleto.LeftF = 40;
            xrBoleto.TopF = vertical + 30;
            return xrBoleto;
        }

        private void PreencherDadosSubReportBoleto(XRSubreport xrBoleto, DocArrecadacaoCDL doc)
        {
            xrBoleto.ReportSource = ObterNovoBoletoFEESC(doc).GetXtraReport();
            xrBoleto.LeftF = 40;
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
                boleto = new BoletoHabitacao();
            }
            boleto.CadastrosParcelamento = CadastrosParcelamento;
            boleto.InformacoesParcelamento = parcelamentoBoleto;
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
