using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Model.CDL.Cartografia.Consultas
{
    public class CaConsultaFaemaAdequacaoCDL : GenericCDL
    {
        private BaseConsultaAtivFaemaCDL _consultaAtivFaema;
        private CaAdequacaoAtivZonaCDL _adequacao;
        private CaPortePotSonoroCDL _adequacaoPotSonoro;        

        public CaPortePotSonoroCDL AdequacaoPotSonoro
        {
            get { return _adequacaoPotSonoro; }
            set { _adequacaoPotSonoro = value; }
        }

        public CaAdequacaoAtivZonaCDL Adequacao
        {
            get { return _adequacao; }
            set { _adequacao = value; }
        }

        public BaseConsultaAtivFaemaCDL ConsultaAtivFaema
        {
            get { return _consultaAtivFaema; }
            set { _consultaAtivFaema = value; }
        }
    }
}
