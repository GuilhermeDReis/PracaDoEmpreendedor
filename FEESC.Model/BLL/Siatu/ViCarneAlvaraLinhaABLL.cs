using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework.DAL;

namespace FEESC.Model.BLL.Siatu {
    public class ViCarneAlvaraLinhaABLL : GenericBLL<ViCarneAlvaraLinhaACDL>
    {

        public IList<ViCarneAlvaraLinhaACDL> SelectCarneAlvaraLinhaAporCMC(int cmc)
        {
            string sql = @"select a.id_pessoa, a.numero_cadastro_cmc, a.codigo_cobranca, a.inicio_atividade, a.validade, a.atividade_principal, a.atividade_secundaria from siatublu.vi_carne_alvara_linha_a a where a.numero_cadastro_cmc  = " + cmc;

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(sql)
                    .AddEntity(typeof(ViCarneAlvaraLinhaACDL));

            IList<ViCarneAlvaraLinhaACDL> list = query.List<ViCarneAlvaraLinhaACDL>();
            if (list != null)
                return list;
            else
                return null;        
        }

        }
    }
