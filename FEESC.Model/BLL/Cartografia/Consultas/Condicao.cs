using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.BLL.Cartografia.Consultas
{
    public class Condicao
    {
        private double _valorInformado;
        private string _operador;
        private double _valorCriterio;
        private int    _id_campo;
        
        public int id_campo
        {
            get
            {
                return _id_campo;
            }
            set
            {
                if (_id_campo == value)
                    return;
                _id_campo = value;
            }
        }

        public double valorCriterio
        {
            get
            {
                return _valorCriterio;
            }
            set
            {
                if (_valorCriterio == value)
                    return;
                _valorCriterio = value;
            }
        }
        public double valorInformado
        {
            get
            {
                return _valorInformado;
            }
            set
            {
                if (_valorInformado == value)
                    return;
                _valorInformado = value;
            }
        }
        public string operador
        {
            get
            {
                return _operador;
            }
            set
            {
                if (_operador == value)
                    return;
                _operador = value;
            }
        }


        public Condicao()
        {


        }

    }
}
