using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using NHibernate;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Cartografia.Consultas;
using DevExpress.XtraReports;
using System.IO;
using FEESC.Model.BLL.ITBI;
using System.Text;
using System;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class BoletoHabitacao : XtraReport, IBoletoFEESC
    {
        public const string VALOR_FORMATADO = "#,0.00";
        public string Parcelas { get; set; }
        public string CadastrosParcelamento { get; set; }
        public ViParcRefisAbertoPessoaCDL InformacoesParcelamento { get; set; }
        byte[] _imagem;
        public byte[] Imagem
        {
            get
            {
                return _imagem;
            }
            set
            {
                _imagem = value;
                InserirImagem(value);
            }
        }

        public BoletoHabitacao()
        {
            InitializeComponent();
        }

        public void EsconderLinhaDeCorte()
        {
            lblCorteAqui.Visible = false;
            lblLinhaDeCorte1.Visible = false;
            lblLinhaDeCorte2.Visible = false;
        }

        public float RetornarTamanhoBoleto()
        {
            return lblCorteAqui.LocationF.Y;
        }

        public ParansBancoFichaCompCDL GetParansBancoFichaComp(TributoCDL tributo)
        {
            return Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(tributo, DateTime.Now.Year);
        }

        public Image GetImagem()
        {

            // if (_imagem == null)
            if (Imagem == null)
                return null;

            System.Drawing.Image newImage;
            MemoryStream ms = new MemoryStream(Imagem, 0, Imagem.Length);
            ms.Write(Imagem, 0, Imagem.Length);
            newImage = Image.FromStream(ms, true);

            return newImage;
        }

        public Image InserirImagem(byte[] logoBanco)
        {
            if (logoBanco == null)
                return null;

            System.Drawing.Image newImage;
            MemoryStream ms = new MemoryStream(logoBanco, 0, logoBanco.Length);
            ms.Write(logoBanco, 0, logoBanco.Length);
            newImage = Image.FromStream(ms, true);

            xrImagemBanco.Image = newImage;
            return newImage;
        }

        public Image InseriImagem(byte[] logoBanco)
        {
            return InserirImagem(logoBanco);
        }
        public void GeraBoleto(TributoCDL tributo, LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, bool ehrefis, int parcela)
        {
            GerarBoleto(GetParansBancoFichaComp(tributo), lancamento, docArrecadacao, ehrefis, parcela);
        }
        //public void GerarBoleto(TributoCDL tributo, LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, bool ehrefis, int parcela)
        public void GerarBoleto(ParansBancoFichaCompCDL paransBanco, LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, bool ehrefis, int? parcela)
        {
            //ParansBancoFichaCompCDL paransBanco;
            //TributoCDL TribParans = new TributoCDL();
            //TribParans = tributo;
            String enderecoPMB = "Av. Castelo Branco, 2 - Praça\n Vitor Konder - Centro\n CEP: 89010-904\n 83.108.375/0001-15";
            String tituloSacado = "PREFEITURA MUNICIPAL \n DE BLUMENAU";

            if (ehrefis)
            {
                xrTributo.Text = "RENOVAR BLUMENAU";
                xrTermo.Text = "Termo: " + InformacoesParcelamento.Confissao;
                paransBanco = GetParansBancoFichaComp(Singleton<TributoBLL>.Instance.SelectByKey(266));
            }
            else
            {
                xrTributo.Text = paransBanco.Tributo.Sigla;
            }
            //paransBanco = GetParansBancoFichaComp(TribParans);

            xrEndereco.Visible = !ehrefis;

            if (paransBanco.Tributo.Id.Equals(410)) //SEMUDES
            {
                xrLblEndPref.Text = "Rua Luiz Sachtleben, 115 - Itoupava Seca CEP 89032-107";
                tituloSacado = "FUNDO MUNICIPAL DE HABITAÇÃO \n 01.440.181/0001-30";
                xrLblSacado.Font = new Font("Arial", 5f, FontStyle.Bold);
                lblInstrucoesBanco.Text = "Instruções (Texto de Responsabilidade do Beneficiário)";
            }
            else if (paransBanco.Banco.Id == 3)
            {
                xrLblEndPref.Text = enderecoPMB;
            }

            xrLblSacado.Text = tituloSacado;

            xrAgencia.Text = paransBanco.Banco.Codigo.ToString() + "-" + paransBanco.Banco.DigitoBanco.ToString();
            xrLinhaDigitavel.Text = docArrecadacao.LinhaDigitavel.ToString();
            xrVencimento1.Text = docArrecadacao.DataVencimento.ToString("dd/MM/yyyy");
            xrVencimento2.Text = xrVencimento1.Text;

            if (String.IsNullOrEmpty(paransBanco.LocalPagamento))
            {
                xrLocalPagamento1.Text = "PAGAR PREFERENCIALMENTE EM AGÊNCIA " + paransBanco.Banco.Sigla;
            }
            else
            {
                xrLocalPagamento1.Text = paransBanco.LocalPagamento;
            }
            xrNomeCedente.Text = paransBanco.DescricaoCedente.ToString() + 
                " - Rua Luiz Sachtleben, 115 - Itoupava Seca CEP 89032-107";

            if (paransBanco.AgenciaCodCedente != null)
                xrCedente1.Text = paransBanco.AgenciaCodCedente.ToString();
            else
                xrCedente1.Text = paransBanco.Agencia.ToString() + "/" + paransBanco.CodCedente.ToString();

            xrCedente2.Text = xrCedente1.Text;
            xrDataProcessamento.Text = docArrecadacao.DataProcessamento.ToString("dd/MM/yyyy");
            xrNumeroDocumento1.Text = docArrecadacao.NumeroControle.ToString();
            xrNumeroDocumento2.Text = xrNumeroDocumento1.Text;

            string nossoNumero = docArrecadacao.NumeroDocumentoBoleto.ToString();
            bool indicaTributoAgCodCedFormatado = paransBanco.Tributo.Id == 266
                || paransBanco.Tributo.Id == 89
                || paransBanco.Tributo.Id == 247;
            if (paransBanco.Banco.Codigo == "104")
            {
                if (!indicaTributoAgCodCedFormatado)
                {
                    xrCedente1.Text = paransBanco.Agencia.ToString() + "/" + paransBanco.AgenciaCodCedente.ToString();
                    xrCedente2.Text = xrCedente1.Text;
                }
                nossoNumero = nossoNumero.Substring(0, nossoNumero.Length - 1) + "-" + nossoNumero.Substring(nossoNumero.Length - 1, 1);
            }
            //   var imagemTemp = GetImagem();
            //    if (imagemTemp != null)
            //        xrImagemBanco.Image = imagemTemp; // osvaldo

            xrNossoNumero1.Text = nossoNumero;
            xrNossoNumero2.Text = xrNossoNumero1.Text;
            xrAceite.Text = "N";
            xrDataDocumento1.Text = docArrecadacao.DataEmissao.ToString("dd/MM/yyyy");
            xrCarteira.Text = paransBanco.SiglaTipoCobranca.ToString();
            xrMoeda.Text = paransBanco.DescricaoMoeda;
            xrEspecieDoc.Text = paransBanco.EspecieDoc;
            xrValorDocumento.Text = (docArrecadacao.VlrPrincipal + docArrecadacao.CorrecaoPre).ToString(VALOR_FORMATADO);
            xrJuros1.Text = docArrecadacao.JurosPre.ToString(VALOR_FORMATADO);
            xrMulta1.Text = docArrecadacao.MultaPre.ToString(VALOR_FORMATADO);
            xrMulta2.Text = xrMulta1.Text;
            xrDesconto1.Text = docArrecadacao.Desconto.ToString(VALOR_FORMATADO);
            xrDesconto2.Text = xrDesconto1.Text;
            xrValorCobrado1.Text = docArrecadacao.VlrTotal.ToString(VALOR_FORMATADO);
            xrValorCobrado2.Text = xrValorCobrado1.Text;

            if (parcela != null)
            {
                xrNParcela1.Text = parcela.ToString();
                xrNParcela2.Text = parcela.ToString();
            }
            else
            {
                xrNParcela1.Text = Parcelas.ToString();
                xrNParcela2.Text = Parcelas.ToString();
            }

            string SacadoNome = "";
            string SacadoEndereco = "";
            string SacadoCPF_CNPJ = "";
            string SacadoCadastro = "";

            if (lancamento.Pessoa != null)
            {
                SacadoNome = lancamento.Pessoa.Nome.ToString();
                if (lancamento.Pessoa.EnderecoFisico != null)
                    SacadoEndereco = lancamento.Pessoa.EnderecoFisico.ToString();
                else
                    SacadoEndereco = lancamento.Pessoa.EnderecoCorrespondencia.ToString();
                SacadoCPF_CNPJ = lancamento.Pessoa.CpfCnpj.ToString();
                if (lancamento.Pessoa.Cmc != null)
                    SacadoCadastro = lancamento.Pessoa.Cmc.ToString();
            }
            else if ((lancamento.Imovel != null) || (lancamento.IdItbi != null))
            {
                ViPessoaTodasCDL Pessoa;
                if (lancamento.IdItbi != null)
                {
                    Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Singleton<ItbiBLL>.Instance.GetAdquirentePrincialItbi((int)lancamento.IdItbi));

                    if (Pessoa.EnderecoFisico != null)
                        SacadoEndereco = Pessoa.EnderecoFisico.ToString();
                    else if (Pessoa.EnderecoCorrespondencia != null)
                        SacadoEndereco = Pessoa.EnderecoCorrespondencia.ToString();
                }
                else
                {
                    Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamento.Imovel.IdPessoaProprietDireito);

                    ViEnderecoExtensoCDL Endimovel = Singleton<ViEnderecoExtensoBLL>.Instance.SelectByKey(lancamento.Imovel.IdEnderecoFisico);
                    SacadoEndereco = Endimovel.EnderecoComplemento + " " + Endimovel.BairroCep + " " + Endimovel.MunicipioEstado;
                }

                SacadoNome = Pessoa.Nome.ToString();
                if (Pessoa.EnderecoFisico != null)
                    SacadoEndereco = Pessoa.EnderecoFisico.ToString();
                else if (Pessoa.EnderecoCorrespondencia != null)
                    SacadoEndereco = Pessoa.EnderecoCorrespondencia.ToString();
                SacadoCPF_CNPJ = Pessoa.CpfCnpjFormatado.ToString();

                if (lancamento.Imovel != null)
                    SacadoCadastro = lancamento.Imovel.NumeroCadastro.ToString();
                else if (Pessoa.Cmc != null)
                    SacadoCadastro = Pessoa.Cmc.ToString();
                else if (CadastrosParcelamento != null)
                    SacadoCadastro = CadastrosParcelamento;
            }

            xrSacado1.Text = SacadoNome;
            xrSacado2.Text = xrSacado1.Text;
            xrEndereco.Text = SacadoEndereco;
            xrCPF_CNPJ.Text = SacadoCPF_CNPJ;
            xrCadastro.Text = SacadoCadastro;

            if (paransBanco.Banco.Id == 3)
            {
                xrInstrucoes1.Text = paransBanco.InstrucaoGuia.ToString();// instrucoesPMB;
                lblInstrucoesBanco.Text = "Instruções(Texto de Responsabilidade do Beneficiário):";
            }
            else
            {
                xrInstrucoes1.Text = paransBanco.InstrucaoGuia.ToString();
            }

            string strTipoProcesso = "";

            if ((lancamento.Tributo.Id != 247)/*multa visa */ && (lancamento.Tributo.Id != 26) && (lancamento.Tributo.Id != 21) /* Taxas diverças */ ) /* ISS Prodam */
            {
                if (lancamento.Tributo.Id == 3)
                {
                    xrInstrucoes2.Text = " Contribuinte : " + SacadoNome.ToString() +
                                                    "\r\n" +
                                                    "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();
                }
                else
                    // if ((lancamento.Tributo.Id != 247)/*multa visa */ && (lancamento.Tributo.Id != 26)) /* ISS Prodam */
                    if (lancamento.Tributo.Id == 89)
                    {
                        AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentoAlvara(lancamento.Id);
                        LicencaTransporteCDL licenca = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentoLicenca(lancamento.Id);
                        if (alvara != null)
                        {
                            if (alvara.TipoProcesso != null)
                                strTipoProcesso = alvara.TipoProcesso.Nome.ToString();
                        }
                        else
                        {
                            if (licenca != null)
                            {
                                if (licenca.TipoProcesso != null)
                                    strTipoProcesso = licenca.TipoProcesso.Nome.ToString();
                            }
                        }

                        if (lancamento.Processo != null)
                        {
                            xrInstrucoes2.Text = "Relativo ao processo: " +
                                                    lancamento.Processo.Numero.ToString() + "/" +
                                                    lancamento.Processo.Exercicio.ToString() +
                                                     "\r\n" +
                                                    strTipoProcesso +
                                                    " - " + SacadoNome.ToString() +
                                                    "\r\n" +
                                                    "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();
                        }
                    }
                    else if (lancamento.Tributo.Id == 22)//ITBI
                    {
                        StringBuilder str = new StringBuilder();
                        str.AppendLine(string.Concat("Relativo ao processo de ITBI: ", lancamento.IdItbi.ToString()));
                        DaParcelamentoCDL daParc = Singleton<DaParcelamentoBLL>.Instance.GetParcelamentoITBI(lancamento.IdItbi.Value);
                        if (daParc != null)
                        {
                            DaParcConfissaoCDL conf = Singleton<DaParcConfissaoBLL>.Instance.GetParcConfissaoParcelamento(daParc.Id);
                            str.AppendLine(string.Concat("Termo: ", conf.Numero.ToString(), "/", conf.Exercicio.ToString()));
                        }
                        xrInstrucoes2.Text = str.ToString();
                    }
                    else if (lancamento.Multa != null)
                    {
                        xrInstrucoes2.Text = /*"Relativo a multa: " +
                                                   lancamento.Multa.NumeroMulta.ToString() + "/" +
                                                   lancamento.Multa.Exercicio.ToString() +
                                                    "\r\n" +*/
                            /*SacadoNome.ToString() +
                            "\r\n" +*/
                                                   "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();

                    }
            }

            else if (lancamento.IfIssDoc != null)
            {

                if (lancamento.IfIssDoc.IfDesDif != null)
                {

                    xrInstrucoes2.Text = "Relativo ao Número da Declaração: " +
                                               lancamento.IfIssDoc.IfDesDif.NumeroDeclaracao.ToString() +
                                                "\r\n;" +
                                               " - Mês de Referência: " + lancamento.IfIssDoc.IfDesDif.MesReferencia.ToString() +
                                               "\r\n" +
                                               " - Ano de Referência: " + lancamento.IfIssDoc.IfDesDif.AnoReferencia.ToString();


                    if (docArrecadacao.CorrecaoPre > 0)
                    {
                        xrInstrucoes2.Text = xrInstrucoes2.Text + "<br/> &nbsp; Observação ao Contribuinte: Valor do Documento emitido com correção de R$ " + docArrecadacao.CorrecaoPre.ToString(VALOR_FORMATADO);
                    }

                }
            }
            else
            {
                xrInstrucoes2.Text = " Contribuinte : " + SacadoNome.ToString() +
                                                "\r\n" +
                                                "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();
            }

            if (lancamento.Tributo.Id == 21)
            {
                if (lancamento.Processo != null)
                {
                    xrInstrucoes2.Text = "Relativo ao processo: " +
                                            lancamento.Processo.Numero.ToString() + "/" +
                                            lancamento.Processo.Exercicio.ToString() +
                                             "\r\n" +
                                            strTipoProcesso +
                                            " - " + lancamento.Pessoa.Nome.ToString() +
                                            "\r\n" +
                                            "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();
                }
            }
            xrCodigoBarras.Text = docArrecadacao.CodigoBarrasSemDv.ToString();
        }

        public XtraReport GetXtraReport()
        {
            return this;
        }
    }
}
