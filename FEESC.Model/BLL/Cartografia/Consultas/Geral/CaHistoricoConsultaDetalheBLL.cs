using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Framework.BLL;
using NHibernate;

namespace FEESC.Model.BLL.Cartografia.Consultas.Geral
{
    public class CaHistoricoConsultaDetalheBLL : GenericBLL<CaHistoricoConsultaDetalheCDL>
    {

        public IList<CaHistoricoConsultaDetalheCDL> RetornaDetalhesHistorico(int pIdHistorico ) {
            string sql = " SELECT * FROM CA_HISTORICO_CONSULTA_DETALHE WHERE ID_HISTORICO = " + pIdHistorico.ToString();
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaHistoricoConsultaDetalheCDL));
            IList<CaHistoricoConsultaDetalheCDL> lista = query.List<CaHistoricoConsultaDetalheCDL>();
            return lista;
        }

    }
}
