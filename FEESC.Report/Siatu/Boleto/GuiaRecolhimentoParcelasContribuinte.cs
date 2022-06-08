using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using System.Text;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class GuiaRecolhimentoParcelasContribuinte : DevExpress.XtraReports.UI.XtraReport
    {
        public GuiaRecolhimentoParcelasContribuinte()
        {
            InitializeComponent();
        }

        private int _idTributo;
        public int IdTributo
        {
            get { return _idTributo; }
            set { _idTributo = value; }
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

        private void lblOrigem_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(IdTributo);
            lblOrigem.Text = tributo.Descricao;

            LancamentoCDL lanc;
            if (Carne != null)
                lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(Carne.IdLancamento);
            else
                lanc = Singleton<LancamentoBLL>.Instance.SelectByKey(IDLancamento);

            if (lanc.Imovel != null)
            {
                ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectPessoaByIdPessoa(lanc.Imovel.IdPessoaProprietDireito);
                xrNome.Text = pessoa.Nome;
                xrEndereco.Text = formataEndereco(lanc.Imovel.IdEnderecoFisico);
                xrCadastro.Text = lanc.Imovel.NumeroCadastro.ToString().Trim() + " / " + lanc.Imovel.InscricaoCadastral.Trim();
            }
            else
            {
                xrNome.Text = lanc.Pessoa.Nome;
                if (lanc.Pessoa.IdEnderecoCorrespondencia != 0)
                    xrEndereco.Text = formataEndereco(lanc.Pessoa.IdEnderecoCorrespondencia);
                else
                    xrEndereco.Text = formataEndereco(lanc.Pessoa.IdEnderecoFisico);

                xrCadastro.Text = lanc.Pessoa.Cmc + "/" + lanc.Pessoa.CpfCnpj;
            }
        }

        private string formataEndereco(int idEndereco)
        {
            StringBuilder sb = new StringBuilder();
            EnderecoCDL endereco = Singleton<EnderecoBLL>.Instance.SelectByKey(idEndereco);
            if (endereco.Logradouro != null)
                sb.Append(endereco.Logradouro.Descricao);
            else
                sb.Append(endereco.DescLogradouro);
            sb.Append(", ");
            sb.Append(String.IsNullOrEmpty(endereco.Numero) ? "S/N" : endereco.Numero);
            if (!String.IsNullOrEmpty(endereco.Complemento))
            {
                sb.Append(" - ");
                sb.Append(endereco.Complemento);
            }
            sb.Append(" - ");
            if (endereco.Bairro != null)
                sb.AppendLine(endereco.Bairro.Descricao);
            else
                sb.AppendLine(endereco.DescBairro);
            sb.AppendFormat(" {0}-{1}", endereco.Cep.Substring(0, 5), endereco.Cep.Substring(5, 3));
            sb.Append(" - ");
            if (endereco.Municipio != null)
                sb.Append(endereco.Municipio.Descricao);
            else
                sb.Append(endereco.DescMunicipio);
            sb.Append("/");
            if (endereco.Estado != null)
                sb.Append(endereco.Estado.Sigla);
            else
                sb.Append(endereco.Uf);


            return sb.ToString();
        }
    }
}
