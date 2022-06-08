using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework.BLL;
using NHibernate;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;

namespace FEESC.Model.BLL.Cartografia.Consultas
{
    public class CaConsultaFaemaAdequacaoBLL : GenericBLL<CaConsultaFaemaAdequacaoCDL>
    {
        public IList<CaConsultaFaemaAdequacaoCDL> RetornaAdequacaoConstruirFaemaIndustria(CaConsultaConstruirCDL pConsulta)
        {

            string sql = @"SELECT a.*
                              FROM ca_consulta_faema_adequacao a INNER JOIN ca_consulta_ativ_faema ativ
                                   ON (a.id_consulta_ativ_faema = ativ.ID) inner join ca_consulta consulta 
                                   on ( consulta.id = ativ.id_consulta )
                             WHERE ativ.id_consema IS NULL and id_consulta = " + pConsulta.Id.ToString();
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaConsultaFaemaAdequacaoCDL));
            IList<CaConsultaFaemaAdequacaoCDL> lista = query.List<CaConsultaFaemaAdequacaoCDL>();            
            return lista;
        }

        public void excluirAdequacoesAtivFaemaConsulta(int idAtivFaemaconsulta, ITransaction trans)
        {
            string sql = @"delete from ca_consulta_faema_adequacao
                            where id_consulta_ativ_faema = " + idAtivFaemaconsulta;
            ExecutaNaoQuery(sql, trans);
        }

        public IList<CaConsultaFaemaAdequacaoCDL> retornaAdequacoesConsulta(int idConsulta)
        {
            string sql = @"select ade.* from ca_consulta_faema_adequacao ade
                            inner join ca_consulta_ativ_faema ativFaema
                                on ativFaema.id = ade.id_consulta_ativ_faema
                            where ativFaema.id_consulta = " + idConsulta;

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaConsultaFaemaAdequacaoCDL));
            IList<CaConsultaFaemaAdequacaoCDL> lista = query.List<CaConsultaFaemaAdequacaoCDL>();

            if (lista.Count > 0)
                return lista;
            else
                return null;
        }

    }
}
