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



namespace FEESC.Model.Handlers
{
    public class RetornoPedidoViabilidadeCNAEHandler : ICommandHandler<CadastroInfoReginCommand>
    {
        //Criar varios repositorios que serao alimentados  ex: sefaz, seplan, geologia
        public PedidoViabilidadeCnaeBLL _repositorio;
        //private CaParecerInterferenciaBLL _repositorio;
        //private CaParecerInterferenciaBLL _repositorio;
        //private CaParecerInterferenciaBLL _repositorio;

        public RetornoPedidoViabilidadeCNAEHandler()
        {
            _repositorio = Singleton<PedidoViabilidadeCnaeBLL>.Instance;
        }

        public ICommandResult Handle(CadastroInfoReginCommand command)
        {
            if (command != null)
            {
                //montar os objetos com o command
                var pedidoViabilidadeCNAE = _repositorio.RetornaPorPedidoViabilidadeCodigo(command.CodigoPedidoViabilidade);

                var retornoUsuario = Validar(pedidoViabilidadeCNAE);

                return new CadastroInfoReginCommandResult(retornoUsuario.Valido, retornoUsuario.MensagemUsuarioToString(retornoUsuario.Notifications),string.Empty, null);
            }

            return new CadastroInfoReginCommandResult(false, "Consulta nao passou pelo regin",string.Empty, null);

        }

        private RetornoUsuario Validar(IList<PedidoViabilidadeCnaeCDL> pedidoCnaes)
        {
            var retornoUsuario = new RetornoUsuario();

            ValidarListaCnae(retornoUsuario,pedidoCnaes);
          
            return retornoUsuario;
        }

        private RetornoUsuario ValidarListaCnae(RetornoUsuario retorno, IList<PedidoViabilidadeCnaeCDL> Cnaes)
        {
            if (Cnaes == null)
                retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.NenhumCnaePreenchido.GetStringValue(), "CNAEs")));

            return retorno;
        }

       
      
        public enum EMensagemValidacao
        {
            [StringValue("<b>{0}</b> - Nenhum CNAE preenchido.")]
            NenhumCnaePreenchido = 1,


            //[StringValue("<b>{0}</b> - CpfCnpj inválido.")]
            //CpfCnpjInvalido = 2,
            //[StringValue("<b>{0}</b> - CpfCnpj não preenchido.")]
            //CpfCnpjnulo = 3,
            //[StringValue("<b>{0}</b> - O Pedido de viabilidade com este código já foi finalizado.")]
            //PedidoViabilidadeFinalizado = 4
        }

    }

}
