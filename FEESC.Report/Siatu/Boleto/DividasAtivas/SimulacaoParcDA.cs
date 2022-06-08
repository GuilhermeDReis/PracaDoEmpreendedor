using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using System.Linq;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Report.Siatu.Boleto.DividasAtivas
{
    public partial class SimulacaoParcDA : DevExpress.XtraReports.UI.XtraReport
    {
        public ParametrosRelatorio Parametros { get; set; }

        public SimulacaoParcDA()
        {
            InitializeComponent();
        }

        private void SimulacaoParcISSHomolog_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            labelDataSimulacao.Text = DateTime.Now.ToString("(dd/MM/yyyy)");

            if (Parametros == null)
                return;

            labelNatureza.Text = Parametros.Tributo.Sigla;
            labelCidade.Text = Parametros.Identificacao.Municipio;
            labelBairro.Text = Parametros.Identificacao.Bairro;
            labelEndComp.Text = Parametros.Identificacao.Logradouro;
            labelCpfCnpjCmc.Text = Parametros.Identificacao.CpfCnpjCmc;
            labelNome.Text = Parametros.Identificacao.Nome;
            labelCmcNrCadastro.Text = Parametros.Identificacao.Cadastro;

            cellDescDataInsc.Text = Parametros.Identificacao.DescricaoDataExercicio;
            cellDescExercicio.Text = Parametros.Identificacao.DescricaoExercicio;

            tablePeriodoRef.Rows.Clear();

            CarregarLancamentos();
            CarregarInfoParcelamento();
            CarregarParcelas();
        }

        private void CarregarLancamentos()
        {
            foreach (var lancamento in Parametros.Lancamentos)
            {
                XRTableRow row = new XRTableRow();

                XRTableCell cell = new XRTableCell();
                cell.Text = lancamento.Exercicio.ToString();
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.WidthF = 141.54F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Text = lancamento.Data.ToString("dd/MM/yyyy");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                cell.WidthF = 124.75F;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = lancamento.PrincAtualizado.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 124.79F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = lancamento.Juros.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 85.29F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = lancamento.Multa.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 86.46F;
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = lancamento.Total.ToString("N2");
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.WidthF = 149.17F;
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
            cellLabelTotal.WidthF = 562.83F;
            cellLabelTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellLabelTotal.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom | DevExpress.XtraPrinting.BorderSide.Right;

            rowTotal.Cells.Add(cellLabelTotal);

            XRTableCell cellTotal = new XRTableCell();
            cellTotal.Text = Parametros.Lancamentos.Sum(item => item.Total).ToString("N2");
            cellTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellTotal.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
            cellTotal.WidthF = 149.17F;
            cellTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellTotal.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;

            rowTotal.Cells.Add(cellTotal);

            tablePeriodoRef.Rows.Add(rowTotal);
        }

        private void CarregarInfoParcelamento()
        {
            cellRedMulta.Text = Parametros.ValorReducaoMulta.ToString("N2");
            cellNrParcelas.Text = Parametros.Parcelas.Count.ToString();
            cellAbatimento.Text = "0";
            cellAmortizacao.Text = ((decimal)(Parametros.ValorTotal / Parametros.Parcelas.Count)).ToString("N2");
            cellVlParcelado.Text = Parametros.ValorTotal.ToString("N2");
            cellData1aParcela.Text = Parametros.Parcelas[0].DataPagamento.ToString("dd/MM/yyyy");
            cellExercicios.Text = Parametros.Identificacao.Exercicios;
        }

        private void CarregarParcelas()
        {
            foreach (var parcela in Parametros.Parcelas)
            {
                XRTableRow row = new XRTableRow();

                XRTableCell cell = new XRTableCell();
                cell.Text = parcela.Numero.ToString();
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 96;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.DataPagamento.ToString("dd/MM/yyyy");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.WidthF = 146;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.Juros.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 123;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.SaldoDevedor.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 140;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.Valor.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 207;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                tableSituacaoParcelas.Rows.Add(row);
            }

            XRTableRow rowTotal = new XRTableRow();
            XRTableCell cellLabelTotal = new XRTableCell();
            cellLabelTotal.Text = "Total";
            cellLabelTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellLabelTotal.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
            cellLabelTotal.WidthF = 505F;
            cellLabelTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellLabelTotal.Borders = DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom | DevExpress.XtraPrinting.BorderSide.Right;

            rowTotal.Cells.Add(cellLabelTotal);

            XRTableCell cellTotal = new XRTableCell();
            cellTotal.Text = Parametros.Parcelas.Sum(item => item.Valor).ToString("N2");
            cellTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellTotal.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
            cellTotal.WidthF = 207F;
            cellTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellTotal.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;

            rowTotal.Cells.Add(cellTotal);

            tableSituacaoParcelas.Rows.Add(rowTotal);
        }

        public class ParametrosRelatorio
        {
            public decimal ValorReducaoMulta { get; set; }
            public decimal ValorTotal { get; set; }
            public List<DaParcelamentoCDL.Parcela> Parcelas { get; set; }
            public List<DaParcelamentoCDL.Lancamento> Lancamentos { get; set; }
            public TributoCDL Tributo { get; set; }
            public DaParcelamentoCDL.IdentificacaoRelatorioParcelamentoDA Identificacao { get; set; }
        }

    }
}
