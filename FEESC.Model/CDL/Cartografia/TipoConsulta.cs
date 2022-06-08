using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.Cartografia
{
    /***
     * Define qual o tipo de consulta está sendo executada
    * */
    public enum TipoConsulta
    {
        Construir = 1,
        Desmembrar = 2,
        Remembrar = 3,
        Estabelecer = 4,
        Lotear = 5
    };
}