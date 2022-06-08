using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Cartografia.Consultas.Lotear;

namespace FEESC.Model.BLL.Cartografia.Consultas.Lotear
{
    public class CaConsultaLotearUsoSeplanBLL : GenericBLL<CaConsultaLotearUsoSeplanCDL>
    {
        /// <summary>
        /// Verifica se há atividade de indústria selecionada.
        /// </summary>
        /// <param name="pAtividades"></param>
        /// <returns></returns>
        public bool PossuiAtividadeIndustria(IList<CaConsultaConstruirUsoSeplanCDL> pAtividades)
        {
            foreach (var ativ in pAtividades)
            {
                if (ativ.AtividadeSeplan.Cdatividade == "I")
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Retorna verdadeiro se encontrar o código da atividade passada como parâmetro
        /// na lista
        /// </summary>
        /// <param name="pAtividades">Lista de atividades registradas na consulta</param>
        /// <param name="pCdAtividade">Código da atividade que está verificando</param>
        /// <returns></returns>
        public bool VerificaExistenciaAtividadeSeplan(IList<CaConsultaConstruirUsoSeplanCDL> pAtividades, string pCdAtividade)
        {
            foreach (var ativ in pAtividades)
            {
                if (ativ.AtividadeSeplan.Cdatividade == pCdAtividade)
                    return true;
            }
            return false;
        }
    }
}
