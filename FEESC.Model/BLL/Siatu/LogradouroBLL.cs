using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using System.Collections;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Model.CDL.Cartografia;
using FEESC.Framework;
using System.Data;
using System.Linq;

namespace FEESC.Model.BLL.Siatu
{
    public class LogradouroBLL : GenericBLL<LogradouroCDL>
    {
        public IList<LogradouroCDL> GetLogradourosByFiltro(string filtro, int startIndex, int endIndex)
        {
            string sql = string.Format(@"select unique * from 
                                        (select unique ID_LOGRADOURO, CODIGO,DESCRICAO, EXTENSAO, ID_LEGISLACAO, OFICIAL, CEP,
                                            NUMERO_LEI, LEI_DATA, ID_LOGRADOURO_TIPO, ID_BAIRRO, ATIVO, ID_LOGRADOURO_PROXIMO,
                                            TIPO_PROXIMIDADE,
                                            row_number()over(order by descricao) numeros 
                                        from siatublu.logradouro m where (descricao like Upper('%{0}%'))
                                        )
                                        WHERE ativo = 'S' and numeros between {1} and {2} order by descricao asc", filtro, startIndex, endIndex);
            IQuery consulta = CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(LogradouroCDL));
            return consulta.List<LogradouroCDL>();
        }

        public IList<LogradouroCDL> GetLogadourosAtivos()
        {
            string sql = @"select * from siatublu.logradouro where ativo='S' order by descricao";
            return ExecutaSqlQuery(sql);
        }

        public Dictionary<int, string> GetLogradouroDictionary()
        {
            string sql = @"select id_logradouro id, descricao from siatublu.logradouro where ativo='S' order by descricao";

            IQuery query =
                this.CurrentSession.CreateSQLQuery(sql)
                .AddScalar("id", NHibernateUtil.Int32)
                .AddScalar("descricao", NHibernateUtil.String)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap);

            IList lista = query.List();

            Dictionary<int, string> ruas = new Dictionary<int, string>();

            foreach (Hashtable reg in lista)
            {
                ruas.Add((int)reg["id"], (string)reg["descricao"]);

            }
            return ruas;
        }

        public IList<LogradouroCDL> retornaLogradourosOficiais()
        {
            string sql = @"select * from siatublu.logradouro where ativo='S' and oficial = 'S' order by descricao";
            return ExecutaSqlQuery(sql);
        }

        public Dictionary<int, string> SelectDropDownListWithID(int idBairro)
        {
            string sql = @"SELECT UNIQUE id_logradouro as id, descricao_logradouro as descricao 
                           FROM SIATUBLU.vi_logradouro_bairro 
                           WHERE ID_BAIRRO = :pBairro                        
                           ORDER BY descricao_logradouro";

            IQuery query =
                this.CurrentSession.CreateSQLQuery(sql)
                .AddScalar("id", NHibernateUtil.Int32)
                .AddScalar("descricao", NHibernateUtil.String)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap);
            query.SetInt32("pBairro", idBairro);

            IList lista = query.List();

            Dictionary<int, string> ruas = new Dictionary<int, string>();

            foreach (Hashtable reg in lista)
            {
                ruas.Add((int)reg["id"], (string)reg["descricao"]);

            }
            return ruas;
        }

        //Criado especialmente para o concurso público - James Kuehl
        public LogradouroCDL RetornaLogradouroPorCodigo(Int32 Codigo)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Codigo", Codigo));
            LogradouroCDL logradouro = criteria.UniqueResult<LogradouroCDL>();
            return logradouro;
        }

        public LogradouroCDL retornaLogradouroPorCodigoSQLQuery(int pCodigo)
        {
            string sql = string.Format("select * from siatublu.logradouro where codigo = {0}", pCodigo.ToString());
            IList<LogradouroCDL> lista = this.ExecutaSqlQuery(sql);
            if (lista.Count > 0)
                return lista[0];
            else
                return null;
        }

        public LogradouroCDL RetornaLogradouroPorDescricao(string Descricao)
        {
            string filtraDescricao = "";

            filtraDescricao = Descricao.ToString().Trim().ToUpper().Replace("RUA", "").Replace("AV", "");
            /*ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Like("Descricao", "%" + filtraDescricao.ToUpper().Trim() + "%"));            
            LogradouroCDL logradouro = criteria.UniqueResult<LogradouroCDL>();
            return logradouro;
            */

            string sql = @" SELECT logr.* " +
                          "  FROM siatublu.logradouro logr " +
                          " WHERE logr.id_logradouro = (SELECT MIN (l.id_logradouro) " +
                          "                               FROM siatublu.logradouro l " +
                          "                              WHERE l.descricao LIKE '%" + filtraDescricao.ToUpper().Trim() + "') ";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(LogradouroCDL));
            return query.UniqueResult<LogradouroCDL>();

        }

        public bool verificaSeLogradouroEhViaArterial(int pIdLogradouro)
        {
            LogradouroCDL log = Singleton<LogradouroBLL>.Instance.SelectByKey(pIdLogradouro);
            BancoDados bd = new BancoDados(BancoDados.STR_CONEXAO_CARTOGRAFIA);
            //Hierarquia 1 = Via Arterial
            string sql = "select COD_LOG from eixos where hierarquia = 1 AND cod_log = " + log.Codigo;
            DataTable tb = bd.GetDataTable(sql);
            if (tb != null)
            {
                if (tb.Rows.Count > 0)
                {
                    bd.Close();
                    return true;
                }
                else
                {
                    bd.Close();
                    return false;
                }
            }
            else
            {
                bd.Close();
                return false;
            }
        }

        public List<LogradouroSimples> SelectClasseSimples()
        {
            var sql = @"
                    select  id_logradouro as ID, descricao as DESCRICAO
                    from    siatublu.logradouro
                    order by descricao";

            var hashtable = ExecutaSqlQueryAsHashtable(sql);
            return hashtable.Select(item => new LogradouroSimples
            {
                Id = Convert.ToInt32(item["ID"]),
                Descricao = Convert.ToString(item["DESCRICAO"])
            }).ToList();
        }

        public class LogradouroSimples
        {
            public int Id { get; set; }
            public string Descricao { get; set; }
        }
    }
}

