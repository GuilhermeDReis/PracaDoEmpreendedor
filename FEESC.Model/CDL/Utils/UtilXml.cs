using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Utils
{
    public class UtilXml
    {
        public static void CriaXMLDoObjeto<T>(string diretorio, T obj)
        {
            var nomeArquivo = string.Format("{0}{1}.xml", diretorio, obj.GetType().Name);

            System.Xml.Serialization.XmlSerializer xSer = CreateOverrider(obj);

            TextWriter writer = new StreamWriter(nomeArquivo);

            xSer.Serialize(writer, obj);
            writer.Close();
        }

        public static T RetornaObjetoDoXML<T>(string diretorio)
        {
            System.Xml.Serialization.XmlSerializer reader =
               new System.Xml.Serialization.XmlSerializer(typeof(T));

            System.IO.StreamReader file = new System.IO.StreamReader(
            string.Format(@"{0}\{1}.xml", diretorio, typeof(T).Name));

            T obj = (T)reader.Deserialize(file);
            file.Close();

            return (T)Convert.ChangeType(obj, typeof(T));
        }

        public static System.Xml.Serialization.XmlSerializer CreateOverrider<T>(T obj)
        {
            System.Xml.Serialization.XmlAttributeOverrides xOver = new System.Xml.Serialization.XmlAttributeOverrides();
            System.Xml.Serialization.XmlAttributes attrs = new System.Xml.Serialization.XmlAttributes();

            //cria ignore para cada propriedade nao desejada no xml (ou as que dão erro :) )
            //            attrs = new System.Xml.Serialization.XmlAttributes();
            //            attrs.XmlIgnore = true;
            //            xOver.Add(typeof(T), "Pessoa", attrs);
            //
            //            attrs = new System.Xml.Serialization.XmlAttributes();
            //            attrs.XmlIgnore = true;
            //            xOver.Add(typeof(T), "ImovelUnidade", attrs);
            //
            //            attrs = new System.Xml.Serialization.XmlAttributes();
            //            attrs.XmlIgnore = true;
            //            xOver.Add(typeof(T), "Atos", attrs);
            //
            //            attrs = new System.Xml.Serialization.XmlAttributes();
            //            attrs.XmlIgnore = true;
            //            xOver.Add(typeof(T), "AlvaraSanitario", attrs);
            //
            //            attrs = new System.Xml.Serialization.XmlAttributes();
            //            attrs.XmlIgnore = true;
            //            xOver.Add(typeof(T), "LicencaTransporte", attrs);

            System.Xml.Serialization.XmlSerializer xSer = new System.Xml.Serialization.XmlSerializer(typeof(T), xOver);
            return xSer;
        }
    }
}
