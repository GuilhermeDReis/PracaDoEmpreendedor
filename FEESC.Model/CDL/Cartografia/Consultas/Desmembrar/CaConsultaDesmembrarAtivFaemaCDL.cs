using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Model.CDL.Cartografia.Consultas.Desmembrar
{
    public class CaConsultaDesmembrarAtivFaemaCDL : BaseConsultaAtivFaemaCDL
    {        
        private CaTipoCriterioCDL _tipoCriterio;
        private IList<CaConsultaFaemaAdequacaoCDL> _listaAdequacao;

        public IList<CaConsultaFaemaAdequacaoCDL> ListaAdequacao
        {
            get { return _listaAdequacao; }
            set { _listaAdequacao = value; }
        }

        public CaTipoCriterioCDL TipoCriterio
        {
            get
            {
                return _tipoCriterio;
            }
            set
            {
                if (_tipoCriterio == value)
                    return;
                _tipoCriterio = value;
            }
        }



    }
}
