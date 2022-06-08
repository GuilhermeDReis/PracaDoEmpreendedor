using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace FEESC.Model.CDL.FaemaDevice
{
    using System;
    using System.Text;

    public class FmFiscAcaoCategoriaDCDL
    {

        private int _fmAcao;
        private int _fmCategoria;
        private int _id;

        public virtual int FmAcao
        {
            get { return _fmAcao; }
            set { _fmAcao = value; }
        }

        public virtual int FmCategoria
        {
            get { return _fmCategoria; }
            set { _fmCategoria = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }    

    }
}
