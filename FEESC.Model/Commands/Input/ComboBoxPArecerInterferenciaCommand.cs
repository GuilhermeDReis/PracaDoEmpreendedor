
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Commands.Input
{
    public class ComboBoxParecerInterferenciaCommand : ICommand
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
       

        public ComboBoxParecerInterferenciaCommand()
        {

        }

        //public ComboBoxParecerInterferenciaCommand(string titulo, string texto, int ativo, int tipo)
        //{
        //    Titulo = titulo;
        //    Texto = texto;
        //    Ativo = ativo;
        //    Tipo = tipo;

        //    Valido();

        //}


        public bool Valido()
        {
            throw new NotImplementedException();
        }
    }
}
