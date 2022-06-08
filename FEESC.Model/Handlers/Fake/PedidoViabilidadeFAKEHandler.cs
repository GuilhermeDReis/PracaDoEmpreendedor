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
using FEESC.Model.BLL.Regin.Retorno;
using FEESC.Model.CDL.Regin.Retorno;
using FEESC.Model.Commands.Output.Fake;




namespace FEESC.Model.Handlers
{
    public class PedidoViabilidadeFAKEHandler : ICommandHandler<ViabilidaedeFAKECommand>
    {
        public FakeObjetoPedidoViabilidade FakePedido { get; set; }

        public PedidoViabilidadeReginCDL PedidoViabilidade { get; set; }
        public PedidoViabilidadeCnaeCDL PedidoViabilidadeCnae { get; set; }
        public PedidoViabilidadeEnderecoCDL PedidoViabilidadeEndereco { get; set; }
        public ProtocoloReginCDL Protocolo { get; set; }

        public PedidoViabilidadeFAKEHandler()
        {

        }

        public ICommandResult Handle(ViabilidaedeFAKECommand Command)
        {
            //ViabilidaedeFAKECommand c = new ViabilidaedeFAKECommand();
            //Aqui posso criar somente um objeto fake ou varios a partir de uma lista de comands

            var obj = ArquivosJson.RetornarObjetoDeJson<ViabilidaedeFAKECommand>( string.Format( EJsons.ViabilidadeCommand.GetStringValue(),Command.CodigoCriacaoConsulta));


            ////requerente/solicitante
            //c.CpfCnpj = "04976669955";
            //c.CpfCnpjSolicitante = "04976669955";
            //c.CodigoCriacaoConsulta = "teste01";
            ////endereco
            //c.TipoLogradouro = 3;
            //c.Logradouro = "Agua Verde";
            //c.Numero = 250;
            //c.Bairro = "Agua verde";
            //c.Cep = "89042150";
            ////cnaes
            //c.Cnaes = new List<Cnae> { 
            //    new Cnae { Codigo = "4759899", Descricao = "COM¿RCIO VAREJISTA DE OUTROS ARTIGOS DE USO DOM¿STICO N¿O ESPECIFICADOS ANTERIORMENTE", atvPrimaria = "1" },
            //    new Cnae { Codigo = "4763601", Descricao = "COM¿RCIO VAREJISTA DE BRINQUEDOS E ARTIGOS RECREATIVOS", atvPrimaria = "0" },
            //};

            //c.NaturezaJuridica = 2135;
            //c.TipoEstabelecimento = 1;


            //var jsion = ArquivosJson.ConverterObjectParaJSon<ViabilidaedeFAKECommand>(@"C:\Users\ArcGISSOM\Desktop\jsonteste\", c);


            FakePedido = new FakeObjetoPedidoViabilidade(obj[0]);
            return new PedidoViabilidadeFAKECommandResult<FakeObjetoPedidoViabilidade>(true, "Fake Criado com sucesso", FakePedido);
        }

        //private RetornoUsuario Validar(PedidoViabilidadeReginCDL pedidoViabilidade)
        //{
        //    var retornoUsuario = new RetornoUsuario();
        //    ValidarAnalises(retornoUsuario, pedidoViabilidade);
        //    return retornoUsuario;
        //}

        //private RetornoUsuario ValidarAnalises(RetornoUsuario retorno, PedidoViabilidadeReginCDL pedido)
        //{
        //    //pega a resposta para achar as analises
        //    var resposta = _repositorio.RetornarPorCodigo(pedido.CodigoCriacaoConsulta);
        //    //pegar lista de analises 
        //    var analises = _analises.RetornarAnalises(resposta.Id);
        //    // percorrer lista e  verificar se todas as analises foram feitas .

        //    foreach (var item in analises)
        //    {
        //        if (item.Status == EnumStatusAnalise.Pendente)
        //            retorno.AdicionaNotificacoes(new Notification(string.Format(EMensagemValidacao.FaltamAnaliseParaCompletar.GetStringValue(), "Finalização Processo")));
        //    }

        //    return retorno;
        //}

        public enum EMensagemValidacao
        {
            [StringValue("Nao foram feitas todas as analises")]
            FaltamAnaliseParaCompletar = 1,
            //[StringValue("CpfCnpj inválido.")]
            //CpfCnpjInvalido = 2,
            //[StringValue("CpfCnpj nulo.")]
            //CpfCnpjnulo = 3,
            //[StringValue("O Pedido de viabilidade com este código já foi finalizado")]
            //PedidoViabilidadeFinalizado = 4
        }
    
    }

}
