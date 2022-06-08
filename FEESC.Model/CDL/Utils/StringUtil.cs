using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Utils
{
    public static class StringUtil
    {
         public static string RetiraEspacosSobrando(this string texto)
        {
            string novastring = "";
            var numeroComPonto = string.Empty;
            var numeroSemPonto = string.Empty;
            var passouDaVirgula = false;

            foreach (char ch in texto)
            {
                if (!Char.IsWhiteSpace(ch))
                {
                    novastring += ch.ToString();
                }
                else
                {
                    if (!novastring.EndsWith("-"))
                    {
                        novastring += "-";
                    }
                }

                if (ch == 44)
                {
                    passouDaVirgula = true;
                }

                if (passouDaVirgula)
                {
                    numeroComPonto += ch.ToString();
                }

            }
            novastring = novastring.Replace("-,", ",").Replace("-", " ");
            return novastring.Trim();
        }

        public static string RetiraPontoNumeracaoDepoisDaVirgula(this string texto)
        {
            string novastring = "";
            var numeroComPonto = string.Empty;
            var numeroSemPonto = string.Empty;
            var passouDaVirgula = false;

            foreach (char ch in texto)
            {
                if (ch == 44)
                {
                    passouDaVirgula = true;
                }

                if (passouDaVirgula)
                {
                    numeroComPonto += ch.ToString();
                }

            }
            novastring = numeroComPonto.Replace(".", "");
            novastring = texto.Replace(numeroComPonto, novastring);
            return novastring.Trim();
        }

        public static string NumeroPorExtensoNastring(this string texto)
        {
            var numeroSubstituido = string.Empty;
            var textoSubstituido = string.Empty;
            IList<StringToNumer> objetoJson = new List<StringToNumer>();

            var palavras = texto.Split(' ');
            var primeira = palavras[0];

            objetoJson = ArquivosJson.RetornarObjetoDeJson<StringToNumer>(EJsons.ConverteStringEmNumero.GetStringValue());

            numeroSubstituido = objetoJson.Where(x => x.number == primeira).Select(y => y.str).FirstOrDefault();

            textoSubstituido = numeroSubstituido == null? textoSubstituido: texto.Replace(primeira, numeroSubstituido);

            var retorno = numeroSubstituido == null ? texto : textoSubstituido;

            return retorno;

        }

        public static string TransformaExtensoemNumeroNastring(this string texto)
        {
            var numeroSubstituido = string.Empty;
            var textoSubstituido = string.Empty;
            IList<StringToNumer> objetoJson = new List<StringToNumer>();

            var palavras = texto.Split(' ');
            var primeira = palavras[0];

            objetoJson = ArquivosJson.RetornarObjetoDeJson<StringToNumer>(EJsons.ConverteStringEmNumero.GetStringValue());

            numeroSubstituido = objetoJson.Where(x => x.str == primeira).Select(y => y.number).FirstOrDefault();

            var i = 0;
            foreach (var item in palavras)
            {
                if (i == 0)
                {
                    textoSubstituido += string.Format("{0} ", numeroSubstituido);
                }
                else
                {
                    textoSubstituido += string.Format("{0} ", palavras[i]);
                }

                i++;
            }

            var retorno = numeroSubstituido == null ? texto : textoSubstituido;

            return retorno;

        }

        public static string TituloPessoaNoLogradouro(this string texto, bool porExtenso)
        {
            string novastring = "";
            var palavraPorExtensoOuAbrev = string.Empty;
            var textoSemParteParaSubstituir = string.Empty;
            var textoSubstituido = string.Empty;
            IList<AbreviacaoPorExtenso> objetoJson = new List<AbreviacaoPorExtenso>();

            textoSemParteParaSubstituir = texto;
            foreach (char ch in texto)
            {
                if (!Char.IsWhiteSpace(ch))
                {
                    novastring += ch.ToString();
                    textoSemParteParaSubstituir = textoSemParteParaSubstituir.Remove(0, 1);
                }
                else
                {
                    objetoJson = ArquivosJson.RetornarObjetoDeJson<AbreviacaoPorExtenso>(EJsons.ConverteAbreviadoPorExtenso.GetStringValue());
                    palavraPorExtensoOuAbrev = porExtenso ?
                        objetoJson.Where(x => x.abrev == novastring).Select(y => y.extenso).FirstOrDefault() :
                        objetoJson.Where(x => x.extenso == novastring).Select(y => y.abrev).FirstOrDefault();

                    textoSubstituido = string.Format("{0} {1}", palavraPorExtensoOuAbrev, textoSemParteParaSubstituir);

                    var retorno = palavraPorExtensoOuAbrev == null ? texto : textoSubstituido;

                    return retorno;
                }
            }

            return texto;
        }

        public static IList<string> SeparaPorPalavras(this string texto)
        {
            var palavras = texto.Split(' ');
            var retorno = new List<string>();

            foreach (var p in palavras)
            {
                if (p.Length > 2)
                    retorno.Add(p);
            }

            return retorno;
        }

        public static string RemoverAcentuacao(this string text)
        {
            return new string(text
                .Normalize(NormalizationForm.FormD)
                .Where(ch => char.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                .ToArray());
        }


        public static string DeixaSomenteLetrasParaComparar(this string texto)
        {
            var novastring = texto.Replace(" ", "").Replace(",", "").Replace("/", "").Replace("-", "").Replace("(", "").Replace(")", "").RemoverAcentuacao().ToLower();
            return novastring.Trim();
        }

    }

    public class StringToNumer
    {
        public string str { get; set; }
        public string number { get; set; }
    }

    public class AbreviacaoPorExtenso
    {
        public string abrev { get; set; }
        public string extenso { get; set; }
    }

    public enum EJsons
    {
        [StringValue("StringToNumber.json")]
        ConverteStringEmNumero = 1,
        [StringValue("AbreviadoPorextenso.json")]
        ConverteAbreviadoPorExtenso = 2,
        [StringValue("NumberToString.json")]
        ConverteNumeroEmString = 3,
        [StringValue("ehteste.json")]
        EhTeste = 4,
        [StringValue("\\fake\\{0}.json")]
        ViabilidadeCommand = 5
    }
}
