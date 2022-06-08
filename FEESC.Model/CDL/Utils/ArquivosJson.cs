using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;


namespace FEESC.Model.Utils
{
    public class ArquivosJson
    {
        public static string ConverterObjectParaJSon<T>(string diretorio, T obj)
        {
            var nomeArquivo = string.Format("{0}{1}.json", diretorio, obj.GetType().Name);

            try
            {
                var ser =
                    new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(T));

                MemoryStream ms = new MemoryStream();

                ser.WriteObject(ms, obj);

                string jsonString = Encoding.UTF8.GetString(ms.ToArray());

                ms.Close();

                Directory.CreateDirectory(diretorio);

                File.Create(nomeArquivo).Dispose();

                System.IO.File.WriteAllText(nomeArquivo, jsonString);

                return jsonString;
            }
            catch (Exception ex)
            {
                throw new Exception("Nao foi possivel converter para Json " + ex.Message);
            }
        }

        public static IList<T> RetornarObjetoDeJson<T>(string nomearquivo, string diretorio = "")
        {
            string path = System.AppDomain.CurrentDomain.BaseDirectory.ToString();
            
            string path2 = path.Remove(path.LastIndexOf("\\"));

            var dir = string.Format("{0}\\jsons\\{1}", string.IsNullOrEmpty(diretorio) ? path2 : diretorio, nomearquivo);

            string text = System.IO.File.ReadAllText(dir);

            var objeto = JsonConvert.DeserializeObject<List<T>>(text);

            return objeto;
        }
    }
}