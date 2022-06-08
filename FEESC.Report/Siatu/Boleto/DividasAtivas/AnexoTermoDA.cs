using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using System.Linq;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL;

namespace FEESC.Report.Siatu.Boleto.DividasAtivas
{
    public partial class AnexoTermoDA : DevExpress.XtraReports.UI.XtraReport
    {
        public Parametros ParamsRelatorio { get; set; }

        public AnexoTermoDA()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            DaParcConfissaoCDL termoParc = Singleton<DaParcConfissaoBLL>.Instance.GetParcConfissaoParcelamento(ParamsRelatorio.Parcelamento.Id);

            labelTermo.Text = string.Format(labelTermo.Text, termoParc.Numero + "/" + termoParc.Exercicio);
            labelTermoFim.Text = string.Format(labelTermoFim.Text, termoParc.Numero + "/" + termoParc.Exercicio);

            labelDevedor.Text = ParamsRelatorio.Identificacao.Nome;
            labelCadastros.Text = ParamsRelatorio.Cadastros;

            cellNrParcelas.Text = ParamsRelatorio.Parcelas.Count.ToString();
            cellExercicios.Text = ParamsRelatorio.Identificacao.Exercicios;
            cellRedMulta.Text = ParamsRelatorio.ValorReducaoMulta.ToString("N2");
            cellVlAbatimento.Text = "0,00";
            cellVlParcelado.Text = ParamsRelatorio.ValorTotal.ToString("N2");
            cellVenc1aParcela.Text = ParamsRelatorio.Parcelas[0].DataPagamento.ToString("dd/MM/yyyy");
            double vlrCustas = DocArrecadacaoBLL.ToReal
                (Convert.ToDouble(ParamsRelatorio.Parcelamento.VlrCustasCartorio), ParamsRelatorio.Parcelamento.DataGeracao);
            cellVlCustasCart.Text = vlrCustas.ToString("#0.00"); 

            CarregarLancamentos();
            CarregarParcelas();
        }

        private void CarregarLancamentos()
        {
            foreach (var lancamento in ParamsRelatorio.Lancamentos)
            {
                XRTableRow row = new XRTableRow();

                XRTableCell cell = new XRTableCell();
                cell.Text = lancamento.Exercicio.ToString();
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.WidthF = 132.67F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.Text = lancamento.Data.ToString("dd/MM/yyyy");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                cell.WidthF = 132.67F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = lancamento.PrincAtualizado.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 132.67F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = lancamento.Juros.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 132.67F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = lancamento.Multa.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 132.67F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = lancamento.Total.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 132.67F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                tablePeriodoRef.Rows.Add(row);
            }

            XRTableRow rowTotal = new XRTableRow();
            XRTableCell cellLabelTotal = new XRTableCell();
            cellLabelTotal.Text = "Total";
            cellLabelTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellLabelTotal.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
            cellLabelTotal.WidthF = 663.35F;
            cellLabelTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellLabelTotal.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom | DevExpress.XtraPrinting.BorderSide.Right;

            rowTotal.Cells.Add(cellLabelTotal);

            XRTableCell cellTotal = new XRTableCell();
            cellTotal.Text = ParamsRelatorio.Lancamentos.Sum(item => item.Total).ToString("N2");
            cellTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellTotal.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
            cellTotal.WidthF = 132.67F;
            cellTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellTotal.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;

            rowTotal.Cells.Add(cellTotal);

            tablePeriodoRef.Rows.Add(rowTotal);
        }

        private void CarregarParcelas()
        {
            foreach (var parcela in ParamsRelatorio.Parcelas)
            {
                XRTableRow row = new XRTableRow();

                XRTableCell cell = new XRTableCell();
                cell.Text = parcela.Numero.ToString();
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 132.67F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.DataPagamento.ToString("dd/MM/yyyy");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.WidthF = 132.67F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.Juros.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 132.67F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.SaldoDevedor.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 132.67F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.Valor.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 265.33F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                tableSituacaoParcelas.Rows.Add(row);
            }

            XRTableRow rowTotal = new XRTableRow();
            XRTableCell cellLabelTotal = new XRTableCell();
            cellLabelTotal.Text = "Total";
            cellLabelTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellLabelTotal.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
            cellLabelTotal.WidthF = 530.68F;
            cellLabelTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellLabelTotal.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom | DevExpress.XtraPrinting.BorderSide.Right;

            rowTotal.Cells.Add(cellLabelTotal);

            XRTableCell cellTotal = new XRTableCell();
            cellTotal.Text = ParamsRelatorio.Parcelas.Sum(item => item.Valor).ToString("N2");
            cellTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellTotal.Font = new Font(new FontFamily("Courier New"), 10F, FontStyle.Bold);
            cellTotal.WidthF = 265.33F;
            cellTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellTotal.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;

            rowTotal.Cells.Add(cellTotal);

            tableSituacaoParcelas.Rows.Add(rowTotal);
        }

        public class Parametros
        {
            public DaParcelamentoCDL Parcelamento { get; set; }
            public DaParcelamentoCDL.IdentificacaoRelatorioParcelamentoDA Identificacao { get; set; }
            public List<DaParcelamentoCDL.Parcela> Parcelas { get; set; }
            public List<DaParcelamentoCDL.Lancamento> Lancamentos { get; set; }
            public decimal ValorTotal { get; set; }
            public decimal ValorReducaoMulta { get; set; }
            public string Cadastros { get; set; }
        }

    }
}
