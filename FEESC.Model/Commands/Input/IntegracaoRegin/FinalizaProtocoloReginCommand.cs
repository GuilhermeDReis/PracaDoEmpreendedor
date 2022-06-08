using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.CDL.Regin.Retorno;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.Commands.Input.IntegracaoRegin
{
    public class FinalizaProtocoloReginCommand : ICommand
    {
        //public string CodigoCriacaoConsulta { get; set; }
        public string NumeroProtocoloLegalizacao { get; set; }
       
        public FinalizaProtocoloReginCommand(string numeroProtocoloLegalizacao)
        {
            NumeroProtocoloLegalizacao = numeroProtocoloLegalizacao;
        
        }

        public bool Valido()
        {
            throw new NotImplementedException();
        }
    }
}
