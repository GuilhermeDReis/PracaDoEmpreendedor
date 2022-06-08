using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia;
using NHibernate;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework.Util.Email;

namespace FEESC.Model.BLL.Cartografia.Consultas.Geral
{
    public class AvaliacaoConsulta
    {
        #region Métodos para retornar as consultas com interferências

        public IList<CaConsultaInterferenciasCDL> retornaConsultaInterferenciaPorSituacao(int idConsulta, int idSituacao)
        {
            string sql = @"select * from CA_CONSULTA_INTERFERENCIAS
                            inner join ca_zona_interferencia zona
                                on zona.id = ca_consulta_interferencias.id_zona_interferencia
                            where id_consulta = " + idConsulta + " and ca_consulta_interferencias.id_situacao = " + idSituacao;
            IQuery query = Singleton<CaConsultaBLL>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaConsultaInterferenciasCDL));
            IList<CaConsultaInterferenciasCDL> list = query.List<CaConsultaInterferenciasCDL>();

            if (list.Count > 0)
                return list;
            else
                return null;
        }


        public IList<CaConsultaInterferenciasCDL> retornaConsultaInterferenciaPorLoteConsulta(int idImovelLote, int idConsulta, int idSecretaria)
        {
            string sql = @"select * from CA_CONSULTA_INTERFERENCIAS
                            inner join ca_zona_interferencia zona
                                on zona.id = ca_consulta_interferencias.id_zona_interferencia
                            where id_consulta = " + idConsulta +
                            " and id_imovel_lote = " + idImovelLote +
                            " and zona.id_secretaria = " + idSecretaria;

            IQuery query = Singleton<CaConsultaBLL>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaConsultaInterferenciasCDL));
            IList<CaConsultaInterferenciasCDL> list = query.List<CaConsultaInterferenciasCDL>();

            if (list.Count > 0)
                return list;
            else
                return null;
        }

        public IList<CaConsultaInterferenciasCDL> retornaConsultaInterferenciaPorLoteConsulta(int idImovelLote, int idConsulta, int idInterferencia, int idSituacaoInterferencia)
        {
            string sql = @"SELECT *
                              FROM ca_consulta_interferencias inter inner join ca_zona_interferencia zona 
                                   on ( inter.ID_ZONA_INTERFERENCIA = zona.id ) 
                             WHERE inter.id_zona_interferencia = " + idInterferencia.ToString() +
                             " AND inter.id_situacao = " + idSituacaoInterferencia.ToString() +
                             " AND inter.id_imovel_lote = " + idImovelLote.ToString() +
                             " AND inter.id_consulta = " + idConsulta;

            IQuery query = Singleton<CaConsultaBLL>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaConsultaInterferenciasCDL));
            IList<CaConsultaInterferenciasCDL> list = query.List<CaConsultaInterferenciasCDL>();

            if (list.Count > 0)
                return list;
            else
                return null;
        }


        /// <summary>
        /// Retorna as consultas que possui interferências na situação passada como parâmetro
        /// SOMENTE CONSULTAS OFICIAIS PAGAS
        /// </summary>
        /// <param name="pSituacao"></param>
        /// <returns></returns>
        public IList<int> retornaIdsConsultasInterferenciaEmAnalisePagos(FEESC.Model.CDL.Cartografia.CartografiaConstantes.SituacaoConsulta pSituacao)
        {
            string construir = @"SELECT con.ID
                                  FROM ca_consulta con
                                 INNER JOIN ca_consulta_interferencias inter
                                    ON (inter.id_consulta = con.ID)
                                 inner join siatublu.lancamento lanc
                                    on (lanc.id_lancamento = con.id_lancamento)
                                 INNER JOIN ca_situacao sit
                                    ON (inter.id_situacao = sit.ID)
                                 WHERE con.FINALIZADA = '1' " +
                                   " AND CON.id_situacao = " + (int)CartografiaConstantes.SituacaoConsulta.EmAnalise +
                                   " and lanc.id_lancamento_situacao = 2" +
                                   " and lanc.id_lancamento_situacao_motivo = 2" +
                                   " AND INTER.id_situacao =" + ((int)pSituacao).ToString();

            string estabelecer = @"SELECT con.ID
                                      FROM ca_consulta con
                                     INNER JOIN ca_sefaz sefaz
                                        ON (con.id_sefaz = sefaz.ID)
                                     inner JOIN CA_CONSULTA_INTERFERENCIAS INTER
                                        ON (INTER.ID_CONSULTA = CON.ID)
                                     INNER JOIN CA_SITUACAO SIT
                                        ON (INTER.ID_SITUACAO = SIT.ID)
                                     inner join siatublu.lancamento lanc
                                        on (lanc.id_lancamento = con.id_lancamento)
                                     WHERE lanc.id_lancamento_situacao = 2
                                       and lanc.id_lancamento_situacao_motivo = 2
                                       and INTER.id_situacao =" + ((int)pSituacao).ToString() + @" AND sefaz.id_situacao = " + ((int)CartografiaConstantes.SituacaoConsulta.Adequada).ToString() +
                                       " AND CON.id_situacao = " + (int)CartografiaConstantes.SituacaoConsulta.EmAnalise;

            string mei = @"SELECT con.ID
                              FROM ca_consulta con
                             INNER JOIN ca_sefaz sefaz
                                ON (con.id_sefaz = sefaz.ID)
                             inner JOIN CA_CONSULTA_INTERFERENCIAS INTER
                                ON (INTER.ID_CONSULTA = CON.ID)
                             inner JOIN CA_SITUACAO SIT
                                ON (INTER.ID_SITUACAO = SIT.ID)
                             WHERE con.finalizada = 1 and sefaz.id_tipo_empresa = 4
                                   and sefaz.id_situacao = 7
                                   and INTER.id_situacao =" + ((int)pSituacao).ToString() + @" AND sefaz.id_situacao = " + ((int)CartografiaConstantes.SituacaoConsulta.Adequada).ToString() +
                                   " AND CON.id_situacao = " + (int)CartografiaConstantes.SituacaoConsulta.EmAnalise;

            string sql = construir + " UNION " + estabelecer + " UNION " + mei;

            IQuery query = Singleton<ConsultaBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            IList<object> lista = query.List<object>();
            IList<int> retorno = new List<int>();

            foreach (var o in lista)
            {
                retorno.Add(int.Parse(o.ToString()));
            }

            return retorno;
        }

        /// <summary>
        /// Retorna as consultas que possui interferências na situação passada como parâmetro
        /// SOMENTE CONSULTAS OFICIAIS
        /// </summary>
        /// <param name="pSituacao"></param>
        /// <returns></returns>
        public IList<int> retornaIdsConsultasInterferenciaEmAnalise(FEESC.Model.CDL.Cartografia.CartografiaConstantes.SituacaoConsulta pSituacao)
        {
            string construir = @"SELECT con.ID
                                  FROM ca_consulta con
                                 INNER JOIN ca_consulta_interferencias inter
                                    ON (inter.id_consulta = con.ID)                                 
                                 INNER JOIN ca_situacao sit
                                    ON (inter.id_situacao = sit.ID)
                                 WHERE con.FINALIZADA = '1' " +
                                   " AND CON.id_situacao = " + (int)CartografiaConstantes.SituacaoConsulta.EmAnalise +
                                   " AND INTER.id_situacao =" + ((int)pSituacao).ToString();

            string estabelecer = @"SELECT con.ID
                                      FROM ca_consulta con
                                     INNER JOIN ca_sefaz sefaz
                                        ON (con.id_sefaz = sefaz.ID)
                                     inner JOIN CA_CONSULTA_INTERFERENCIAS INTER
                                        ON (INTER.ID_CONSULTA = CON.ID)
                                     INNER JOIN CA_SITUACAO SIT
                                        ON (INTER.ID_SITUACAO = SIT.ID)                                     
                                     WHERE CON.id_situacao = " + (int)CartografiaConstantes.SituacaoConsulta.EmAnalise + 
                                                               "and con.finalizada = 1 and INTER.id_situacao =" + 
                                                               ((int)pSituacao).ToString();


            /* Removida a necessidade de pagto da taxa, entao não tem condição especial do mei
            string mei = @"SELECT con.ID
                              FROM ca_consulta con
                             INNER JOIN ca_sefaz sefaz
                                ON (con.id_sefaz = sefaz.ID)
                             inner JOIN CA_CONSULTA_INTERFERENCIAS INTER
                                ON (INTER.ID_CONSULTA = CON.ID)
                             inner JOIN CA_SITUACAO SIT
                                ON (INTER.ID_SITUACAO = SIT.ID)
                             WHERE con.finalizada = 1 and sefaz.id_tipo_empresa = 4                                   
                                   and INTER.id_situacao =" + ((int)pSituacao).ToString() + @" AND sefaz.id_situacao = " + ((int)CartografiaConstantes.SituacaoConsulta.Adequada).ToString() +
                                   " AND CON.id_situacao = " + (int)CartografiaConstantes.SituacaoConsulta.EmAnalise;
             * */

            string sql = construir + " UNION " + estabelecer;

            IQuery query = Singleton<ConsultaBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            IList<object> lista = query.List<object>();
            IList<int> retorno = new List<int>();

            foreach (var o in lista)
            {
                retorno.Add(int.Parse(o.ToString()));
            }

            return retorno;
        }

        /// <summary>
        /// Retorna as consultas que possui interferências na situação passada como parâmetro
        /// </summary>
        /// <param name="pSituacao"></param>
        /// <returns></returns>
        public IList<int> retornaIdsConsultasInterferenciaEmAnaliseEspeculativo(FEESC.Model.CDL.Cartografia.CartografiaConstantes.SituacaoConsulta pSituacao)
        {
            string sqlInter = @"SELECT con.ID
                                  FROM ca_consulta con
                                 INNER JOIN ca_consulta_interferencias inter
                                    ON (inter.id_consulta = con.ID)                                 
                                 INNER JOIN ca_situacao sit
                                    ON (inter.id_situacao = sit.ID)
                                 WHERE INTER.id_situacao =" + ((int)pSituacao).ToString();
            string sql = sqlInter;

            IQuery query = Singleton<ConsultaBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            IList<object> lista = query.List<object>();
            IList<int> retorno = new List<int>();

            foreach (var o in lista)
            {
                retorno.Add(int.Parse(o.ToString()));
            }

            return retorno;
        }

        #endregion

        #region Métodos para avaliar as consultas

        /// <summary>
        /// Atualiza as restrições conforme avaliação
        /// </summary>
        /// <param name="IdsConsultas">Consultas as serem atualizadas</param>
        /// <param name="Adequada">Resposta da adequação</param>
        /// <param name="NomeLayer">Layer que pertence a interferência</param>
        public void AvaliaInterferencia(IList<int> interferencias, bool Adequada, string observacao, string corpoEmailCidadao)
        {
            Singleton<ConsultaBLL>.Instance.CurrentSession.Clear();
            try
            {
                if (Adequada)
                {
                    foreach (var id in interferencias)
                    {
                        CaConsultaInterferenciasCDL inter = Singleton<CaConsultaInterferenciasBLL>.Instance.SelectByKey(id);
                        inter.SituacaoInterferencia = Singleton<CaSituacaoBLL>.Instance.RetornaAdequado();
                        //Singleton<CaConsultaInterferenciasBLL>.Instance.CurrentSession.Refresh(inter.Consulta.);
                        Singleton<CaConsultaInterferenciasBLL>.Instance.Update(inter);
                        geraParecerAvaliacao(observacao, Adequada, inter);                        
                    }
                }
                else//Inadequada
                {
                    foreach (var id in interferencias)
                    {
                        CaConsultaInterferenciasCDL inter = Singleton<CaConsultaInterferenciasBLL>.Instance.SelectByKey(id);
                        inter.SituacaoInterferencia = Singleton<CaSituacaoBLL>.Instance.RetornaInadequado();
                        Singleton<CaConsultaInterferenciasBLL>.Instance.Update(inter);
                        geraParecerAvaliacao(observacao, Adequada, inter);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        private void geraParecerAvaliacao(string observacao, bool adequada, CaConsultaInterferenciasCDL inter)
        {
            if (!string.IsNullOrEmpty(observacao))
            {
                CaConsultaInterParecerCDL parecer = new CaConsultaInterParecerCDL();
                parecer.Aprovado = adequada;
                parecer.ConsultaInterferencia = inter;
                parecer.Parecer = observacao;
                Singleton<CaConsultaInterParecerBLL>.Instance.Insert(parecer);
            }
        }

        #endregion
    }
}
