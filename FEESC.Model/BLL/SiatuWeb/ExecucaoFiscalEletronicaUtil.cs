using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using FEESC.Model.CDL.EFE;

namespace FEESC.Model.BLL.SiatuWeb
{
    class ExecucaoFiscalEletronicaUtil
    {
        public static string GetDataFormatada(DateTime? dt)
        {
            if (dt.HasValue){
                DateTime dat = dt.Value;
                return dat.ToString("yyyy-MM-dd");
            }
            else
            {
                return "";
            };
        }

        public static string GetValorFormatado(Double valor)
        {
            Int32 vl = Convert.ToInt32(Math.Truncate(valor * 100));
            return vl.ToString();
        }

        public static DateTime GetDataHora(string dataFormatada)
        {
            DateTimeFormatInfo dtfi = new DateTimeFormatInfo();
            dtfi.ShortDatePattern = "dd-MM-yyyy";
            dtfi.DateSeparator = "-";
            dtfi.ShortTimePattern = "HH:mm";
            dtfi.TimeSeparator = ":";
            return Convert.ToDateTime(dataFormatada, dtfi);
        }
        public static string GetSituacaoTJ(int codSituacao)
        {
            string retorno = string.Empty;
            switch (codSituacao)
            {
                case EFEConstantes.TipoSituacaoAtivo:
                    {
                        retorno = "A";
                        break;
                    }
                case EFEConstantes.TipoSituacaoCancelado:
                    {
                        retorno = "C";
                        break;
                    }
                case EFEConstantes.TipoSituacaoExcluida:
                    {
                        retorno = "Q";
                        break;
                    }
                case EFEConstantes.TipoSituacaoSubstituida:
                    {
                        retorno = "C";
                        break;
                    }
                default:
                    {
                        retorno = "C";
                        break;
                    }
            }
            return retorno;
        }
    }
}
