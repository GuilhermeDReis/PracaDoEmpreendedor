namespace FEESC.Report.Siatu.Boleto.DividasAtivas
{
    partial class GuiaRecolhimentoDA
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.subRelAnexoTermo2 = new DevExpress.XtraReports.UI.XRSubreport();
            this.xrPageBreak3 = new DevExpress.XtraReports.UI.XRPageBreak();
            this.subRelTermo2 = new DevExpress.XtraReports.UI.XRSubreport();
            this.xrPageBreak2 = new DevExpress.XtraReports.UI.XRPageBreak();
            this.subRelAnexoTermo1 = new DevExpress.XtraReports.UI.XRSubreport();
            this.xrPageBreak1 = new DevExpress.XtraReports.UI.XRPageBreak();
            this.subRelTermo1 = new DevExpress.XtraReports.UI.XRSubreport();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.xrPageBreak4 = new DevExpress.XtraReports.UI.XRPageBreak();
            this.subRelBoleto = new DevExpress.XtraReports.UI.XRSubreport();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.subRelBoleto,
            this.xrPageBreak4,
            this.subRelAnexoTermo2,
            this.xrPageBreak3,
            this.subRelTermo2,
            this.xrPageBreak2,
            this.subRelAnexoTermo1,
            this.xrPageBreak1,
            this.subRelTermo1});
            this.Detail.HeightF = 123F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Detail.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.Detail_BeforePrint);
            // 
            // subRelAnexoTermo2
            // 
            this.subRelAnexoTermo2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 75F);
            this.subRelAnexoTermo2.Name = "subRelAnexoTermo2";
            this.subRelAnexoTermo2.SizeF = new System.Drawing.SizeF(796F, 23F);
            // 
            // xrPageBreak3
            // 
            this.xrPageBreak3.LocationFloat = new DevExpress.Utils.PointFloat(0F, 72.99998F);
            this.xrPageBreak3.Name = "xrPageBreak3";
            // 
            // subRelTermo2
            // 
            this.subRelTermo2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 50F);
            this.subRelTermo2.Name = "subRelTermo2";
            this.subRelTermo2.SizeF = new System.Drawing.SizeF(796F, 23F);
            // 
            // xrPageBreak2
            // 
            this.xrPageBreak2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 47.99998F);
            this.xrPageBreak2.Name = "xrPageBreak2";
            // 
            // subRelAnexoTermo1
            // 
            this.subRelAnexoTermo1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 25F);
            this.subRelAnexoTermo1.Name = "subRelAnexoTermo1";
            this.subRelAnexoTermo1.SizeF = new System.Drawing.SizeF(796F, 23F);
            // 
            // xrPageBreak1
            // 
            this.xrPageBreak1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 22.99999F);
            this.xrPageBreak1.Name = "xrPageBreak1";
            // 
            // subRelTermo1
            // 
            this.subRelTermo1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.subRelTermo1.Name = "subRelTermo1";
            this.subRelTermo1.SizeF = new System.Drawing.SizeF(796F, 23F);
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 11F;
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 0F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.BottomMargin.Visible = false;
            // 
            // xrPageBreak4
            // 
            this.xrPageBreak4.LocationFloat = new DevExpress.Utils.PointFloat(0F, 97.99998F);
            this.xrPageBreak4.Name = "xrPageBreak4";
            // 
            // subRelBoleto
            // 
            this.subRelBoleto.LocationFloat = new DevExpress.Utils.PointFloat(0F, 99.99997F);
            this.subRelBoleto.Name = "subRelBoleto";
            this.subRelBoleto.SizeF = new System.Drawing.SizeF(796F, 23F);
            // 
            // GuiaRecolhimentoDA
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.Margins = new System.Drawing.Printing.Margins(16, 15, 11, 0);
            this.PageHeight = 1169;
            this.PageWidth = 827;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "11.1";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRSubreport subRelTermo1;
        private DevExpress.XtraReports.UI.XRSubreport subRelAnexoTermo1;
        private DevExpress.XtraReports.UI.XRPageBreak xrPageBreak1;
        private DevExpress.XtraReports.UI.XRPageBreak xrPageBreak2;
        private DevExpress.XtraReports.UI.XRSubreport subRelTermo2;
        private DevExpress.XtraReports.UI.XRPageBreak xrPageBreak3;
        private DevExpress.XtraReports.UI.XRSubreport subRelAnexoTermo2;
        private DevExpress.XtraReports.UI.XRSubreport subRelBoleto;
        private DevExpress.XtraReports.UI.XRPageBreak xrPageBreak4;
    }
}
