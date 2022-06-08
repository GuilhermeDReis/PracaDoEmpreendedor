using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Security;

namespace FEESC.Model
{
    public static class Hash
    {
        public static string gerarSaltNumber()
        {
            string expressao = "";

            int dia = DateTime.Now.Day;
            int mes = DateTime.Now.Month;
            int ano = DateTime.Now.Year;
            int segundo = DateTime.Now.Second;
            int milesegundo = DateTime.Now.Millisecond;

            Int32 valorMinimo = dia * 15;
            Int32 valorMaximo = (dia * 30) + (segundo * 60) + (milesegundo * 60);

            Random rnd = new Random();
            Int32 numero = rnd.Next(valorMinimo, valorMaximo);

            string[] caracteres = {
               "$",  "S/",  "T%1",  "AA*~",  ":)¬Ws", ")",  "¬W",  "$U(y",  "gaº~w",  ":)",  
               "0",  "p!",  "2@V",  "((BB",  ":D:)d", "7",  "e§",  "AT%1",  "%W*~a",  ":(", 
               "B",  "|D",  "%Dç",  "V;Hª",  ":(:Da", "*",  "#l",  "¢ls£",  "AA:uw",  ":D", 
               
               "1",  "^A",  "2)E",  "A$h¬",  "¬¬:(q", "5",  "@x",  "TA*A",  "B¨8*~",  "=D", 
               "}",  "[G",  "*3k",  "¬¬Dr",  ":/¬¬t", "(",  "v!",  ":u1s",  "#X*~e",  "¬¬", 
               "a",  "b@",  "A]7",  "32ab",  "=D:/y", "2",  ")k",  "T:)D",  "+z*~w",  ":D",                
              };

            int randomico = rnd.Next(1, 5);
            int max = caracteres.Length - randomico;
            for (int i = randomico; i < max; i++)
            {
                expressao = expressao + caracteres[i].ToString();
            }

            return Convert.ToString(numero) + expressao;
        }

        public static string gerarHash(string chave)
        {
            return FormsAuthentication.HashPasswordForStoringInConfigFile(chave, "sha1");
        }
    }
}
