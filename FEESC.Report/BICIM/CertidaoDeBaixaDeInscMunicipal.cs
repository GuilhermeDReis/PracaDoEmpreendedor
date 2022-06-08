using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
//using FEESC.Report.Siatu.Boleto;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using NHibernate;
using System.Globalization;

namespace FEESC.Report.BICIM
{
    public partial class CertidaoDeBaixaDeInscMunicipal : DevExpress.XtraReports.UI.XtraReport
    {
        public CertidaoDeBaixaDeInscMunicipal(PessoaPjContribuinteCDL pessoaPjContribuinte, ITransaction trans)
        {
            InitializeComponent();

            PreencherInformacoesPessoa(pessoaPjContribuinte);

            //subReportBoleto.ReportSource = boleto.GetXtraReport();

            GerarPessoaCertidaoEmissao(pessoaPjContribuinte, trans);

            var data = DateTime.Now;

            lblData.Text = String.Format(lblData.Text, data.Day, data.ToString("MMMM", new CultureInfo("pt-BR")), data.Year);
        }

        public void PreencherInformacoesPessoa(PessoaPjContribuinteCDL pessoaPjContribuinte)
        {
            cellNome.Text = pessoaPjContribuinte.Nome;
            cellCpfCnpj.Text = Convert.ToUInt64(pessoaPjContribuinte.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            cellInscMunicipal.Text = pessoaPjContribuinte.Cmc;
            cellEndereco.Text = MontaEnderecoCompleto(pessoaPjContribuinte);
            if (pessoaPjContribuinte.IdPessoaAtividadeEconomica.HasValue)
            {
                var listAtividadesPessoa = Singleton<PessoaPjContribuinteBLL>.Instance.RetornaListaDeAtividadesEconomicasPorIdPessoaPjContribuinte(pessoaPjContribuinte.Id);
                if (listAtividadesPessoa.Count > 0)
                    cellAtividadeEconomica.Text = listAtividadesPessoa[0];
            }
            richTextObservacao.Text = String.Format(richTextObservacao.Text,
                pessoaPjContribuinte.DataAbertura.ToString("dd/MM/yyyy"),
                pessoaPjContribuinte.DataEncerramento.Value.ToString("dd/MM/yyyy"));
        }

        private string MontaEnderecoCompleto(PessoaPjContribuinteCDL pessoaPjContribuinte)
        {
            var enderecoCompleto = "";

            var enderecosPessoa = Singleton<EnderecoBLL>.Instance.RetornaEnderecosFisicosPorCmc(pessoaPjContribuinte.Cmc);

            var enderecoPessoa = enderecosPessoa != null && enderecosPessoa.Count > 0 ? enderecosPessoa[0] : null;

            if (enderecoPessoa == null)
                return "Sem endereço cadastrado";

            bool temLogradouro = false;
            bool temBairro = false;

            if (enderecoPessoa.Logradouro != null)
            {
                if (enderecoPessoa.Logradouro.LogradouroTipo != null)
                    enderecoCompleto += enderecoPessoa.Logradouro.LogradouroTipo.Descricao + " ";

                enderecoCompleto += enderecoPessoa.Logradouro.Descricao;

                temLogradouro = true;
            }

            if (enderecoPessoa.Numero != null && !enderecoPessoa.Numero.Trim().Equals("") && temLogradouro)
                enderecoCompleto += ", " + enderecoPessoa.Numero;

            if (enderecoPessoa.Bairro != null)
            {
                if (temLogradouro)
                    enderecoCompleto += " - ";

                enderecoCompleto += enderecoPessoa.Bairro.Descricao;

                temBairro = true;
            }

            if (enderecoPessoa.Cep != null && !enderecoPessoa.Cep.Trim().Equals(""))
            {
                if (temLogradouro || temBairro)
                    enderecoCompleto += ", ";

                enderecoCompleto += Convert.ToDouble(enderecoPessoa.Cep).ToString("00000-000");
            }

            return enderecoCompleto;
        }

        public void GerarPessoaCertidaoEmissao(PessoaPjContribuinteCDL pessoaPjContrib, ITransaction trans)
        {
            Singleton<PessoaCertidaoEmissaoBLL>.Instance.GeraPessoaCertidaoEmissaoParaCertidaoBaixaCmc(pessoaPjContrib, trans);
        }
    }
}
