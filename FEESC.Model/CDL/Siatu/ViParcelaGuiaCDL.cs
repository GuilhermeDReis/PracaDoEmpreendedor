using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Siatu
{
    public class ViParcelaGuiaCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _idLancamento;
        private DateTime _dataPagamento;
        private double _valorParcelaGuia;
        private double _saldo;
        private double _valorAutenticado;

        public int IdLancamento
        {
            get { return _idLancamento; }
            set { _idLancamento = value; }
        }

        public DateTime DataPagamento
        {
            get { return _dataPagamento; }
            set { _dataPagamento = value; }
        }

        public double Saldo
        {
            get { return _saldo; }
            set { _saldo = value; }
        }

        public double ValorParcelaGuia
        {
            get { return _valorParcelaGuia; }
            set { _valorParcelaGuia = value; }
        }

        public double ValorAutenticado
        {
            get { return _valorAutenticado; }
            set { _valorAutenticado = value; }
        }


    }
}
