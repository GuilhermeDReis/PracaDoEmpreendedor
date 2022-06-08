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



namespace FEESC.Model.Handlers
{
    public class FinalizaProtocoloReginHandler : ICommandHandler<FinalizaProtocoloReginCommand>
    {
        public ProtocoloReginRespostaBLL _repositorio;

        public ProtocoloReginAnaliseBLL _analises;

        public PedidoViabilidadeReginBLL _pedido;

        public FinalizaProtocoloReginHandler()
        {
            _repositorio = Singleton<ProtocoloReginRespostaBLL>.Instance;
            _analises = Singleton<ProtocoloReginAnaliseBLL>.Instance;
            _pedido = Singleton<PedidoViabilidadeReginBLL>.Instance;
        }

        public ICommandResult Handle(FinalizaProtocoloReginCommand command)
        {
            if (command != null)
            {
                // FAZER A VERIFICAÇÃO DE TODAS AS  ANALISES SE OS STATUS ESTAO OK PARA DAI FINALIZAR.........

                var retornoValidar = Validar(command.NumeroProtocoloLegalizacao);

                if (retornoValidar.Valido)
                {
                    var retorno = _repositorio.FinalizarProtocoloLegalizacao(command.NumeroProtocoloLegalizacao);

                    return retorno;
                }
                else
                {
                    return new RegistraAnaliseReginCommandResult(false, retornoValidar.MensagemUsuarioToString(retornoValidar.Notifications), "" , retornoValidar);
                }

                //return new RegistraAnaliseReginCommandResult(true, string.Empty, "Análise Registrada com sucesso.", null);
            }

            return new RegistraAnaliseReginCommandResult(false, string.Empty, string.Empty, null);

        }

        private RetornoUsuario Validar(string numeroProtocolo)
        {
            var retornoUsuario = new RetornoUsuario();
            ValidarAnalises(retornoUsuario, numeroProtocolo);
            return retornoUsuario;
        }

        private RetornoUsuario ValidarAnalises(RetornoUsuario retorno, string numeroProtocolo)
        {
            if (string.IsNullOrEmpty(numeroProtocolo))
            {
                retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.ViabilidadeNaoIntegradaComREGIN.GetStringValue(), "Finalização Processo")));
                return retorno;
            }

            //pega a resposta para achar as analises
            var resposta = _repositorio.RetornarRespostaLegalizacaoPorProtocolo(numeroProtocolo);

            //pegar lista de analises 
            var analises = _analises.RetornarAnalises(resposta.Id);
            // percorrer lista e  verificar se todas as analises foram feitas .

            foreach (var item in analises)
            {
                if (item.Status == EnumStatusAnalise.Pendente)
                    retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.FaltamAnaliseParaCompletar.GetStringValue(), "Finalização Processo")));
            }

            return retorno;
        }

        public enum EMensagemValidacao
        {
            [StringValue("Nao foram feitas todas as analises")]
            FaltamAnaliseParaCompletar = 1,
            [StringValue("Viabilidade não integrada com regin")]
            ViabilidadeNaoIntegradaComREGIN = 2,
            //[StringValue("CpfCnpj inválido.")]
            //CpfCnpjInvalido = 2,
            //[StringValue("CpfCnpj nulo.")]
            //CpfCnpjnulo = 3,
            //[StringValue("O Pedido de viabilidade com este código já foi finalizado")]
            //PedidoViabilidadeFinalizado = 4
        }

    }

}
