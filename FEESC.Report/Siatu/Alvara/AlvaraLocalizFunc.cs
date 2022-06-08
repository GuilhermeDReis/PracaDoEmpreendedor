using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using System.Text;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL;
using FEESC.Framework.Util;

namespace FEESC.Report.Siatu.Alvara
{
    public partial class AlvaraLocalizFunc : DevExpress.XtraReports.UI.XtraReport
    {
        public AlvaraLocalizFunc()
        {
            InitializeComponent();
        }

        private int _idLancamento;

        public int IdLancamento
        {
            get { return _idLancamento; }
            set { _idLancamento = value; }
        }

        private ViPessoaPfPjSiatuCDL _pessoa;

        public ViPessoaPfPjSiatuCDL Pessoa
        {
            get { return _pessoa; }
            set { _pessoa = value; }
        }

        private bool _ehAlvaraProvisorio = false;

        public static string UcriptExercicio(string exercicio)
        {
            using (System.Security.Cryptography.MD5 md5Hash = System.Security.Cryptography.MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(exercicio));

                StringBuilder sBuilder = new StringBuilder();

                for (int i = 0; i < 2; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }

                return sBuilder.ToString();
            }
        }

        public static string UcriptPessoa(string codigo)
        {
            using (System.Security.Cryptography.MD5 md5Hash = System.Security.Cryptography.MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(codigo));

                StringBuilder sBuilder = new StringBuilder();

                for (int i = 0; i < 5; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }

                return sBuilder.ToString();
            }
        }

        private void Alvara_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            int exercicio = 0;
            string codBanco = "";

            if (Pessoa == null)
                Pessoa = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento).Pessoa;

            if (Pessoa != null)
            {
                ViPessoaTodasCDL pess = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Pessoa.IdPessoa);

                if (pess.Tipo.Equals("PJC"))
                {
                    xrlConcedido.Text = Pessoa.Nome.ToUpper();
                    xrlEndEstabelecimento.Text = Pessoa.EnderecoFisico;
                    IList<AtividadeEconomicaCNAECDL> ap = Singleton<AtividadeEconomicaCNAEBLL>.Instance.listaCnaePrimarioPessoa(Pessoa.Id);

                    if (ap != null)
                    {
                        foreach (AtividadeEconomicaCNAECDL a in ap)
                            xrLAtvPrinc.Text = a.Descricao + " - Código CNAE: " + a.Codigo;
                    }

                    IList<PessoaPjContAtivCnaeCDL> ativi = Singleton<PessoaPjContAtivCnaeBLL>.Instance.listaCnaeSecundarioPessoa(Pessoa.Id);
                    StringBuilder str = new StringBuilder();
                    int contadorForeach = 0;

                    foreach (PessoaPjContAtivCnaeCDL p in ativi)
                    {
                        str.Append(p.AtividadeCnaeAuxiliar.Codigo + " - " + p.AtividadeEconomicaCnae.Descricao + " - " + p.AtividadeEconomicaCnae.Codigo);
                        contadorForeach++;

                        if (contadorForeach < ativi.Count)
                            str.Append(" / ");
                        else
                            str.Append(".");
                    }

                    xrLAtvSecundaria.Text = str.ToString();
                    xrlCadastro.Text = Pessoa.Cmc + " - " + Pessoa.CpfCnpj;
                    xrLInicioAtv.Text = Pessoa.DataAbertura.ToString("dd/MM/yyyy");

                    if (IdLancamento != 0)
                    {
                        LancamentoCDL l = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);
                        xrLexercicio.Text = l.Exercicio.ToString();

                        if (_ehAlvaraProvisorio)
                            xrLValidade.Text = DateTime.Now.AddDays(180).ToString("dd/MM/yyyy");
                        else
                            xrLValidade.Text = "30/04/" + (l.Exercicio + 1).ToString();

                        ViParcelaCarneCDL parc = Singleton<ViParcelaCarneBLL>.Instance.GetParcelaZeroOuUmPaga(l.Id);
                        xrDataPagamento.Text = parc.DataPagamento.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        xrLexercicio.Text = DateTime.Now.Year.ToString();

                        if (_ehAlvaraProvisorio)
                            xrLValidade.Text = DateTime.Now.AddDays(180).ToString("dd/MM/yyyy");
                        else
                            xrLValidade.Text = "30/04/" + (DateTime.Now.Year + 1).ToString();
                    }

                    xrRegimeTributacao.Text = Pessoa.RegimeTributacao;
                }
                else if (pess.Tipo.Equals("PFC"))
                {
                    xrlConcedido.Text = Pessoa.Nome;
                    xrlEndEstabelecimento.Text = Pessoa.EnderecoFisico;
                    ViPessoaPfPjSiatuCDL pessoPFC = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(Pessoa.Id);
                    xrLAtvPrinc.Text = pessoPFC.Atividade;
                    xrLAtvSecundaria.Text = "";
                    xrlCadastro.Text = Pessoa.Cmc + " - " + Pessoa.CpfCnpj;
                    xrLInicioAtv.Text = Pessoa.DataAbertura.ToString("dd/MM/yyyy");

                    LancamentoCDL l = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);
                    xrLexercicio.Text = l.Exercicio.ToString();

                    if (_ehAlvaraProvisorio)
                        xrLValidade.Text = DateTime.Now.AddDays(180).ToString("dd/MM/yyyy");
                    else
                        xrLValidade.Text = "30/04/" + (l.Exercicio + 1).ToString();

                    xrRegimeTributacao.Text = Pessoa.RegimeTributacao;
                    ViParcelaCarneCDL parc = Singleton<ViParcelaCarneBLL>.Instance.GetParcelaZeroOuUmPaga(l.Id);
                    xrDataPagamento.Text = parc.DataPagamento.ToString("dd/MM/yyyy");
                }
            }

            codBanco = Singleton<PessoaLancamentoAlvaraBLL>.Instance.RetornaCodAlvara(Pessoa.IdPessoa);

            if (codBanco != "")
            {
                xrCodValida.Text = codBanco.ToString();
            }
            else
            {
                PessoaLancamentoAlvaraCDL par = new PessoaLancamentoAlvaraCDL();

                if (IdLancamento != 0)
                {
                    par.IdLancamento = IdLancamento;
                    LancamentoCDL l = Singleton<LancamentoBLL>.Instance.SelectByKey(IdLancamento);
                    par.Exercicio = l.Exercicio;
                }
                else
                {
                    par.IdLancamento = 0;
                    par.Exercicio = DateTime.Now.Year;
                }

                par.IdPessoa = Pessoa.IdPessoa;
                par.CodigoValidacao = UcriptPessoa(par.IdPessoa.ToString()) + UcriptExercicio(par.Exercicio.ToString());

                Singleton<PessoaLancamentoAlvaraBLL>.Instance.Insert(par);

                xrCodValida.Text = UcriptPessoa(par.IdPessoa.ToString()) + UcriptExercicio(par.Exercicio.ToString());
            }
        }

        public void CriarComoAlvaraProvisorio()
        {
            _ehAlvaraProvisorio = true;
            var marca = this.Watermark;
            marca.Image = Properties.Resources.ImagemAlvaraProvisorio;
            marca.ImageAlign = ContentAlignment.TopCenter;
            marca.ImageTransparency = 90;
        }
    }
}