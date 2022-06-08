using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FEESC.Model.CDL.PracaEmpreendedor
{
    public class EmailPracaEmpreendedor
    {
        private BcBoletimInformacaoCDL _boletim = null;

        private string _emailRemetente = "egoverno@blumenau.sc.gov.br";

        public EmailPracaEmpreendedor(BcBoletimInformacaoCDL boletim)
        {
            _boletim = boletim;
        }

        public bool VerificaDebug()
        {
            var debug = false;

#if DEBUG
            debug = true;
#else
            debug = false;
#endif

            return debug;
        }

        public RetornoEnvioEmail EnviarEmail(ParametroEnvioEmail par)
        {
            var debug = VerificaDebug();
            var publicadoEm = AmbientePublicacao.VerificaAmbientePublicacao();

            if (publicadoEm == Enums.AmbienteDePublicacao.Orablu)
            {
                return debug ? null : EmailService.Enviar(par);
            }
            else
            {
                return null;
            }
        }

        public List<RetornoEnvioEmail> RetornaListaDeEmailsEnviados(List<RetornoEnvioEmail> emailsEnviados, ParametroEnvioEmail par)
        {
            var debug = VerificaDebug();
            var publicadoEm = AmbientePublicacao.VerificaAmbientePublicacao();
            RetornoEnvioEmail emailEnviado;

            if (publicadoEm == Enums.AmbienteDePublicacao.Orablu)
            {
                emailEnviado = debug ? null : EmailService.Enviar(par);
                
                emailsEnviados.Add(emailEnviado);
            }

            return emailsEnviados;
        }

        public RetornoEnvioEmail EnviaEmailAoGravarBoletim()
        {
            if (_boletim == null)
                return null;

            var cpfCnpjFormatado = "";

            if (_boletim.CpfCnpj.Length > 11)
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            else
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"000\.000\.000\-00");

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },

                Mensagem = @"
O Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado + @" foi cadastrado com sucesso. Para dar continuidade ao processo, acesse o Portal do Cidadão (<a href=""http://www.blumenau.sc.gov.br/cidadao"">www.blumenau.sc.gov.br/cidadao</a>), anexe a documentação exigida e em seguida clique em “Enviar documentos para análise”.
<br/>
<b>Atenção!</b> Os documentos somente serão apreciados após o envio da documentação exigida por meio do botão <i>“Enviar documentos para análise”</i>.
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor",

                Remetente = _emailRemetente,
            };

            var envia = EnviarEmail(par);

            return envia;
        }

        public RetornoEnvioEmail EnviaEmailAoSolicitarAnaliseDocumentacao()
        {
            if (_boletim == null)
                return null;

            var cpfCnpjFormatado = "";

            if (_boletim.CpfCnpj.Length > 11)
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            else
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"000\.000\.000\-00");

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },

                Mensagem = @"
Os documentos relativos ao empreendimento para (" + _boletim.RazaoSocial + " " + cpfCnpjFormatado + @") foram enviados para análise da documentação. Aguarde o retorno da Praça do Empreendedor.
<br/>
O andamento do processo pode ser acompanhado no Portal do Cidadão (<a href=""http://www.blumenau.sc.gov.br/cidadao"">www.blumenau.sc.gov.br/cidadao</a>). Caso exista alguma pendência com a documentação enviada será emitida notificação ao requerente no e-mail cadastrado no site do município.
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor",

                Remetente = _emailRemetente,
            };

            var envia = EnviarEmail(par);

            return envia;
        }

        public RetornoEnvioEmail EnviaEmailQuandoAnaliseIndeferida()
        {
            if (_boletim == null)
                return null;

            var cpfCnpjFormatado = "";

            if (_boletim.CpfCnpj.Length > 11)
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"00\.000\.000\/0000\-00");
            else
                cpfCnpjFormatado = Convert.ToUInt64(_boletim.CpfCnpj).ToString(@"000\.000\.000\-00");

            var analiseDocumentacao = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(_boletim.Id);

            var listBcBoletimDocUpload = Singleton<BcBoletimDocumentoUploadBLL>.Instance.RetornaUltimoDocumentosUploadIndeferidorPorBcBoletimInformacao(_boletim.Id);

            string htmlDocumentos = RetornaStringDocumentosDeAnaliseParaEmail(listBcBoletimDocUpload);

            ParametroEnvioEmail par = new ParametroEnvioEmail
            {
                Assunto = "Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado,
                Destinatarios = new string[] { _boletim.EmailContador, _boletim.Email },

                Mensagem = @"
Existem pendências na documentação enviada junto ao Boletim de Informações para " + _boletim.RazaoSocial + " - " + cpfCnpjFormatado + @". Confira abaixo as pendências:
<br/><br/>
<div align=""center"">
	<div align=""left"" style=""background-color: rgb(225, 225, 225); width: 90%; border: 15px solid rgb(225, 225, 225);"">
		<i>" + analiseDocumentacao.Parecer + @"
        " + htmlDocumentos + @"
        </i>
	</div>
</div>
<br/><br/>
Para corrigir as pendências informadas acima acesse o Portal do Cidadão (<a href=""http://www.blumenau.sc.gov.br/cidadao"">www.blumenau.sc.gov.br/cidadao</a>), anexe a documentação necessária e em seguida clique em “Enviar documentos para análise”.
<br/><br/>
<b>Atenção!</b> Os documentos somente serão analisados depois que for solicitada análise da documentação através do botão <i>“Enviar documentos para análise”</i>.
<br/><br/>
Atenciosamente,<br/>
Praça do Empreendedor",

                Remetente = _emailRemetente,
            };

            var envia = EnviarEmail(par);

            return envia;
        }

        /// <summary>
        /// Envia um e-mail para o contador com todos os anexos, e um e-mail para a pessoa do boletim somente com o alvará.
        /// </summary>
        /// <param name="listaAnexos">Lista de anexos para enviar no e-mail</param>
        /// <returns>Retorna dois RetornoEnvioEmail, o primeiro é o do contador, o segundo é o da pessoa do boletim</returns>
        public List<RetornoEnvioEmail> EnviaEmailQuandoAnaliseDeferida(List<AnexoAnaliseDeferida> listaAnexos)
        {
            var emailsEnviados = new List<RetornoEnvioEmail>();

            var assunto = RetornaAssuntoEmail(_boletim.RazaoSocial, _boletim.CpfCnpjFormatado);

            var mensagemEmail = string.Empty;
            var mensagemDosAnexos = string.Empty;
            ObjetoRetornoAnexo ObjMensagemRetorno = RetornaAnexoEmail(listaAnexos, new ObjetoRetornoAnexo());

            // alteração erro no anexo
            // quando for do tipo EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv, será enviado um link para gerar o boleto, ao invés do pdf anexado
            // caso a lista de anexos tiver arquivo do tipo EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv, adiciona a mensagem com o link de geração do boleto
            if (listaAnexos.Any(f => f.TipoArquivo == EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv || f.TipoArquivo != EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao))
            {
                if (ObjMensagemRetorno.MensagemAnexo != string.Empty)
                {
                    ObjMensagemRetorno.MensagemAnexo += "<br/><br/>";
                }
                ObjMensagemRetorno.MensagemAnexo += "Agora o boleto de alvará não vem mais como um anexo. Para gerar o boleto, acesse o link <a href='http://www.blumenau.sc.gov.br/cidadao/Default.aspx?returnUrl=/Pages/Siatu/Mobiliario/EmissaoAlvara.aspx'>http://www.blumenau.sc.gov.br/cidadao/Default.aspx?returnUrl=/Pages/Siatu/Mobiliario/EmissaoAlvara.aspx</a>.<br/><br/><b>Instrução: Acessar Menu Alvará -> Opção Alvará Pessoa Jurídica</b>";
            }

            #region E-mail para o contador

            mensagemEmail = RetornaTextoEmail(ObjMensagemRetorno.MensagemAnexo);

            var emailContador = new ParametroEnvioEmail
            {
                Assunto = assunto,
                Destinatarios = new string[] { _boletim.EmailContador },
                Anexos = ObjMensagemRetorno.Anexos.ToArray(),
                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

            emailsEnviados = RetornaListaDeEmailsEnviados(emailsEnviados, emailContador);

            #endregion E-mail para o contador

            #region E-mail para a pessoa do boletim

            var emailPessoa = new ParametroEnvioEmail
            {
                Assunto = assunto,
                Destinatarios = new string[] { _boletim.Email },
                Anexos = ObjMensagemRetorno.Anexos.ToArray(),
                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

            emailsEnviados = RetornaListaDeEmailsEnviados(emailsEnviados, emailPessoa);
            #endregion E-mail para a pessoa do boletim

            return emailsEnviados;
        }
    

        public List<RetornoEnvioEmail> EnviaEmailQuandoAlvaraEmOficioSemLancamento(List<AnexoAnaliseDeferida> listaAnexos)
        {
            var emailsEnviados = new List<RetornoEnvioEmail>();

            var assunto = "Boletim de Informações para " + _boletim.RazaoSocial + " - " + _boletim.CpfCnpjFormatado;

            var mensagemEmail = string.Format(@"<p>A empresa CMC - {0} está Inscrita em Ofício, você deverá entrar em contato com a Praça do Empreendedor.</p>", _boletim.Cmc);
            mensagemEmail += @"<p>E-mail: pracadoempreendedor@blumenau.sc.gov.br
                                <br/>Telefone: (47) 3381-7981
                                <br/>Telefone secundário: (47) 3381-7982
                                <br/>Horário de atendimento: 10:00 as 17:00 horas
                                <br/>Endereço: Shopping Park Europeu Via Expressa Paul Fritz Kuehnrich, 1600 - sala 1006 - Itoupava Norte - CEP 89052-381 - Blumenau - SC";
            var mensagemDosAnexos = "";

            #region E-mail para o contador

            var anexos = new Anexo[listaAnexos.Count];

            if (anexos.Length > 0)
                mensagemDosAnexos = "Acompanha esta mensagem, em anexo:<br/>";

            for (int i = 0; i < listaAnexos.Count; i++)
            {
                anexos[i] = new Anexo() { Arquivo = listaAnexos[i].Arquivo, Nome = listaAnexos[i].NomeDoAnexo + "_" + _boletim.CpfCnpj.Trim() + ".pdf" };
                mensagemDosAnexos += " - " + listaAnexos[i].NomeDoAnexoParaMensagem + "<br/>";
            }

            mensagemEmail += mensagemDosAnexos;
            mensagemEmail += @"
<br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            var emailContador = new ParametroEnvioEmail
            {
                Assunto = assunto,
                Destinatarios = new string[] { _boletim.EmailContador },
                Anexos = anexos,
                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

#if !DEBUG
            emailsEnviados.Add(EmailService.Enviar(emailContador));
#endif
            #endregion E-mail para o contador

            #region E-mail para a pessoa do boletim

            listaAnexos = listaAnexos.Where(item => item.TipoArquivo == EnumEmailBicimTipoArquivo.Alvara).ToList();

            anexos = new Anexo[listaAnexos.Count];

            if (anexos.Length > 0)
                mensagemDosAnexos = "Acompanha esta mensagem, em anexo:<br/>";

            for (int i = 0; i < listaAnexos.Count; i++)
            {
                anexos[i] = new Anexo() { Arquivo = listaAnexos[i].Arquivo, Nome = listaAnexos[i].NomeDoAnexo + "_" + _boletim.CpfCnpj.Trim() + ".pdf" };
                mensagemDosAnexos += " - " + listaAnexos[i].NomeDoAnexoParaMensagem + "<br/>";
            }

            mensagemEmail += mensagemDosAnexos;
            mensagemEmail += @"
<br/>
Atenciosamente,<br/>
Praça do Empreendedor";

            var emailPessoa = new ParametroEnvioEmail
            {
                Assunto = assunto,
                Destinatarios = new string[] { _boletim.Email },
                Anexos = anexos,
                Mensagem = mensagemEmail,

                Remetente = _emailRemetente,
            };

#if !DEBUG
            emailsEnviados.Add(EmailService.Enviar(emailPessoa));
#endif

            #endregion E-mail para a pessoa do boletim

            return emailsEnviados;
        }


        private string RetornaStringDocumentosDeAnaliseParaEmail(List<BcBoletimDocumentoUploadCDL> listDocumentos)
        {
            var html = "";

            foreach (var documento in listDocumentos)
            {
                html += @"<br/><br/>
		                <b>Documento:</b> " + documento.BoletimDocumento.Documento.Descricao + @"
		                <br/><br/>
		                <b>Observação:</b> " + documento.Parecer;
            }

            return html;
        }

        private string RetornaTextoEmail(string textoAnexo)
        {
            var mensagemEmail = string.Format(@"Toda a documentação do Boletim de Informações para <b> {0} - {1} </b> foi aprovada.<br/>
                                                O estabelecimento está inscrito na Prefeitura Municipal de Blumenau sob o <b> CMC {2} </b>.",
                                                _boletim.RazaoSocial, _boletim.CpfCnpj, _boletim.Cmc);
            var assinatura = @"
                                <br/>
                                Atenciosamente,<br/>
                                Praça do Empreendedor";

            mensagemEmail = string.Format("{0} <br/><br/> {1}<br/> {2}{3}", mensagemEmail, textoAnexo, RetornaTextoComplementar(), assinatura);

            return mensagemEmail;
        }

        private ObjetoRetornoAnexo RetornaAnexoEmail(List<AnexoAnaliseDeferida> listaAnexos, ObjetoRetornoAnexo retornAnexo)
        {
            var mensagemDosAnexos = string.Empty;

            var anexos = new List<Anexo>();

            if (listaAnexos.Count > 0)
            {
                mensagemDosAnexos = "Acompanha esta mensagem, em anexo:<br/>";

                // alteração erro no anexo - 2022052531
                // quando for do tipo EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv, será enviado um link para gerar o boleto, ao invés do pdf anexado
                // verificação para quando a lista conter apenas um anexo e ele for do tipo EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv, mandar a mensagem vazia
                if (listaAnexos.Count == 1 && listaAnexos.Any(f => f.TipoArquivo == EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv || f.TipoArquivo != EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao))
                {
                    mensagemDosAnexos = string.Empty;
                }
                
                foreach (var item in listaAnexos)
                {
                    // alteração erro no anexo - 2022052531
                    // quando for do tipo EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv, será enviado um link para gerar o boleto, ao invés do pdf anexado
                    // quando o item não for do tipo EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv, anexa ao e-mail normalmente
                    if (item.TipoArquivo != EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv || item.TipoArquivo != EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao)
                    {
                        var anexo = new Anexo();
                        anexo.Arquivo = item.Arquivo;
                        anexo.Nome = string.Format("{0} - {1}.pdf", item.NomeDoAnexo, _boletim.CpfCnpj.Trim());
                        anexos.Add(anexo);

                        mensagemDosAnexos += string.Format(" - {0} <br/>", item.NomeDoAnexoParaMensagem);
                    }
                }
            }

            retornAnexo.MensagemAnexo = mensagemDosAnexos;
            retornAnexo.Anexos = anexos;

            return retornAnexo;
        }

        private string RetornaAssuntoEmail(string razaoSocial, string cnpj)
        {
            return string.Format("Boletim de Informações para {0} - {1}.", _boletim.RazaoSocial, _boletim.CpfCnpjFormatado);
        }

        private string RetornaTextoComplementar()
        {
            var texto = @"<br/>Para solicitação de seu cadastro no SIMPLISS acesse o site: <a href='https://blumenau.simplissweb.com.br/contrib/Account/Login'>https://blumenau.simplissweb.com.br/contrib/Account/Login</a> e siga o passo a passo abaixo:
                        <div><p>1) Selecione a opção: <b>SOLICITAÇÃO DE ACESSO </b>= Abrirá a página com as seguintes opções:</p>	 
                        <div><p><b>a) NFS-e</b>= Prestadores de Serviços que irão emitir notas fiscais de serviços eletrônica, onde o prestador de serviços com alvará no município terá habilitado a autorização para emissão de suas notas fiscais. <br/></p>
                        <p><b>b) CONTADOR</b> = Responsáveis contábeis pela escrituração fiscal de empresas. <br/></p>
                        <p><b>c) PRESTADOR DE SERVIÇOS</b> = Prestador de Serviços(Pessoa Física ou Jurídica) que não utiliza a emissão de nota fiscal de serviços eletrônica. <br/></p>
                        <p><b>d) TOMADOR DE SERVIÇOS</b> = Contribuinte (Pessoa Física ou Jurídica) não prestador de serviço.<br/></p>
                        </div><p>2) Selecione a opção:  <b>NOVA SOLICITAÇÃO </b> (em uma das alternativas do item anterior)</p>
                        <div><p>Insira o seu CNPJ e a Inscrição Municipal (CMC) e digite o código da Imagem. Clicar em AVANÇAR.</p>
                        <p>Preencha todos os dados da Solicitação para Emissão de Nota Fiscal de Serviços Eletrônica   - Dados do Solicitante </p>
                        <p>Após ter preenchido todos os campos clicar em SALVAR. </p></div></div>
                        <p><b>Observação:</b><p><div>
                        A solicitação será analisada e a resposta referente a autorização/rejeição será enviada via e-mail.
                        Esta mensagem tem caráter informativo e não produz os efeitos próprios da CONSULTA prevista nos artigos 155 e 156 da Lei Complementar nº. 632/2007<br/>
                        </div>";
            return texto.Replace("<div>", "<div style='margin-left:15px;'> ");
        }
    }

    public class AnexoAnaliseDeferida
    {
        public byte[] Arquivo { get; set; }
        public EnumEmailBicimTipoArquivo TipoArquivo { get; set; }
        public string NomeDoAnexo
        {
            get
            {
                switch (TipoArquivo)
                {
                    case EnumEmailBicimTipoArquivo.Alvara: return "ALVARÁ_" + DateTime.Now.Year;
                    case EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv: return "BOLETO_ALVARÁ_ALTERAÇÃO_" + DateTime.Now.Year;
                    case EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao: return "BOLETO_ALVARÁ_INCLUSÃO_" + DateTime.Now.Year;
                    case EnumEmailBicimTipoArquivo.BoletoTaxaDiversa: return "BOLETO_TAXA_DIVERSA";
                    case EnumEmailBicimTipoArquivo.BoletoMetragem: return "BOLETO_ALTERAÇÃO";
                }

                return "";
            }
        }

        public string NomeDoAnexoParaMensagem
        {
            get
            {
                switch (TipoArquivo)
                {
                    case EnumEmailBicimTipoArquivo.Alvara: return "Alvará de localização e funcionamento.";
                    case EnumEmailBicimTipoArquivo.BoletoAlvaraAltEnderAtiv: return "Boleto para pagamento do alvará com alteração.";
                    case EnumEmailBicimTipoArquivo.BoletoAlvaraInclusao: return "Boleto para pagamento do alvará de inclusão.";
                    case EnumEmailBicimTipoArquivo.BoletoTaxaDiversa: return "Boleto para pagamento da taxa diversa.";
                    case EnumEmailBicimTipoArquivo.BoletoMetragem: return "Boletim para pagamento";
                }

                return "";
            }
        }
    }

    public class ObjetoRetornoAnexo
    {
        public string MensagemAnexo { get; set; }
        public List<Anexo> Anexos { get; set; }
    }

    public enum EnumEmailBicimTipoArquivo
    {
        Alvara = 1,
        BoletoTaxaDiversa = 2,
        BoletoAlvaraAltEnderAtiv = 3,
        BoletoAlvaraInclusao = 4,
        BoletoMetragem = 5
    }
}