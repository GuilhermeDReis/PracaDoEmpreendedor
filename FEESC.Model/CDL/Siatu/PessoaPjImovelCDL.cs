namespace FEESC.Model.CDL.Siatu {
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    
    
    public class PessoaPjImovelCDL : FEESC.Framework.CDL.GenericCDL {

        private Int32 _idPessoaPjContribuinte;
        private Int32 _idImovel;

        public virtual Int32 IdPessoaPjContribuinte
        {
            get
            {
                return this._idPessoaPjContribuinte;
            }
            set
            {
                this._idPessoaPjContribuinte = value;
            }
        }

        public virtual Int32 IdImovel
        {
            get
            {
                return this._idImovel;
            }
            set
            {
                this._idImovel = value;
            }
        }
       
    }
}
