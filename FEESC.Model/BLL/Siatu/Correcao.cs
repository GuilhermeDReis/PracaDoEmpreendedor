using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Framework;

namespace FEESC.Model.BLL.Siatu
{
    public class Correcao : GenericBLL<GenericCDL>
    {
        public double GetCorrecao(DateTime dataRef, DateTime dataVenc, double valor)
        {
            double result = 0;
            if (dataRef.Year > dataVenc.Year && valor != 0)
            {
                double aux = valor / Singleton<UfirBLL>.Instance.GetUfirExercicio(dataVenc.Year);
                result = (aux * (Singleton<UfirBLL>.Instance.GetUfirExercicio(dataRef.Year))) - valor;
                result = Math.Round(result, 6);
            }

            return result < 0 ? 0 : result;
        }
    }
}
