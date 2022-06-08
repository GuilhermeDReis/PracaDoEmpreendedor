using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using System.Linq;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class SimulacaoParcISSHomolog : DevExpress.XtraReports.UI.XtraReport
    {
        public ParametrosRelatorio Parametros { get; set; }

        public SimulacaoParcISSHomolog()
        {
            InitializeComponent();
        }

        private void SimulacaoParcISSHomolog_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            labelDataSimulacao.Text = DateTime.Now.ToString("(dd/MM/yyyy)");

            if (Parametros == null)
                return;

            labelCMC.Text = Parametros.Pessoa.Cmc;
            labelCNPJ.Text = Parametros.Pessoa.CpfCnpjFormatado;
            labelDevedor.Text = Parametros.Pessoa.Nome;
            labelBairro.Text = Parametros.Pessoa.Bairro;
            labelReais.Text = Parametros.ValorTotal.ToString("N2");
            labelFiscal.Text = Parametros.NomeFiscal;
            labelEndereco.Text = Parametros.RetornaEndereco();

            tablePeriodoRef.Rows.Clear();

            CarregarNotificacoes();
            CarregarInfoParcelamento();
            CarregarParcelas();
        }

        private void CarregarNotificacoes()
        {
            foreach (var notificacao in Parametros.Notificacoes)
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
                cell.WidthF = 100.29F;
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
            cellTotal.Text = Parametros.Notificacoes.Sum(item => item.Total).ToString("N2");
            cellTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            cellTotal.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
            cellTotal.WidthF = 100.29F;
            cellTotal.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
            cellTotal.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;

            rowTotal.Cells.Add(cellTotal);

            tablePeriodoRef.Rows.Add(rowTotal);
        }

        private void CarregarInfoParcelamento()
        {
            cellNrParcelas.Text = Parametros.Parcelas.Count.ToString();
            cellRedMulta.Text = (Parametros.PercentualReducaoMulta * 100).ToString();
            cellVlMultaReduzida.Text = (Parametros.Notificacoes.Sum(item => item.Multa) - (Parametros.Notificacoes.Sum(item => item.Multa) * Parametros.PercentualReducaoMulta)).ToString("N2");
            cellAmortizacao.Text = ((decimal)(Parametros.ValorTotal / Parametros.Parcelas.Count)).ToString("N2");
            cellVlParcelado.Text = Parametros.ValorTotal.ToString("N2");
            cellData1aParcela.Text = Parametros.Parcelas[0].DataPagamento.ToString("dd/MM/yyyy");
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
                cell.Text = parcela.SaldoDevedor.ToString("N2");
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
                cell.Font = new Font(new FontFamily("Courier New"), 9.75F, FontStyle.Bold);
                cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0);
                cell.WidthF = 123;
                cell.Borders = DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom;
                row.Cells.Add(cell);

                cell = new XRTableCell();
                cell.Text = parcela.Juros.ToString("N2");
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
            public ViPessoaTodasCDL Pessoa { get; set; }
            public decimal ValorTotal { get; set; }
            public decimal PercentualReducaoMulta { get; set; }
            public string NomeFiscal { get; set; }
            public List<ISSParcelamentoCDL.Notificacao> Notificacoes { get; set; }
            public List<ISSParcelamentoCDL.Parcela> Parcelas { get; set; }

            public string RetornaEndereco()
            {
                string end = Pessoa.Logradouro;
                if (!string.IsNullOrEmpty(Pessoa.Numero))
                    end += ", " + Pessoa.Numero;
                if (!string.IsNullOrEmpty(Pessoa.Complemento))
                    end += ", " + Pessoa.Complemento;

                return end;
            }
        }

    }
}
