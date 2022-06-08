using FEESC.Framework.CDL;
using FEESC.Model.Utils;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin.Retorno
{
    public class ProtocoloReginAnaliseCDL : GenericCDL
    {
        public int IdProtocoloReginResposta { get; set; }

        public int CodigoArea { get; set; }

        public DateTime Data { get; set; }

        public EnumStatusAnalise Status { get; set; }

        public string Justificativa { get; set; }

        public string TipoAnalise { get; set; }
    }

    public enum EnumStatusAnalise
    {  
        Pendente = 3,
        Deferido = 2,
        Indeferido = 4
    }

    public enum TipoAnalise
    {
        [StringValue("Sefaz")]
        Sefaz = 1,
        [StringValue("Deslizamento")]
        RiscoDeslizamento = 41,
        [StringValue("City Figueiras")]
        CityFigueiras = 22,
        [StringValue("Outras Restrições")]
        OutrasRestricoes = 4,
        [StringValue("App")]
        App = 17,
        [StringValue("Cota Enchente")]
        CotaEnchente = 21,
        [StringValue("Unidade de Conservação")]
        UnidadeDeConservacao = 18,
        //[StringValue("Mais de Um Zoneamento")]
        //MaisDeUmZoneamento = 39,
        [StringValue("Zeis")]
        Zeis = 19,
        [StringValue("Legalizacao")]
        Legalizacao = 66,   


    }
    
    public class PersistentEnumStatusAnalise : PersistentEnumType
    {
        public PersistentEnumStatusAnalise()
            : base(typeof(EnumStatusAnalise))
        { }
    }

    public class PersistentEnumTipoAnalise : PersistentEnumType
    {
        public PersistentEnumTipoAnalise()
            : base(typeof(TipoAnalise))
        { }
    }
}
