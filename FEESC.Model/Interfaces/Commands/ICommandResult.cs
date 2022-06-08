using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Interfaces.Commands
{
    public interface ICommandResult
    {
        bool Sucesso { get; set; }
        string MensagemErro { get; set; }
        string MensagemAviso { get; set; }
        object Objeto { get; set; }
        //IList<T> ListaObjetos { get; set; }

        IList<T> RetornaListaObjeto<T>();
      
    }
}
