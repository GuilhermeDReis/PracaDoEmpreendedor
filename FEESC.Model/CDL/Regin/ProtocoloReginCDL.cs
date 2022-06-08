using FEESC.Framework.CDL;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin
{
    public class ProtocoloReginCDL : GenericCDL
    {
        public string Numero { get; set; }

        public EnumFuncaoProtocolo Funcao { get; set; }

        public DateTime DataRecebimento { get; set; }

        public string XML { get; set; }

        public EnumSituacaoProtocolo Situacao { get; set; }
    }

    public enum EnumSituacaoProtocolo
    {
        Pendente = 0,
        Concluido = 1
    }

    public class PersistentEnumSituacaoProtocolo : PersistentEnumType
    {
        public PersistentEnumSituacaoProtocolo()
            : base(typeof(EnumSituacaoProtocolo))
        {
        }
    }

    public enum EnumFuncaoProtocolo
    {
        AtualizacaoCadastro = 2,
        Legalizacoes = 3,
        Viabilidade = 5,
        LegalizacaoMei = 7,
        ViabilidadeMei = 8,
        AnalisesProtocolo = 110
    }

    public class PersistentEnumFuncaoProtocolo : PersistentEnumType
    {
        public PersistentEnumFuncaoProtocolo()
            : base(typeof(EnumFuncaoProtocolo))
        {
        }
    }
}
