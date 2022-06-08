using System.Collections.Generic;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Cartografia;

namespace FEESC.Model.BLL.Cartografia
{
    public class CaCadastroAvisoAplicacaoBLL : GenericBLL<CaCadastroAvisoAplicacaoCDL>
    {
        public IList<CaCadastroAvisoAplicacaoCDL> RetornaAplicacoesAviso(int idAviso)
        {
            var sql = "select * from CA_CADASTRO_AVISO_APLICACAO where id_aviso = " + idAviso;

            return ExecutaSqlQuery(sql);
        }
    }
}
