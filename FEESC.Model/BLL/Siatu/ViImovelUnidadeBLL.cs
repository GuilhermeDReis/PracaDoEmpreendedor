using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework;

namespace FEESC.Model.BLL.Siatu
{
    public class ViImovelUnidadeBLL : GenericBLL<ViImovelUnidadeCDL>
    {
        public List<int> RetornaIdsUnidadesPorIdImovelIdConsulta(int idImovel, int idConsulta)
        {
            var sql = @"select distinct iu.id_imovel_unidade
                          from ca_consulta_localizacao l
                         inner join ca_consulta_imovel_unidade ciu
                            on ciu.id_consulta_localizacao = l.id
                         inner join siatublu.imovel_unidade iu
                            on iu.id_imovel_unidade = ciu.id_imovel_unidade
                         inner join siatublu.imovel i
                            on i.id_imovel = iu.id_imovel
                         where l.id =
                               (select id_localizacao from ca_consulta where id = " + idConsulta + @")
                           and i.id_imovel = " + idImovel;

            var listIds = ExecutaSqlQueryAsHashtable(sql);

            var listIdsParaRetorno = new List<int>();

            if (listIds != null)
                for (int i = 0; i < listIds.Count; i++)
                    listIdsParaRetorno.Add(Convert.ToInt32(listIds[i]["ID_IMOVEL_UNIDADE"].ToString()));

            return listIdsParaRetorno;
        }

        public IList<ViImovelUnidadeCDL> SelectByImovel(int idImovel)
        {
            ViImovelCDL Imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Imovel", Imovel));
            criteria.AddOrder(Order.Asc("UnidadeAvaliacao"));
            return criteria.List<ViImovelUnidadeCDL>();
        }

        public IList<ViImovelUnidadeCDL> SelectByImovel(int idImovel, int idPessoa)
        {
            IList<ViImovelUnidadeCDL> unidades = Singleton<ViImovelUnidadeBLL>.Instance.SelectUndadeByIdImovel(idImovel, idPessoa);
            if (unidades.Count == 0)
            {
                ViImovelCDL Imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Eq("Imovel", Imovel));
                criteria.AddOrder(Order.Asc("UnidadeAvaliacao"));
                return criteria.List<ViImovelUnidadeCDL>();
            }
            else return unidades;
        }

        public IList<ViImovelUnidadeCDL> RetornaImoveisPessoaJ(int idPessoa)
        {
            string sql = @"select *
                            from siatublu.vi_imovel_unidade uni
                            inner join siatublu.pessoa_pj_imovel imv 
                            on imv.id_imovel = uni.id_imovel
                            where imv.id_pessoa_pj_contribuinte = " + idPessoa;

            return ExecutaSqlQuery(sql);
        }

        public IList<ViImovelUnidadeCDL> SelectUnidadeAtivaByImovel(int idImovel)
        {
            ViImovelCDL Imovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(idImovel.ToString());
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Imovel", Imovel));
            criteria.Add(Expression.Eq("Ativo", "S"));
            criteria.AddOrder(Order.Asc("UnidadeAvaliacao"));
            return criteria.List<ViImovelUnidadeCDL>();
        }

        public IList<ViImovelUnidadeCDL> SelectUndadeByIqImovel(string iq)
        {
            string sql = " select v.* " +
                         " from siatublu.vi_imovel_unidade v " +
                         " WHERE V.id_imovel in (" +
                                                "select v.id_imovel  from siatublu.vi_imovel v " +
                                                "where v.trdsiq = '" + iq + "' and v.ativo='S')";
            return CurrentSession.CreateSQLQuery(sql)
                                  .AddEntity(typeof(ViImovelUnidadeCDL))
                                  .List<ViImovelUnidadeCDL>();
        }
        public IList<ViImovelUnidadeCDL> SelectUndadeByIdImovel(int idimovel, int idpessoa)
        {
            string sql = " SELECT distinct viu.* " +
                           " FROM siatublu.pessoa_pj_imovel_unidade pjiu, siatublu.vi_imovel_unidade viu " +
                           "WHERE viu.id_imovel_unidade = pjiu.id_imovel_unidade " +
                           " AND pjiu.id_imovel =" + idimovel.ToString() +
                           " AND pjiu.id_pessoa_pj_contribuinte=" + idpessoa.ToString() +
                           " order by viu.unidade_avaliacao";
            return CurrentSession.CreateSQLQuery(sql)
                                  .AddEntity(typeof(ViImovelUnidadeCDL))
                                  .List<ViImovelUnidadeCDL>();
        }
    }
}
