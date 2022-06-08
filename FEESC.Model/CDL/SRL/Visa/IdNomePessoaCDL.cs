using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.Visa
{
    [Serializable]
    public class IdNomePessoaCDL
    {       
        private int _id;
        private string _nomePessoa;
                        
        public virtual int Id {
            get {
                return this._id;
            }
            set {
                this._id = value;
            }
        }

        public virtual string NomePessoa
        {
            get
            {
                return this._nomePessoa;
            }
            set
            {
                this._nomePessoa = value;
            }
        }
    }
}
