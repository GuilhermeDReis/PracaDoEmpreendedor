using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Cartografia.ClasseBase
{
    public class BaseConsultaAtivFaemaCDL : GenericCDL
    {
        private ConsultaCDL _consulta;
        private FmConsemaCDL _consema;
        private CaPorteCDL _porte;
        private CaAdequacaoAtivZonaCDL _objAdequacao;        
        private IList<CaConsultaFaemaPotSonoroCDL> _gruposPotenciaisSonoros;


        public IList<CaConsultaFaemaPotSonoroCDL> GruposPotenciaisSonoros
        {
            get { return _gruposPotenciaisSonoros; }
            set { _gruposPotenciaisSonoros = value; }
        }        

        public virtual FmConsemaCDL Consema
        {
            get
            {
                return this._consema;
            }
            set
            {
                this._consema = value;
            }
        }


        public virtual CaPorteCDL Porte
        {
            get
            {
                return this._porte;
            }
            set
            {
                this._porte = value;
            }
        }

        public virtual CaAdequacaoAtivZonaCDL ObjAdequacao
        {
            get { return _objAdequacao; }
            set { _objAdequacao = value; }
        }

        public virtual ConsultaCDL Consulta
        {
            get
            {
                return this._consulta;
            }
            set
            {
                this._consulta = value;
            }
        }


    }
}
