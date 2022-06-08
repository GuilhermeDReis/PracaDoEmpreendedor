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
using System;
using System.Drawing;


namespace FEESC.Report.Siatu.Boleto
{
    public partial class Boleto : XtraReport, IBoletoFEESC
    {
        public const string VALORFORMATADO = "#,0.00";

        public string CadastrosParcelamento { get; set; }

        public string Parcelas { get; set; }

        public byte[] Imagem { get; set; }

		public string Observacao { get; set; }
		
        public ViParcRefisAbertoPessoaCDL InformacoesParcelamento { get; set; }

        public Boleto()
        {
            InitializeComponent();
        }

        public Image InseriImagem(byte[] logoBanco)
        {
            return InserirImagem(logoBanco);
        }

        public void GeraBoleto(TributoCDL tributo, LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, bool ehrefis, ParcelaCDL parcela)
        {
            int? intParcela = null;
            if (parcela != null)
            {
                intParcela = parcela.NroParcela;
            }
            GerarBoleto(GetParansBancoFichaComp(tributo), lancamento, docArrecadacao, ehrefis, intParcela);
        }

        public ParansBancoFichaCompCDL GetParansBancoFichaComp(TributoCDL tributo)
        {
            return Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(tributo, DateTime.Now.Year);
        }

        public void EsconderLinhaDeCorte()
        {
        }

        public float RetornarTamanhoBoleto()
        {
            throw new NotImplementedException();
        }

        public Image InserirImagem(byte[] logoBanco)
        {
            if (logoBanco == null)
                return null;

            MemoryStream ms = new MemoryStream(logoBanco, 0, logoBanco.Length);
            ms.Write(logoBanco, 0, logoBanco.Length);
            System.Drawing.Image newImage = Image.FromStream(ms, true);
            xrImagemBanco.Image = newImage;
            return newImage;
        }

        public XtraReport GetXtraReport()
        {
            return this;
        }

        public Image GetImagem()
        {
            if (Imagem != null)
            {
                System.Drawing.Image newImage;
                MemoryStream ms = new MemoryStream(Imagem, 0, Imagem.Length);
                ms.Write(Imagem, 0, Imagem.Length);
                newImage = Image.FromStream(ms, true);
                return newImage;
            }
            return null;
        }

        public void GerarBoleto(ParansBancoFichaCompCDL paransBanco, LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, bool ehrefis, int? parcela, string observacoes)
        {
            GerarBoleto(paransBanco, lancamento, docArrecadacao, ehrefis, parcela);
            xrInstrucoes2.Text += observacoes;
        }

        public void GerarBoleto(ParansBancoFichaCompCDL paransBanco, LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, bool ehrefis, int? parcela)
        {
            String enderecoPMB = "Av. Castelo Branco, 2 - Praça\n Vitor Konder - Centro\n CEP: 89010-904\n 83.108.375/0001-15";
            String instrucoesPMB = "Após o vencimento cobrar multa de 0.33% ao dia (limitado a 10%), mais 1% de juros ao mês.\n" +
                                   "A data limite para o pagamento com este carne é ??";
            String tituloSacado = "PREFEITURA MUNICIPAL \n DE BLUMENAU";
            if (ehrefis)
            {
                xrTributo.Text = "RENOVAR BLUMENAU";
                xrTermo.Text = "Termo: " + InformacoesParcelamento.Confissao;
                paransBanco = GetParansBancoFichaComp(Singleton<TributoBLL>.Instance.SelectByKey(266));
            }
            else
                xrTributo.Text = paransBanco.Tributo.Sigla;

            xrEndereco.Visible = !ehrefis;

            if (paransBanco.Banco.Id == 3 || paransBanco.Banco.Id == 16)
            {
                xrLabel70.Text = enderecoPMB;
            }

            xrLabel2.Text = tituloSacado;

            xrAgencia.Text = paransBanco.Banco.Codigo.ToString() + "-" + paransBanco.Banco.DigitoBanco.ToString();
            xrLinhaDigitavel.Text = docArrecadacao.LinhaDigitavel.ToString();
            xrVencimento1.Text = docArrecadacao.DataVencimento.ToString("dd/MM/yyyy");
            xrVencimento2.Text = xrVencimento1.Text;
            if (String.IsNullOrEmpty(paransBanco.LocalPagamento))
            {
                xrLocalPagamento1.Text = "PAGAR PREFERENCIALMENTE EM AGÊNCIA " + paransBanco.Banco.Sigla;
            }
            else if (paransBanco.Banco.Id == 3 || paransBanco.Banco.Id == 16)
            {
                xrLocalPagamento1.Text = paransBanco.LocalPagamento;
            }
            else
            {
                xrLocalPagamento1.Text = paransBanco.LocalPagamento;
            }
            xrNomeCedente.Text = paransBanco.DescricaoCedente.ToString();

            if (paransBanco.AgenciaCodCedente != null)
                xrCedente1.Text = paransBanco.Agencia.ToString() + "/" + paransBanco.AgenciaCodCedente.ToString();
            else
                xrCedente1.Text = paransBanco.Agencia.ToString() + "/" + paransBanco.CodCedente.ToString();

            xrCedente2.Text = xrCedente1.Text;
            xrDataProcessamento.Text = docArrecadacao.DataProcessamento.ToString("dd/MM/yyyy");
            xrNumeroDocumento1.Text = docArrecadacao.NumeroControle.ToString();
            xrNumeroDocumento2.Text = xrNumeroDocumento1.Text;

            string nossoNumero = docArrecadacao.NumeroDocumentoBoleto.ToString();

            if (paransBanco.Banco.Codigo == "104")
            {
                nossoNumero = nossoNumero.Substring(0, nossoNumero.Length - 1) + "-" + nossoNumero.Substring(nossoNumero.Length - 1, 1);
            }

            xrImagemBanco.Image = GetImagem();

            // xrNomeBanco.Text = paransBanco.Banco.Sigla;
            xrNossoNumero1.Text = nossoNumero;
            xrNossoNumero2.Text = xrNossoNumero1.Text;
            xrAceite.Text = "N";
            xrDataDocumento1.Text = docArrecadacao.DataEmissao.ToString("dd/MM/yyyy");
            xrCarteira.Text = paransBanco.SiglaTipoCobranca.ToString();
            xrMoeda.Text = paransBanco.DescricaoMoeda;
            if (paransBanco.Banco.Id == 3 || paransBanco.Banco.Id == 16)
            {
                xrEspecieDoc.Text = "Taxa/Tributos";
            }
            else
            {
                xrEspecieDoc.Text = paransBanco.EspecieDoc;
            }
            xrQuantidadeMoeda.Text = "1";
            if (paransBanco.Banco.Id == 16)
                xrQuantidadeMoeda.Text = "";
            xrValorDocumento.Text = (docArrecadacao.VlrPrincipal + docArrecadacao.CorrecaoPre).ToString(VALORFORMATADO);
            xrValorPagar1.Text = xrValorDocumento.Text;
            xrJuros1.Text = docArrecadacao.JurosPre.ToString(VALORFORMATADO);
            xrMulta1.Text = docArrecadacao.MultaPre.ToString(VALORFORMATADO);
            xrMulta2.Text = xrMulta1.Text;
            xrDesconto1.Text = docArrecadacao.Desconto.ToString(VALORFORMATADO);
            xrDesconto2.Text = xrDesconto1.Text;
            xrValorCobrado1.Text = docArrecadacao.VlrTotal.ToString(VALORFORMATADO);
            xrValorCobrado2.Text = xrValorCobrado1.Text;
            if (parcela != null)
            {
                xrNParcela1.Text = parcela.ToString();
                xrNParcela2.Text = parcela.ToString();
            }
            else
            {
                xrNParcela1.Text = Parcelas;
                xrNParcela2.Text = Parcelas;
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
            else if (lancamento.Imovel != null)
            {
                ViPessoaTodasCDL Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamento.Imovel.IdPessoaProprietDireito);
                SacadoNome = Pessoa.Nome.ToString();
                if (Pessoa.EnderecoFisico != null)
                    SacadoEndereco = Pessoa.EnderecoFisico.ToString();
                else
                    SacadoEndereco = Pessoa.EnderecoCorrespondencia.ToString();
                SacadoCPF_CNPJ = Pessoa.CpfCnpjFormatado.ToString();

                if (Pessoa.Cmc != null)
                    SacadoCadastro = Pessoa.Cmc.ToString();

                if (CadastrosParcelamento != null)
                    SacadoCadastro = CadastrosParcelamento;
            }

            xrSacado1.Text = SacadoNome;
            xrSacado2.Text = xrSacado1.Text;
            xrEndereco.Text = SacadoEndereco;
            xrCPF_CNPJ.Text = SacadoCPF_CNPJ;
            xrCadastro.Text = SacadoCadastro;

            if (paransBanco.Banco.Id == 3 || paransBanco.Banco.Id == 16)
            {
                xrInstrucoes1.Text = paransBanco.InstrucaoGuia.ToString();// instrucoesPMB;
                xrLabel45.Text = "Instruções(Texto de Responsabilidade do Beneficiário):";
            }
            else
            {
                xrInstrucoes1.Text = paransBanco.InstrucaoGuia.ToString();
            }
            string strTipoProcesso = "";

            if ((lancamento.Tributo.Id != 247)/*multa visa */ && (lancamento.Tributo.Id != 26) && (lancamento.Tributo.Id != 21) /* Taxas diverças */ ) /* ISS Prodam */
            {
                if (lancamento.Tributo.Id == 3 || paransBanco.Banco.Id == 16)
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

                    else if (lancamento.Multa != null)
                    {
                        xrInstrucoes2.Text = "Relativo a multa: " +
                                                   lancamento.Multa.NumeroMulta.ToString() + "/" +
                                                   lancamento.Multa.Exercicio.ToString() +
                                                    "\r\n" +
                                                   " - " + SacadoNome.ToString() +
                                                   "\r\n" +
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
                        xrInstrucoes2.Text = xrInstrucoes2.Text + "<br/> &nbsp; Observação ao Contribuinte: Valor do Documento emitido com correção de R$ " + docArrecadacao.CorrecaoPre.ToString(VALORFORMATADO);
                    }
                }
            }
            else
            {
                xrInstrucoes2.Text = "Contribuinte : " + SacadoNome.ToString() +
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

        //private void Gerar(TributoCDL tributo, LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, bool ehrefis, ParcelaCDL parcela)
        //{
        //    ParansBancoFichaCompCDL paransBanco;
        //    TributoCDL TribParans = new TributoCDL();
        //    TribParans = tributo;
        //    String enderecoPMB = "Av. Castelo Branco, 2 - Praça\n Vitor Konder - Centro\n CEP: 89010-904\n 83.108.375/0001-15";
        //    String instrucoesPMB = "Após o vencimento cobrar multa de 0.33% ao dia (limitado a 10%), mais 1% de juros ao mês.\n" +
        //                           "A data limite para o pagamento com este carne é ??";
        //    String tituloSacado = "PREFEITURA MUNICIPAL \n DE BLUMENAU";
        //    if (ehrefis)
        //    {
        //        xrTributo.Text = "RENOVAR BLUMENAU";
        //        xrTermo.Text = "Termo: " + InformacoesParcelamento.Confissao;
        //        TribParans = Singleton<TributoBLL>.Instance.SelectByKey(266);
        //    }
        //    else
        //        xrTributo.Text = tributo.Sigla;

        //    paransBanco = GetParansBancoFichaComp(TribParans);

        //    xrEndereco.Visible = !ehrefis;

        //    if (paransBanco.Banco.Id == 3 || paransBanco.Banco.Id == 16)
        //    {
        //        xrLabel70.Text = enderecoPMB;
        //    }

        //    xrLabel2.Text = tituloSacado;

        //    xrAgencia.Text = paransBanco.Banco.Codigo.ToString() + "-" + paransBanco.Banco.DigitoBanco.ToString();
        //    xrLinhaDigitavel.Text = docArrecadacao.LinhaDigitavel.ToString();
        //    xrVencimento1.Text = docArrecadacao.DataVencimento.ToString("dd/MM/yyyy");
        //    xrVencimento2.Text = xrVencimento1.Text;
        //    if (String.IsNullOrEmpty(paransBanco.LocalPagamento))
        //    {
        //        xrLocalPagamento1.Text = "PAGAR PREFERENCIALMENTE EM AGÊNCIA " + paransBanco.Banco.Sigla;
        //    }
        //    else if (paransBanco.Banco.Id == 3 || paransBanco.Banco.Id == 16)
        //    {
        //        xrLocalPagamento1.Text = paransBanco.LocalPagamento;
        //    }
        //    else
        //    {
        //        xrLocalPagamento1.Text = paransBanco.LocalPagamento;
        //    }
        //    xrNomeCedente.Text = paransBanco.DescricaoCedente.ToString();

        //    if (paransBanco.AgenciaCodCedente != null)
        //        xrCedente1.Text = paransBanco.Agencia.ToString() + "/" + paransBanco.AgenciaCodCedente.ToString();
        //    else
        //        xrCedente1.Text = paransBanco.Agencia.ToString() + "/" + paransBanco.CodCedente.ToString();

        //    xrCedente2.Text = xrCedente1.Text;
        //    xrDataProcessamento.Text = docArrecadacao.DataProcessamento.ToString("dd/MM/yyyy");
        //    xrNumeroDocumento1.Text = docArrecadacao.NumeroControle.ToString();
        //    xrNumeroDocumento2.Text = xrNumeroDocumento1.Text;

        //    string nossoNumero = docArrecadacao.NumeroDocumentoBoleto.ToString();

        //    if (paransBanco.Banco.Codigo == "104")
        //    {
        //        nossoNumero = nossoNumero.Substring(0, nossoNumero.Length - 1) + "-" + nossoNumero.Substring(nossoNumero.Length - 1, 1);
        //    }

        //    xrImagemBanco.Image = GetImagem();

        //    // xrNomeBanco.Text = paransBanco.Banco.Sigla;
        //    xrNossoNumero1.Text = nossoNumero;
        //    xrNossoNumero2.Text = xrNossoNumero1.Text;
        //    xrAceite.Text = "N";
        //    xrDataDocumento1.Text = docArrecadacao.DataEmissao.ToString("dd/MM/yyyy");
        //    xrCarteira.Text = paransBanco.SiglaTipoCobranca.ToString();
        //    xrMoeda.Text = paransBanco.DescricaoMoeda;
        //    if (paransBanco.Banco.Id == 3 || paransBanco.Banco.Id == 16)
        //    {
        //        xrEspecieDoc.Text = "Taxa/Tributos";
        //    }
        //    else
        //    {
        //        xrEspecieDoc.Text = paransBanco.EspecieDoc;
        //    }
        //    xrQuantidadeMoeda.Text = "1";
        //    if (paransBanco.Banco.Id == 16)
        //        xrQuantidadeMoeda.Text = "";
        //    xrValorDocumento.Text = (docArrecadacao.VlrPrincipal + docArrecadacao.CorrecaoPre).ToString(VALORFORMATADO);
        //    xrValorPagar1.Text = xrValorDocumento.Text;
        //    xrJuros1.Text = docArrecadacao.JurosPre.ToString(VALORFORMATADO);
        //    xrMulta1.Text = docArrecadacao.MultaPre.ToString(VALORFORMATADO);
        //    xrMulta2.Text = xrMulta1.Text;
        //    xrDesconto1.Text = docArrecadacao.Desconto.ToString(VALORFORMATADO);
        //    xrDesconto2.Text = xrDesconto1.Text;
        //    xrValorCobrado1.Text = docArrecadacao.VlrTotal.ToString(VALORFORMATADO);
        //    xrValorCobrado2.Text = xrValorCobrado1.Text;
        //    if (parcela != null)
        //    {
        //        xrNParcela1.Text = parcela.NroParcela.ToString();
        //        xrNParcela2.Text = parcela.NroParcela.ToString();
        //    }
        //    else
        //    {
        //        xrNParcela1.Text = _parcelas;
        //        xrNParcela2.Text = _parcelas;
        //    }

        //    string SacadoNome = "";
        //    string SacadoEndereco = "";
        //    string SacadoCPF_CNPJ = "";
        //    string SacadoCadastro = "";
        //    if (lancamento.Pessoa != null)
        //    {
        //        SacadoNome = lancamento.Pessoa.Nome.ToString();
        //        if (lancamento.Pessoa.EnderecoFisico != null)
        //            SacadoEndereco = lancamento.Pessoa.EnderecoFisico.ToString();
        //        else
        //            SacadoEndereco = lancamento.Pessoa.EnderecoCorrespondencia.ToString();
        //        SacadoCPF_CNPJ = lancamento.Pessoa.CpfCnpj.ToString();
        //        if (lancamento.Pessoa.Cmc != null)
        //            SacadoCadastro = lancamento.Pessoa.Cmc.ToString();
        //    }
        //    else if (lancamento.Imovel != null)
        //    {
        //        ViPessoaTodasCDL Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(lancamento.Imovel.IdPessoaProprietDireito);
        //        SacadoNome = Pessoa.Nome.ToString();
        //        if (Pessoa.EnderecoFisico != null)
        //            SacadoEndereco = Pessoa.EnderecoFisico.ToString();
        //        else
        //            SacadoEndereco = Pessoa.EnderecoCorrespondencia.ToString();
        //        SacadoCPF_CNPJ = Pessoa.CpfCnpjFormatado.ToString();

        //        if (Pessoa.Cmc != null)
        //            SacadoCadastro = Pessoa.Cmc.ToString();

        //        if (CadastrosParcelamento != null)
        //            SacadoCadastro = CadastrosParcelamento;
        //    }

        //    xrSacado1.Text = SacadoNome;
        //    xrSacado2.Text = xrSacado1.Text;
        //    xrEndereco.Text = SacadoEndereco;
        //    xrCPF_CNPJ.Text = SacadoCPF_CNPJ;
        //    xrCadastro.Text = SacadoCadastro;

        //    if (paransBanco.Banco.Id == 3 || paransBanco.Banco.Id == 16)
        //    {
        //        xrInstrucoes1.Text = paransBanco.InstrucaoGuia.ToString();// instrucoesPMB;
        //        xrLabel45.Text = "Instruções(Texto de Responsabilidade do Beneficiário):";
        //    }
        //    else
        //    {
        //        xrInstrucoes1.Text = paransBanco.InstrucaoGuia.ToString();
        //    }
        //    string strTipoProcesso = "";

        //    if ((lancamento.Tributo.Id != 247)/*multa visa */ && (lancamento.Tributo.Id != 26) && (lancamento.Tributo.Id != 21) /* Taxas diverças */ ) /* ISS Prodam */
        //    {
        //        if (lancamento.Tributo.Id == 3 || paransBanco.Banco.Id == 16)
        //        {
        //            xrInstrucoes2.Text = " Contribuinte : " + SacadoNome.ToString() +
        //                                            "\r\n" +
        //                                            "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();
        //        }
        //        else
        //            // if ((lancamento.Tributo.Id != 247)/*multa visa */ && (lancamento.Tributo.Id != 26)) /* ISS Prodam */
        //            if (lancamento.Tributo.Id == 89)
        //            {
        //                AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentoAlvara(lancamento.Id);
        //                LicencaTransporteCDL licenca = Singleton<AlvaraSanitarioLancamentoBLL>.Instance.GetLancamentoLicenca(lancamento.Id);
        //                if (alvara != null)
        //                {
        //                    if (alvara.TipoProcesso != null)
        //                        strTipoProcesso = alvara.TipoProcesso.Nome.ToString();
        //                }
        //                else
        //                {
        //                    if (licenca != null)
        //                    {
        //                        if (licenca.TipoProcesso != null)
        //                            strTipoProcesso = licenca.TipoProcesso.Nome.ToString();
        //                    }
        //                }

        //                if (lancamento.Processo != null)
        //                {
        //                    xrInstrucoes2.Text = "Relativo ao processo: " +
        //                                            lancamento.Processo.Numero.ToString() + "/" +
        //                                            lancamento.Processo.Exercicio.ToString() +
        //                                             "\r\n" +
        //                                            strTipoProcesso +
        //                                            " - " + SacadoNome.ToString() +
        //                                            "\r\n" +
        //                                            "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();
        //                }
        //            }

        //            else if (lancamento.Multa != null)
        //            {
        //                xrInstrucoes2.Text = "Relativo a multa: " +
        //                                           lancamento.Multa.NumeroMulta.ToString() + "/" +
        //                                           lancamento.Multa.Exercicio.ToString() +
        //                                            "\r\n" +
        //                                           " - " + SacadoNome.ToString() +
        //                                           "\r\n" +
        //                                           "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();

        //            }
        //    }

        //    else if (lancamento.IfIssDoc != null)
        //    {
        //        if (lancamento.IfIssDoc.IfDesDif != null)
        //        {
        //            xrInstrucoes2.Text = "Relativo ao Número da Declaração: " +
        //                                       lancamento.IfIssDoc.IfDesDif.NumeroDeclaracao.ToString() +
        //                                        "\r\n;" +
        //                                       " - Mês de Referência: " + lancamento.IfIssDoc.IfDesDif.MesReferencia.ToString() +
        //                                       "\r\n" +
        //                                       " - Ano de Referência: " + lancamento.IfIssDoc.IfDesDif.AnoReferencia.ToString();

        //            if (docArrecadacao.CorrecaoPre > 0)
        //            {
        //                xrInstrucoes2.Text = xrInstrucoes2.Text + "<br/> &nbsp; Observação ao Contribuinte: Valor do Documento emitido com correção de R$ " + docArrecadacao.CorrecaoPre.ToString(VALORFORMATADO);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        xrInstrucoes2.Text = "Contribuinte : " + SacadoNome.ToString() +
        //                                        "\r\n" +
        //                                        "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();
        //    }

        //    if (lancamento.Tributo.Id == 21)
        //    {
        //        if (lancamento.Processo != null)
        //        {
        //            xrInstrucoes2.Text = "Relativo ao processo: " +
        //                                    lancamento.Processo.Numero.ToString() + "/" +
        //                                    lancamento.Processo.Exercicio.ToString() +
        //                                     "\r\n" +
        //                                    strTipoProcesso +
        //                                    " - " + lancamento.Pessoa.Nome.ToString() +
        //                                    "\r\n" +
        //                                    "Lançamento referente : " + lancamento.Tributo.Descricao.ToString() + " - " + lancamento.Exercicio.ToString();
        //        }
        //    }
        //    xrCodigoBarras.Text = docArrecadacao.CodigoBarrasSemDv.ToString();
        //}
    }
}
