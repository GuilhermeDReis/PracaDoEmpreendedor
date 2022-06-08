using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    public class ImovelUnidadeHabiteseCDL : GenericCDL
    {
        private ViImovelUnidadeCDL _ImovelUnidade;
        private string _NroHabitese;
        private double _AreaConstrucaoHabitese;
        private DateTime _DataHabitese;

        public ViImovelUnidadeCDL ImovelUnidade {
            get { return _ImovelUnidade; }
            set { _ImovelUnidade = value; }
        }

        public string NroHabitese {
            get { return _NroHabitese; }
            set { _NroHabitese = value; }
        }

        public double AreaConstrucaoHabitese {
            get { return _AreaConstrucaoHabitese; }
            set { _AreaConstrucaoHabitese = value; }
        }

        public DateTime DataHabitese {
            get { return _DataHabitese; }
            set { _DataHabitese = value; }
        }
        
    }
}
