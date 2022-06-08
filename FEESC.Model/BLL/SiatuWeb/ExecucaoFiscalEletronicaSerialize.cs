namespace FEESC.Model.BLL.SiatuWeb
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using System.IO;
    using System.Xml;

    public class ExecucaoFiscalEletronicaSerialize
    {

        public static string SerializeObject(object objeto) {

            StringWriter sw = new StringWriter();
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");
            XmlSerializer xmlTrace = new XmlSerializer(objeto.GetType());

            try {
                xmlTrace.Serialize(sw, objeto, ns);
            } catch (Exception ex) {
                xmlTrace.Serialize(sw, ex);
            } finally {
                sw.Close();
            }

            string str = sw.ToString();
            str = str.Replace("utf-16", "ISO-8859-1");

/*            XmlDocument xmldoc = new XmlDocument();
            xmldoc.LoadXml(str);
            xmldoc.Save("C:\\temp\\teste.xml"); */

            return str;            
        }

        public static Object DeserializeObject(string arquivoXML, Type type)
        {
            XmlSerializer xmlTrace = new XmlSerializer(type);
            MemoryStream memoryStream = new MemoryStream(System.Text.Encoding.Default.GetBytes(arquivoXML));
            XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, System.Text.Encoding.Default);
            return xmlTrace.Deserialize(memoryStream);
        }
    }

}
