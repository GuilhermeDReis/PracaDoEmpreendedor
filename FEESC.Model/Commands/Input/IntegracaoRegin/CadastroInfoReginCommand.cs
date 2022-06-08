using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.Commands.Input.IntegracaoRegin
{
    public class CadastroInfoReginCommand : ICommand
    {       
        public string CodigoPedidoViabilidade { get; set; }
        public bool OrigemRegin { get; set; }
       
        public bool Valido()
        {
            throw new NotImplementedException();
        }
    }
}
