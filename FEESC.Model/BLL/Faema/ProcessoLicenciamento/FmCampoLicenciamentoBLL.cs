using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;
using NHibernate;
using FEESC.Framework.DAL;

namespace FEESC.Model.BLL.Faema.ProcessoLicenciamento
{
    public class FmCampoLicenciamentoBLL : GenericBLL<FmCampoLicenciamentoCDL>
    {
        public IList<FmCampoLicenciamentoCDL> GetCamposProcesso(int idGnProcesso)
        {
            try
            {
                String SQLquery = @" select * from fm_campo_licenciamento where ativo = 1 
                                     and id_gn_processo = " + idGnProcesso.ToString();
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(FmCampoLicenciamentoCDL));
                IList<FmCampoLicenciamentoCDL> lista = query.List<FmCampoLicenciamentoCDL>();
                if (lista.Count > 0)
                    return lista;
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }

        public IList<FmCampoLicenciamentoCDL> GetCampoLicenciamento(int idProcesso)
        {
            try
            {
                String str = @"select * from Fm_Campo_Licenciamento
                                l where l.id_gn_processo= " + idProcesso;
                IQuery query = ConnectionFactory.Instance().
                        Session.
                        GetCurrentSession().
                        CreateSQLQuery(str)
                            .AddEntity(typeof(FmCampoLicenciamentoCDL));
                IList<FmCampoLicenciamentoCDL> lista = query.List<FmCampoLicenciamentoCDL>();
                if (lista.Count > 0)
                    return lista;
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }

    }
}
