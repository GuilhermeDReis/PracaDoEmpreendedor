using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.Collections.Generic;
using FEESC.Model.CDL.Siatu;
using System.Linq;

namespace FEESC.Report.Siatu.Boleto.ISSHomologado
{
    public partial class AnexoTermoDividaISSHomolog : DevExpress.XtraReports.UI.XtraReport
    {
        public int NrTermo { get; set; }
        public int IdPessoa { get; set; }
        public List<ISSParcelamentoCDL.Notificacao> Notificacoes { get; set; }
        public List<ISSParcelamentoCDL.Parcela> Parcelas { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal PercentualReducaoMulta { get; set; }
        public DateTime DataTermo { get; set; }

        public AnexoTermoDividaISSHomolog()
        {
            InitializeComponent();
        }

        private void AnexoTermoDividaISSHomolog_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var termo = NrTermo + "/" + DataTermo.Year;
            xrLabelTitulo.Text = string.Format(xrLabelTitulo.Text, termo);
            xrLabelRodape.Text = string.Format(xrLabelRodape.Text, termo);

            var table = Singleton<FiscalizacaoBLL>.Instance.RetornaDadosFiscalizacaoPessoaRelatorio(IdPessoa);
            if (table == null)
                return;

            xrLabelCmc.Text = Convert.ToString(table["CMC"]);
            xrLabelDevedor.Text = Convert.ToString(table["CONTRIBUINTE"]);

            CarregarNotificacoes();
            CarregarInfoParcelamento();
            CarregarParcelas();
        }

        private void CarregarNotificacoes()
        {
            tablePeriodoRef.Rows.Clear();

            foreach (var notificacao in Notificacoes)
            {
                XRTableRow row = new XRTableRow();

                XRTableCell cell = new XRTableCell();
                cell.Text = notificacao.NotificacaoCDL.NumeroNotificacao + "/" + notificacao.NotificacaoCDL.Exercicio;
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.WidthF = 103;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Text = notificacao.NotificacaoCDL.DataEmissao.ToString("dd/MM/yyyy");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                cell.WidthF = 106;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = notificacao.Imposto.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 82;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = notificacao.Correcao.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 74;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = notificacao.Juros.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 68.67F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = notificacao.Multa.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 76.04F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = notificacao.JurosMora.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 102;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = notificacao.Total.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 113.29F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                tablePeriodoRef.Rows.Add(row);
            }

            XRTableRow rowTotal = new XRTableRow();
            XRTableCell cellLabelTotal = new XRTableCell();
            cellLabelTotal.Text = "Total";
            cellLabelTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellLabelTotal.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
            cellLabelTotal.WidthF = 611.71F;
            cellLabelTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellLabelTotal.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom | DevExpress.XtraPrinting.BorderSide.Right;

            rowTotal.Cells.Add(cellLabelTotal);

            XRTableCell cellTotal = new XRTableCell();
            cellTotal.Text = Notificacoes.Sum(item => item.Total).ToString("N2");
            cellTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellTotal.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
            cellTotal.WidthF = 113.29F;
            cellTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellTotal.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;

            rowTotal.Cells.Add(cellTotal);

            tablePeriodoRef.Rows.Add(rowTotal);
        }

        private void CarregarInfoParcelamento()
        {
            cellNrParcelas.Text = Parcelas.Count.ToString();
            cellRedMulta.Text = (PercentualReducaoMulta * 100).ToString();
            cellVlMultaReduzida.Text = (Notificacoes.Sum(item => item.Multa) - (Notificacoes.Sum(item => item.Multa) * PercentualReducaoMulta)).ToString("N2");
            cellAmortizacao.Text = ((decimal)(ValorTotal / Parcelas.Count)).ToString("N2");
            cellVlParcelado.Text = ValorTotal.ToString("N2");
            cellData1aParcela.Text = Parcelas[0].DataPagamento.ToString("dd/MM/yyyy");
        }

        private void CarregarParcelas()
        {
            tableSituacaoParcelas.Rows.Clear();

            foreach (var parcela in Parcelas)
            {
                XRTableRow row = new XRTableRow();

                XRTableCell cell = new XRTableCell();
                cell.Text = parcela.Numero.ToString();
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 100;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.DataPagamento.ToString("dd/MM/yyyy");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.WidthF = 131.25F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.SaldoDevedor.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 138.54F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.Juros.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 145.83F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.Valor.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 209.38F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                tableSituacaoParcelas.Rows.Add(row);
            }

            XRTableRow rowTotal = new XRTableRow();
            XRTableCell cellLabelTotal = new XRTableCell();
            cellLabelTotal.Text = "Total";
            cellLabelTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellLabelTotal.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
            cellLabelTotal.WidthF = 515.62F;
            cellLabelTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellLabelTotal.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom | DevExpress.XtraPrinting.BorderSide.Right;

            rowTotal.Cells.Add(cellLabelTotal);

            XRTableCell cellTotal = new XRTableCell();
            cellTotal.Text = Parcelas.Sum(item => item.Valor).ToString("N2");
            cellTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellTotal.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
            cellTotal.WidthF = 209.38F;
            cellTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellTotal.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;

            rowTotal.Cells.Add(cellTotal);

            tableSituacaoParcelas.Rows.Add(rowTotal);
        }

    }
}
