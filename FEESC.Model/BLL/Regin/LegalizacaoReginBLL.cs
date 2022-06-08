using FEESC.Framework.BLL;
using NHibernate;

namespace FEESC.Model.CDL.Regin
{
    public class LegalizacaoReginBLL : GenericBLL<LegalizacaoReginCDL>
    {
        public LegalizacaoReginCDL RetornarPorConsultadeViabilidade(string numeroConsulta)
        {
            var sql = string.Format(@"SELECT l.*
                                      FROM legalizacao_regin l
                                     INNER JOIN protocolo_regin p
                                        on p.numero = l.numero_protocolo_viabilidade
                                     INNER JOIN pedido_viabilidade_regin r
                                        on r.id_protocolo_regin = p.id
                                     INNER JOIN ca_consulta consulta
                                        on consulta.id = r.id_consulta
                                     where consulta.numero_consulta = '{0}'", numeroConsulta);

            return ExecutaSqlQueryUniqueResultEntity(sql);
        }

        public LegalizacaoReginCDL RetornarPorNumeroProtocolo(string numeroProtocolo, ISession session = null)
        {
            if (session == null)
                session = CurrentSession;

            var sql = string.Format(@"SELECT l.*
                                      FROM legalizacao_regin l
                                     INNER JOIN protocolo_regin p
                                         on p.id = l.id_protocolo_regin
                                     where p.funcao = 3 
                                     and p.numero = '{0}'", numeroProtocolo);

            var lista = session.CreateSQLQuery(sql).AddEntity(typeof(LegalizacaoReginCDL)).List<LegalizacaoReginCDL>();

            if (lista.Count > 0)
                return lista[0];
            else
                return null;

        }
    }
}