using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;


namespace PracaDoEmpreendedor.Pages.Visa
{
    public class ImpressoesVisa
    {
        public static MemoryStream MergePdfs(List<MemoryStream> pdfStreams, EnumTipoMerge tipoMerge)
        {
            //Create output stream
            MemoryStream OutStream = new MemoryStream();
            Document Document = null;
            try
            {
                if (tipoMerge == EnumTipoMerge.zip)
                {
                    using (ZipFile zip = new ZipFile())
                    {

                        for (int i = 0; i < pdfStreams.Count; i++)
                        {
                            if (pdfStreams[i] != null)
                                pdfStreams[i].Position = 0;

                            zip.AddEntry("Documento_" + i + ".pdf", pdfStreams[i].ToArray());
                        }

                        zip.Save(OutStream);
                    }
                }
                else if (tipoMerge == EnumTipoMerge.pdf)
                {
                    foreach (var item in pdfStreams)
                    {
                        if (item != null)
                            item.Position = 0;
                    }
                    //Create Main reader
                    PdfReader Reader = new PdfReader(pdfStreams.ElementAtOrDefault(0));
                    //Create Main Doc
                    Document = new Document(Reader.GetPageSizeWithRotation(1));
                    //Create main writer
                    PdfCopy Writer = new PdfCopy(Document, OutStream);
                    //Open document for writing
                    Document.Open();
                    //Add pages
                    AddPages(Reader.NumberOfPages, Reader, ref Writer);

                    //For each additional pdf after first combine them into main document
                    foreach (MemoryStream PdfStream in pdfStreams.Skip(1))
                    {
                        try
                        {
                            PdfReader Reader2 = new PdfReader(PdfStream);
                            // Add content
                            AddPages(Reader2.NumberOfPages, Reader2, ref Writer);
                        }
                        catch (Exception ex)
                        {
                            continue;
                        }
                    }
                }
            }
            finally
            {
                if (tipoMerge == EnumTipoMerge.pdf)
                {
                    // Step 5: Close the document
                    if (Document != null)
                        Document.Close();

                    foreach (var Strm in pdfStreams)
                    {
                        try { if (null != Strm) Strm.Dispose(); }
                        catch { }
                    }
                }
            }

            return OutStream;
        }


        private static void AddPages(int Pages, PdfReader reader, ref PdfCopy writer)
        {
            PdfImportedPage Page = null;

            for (int X = 1; X < Pages + 1; X++)
            {
                Page = writer.GetImportedPage(reader, X);
                writer.AddPage(Page);
            }

            //if (reader.AcroForm != null)
            // writer.copyCopyAcroForm(reader);
        }
    }

    public enum EnumTipoMerge
    {
        zip = 0,
        pdf = 1
    }
}