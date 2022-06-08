using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System;

namespace FEESC.Report.Siatu.Boleto.DividasAtivas
{
    public partial class GuiaRecolhimentoDA : DevExpress.XtraReports.UI.XtraReport
    {
        public Parametros ParamsRelatorio { get; set; }
        public Parametros_da_delphi ParamsRelatorio_delphi { get; set; }

        public GuiaRecolhimentoDA()
        {
            InitializeComponent();
        }

        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
            if (ParamsRelatorio_delphi != null)
            {
                TermoConfissaoDA termoConfissaoDelphi = new TermoConfissaoDA
                {
                    ParamsRelatorio = new TermoConfissaoDA.Parametros
                    {
                        Parcelamento = ParamsRelatorio_delphi.da_parcelamento,
                        Identificacao = ParamsRelatorio_delphi.Identificacao_da,
                        ValorTotal = ParamsRelatorio_delphi.ValorTotal,
                        AtendenteSiatu = ParamsRelatorio_delphi.Atendente
                    }
                };
                subRelTermo1.ReportSource = termoConfissaoDelphi;

                TermoConfissaoDA termoConfissao2Delphi = new TermoConfissaoDA
                {
                    ParamsRelatorio = new TermoConfissaoDA.Parametros
                    {
                        Parcelamento = ParamsRelatorio_delphi.da_parcelamento,
                        Identificacao = ParamsRelatorio_delphi.Identificacao_da,
                        ValorTotal = Convert.ToDecimal(ParamsRelatorio_delphi.ValorTotal),
                        AtendenteSiatu = ParamsRelatorio_delphi.Atendente
                    }
                };
                subRelTermo2.ReportSource = termoConfissao2Delphi;

                AnexoTermoDA anexoDelphi = new AnexoTermoDA
                {
                    ParamsRelatorio = new AnexoTermoDA.Parametros
                    {
                        Parcelamento = ParamsRelatorio_delphi.da_parcelamento,
                        Identificacao = ParamsRelatorio_delphi.Identificacao_da,
                        ValorTotal =  Convert.ToDecimal(ParamsRelatorio_delphi.ValorTotal),
                        Parcelas = ParamsRelatorio_delphi.Parcelas,
                        Lancamentos = ParamsRelatorio_delphi.Lancamentos,
                        Cadastros = ParamsRelatorio_delphi.Cadastros,
                        ValorReducaoMulta = ParamsRelatorio_delphi.ValorReducaoMulta
                    }
                };
                subRelAnexoTermo1.ReportSource = anexoDelphi;

                AnexoTermoDA anexo2Delphi = new AnexoTermoDA
                {
                    ParamsRelatorio = new AnexoTermoDA.Parametros
                    {
                        Parcelamento = ParamsRelatorio_delphi.da_parcelamento,
                        Identificacao = ParamsRelatorio_delphi.Identificacao_da,
                        ValorTotal = Convert.ToDecimal(ParamsRelatorio_delphi.ValorTotal),
                        Parcelas = ParamsRelatorio_delphi.Parcelas,
                        Lancamentos = ParamsRelatorio_delphi.Lancamentos,
                        Cadastros = ParamsRelatorio_delphi.Cadastros,
                        ValorReducaoMulta = ParamsRelatorio_delphi.ValorReducaoMulta
                    }
                };
                subRelAnexoTermo2.ReportSource = anexo2Delphi;

                Dictionary<int, int> dicParcelas = new Dictionary<int, int>();
                for (int i = 0; i < ParamsRelatorio_delphi.ParcelasGeradas.Count; i++)
                {
                    dicParcelas.Add(ParamsRelatorio_delphi.DocsArrecadacao[i].Id, ParamsRelatorio_delphi.ParcelasGeradas[i].NroParcela);
                }

                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(ParamsRelatorio_delphi.Lancamentos[0].IdLancamento);
                
                InformacoesBoleto relBoleto = new InformacoesBoleto(lancamento, lancamento.Tributo, ParamsRelatorio_delphi.DocsArrecadacao, ParamsRelatorio_delphi.da_parcelamento, dicParcelas, ParamsRelatorio_delphi.Identificacao_da.Exercicios);
                relBoleto.LogoBanco = ParamsRelatorio_delphi.BoletoImagem;
                subRelBoleto.ReportSource = relBoleto;

            }
            else
            {
                TermoConfissaoDA termoConfissao1 = new TermoConfissaoDA
                {
                    ParamsRelatorio = new TermoConfissaoDA.Parametros
                    {
                        Parcelamento = ParamsRelatorio.Parcelamento,
                        Identificacao = ParamsRelatorio.Identificacao,
                        ValorTotal = ParamsRelatorio.ValorTotal,
                        AtendenteSiatu = ParamsRelatorio.Atendente
                    }
                };
                subRelTermo1.ReportSource = termoConfissao1;

                TermoConfissaoDA termoConfissao2 = new TermoConfissaoDA
                {
                    ParamsRelatorio = new TermoConfissaoDA.Parametros
                    {
                        Parcelamento = ParamsRelatorio.Parcelamento,
                        Identificacao = ParamsRelatorio.Identificacao,
                        ValorTotal = ParamsRelatorio.ValorTotal,
                        AtendenteSiatu = ParamsRelatorio.Atendente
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
            

                Dictionary<int, int> dicParcelas = new Dictionary<int, int>();
                for (int i = 0; i < ParamsRelatorio.ParcelasGeradas.Count; i++)
                {
                    dicParcelas.Add(ParamsRelatorio.DocsArrecadacao[i].Id, ParamsRelatorio.ParcelasGeradas[i].NroParcela);
                }

                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(ParamsRelatorio.Lancamentos[0].IdLancamento);

                InformacoesBoleto relBoleto = new InformacoesBoleto(lancamento, lancamento.Tributo, ParamsRelatorio.DocsArrecadacao, ParamsRelatorio.Parcelamento, dicParcelas, ParamsRelatorio.Identificacao.Exercicios);
                relBoleto.LogoBanco = ParamsRelatorio.BoletoImagem;
                subRelBoleto.ReportSource = relBoleto;
            }
            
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
            public byte[] BoletoImagem { get; set; }
            public List<DocArrecadacaoCDL> DocsArrecadacao { get; set; }
            public List<ParcelaCDL> ParcelasGeradas { get; set; }
            public UsuarioCDL Atendente;
        }

        public class Parametros_da_delphi
        {
            public DaParcelamentoCDL da_parcelamento;
            public DaParcelamentoCDL.IdentificacaoRelatorioParcelamentoDA Identificacao_da;
            public List<DaParcelamentoCDL.Parcela> Parcelas { get; set; }
            public List<DaParcelamentoCDL.Lancamento> Lancamentos { get; set; }
            public decimal ValorReducaoMulta { get; set; }
            public decimal ValorTotal { get; set; }
            public string Cadastros { get; set; }
            public byte[] BoletoImagem { get; set; }
            public List<DocArrecadacaoCDL> DocsArrecadacao { get; set; }
            public List<ParcelaCDL> ParcelasGeradas { get; set; }
            public UsuarioCDL Atendente;
        
        }

    }
}
