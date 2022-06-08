using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework;
using System.Collections;

namespace FEESC.Model.BLL.Siatu
{
    public class IsencaoBLL : GenericBLL<IsencaoCDL>
    {

        public IList<IsencaoCDL> SelectIsencoes(int IdImovel)
        {
            String sql = "SELECT * FROM SIATUBLU.ISENCAO WHERE ID_IMOVEL=" + IdImovel.ToString() +
                         " AND ID_ISENCAO_TIPO NOT IN (SELECT ID_ISENCAO_TIPO FROM SIATUBLU.IPTU_PARAM_CALCULO)";
            return CurrentSession.CreateSQLQuery(sql)
                .AddEntity(typeof(IsencaoCDL))
                .List<IsencaoCDL>();
        }

        public IList<IsencaoCDL> SelectIsencoesAposentado(int IdImovel)
        {
            String sql = "SELECT * FROM SIATUBLU.ISENCAO WHERE ID_IMOVEL=" + IdImovel.ToString() +
                         " AND ID_ISENCAO_TIPO IN (SELECT ID_ISENCAO_TIPO FROM SIATUBLU.IPTU_PARAM_CALCULO)";
            return CurrentSession.CreateSQLQuery(sql)
                .AddEntity(typeof(IsencaoCDL))
                .List<IsencaoCDL>();
        }

        public bool VerificarSePessoaEhIsentaDaTaxaDoAlvaraPorCmc(string cmc, int exercicio)
        {
            var sql = @"SELECT COUNT(*)
                          FROM siatublu.ISENCAO i
                         WHERE ((" + exercicio + @" BETWEEN i.exercicio_inicial AND i.exercicio_final) OR
                               (i.periodo_indeterminado = 'S' AND
                               i.exercicio_inicial <= " + exercicio + @"))
                           AND i.id_pessoa = (select id_pessoa_pj_contribuinte from siatublu.pessoa_pj_contribuinte where cmc = '" + cmc + @"')
                           AND i.id_isencao_tipo = 1";

            var resultado = Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));

            return resultado > 0;
        }

        public bool VerificarSePessoaEhIsentaDaTaxaDoAlvara(int idPessoa, int exercicio)
        {
            var sql = @"SELECT COUNT(*)
                          FROM siatublu.ISENCAO i
                         WHERE ((" + exercicio + @" BETWEEN i.exercicio_inicial AND i.exercicio_final) OR
                               (i.periodo_indeterminado = 'S' AND
                               i.exercicio_inicial <= " + exercicio + @"))
                           AND i.id_pessoa = " + idPessoa + @"
                           AND i.id_isencao_tipo = 1";

            var resultado = Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));

            return resultado > 0;
        }
        public IList<Hashtable> EnviaIsencaoJson(string IdBoletim)
        {
            String sql = @"select exercicio_inicial, exercicio_final, codigo, descricao
  from siatublu.isencao isencao
 inner join siatublu.isencao_tipo tipo
    on (isencao.id_isencao_tipo = isencao.id_isencao_tipo) where id_pessoa = " + IdBoletim;
            IQuery query = Singleton<CaConsultaAtivVisaBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            var lista = query.SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap).List<Hashtable>();
            return lista;
        }
    }
}
