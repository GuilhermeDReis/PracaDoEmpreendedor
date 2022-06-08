using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;

namespace FEESC.Report.Siatu.Boleto.DividasAtivas
{
    public partial class TermoEAnexo : DevExpress.XtraReports.UI.XtraReport
    {
        public Parametros ParamsRelatorio { get; set; }

        public TermoEAnexo()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            TermoConfissaoDA termoConfissao1 = new TermoConfissaoDA
            {
                ParamsRelatorio = new TermoConfissaoDA.Parametros
                {
                    Parcelamento = ParamsRelatorio.Parcelamento,
                    Identificacao = ParamsRelatorio.Identificacao,
                    ValorTotal = ParamsRelatorio.ValorTotal
                }
            };
            subRelTermo1.ReportSource = termoConfissao1;

            TermoConfissaoDA termoConfissao2 = new TermoConfissaoDA
            {
                ParamsRelatorio = new TermoConfissaoDA.Parametros
                {
                    Parcelamento = ParamsRelatorio.Parcelamento,
                    Identificacao = ParamsRelatorio.Identificacao,
                    ValorTotal = ParamsRelatorio.ValorTotal
                }
            };
            subRelTermo2.ReportSource = termoConfissao2;

            AnexoTermoDA anexo = new AnexoTermoDA
            {
                ParamsRelatorio = new AnexoTermoDA.Parametros
                {
                    Parcelamento = ParamsRelatorio.Parcelamento,
                    Identificacao = ParamsRelatorio.Identificacao,
                    ValorTotal = ParamsRelatorio.ValorTotal,
                    Parcelas = ParamsRelatorio.Parcelas,
                    Lancamentos = ParamsRelatorio.Lancamentos,
                    Cadastros = ParamsRelatorio.Cadastros,
                    ValorReducaoMulta = ParamsRelatorio.ValorReducaoMulta
                }
            };
            subRelAnexoTermo1.ReportSource = anexo;

            AnexoTermoDA anexo2 = new AnexoTermoDA
            {
                ParamsRelatorio = new AnexoTermoDA.Parametros
                {
                    Parcelamento = ParamsRelatorio.Parcelamento,
                    Identificacao = ParamsRelatorio.Identificacao,
                    ValorTotal = ParamsRelatorio.ValorTotal,
                    Parcelas = ParamsRelatorio.Parcelas,
                    Lancamentos = ParamsRelatorio.Lancamentos,
                    Cadastros = ParamsRelatorio.Cadastros,
                    ValorReducaoMulta = ParamsRelatorio.ValorReducaoMulta
                }
            };
            subRelAnexoTermo2.ReportSource = anexo2;
        }

        public class Parametros
        {
            public DaParcelamentoCDL Parcelamento { get; set; }
            public DaParcelamentoCDL.IdentificacaoRelatorioParcelamentoDA Identificacao { get; set; }
            public List<DaParcelamentoCDL.Parcela> Parcelas { get; set; }
            public List<DaParcelamentoCDL.Lancamento> Lancamentos { get; set; }
            public decimal ValorReducaoMulta { get; set; }
            public decimal ValorTotal { get; set; }
            public string Cadastros { get; set; }
            public List<ParcelaCDL> ParcelasGeradas { get; set; }
        }

    }
}
