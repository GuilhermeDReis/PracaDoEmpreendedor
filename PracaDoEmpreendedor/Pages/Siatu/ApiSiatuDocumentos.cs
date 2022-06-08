using FEESC.Model.CDL.Siatu;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

namespace PracaDoEmpreendedor.Pages.Siatu
{
    public class ApiSiatuDocumentos
    {
        private string linkRequest
        {
            get
            {
                if (System.Configuration.ConfigurationManager.ConnectionStrings["Aquarium"].ConnectionString.Contains("ORABLU"))
                    return "http://apliweb:8090/wssiatudocumentos/api/BoletoMaxicred";
                else
                    return "http://apliweb:8090/wssiatudocumentosteste/api/BoletoMaxicred";
                ////Link local
                //return "http://localhost:62623/api/BoletoMaxicred";
            }
        }

        private static ApiSiatuDocumentos _instance { get; set; }

        public static ApiSiatuDocumentos Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new ApiSiatuDocumentos();
                return _instance;
            }
        }

        public byte[] RetornaGuiaPadrao(ParametrosGuiaPadraoMaxicredito parametros)
        {
            string json = JsonConvert.SerializeObject(parametros);
            byte[] byteJson = System.Text.Encoding.UTF8.GetBytes(json);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(linkRequest + "/GerarGuiaPadrao");
            request.Timeout = 99999999;
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = byteJson.Length;

            Stream dataStream = request.GetRequestStream();
            dataStream.Write(byteJson, 0, byteJson.Length);
            dataStream.Flush();
            dataStream.Close();
            byte[] bytes;

            try
            {
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                using (Stream stream = response.GetResponseStream())
                {
                    byte[] byteArray = new byte[70 * 1024];
                    using (MemoryStream mStream = new MemoryStream())
                    {
                        int bit;
                        while ((bit = stream.Read(byteArray, 0, byteArray.Length)) > 0)
                        {
                            mStream.Write(byteArray, 0, bit);
                        }
                        bytes = mStream.ToArray();

                    }

                }

                string base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
                base64Decoded = base64Decoded.Replace("\"", "");
                return Convert.FromBase64String(base64Decoded);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public byte[] RetornaImagemBoleto(ParametrosGuiaPadraoMaxicredito parametros)
        {
            JsonSerializerSettings config = new JsonSerializerSettings() { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore };

            string json = JsonConvert.SerializeObject(parametros, Formatting.None, config);


            byte[] byteJson = System.Text.Encoding.UTF8.GetBytes(json);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(linkRequest + "/RetornaImagemBoleto");
            request.Timeout = 99999999;
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = byteJson.Length;

            Stream dataStream = request.GetRequestStream();
            dataStream.Write(byteJson, 0, byteJson.Length);
            dataStream.Flush();
            dataStream.Close();
            byte[] bytes;

            try
            {
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                using (Stream stream = response.GetResponseStream())
                {
                    byte[] byteArray = new byte[70 * 1024];
                    using (MemoryStream mStream = new MemoryStream())
                    {
                        int bit;
                        while ((bit = stream.Read(byteArray, 0, byteArray.Length)) > 0)
                        {
                            mStream.Write(byteArray, 0, bit);
                        }
                        bytes = mStream.ToArray();

                    }

                }
                string base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
                base64Decoded = base64Decoded.Replace("\"", "");
                byte[] bitesImagem = Convert.FromBase64String(base64Decoded);

                //System.IO.FileStream fs = new System.IO.FileStream();
                //BinaryReader sr = new BinaryReader(bytes);
                //byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));
                //this.Imagem = logo;

                return bitesImagem;
                //return JsonConvert.DeserializeObject<XtraReport>(subReport);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public byte[] RetornaPdfBoleto(ParametrosGuiaPadraoMaxicredito parametros)
        {
            JsonSerializerSettings config = new JsonSerializerSettings() { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore };

            string json = JsonConvert.SerializeObject(parametros, Formatting.None, config);


            byte[] byteJson = System.Text.Encoding.UTF8.GetBytes(json);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(linkRequest + "/RetornaPdfBoleto");
            request.Timeout = 99999999;
            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = byteJson.Length;

            Stream dataStream = request.GetRequestStream();
            dataStream.Write(byteJson, 0, byteJson.Length);
            dataStream.Flush();
            dataStream.Close();
            byte[] bytes;

            try
            {
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                using (Stream stream = response.GetResponseStream())
                {
                    byte[] byteArray = new byte[70 * 1024];
                    using (MemoryStream mStream = new MemoryStream())
                    {
                        int bit;
                        while ((bit = stream.Read(byteArray, 0, byteArray.Length)) > 0)
                        {
                            mStream.Write(byteArray, 0, bit);
                        }
                        bytes = mStream.ToArray();

                    }

                }
                string base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
                base64Decoded = base64Decoded.Replace("\"", "");
                return Convert.FromBase64String(base64Decoded);

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        
    }

}