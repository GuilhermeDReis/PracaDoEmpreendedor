using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Report.Siatu.Imovel;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.Collections.Generic;
using FEESC.Model;
using System.Data;
using FEESC.Model.BLL;
using FEESC.Framework.CDL;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class TermoConfissaoDARefis2013 : DevExpress.XtraReports.UI.XtraReport
    {
        ViParcRefisAbertoPessoaCDL parcelamentoBoleto;
        IList<LancamentoComponenteCDL> lancComp;
        string usuarioEmissao;
        public const string VALORFORMATADO = "#,0.00";
        public TermoConfissaoDARefis2013(ViParcRefisAbertoPessoaCDL parcelamento, string usuario, IList<LancamentoComponenteCDL> componentes)
        {
            lancComp = new List<LancamentoComponenteCDL>();
            lancComp = componentes;
            parcelamentoBoleto = parcelamento;
            usuarioEmissao = usuario;
            InitializeComponent();
        }

        private void TermoConfissaoDARefis2013_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            string SacadoNome = "";
            string SacadoEndereco = "";
            string SacadoCPF_CNPJ = "";
            string execs = "";
            double APrincipal = 0.0;
            double AMultas = 0.0;
            double AJuros = 0.0;
            double ACorrecao = 0.0;
            double ASubTotal = 0.0;
            double ATotalJaPago = 0.0;
            double AMultaInfracao = 0.0;
            double AJurosFiscais = 0.0;
            double AReducaoMulta = 0.0;
            double AReducaoJuros = 0.0;
            double APercentReducao = 0.0;
            double AJurosMulta = 0.0;
            double AAliquota = 0.0;
            double ADevedor = 0.0;
            double ASUMCorrecao = 0.0;
            double ASUMTotalJaPago = 0.0;
            double ASUMReducaoMulta = 0.0;
            double ASUMReducaoJuros = 0.0;
            double ASUMJurosMulta = 0.0;
            double ASUMDevedor = 0.0;
            double ASUMSubTotal = 0.0;
            double AHonorarios = 0.0;
            double Abatimento = 0.0;

            TributoCDL tributoBoleto = Singleton<TributoBLL>.Instance.SelectByKey(parcelamentoBoleto.IdTributo);
            IList<LancamentoCDL> lancs = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.RetornaLancamentosDoParcelamento(parcelamentoBoleto.Id, parcelamentoBoleto.IdTributo);
            LancamentoCDL lancamentoBoleto = lancs[0];

            if (parcelamentoBoleto.VlrAbatimento != null)
                Abatimento = parcelamentoBoleto.VlrAbatimento;

            APercentReducao = Singleton<DocArrecadacaoBLL>.Instance.GetReducaoJurosMulta(parcelamentoBoleto.QtdParcelas, 266);
            foreach (var item in lancs)
            {
                // APercentReducao = GetReducaoJurosMulta(QtdParcela);
                //if (item.IdTributo == 19)

                //Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.AtualizaFichaHomologado(item.Id, DateTime.Today.ToString("dd/MM/yyyy"));

                //String sQuery = @"select t.PRINCIPAL,t.PRINCIPAL_ATUALIZADO,t.JUROS,t.MULTA,t.SUBTOTAL,t.DESCONTO,t.TOTAL," +
                //                  " t.JUROS_FISCAIS,t.CORRECAO,t.MULTA_INFRACAO,t.VALOR_PAGO,t.ID_LANCAMENTO,t.ALIQUOTA" +
                //                  " from TABLE(siatublu.pk_lanc_saldo.fc_retorna_valores_da(" + item.Id.ToString() + "," + tributoBoleto.Id.ToString() + "," +"'"+ parcelamentoBoleto.DataGeracao.ToString("dd/MM/yyyy")+"'" + ")) T";

                // BancoDados bd = new BancoDados(BancoDados.STR_CONEXAO_FEESC);
                //  DataTable tb = bd.GetDataTable(sQuery);

                RetornaValoresDA valoresDa = new RetornaValoresDA();
                valoresDa.CarregaValoresDaPorLancamento(item.Id, tributoBoleto.Id, parcelamentoBoleto.DataGeracao.ToString("dd/MM/yyyy"));

                // foreach (DataRow reg in tb.Rows)
                //  {
                ACorrecao = valoresDa.Correcao;// Convert.ToDouble(reg["CORRECAO"]);
                APrincipal = valoresDa.Principal; //Convert.ToDouble(reg["PRINCIPAL"]);
                AMultas = valoresDa.Multa;// Convert.ToDouble(reg["MULTA"]);
                AJuros = valoresDa.Juros; //Convert.ToDouble(reg["JUROS"]);

                ASubTotal = APrincipal + ACorrecao + AJuros + AMultas;

                ATotalJaPago = valoresDa.ValorPago;// Convert.ToDouble(reg["VALOR_PAGO"]);
                AMultaInfracao = valoresDa.MultaInfracao;// Convert.ToDouble(reg["MULTA_INFRACAO"]);
                AJurosFiscais = valoresDa.JurosFiscais;// Convert.ToDouble(reg["JUROS_FISCAIS"]);
                AAliquota = valoresDa.Aliquota;// Convert.ToDouble(reg["ALIQUOTA"]);
                //  }

                if ((tributoBoleto.Id == 19) || (tributoBoleto.Id == 16) || (tributoBoleto.Id == 173))
                {
                    ASubTotal = ASubTotal + AMultaInfracao + AJurosFiscais;

                    // multas - (proporcao multas * valor pago)
                    AMultas = AMultas - ((AMultas / ASubTotal) * ATotalJaPago);
                    AMultaInfracao = AMultaInfracao - ((AMultaInfracao / ASubTotal) * ATotalJaPago);

                    // juros - (proporcao juros * valor pago)
                    AJuros = AJuros - ((AJuros / ASubTotal) * ATotalJaPago);
                    AJurosFiscais = AJurosFiscais - ((AJurosFiscais / ASubTotal) * ATotalJaPago);

                    AReducaoMulta = APercentReducao * (AMultas + AMultaInfracao); // total pago multas
                    AReducaoJuros = APercentReducao * (AJuros + AJurosFiscais);

                    if (AMultaInfracao > 0)
                        AJurosMulta = AMultaInfracao * AAliquota;
                }
                else
                {
                    ACorrecao = 0;
                    ASubTotal = APrincipal + ACorrecao + AJuros + AMultas;
                    AReducaoMulta = AMultas * APercentReducao;
                    AReducaoJuros = AJuros * APercentReducao;
                }
                ADevedor = ASubTotal - AReducaoMulta - AReducaoJuros - ATotalJaPago;

                if (lancComp != null)
                    if (lancComp.Count > 0)
                    {
                        AHonorarios = AdicionaHonorarios(ADevedor, item.Id);
                        ADevedor += AHonorarios;
                    }

                ASUMCorrecao += ACorrecao;
                ASUMTotalJaPago += ATotalJaPago;
                ASUMReducaoMulta += AReducaoMulta;
                ASUMReducaoJuros += AReducaoJuros;
                ASUMJurosMulta += AJurosMulta;
                ASUMDevedor += ADevedor - Abatimento;
                ASUMSubTotal += ASubTotal;
            }

            if (lancamentoBoleto.Pessoa != null)
            {
                SacadoNome = lancamentoBoleto.Pessoa.Nome.ToString();
                if (lancamentoBoleto.Pessoa.EnderecoFisico != null)
                    SacadoEndereco = lancamentoBoleto.Pessoa.EnderecoFisico.ToString();
                else
                    SacadoEndereco = lancamentoBoleto.Pessoa.EnderecoCorrespondencia.ToString();

                SacadoCPF_CNPJ = lancamentoBoleto.Pessoa.CpfCnpj.ToString();
                xrCadastro.Text = "";
                if (lancamentoBoleto.Pessoa.Cmc != null)
                    xrCadastro.Text = lancamentoBoleto.Pessoa.Cmc.ToString();
                xrTelefone.Text = "";
                if (lancamentoBoleto.Pessoa.Telefone != null)
                    xrTelefone.Text = lancamentoBoleto.Pessoa.Telefone.ToString();
            }
            else if (lancamentoBoleto.Imovel != null)
            {
                ViPessoaTodasCDL Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamentoBoleto.Imovel.IdPessoaProprietDireito);
                SacadoNome = Pessoa.Nome.ToString();
                if (Pessoa.EnderecoFisico != null)
                    SacadoEndereco = Pessoa.EnderecoFisico.ToString();
                else
                    SacadoEndereco = Pessoa.EnderecoCorrespondencia.ToString();

                SacadoCPF_CNPJ = Pessoa.CpfCnpjFormatado.ToString();
                xrTelefone.Text = "";
                if (Pessoa.Telefone != null)
                    xrTelefone.Text = Pessoa.Telefone.ToString();
                xrCadastro.Text = parcelamentoBoleto.NumeroCadastro;
            }

            xrNome.Text = SacadoNome;
            xrCPF_CNPJ.Text = SacadoCPF_CNPJ;
            xrEndereco.Text = SacadoEndereco;
            xrTributo.Text = tributoBoleto.Sigla;
            xrExercicios.Text = parcelamentoBoleto.Exercicios;

            xrTermo.Text = "Nro. " + parcelamentoBoleto.Confissao;
            xrTermo1.Text = xrTermo.Text;
            xrTermo2.Text = xrTermo.Text;
            xrMunicipioDataParcelamento.Text = "Blumenau (SC)  " + parcelamentoBoleto.DataGeracao.ToString("dd/MM/yyyy");

            if (parcelamentoBoleto.IdTributo != 16)
            {
                IList<ExecucaoFiscalCDL> execucao = Singleton<ExecucaoFiscalBLL>.Instance.RetornoExecucaoFiscalDAParcelamento(parcelamentoBoleto.Id);
                if (execucao.Count > 0)
                {
                    foreach (var item in execucao)
                    {
                        if (execs == "")
                            execs = item.NroProcessoJudicial;
                        else
                            execs += "," + item.NroProcessoJudicial;
                    }
                }
            }

            xrExecucaoFiscal.Text = execs;

            xrAte3.Text = "";
            xrAte10.Text = "";
            xrAte18.Text = "";
            xrAte48.Text = "";
            xrAte96.Text = "";

            if (parcelamentoBoleto.QtdParcelas <= 3)
                xrAte3.Text = "X";
            else if ((parcelamentoBoleto.QtdParcelas >= 4) && (parcelamentoBoleto.QtdParcelas <= 10))
                xrAte10.Text = "X";
            else if ((parcelamentoBoleto.QtdParcelas >= 11) && (parcelamentoBoleto.QtdParcelas <= 18))
                xrAte18.Text = "X";
            else if ((parcelamentoBoleto.QtdParcelas >= 19) && (parcelamentoBoleto.QtdParcelas <= 48))
                xrAte48.Text = "X";
            else if ((parcelamentoBoleto.QtdParcelas >= 49) && (parcelamentoBoleto.QtdParcelas <= 96))
                xrAte96.Text = "X";

            xrQtdParcelas.Text = parcelamentoBoleto.QtdParcelas.ToString();
            xrAmortizacao.Text = parcelamentoBoleto.Amortizacao.ToString(VALORFORMATADO);
            xrValorParcelado.Text = parcelamentoBoleto.TotalParcelado.ToString(VALORFORMATADO);
            xrVenc1Parcela.Text = parcelamentoBoleto.DataVenc1Parcela.ToString("dd/MM/yyyy");
            xrDescontoJuros.Text = ASUMReducaoJuros.ToString(VALORFORMATADO);
            xrDescontoMulta.Text = ASUMReducaoMulta.ToString(VALORFORMATADO);
            xrValorTotal.Text = ASUMSubTotal.ToString(VALORFORMATADO);
            xrAbatimento.Text = Abatimento.ToString(VALORFORMATADO);

            rxEmitidoPor.Text = usuarioEmissao;
        }

        private double AdicionaHonorarios(double saldoDevedor, int idLancamento)
        {
            double valorAlterado = 0.0;
            foreach (var item in lancComp)
            {
                if (idLancamento == item.IdLancamento)
                {
                    IList<LancamentoComponenteCDL> ListComp = Singleton<LancamentoComponenteBLL>.Instance.VerificaComponenteLancProgem(idLancamento, 4239);
                    if (ListComp.Count > 0)
                    {
                        valorAlterado = ListComp[0].Valor;
                        break;
                    }
                }
            }

            double u = Singleton<UfirBLL>.Instance.GetUfirExercicio(parcelamentoBoleto.DataGeracao.Year);

            return (valorAlterado * u);
        }

        private void PeriodoRefParcRefis_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (parcelamentoBoleto.IdTributo == 19 || parcelamentoBoleto.IdTributo == 16)
            {
                PeriodoRefParcRefisIssHomolog periodoRed = new PeriodoRefParcRefisIssHomolog();
                periodoRed.CarregarDados(parcelamentoBoleto);
                xrSPeriodoRef.ReportSource = periodoRed;
            }
            else
            {
                PeriodoRefParcRefis periodoRed = new PeriodoRefParcRefis();
                periodoRed.CarregarDados(parcelamentoBoleto);
                xrSPeriodoRef.ReportSource = periodoRed;
            }
        }

        private void DemonstrativoParcelas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            DemonstrativoParcelas parcelas = new DemonstrativoParcelas();
            parcelas.CarregarDados(parcelamentoBoleto);
            xrSParcelas.ReportSource = parcelas;
        }
    }
}
