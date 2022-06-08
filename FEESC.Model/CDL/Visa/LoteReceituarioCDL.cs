using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Visa
{
    [Serializable]
    public class LoteReceituarioCDL : FEESC.Framework.CDL.GenericCDL
    {
        private string _descricao;
        private DateTime _dataInicio;
        private DateTime _dataFim;
        private bool _ativo;        

        //Construtor padrão da classe
        public LoteReceituarioCDL() { }

        //Construtor
        public LoteReceituarioCDL(string _desc, DateTime _dtInicial, DateTime _dtFinal) {
            _descricao = _desc;
            _dataInicio = _dtInicial;
            _dataFim = _dtFinal;
            _ativo = false;
        }                  

        public DateTime DataFim
        {
            get { return _dataFim; }
            set { _dataFim = value; }
        }

        public DateTime DataInicio
        {
            get { return _dataInicio; }
            set { _dataInicio = value; }
        }
             
        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        public virtual bool Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }
    }
}
