using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoParcelasHabitacaoParcelas : DevExpress.XtraReports.UI.XtraReport
    {
        public GuiaRecolhimentoParcelasHabitacaoParcelas()
        {
            InitializeComponent();
        }

        public int IdTributo { get; set; }
        public string NumeroExercicioProcesso { get; set; }
        public IList<DaParcelamentoCDL.Lancamento> ListaLancamentos { get; set; }

        private double somaTotal = 0;

        public void GerarRelatorio()
        {
            bsParcela.DataSource = ListaLancamentos;
        }

        private void lblSubTotal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            DaParcelamentoCDL.Lancamento parcelaDocArrecadacao = (DaParcelamentoCDL.Lancamento)GetCurrentRow();

            lblSubTotal.Text = (parcelaDocArrecadacao.PrincAtualizado + parcelaDocArrecadacao.Juros + parcelaDocArrecadacao.Multa).ToString("C");

        }

        private void lblProcesso_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lblProcesso.Text = NumeroExercicioProcesso;
        }
    }
}
