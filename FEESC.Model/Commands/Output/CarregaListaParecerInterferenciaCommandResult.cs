using FEESC.Model.CDL.Cartografia.Geologia;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Commands.Output
{
    public class CarregaListaParecerInterferenciaCommandResult<T> : ICommandResult
    {
        public bool Sucesso { get; set; }
        public string MensagemErro { get; set; }
        public string MensagemAviso { get; set; }
        public object Objeto { get; set; }

        public IList<object> ListaObjetos { get; set; }

        public CarregaListaParecerInterferenciaCommandResult(bool sucesso, string mensagemErro, string mensagemAviso, object objeto)
        {
            Sucesso = sucesso;
            MensagemErro = mensagemErro;
            MensagemAviso = mensagemAviso;
            Objeto = objeto;
        }

        public IList<T> RetornaListaObjeto<T>()
        {
            var lista = new List<T>();

            foreach (var item in Objeto as List<T>)
            {

                lista.Add(item);
            }

            return lista;
        }
    }
}
