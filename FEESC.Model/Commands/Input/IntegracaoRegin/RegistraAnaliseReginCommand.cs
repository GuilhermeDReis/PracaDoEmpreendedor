using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.CDL.Regin.Retorno;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.Commands.Input.IntegracaoRegin
{
    public class RegistraAnaliseReginCommand : ICommand
    {
        public string CodigoCriacaoConsulta { get; set; }
        public string NumeroProtocoloLegalizacao { get; set; }
        public int CodigoArea { get; set; }
        public EnumStatusAnalise StatusAnalise { get; set; }
        public string Justificativa { get; set; }
        public TipoAnalise TipoAnalise{ get; set; }

        public RegistraAnaliseReginCommand(string numeroProtocolo)
        {
            NumeroProtocoloLegalizacao = numeroProtocolo;
            //CodigoArea = codigoArea;
            //StatusAnalise = status;
            //Justificativa = justificativa;
        }

        public bool Valido()
        {
            throw new NotImplementedException();
        }
    }
}
