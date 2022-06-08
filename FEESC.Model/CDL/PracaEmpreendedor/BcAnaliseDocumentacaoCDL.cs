using FEESC.Framework.CDL;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace FEESC.Model.CDL.PracaEmpreendedor
{


    public class BcAnaliseDocumentacaoCDL : FEESC.Framework.CDL.GenericCDL
    {

        private BcBoletimInformacaoCDL _boletimInformacao;

        private System.DateTime _dataSolicitacao;

        private System.Nullable<System.DateTime> _dataConclusao;

        private BcAnaliseDocumentacaoDeferido _deferido;

        private string _parecer;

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

        public virtual System.DateTime DataSolicitacao
        {
            get
            {
                return this._dataSolicitacao;
            }
            set
            {
                this._dataSolicitacao = value;
            }
        }

        public virtual System.Nullable<System.DateTime> DataConclusao
        {
            get
            {
                return this._dataConclusao;
            }
            set
            {
                this._dataConclusao = value;
            }
        }

        public virtual BcAnaliseDocumentacaoDeferido Deferido
        {
            get
            {
                return this._deferido;
            }
            set
            {
                this._deferido = value;
            }
        }

        public virtual string Parecer
        {
            get
            {
                return this._parecer;
            }
            set
            {
                this._parecer = value;
            }
        }
    }

    public enum BcAnaliseDocumentacaoDeferido
    {
        AguardandoAnalise = 1,
        Deferido = 2,
        Indeferido = 3,
        AguardandoParecerDA = 4,
        AguardandoParecerEF = 5,
        DocumentacaoRetificada = 6
    }

    public class PersistentBcAnaliseDocumentacaoDeferido : PersistentEnumType
    {
        public PersistentBcAnaliseDocumentacaoDeferido()
            : base(typeof(BcAnaliseDocumentacaoDeferido))
        {

        }
    }
}
