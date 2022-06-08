using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Geologia;
using FEESC.Model.CDL.Cartografia.Geologia;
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
using FEESC.Model.Handlers.Fake;
using FEESC.Model.Commands.Output.Fake;



namespace FEESC.Model.Handlers
{
    public class RetornoPedidoViabilidadeReginHandler : ICommandHandler<CadastroInfoReginCommand>
    {
        //Criar varios repositorios que serao alimentados  ex: sefaz, seplan, geologia
        public PedidoViabilidadeReginBLL _repositorio;
        //private CaParecerInterferenciaBLL _repositorio;
        //private CaParecerInterferenciaBLL _repositorio;
        //private CaParecerInterferenciaBLL _repositorio;

        public RetornoPedidoViabilidadeReginHandler()
        {
            _repositorio = Singleton<PedidoViabilidadeReginBLL>.Instance;
        }

        public ICommandResult Handle(CadastroInfoReginCommand command)
        {
            //var obj = ArquivosJson.RetornarObjetoDeJson<VerificaTesteJson>(EJsons.EhTeste.GetStringValue());

            //if (obj[0].EHTESTE == 1)
            //{
            //    PedidoViabilidadeFAKEHandler fake = new PedidoViabilidadeFAKEHandler();
            //    var c = new ViabilidaedeFAKECommand();
            //    c.CodigoCriacaoConsulta = command.CodigoPedidoViabilidade;

            //    var pedidoFake = fake.Handle(c);

            //    var res = (FakeObjetoPedidoViabilidade)pedidoFake.Objeto;

            //    var retornoUsuario = Validar(res.Pedido);

            //    return new CadastroInfoReginCommandResult(retornoUsuario.Valido, retornoUsuario.MensagemUsuarioToString(retornoUsuario.Notifications),"", res.Pedido);

            //}

            if (command != null)
            {
                //montar os objetos com o command
                var pedidoViabilidade = _repositorio.RetornaPorCodigo(command.CodigoPedidoViabilidade);

                var retornoUsuario = Validar(pedidoViabilidade);

                return new CadastroInfoReginCommandResult(retornoUsuario.Valido, retornoUsuario.MensagemUsuarioToString(retornoUsuario.Notifications), string.Empty, pedidoViabilidade);
            }

            return new CadastroInfoReginCommandResult(false, "Consulta nao passou pelo regin", string.Empty, null);

        }

        private RetornoUsuario Validar(PedidoViabilidadeReginCDL pedidoViabilidade)
        {
            var retornoUsuario = new RetornoUsuario();

            ValidarPedidoDeViabilidade(retornoUsuario, pedidoViabilidade);
            //requerente
            ValidarPessoa(retornoUsuario, pedidoViabilidade.CpfCnpj, "Requerente");
            //solicitante
            ValidarPessoa(retornoUsuario, pedidoViabilidade.CpfCnpjSolicitante, "Solicitante(contador)");

            //var teste = retorno.Contains(false);

            if (!retornoUsuario.Valido)
            {
                pedidoViabilidade.Erro = retornoUsuario.MensagemUsuarioToString(retornoUsuario.Notifications);

                _repositorio.ForcarUpdate(pedidoViabilidade);
            }

            return retornoUsuario;
        }

        private RetornoUsuario ValidarPedidoDeViabilidade(RetornoUsuario retorno, PedidoViabilidadeReginCDL pedido)
        {
            //DS: [Viabilidade Finalizada] verificação
            if (pedido.DataCriacaoConsulta != null && pedido.IdConsulta != 0)
                retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.PedidoViabilidadeFinalizado.GetStringValue(), "Pedido de Viabilidade")));

            return retorno;
        }

        private RetornoUsuario ValidarPessoa(RetornoUsuario retorno, string cpfCnpj, string qualPessoa)
        {
            if (!string.IsNullOrEmpty(cpfCnpj))
            {
                IList<ViPessoaTodasCDL> pessoas = Singleton<ViPessoaTodasBLL>.Instance.retornaListaPessoaPorCpfCnpjCartografia(cpfCnpj);

                if (pessoas == null)
                {
                    retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.CpfCnpjNaoConstaNosCadastros.GetStringValue(), qualPessoa)));
                }
            }
            else
            {
                retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.CpfCnpjnulo.GetStringValue(), qualPessoa), "CpfCnpj"));
            }

            return retorno;
        }

        public enum EMensagemValidacao
        {
            [StringValue("<b>{0}</b> - Este CpfCnpj nao tem cadastro na prefeitura de Blumenau.")]
            CpfCnpjNaoConstaNosCadastros = 1,
            [StringValue("<b>{0}</b> - CpfCnpj inválido.")]
            CpfCnpjInvalido = 2,
            [StringValue("<b>{0}</b> - CpfCnpj não preenchido.")]
            CpfCnpjnulo = 3,
            [StringValue("<b>{0}</b> - O Pedido de viabilidade com este código já foi finalizado.")]
            PedidoViabilidadeFinalizado = 4
        }

    }

}
