using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using System.Runtime.Serialization;
using FEESC.Model.CDL.Visa;

namespace FEESC.Model.CDL.FaemaDevice
{
    public class AtividadeEconomicaCNAEDCDL
    {
        private int _id;
        
        private string _descricao;
        private string _codigo;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        
        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }
    }
}
