using FEESC.Framework.CDL;
using FEESC.Model.Utils;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin
{
    public class PedidoViabilidadeEnderecoCDL: GenericCDL
    {
        public PedidoViabilidadeReginCDL PedidoViabilidade { get; set; }
        public EnumTipoLogradouro TipoLogradouro { get; set; }
        public string Logradouro { get; set; }
        public int Numero { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string Cep { get; set; }
    }
    public enum EnumTipoLogradouro
    {
        [StringValue("AVENIDA")]
        AVENIDA = 0,
        [StringValue("R")]
        R = 1,
        [StringValue("RODOVIA")]
        RODOVIA = 2,
        [StringValue("RUA")]
        RUA = 3,
        [StringValue("CALCADAO")]
        CALCADAO = 4,
        [StringValue("VIA EXPRESSA")]
        VIAEXPRESSA = 5,
        [StringValue("BECO")]
        BECO = 6,
        [StringValue("PASSAGEM")]
        PASSAGEM = 7,
        [StringValue("VIA")]
        VIA = 8,
        [StringValue("ALAMEDA")]
        ALAMEDA = 9,
        [StringValue("ESTRADA")]
        ESTRADA = 10,
        [StringValue("TRAVESSA")]
        TRAVESSA = 11,
        [StringValue("PRACA")]
        PRACA = 12

    }
    public class PersistentEnumTipoLogradouro : PersistentEnumType
    {
        public PersistentEnumTipoLogradouro()
            : base(typeof(EnumTipoLogradouro))
        { }
    }
}
