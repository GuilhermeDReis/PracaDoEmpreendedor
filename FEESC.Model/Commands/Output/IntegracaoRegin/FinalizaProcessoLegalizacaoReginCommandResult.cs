using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Commands.Output
{
    public class FinalizaProcessoLegalizacaoReginCommandResult : ICommandResult
    {
        public bool Sucesso { get; set; }
        public string MensagemErro { get; set; }
        public string MensagemAviso { get; set; }
        public object Objeto { get; set; }

        public FinalizaProcessoLegalizacaoReginCommandResult(bool sucesso, string mensagemErro, string mensagemAviso, object objeto)
        {
            Sucesso = sucesso;
            MensagemErro = mensagemErro;
            MensagemAviso = mensagemAviso;
            Objeto = objeto;
        }

        public IList<T> RetornaListaObjeto<T>()
        {
            throw new NotImplementedException();
        }
    }
}
