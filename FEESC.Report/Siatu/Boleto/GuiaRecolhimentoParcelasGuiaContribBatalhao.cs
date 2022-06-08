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
    public partial class GuiaRecolhimentoParcelasGuiaContribBatalhao : DevExpress.XtraReports.UI.XtraReport
    {
        public GuiaRecolhimentoParcelasGuiaContribBatalhao()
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

        private void srParcelas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasParcelaGuia report = new GuiaRecolhimentoParcelasParcelaGuia();
            report.ListaLancamentos = ListaLancamentos;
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

            foreach (var p in ListaLancamentos)
            {
                somaPrincipalAtualizado += Convert.ToDouble(p.PrincAtualizado);
                somaDesconto += Convert.ToDouble(p.Desconto);
                somaMulta+= Convert.ToDouble(p.Multa);
                somaJuros += Convert.ToDouble(p.Juros);
                somaSubTotal += Convert.ToDouble(p.PrincAtualizado) + Convert.ToDouble(p.Multa) + Convert.ToDouble(p.Juros);

                somaTotal += Convert.ToDouble(p.Total);
            }

            lblSomaTotal.Text = somaTotal.ToString("C");
            lblSomaDesconto.Text = somaDesconto.ToString("C");
            lblSomaJuros.Text = somaJuros.ToString("C");
            lblSomaMulta.Text = somaMulta.ToString("C");
            lblSomaPrincipalAtualizado.Text = somaPrincipalAtualizado.ToString("C");
            lblSomaSubTotal.Text = somaSubTotal.ToString("C");
        }

    }
}
