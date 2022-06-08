using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.Collections.Generic;

namespace FEESC.Report.Siatu.Boleto.DividasAtivas
{
    public partial class TermoConfissaoDA : DevExpress.XtraReports.UI.XtraReport
    {
        public Parametros ParamsRelatorio { get; set; }

        public TermoConfissaoDA()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            labelDataFormal.Text = ParamsRelatorio.Parcelamento.DataGeracao.ToString("'Blumenau, ' dd 'de' MMMM 'de' yyyy");
            labelRequerente.Text = Singleton<PessoaBLL>.Instance.SelectByKey(ParamsRelatorio.Parcelamento.IdPessoaRequerente).Nome;
            if (ParamsRelatorio.AtendenteSiatu.Nome != null){
                labelAtendente.Text = ParamsRelatorio.AtendenteSiatu.Nome;
            }
                
            labelTermo.Text = RetornaTextoTermo();
            labelAceite.Text = string.Format(labelAceite.Text, ParamsRelatorio.Parcelamento.DataGeracao.ToString("dd/MM/yyyy"), "decreto 10.050/2013");

            labelNatureza.Text = Singleton<TributoBLL>.Instance.SelectByKey(ParamsRelatorio.Parcelamento.IdTributo).Sigla;
            labelExercicios.Text = ParamsRelatorio.Identificacao.Exercicios;
            labelCidade.Text = ParamsRelatorio.Identificacao.Municipio;
            labelBairro.Text = ParamsRelatorio.Identificacao.Bairro;
            labelEndComp.Text = ParamsRelatorio.Identificacao.Logradouro;
            labelCpfCnpjCmc.Text = ParamsRelatorio.Identificacao.CpfCnpjCmc;
            labelDevedor.Text = ParamsRelatorio.Identificacao.Nome;
            labelCmcNrCad.Text = ParamsRelatorio.Identificacao.Cadastro;
            labelValorTotal.Text = ParamsRelatorio.ValorTotal.ToString("N2");
        }

        private string RetornaTextoTermo()
        {
            DaParcConfissaoCDL termoParc = Singleton<DaParcConfissaoBLL>.Instance.GetParcConfissaoParcelamento(ParamsRelatorio.Parcelamento.Id);
            return "TERMO DE CONFISSÃO DE DÍVIDA E PROMESSA DE PAGAMENTO DE DÉBITO FISCAL INSCRITO\r\nEM DÍVIDA ATIVA No. " + termoParc.Numero + "/" + termoParc.Exercicio;
        }

        public class Parametros
        {
            public DaParcelamentoCDL Parcelamento { get; set; }
            public DaParcelamentoCDL.IdentificacaoRelatorioParcelamentoDA Identificacao { get; set; }
            public decimal ValorTotal { get; set; }
            public UsuarioCDL AtendenteSiatu = new UsuarioCDL();
        }
    }
}
