
using FEESC.Framework.BLL;
namespace FEESC.Model.CDL.Regin
{
    public class LegalizacaoReginContadorBLL : GenericBLL<LegalizacaoReginContadorCDL>
    {
        public LegalizacaoReginContadorCDL RetornarPorConsultadeViabilidade(string numeroConsulta)
        {
            var sql = string.Format(@" SELECT c.*
                                      FROM legalizacao_regin_contador c
                                     inner join legalizacao_regin l
                                        on l.id = c.id_legalizacao
                                     INNER JOIN protocolo_regin p
                                        on p.numero = l.numero_protocolo_viabilidade
                                     INNER JOIN pedido_viabilidade_regin r
                                        on r.id_protocolo_regin = p.id
                                     INNER JOIN ca_consulta consulta
                                        on consulta.id = r.id_consulta
                                     where consulta.numero_consulta = '{0}'", numeroConsulta);

            return ExecutaSqlQueryUniqueResultEntity(sql);
        }

        public LegalizacaoReginContadorCDL RetornarPorIdLegalizacao(int idLegalizacao)
        {
            var sql = string.Format(@" SELECT c.*
                                      FROM legalizacao_regin_contador c
                                     inner join legalizacao_regin l
                                        on l.id = c.id_legalizacao
                                     where l.id = '{0}'", idLegalizacao);

            return ExecutaSqlQueryUniqueResultEntity(sql);
        }
    }
}