using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoHabitacao : DevExpress.XtraReports.UI.XtraReport
    {
        const string TITULO_DEFAULT = "GUIA DE RECOLHIMENTO - SEMUDES";
        public GuiaRecolhimentoHabitacao()
        {
            InitializeComponent();
        }

        private int _idTributo;

        public int IdTributo
        {
            get { return _idTributo; }
            set { _idTributo = value; }
        }

        private string _titulo;

        public string Titulo
        {
            get { return _titulo; }
            set { _titulo = value; }
        }

        private string boleto_Parcelas;

        public string Boleto_Parcelas
        {
            get { return boleto_Parcelas; }
            set { boleto_Parcelas = value; }
        }

        private string _boleto_CadastrosParcelamento;

        public string Boleto_CadastrosParcelamento
        {
            get { return _boleto_CadastrosParcelamento; }
            set { _boleto_CadastrosParcelamento = value; }
        }

        private DocArrecadacaoCDL _boleto_DocArrecadacao;

        public DocArrecadacaoCDL Boleto_DocArrecadacao
        {
            get { return _boleto_DocArrecadacao; }
            set { _boleto_DocArrecadacao = value; }
        }

        private byte[] _boleto_Imagem;

        public byte[] Boleto_Imagem
        {
            get { return _boleto_Imagem; }
            set { _boleto_Imagem = value; }
        }

        private LancamentoCDL _boleto_Lancamento;

        public LancamentoCDL Boleto_Lancamento
        {
            get { return _boleto_Lancamento; }
            set { _boleto_Lancamento = value; }
        }

        private ViLancamentoCarneCDL _carne;

        public ViLancamentoCarneCDL Carne
        {
            get { return _carne; }
            set { _carne = value; }
        }

        public IList<DaParcelamentoCDL.Lancamento> ListaLancamentos { get; set; }

        public void GerarRelatorio()
        {
            xrTitulo.Text = TITULO_DEFAULT;
            if (Titulo != null)
                xrTitulo.Text = Titulo;
            bsLancamentoCarne.DataSource = Carne;
        }

        private void srParcelas_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasHabitacao report = new GuiaRecolhimentoParcelasHabitacao();
            report.IdTributo = IdTributo;
            report.NumeroExercicoProcesso = Boleto_Lancamento.Processo == null ?
                "Legado" : Boleto_Lancamento.Processo.Numero + "/" + Boleto_Lancamento.Processo.Exercicio;
            report.ListaLancamentos = ListaLancamentos;
            srParcelas.ReportSource = report;
        }

        private void srBoleto_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var paransBanco =
                           Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(
                                           Singleton<TributoBLL>.Instance.SelectByKey(IdTributo),
                                           DateTime.Now.Year);
            IBoletoFEESC boleto;
            if (paransBanco.Banco.Codigo == "237")
            {
                boleto = new Boleto2016();
            }
            else
            {
                boleto = new BoletoHabitacao();
            }
            boleto.CadastrosParcelamento = Boleto_CadastrosParcelamento;
            boleto.InformacoesParcelamento = null;
            boleto.Parcelas = Boleto_Parcelas;
            boleto.InserirImagem(Boleto_Imagem);
            boleto.GerarBoleto(paransBanco, Boleto_Lancamento, Boleto_DocArrecadacao, false, null);
            srBoleto.ReportSource = boleto.GetXtraReport();
        }

        private void srContribuinte_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasContribuinte report = new GuiaRecolhimentoParcelasContribuinte();
            report.Carne = null;
            report.IdTributo = IdTributo;
            report.IDLancamento = Boleto_Lancamento.Id;
            srContribuinte.ReportSource = report;
        }

        private void srCadastro_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            GuiaRecolhimentoParcelasCadastro report = new GuiaRecolhimentoParcelasCadastro();
            report.Parcelas = null;
            report.Boleto_DocArrecadacao = Boleto_DocArrecadacao;
            report.IDLancamento = Boleto_Lancamento.Id;
            srCadastro.ReportSource = report;
        }
    }
}
