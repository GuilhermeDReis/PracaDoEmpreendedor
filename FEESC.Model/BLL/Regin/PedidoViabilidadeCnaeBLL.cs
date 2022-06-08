using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Regin;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Regin
{
    public class PedidoViabilidadeCnaeBLL : GenericBLL<PedidoViabilidadeCnaeCDL>
    {
        public IList<PedidoViabilidadeCnaeCDL> RetornaPorPedidoViabilidadeCodigo(string codigo)
        {
            try
            {
                string sql = string.Format(@"SELECT c.* FROM pedido_viabilidade_cnae c
                                             INNER JOIN pedido_viabilidade_regin r ON c.id_pedido_viabilidade =  r.id
                                             WHERE r.codigo_criacao_consulta = '{0}'", codigo);

                IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(PedidoViabilidadeCnaeCDL));
                IList<PedidoViabilidadeCnaeCDL> lista = query.List<PedidoViabilidadeCnaeCDL>();

                if (lista.Count <= 0) return null;

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


    }
}
