using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.Commands.Input.EnderecoBaseCartografia
{
    public class PesquisaEnderecoCommand : ICommand
    {
        public List<string> Filtros { get; set; }
        public string CodigoPedidoViabilidade { get; set; }

        public string TipoLogradouro { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string InscricaoCadastral { get; set; }


        public PesquisaEnderecoCommand()
        {
            Filtros = new List<string>();
        }

        public void AdicionaFiltro(string filtro)
        {
            if (!Filtros.Any(x => x == filtro))
                Filtros.Add(filtro);
        }

        public void LimparFiltro()
        {
            Filtros.Clear();
        }

        public bool Valido()
        {
            throw new NotImplementedException();
        }
    }
}
