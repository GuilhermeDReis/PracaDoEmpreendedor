using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.ITBI
{
    public class ViItbiUnidadeCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _Unidade;
        private double _AreaTributaria;
        private double _AreaConstruida;
        private double _FracaoIdeal;
        private string _AnoConstrucao;
        private string _TipoDeUso;
        private string _Tipologia;
        private string _MaterialPredominante;

        public int Unidade
        {
            get { return this._Unidade; }
            set { this._Unidade = value; }
        }

        public double AreaTributaria
        {
            get { return this._AreaTributaria; }
            set { this._AreaTributaria = value; }
        }

        public double AreaConstruida
        {
            get { return this._AreaConstruida; }
            set { this._AreaConstruida = value; }
        }

        public double FracaoIdeal
        {
            get { return this._FracaoIdeal; }
            set { this._FracaoIdeal = value; }
        }

        public string AnoConstrucao
        {
            get { return this._AnoConstrucao; }
            set { this._AnoConstrucao = value; }
        }

        public string TipoDeUso
        {
            get { return this._TipoDeUso; }
            set { this._TipoDeUso = value; }
        }

        public string Tipologia
        {
            get { return this._Tipologia; }
            set { this._Tipologia = value; }
        }

        public string MaterialPredominante
        {
            get { return this._MaterialPredominante; }
            set { this._MaterialPredominante = value; }
        }

    }
}
