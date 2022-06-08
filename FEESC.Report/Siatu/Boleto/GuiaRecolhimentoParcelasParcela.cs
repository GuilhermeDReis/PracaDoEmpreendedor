using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoParcelasParcela : DevExpress.XtraReports.UI.XtraReport
    {
        public GuiaRecolhimentoParcelasParcela()
        {

            InitializeComponent();

        }

        private int exercicio = 0;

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

        private double somaTotal = 0;

        public void GerarRelatorio()
        {
            bsParcela.DataSource = Parcelas;
        }

        private void xrLabel4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();

            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);

            double juros = calculaJurosParcela(parcelaDocArrecadacao);
            juros = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(juros, exercicio);
            lblJuros.Text = juros.ToString("C");
        }

        private double calculaJurosParcela(ParcelaDocArrecadacaoCDL parceladocArrecadacao)
        {

            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parceladocArrecadacao.Parcela.Id);

            double juros = Singleton<ParcelaBLL>.Instance.calculaJurosParcela(
                                            IdTributo,
                                            parceladocArrecadacao.DocArrecadacao.DataVencimento,
                                            parceladocArrecadacao.Parcela.DataVencimento,
                                            parceladocArrecadacao.Parcela.ValorParcela);

            return juros;
        }

        private void lblMulta_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();

            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);

            double multa = calculaMultaParcela(parcelaDocArrecadacao);
            multa = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(multa, exercicio);
            lblMulta.Text = multa.ToString("C");
        }

        private double calculaMultaParcela(ParcelaDocArrecadacaoCDL parceladocArrecadacao)
        {
            double multa = Singleton<ParcelaBLL>.Instance.calculaMultaParcela(
                                            IdTributo,
                                            parceladocArrecadacao.DocArrecadacao.DataVencimento,
                                            parceladocArrecadacao.Parcela.DataVencimento,
                                            parceladocArrecadacao.Parcela.ValorParcela);

            return multa;
        }

        private void lblValorParcela_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();

            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);

            lblValorParcela.Text =
                Singleton<UfirBLL>.Instance.ConverteUfirParaReal(parcelaDocArrecadacao.Parcela.ValorParcela, exercicio).ToString("C");
        }

        private void lblSubTotal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();

            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);

            double multa = Singleton<ParcelaBLL>.Instance.calculaMultaParcela(
                                            IdTributo,
                                            parcelaDocArrecadacao.DocArrecadacao.DataVencimento,
                                            parcelaDocArrecadacao.Parcela.DataVencimento,
                                            parcelaDocArrecadacao.Parcela.ValorParcela);

            double juros = Singleton<ParcelaBLL>.Instance.calculaJurosParcela(
                                            IdTributo,
                                            parcelaDocArrecadacao.DocArrecadacao.DataVencimento,
                                            parcelaDocArrecadacao.Parcela.DataVencimento,
                                            parcelaDocArrecadacao.Parcela.ValorParcela);

            double subTotal = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(parcelaDocArrecadacao.Parcela.ValorParcela, exercicio) +
                Singleton<UfirBLL>.Instance.ConverteUfirParaReal(juros, exercicio) +
                Singleton<UfirBLL>.Instance.ConverteUfirParaReal(multa, exercicio);
            lblSubTotal.Text = subTotal.ToString("C");

        }

        private void lblTotal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();

            exercicio = Singleton<ParcelaBLL>.Instance.RetornaDataParcelamento(parcelaDocArrecadacao.Parcela.Id);

            double multa = Singleton<ParcelaBLL>.Instance.calculaMultaParcela(
                                            IdTributo,
                                            parcelaDocArrecadacao.DocArrecadacao.DataVencimento,
                                            parcelaDocArrecadacao.Parcela.DataVencimento,
                                            parcelaDocArrecadacao.Parcela.ValorParcela);

            double juros = Singleton<ParcelaBLL>.Instance.calculaJurosParcela(
                                            IdTributo,
                                            parcelaDocArrecadacao.DocArrecadacao.DataVencimento,
                                            parcelaDocArrecadacao.Parcela.DataVencimento,
                                            parcelaDocArrecadacao.Parcela.ValorParcela);

            double total = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(parcelaDocArrecadacao.Parcela.ValorParcela, exercicio) + Singleton<UfirBLL>.Instance.ConverteUfirParaReal(juros, exercicio) +
                Singleton<UfirBLL>.Instance.ConverteUfirParaReal(multa, exercicio) - Singleton<UfirBLL>.Instance.ConverteUfirParaReal(parcelaDocArrecadacao.Desconto, exercicio);
            lblTotal.Text = total.ToString("C");
        }

        private void xrLabel1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)bsParcela.Current;
            //xrLabel1.Text = parcelaDocArrecadacao.Parcela.NroParcela.ToString();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

        private void GuiaRecolhimentoParcelasParcela_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }
    }
}
