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
    public partial class GuiaRecolhimentoParcelasParcelaGuia : DevExpress.XtraReports.UI.XtraReport
    {
        public GuiaRecolhimentoParcelasParcelaGuia()
        {
            InitializeComponent();
        }
        private List<DaParcelamentoCDL.Lancamento> _listaLancamentos;

        public List<DaParcelamentoCDL.Lancamento> ListaLancamentos
        {
            get { return _listaLancamentos; }
            set { _listaLancamentos = value; }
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
            bsParcela.DataSource = ListaLancamentos;
        }

        /*  private void xrLabel4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
          {
              ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();
              double juros = calculaJurosParcela(parcelaDocArrecadacao);
              juros = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(juros, parcelaDocArrecadacao.Parcela.DataVencimento.Year);
              lblJuros.Text = juros.ToString("C");
          }*/

        /*  private double calculaJurosParcela(ParcelaDocArrecadacaoCDL parceladocArrecadacao)
          {
              double juros = Singleton<ParcelaBLL>.Instance.calculaJurosParcela(
                                              IdTributo,
                                              parceladocArrecadacao.DocArrecadacao.DataVencimento,
                                              parceladocArrecadacao.Parcela.DataVencimento,
                                              parceladocArrecadacao.Parcela.ValorParcela);

              return juros;
          }*/

        /*  private void lblMulta_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
          {
              ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();
              double multa = calculaMultaParcela(parcelaDocArrecadacao);
              multa = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(multa, parcelaDocArrecadacao.Parcela.DataVencimento.Year);
              lblMulta.Text = multa.ToString("C");
          }*/

        /* private double calculaMultaParcela(ParcelaDocArrecadacaoCDL parceladocArrecadacao)
         {
             double multa = Singleton<ParcelaBLL>.Instance.calculaMultaParcela(
                                             IdTributo,
                                             parceladocArrecadacao.DocArrecadacao.DataVencimento,
                                             parceladocArrecadacao.Parcela.DataVencimento,
                                             parceladocArrecadacao.Parcela.ValorParcela);

             return multa;
         }*/

        /*    private void lblValorParcela_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
            {
                ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();
                lblValorParcela.Text =
                    Singleton<UfirBLL>.Instance.ConverteUfirParaReal(
                        parcelaDocArrecadacao.Parcela.ValorParcela,
                        parcelaDocArrecadacao.Parcela.DataVencimento.Year).ToString("C");
            }*/

        private void lblSubTotal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            DaParcelamentoCDL.Lancamento parcelaDocArrecadacao = (DaParcelamentoCDL.Lancamento)GetCurrentRow();

            lblSubTotal.Text = (parcelaDocArrecadacao.PrincAtualizado + parcelaDocArrecadacao.Juros + parcelaDocArrecadacao.Multa).ToString("C");

        }

        /*  private void lblTotal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
          {
              ParcelaDocArrecadacaoCDL parcelaDocArrecadacao = (ParcelaDocArrecadacaoCDL)GetCurrentRow();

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

              double total = parcelaDocArrecadacao.Parcela.ValorParcela + juros + multa - parcelaDocArrecadacao.Desconto;
              lblTotal.Text = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(total, parcelaDocArrecadacao.Parcela.DataVencimento.Year).ToString("C");
          }*/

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
