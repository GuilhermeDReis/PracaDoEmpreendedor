using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using System.Runtime.Serialization;
using FEESC.Model.CDL.Visa;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class AtivCnaeFiscalizServicoCDL : GenericCDL
    {
          private FiscalizServicoCDL _fiscalizServico;
          private AtividadeEconomicaCNAECDL _atividadeEconomicaCNAE;
        
           public FiscalizServicoCDL FiscalizServico
           {
               get { return _fiscalizServico; }
               set { _fiscalizServico = value; }
           }

           public AtividadeEconomicaCNAECDL AtividadeEconomicaCNAE
           {
               get { return _atividadeEconomicaCNAE; }
               set { _atividadeEconomicaCNAE = value; }
           }

    }
}
