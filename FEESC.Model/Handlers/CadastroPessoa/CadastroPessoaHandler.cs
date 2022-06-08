using FEESC.Model.Commands.Input.CadastroPessoa;
using FEESC.Model.Commands.Output;
using FEESC.Model.Interfaces.Commands;
using FEESC.Model.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization.Json;
using System.Text;


namespace FEESC.Model.Handlers.CadastroPessoa
{
    public class CadastroPessoaHandler : ICommandHandler<CadastroPessoaCommand>
    {
        public RespostaServico RespostaServico { get; set; }
        public RetornoUsuario Retorno { get; set; }

        public CadastroPessoaHandler()
        {
            //_repositorio = Singleton<CaParecerInterferenciaBLL>.Instance;
            Retorno = new RetornoUsuario();
            RespostaServico = new RespostaServico();
        }

        public ICommandResult Handle(CadastroPessoaCommand Command)
        {
            var token = CriarTokenDeAcesso(Retorno);

            RespostaServico = EnviarRequisicaoPessoa(token, Command, Retorno);

            //inserir na base de dados
            return new CadastroPessoaCommandResult(Retorno.Valido, Retorno.MensagemUsuarioToString(Retorno.Notifications), string.Empty, RespostaServico);
        }


        public static string CriarTokenDeAcesso(RetornoUsuario retorno)
        {
            var token = string.Empty;

            try
            {
                string dadosPOST = "client_id=simpliss";
                dadosPOST = dadosPOST + "&client_secret=5CFD62B6F15CE724B8C6F3C909F538CE97D17ED39275E7A604D0654F2D859F84";
                dadosPOST = dadosPOST + "&scope=CadastroPessoasExcetoContribuintes";
                dadosPOST = dadosPOST + "&grant_type=client_credentials";
                var dados = Encoding.UTF8.GetBytes(dadosPOST);
                var requisicaoWeb = WebRequest.CreateHttp("https://blumenau.sc.gov.br/identityserverfeesc/connect/token");
                requisicaoWeb.Method = "POST";
                requisicaoWeb.ContentType = "application/x-www-form-urlencoded";
                requisicaoWeb.ContentLength = dados.Length;
                
                using (var stream = requisicaoWeb.GetRequestStream())
                {
                    stream.Write(dados, 0, dados.Length);
                    stream.Close();
                }

                using (var resposta = requisicaoWeb.GetResponse())
                {
                    var streamDados = resposta.GetResponseStream();
                    StreamReader reader = new StreamReader(streamDados);
                    object objResponse = reader.ReadToEnd();
                    var post = JsonConvert.DeserializeObject<RespostaToken>(objResponse.ToString());
                    token = post.Access_token;
                    streamDados.Close();
                    resposta.Close();
                }
            }
            catch (Exception ex)
            {
                retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.ErroServicoToken.GetStringValue(), ex.Message)));
            }
            
            return token;

        }

        public static RespostaServico EnviarRequisicaoPessoa(string token, CadastroPessoaCommand command, RetornoUsuario retornoUsuario)
        {
            var resultado = new RespostaServico();

            try
            {
                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(CadastroPessoaCommand));
                MemoryStream ms = new MemoryStream();
                serializer.WriteObject(ms, command);
                var str = Encoding.UTF8.GetString(ms.ToArray());
                var dados = Encoding.UTF8.GetBytes(str);
                object retorno = null;

                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://blumenau.sc.gov.br/servicointegracaosiatu/pessoa");
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.ContentLength = dados.Length;
                httpWebRequest.Headers.Add("Authorization", "Bearer " + token);

                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = JsonConvert.SerializeObject(command);

                    streamWriter.Write(json);
                }

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    resultado.HttpStatusCode = httpResponse.StatusCode;
                    resultado.StatusDescricao = httpResponse.StatusDescription;

                }
            }
            catch (Exception ex)
            {
                retornoUsuario.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.ErroServicoPessoa.GetStringValue(), ex.Message)));
            }

            return resultado;

        }
    }

    public enum EMensagemValidacao
    {
        [FEESC.Model.Utils.StringValue("Erro no acesso do serviço de token (autorização) - {0}")]
        ErroServicoToken = 1,
        [FEESC.Model.Utils.StringValue("Erro no acesso do serviço de cadastro pessoa - {0}")]
        ErroServicoPessoa = 2,
       
    }

    public class RespostaToken
    {
        public string Access_token { get; set; }
        public string Expires_in { get; set; }
        public string Token_type { get; set; }
        public string Scope { get; set; }
    }

    public class RespostaServico
    {
        public HttpStatusCode HttpStatusCode { get; set; }
        public string StatusDescricao { get; set; }

    }

}
