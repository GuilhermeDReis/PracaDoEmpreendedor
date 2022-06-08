using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Faema;
using FEESC.Framework.DAL;
using NHibernate;

namespace FEESC.Model.BLL.Faema
{
    public class ViGnProcessoFaemaBLL : GenericBLL<ViGnProcessoFaemaCDL>
    {
        public IList<ViGnProcessoFaemaCDL> retornaLicencasLiberadas()
        {
            String str = @"SELECT VP.*
                             FROM VI_GN_PROCESSO_FAEMA VP
                             INNER JOIN GN_LICENCA_IMOVEL LI
                                ON LI.ID_GN_PROCESSO = VP.ID_GN_PROCESSO
                             INNER JOIN SW_FISC_TIPO_PROCESSO TP
                                ON TP.ID = LI.ID_SW_FISC_TIPO_PROCESSO
                             INNER JOIN SW_VIEW_ASSUNTO_ERP A
                                ON A.CODIGO_ASSUNTO = TP.ID_ASSUNTO_ERP
                               AND A.CODIGO_GRUPO = TP.ID_GRUPO_PROT_ERP
                             WHERE VP.ID_USUARIO_RESPONSAVEL_FAEMA IS NOT NULL
                               AND VP.DATA_CONCLUSAO IS NOT NULL
                               AND VP.ID_SETOR_FAEMA IS NOT NULL
                               AND vp.CODIGO_GRUPO = 50
                               AND VP.ID_STATUS = 112
                             ORDER BY VP.DATA_CONCLUSAO DESC ";
            IQuery query = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(str).AddEntity(typeof(ViGnProcessoFaemaCDL));

            IList<ViGnProcessoFaemaCDL> listaProcesso = query.List<ViGnProcessoFaemaCDL>();
            return listaProcesso;
        }
    }
}
