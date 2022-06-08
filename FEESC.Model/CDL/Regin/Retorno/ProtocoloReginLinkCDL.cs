using FEESC.Framework.CDL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin.Retorno
{
    public class ProtocoloReginLinkCDL : GenericCDL
    {

        public int IdProtocoloReginResposta { get; set; }

        public int CodigoLink { get; set; }

        public string URL { get; set; }
    }
}
