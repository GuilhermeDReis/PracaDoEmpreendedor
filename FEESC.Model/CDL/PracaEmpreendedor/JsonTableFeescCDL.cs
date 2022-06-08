using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.PracaEmpreendedor
{

   public class JsonTableFeescCDL : FEESC.Framework.CDL.GenericCDL
    {
        private string _json;
        private string _status;
        private DateTime _dataenvio;
        public string _mensagemerro;

        public string json
        {
            get
            {
                return this._json;
            }
            set 
            {
                this._json = value;
            }
        }
        public string Status
        {
            get 
            {
                return this._status;
            }
            set 
            {
                this._status = value;
            }
        }
            public virtual DateTime DataEnvio
            {
                get
                {
                    return this._dataenvio;
                }
                set
                {
                    this._dataenvio = value;
                }
            }
            public string MensagemErro
            {
                get 
                {
                    return this._mensagemerro;
                }
                set
                {
                    this._mensagemerro = value;
                }
            }
        }
    }

