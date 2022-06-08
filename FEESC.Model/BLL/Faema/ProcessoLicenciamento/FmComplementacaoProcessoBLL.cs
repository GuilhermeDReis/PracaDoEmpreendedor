using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using FEESC.Framework.BLL;
using NHibernate;
using FEESC.Framework.DAL;

namespace FEESC.Model.BLL.Faema.ProcessoLicenciamento
{
    public class FmComplementacaoProcessoBLL : GenericBLL<FmComplementacaoProcessoCDL>
    {
        public FmComplementacaoProcessoCDL selectComplementacaoProcesso(int idGnProcesso)
        {
            String str = @"select * from fm_complementacao_processo where id_gn_processo = '" + idGnProcesso + "'";
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(str)
                    .AddEntity(typeof(FmComplementacaoProcessoCDL));
            IList<FmComplementacaoProcessoCDL> lista = query.List<FmComplementacaoProcessoCDL>();
            if (lista.Count > 0)
                return lista[0];
            else return null;
        }
    }
}
