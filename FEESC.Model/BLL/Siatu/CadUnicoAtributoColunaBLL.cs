using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using System.Linq;
namespace FEESC.Model.BLL.Siatu
{
    public class CadUnicoAtributoColunaBLL : GenericBLL<CadUnicoAtributoColunaCDL>
    {
        public IList<CadUnicoAtributoColunaCDL> BuscarDadosPorAtributos(IEnumerable<int> atributos, int tipoPessoa)
        {
            string sql = string.Format("select * from siatublu.cad_unico_atributo_coluna where id_atributo in ({0}) and id_tipo_pessoa in (0, {1})"
                , string.Join(", ", atributos), tipoPessoa);
            return ExecutaSqlQuery(sql);
        }

        public IList<CadUnicoAtributoColunaCDL> RetornarAtributoPorNome(string descAttr)
        {
            if (string.IsNullOrEmpty(descAttr))
            {
                return new List<CadUnicoAtributoColunaCDL>();
            }
            return
                ExecutaSqlQuery(
                @"select * from siatublu.cad_unico_atributo_coluna where lower(descricao_atributo) = '" + descAttr.ToLower() + "'");
        }
    }
}
