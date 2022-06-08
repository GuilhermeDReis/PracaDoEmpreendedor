using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Framework;
using FEESC.Model.CDL.PracaEmpreendedor;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using System.Globalization;
using System.Text;

namespace FEESC.Report.BICIM
{
    public partial class RelatorioComprovacaoBicim : DevExpress.XtraReports.UI.XtraReport
    {
        public RelatorioComprovacaoBicim()
        {
            InitializeComponent();
        }

        public void Carregar(int idBoletimInformacao)
        {
            var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBoletimInformacao);

            var tipoServico = "";

            switch (boletim.TipoServico)
            {
                case BcBoletimTipoServico.Inclusao: tipoServico = "Inclusão"; break;
                case BcBoletimTipoServico.Alteracao: tipoServico = "Alteração"; break;
                case BcBoletimTipoServico.Exclusao: tipoServico = "Exclusão"; break;
                case BcBoletimTipoServico.AlterEnderecoEAtividade: tipoServico = "Alteração de endereço e atividades"; break;
                case BcBoletimTipoServico.AlterRazaoSocialESocio: tipoServico = "Alteração de razão social e sócios"; break;
                case BcBoletimTipoServico.Reativacao: tipoServico = "Reativação"; break;
                case BcBoletimTipoServico.BaixaNormal: tipoServico = "Baixa normal"; break;
                case BcBoletimTipoServico.BaixaRetroativa: tipoServico = "Baixa retroativa"; break;
            }

            lblTipoServico.Text = tipoServico;
            lblRazaoSocial.Text = boletim.RazaoSocial;
            lblEndereco.Text = RetornaEnderecoCompleto(boletim.IdLogradouro, boletim.IdBairro, boletim.Complemento, boletim.Numero, boletim.Cep);
            lblCnpj.Text = boletim.CpfCnpjFormatado;
            lblContador.Text = boletim.NomeContador;

            if (!String.IsNullOrEmpty(boletim.Cmc))
                lblCmc.Text = boletim.Cmc;

            var relatorioSocios = new SubRelatorioSocios();
            relatorioSocios.Carregar((List<BcSocioCDL>)Singleton<BcSocioBLL>.Instance.RetornarSociosBoletim(idBoletimInformacao));
            subReportSocios.ReportSource = relatorioSocios;

            var dataAtual = DateTime.Now;

            var mesExtenso = new CultureInfo("pt-BR").DateTimeFormat.GetMonthName(dataAtual.Month);

            lblData.Text = "Blumenau " + dataAtual.Day + " de " + mesExtenso + " de " + dataAtual.Year;
        }

        private string RetornaEnderecoCompleto(int? idLogradouro, int? idBairro, string complemento, string numero, string cep)
        {
            StringBuilder sb = new StringBuilder();

            var logradouro = Singleton<LogradouroBLL>.Instance.SelectByKey(idLogradouro);
            sb.Append(logradouro.LogradouroTipo.Descricao + " " + logradouro.Descricao);

            if (!String.IsNullOrEmpty(numero))
                sb.Append(", " + numero);

            if (!String.IsNullOrEmpty(complemento))
                sb.Append(" - " + complemento);

            var bairro = Singleton<BairroBLL>.Instance.SelectByKey(idBairro);
            sb.Append(" - " + bairro.Descricao);

            sb.Append(" - Blumenau, Santa Catarina");

            if (!String.IsNullOrEmpty(cep))
                sb.Append(" - " + String.Format("{0:00000-000}", Convert.ToInt32(cep)));

            return sb.ToString();
        }
    }
}
