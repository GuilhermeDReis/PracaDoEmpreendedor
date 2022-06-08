using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.PracaEmpreendedor;
using System.Collections.Generic;

namespace FEESC.Report.BICIM
{
    public partial class SubRelatorioSocios : DevExpress.XtraReports.UI.XtraReport
    {
        public SubRelatorioSocios()
        {
            InitializeComponent();
        }

        public void Carregar(List<BcSocioCDL> listaSocios)
        {
            bindingSource1.DataSource = listaSocios;
        }
    }
}
