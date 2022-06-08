using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;

namespace FEESC.Model.BLL.Siatu
{
    public class Juros : GenericBLL<GenericCDL>
    {
        private static double TAXA_JUROS = 0.01;

        public double GetJuros(int idTributo, int tipoDocumento, DateTime dataRef, DateTime dataVenc, double valor, bool isContaMelhorias)
        {
            if (dataRef < dataVenc || idTributo == 22)//CID_TRIB_ITBI - ITBI não cobra JUROS
                return 0;

            var sql = @"SELECT eh_divida_ativa FROM siatublu.TRIBUTO WHERE ID_TRIBUTO = " + idTributo;

            var ehDA = Convert.ToString(CurrentSession.CreateSQLQuery(sql).UniqueResult());
            var dias = dataRef - dataVenc;
            var meses = RetornaQtMeses(dataRef, dataVenc);
            if (ehDA == "S" &&
                (idTributo == 2 || idTributo == 4) &&//CID_TRIB_IPTU_DA || CID_TRIB_ISS_TLL_DA
                (tipoDocumento != 2 && tipoDocumento != 3 && tipoDocumento != 4 && tipoDocumento != 5 && tipoDocumento != 8))//CDOC_CARNE,CDOC_PARC_DA,CDOC_PARC_ISS,CDOC_REPARC_DA,CDOC_REFIS
            {
                meses = RetornaQtMesesDA(dataRef, dataVenc);
            }

            if (isContaMelhorias)
            {
                if (dias.Days > 30 && dias.Days < 60)
                    return valor * TAXA_JUROS;
                else
                    return 0;
            }
            else
            {
                return valor * meses * TAXA_JUROS;
            }
        }

        private int RetornaQtMeses(DateTime dataRef, DateTime dataVenc)
        {
            var meses = ((dataRef.Year - dataVenc.Year) * 12) + (dataRef.Month - dataVenc.Month);

            if (dataVenc.Day < dataRef.Day)
                meses++;

            return meses;
        }

        private int RetornaQtMesesDA(DateTime dataRef, DateTime dataVenc)
        {
            return ((dataRef.Year - dataVenc.Year) * 12) + dataRef.Month;
        }
    }
}
