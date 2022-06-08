using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model
{
    /// <summary>
    /// Camparador de objetos
    /// </summary>
    /// <typeparam name="T1">É o tipo de objeto que será retornado exemplo (PessoaPf, pessoaPj)</typeparam>
    /// <typeparam name="T2">É o tipo do objeto que vai ser comparado exempo (nome=nome, string=string)</typeparam>
    public class ComparaObjeto<T>// where T : System.IComparable<T>, System.IConvertible
    {
        public static T ObjetoRetorno { get; set; }
        public static bool Alterado { get; set; }

        public ComparaObjeto(T obj1)
        {
            DefineObjRetorno(obj1, false);
        }

        public void DefineObjRetorno(T obj, bool alterado)
        {
            ObjetoRetorno = obj;
        }

        public bool Compara<T>(T obj1, T obj2) where T : System.IComparable<T>, System.IConvertible
        {
            var r = false;
            //ObjetoRetorno = (T1)Convert.ChangeType(obj1, typeof(T1));

            //Alterado = false;

            if (!Convert.ToBoolean(obj1.CompareTo(obj2)))
            {
                //DefineObjRetorno(obj2,true);
                //ObjetoRetorno = (T1)Convert.ChangeType(obj2, typeof(T1));

                //Alterado = true;
            }

            return r;
        }
    }
}
