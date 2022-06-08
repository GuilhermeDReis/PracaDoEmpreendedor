
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace FEESC.Model.CDL.PracaEmpreendedor
{


    public class BcBoletimInformacaoCnaeCDL : FEESC.Framework.CDL.GenericCDL
    {
        private BcBoletimInformacaoCDL _boletimInformacao;

        private AtividadeEconomicaCNAECDL _cnae;

        private bool _cnaePrincipal;

        private bool? _executaAtividadeLocal;

        private int? _idCnaeAuxiliar;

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

        public virtual AtividadeEconomicaCNAECDL Cnae
        {
            get
            {
                return this._cnae;
            }
            set
            {
                this._cnae = value;
            }
        }

        public virtual bool CnaePrincipal
        {
            get
            {
                return this._cnaePrincipal;
            }
            set
            {
                this._cnaePrincipal = value;
            }
        }

        public virtual bool? ExecutaAtividadeLocal
        {
            get
            {
                return this._executaAtividadeLocal;
            }
            set
            {
                this._executaAtividadeLocal = value;
            }
        }

        public virtual int? IdCnaeAuxiliar
        {
            get
            {
                return this._idCnaeAuxiliar;
            }
            set
            {
                this._idCnaeAuxiliar = value;
            }
        }
    }
}
