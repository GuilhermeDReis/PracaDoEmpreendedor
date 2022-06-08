using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.Cartografia.ClasseBase
{
    public class BaseCampoValorPadrao
    {
        private int _idRegistroOrigemCampo;
        private IList<Object> _valor;

        public IList<Object> Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }

        /// <summary>
        /// Id do registro que originou o campo. 
        /// Exemplo: ID do registro da CA_CAMPO
        /// </summary>
        public int IdRegistroOrigemCampo
        {
            get { return _idRegistroOrigemCampo; }
            set { _idRegistroOrigemCampo = value; }
        }

        public BaseCampoValorPadrao() { }

        public BaseCampoValorPadrao(int pIdRegistroOrigem, IList<Object> pValor) {
            _idRegistroOrigemCampo = pIdRegistroOrigem;
            _valor = pValor;
        }
    }
}
