using FEESC.Model.CDL.Regin;
using FEESC.Model.Commands.Input.IntegracaoRegin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEESC.Model.CDL.Regin;

namespace FEESC.Model.Commands.Output.Fake
{
    public class FakeObjetoPedidoViabilidade
    {
        public PedidoViabilidadeReginCDL Pedido { get; set; }
        private PedidoViabilidadeCnaeCDL PedidoViabilidadeCnae { get; set; }
        public IList<PedidoViabilidadeCnaeCDL> ListaPedidoViabilidadeCnae { get; set; }
        public PedidoViabilidadeEnderecoCDL PedidoViabilidadeEndereco { get; set; }
        public ProtocoloReginCDL Protocolo { get; set; }

        public FakeObjetoPedidoViabilidade(ViabilidaedeFAKECommand command)
        {
            //pedido Viabilidade
            Pedido = new PedidoViabilidadeReginCDL();
            Pedido.IdProtocoloRegin = command.IdProtocoloRegin;
            Pedido.CodigoCriacaoConsulta = command.CodigoCriacaoConsulta;
            Pedido.UrlCriacaoConsulta = command.UrlCriacaoConsulta;
            Pedido.DataCriacaoConsulta = command.DataCriacaoConsulta;
            Pedido.IdConsulta = command.IdConsulta;
            Pedido.TipoEmpresa = (EnumTipoEmpresa)command.TipoEmpresa;
            Pedido.TipoPessoa = (EnumTipoPessoa)command.TipoPessoa;
            Pedido.CpfCnpj = command.CpfCnpj;
            Pedido.CpfCnpjSolicitante = command.CpfCnpjSolicitante;
            Pedido.NomeEmpresa = command.NomeEmpresa;
            Pedido.Email = command.Email;
            Pedido.EhSn = command.EhSn;
            Pedido.EnquadramentoFiscal = (EnumEnquadramentoFiscal)command.EnquadramentoFiscal;
            Pedido.NaturezaJuridica = (EnumNaturezaJuridica)command.NaturezaJuridica;
            Pedido.TipoEstabelecimento = (EnumTipoEstabelecimento)command.TipoEstabelecimento;
            Pedido.AreaUtilizada = command.AreaUtilizada;
            Pedido.ObjetoSocial = command.ObjetoSocial;


            //pedido Viabilidade Endereço
            PedidoViabilidadeEndereco = new PedidoViabilidadeEnderecoCDL();
            PedidoViabilidadeEndereco.PedidoViabilidade = Pedido;
            PedidoViabilidadeEndereco.TipoLogradouro = (EnumTipoLogradouro)command.TipoLogradouro;
            PedidoViabilidadeEndereco.Logradouro = command.Logradouro;
            PedidoViabilidadeEndereco.Numero = command.Numero;
            PedidoViabilidadeEndereco.Complemento = command.Complemento;
            PedidoViabilidadeEndereco.Bairro = command.Bairro;
            PedidoViabilidadeEndereco.Cep = command.Cep;

            //cnaes
            ListaPedidoViabilidadeCnae = new List<PedidoViabilidadeCnaeCDL>();
            foreach (var item in command.Cnaes)
            {
                PedidoViabilidadeCnae = new PedidoViabilidadeCnaeCDL();
                PedidoViabilidadeCnae.PedidoViabilidade = Pedido;
                PedidoViabilidadeCnae.Codigo = item.Codigo;
                PedidoViabilidadeCnae.Descricao = item.Descricao;
                PedidoViabilidadeCnae.AtividadePrimaria = item.atvPrimaria;

                ListaPedidoViabilidadeCnae.Add(PedidoViabilidadeCnae);
            }

        }
    }
}
