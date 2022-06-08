using FEESC.Framework.BLL.WSEmail;
using FEESC.Model.CDL.SiatuWeb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PracaDoEmpreendedor.EnvioDeEmailContribuinteEmpresarial
{
    public class EnvioEmailRetorno
    {
        public FeescEnvioEmailEmpresarialCDL EnvioEmailEmpresarial { get; set; }
        public RetornoEnvioEmail RetornoEnvio { get; set; }
    }
}