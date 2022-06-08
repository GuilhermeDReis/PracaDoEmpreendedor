using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;

namespace FEESC.Report.Siatu.Boleto.ISSHomologado
{
    public partial class TermoConfissaoDividaISSHomolog : DevExpress.XtraReports.UI.XtraReport
    {
        public int IdPessoa { get; set; }
        public int NrTermoConfissao { get; set; }
        public decimal ValorTotal { get; set; }
        public DateTime DataTermo { get; set; }

        public TermoConfissaoDividaISSHomolog()
        {
            InitializeComponent();
        }

        private void TermoConfissaoDividaISSHomolog_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            labelTermoAceite.Text = string.Format(labelTermoAceite.Text, DataTermo.ToString("dd/MM/yyyy"));

            xrLabelDataFormal.Text = DataTermo.ToString("'Blumenau, ' dd 'de' MMMM 'de' yyyy");

            var table = Singleton<FiscalizacaoBLL>.Instance.RetornaDadosFiscalizacaoPessoaRelatorio(IdPessoa);
            if (table == null)
                return;

            xrLabelCmc.Text = Convert.ToString(table["CMC"]);
            xrLabelDevedor.Text = Convert.ToString(table["CONTRIBUINTE"]);
            xrLabelContribuinte.Text = Convert.ToString(table["CONTRIBUINTE"]);
            xrLabelCnpj.Text = String.Format(@"{0:00\.000\.000\/0000\-00}", Convert.ToInt64(table["CNPJ"]));
            xrLabelFiscal.Text = Convert.ToString(table["FISCAL"]) + " - " + Convert.ToString(table["MATRICULA"]);
            xrLabelValorTotal.Text = ValorTotal.ToString("N2");

            MontarEnderecoBairro(Convert.ToInt32(table["ID_ENDERECO_FISICO"]));

            xrLabelNrTermo.Text = "Nº " + NrTermoConfissao + "/" + DataTermo.Year;
        }

        private void MontarEnderecoBairro(int idEndFisico)
        {
            var table = Singleton<FiscalizacaoBLL>.Instance.RetornaEnderecoPessoaFiscalizacao(idEndFisico);
            if (table == null)
                return;

            xrLabelEndereco.Text = Convert.ToString(table["endereco"]);
            xrLabelBairro.Text = Convert.ToString(table["bairro"]);
        }

    }
}
