using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.Visa
{
    [Serializable]
    public class AlvaraVencido
    {
        private DateTime _dataVencto;
        private DateTime _dataLancamento;
        private int _exercicio;

        public DateTime DataLancamento
        {
            get { return _dataLancamento; }
            set { _dataLancamento = value; }
        }

        public DateTime DataVencto
        {
            get { return _dataVencto; }
            set { _dataVencto = value; }
        }

        public int Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }
    }
}
