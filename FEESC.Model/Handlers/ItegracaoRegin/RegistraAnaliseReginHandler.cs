using FEESC.Framework;
using FEESC.Model.Commands.Input;
using FEESC.Model.Commands.Input.IntegracaoRegin;
using FEESC.Model.Commands.Output;
using FEESC.Model.Interfaces.Commands;
using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Erp;
using System.Web.UI;
using System.Web;
using FEESC.Model.BLL.Visa;
//using FEESC.Model.Handlers.ItegracaoRegin;
using FEESC.Model.BLL.Regin;
using FEESC.Model.Utils;
using FEESC.Model.CDL.Regin;
using FEESC.Model.BLL.Regin.Retorno;
using FEESC.Model.CDL.Regin.Retorno;
//using FEESC.Model.Handlers.Fake;



namespace FEESC.Model.Handlers
{
    public class RegistraAnaliseReginHandler : ICommandHandler<RegistraAnaliseReginCommand>
    {
        public ProtocoloReginRespostaBLL _repositorioResposta;
        public ProtocoloReginAnaliseBLL _repositorioAnalise;

        public RegistraAnaliseReginHandler()
        {
            _repositorioResposta = Singleton<ProtocoloReginRespostaBLL>.Instance;
            _repositorioAnalise = Singleton<ProtocoloReginAnaliseBLL>.Instance;
        }

        public ICommandResult Handle(RegistraAnaliseReginCommand command)
        {
            //if (command != null && command.CodigoCriacaoConsulta != null && !command.CodigoCriacaoConsulta.Equals("n"))
            //{
            //    _repositorioResposta.RegistrarAnalise(command.CodigoCriacaoConsulta, command.CodigoArea, command.StatusAnalise, command.Justificativa, command.TipoAnalise);
            //    return new RegistraAnaliseReginCommandResult(true, string.Empty, "Análise Registrada com sucesso.", null);
            //}

            return new RegistraAnaliseReginCommandResult(false, string.Empty, string.Empty, null);

        }

        public ICommandResult HandleAtualizaAnalise(RegistraAnaliseReginCommand command)
        {
            if (command != null)
            {
                //if (string.IsNullOrEmpty(command.CodigoCriacaoConsulta))
                //    return new RegistraAnaliseReginCommandResult(false, " - Consulta não integrada ao REGIN", " - Estas consultas poderão ser analisadas normalmente até que todas sejam integradas.", null);

                var resposta = _repositorioResposta.RetornarRespostaLegalizacaoPorProtocolo(command.NumeroProtocoloLegalizacao);

                if (resposta == null)
                {
                    //Primeiro é criado uma resposta generica, dizendo que esta esperando analise.
                    // Depois que termina o bicim, criamos uma nova reposta pro protocolo dizendo que finalizou o bicim
                    //_repositorioResposta.RegistrarAnalise(command.CodigoCriacaoConsulta, command.CodigoArea, command.StatusAnalise, command.Justificativa, command.TipoAnalise);
                    //resposta = _repositorioResposta.RetornarRespostaLegalizacaoPorProtocolo(command.NumeroProtocoloLegalizacao);
                    if (resposta == null)
                        return new RegistraAnaliseReginCommandResult(false, "Não foi encontrado resposta lçegalização para este protocolo", "Análise não encontrada.", null);

                }

                var analise = _repositorioAnalise.RetornarAnalisePorIdProtocoloRespostaECodigoArea(resposta.Id, command.CodigoArea, command.TipoAnalise);

                if (analise == null)
                {
                    return new RegistraAnaliseReginCommandResult(false, "Não foi encontrado área de análise para esta secretaria", "Análise não encontrada.", null);
                }

                _repositorioAnalise.AlterarStatusRegistroAnalise(analise, command.StatusAnalise, command.Justificativa);

                return new RegistraAnaliseReginCommandResult(true, string.Empty, "Análise Registrada com sucesso.", null);
            }

            return new RegistraAnaliseReginCommandResult(false, string.Empty, string.Empty, null);

        }

        private RetornoUsuario Validar(PedidoViabilidadeReginCDL pedidoViabilidade)
        {
            var retornoUsuario = new RetornoUsuario();

            return retornoUsuario;
        }

        public enum EMensagemValidacao
        {
            //[StringValue("Este CpfCnj nao tem cadastro na prefeitura de Blumenau")]
            //CpfCnpjNaoConstaNosCadastros = 1,
            //[StringValue("CpfCnpj inválido.")]
            //CpfCnpjInvalido = 2,
            //[StringValue("CpfCnpj nulo.")]
            //CpfCnpjnulo = 3,
            //[StringValue("O Pedido de viabilidade com este código já foi finalizado")]
            //PedidoViabilidadeFinalizado = 4
        }

    }

}
