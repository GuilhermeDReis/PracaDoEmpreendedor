using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class BoletoBicim : DevExpress.XtraReports.UI.XtraReport
    {
        public BoletoBicim(XtraReport boleto)
        {
            InitializeComponent();

            subRepBoleto.ReportSource = boleto;
        }
    }
}
