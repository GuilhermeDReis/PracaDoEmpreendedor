using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.SiatuWeb;
using FEESC.Model.CDL.SiatuWeb;
//using PracaDoEmpreendedor.Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Timers;
using System.Web;

namespace PracaDoEmpreendedor.EnvioDeEmailContribuinteEmpresarial
{
    public class TimerEnviaEmailContribEmpresarial
    {
        private Timer _timer;
        private object _lock = new object();

        private int QuantDeEmailsComAlvara = 100;
        private int QuantDeEmailsSemAlvara = 100;

        private List<FeescEnvioEmailEmpresarialCDL> EmailsParaEnviar;
        private List<FeescEnvioEmailEmpresarialCDL> EmailsSemDestinatario;
        private List<EnvioEmailRetorno> EmailsEnviando;
        private List<EnvioEmailRetorno> EmailsSendoEnviandosNoLoop;
        private FeescEnvioEmailEmpreFiltroCDL Filtro;

        private string Remetente = "egoverno@blumenau.sc.gov.br";

        public void Iniciar(FeescEnvioEmailEmpreFiltroCDL filtro, List<FeescEnvioEmailEmpresarialCDL> emailsParaEnviar)
        {
            EmailsParaEnviar = emailsParaEnviar;
            Filtro = filtro;
            EmailsSendoEnviandosNoLoop = new List<EnvioEmailRetorno>();
            EmailsEnviando = new List<EnvioEmailRetorno>();
            EmailsSemDestinatario = new List<FeescEnvioEmailEmpresarialCDL>();

            Iniciar();
        }

        private void Iniciar()
        {
            _timer = new Timer(1000 * 60);
            _timer.Elapsed += new ElapsedEventHandler(_timer_Elapsed);
            _timer.Start();
        }

        private void Parar()
        {
            _timer.Stop();
        }

        void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            lock (_lock)
            {
                var emailsAindaNaoEnviadosNoLoop = EmailsSendoEnviandosNoLoop.Where(item => EmailService.ConsultarEnvioEmail(item.RetornoEnvio.Token.Token).Situacao == SituacaoEnvio.AGUARDANDO_ENVIO).ToList();
                if (emailsAindaNaoEnviadosNoLoop.Count == 0)
                {
                    if (EmailsParaEnviar.Count > 0)
                        EnviarEmailsPorQuantidade();
                    else
                    {
                        EnviaEmailParaOUsuarioResponsavelPelaChamada();
                        Parar();
                    }
                }
            }
        }

        private void EnviarEmailsPorQuantidade()
        {
            EmailsSendoEnviandosNoLoop = new List<EnvioEmailRetorno>();

            if (Filtro.AnexarAlvara)
            {
                var quantidade = QuantDeEmailsComAlvara;

                if (EmailsParaEnviar.Count < QuantDeEmailsComAlvara)
                    quantidade = EmailsParaEnviar.Count;

                for (int i = 0; i < quantidade; i++)
                {
                    if (String.IsNullOrEmpty(EmailsParaEnviar[i].Email))
                    {
                        EmailsSemDestinatario.Add(EmailsParaEnviar[i]);
                        continue;
                    }

                    var parametros = new ParametroEnvioEmail();
                    parametros.Assunto = Filtro.Assunto;
                    parametros.Mensagem = Filtro.Texto;
                    parametros.Destinatarios = new string[] { EmailsParaEnviar[i].Email };
                    parametros.Remetente = Remetente;
                    parametros.Anexos = new Anexo[] { new Anexo { Arquivo = EmitirAlvara(EmailsParaEnviar[i].IdPessoa, Filtro.IdUsuarioEnvio), Nome = "Alvará.pdf" } };

                    var retornoEmail = EmailService.Enviar(parametros);

                    EmailsParaEnviar[i].Tentativas++;
                    EmailsParaEnviar[i].DataUltTentativa = DateTime.Now;

                    var email = new EnvioEmailRetorno();
                    email.EnvioEmailEmpresarial = EmailsParaEnviar[i];
                    email.RetornoEnvio = retornoEmail;
                    EmailsEnviando.Add(email);

                    var emailNoLoop = new EnvioEmailRetorno();
                    emailNoLoop.EnvioEmailEmpresarial = EmailsParaEnviar[i];
                    emailNoLoop.RetornoEnvio = retornoEmail;
                    EmailsSendoEnviandosNoLoop.Add(emailNoLoop);
                }

                EmailsParaEnviar.RemoveRange(0, quantidade);
            }
            else
            {
                var quantidade = QuantDeEmailsSemAlvara;

                if (EmailsParaEnviar.Count < QuantDeEmailsComAlvara)
                    quantidade = EmailsParaEnviar.Count;

                string[] enderecos = new string[quantidade];

                for (int i = 0; i < quantidade; i++)
                {
                    if (String.IsNullOrEmpty(EmailsParaEnviar[i].Email))
                    {
                        EmailsSemDestinatario.Add(EmailsParaEnviar[i]);
                        continue;
                    }

                    enderecos[i] = EmailsParaEnviar[i].Email;
                }

                var parametros = new ParametroEnvioEmail();
                parametros.Assunto = Filtro.Assunto;
                parametros.Mensagem = Filtro.Texto;
                parametros.Destinatarios = enderecos;
                parametros.Remetente = Remetente;

                var retornoEmail = EmailService.Enviar(parametros);

                for (int i = 0; i < quantidade; i++)
                {
                    EmailsParaEnviar[i].Tentativas++;
                    EmailsParaEnviar[i].DataUltTentativa = DateTime.Now;

                    var email = new EnvioEmailRetorno();
                    email.EnvioEmailEmpresarial = EmailsParaEnviar[i];
                    email.RetornoEnvio = retornoEmail;
                    EmailsEnviando.Add(email);

                    var emailNoLoop = new EnvioEmailRetorno();
                    emailNoLoop.EnvioEmailEmpresarial = EmailsParaEnviar[i];
                    emailNoLoop.RetornoEnvio = retornoEmail;
                    EmailsSendoEnviandosNoLoop.Add(emailNoLoop);
                }

                EmailsParaEnviar.RemoveRange(0, quantidade);
            }
        }

        private void EnviaEmailParaOUsuarioResponsavelPelaChamada()
        {
            var parametros = new ParametroEnvioEmail();
            parametros.Assunto = "E-mails enviados apartir do sistema SiatuWEB";
            parametros.Destinatarios = new string[] { RetornaEmailDoUsuarioDeEnvio() };
            parametros.Remetente = Remetente;

            var mensagem = new StringBuilder("O sistema terminou de enviar os e-mails, porém alguns destinatários contém inconsistências, são eles: <br />");

            var encontrouAlgumComErro = false;

            foreach (var email in EmailsEnviando)
            {
                var consulta = EmailService.ConsultarEnvioEmail(email.RetornoEnvio.Token.Token);

                Singleton<FeescEnvioEmailEmpresarialBLL>.Instance.AtualizaFeescEnvioEmailEmpresarial(email.EnvioEmailEmpresarial, consulta);

                if (email.RetornoEnvio.TemErro || consulta.Situacao != SituacaoEnvio.ENVIADO)
                {
                    encontrouAlgumComErro = true;
                    mensagem.Append(email.EnvioEmailEmpresarial.Nome + "<br />");
                }
            }

            foreach (var semDestinatario in EmailsSemDestinatario)
            {
                encontrouAlgumComErro = true;
                mensagem.Append(semDestinatario.Nome + "<br />");
            }

            parametros.Mensagem = mensagem.ToString();

            if (!encontrouAlgumComErro)
                parametros.Mensagem = "O sistema enviou todos os e-mails com sucesso!";

            EmailService.Enviar(parametros);
        }

        private byte[] EmitirAlvara(int idPessoa, int idSisUsuarioEmissao)
        {
            var servicoDeAlvara = new WSEmissaoAlvara.Alvara();
            byte[] alvara;

            //ver se é ME? talvez... depende da resposta do email do cara né velho

            if (VerificaSePessoaEhMei(idPessoa))
                alvara = servicoDeAlvara.EmitirAlvaraPorPessoaEExercicio(idPessoa, idSisUsuarioEmissao, null, null, 2, DateTime.Now.Month >= 5 ? DateTime.Now.Year : (DateTime.Now.Year - 1));
            else
                alvara = servicoDeAlvara.EmitirAlvara(idPessoa, idSisUsuarioEmissao, null, null, 2, RetornaIdUltimoLancamentoDeAlvaraPago(idPessoa));

            return alvara;
        }

        private bool VerificaSePessoaEhMei(int idPessoa)
        {
            using (var session = ConnectionFactory.Instance().Session.OpenSession())
            {
                var sql = @"select count(*) from siatublu.pessoa_pj_contribuinte where eh_mei = 'S' and id_pessoa_pj_contribuinte = " + idPessoa;

                var query = session.CreateSQLQuery(sql);
                var result = query.List();

                return Convert.ToInt32(result[0]) > 0;
            }
        }

        private string RetornaEmailDoUsuarioDeEnvio()
        {
            using (var session = ConnectionFactory.Instance().Session.OpenSession())
            {
                var query = session.CreateSQLQuery("select email from sis_usuario where id = " + Filtro.IdUsuarioEnvio);
                var result = query.List<string>();

                return result[0] != null ? result[0].ToString() : "";
            }
        }

        private int RetornaIdUltimoLancamentoDeAlvaraPago(int idPessoa)
        {
            using (var session = ConnectionFactory.Instance().Session.OpenSession())
            {
                var sql = @"select *
                          from (select id_lancamento
                                  from siatublu.vi_lancamento
                                 where id_pessoa = {0}
                                   and id_tributo = 3
                                   and id_origem_lancamento = 1
                                   and id_lancamento_situacao_motivo = 2
                                 order by 1 desc)
                         where rownum = 1";

                var query = session.CreateSQLQuery(String.Format(sql, idPessoa));

                var list = query.List();

                if (list != null && list.Count > 0)
                    return Convert.ToInt32(list[0]);

                return 0;
            }
        }
    }
}