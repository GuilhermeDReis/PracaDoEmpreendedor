using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.SiatuWeb;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl
{
    public partial class UCInfoBoletim : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        public void Carregar(BcBoletimInformacaoCDL boletim)
        {
            var analise = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(boletim.Id);

            PessoaPjContribuinteCDL pessoaDoBoletim = null;

            if (boletim.TipoServico != BcBoletimTipoServico.Inclusao)
            {
                pessoaDoBoletim = string.IsNullOrEmpty(boletim.Cmc) ? Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPjPorCpfCnpj(boletim.CpfCnpj)
                    : Singleton<PessoaPjContribuinteBLL>.Instance.RetornaPessoaPorCMC(boletim.Cmc);

                panelEmpresaInscritaEmOficio.ClientVisible =
                    pessoaDoBoletim.IdPessoaSituacaoAlvara.HasValue &&
                    pessoaDoBoletim.IdPessoaSituacaoAlvara.Value == 9;

                lblEmpresaInscritaEmOficio.Text = lblEmpresaInscritaEmOficio.Text.Replace("|EMPRESA|", boletim.RazaoSocial);

                cbxEhMe.Checked = pessoaDoBoletim.EhMe.HasValue && pessoaDoBoletim.EhMe.Value.Equals('S');

                cbxEhMe.ClientVisible = cbxEhMe.Checked;
            }
            else
                cbxEhMe.ClientVisible = false;

            btEditarDtAbertura.ClientEnabled = boletim.TipoServico == BcBoletimTipoServico.Inclusao && !analise.DataConclusao.HasValue;
            btAtualizarDataAbertura.ClientSideEvents.Click = btAtualizarDataAbertura.ClientSideEvents.Click.Replace("$replace$", boletim.Id.ToString());

            if (boletim.Consulta != null)
            {
                btDownloadRelatorioConsulta.ClientVisible = true;
                btDownloadRelatorioConsulta.ClientSideEvents.Click = "function(s, e) { window.open('DownloadRelatorioConsulta.aspx?numConsulta=" + boletim.Consulta.NumeroConsulta + "'); }";

                tbxNrConsulta.Text = boletim.Consulta.NumeroConsulta;

                if (Singleton<BcConsultaLiberadaBLL>.Instance.VerificaSeConsultaJaFoiLiberada(boletim.Consulta.NumeroConsulta))
                {
                    var consultaLiberada = Singleton<BcConsultaLiberadaBLL>.Instance.RetornaConsultaLiberadaPorNumConsulta(boletim.Consulta.NumeroConsulta);
                    btDownloadArquivoLiberacaoConsulta.ClientSideEvents.Click = "function(s, e) {window.open('PracaEmpreendedorAnaliseDocumentoDownload.aspx?a=" + consultaLiberada.IdArquivo + "');}";
                    lblMotivoLiberacao.Text = consultaLiberada.Motivo;
                    lblDataLiberacao.Text = consultaLiberada.DataLiberacao.ToString("dd/MM/yyyy HH:mm");

                    if (consultaLiberada.IdPessoaCadastro.HasValue)
                        lblUsuarioLiberacao.Text = Singleton<PessoaBLL>.Instance.SelectByKey(consultaLiberada.IdPessoaCadastro).Nome;
                }
                else
                {
                    panelConsultaLiberadaManualmente.ClientVisible = false;
                }
            }
            else
            {
                btDownloadRelatorioConsulta.ClientVisible = false;
                panelConsultaLiberadaManualmente.ClientVisible = false;
            }

            tbxTipoServico.Text = boletim.TipoServicoTexto;
            tbxDtCadastro.Text = boletim.DataCadastro.ToString("dd/MM/yyyy HH:mm:ss");
            tbxRazaoSocial.Text = boletim.RazaoSocial;
            tbxNomeFantasia.Text = boletim.NomeFantasia;
            tbxRazaoSocialAnt.Text = boletim.RazaoSocialAnterior;
            memoObservacoes.Text = boletim.Observacao;
            tbxCnpjCpf.Text = boletim.CpfCnpjFormatado;
            tbxDtAbertura.Text = boletim.DataAbertura.ToString("dd/MM/yyyy");

            if (boletim.DataEncerramento.HasValue)
                tbxDtEncerramento.Text = boletim.DataEncerramento.Value.ToString("dd/MM/yyyy");

            var tipoEmpresa = "";

            switch (boletim.Tipo)
            {
                case BcBoletimTipoEmpresa.Matriz: tipoEmpresa = "Matriz"; break;
                case BcBoletimTipoEmpresa.Filial: tipoEmpresa = "Filial"; break;
                case BcBoletimTipoEmpresa.UnidadeAuxiliar: tipoEmpresa = "Unidade auxiliar"; break;
            }

            tbxTipoEmpresa.Text = tipoEmpresa;
            tbxAreaUtilizada.Text = boletim.AreaUtilizada + "m²";
            tbxCmc.Text = boletim.Cmc;
            tbxTelComercial.Text = boletim.Telefone;
            tbxEmail.Text = boletim.Email;
            tbxEndereco.Text = MontarEnderecoCompleto(boletim);
            cbxEmiteNotaBlu.Checked = boletim.EmiteNotaBlu.HasValue ? boletim.EmiteNotaBlu.Value : false;

            tbxTotalPessoasEnvolvidas.Text = boletim.TotalPessoasEnvolvidas.ToString();
            tbxEmpregados.Text = boletim.NumeroEmpregados.ToString();

            if (boletim.Consulta != null)
            {
                btVisualizarEnderecosDaConsulta.ClientVisible = true;

                if (boletim.Consulta.Sefaz.NumeroEmpregados.HasValue)
                    tbxEmpregados.Text = boletim.Consulta.Sefaz.NumeroEmpregados.Value.ToString();
                if (boletim.TipoServico == BcBoletimTipoServico.Inclusao ||
                    boletim.TipoServico == BcBoletimTipoServico.AlterEnderecoEAtividade ||
                    boletim.TipoServico == BcBoletimTipoServico.Reativacao)
                    if (boletim.Consulta.Sefaz.NumeroSocios.HasValue)
                        tbxSocios.Text = boletim.Consulta.Sefaz.NumeroSocios.Value.ToString();

                /*if (boletim.Consulta.Sefaz.TipoEmpresa != null)
                    txtNaturezaJuridica.Text = boletim.Consulta.Sefaz.TipoEmpresa.Descricao;
                else
                {
                    txtNaturezaJuridica.Text = boletim.Consulta.Sefaz.NaturezaJuridica.Descricao;
                    if (boletim.Consulta.Sefaz.EhMei)
                        txtNaturezaJuridica.Text += " - MEI";
                }*/

                if (boletim.Consulta.Sefaz.NaturezaJuridica != null)
                {
                    txtNaturezaJuridica.Text = boletim.Consulta.Sefaz.NaturezaJuridica.Descricao;
                }

                if (boletim.Consulta.Sefaz.EhMei)
                {
                    txtNaturezaJuridica.Text += " - MEI";
                    cbxEhMei.Checked = true;
                }
                else
                {
                    cbxEhMei.ClientVisible = false;
                }

                gvEnderecos.DataSource = Singleton<EnderecoBLL>.Instance.RetornarEnderecosConsultaViabilidadePracaEmpreendedor(boletim.Consulta.Localizacao.Id).ToList();
                gvEnderecos.DataBind();
            }
            else
            {
                btVisualizarEnderecosDaConsulta.ClientVisible = false;

                tbxSocios.Text = pessoaDoBoletim.NumeroEmpregadores.ToString();

                if (boletim.IdNaturezaJuridica.HasValue)
                {
                    var natJuridica = Singleton<PessoaNaturezaJuridicaBLL>.Instance.SelectByKey(boletim.IdNaturezaJuridica.Value);
                    txtNaturezaJuridica.Text = natJuridica.Descricao;
                    if (natJuridica.Codigo.Equals("2135") && boletim.EhMei.HasValue && boletim.EhMei.Value)
                    {
                        txtNaturezaJuridica.Text += " - MEI";
                        cbxEhMei.Checked = true;
                    }
                    else
                    {
                        cbxEhMei.ClientVisible = false;
                    }
                }
            }
        }

        private string MontarEnderecoCompleto(BcBoletimInformacaoCDL boletim)
        {
            var endereco = "";

            bool temLogradouro = false;
            bool temBairro = false;

            if (boletim.IdLogradouro != null && boletim.IdLogradouro != 0)
            {
                var logradouro = Singleton<LogradouroBLL>.Instance.SelectByKey(boletim.IdLogradouro);
                endereco = logradouro.LogradouroTipo.Descricao + " " + logradouro.Descricao;
                temLogradouro = true;
            }

            if (boletim.Numero != null && !boletim.Numero.Trim().Equals("") && temLogradouro)
                endereco += ", " + boletim.Numero;

            if (boletim.IdBairro != null && boletim.IdBairro != 0)
            {
                var bairro = Singleton<BairroBLL>.Instance.SelectByKey(boletim.IdBairro);

                if (temLogradouro)
                    endereco += " - ";

                endereco += bairro.Descricao;

                temBairro = true;
            }

            if (!boletim.Cep.Trim().Equals(""))
            {
                if (temLogradouro || temBairro)
                    endereco += ", ";

                endereco += Convert.ToDouble(boletim.Cep).ToString("00000-000");
            }

            return endereco;
        }

        protected void callbackAtualizarDataAbertura_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                Singleton<BcBoletimInformacaoBLL>.Instance.AtualizarDataDeAberturaEmpresaBoletim(Convert.ToInt32(e.Parameter), dtEditDataDeAberturaNova.Date, trans);
                trans.Commit();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                e.Result = token.Token;
            }
        }
    }
}