using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.CDL.Regin.Retorno;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.Commands.Input.IntegracaoRegin
{
    public class ViabilidaedeFAKECommand : ICommand
    {
       //PedidoViabilidade
        public int IdProtocoloRegin { get; set; }
        public string CodigoCriacaoConsulta { get; set; }
        public string UrlCriacaoConsulta { get; set; }
        public DateTime DataCriacaoConsulta { get; set; }
        public int IdConsulta { get; set; }
        public int TipoEmpresa { get; set; }
        public int TipoPessoa { get; set; }
        public string CpfCnpj { get; set; }
        public string CpfCnpjSolicitante { get; set; }
        public string NomeEmpresa { get; set; }
        public string Email { get; set; }
        public bool EhSn { get; set; }
        public int EnquadramentoFiscal { get; set; }
        public int NaturezaJuridica { get; set; }
        public int TipoEstabelecimento { get; set; }
        public decimal AreaUtilizada { get; set; }
        public string ObjetoSocial { get; set; }

        //endereco
        public int TipoLogradouro { get; set; }
        public string Logradouro { get; set; }
        public int Numero { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string Cep { get; set; }
        public string ZONA { get; set; }

        //cnae
        public IList<Cnae> Cnaes { get; set; }

        public ViabilidaedeFAKECommand()
        {
        }

        public bool Valido()
        {
            throw new NotImplementedException();
        }
    }

    public class Cnae
    {
        public string Codigo { get; set; }
        public string Descricao { get; set; }
        public string atvPrimaria { get; set; }
    }
}
