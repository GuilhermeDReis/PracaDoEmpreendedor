using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Model.CDL.Cartografia.Consultas.Geral
{
    public class CaHistoricoConsultaDetalheCDL : GenericCDL
    {
        private CaHistoricoConsultaCDL _historico;
        private CaConsultaInterferenciasCDL _consultaInterferencia;
        private CaSituacaoCDL _situacaoInterferencia;

        public CaSituacaoCDL SituacaoInterferencia
        {
            get { return _situacaoInterferencia; }
            set { _situacaoInterferencia = value; }
        }

        public CaConsultaInterferenciasCDL ConsultaInterferencia
        {
            get { return _consultaInterferencia; }
            set { _consultaInterferencia = value; }
        }

        public CaHistoricoConsultaCDL Historico
        {
            get { return _historico; }
            set { _historico = value; }
        }


        #region propriedades readonly

        public string desc_Interferencia {
            get {
                if (_consultaInterferencia != null)
                {
                    return _consultaInterferencia.ZonaInterferencia.Descricao;
                }
                else
                    return string.Empty;
            }
        }

        public string desc_situacaoInter {
            get {
                if (_situacaoInterferencia != null)
                    return _situacaoInterferencia.Descricao;
                else
                    return string.Empty;
            }
        } 

        public string InscricaoCadastral
        {
            get
            {
                if (_consultaInterferencia != null)
                {
                    if (_consultaInterferencia.IdImovelLote.HasValue)
                        return (String)Singleton<CaHistoricoConsultaDetalheBLL>.Instance.SelecaoPorAtributo(_consultaInterferencia.IdImovelLote.Value, "InscricaoCadastral", ViImovelBLL.NomeClasse());
                    else
                        return string.Empty;
                }
                else
                    return string.Empty;
            }
        }

        #endregion
    }
}
