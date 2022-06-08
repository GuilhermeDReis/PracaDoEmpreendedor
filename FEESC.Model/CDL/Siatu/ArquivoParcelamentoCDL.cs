using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Siatu
{

    public class ArquivoParcelamentoCDL : FEESC.Framework.CDL.GenericCDL
    {

        private int _idArquivo;
        private int _idTipoParcelamento;
        private int _idParcelamento;

        public virtual int idArquivo
        {
            get
            {
                return this._idArquivo;
            }
            set
            {
                this._idArquivo = value;
            }
        }

        public virtual int idTipoParcelamento
        {
            get
            {
                return this._idTipoParcelamento;
            }
            set
            {
                this._idTipoParcelamento = value;
            }
        }

        public virtual int idParcelamento
        {
            get
            {
                return this._idParcelamento;
            }
            set
            {
                this._idParcelamento = value;
            }
        }
    }
}
