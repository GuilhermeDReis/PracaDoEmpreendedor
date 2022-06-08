using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class SimulacaoParc : DevExpress.XtraReports.UI.XtraReport
    {
        IList<LancamentoCDL> listaLanc;
        IList<ParcelaCDL> listaParcelas;
        string Cadastros;
        double Amortizacao;
        double TotalParcelado;
        double TotalDescJuros;
        double TotalDescMulta;
        double TotalDevedor;
        double VlrAbatimento;
        DateTime DataVenc1Parcela;
        public const string VALORFORMATADO = "#,0.00";
        public SimulacaoParc(IList<LancamentoCDL> lancamentos, IList<ParcelaCDL> parcelas, string cadastros, double VlrAmortizacao, double VlrTotalParcelado, double VlrDescJuros, double VlrDescMulta, double VlrTotalDevedor, DateTime dataVenc1Parcela, double abatimento)
        {
            listaParcelas = parcelas;
            listaLanc = lancamentos;
            Cadastros = cadastros;
            Amortizacao = VlrAmortizacao;
            TotalParcelado = VlrTotalParcelado;
            DataVenc1Parcela = dataVenc1Parcela;
            TotalDescJuros = VlrDescJuros;
            TotalDescMulta = VlrDescMulta;
            TotalDevedor = VlrTotalDevedor;
            VlrAbatimento = abatimento;
            InitializeComponent();
        }

        private void SimulacaoParc_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            string SacadoNome = "";
            string SacadoEndereco = "";
            string SacadoCPF_CNPJ = "";
            int QtdParcelas = listaParcelas.Count;

            LancamentoCDL lancamentoBoleto = listaLanc[0];
            TributoCDL tributoBoleto = Singleton<TributoBLL>.Instance.SelectByKey(lancamentoBoleto.Tributo.Id);
            Periodo(tributoBoleto.Id);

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
                xrTelefone.Text = "";
                if (lancamentoBoleto.Pessoa.Telefone != null)
                    xrTelefone.Text = lancamentoBoleto.Pessoa.Telefone.ToString();
            }
            else if (lancamentoBoleto.Imovel != null)
            {
                ViPessoaTodasCDL Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamentoBoleto.Imovel.IdPessoaProprietDireito);
                SacadoNome = Pessoa.Nome.ToString();
                if (Pessoa.EnderecoFisico != null)
                    SacadoEndereco = Pessoa.EnderecoFisico.ToString();
                else
                    SacadoEndereco = Pessoa.EnderecoCorrespondencia.ToString();

                SacadoCPF_CNPJ = Pessoa.CpfCnpjFormatado.ToString();
                xrTelefone.Text = "";
                if (Pessoa.Telefone != null)
                    xrTelefone.Text = Pessoa.Telefone.ToString();
                xrCadastro.Text = Cadastros;
            }

            xrNome.Text = SacadoNome;
            xrCPF_CNPJ.Text = SacadoCPF_CNPJ;
            xrEndereco.Text = SacadoEndereco;
            xrTributo.Text = tributoBoleto.Sigla;

            xrAte3.Text = "";
            xrAte10.Text = "";
            xrAte18.Text = "";
            xrAte48.Text = "";
            xrAte96.Text = "";

            if (QtdParcelas <= 3)
                xrAte3.Text = "X";
            else if ((QtdParcelas >= 4) && (QtdParcelas <= 10))
                xrAte10.Text = "X";
            else if ((QtdParcelas >= 11) && (QtdParcelas <= 18))
                xrAte18.Text = "X";
            else if ((QtdParcelas >= 19) && (QtdParcelas <= 48))
                xrAte48.Text = "X";
            else if ((QtdParcelas >= 49) && (QtdParcelas <= 96))
                xrAte96.Text = "X";

            xrQtdParcelas.Text = QtdParcelas.ToString();
            xrAmortizacao.Text = Amortizacao.ToString(VALORFORMATADO);
            xrValorParcelado.Text = TotalParcelado.ToString(VALORFORMATADO);
            xrVenc1Parcela.Text = DataVenc1Parcela.ToString("dd/MM/yyyy");
            xrDescontoJuros.Text = TotalDescJuros.ToString(VALORFORMATADO);
            xrDescontoMulta.Text = TotalDescMulta.ToString(VALORFORMATADO);
            xrValorTotal.Text = TotalDevedor.ToString(VALORFORMATADO);
            xrAbatimento.Text = VlrAbatimento.ToString(VALORFORMATADO);
        }

        public void Periodo(int idTributo)
        {
            xrSPeriodoRefIssHomolog.Visible = ((idTributo == 19) || (idTributo == 16) || (idTributo == 173));
            xrSPeriodoRef.Visible = !xrSPeriodoRefIssHomolog.Visible;
        }

        private void PeriodoRefParcRefis_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            PeriodoRefParcRefis periodoRed = new PeriodoRefParcRefis();
            periodoRed.CarregarDadosSimulacao(listaLanc);
            xrSPeriodoRef.ReportSource = periodoRed;
        }

        private void PeriodoRefParcRefis2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            PeriodoRefParcRefisIssHomolog periodoRed = new PeriodoRefParcRefisIssHomolog();
            periodoRed.CarregarDadosSimulacao(listaLanc);
            xrSPeriodoRefIssHomolog.ReportSource = periodoRed;
        }

        private void DemonstrativoParcelas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            DemonstrativoParcelas parcelas = new DemonstrativoParcelas();
            parcelas.CarregarDadosSimulacao(listaParcelas);
            xrSParcelas.ReportSource = parcelas;
        }
    }
}
