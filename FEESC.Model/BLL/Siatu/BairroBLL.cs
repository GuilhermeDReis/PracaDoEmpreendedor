using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using System.Collections;
using NHibernate.Criterion;
using System.Linq;

namespace FEESC.Model.BLL.Siatu
{
    public class BairroBLL : GenericBLL<BairroCDL>
    {
        public IList<BairroCDL> RetornaBairrosAtivos()
        {
            var sql = @"select * from siatublu.bairro where ativo = 'S'";

            return ExecutaSqlQuery(sql);
        }

        public IList<BairroCDL> getBairros()
        {
            string sql = @"SELECT B.* FROM SIATUBLU.BAIRRO B ";//WHERE B.ID_BAIRRO IN (94,95,109,110,115,116)
            ISQLQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(BairroCDL));

            IList<BairroCDL> list = query.List<BairroCDL>();

            if (list.Count > 0)
                return list;
            else
                return null;
        }

        public IList<BairroCDL> SelectDropDownList()
        {
            IList<BairroCDL> list = Select("Descricao");
            return list;
        }

        public Dictionary<int, string> SelectDropDownListWithID()
        {
            string sql = @"SELECT DESCRICAO, ID_BAIRRO AS ID FROM SIATUBLU.BAIRRO
                        WHERE ATIVO = 'S'
                        ORDER BY DESCRICAO";

            IList lista =
                this.CurrentSession.CreateSQLQuery(sql)
                .AddScalar("id", NHibernateUtil.Int32)
                .AddScalar("descricao", NHibernateUtil.String)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                .List();

            Dictionary<int, string> bairros = new Dictionary<int, string>();
            bairros.Add(9999, "Selecione");
            foreach (Hashtable reg in lista)
            {
                bairros.Add((int)reg["id"], (string)reg["descricao"]);

            }
            return bairros;
        }
        public IList<BairroCDL> getBairroLogradouros(int idLogradouro)
        {
            string sql = @"SELECT distinct *
         FROM (SELECT DISTINCT baird.*
                          FROM siatublu.quadra_face qufa, siatublu.logradouro logr,
                               siatublu.bairro baird
                         WHERE qufa.id_logradouro = logr.id_logradouro
                           AND qufa.id_bairro_direita = baird.id_bairro
                           AND baird.ativo = 'S'
                          AND logr.id_logradouro =:idLogradouro 
              UNION ALL
               SELECT DISTINCT baire.*
                          FROM siatublu.quadra_face qufa, siatublu.logradouro logr,
                               siatublu.bairro baire
                         WHERE qufa.id_logradouro = logr.id_logradouro
                           AND qufa.id_bairro_esquerda = baire.id_bairro
                           AND logr.id_logradouro =:idLogradouro 
                            AND baire.ativo = 'S')
                     ORDER BY descricao ASC";
            ISQLQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(BairroCDL));
            query.SetString("idLogradouro", idLogradouro.ToString());

            IList<BairroCDL> list = query.List<BairroCDL>();

            if (list.Count > 0)
                return list;
            else
                return null;
        }
        public IList ListaCepLogradouro(int idLogradouro, int idBairro)
        {
            string sql = @"SELECT UNIQUE cep
            FROM (SELECT DISTINCT qufa.cep_direita AS cep
                          FROM siatublu.quadra_face qufa, siatublu.logradouro logr,
                               siatublu.bairro baird
                         WHERE qufa.id_logradouro = logr.id_logradouro
                           AND qufa.id_bairro_direita = baird.id_bairro
                           AND baird.ativo = 'S'
                           AND logr.id_logradouro = :idLogradouro
                           AND baird.id_bairro = :idBairro
               UNION ALL
               SELECT DISTINCT qufa.cep_direita cep
                          FROM siatublu.quadra_face qufa,
                               siatublu.logradouro logr,
                               siatublu.bairro baire
                         WHERE qufa.id_logradouro = logr.id_logradouro
                           AND qufa.id_bairro_esquerda = baire.id_bairro
                           AND baire.ativo = 'S'
                           AND logr.id_logradouro = :idLogradouro
                           AND baire.id_bairro = :idBairro)
              ORDER BY cep ASC";

            IQuery query =
            this.CurrentSession.CreateSQLQuery(sql)
            .AddScalar("cep", NHibernateUtil.String);
            query.SetInt32("idLogradouro", idLogradouro);
            query.SetInt32("idBairro", idBairro);

            IList lista = query.List();

            return lista;
        }

        //Criado especialmente para o concurso público - James Kuehl   
        public BairroCDL RetornaBairroPorCodigo(string Codigo)
        {
            string sql = @" SELECT bair.* " +
                          "   FROM siatublu.bairro bair " +
                          "  WHERE bair.codigo = '" + Codigo.ToString() + "'";
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(BairroCDL));
            return query.UniqueResult<BairroCDL>();
        }

        public BairroCDL RetornaBairroPorDescricao(string Descricao)
        {
            /* ICriteria criteria = this.CreateCriteria();
             criteria.Add(Expression.Like("Descricao", Descricao.ToUpper() + "%"));
             BairroCDL bairro = criteria.UniqueResult<BairroCDL>();
             return bairro;*/

            string sql = @" SELECT bair.* " +
                         "  FROM siatublu.bairro bair " +
                         " WHERE bair.id_bairro = (SELECT MIN (b.id_bairro) " +
                         "                               FROM siatublu.bairro b " +
                         "                              WHERE b.descricao LIKE '%" + Descricao.ToUpper().Trim() + "') ";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(BairroCDL));
            return query.UniqueResult<BairroCDL>();
        }

        public IList<BairroCDL> GetBairrosByFiltro(string filtro, int startIndex, int endIndex)
        {
            string sql = string.Format(@"select unique * from 
                                        (select unique ID_BAIRRO, CODIGO,DESCRICAO,
                                            row_number()over(order by descricao) numeros 
                                        from siatublu.bairro m where (descricao like Upper('%{0}%'))
                                        )
                                        WHERE numeros between {1} and {2} order by descricao asc", filtro, startIndex, endIndex);
            IQuery consulta = CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(BairroCDL));
            return consulta.List<BairroCDL>();
        }

        public List<BairroSimples> SelectClasseSimples()
        {
            var sql = @"
                    select  b.id_bairro ID,
                            b.descricao DESCRICAO
                    from    siatublu.bairro b
                    order by descricao";

            var hashtable = ExecutaSqlQueryAsHashtable(sql);
            return hashtable.Select(item => new BairroSimples
            {
                Id = Convert.ToInt32(item["ID"]),
                Descricao = Convert.ToString(item["DESCRICAO"])
            }).ToList();
        }

        public class BairroSimples
        {
            public int Id { get; set; }
            public string Descricao { get; set; }
        }
    }
}
