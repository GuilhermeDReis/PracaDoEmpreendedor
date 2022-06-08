using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoParcelas : DevExpress.XtraReports.UI.XtraReport
    {
        public GuiaRecolhimentoParcelas()
        {
            InitializeComponent();
        }

        private IList<ParcelaDocArrecadacaoCDL> _parcelas;

        public IList<ParcelaDocArrecadacaoCDL> Parcelas
        {
            get { return _parcelas; }
            set { _parcelas = value; }
        }

        private int _idTributo;

        public int IdTributo
        {
            get { return _idTributo; }
            set { _idTributo = value; }
        }

        private void srParcelas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasParcela report = new GuiaRecolhimentoParcelasParcela();
            report.Parcelas = Parcelas;
            report.IdTributo = IdTributo;
            report.GerarRelatorio();
            srParcelas.ReportSource = report;
        }

        private void lblSomaTotal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            double somaTotal = 0;
            double somaDesconto = 0;
            double somaSubTotal = 0;
            double somaJuros = 0;
            double somaMulta = 0;
            double somaPrincipalAtualizado = 0;
            int exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(Parcelas[0].Parcela.Id);
            foreach (var p in Parcelas)
            {
                int anoVencimento = p.Parcela.DataVencimento.Year;

                somaPrincipalAtualizado += Singleton<UfirBLL>.Instance.ConverteUfirParaReal(p.Parcela.ValorParcela, exercicio);
                somaDesconto += Singleton<UfirBLL>.Instance.ConverteUfirParaReal(p.Desconto, exercicio);
                double multa = Singleton<ParcelaBLL>.Instance.calculaMultaParcela(
                                            IdTributo,
                                            p.DocArrecadacao.DataVencimento,
                                            p.Parcela.DataVencimento,
                                            p.Parcela.ValorParcela);
                somaMulta += Singleton<UfirBLL>.Instance.ConverteUfirParaReal(multa, exercicio);

                double juros = Singleton<ParcelaBLL>.Instance.calculaJurosParcela(
                                                IdTributo,
                                                p.DocArrecadacao.DataVencimento,
                                                p.Parcela.DataVencimento,
                                                p.Parcela.ValorParcela);
                somaJuros += Singleton<UfirBLL>.Instance.ConverteUfirParaReal(juros, exercicio);
                somaSubTotal += Singleton<UfirBLL>.Instance.ConverteUfirParaReal(p.Parcela.ValorParcela, exercicio) +
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(juros, exercicio) +
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(multa, exercicio);

                double total = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(p.Parcela.ValorParcela, exercicio) +
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(juros, exercicio) +
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(multa, exercicio) -
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(p.Desconto, exercicio);

                somaTotal += total;
            }

            lblSomaPrincipalAtualizado.Text = somaPrincipalAtualizado.ToString("C");
            lblSomaJuros.Text = somaJuros.ToString("C");
            lblSomaMulta.Text = somaMulta.ToString("C");
            lblSomaSubTotal.Text = somaSubTotal.ToString("C");
            lblSomaDesconto.Text = somaDesconto.ToString("C");
            lblSomaTotal.Text = somaTotal.ToString("C");
        }
    }
}
