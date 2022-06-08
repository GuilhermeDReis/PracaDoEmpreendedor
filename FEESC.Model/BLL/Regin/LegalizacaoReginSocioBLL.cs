using FEESC.Framework.BLL;
using NHibernate;
using System.Collections.Generic;

namespace FEESC.Model.CDL.Regin
{
    public class LegalizacaoReginSocioBLL : GenericBLL<LegalizacaoReginSocioCDL>
    {
        public IList<LegalizacaoReginSocioCDL> RetornarPorConsultadeViabilidade(string numeroConsulta)
        {
            var sql = string.Format(@" SELECT s.*
                                      FROM legalizacao_regin_socio s
                                     inner join legalizacao_regin l
                                        on l.id = s.id_legalizacao
                                     INNER JOIN protocolo_regin p
                                        on p.numero = l.numero_protocolo_viabilidade
                                     INNER JOIN pedido_viabilidade_regin r
                                        on r.id_protocolo_regin = p.id
                                     INNER JOIN ca_consulta consulta
                                        on consulta.id = r.id_consulta
                                     where consulta.numero_consulta = '{0}'", numeroConsulta);

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(LegalizacaoReginSocioCDL));
            IList<LegalizacaoReginSocioCDL> lista = query.List<LegalizacaoReginSocioCDL>();

            if (lista.Count <= 0) return null;

            return lista;
        }

        public IList<LegalizacaoReginSocioCDL> RetornarPorIdLegalizacao(int idLegalizacao)
        {
            var sql = string.Format(@"SELECT s.*
                                      FROM legalizacao_regin_socio s
                                     inner join legalizacao_regin l
                                        on l.id = s.id_legalizacao
                                     where l.id = '{0}'", idLegalizacao);

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(LegalizacaoReginSocioCDL));
            IList<LegalizacaoReginSocioCDL> lista = query.List<LegalizacaoReginSocioCDL>();

            if (lista.Count <= 0) return null;

            return lista;
        }
    }
}
