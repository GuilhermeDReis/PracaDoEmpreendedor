using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.ITBI
{
    public class ITBIAdquirenteCDL : FEESC.Framework.CDL.GenericCDL
    {

        private int _idPessoa;

        private int _idItbi;

        private string _principal;

        private double _percentualProp;

        public int IdPessoa
        {
            get { return _idPessoa; }
            set { _idPessoa = value; }
        }

        public int IdItbi
        {
            get { return _idItbi; }
            set { _idItbi = value; }
        }

        public string Principal
        {
            get { return _principal; }
            set { _principal = value; }
        }

        public double PercentualProp
        {
            get { return _percentualProp; }
            set { _percentualProp = value; }
        }
    }
}

