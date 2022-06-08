using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Model.BLL.Cartografia.Consultas.Geral
{
    public class CaOcorrenciaAnaliseBLL : GenericBLL<CaOcorrenciaAnaliseCDL>
    {
        public IList<CaOcorrenciaAnaliseCDL> retornaDadosOcorrencia(int pIdConsultaInterferencia)
        {
            string sql = string.Format(@"SELECT * FROM ca_ocorrencia_analise WHERE id_consulta_interferencia = {0} ORDER BY DATA_OCORRENCIA DESC ", pIdConsultaInterferencia.ToString());
            return this.ExecutaSqlQuery(sql);
        }

        public IList<CaOcorrenciaAnaliseCDL> retornaDadosConsulta(int pIdConsulta)
        {
            string sql = string.Format(@"SELECT * FROM ca_ocorrencia_analise WHERE id_consulta = {0} ORDER BY DATA_OCORRENCIA DESC ", pIdConsulta.ToString());
            return this.ExecutaSqlQuery(sql);
        }

        public void insereOcorrencia(string pDescricao, CaConsultaInterferenciasCDL pConsultaInterferencia,  string pNome)
        {
            CaOcorrenciaAnaliseCDL ocorrencia = new CaOcorrenciaAnaliseCDL();
            ocorrencia.DataOcorrencia = DateTime.Now;
            ocorrencia.Descricao = pDescricao;
            ocorrencia.InterferenciaConsulta = pConsultaInterferencia;
            ocorrencia.Nome = pNome;            
            this.Insert(ocorrencia);
        }

        public void insereOcorrencia(string pDescricao, ConsultaCDL pConsulta, string pNome)
        {
            CaOcorrenciaAnaliseCDL ocorrencia = new CaOcorrenciaAnaliseCDL();
            ocorrencia.DataOcorrencia = DateTime.Now;
            ocorrencia.Descricao = pDescricao;
            ocorrencia.Consulta= pConsulta;
            ocorrencia.Nome = pNome;
            this.Insert(ocorrencia);
        }
    }
}
