using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Regin;
using NHibernate.Type;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Regin
{
    public class PedidoViabilidadeEnderecoBLL : GenericBLL<PedidoViabilidadeEnderecoCDL>
    {
        public Hashtable RetornaPorCodigo(string codigo)
        {
            try
            {
                string sql = string.Format(@"SELECT e.* FROM pedido_viabilidade_endereco e  
                                             inner join pedido_viabilidade_regin pv on pv.id = e.id_pedido_viabilidade
                                             where pv.codigo_criacao_consulta = '{0}'", codigo);

                IList<Hashtable> listRetorno = ExecutaSqlQueryAsHashtable(sql);

                if (listRetorno != null)
                    return listRetorno[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
