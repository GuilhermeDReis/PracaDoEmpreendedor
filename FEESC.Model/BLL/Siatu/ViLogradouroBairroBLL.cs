using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework.DAL;

namespace FEESC.Model.BLL.Siatu
{
    public class ViLogradouroBairroBLL : GenericBLL<ViLogradouroBairroCDL>
    {

        public IList<ViLogradouroBairroCDL> SelectLogradourosBairro(int idBairro)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("IdBairro", idBairro));
            criteria.AddOrder(Order.Asc("DescricaoLogradouro"));
            IList<ViLogradouroBairroCDL> list = criteria.List<ViLogradouroBairroCDL>();
            return list;
        }

        public IList<ViLogradouroBairroCDL> getLogradourosBairro(int idBairro)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("IdBairro", idBairro));
            criteria.AddOrder(Order.Asc("DescricaoLogradouro"));
            IList<ViLogradouroBairroCDL> list = criteria.List<ViLogradouroBairroCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;
        }

        public int getIdBairroLogradouro(int idLogradouro)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("IdLogradouro", idLogradouro));
            IList<ViLogradouroBairroCDL> list = criteria.List<ViLogradouroBairroCDL>();
            if (list.Count > 0)
                return list[0].IdBairro;
            else
                return -1;
        }

        public IList<ViLogradouroBairroCDL> GetLogradourosAtivos()
        {
            String SQLquery = @" select v.* from siatublu.vi_logradouro_bairro v
                                    inner join siatublu.logradouro l on l.id_logradouro = v.id_logradouro 
                                     and l.ativo='S order by 3";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViLogradouroBairroCDL));

            IList<ViLogradouroBairroCDL> list = query.List<ViLogradouroBairroCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public IList<ViLogradouroBairroCDL> GetLogradourosBairroAtivos(int idBairro)
        {
            String SQLquery = @" select v.* from siatublu.vi_logradouro_bairro v
                                    inner join siatublu.logradouro l on l.id_logradouro = v.id_logradouro and l.ativo='S'
                                     and v.id_bairro = " + idBairro.ToString() + " order by 3";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViLogradouroBairroCDL));

            IList<ViLogradouroBairroCDL> list = query.List<ViLogradouroBairroCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

    }
}
