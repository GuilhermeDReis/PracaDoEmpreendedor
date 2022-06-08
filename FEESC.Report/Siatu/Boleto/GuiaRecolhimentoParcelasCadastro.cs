using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoParcelasCadastro : DevExpress.XtraReports.UI.XtraReport
    {
        public GuiaRecolhimentoParcelasCadastro()
        {
            InitializeComponent();
        }

        private IList<ParcelaDocArrecadacaoCDL> _parcelas;
        public IList<ParcelaDocArrecadacaoCDL> Parcelas
        {
            get { return _parcelas; }
            set { _parcelas = value; }
        }

        private DocArrecadacaoCDL _boleto_DocArrecadacao;

        public DocArrecadacaoCDL Boleto_DocArrecadacao
        {
            get { return _boleto_DocArrecadacao; }
            set { _boleto_DocArrecadacao = value; }
        }

        private int _Idlancamento;

        public int IDLancamento
        {
            get { return _Idlancamento; }
            set { _Idlancamento = value; }
        }

        private ViLancamentoCarneCDL _carne;
        public ViLancamentoCarneCDL Carne
        {
            get { return _carne; }
            set { _carne = value; }
        }

        private void lblVencimento_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Parcelas != null)
                lblVencimento.Text = Parcelas[0].DocArrecadacao.DataVencimento.ToString("dd/MM/yyyy");
            else
                lblVencimento.Text = Boleto_DocArrecadacao.DataVencimento.ToString("dd/MM/yyyy");

            LancamentoCDL lanc;
            if (Carne != null)
                lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(Carne.IdLancamento);
            else
                lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(IDLancamento);

            if (lanc.Imovel != null)
            {
                ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectPessoaByIdPessoa(lanc.Imovel.IdPessoaProprietDireito);
                lblNome2.Text = pessoa.Nome;
                lblCadastro2.Text = lanc.Imovel.NumeroCadastro.ToString().Trim() + " / " + lanc.Imovel.InscricaoCadastral.Trim();
            }
            else
            {
                lblNome2.Text = lanc.Pessoa.Nome;
                lblCadastro2.Text = lanc.Pessoa.Cmc + "/" + lanc.Pessoa.CpfCnpj;
            }
        }

        private void lblNumeroControle_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Parcelas != null)
                lblNumeroControle.Text = Parcelas[0].DocArrecadacao.NumeroControle;
            else
                lblNumeroControle.Text = Boleto_DocArrecadacao.NumeroControle;
        }

        private void lblDataDocumento_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (Parcelas != null)
                lblDataDocumento.Text = Parcelas[0].DocArrecadacao.DataEmissao.ToString("dd/MM/yyyy");
            else
                lblDataDocumento.Text = Boleto_DocArrecadacao.DataEmissao.ToString("dd/MM/yyyy");
        }
    }
}
