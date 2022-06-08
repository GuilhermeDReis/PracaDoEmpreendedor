namespace FEESC.Report.Siatu.Boleto
{
    partial class GuiaRecolhimentoParcelasParcela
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
            this.components = new System.ComponentModel.Container();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.lblSubTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.lblMulta = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.lblDesconto = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblJuros = new DevExpress.XtraReports.UI.XRLabel();
            this.lblValorParcela = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.bsParcela = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.bsParcela)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblSubTotal,
            this.lblMulta,
            this.lblTotal,
            this.lblDesconto,
            this.xrLabel2,
            this.xrLabel1,
            this.lblJuros,
            this.lblValorParcela});
            this.Detail.HeightF = 14F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.Detail.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.Detail_BeforePrint);
            // 
            // lblSubTotal
            // 
            this.lblSubTotal.Font = new System.Drawing.Font("Arial", 8F);
            this.lblSubTotal.LocationFloat = new DevExpress.Utils.PointFloat(458.8714F, 0F);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblSubTotal.SizeF = new System.Drawing.SizeF(92.83334F, 14F);
            this.lblSubTotal.StylePriority.UseFont = false;
            this.lblSubTotal.StylePriority.UseTextAlignment = false;
            this.lblSubTotal.Text = "Sub Total(R$)";
            this.lblSubTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.lblSubTotal.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lblSubTotal_BeforePrint);
            // 
            // lblMulta
            // 
            this.lblMulta.Font = new System.Drawing.Font("Arial", 8F);
            this.lblMulta.LocationFloat = new DevExpress.Utils.PointFloat(372.2222F, 0F);
            this.lblMulta.Name = "lblMulta";
            this.lblMulta.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblMulta.SizeF = new System.Drawing.SizeF(71.83331F, 14F);
            this.lblMulta.StylePriority.UseFont = false;
            this.lblMulta.StylePriority.UseTextAlignment = false;
            this.lblMulta.Text = "lblMulta";
            this.lblMulta.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.lblMulta.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lblMulta_BeforePrint);
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Arial", 8F);
            this.lblTotal.LocationFloat = new DevExpress.Utils.PointFloat(673.17F, 0F);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblTotal.SizeF = new System.Drawing.SizeF(74.83331F, 14F);
            this.lblTotal.StylePriority.UseFont = false;
            this.lblTotal.StylePriority.UseTextAlignment = false;
            this.lblTotal.Text = "lblTotal";
            this.lblTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.lblTotal.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lblTotal_BeforePrint);
            // 
            // lblDesconto
            // 
            this.lblDesconto.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Desconto", "{0:c}")});
            this.lblDesconto.Font = new System.Drawing.Font("Arial", 8F);
            this.lblDesconto.LocationFloat = new DevExpress.Utils.PointFloat(566.5208F, 0F);
            this.lblDesconto.Name = "lblDesconto";
            this.lblDesconto.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblDesconto.SizeF = new System.Drawing.SizeF(91.83331F, 14F);
            this.lblDesconto.StylePriority.UseFont = false;
            this.lblDesconto.StylePriority.UseTextAlignment = false;
            this.lblDesconto.Text = "lblDesconto";
            this.lblDesconto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // xrLabel2
            // 
            this.xrLabel2.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Parcela.DataVencimento", "{0:dd/MM/yyyy}")});
            this.xrLabel2.Font = new System.Drawing.Font("Arial", 8F);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(70.19096F, 0F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(81.83334F, 14F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.Text = "xrLabel2";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // xrLabel1
            // 
            this.xrLabel1.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Parcela.NroParcela")});
            this.xrLabel1.Font = new System.Drawing.Font("Arial", 8F);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(59.375F, 14F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = "xrLabel1";
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.xrLabel1.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel1_BeforePrint);
            // 
            // lblJuros
            // 
            this.lblJuros.Font = new System.Drawing.Font("Arial", 8F);
            this.lblJuros.LocationFloat = new DevExpress.Utils.PointFloat(284.7812F, 0F);
            this.lblJuros.Name = "lblJuros";
            this.lblJuros.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblJuros.SizeF = new System.Drawing.SizeF(72.625F, 14F);
            this.lblJuros.StylePriority.UseFont = false;
            this.lblJuros.StylePriority.UseTextAlignment = false;
            this.lblJuros.Text = "lblJuros";
            this.lblJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.lblJuros.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrLabel4_BeforePrint);
            // 
            // lblValorParcela
            // 
            this.lblValorParcela.Font = new System.Drawing.Font("Arial", 8F);
            this.lblValorParcela.LocationFloat = new DevExpress.Utils.PointFloat(166.8403F, 0F);
            this.lblValorParcela.Name = "lblValorParcela";
            this.lblValorParcela.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.lblValorParcela.SizeF = new System.Drawing.SizeF(103.125F, 14F);
            this.lblValorParcela.StylePriority.UseFont = false;
            this.lblValorParcela.StylePriority.UseTextAlignment = false;
            this.lblValorParcela.Text = "lblValorParcela";
            this.lblValorParcela.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.lblValorParcela.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.lblValorParcela_BeforePrint);
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 36.54167F;
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 15F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // bsParcela
            // 
            this.bsParcela.DataSource = typeof(FEESC.Model.CDL.Siatu.ParcelaDocArrecadacaoCDL);
            // 
            // GuiaRecolhimentoParcelasParcela
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.DataSource = this.bsParcela;
            this.Font = new System.Drawing.Font("Arial", 9.75F);
            this.Margins = new System.Drawing.Printing.Margins(17, 21, 37, 15);
            this.Version = "11.1";
            this.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.GuiaRecolhimentoParcelasParcela_BeforePrint);
            ((System.ComponentModel.ISupportInitialize)(this.bsParcela)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRLabel lblSubTotal;
        private DevExpress.XtraReports.UI.XRLabel lblMulta;
        private DevExpress.XtraReports.UI.XRLabel lblTotal;
        private DevExpress.XtraReports.UI.XRLabel lblDesconto;
        private DevExpress.XtraReports.UI.XRLabel xrLabel2;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRLabel lblJuros;
        private DevExpress.XtraReports.UI.XRLabel lblValorParcela;
        private System.Windows.Forms.BindingSource bsParcela;
    }
}
