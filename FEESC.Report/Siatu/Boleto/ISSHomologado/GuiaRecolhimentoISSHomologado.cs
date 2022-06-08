using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;

namespace FEESC.Report.Siatu.Boleto.ISSHomologado
{
    public partial class GuiaRecolhimentoISSHomologado : DevExpress.XtraReports.UI.XtraReport
    {
        public int IdPessoa { get; set; }
        public int NrTermoConfissao { get; set; }
        public List<ISSParcelamentoCDL.Notificacao> Notificacoes { get; set; }
        public List<ISSParcelamentoCDL.Parcela> Parcelas { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal PercentReducaoMulta { get; set; }
        public byte[] BoletoImagem { get; set; }
        public LancamentoCDL Lancamento { get; set; }
        public List<DocArrecadacaoCDL> DocsArrecadacao { get; set; }
        public List<ParcelaCDL> ParcelasGeradas { get; set; }
        public int IdIssParcelamento { get; set; }
        public bool ComTermo = true;
        public bool SomenteTermo = false;
        public DateTime DataTermo { get; set; }

        public GuiaRecolhimentoISSHomologado()
        {
            InitializeComponent();
        }

        private void GuiaRecolhimentoISSHomologado_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (ComTermo)
            {
                var relTermo = new TermoConfissaoDividaISSHomolog();
                relTermo.IdPessoa = IdPessoa;
                relTermo.NrTermoConfissao = NrTermoConfissao;
                relTermo.ValorTotal = ValorTotal;
                relTermo.DataTermo = DataTermo;

                var relAnexo = new AnexoTermoDividaISSHomolog();
                relAnexo.IdPessoa = IdPessoa;
                relAnexo.NrTermo = NrTermoConfissao;
                relAnexo.Notificacoes = Notificacoes;
                relAnexo.Parcelas = Parcelas;
                relAnexo.ValorTotal = ValorTotal;
                relAnexo.PercentualReducaoMulta = PercentReducaoMulta;
                relAnexo.DataTermo = DataTermo;

                subRepTermo1.ReportSource = relTermo;
                subRepTermo2.ReportSource = relTermo;

                subRepAnexo1.ReportSource = relAnexo;
                subRepAnexo2.ReportSource = relAnexo;
            }

            if (!SomenteTermo)
            {
                Dictionary<int, int> dicParcelas = new Dictionary<int, int>();
                for (int i = 0; i < ParcelasGeradas.Count; i++)
                {
                    dicParcelas.Add(DocsArrecadacao[i].Id, ParcelasGeradas[i].NroParcela);
                }

                InformacoesBoleto relBoleto = new InformacoesBoleto(Lancamento, Lancamento.Tributo, DocsArrecadacao, dicParcelas);
                relBoleto.LogoBanco = BoletoImagem;
                relBoleto.IdIssParcelamento = IdIssParcelamento;
                subRepBoleto.ReportSource = relBoleto;
            }

            /*var relBoleto = new Boleto();
            relBoleto.Imagem = BoletoImagem;
            //relBoleto.CadastrosParcelamento = Boleto_CadastrosParcelamento;
            relBoleto.CadastrosParcelamento = "";
            relBoleto.InformacoesParcelamento = null;
            //relBoleto.Parcelas = Boleto_Parcelas;
            relBoleto.Parcelas = "";
            relBoleto.GeraBoleto(Singleton<TributoBLL>.Instance.SelectByKey(16), Lancamento, DocArrecadacao, false, null);
            subRepBoleto.ReportSource = relBoleto;*/
        }

    }
}
