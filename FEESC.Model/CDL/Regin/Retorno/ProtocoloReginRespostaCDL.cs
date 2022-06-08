using FEESC.Framework.CDL;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin.Retorno
{
    public class ProtocoloReginRespostaCDL: GenericCDL
    {
        public int IdProtocoloRegin { get; set; }

        public bool FinalizarProcesso { get; set; }

        public string XML { get; set; }

        public DateTime? DataGeracao { get; set; }

        //public DateTime? DataEnvio { get; set; }

        public bool ProcessoInteresseInstituicao { get; set; }

        public List<ProtocoloReginLinkCDL> Links { get; set; }

        public EnumSituacaoResposta Situacao { get; set; }

        public int? RetornoEnvio { get; set; }

        public string TokenErro { get; set; }
    }

    public enum EnumSituacaoResposta
    {
        Pendente = 0,
        Enviado = 1
    }

    class PersistentEnumSituacaoResposta : PersistentEnumType
    {
        public PersistentEnumSituacaoResposta()
            : base(typeof(EnumSituacaoResposta))
        {

        }
    }
}
