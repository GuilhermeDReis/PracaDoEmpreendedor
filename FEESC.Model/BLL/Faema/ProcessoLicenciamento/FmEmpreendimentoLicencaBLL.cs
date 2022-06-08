using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;

namespace FEESC.Model.BLL.Faema.ProcessoLicenciamento
{
    public class FmEmpreendimentoLicencaBLL : GenericBLL<FmEmpreendimentoLicencaCDL>
    {
        public IList<FmEmpreendimentoLicencaCDL> RetornaTipoAtivo()
        {
            String sql = @"select * 
                            from fm_empreendimento_licenca e
                            where e.ativo = 1";
            IList<FmEmpreendimentoLicencaCDL> lista = ExecutaSqlQuery(sql);
            return lista;
        }
    }
}
