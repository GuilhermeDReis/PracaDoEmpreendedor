using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.Text;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoGuia : DevExpress.XtraReports.UI.XtraReport
    {
        string TITULO_DEFAULT = "GUIA DE RECOLHIMENTO - DÍVIDA ATIVA";

        public int IdTributo { get; set; }
        public string Boleto_Parcelas { get; set; }
        public string Titulo { get; set; }
        public string Boleto_CadastrosParcelamento { get; set; }
        public DocArrecadacaoCDL Boleto_DocArrecadacao { get; set; }
        public List<DaParcelamentoCDL.Lancamento> ListaLancamentos { get; set; }
        public byte[] Boleto_Imagem { get; set; }
        public LancamentoCDL Boleto_Lancamento { get; set; }

        public GuiaRecolhimentoGuia()
        {
            InitializeComponent();
        }

        public GuiaRecolhimentoGuia(string titulo)
        {
            InitializeComponent();
            TITULO_DEFAULT = titulo;
        }

        public void GerarRelatorio()
        {
            xrTitulo.Text = TITULO_DEFAULT;
            if (Titulo != null)
                xrTitulo.Text = Titulo;
        }

        private void srParcelas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasGuia report = new GuiaRecolhimentoParcelasGuia();
            report.IdTributo = IdTributo;
            report.ListaLancamentos = ListaLancamentos;
            srParcelas.ReportSource = report;
        }

        private void srBoleto_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
             var paransBanco =
                Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(
                                Singleton<TributoBLL>.Instance.SelectByKey(IdTributo),
                                DateTime.Now.Year);
            IBoletoFEESC boleto;

            if (paransBanco.Banco.Codigo == "237")
                boleto = new Boleto2016();
            else
                boleto = new Boleto();

            boleto.CadastrosParcelamento = Boleto_CadastrosParcelamento;
            boleto.InformacoesParcelamento = null;
            boleto.Imagem = Boleto_Imagem;
            boleto.Parcelas = Boleto_Parcelas;

            boleto.GerarBoleto(paransBanco, Boleto_Lancamento, Boleto_DocArrecadacao, false, null);
            srBoleto.ReportSource = boleto.GetXtraReport();
        }

        private void srContribuinte_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasContribuinte report = new GuiaRecolhimentoParcelasContribuinte();
            report.Carne = null;
            report.IDLancamento = Boleto_Lancamento.Id;
            report.IdTributo = IdTributo;

            srContribuinte.ReportSource = report;
        }

        private void srCadastro_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasCadastro report = new GuiaRecolhimentoParcelasCadastro();
            report.Parcelas = null;
            report.Boleto_DocArrecadacao = Boleto_DocArrecadacao;
            report.Carne = null;
            report.IDLancamento = Boleto_Lancamento.Id;

            srCadastro.ReportSource = report;

        }
    }
}
