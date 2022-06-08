using FEESC.Framework.BLL;
using FEESC.Model.CDL.Cartografia.Sefaz;
using System.Collections.Generic;

namespace FEESC.Model.BLL.Cartografia.Sefaz
{
    public class CaNaturezaJuridicaBLL : GenericBLL<CaNaturezaJuridicaCDL>
    {
        public IList<CaNaturezaJuridicaCDL> RetornaPorTipoNaturezaJuridica(int idTipoNaturezaJuridica)
        {
            var sql = string.Format(@"select * from ca_natureza_juridica where id_tipo_natureza_juridica = {0}", idTipoNaturezaJuridica);

            return ExecutaSqlQuery(sql);
        }
    }
}
