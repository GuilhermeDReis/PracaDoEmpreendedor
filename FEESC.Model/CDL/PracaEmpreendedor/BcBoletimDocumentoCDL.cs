using FEESC.Framework.CDL;
using FEESC.Model.CDL.Visa;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.PracaEmpreendedor
{
    public class BcBoletimDocumentoCDL : FEESC.Framework.CDL.GenericCDL
    {
        public DateTime DataCriacao { get; set; }

        private BcBoletimInformacaoCDL _boletimInformacao;
        private DocumentoCDL _documento;

        public virtual EnumDeferidoBcBoletimDocumento Deferido { get; set; }
        public virtual int? IdUltimoUpload { get; set; }

        public virtual BcBoletimInformacaoCDL BoletimInformacao
        {
            get
            {
                return this._boletimInformacao;
            }
            set
            {
                this._boletimInformacao = value;
            }
        }

        public virtual DocumentoCDL Documento
        {
            get
            {
                return this._documento;
            }
            set
            {
                this._documento = value;
            }
        }

        public string DeferidoStr
        {
            get
            {
                switch (Deferido)
                {
                    case EnumDeferidoBcBoletimDocumento.AguardandoAnalise: return "Aguardando análise";
                    case EnumDeferidoBcBoletimDocumento.AguardandoEnvio: return "Aguardando envio";
                    case EnumDeferidoBcBoletimDocumento.Deferido: return "Deferido";
                    case EnumDeferidoBcBoletimDocumento.Indeferido: return "Indeferido";
                }
                return "";
            }
        }
    }

    public enum EnumDeferidoBcBoletimDocumento
    {
        AguardandoEnvio = 1,
        AguardandoAnalise = 2,
        Deferido = 3,
        Indeferido = 4
    }

    public class PersistentEnumDeferidoBcBoletimDocumento : PersistentEnumType
    {
        public PersistentEnumDeferidoBcBoletimDocumento()
            : base(typeof(EnumDeferidoBcBoletimDocumento))
        {

        }
    }
}
