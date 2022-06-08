using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.ITBI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NHibernate;
using FEESC.Framework.DAL;


namespace FEESC.Model.BLL.ITBI
{
    public class ViItbiUnidadesBLL : GenericBLL<ViItbiUnidadeCDL>
    {

        public IList<ViItbiUnidadeCDL> RetornaUnidadesITBI(string IdImovel)
        {
            string sql = " SELECT * FROM SIATUBLU.vi_itbi_imovel_unidade WHERE ID_IMOVEL = " + IdImovel;

            IQuery query = ConnectionFactory.Instance().
                     Session.
                     GetCurrentSession().
                     CreateSQLQuery(sql)
                         .AddEntity(typeof(ViItbiUnidadeCDL));

            IList<ViItbiUnidadeCDL> lista = query.List<ViItbiUnidadeCDL>();
            if (lista.Count > 0)
                return lista;
            else
                return null;
        }

    }
}
