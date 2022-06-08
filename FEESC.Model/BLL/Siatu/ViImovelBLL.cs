namespace FEESC.Model.BLL.Siatu
{
    using System.Linq;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL.Siatu;
    using NHibernate;
    using NHibernate.Criterion;
    using NHibernate.Engine;
    using System.Collections;
    using NHibernate.Transform;
    using FEESC.Framework.DAL;
    using FEESC.Framework;
    using FEESC.Model.CDL.Cartografia;
    using System.Data;
    using FEESC.Model.BLL.Cartografia;
    using System.Data.OracleClient;
    using FEESC.Model.CDL.Faema;
    using FEESC.Model.BLL.Faema;

    public class ViImovelBLL : GenericBLL<ViImovelCDL>
    {
        public List<int> RetornaIdsImoveisPorIdConsulta(int idConsulta)
        {
            var sql = @"select distinct i.id_imovel
                          from ca_consulta_localizacao l
                         inner join ca_consulta_imovel_unidade ciu
                            on ciu.id_consulta_localizacao = l.id
                         inner join siatublu.imovel_unidade iu
                            on iu.id_imovel_unidade = ciu.id_imovel_unidade
                         inner join siatublu.imovel i
                            on i.id_imovel = iu.id_imovel
                         where l.id = (select id_localizacao from ca_consulta where id = " + idConsulta + ")";

            var listIds = ExecutaSqlQueryAsHashtable(sql);

            var listIdsParaRetorno = new List<int>();

            if (listIds != null)
                for (int i = 0; i < listIds.Count; i++)
                    listIdsParaRetorno.Add(Convert.ToInt32(listIds[i]["ID_IMOVEL"].ToString()));

            return listIdsParaRetorno;
        }

        public string RetornaImoveisSIATU()
        {
            String SQLquery = @"
                        WITH UNIDADE AS (
                               SELECT IU.ID_IMOVEL_UNIDADE,
                               IMV.ID_LOTE,
                               IMV.ID_IMOVEL,
                               IMV.INSCRICAO_CADASTRAL,
                               IMV.NUMERO_CADASTRO,
                               IMV.UNIDADE,
                               IMV.NUMERO_UNIDADES_AVALIACAO,
                               IMV.ID_ENDERECO_FISICO,
                               B.DESCRICAO BAIRRO,
                               L.DESCRICAO LOGRADOURO,
                               END.CEP,
                               END.NUMERO,
                               END.COMPLEMENTO,
                               PESS.CPF_CNPJ CPF_CNPJ_PROP_DIREITO,
                               PESS.NOME NOME_PROPRIETARIO,
                               LT.ID_ZONA_FISCAL_SETOR,
                               LT.AREA,
                               LT.AREA_CARTOGRAFIA,
                               IU.ANO_CONSTRUCAO,
                               IU.ANO_CADASTRO,
                               IU.AREA_REAL,
                               IU.PONTUACAO,
                               IT.DESCRICAO AS TIPOLOGIA,
                               TU.DESCRICAO TIPO_USO,
                               PA.DESCRICAO PADRA_ACABAMENTO,
                               IST.DESCRICAO STATUS_UNIDADE,
                               IU.AREA_TRIBUTAVEL,
                               IU.PAV_LOCALIZACAO_UNID,
                               CASE
                                 WHEN IU.SITUACAO_AVALIACAO = 1 THEN
                                  'Frente'
                                 WHEN IU.SITUACAO_AVALIACAO = 2 THEN
                                  'Fundos'
                                 WHEN IU.SITUACAO_AVALIACAO = 3 THEN
                                  'Sup. de frente'
                                 WHEN IU.SITUACAO_AVALIACAO = 4 THEN
                                  'Sup. de fundos'
                                 WHEN IU.SITUACAO_AVALIACAO = 5 THEN
                                  'Sobreloja'
                                 WHEN IU.SITUACAO_AVALIACAO = 6 THEN
                                  'Subsolo'
                                 WHEN IU.SITUACAO_AVALIACAO = 7 THEN
                                  'Galeria'
                                 ELSE
                                  'Não cadastrado'
                               END SITUACAO,
                               CASE
                                 WHEN IU.ESTADO_CONSERVACAO = 1 THEN
                                  'Otima'
                                 WHEN IU.ESTADO_CONSERVACAO = 2 THEN
                                  'Regular'
                                 WHEN IU.ESTADO_CONSERVACAO = 3 THEN
                                  'Precária'
                                 ELSE
                                  'Não cadastrado'
                               END ESTADO_CONSERVACAO,
                               CASE
                                 WHEN IU.DISPOSICAO = 1 THEN
                                  'Isolada'
                                 WHEN IU.DISPOSICAO = 2 THEN
                                  'Conjugada'
                                 WHEN IU.DISPOSICAO = 3 THEN
                                  'Germinada'
                                 ELSE
                                  'Não cadastrado'
                               END DISPOSICAO,
                               CASE
                                 WHEN IU.LOCALIZACAO_UNIDADE_LOTE = 1 THEN
                                  'Alinhada'
                                 WHEN IU.DISPOSICAO = 2 THEN
                                  'Recuada'
                                 ELSE
                                  'Não cadastrado'
                               END LOCALIZACAO_UNIDADE,
       
                               CASE
                                 WHEN IU.REGIME_UTILIZACAO = 1 THEN
                                  'Próprio'
                                 WHEN IU.REGIME_UTILIZACAO = 2 THEN
                                  'Cedido'
                                 WHEN IU.REGIME_UTILIZACAO = 2 THEN
                                  'Alugado'
                                 ELSE
                                  'Não cadastrado'
                               END REGIME_UTILIZACAO
                                                
                          FROM SIATUBLU.IMOVEL IMV
                         INNER JOIN SIATUBLU.ENDERECO END
                            ON END.ID_ENDERECO = IMV.ID_ENDERECO_FISICO
                         INNER JOIN SIATUBLU.BAIRRO B
                            ON B.ID_BAIRRO = END.ID_BAIRRO
                         INNER JOIN SIATUBLU.LOGRADOURO L
                            ON L.ID_LOGRADOURO = END.ID_LOGRADOURO
                         INNER JOIN SIATUBLU.PESSOA PESS
                            ON PESS.ID_PESSOA = IMV.ID_PESSOA_PROPRIET_DIREITO
                         INNER JOIN SIATUBLU.LOTE LT
                            ON LT.ID_LOTE = IMV.ID_LOTE
                         INNER JOIN SIATUBLU.IMOVEL_UNIDADE IU
                            ON IU.ID_IMOVEL = IMV.ID_IMOVEL
                         INNER JOIN SIATUBLU.IMOVEL_TIPOLOGIA IT
                            ON IT.ID_IMOVEL_TIPOLOGIA = IU.ID_IMOVEL_TIPOLOGIA
                         INNER JOIN SIATUBLU.IMOVEL_TIPO_USO TU
                            ON TU.ID_IMOVEL_TIPO_USO = IU.ID_IMOVEL_TIPO_USO
                         INNER JOIN SIATUBLU.IMOVEL_PADRAO_ACAB PA
                            ON PA.ID_IMOVEL_PADRAO_ACAB = IU.ID_IMOVEL_PADRAO_ACAB
                         INNER JOIN SIATUBLU.IMOVEL_STATUS IST
                            ON IST.ID_IMOVEL_STATUS = IU.ID_IMOVEL_STATUS

                         WHERE IMV.ATIVO = 'S'
                         AND IMV.NUMERO_CADASTRO IS NOT NULL
                         AND imv.unidade <> '000'
                         ORDER BY IMV.ID_LOTE DESC, IMV.INSCRICAO_CADASTRAL)
                         
                        SELECT U.*,
                           NVL((select SIATUBLU.PK_SIATU.TO_REAL(LIU.VALOR_IMPOSTO_UNIDADE, L.DATA_EMISSAO) 
                                                           from SIATUBLU.LANCAMENTO L ,  
                                                           SIATUBLU.LANC_IMAGEM_IMOB LI,
                                                           SIATUBLU.LANC_IMG_IMOB_UNIDADE LIU                                   
                                                         WHERE 
                                                         LI.ID_LANCAMENTO = L.ID_LANCAMENTO 
                                                         AND LI.EXERCICIO = L.EXERCICIO
                                                         AND LIU.ID_LANC_IMAGEM_IMOB = LI.ID_LANC_IMAGEM_IMOB
                                                         AND LIU.ID_IMOVEL_UNIDADE = U.ID_IMOVEL_UNIDADE 
                                                         AND l.id_lancamento = (select MAX(L1.ID_LANCAMENTO) 
                                                                            FROM SIATUBLU.LANCAMENTO L1
                                                                            WHERE 
                                                                            L1.ID_LANCAMENTO_SITUACAO_MOTIVO IN(1,2)
                                                                            AND L1.EXERCICIO =  EXTRACT(YEAR FROM sysdate)
                                                                            AND L1.ID_TRIBUTO = 1
                                                                            AND L1.ID_IMOVEL = U.ID_IMOVEL)),0) VALOR_IPTU,
        
                           NVL((select SIATUBLU.PK_SIATU.TO_REAL(LIU.VALOR_VENAL, L.DATA_EMISSAO) 
                                                          from SIATUBLU.LANCAMENTO L ,  
                                                           SIATUBLU.LANC_IMAGEM_IMOB LI,
                                                           SIATUBLU.LANC_IMG_IMOB_UNIDADE LIU                                   
                                                         WHERE 
                                                         LI.ID_LANCAMENTO = L.ID_LANCAMENTO 
                                                         AND LI.EXERCICIO = L.EXERCICIO
                                                         AND LIU.ID_LANC_IMAGEM_IMOB = LI.ID_LANC_IMAGEM_IMOB
                                                         AND LIU.ID_IMOVEL_UNIDADE = U.ID_IMOVEL_UNIDADE 
                                                         AND lI.id_lancamento = (select MAX(L1.ID_LANCAMENTO) 
                                                                            FROM SIATUBLU.LANCAMENTO L1
                                                                            WHERE 
                                                                            L1.ID_LANCAMENTO_SITUACAO_MOTIVO IN(1,2)
                                                                            AND L1.EXERCICIO =  EXTRACT(YEAR FROM sysdate)
                                                                            AND L1.ID_TRIBUTO = 1
                                                                            AND L1.ID_IMOVEL = U.ID_IMOVEL)),0) VALOR_VENAL_UNIDADE
                                                                             FROM UNIDADE u ";

            return SQLquery;
        }
        /// <summary>
        /// Exceto os Inativo 
        /// </summary>
        /// <param name="pnumCadastro"></param>
        /// <returns></returns>
        public int RetornaIdImovelNumCadastro(string pnumCadastro)
        {
            String SQLquery = @"select nvl(i.id_imovel,0) id_imovel from siatublu.imovel i where I.ID_IMOVEL_STATUS <> 4 AND i.numero_cadastro= " + pnumCadastro.Trim();
            IQuery query = CurrentSession.CreateSQLQuery(SQLquery);
            Object retorno = query.UniqueResult();
            Int32 id_imovel = Convert.ToInt32(retorno);
            return id_imovel;
        }

        public ViImovelCDL RetornaPeloId(int id)
        {
            string sql = "SELECT * FROM SIATUBLU.VI_IMOVEL WHERE ID_IMOVEL = " + id.ToString();
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
            return query.UniqueResult<ViImovelCDL>();
        }

        public IList<ViImovelCDL> SelectImvAtivoByInscCadastral(string inscCadastral)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("InscCadastralPesquisa", inscCadastral));
            criteria.Add(Expression.Eq("Ativo", "SIM"));
            IList<ViImovelCDL> list = criteria.List<ViImovelCDL>();
            if (list.Count == 1)
                return list;
            else
                throw new Exception("Inscrição cadastral com dois imóveis ativo. Contactar a Praça do Cidadão.");
        }

        public IList<ViImovelCDL> SelectImvByInscCadastral(string inscCadastral)
        {
            try
            {
                String SQLquery = @" select v.* from siatublu.VI_IMOVEL v
                                     where v.INSC_CADASTRAL_PESQUISA = " + inscCadastral.Trim();
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                if (lista != null && lista.Count > 0)
                    return lista;
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }
        /// <summary>
        /// Retorna todos os imoveis do lote
        /// </summary>
        /// <param name="idLote"></param>
        /// <returns></returns>
        public IList<ViImovelCDL> GetImovelByLote(string idLote)
        {
            try
            {
                String SQLquery = @" select * from SIATUBLU.vi_imovel where id_lote = " + idLote.Trim();
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                if (lista.Count > 0)
                    return lista;
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }

        public ViImovelCDL GetImovelLicencaFAEMA(int idGnProcesso)
        {
            GnProcessoCDL proc = Singleton<GnProcessoBLL>.Instance.SelectByKey(idGnProcesso);
            if (proc == null)
            {
                return null;
            }

            if (proc.Imoveis != null && proc.Imoveis.Count > 0)
            {
                return proc.Imoveis[0].Imovel;
            }

            if (proc.IdimovelSiatu.HasValue)
            {
                return SelectImvByIdImovel(proc.IdimovelSiatu.ToString());
            }
            return null;
        }

        public ViImovelCDL SelectImvNumCadastro(string pNumCadastro)
        {
            try
            {
                String SQLquery = @" select v.* from siatublu.VI_IMOVEL v
                                     where v.numero_cadastro = " + pNumCadastro.Trim();
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                if (lista != null && lista.Count > 0)
                    return lista[0];
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }


        public ViImovelCDL SelectImvByIdImovel(string idImovel)
        {
            try
            {
                String SQLquery = @" select v.* from siatublu.VI_IMOVEL v
                                     where v.id_imovel = " + idImovel.Trim();
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                if (lista.Count > 0)
                    return lista[0];
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }


        /// <summary>
        /// Seleciona todas as unidades de um imovel passando a Inscrição Cadastral (0.0.00.0000.0000) 
        /// Método criado para ser usado no sistema CARTOGRAFIA. Diego Paulin
        /// </summary>
        /// <param name="iq">campo Trdsiq, separado por - e sem zeros a esquerda nos números</param>
        /// <returns></returns>
        public ViImovelCDL SelecionaImovelPorIC(string InscricaoCadastral)
        {
            string ic = InscricaoCadastral.Replace(".", string.Empty);
            try
            {
                //Retorna o primeiro imóvel ativo do lote passado pelo IC em questão
                String SQLquery = @" select v.* from siatublu.VI_IMOVEL v
                                     where v.ativo = 'SIM' AND v.INSC_CADASTRAL_PESQUISA like '" + ic.Trim() + "%'";
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                if (lista.Count > 0)
                    return lista[0];
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }

        public ViImovelCDL SelecionaImovelLotePorIcCartografia(string InscricaoCadastral)
        {
            string ic = InscricaoCadastral.Replace(".", string.Empty);
            try
            {
                //Retorna o primeiro imóvel ativo do lote passado pelo IC em questão
                String SQLquery = @" select v.* from siatublu.VI_IMOVEL v
                                     where v.ativo = 'SIM' AND v.INSC_CADASTRAL_PESQUISA like '" + ic.Trim() + "%'";
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                if (lista.Count > 0)
                {
                    IList<ViImovelCDL> l = lista.Where(x => x.Unidade == "000").ToList<ViImovelCDL>();
                    if (l.Count > 0)
                        return l[0];
                    else
                        return null;
                }
                else
                    return null;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }

        /// <summary>
        /// Seleciona todas as unidades de um imovel passando a Inscrição Cadastral (0.0.00.0000.0000.000) 
        /// Método criado para ser usado no sistema CARTOGRAFIA. 
        /// Traz a unidade 000 (Lote)
        /// </summary>
        /// <param name="iq">campo Trdsiq, separado por - e sem zeros a esquerda nos números</param>
        /// <returns></returns>
        public ViImovelCDL SelecionaImovelLotePorIC(string InscricaoCadastral)
        {
            string ic = InscricaoCadastral.Replace(".", string.Empty);
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("InscCadastralPesquisa", ic));
            criteria.Add(Expression.Eq("Ativo", "SIM"));
            criteria.Add(Expression.Eq("Unidade", "000"));
            ViImovelCDL retorno = criteria.UniqueResult<ViImovelCDL>();
            return retorno;
        }

        /// <summary>
        /// Retorna UM imóvel do lote conforme o endereço informado pelo usuário
        /// Estem método é valido para a consulta para estabelecer, aonde 
        /// existe um imóvel no lote, portante, possui número de parede.
        /// Método usado no sistema CARTOGRAFIA. Diego Paulin
        /// </summary>
        /// <param name="idLogradouro"></param>
        /// <param name="numero"></param>
        /// <returns></returns>
        public ViImovelCDL RetornaImovelporEndereco(int idLogradouro, string numero)
        {
            string sql = @"SELECT imov.*
                             FROM siatublu.endereco ende INNER JOIN siatublu.vi_imovel imov
                                  ON (imov.id_endereco_fisico = ende.id_endereco)
                            WHERE ende.ID_LOGRADOURO = :pIdLog and ende.NUMERO = :pNumero and imov.ATIVO = 'SIM'";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
            query.SetInt32("pIdLog", idLogradouro);
            query.SetString("pNumero", numero);
            try
            {
                IList<ViImovelCDL> Imovel = query.List<ViImovelCDL>();
                if (Imovel != null)
                {
                    if (Imovel.Count > 0)
                        return Imovel[0];
                    else
                        throw new Exception("Não há imóveis neste lote.");
                }
                else
                    throw new Exception("Não há imóveis neste lote.");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public ViImovelCDL SelectByTRDSIQ(int Trdsiq)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Trdsiq", Trdsiq));
            IList<ViImovelCDL> list = criteria.List<ViImovelCDL>();
            if (list.Count > 0)
                return list[0];
            else
                return null;
        }

        /// <summary>
        /// Usado na cartografia. Diego Paulin
        /// </summary>
        /// <param name="Trdsiq"></param>
        /// <returns></returns>
        public IList<ViImovelCDL> SelectByTRDSIQ(string Trdsiq)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Trdsiq", Trdsiq));
            IList<ViImovelCDL> list = criteria.List<ViImovelCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;
        }


        public ViImovelCDL SelectImovelByIq(string iq)
        {
            string unidade = "000";
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Trdsiq", iq));
            criteria.Add(Expression.Eq("Unidade", unidade));
            IList<ViImovelCDL> list = criteria.List<ViImovelCDL>();
            if (list.Count > 0)
                return list[0];
            else
                return null;
        }

        public IList<ViImovelCDL> SelectImovelUnidadeByIdLote(int idIdLote)
        {

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("IdLote", idIdLote));
            criteria.Add(Expression.Not(Expression.Eq("Unidade", "000")));
            criteria.Add(Expression.Eq("Ativo", "SIM"));
            criteria.AddOrder(Order.Asc("Unidade"));
            return criteria.List<ViImovelCDL>();
        }

        public IList<ViImovelCDL> SelectImovelUnidadeByIdLoteCartografia(int idIdLote)
        {
            string sql = "select * from siatublu.vi_imovel where ID_LOTE = " + idIdLote.ToString() +
                         " and unidade <> '000' and ativo = 'SIM' order by unidade";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
            IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
            return lista;
        }

        public IList<ViImovelCDL> SelectByProprietario(string nomeProprietario, string bairro)
        {
            if (nomeProprietario != null)
            {
                ICriteria criteria = this.CreateCriteria();
                if (string.IsNullOrEmpty(bairro))
                    criteria.Add(Expression.Like("ProprietarioDireito", "%" + nomeProprietario.ToUpper() + "%"));
                else
                    criteria.Add(Expression.Or(
                        Expression.Like("ProprietarioDireito", "%" + nomeProprietario.ToUpper() + "%"),
                        Expression.Eq("BairroImovel", "%" + bairro.ToUpper() + "%")));
                criteria.Add(Expression.Not(Expression.Eq("Unidade", "000")));
                criteria.AddOrder(Order.Asc("ProprietarioDireito"));
                criteria.AddOrder(Order.Asc("LogradouroImovel"));
                return criteria.List<ViImovelCDL>();
            }
            return null;
        }

        public IList<ViImovelCDL> SelectByProprietario(string nomeProprietario)
        {
            if (nomeProprietario != null)
            {
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Like("ProprietarioDireito", "%" + nomeProprietario.ToUpper() + "%"));
                criteria.Add(Expression.Not(Expression.Eq("Unidade", "000")));
                criteria.AddOrder(Order.Asc("ProprietarioDireito"));
                criteria.AddOrder(Order.Asc("LogradouroImovel"));
                return criteria.List<ViImovelCDL>();
            }
            return null;
        }

        public IList<ViImovelCDL> SelectImovelByIdImovel(int idImovel)
        {
            if (idImovel > 0)
            {
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Eq("Id", idImovel));
                criteria.Add(Expression.Not(Expression.Eq("Unidade", "000")));
                criteria.AddOrder(Order.Asc("ProprietarioDireito"));
                criteria.AddOrder(Order.Asc("LogradouroImovel"));
                return criteria.List<ViImovelCDL>();
            }
            return null;
        }

        public IList<ViImovelCDL> SelectImovelIdImovel(int idImovel)
        {
            if (idImovel > 0)
            {
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Eq("Id", idImovel));
                criteria.AddOrder(Order.Asc("ProprietarioDireito"));
                criteria.AddOrder(Order.Asc("LogradouroImovel"));
                return criteria.List<ViImovelCDL>();
            }
            return null;
        }


        public ViImovelCDL SelectByNumeroCadastro(int NumeroCadastro)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("NumeroCadastro", NumeroCadastro));
            IList<ViImovelCDL> list = criteria.List<ViImovelCDL>();
            if (list != null && list.Count > 0)
                return list[0];
            else
                return null;
        }

        public bool ImovelExiste(int NumeroCadastro)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("NumeroCadastro", NumeroCadastro));
            IList<ViImovelCDL> list = criteria.List<ViImovelCDL>();
            if (list.Count > 0)
                return true;
            else
                return false;
        }

        public bool ImovelComDebitos(int NumeroCadastro)
        {

            IList lista = CurrentSession.GetNamedQuery("SqlQueryLancamentoImovel")
                                            .SetInt64("id_imovel", NumeroCadastro)
                                            .SetResultTransformer(Transformers.AliasToEntityMap)
                                            .List();
            if (lista.Count > 0)
                return true;
            else
                return false;
        }
        public String GeraTextoCertidao(int IdPessoa, int IdImovel, out String TipoCertidao)
        {

            IList lista = CurrentSession.GetNamedQuery("SqlQueryLancamentos")
                                            .SetInt64("id_pessoa", IdPessoa)
                                            .SetInt64("id_imovel", IdImovel)
                                            .SetResultTransformer(Transformers.AliasToEntityMap)
                                            .List();

            if (lista.Count == 0)
            {
                TipoCertidao = "Certidão Negativa de Débito";
                return "Certificamos, nos termos do artigo 205 do Código Tributário Nacional (CTN-Lei n.°5.172, de 25.10.1966), que inexiste débito impeditivo para a expedição desta Certidão em nome do contribuinte acima identificado.";
            }
            else
            {
                String sRetorno;
                bool ParcelaVencida = false;
                foreach (Hashtable reg in lista)
                {
                    if (DateTime.Compare((DateTime)reg["DATA_VENCIMENTO"], DateTime.Today) < 0)
                        ParcelaVencida = true;
                }

                if (ParcelaVencida)
                {
                    TipoCertidao = "Certidão Positiva de Débito";
                    sRetorno = "Certificamos que, em nome e/ou endereço do contribuinte supra, consta(m) o(s) seguinte(s) débito(s), exclusivamente no que se refere aos imóveis relacionados abaixo.";
                }
                else
                {
                    TipoCertidao = "Certidão Positiva de Débito com efeito de Negativa";
                    sRetorno = "Certificamos, nos termos do artigo 206 do Código Tributário Nacional (CTN-Lei n.°5.172, de 25.10.1966), que em nome e/ou endereço do contribuinte supra, e respectivo(s) cadastro(s) abaixo descrito(s), consta a existência de débito, não vencido, a seguir relacionado(s).";
                }

                sRetorno = sRetorno + "\n\n";
                int IdLancamento = 0;
                foreach (Hashtable reg in lista)
                {
                    if (int.Parse(reg["ID_LANCAMENTO"].ToString()) != IdLancamento)
                    {
                        sRetorno = sRetorno + "Exercício: " + reg["EXERCICIO"].ToString() + "     Tributo: " + reg["SIGLA"].ToString() + "\n";
                        IdLancamento = int.Parse(reg["ID_LANCAMENTO"].ToString());
                    }
                }
                return sRetorno;
            }
        }

        /// <summary>
        /// Pesquisa de imóvel 
        /// </summary>
        /// <param name="cpf_cnpj"></param>
        /// <param name="bairro"></param>
        /// <param name="logradouro"></param>
        /// <param name="numero"></param>
        /// <param name="cep"></param>
        /// <returns></returns>
        public IList<ViImovelCDL> PesquisaImovel(string cpf_cnpj, string numeroCadastro, string inscricaoCadastral,
                                    string bairro, string logradouro, string numeroInicial, string numeroFinal, string cep, bool somenteTerreno = false)
        {
            return PesquisaImovelInterna(cpf_cnpj, numeroCadastro, inscricaoCadastral,
                                         bairro, logradouro, numeroInicial, numeroFinal, cep, somenteTerreno);
        }

        public IList<ViImovelCDL> PesquisaImovel(int idpessoa)
        {
            return PesquisaImovelAlvara(idpessoa);
        }

        public IList<ViImovelCDL> PesquisaImovelTerreno(string cpf_cnpj, string numeroCadastro, string inscricaoCadastral,
                                    int idBairro, int idLogradouro, string numeroInicial, string numeroFinal, string cep,
                                    bool somenteTerreno)
        {
            return PesquisaImovel(cpf_cnpj, numeroCadastro, inscricaoCadastral,
                                         idBairro, idLogradouro, numeroInicial, numeroFinal, cep, somenteTerreno);
        }

        //DJS
        public IList<ViImovelCDL> PesquisaImovelTerreno(string cpf_cnpj, string numeroCadastro, string inscricaoCadastral,
                                    int idBairro, int idLogradouro, string numeroInicial, string numeroFinal, string cep,
                                    bool somenteTerreno, string ic)
        {
            return PesquisaImovel(cpf_cnpj, numeroCadastro, inscricaoCadastral,
                                         idBairro, idLogradouro, numeroInicial, numeroFinal, cep, somenteTerreno, ic);
        }

        //DJS
        private IList<ViImovelCDL> PesquisaImovel(string cpf_cnpj, string numeroCadastro, string inscricaoCadastral,
                                    int idBairro, int idlogradouro, string numeroInicial, string numeroFinal, string cep,
                                    bool somenteTerreno, string ic)
        {
            string msg = "";
            try
            {
                String SQLquery = @"  SELECT imov.*
                                  FROM siatublu.imovel_proprietario imopro,
                                       siatublu.VI_IMOVEL imov, siatublu.IMOVEL i, siatublu.pessoa pes
                                 WHERE imopro.id_imovel = imov.id_imovel
                                   AND imov.id_imovel = i.id_imovel
                                   AND i.numero_cadastro > 0
                                   AND i.ATIVO = 'S' 
                                   AND imopro.ID_PESSOA = pes.ID_PESSOA ";

                if (!string.IsNullOrEmpty(cpf_cnpj))
                    SQLquery += " and pes.CPF_CNPJ = '" + cpf_cnpj + "'";
                if (!string.IsNullOrEmpty(numeroCadastro))
                    SQLquery += " and i.NUMERO_CADASTRO = " + numeroCadastro;
                if (!string.IsNullOrEmpty(inscricaoCadastral) && inscricaoCadastral != "_._.__.____.____.___")
                    SQLquery += " and i.INSCRICAO_CADASTRAL = '" + inscricaoCadastral.Replace(".", "") + "'";
                if (idBairro > 0)
                    SQLquery += " and imov.id_bairro_imovel = " + idBairro;
                if (idlogradouro > 0)
                    SQLquery += " and imov.id_logradouro_imovel = " + idlogradouro;
                if (!string.IsNullOrEmpty(cep) && cep != "_____-___")
                    SQLquery += " and imov.CEP_IMOVEL = '" + cep + "'";

                if (!string.IsNullOrEmpty(ic))
                    SQLquery += " AND imov.trdsiq = '" + ic + "'";

                if (!string.IsNullOrEmpty(numeroInicial) && !string.IsNullOrEmpty(numeroFinal))
                    SQLquery += " and imov.NUMERO_IMOVEL BETWEEN " + numeroInicial + " AND " + numeroFinal;
                else if (!string.IsNullOrEmpty(numeroInicial))
                    SQLquery += " and imov.NUMERO_IMOVEL = " + numeroInicial;
                else if (!string.IsNullOrEmpty(numeroFinal))
                    SQLquery += " and imov.NUMERO_IMOVEL = " + numeroFinal;
                else if (somenteTerreno)
                    SQLquery += " and imov.UNIDADE = 000 ";

                SQLquery += " ORDER BY i.INSCRICAO_CADASTRAL ";
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                return lista;
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(string.Concat(msg, ",", e.InnerException.Message.ToString()));
                else
                    throw new Exception(string.Concat(msg, ",", e.Message.ToString()));
            }
        }

        private IList<ViImovelCDL> PesquisaImovel(string cpf_cnpj, string numeroCadastro, string inscricaoCadastral,
                                    int idBairro, int idlogradouro, string numeroInicial, string numeroFinal, string cep,
                                    bool somenteTerreno)
        {
            string msg = "";
            try
            {
                String SQLquery = @"  SELECT imov.*
                                  FROM siatublu.imovel_proprietario imopro,
                                       siatublu.VI_IMOVEL imov, siatublu.IMOVEL i, siatublu.pessoa pes
                                 WHERE imopro.id_imovel = imov.id_imovel
                                   AND imov.id_imovel = i.id_imovel
                                   AND i.numero_cadastro > 0
                                   AND i.ATIVO = 'S' 
                                   AND imopro.ID_PESSOA = pes.ID_PESSOA ";


                if (!string.IsNullOrEmpty(cpf_cnpj))
                    SQLquery += " and pes.CPF_CNPJ = '" + cpf_cnpj + "'";
                if (!string.IsNullOrEmpty(numeroCadastro))
                    SQLquery += " and i.NUMERO_CADASTRO = " + numeroCadastro;
                if (!string.IsNullOrEmpty(inscricaoCadastral) && inscricaoCadastral != "_._.__.____.____.___")
                    SQLquery += " and i.INSCRICAO_CADASTRAL = '" + inscricaoCadastral.Replace(".", "") + "'";
                if (idBairro > 0)
                    SQLquery += " and imov.id_bairro_imovel = " + idBairro;
                if (idlogradouro > 0)
                    SQLquery += " and imov.id_logradouro_imovel = " + idlogradouro;
                if (!string.IsNullOrEmpty(cep) && cep != "_____-___")
                    SQLquery += " and imov.CEP_IMOVEL = '" + cep + "'";

                if (!string.IsNullOrEmpty(numeroInicial) && !string.IsNullOrEmpty(numeroFinal))
                    SQLquery += " and imov.NUMERO_IMOVEL BETWEEN " + numeroInicial + " AND " + numeroFinal;
                else if (!string.IsNullOrEmpty(numeroInicial))
                    SQLquery += " and imov.NUMERO_IMOVEL = " + numeroInicial;
                else if (!string.IsNullOrEmpty(numeroFinal))
                    SQLquery += " and imov.NUMERO_IMOVEL = " + numeroFinal;
                else if (somenteTerreno)
                    SQLquery += " and imov.UNIDADE = 000 ";

                SQLquery += " ORDER BY i.INSCRICAO_CADASTRAL ";
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                return lista;
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(string.Concat(msg, ",", e.InnerException.Message.ToString()));
                else
                    throw new Exception(string.Concat(msg, ",", e.Message.ToString()));
            }
        }

        private IList<ViImovelCDL> PesquisaImovelInterna(string cpf_cnpj, string numeroCadastro, string inscricaoCadastral,
                                    string bairro, string logradouro, string numeroInicial, string numeroFinal, string cep, bool somenteTerreno)
        {
            string msg = "";
            try
            {
                String SQLquery = @"  SELECT imov.*
                                  FROM siatublu.imovel_proprietario imopro,
                                       siatublu.VI_IMOVEL imov, siatublu.IMOVEL i, siatublu.pessoa pes
                                 WHERE                                                                       
                                   IMOPRO.PRINCIPAL='S'
                                   AND imopro.ID_PESSOA = pes.ID_PESSOA
                                   AND imopro.id_imovel = imov.id_imovel
                                   AND imov.id_imovel = i.id_imovel
                                   AND i.numero_cadastro > 0                                   
                                   AND i.ATIVO = 'S' ";


                if (!string.IsNullOrEmpty(cpf_cnpj))
                    SQLquery += " and pes.CPF_CNPJ = '" + cpf_cnpj + "'";
                if (!string.IsNullOrEmpty(numeroCadastro))
                    SQLquery += " and i.NUMERO_CADASTRO = " + numeroCadastro;
                if (!string.IsNullOrEmpty(inscricaoCadastral) && inscricaoCadastral != "_._.__.____.____.___")
                    SQLquery += " and i.INSCRICAO_CADASTRAL like '" + inscricaoCadastral.Replace(".", "") + "%'";
                if (!string.IsNullOrEmpty(bairro))
                    SQLquery += " and imov.BAIRRO_IMOVEL LIKE '%" + bairro + "%'";
                if ((!string.IsNullOrEmpty(logradouro)) && logradouro != "SELECIONE")
                    SQLquery += " and imov.LOGRADOURO_IMOVEL like  '%" + logradouro.Replace("'", "''") + "%'";
                if (!string.IsNullOrEmpty(cep) && cep != "_____-___")
                    SQLquery += " and imov.CEP_IMOVEL = '" + cep + "'";
                if (!string.IsNullOrEmpty(numeroInicial) && !string.IsNullOrEmpty(numeroFinal))
                    SQLquery += " and imov.NUMERO_IMOVEL BETWEEN " + numeroInicial + " AND " + numeroFinal;
                else if (!string.IsNullOrEmpty(numeroInicial))
                    SQLquery += " and imov.NUMERO_IMOVEL = " + numeroInicial;
                else if (!string.IsNullOrEmpty(numeroFinal))
                    SQLquery += " and imov.NUMERO_IMOVEL = " + numeroFinal;
                else if (somenteTerreno)
                    SQLquery += " and imov.UNIDADE = 000 ";

                SQLquery += " ORDER BY i.INSCRICAO_CADASTRAL ";
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                return lista;
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(string.Concat(msg, ",", e.InnerException.Message.ToString()));
                else
                    throw new Exception(string.Concat(msg, ",", e.Message.ToString()));
            }
        }

        private IList<ViImovelCDL> PesquisaImovelAlvara(int idpessoa)
        {
            string msg = "";
            IList<ViImovelCDL> listaimovel = new List<ViImovelCDL>();
            try
            {
                String SQLquery = @" select distinct imov.*
                                      FROM siatublu.pessoa_pj_imovel pji,
                                           siatublu.vi_imovel imov,
                                           siatublu.imovel i,
                                           siatublu.pessoa pes
                                     WHERE pji.id_imovel = imov.id_imovel
                                       AND imov.id_imovel = i.id_imovel
                                       AND i.numero_cadastro > 0 
                                       AND i.ativo = 'S'
                                       AND pji.id_pessoa_pj_contribuinte = pes.id_pessoa
                                       AND pes.id_pessoa = " + idpessoa;
                SQLquery = SQLquery + " ORDER BY imov.INSCRICAO_CADASTRAL ";
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                if (lista.Count == 0)
                    listaimovel = PesquisaImovelPessoa(idpessoa);
                else
                    listaimovel = lista;
                return listaimovel;
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(string.Concat(msg, ",", e.InnerException.Message.ToString()));
                else
                    throw new Exception(string.Concat(msg, ",", e.Message.ToString()));
            }
        }

        private IList<ViImovelCDL> PesquisaImovelPessoa(int idpessoa)
        {
            string msg = "";
            try
            {
                String SQLquery = @"SELECT imov.* 
                                        FROM siatublu.vi_imovel imov, 
                                             siatublu.imovel i,
                                             siatublu.pessoa pes,
                                             siatublu.vi_endereco end_imovel,
                                             siatublu.vi_endereco end_pessoa
                                       WHERE i.numero_cadastro > 0
                                         AND i.ativo = 'S'
                                         AND imov.id_imovel = i.id_imovel
                                         AND end_imovel.id_endereco = imov.id_endereco_fisico
                                         AND end_pessoa.id_endereco = pes.id_endereco_fisico
                                         AND end_pessoa.id_logradouro = end_imovel.id_logradouro
                                         AND end_pessoa.id_bairro = end_imovel.id_bairro
                                         AND end_pessoa.numero = end_imovel.numero
                                         AND nvl(end_pessoa.complemento,0) = nvl(end_imovel.complemento,0)
                                         AND pes.id_pessoa = " + idpessoa;

                SQLquery = SQLquery + " ORDER BY imov.INSCRICAO_CADASTRAL ";
                IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(SQLquery)
                        .AddEntity(typeof(ViImovelCDL));

                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                return lista;
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(string.Concat(msg, ",", e.InnerException.Message.ToString()));
                else
                    throw new Exception(string.Concat(msg, ",", e.Message.ToString()));
            }
        }

        public void pesquisaEnderecoCartografia(int idBairro, int idLogradouro, int numero)
        {

            BairroCDL bairro = Singleton<BairroBLL>.Instance.SelectByKey(idBairro);



        }

        /// <summary>
        /// Retorna uma lista com bairro, endereço e número para a cartografia
        /// </summary>
        /// <returns></returns>
        public IList RetornaListaImoveisCartografia()
        {
            string msg = "";
            try
            {
                string sql = @"SELECT DISTINCT ID_BAIRRO, ID_LOGRADOURO, BAIRRO, ENDERECO, NUMERO FROM SIATUBLU.VI_ENDERECO 
                           WHERE ID_BAIRRO IS NOT NULL AND ID_LOGRADOURO IS NOT NULL AND NUMERO IS NOT NULL  
                           ORDER BY BAIRRO, ENDERECO, NUMERO";

                IList lista = CurrentSession.CreateSQLQuery(sql)
                        .AddScalar("id_bairro", NHibernateUtil.Int32)
                        .AddScalar("id_logradouro", NHibernateUtil.Int32)
                        .AddScalar("bairro", NHibernateUtil.String)
                        .AddScalar("endereco", NHibernateUtil.String)
                        .AddScalar("numero", NHibernateUtil.String)
                         .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                         .List();

                return lista;


            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(string.Concat(msg, ",", e.InnerException.Message.ToString()));
                else
                    throw new Exception(string.Concat(msg, ",", e.Message.ToString()));
            }
        }

        /// <summary>
        /// Retorna UM imóvel do lote conforme o endereço informado pelo usuário
        /// Estem método é valido para a consulta para estabelecer, aonde 
        /// existe um imóvel no lote, portante, possui número de parede.
        /// Método usado no sistema CARTOGRAFIA. Diego Paulin
        /// </summary>
        /// <param name="idLogradouro"></param>
        /// <param name="numero"></param>
        /// <returns></returns>
        public ViImovelCDL RetornaImovelporEnderecoCartografia(int idLogradouro, string numero)
        {
            CaParametroCDL parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.MsgNaoExisteImovelNesseLote);

            string sql = @"SELECT imov.*
                             FROM siatublu.endereco ende INNER JOIN siatublu.vi_imovel imov
                                  ON (imov.id_endereco_fisico = ende.id_endereco)
                            WHERE ende.ID_LOGRADOURO = :pIdLog and ende.NUMERO = :pNumero and imov.ATIVO = 'SIM'";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
            query.SetInt32("pIdLog", idLogradouro);
            query.SetString("pNumero", numero);
            try
            {
                IList<ViImovelCDL> Imovel = query.List<ViImovelCDL>();
                if (Imovel != null)
                {
                    if (Imovel.Count > 0)
                        return Imovel[0];
                    else
                        throw new Exception(parametro.Valor);
                }
                else
                    throw new Exception(parametro.Valor);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        /// <summary>
        /// Retorna UM imóvel do lote conforme o endereço informado pelo usuário
        /// Estem método é valido para a consulta para estabelecer, aonde 
        /// existe um imóvel no lote, portante, possui número de parede.
        /// Método usado no sistema CARTOGRAFIA. Diego Paulin
        /// </summary>
        /// <param name="idLogradouro"></param>
        /// <param name="numero"></param>
        /// <returns></returns>
        public ViImovelCDL RetornaImovelDoLote(int idLogradouro, string numero)
        {
            CaParametroCDL parametro = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.MsgNaoExisteImovelNesseLote);

            string sql = @"SELECT imov.*
                             FROM siatublu.endereco ende INNER JOIN siatublu.vi_imovel imov
                                  ON (imov.id_endereco_fisico = ende.id_endereco)
                            WHERE ende.ID_LOGRADOURO = :pIdLog and ende.NUMERO = :pNumero and imov.ATIVO = 'SIM' ORDER BY UNIDADE";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
            query.SetInt32("pIdLog", idLogradouro);
            query.SetString("pNumero", numero);
            try
            {
                IList<ViImovelCDL> Imovel = query.List<ViImovelCDL>();
                if (Imovel != null)
                {
                    if (Imovel.Count > 0)
                    {
                        return SelecionaImovelLotePorIC(Imovel[0].InscCadastralPesquisa);
                    }

                    else
                        throw new Exception(parametro.Valor);
                }
                else
                    throw new Exception(parametro.Valor);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Retorna o imóvel que representa o lote pelo endereço.
        /// Somente quando existe edificação no lote (tem número de parede).
        /// </summary>
        /// <param name="idLogradouro"></param>
        /// <param name="numero"></param>
        /// <returns></returns>
        public ViImovelCDL RetornaImovelLotePorEndereco(int idLogradouro, string numero)
        {
            string sql = @"SELECT imov.*
                             FROM siatublu.endereco ende INNER JOIN siatublu.vi_imovel imov
                                  ON (imov.id_endereco_fisico = ende.id_endereco)
                            WHERE ende.ID_LOGRADOURO = :pIdLog and ende.NUMERO = :pNumero and imov.ATIVO = 'SIM' ORDER BY UNIDADE";

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
            query.SetInt32("pIdLog", idLogradouro);
            query.SetString("pNumero", numero);

            IList<ViImovelCDL> imovel = query.List<ViImovelCDL>();
            if (imovel != null)
                if (imovel[0] != null)
                {
                    ViLoteCDL lote = Singleton<ViLoteBLL>.Instance.SelectByKey(imovel[0].IdLote);
                    return RetornaImovelCorrespondenteAoLote(lote);
                }
                else
                    return null;
            else
                return null;
        }

        /// <summary>
        /// Retorna o imóvel que representa o Lote
        /// </summary>
        /// <param name="lote"></param>
        /// <returns></returns>
        public ViImovelCDL RetornaImovelCorrespondenteAoLote(ViLoteCDL lote)
        {
            string sql = "SELECT * FROM SIATUBLU.VI_IMOVEL WHERE ID_LOTE = " + lote.Id + " AND ATIVO = 'SIM' ORDER BY UNIDADE";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
            IList<ViImovelCDL> retorno = query.List<ViImovelCDL>();
            if (retorno != null)
            {
                if (retorno.Count != 0)
                {
                    if (retorno[0].Unidade == "000")
                        return retorno[0];
                    else
                        return null;
                }
                else
                    throw new Exception("Não há imóveis ativos no lote selecionado.");
            }
            else
                return null;
        }


        //Tirar isso daqui!!
        public double ConverDouble(int valor)
        {
            return Double.Parse(valor.ToString());
        }

        public Int32 CriaImovelSiatu(
                               Int32 PID_LOTE,
                               string PINSCRICAO_CADASTRAL,
                               Int32 PUNIDADE_AVALIACAO,
                               double PAREA_TRIBUTAVEL,
                               Int32 PID_IMOVEL,
                               Int32 PID_PESSOA_DIREITO,
                               Int32 PID_PESSOA_FATO,
                               Int32 PID_IMOVEL_PATRIMONIO,
                               Int32 PREGIME_UTILIZACAO,
                               Int32 PLOCALIZACAO_UNIDADE_LOTE,
                               Int32 PID_IMOVEL_TIPO_USO,
                               Int32 PPAV_NUMERO_UNIDADE,
                               Int32 PANO_CONSTRUCAO,
                               Int32 PPAV_NUMERO_TOTAL,
                               Int32 PPAV_LOCALIZACAO_UNID,
                               String PNUMERO_HIDROMETRO_SAMAE,
                               String PCOMPLEMENTO_CONTRIBUINTE,
                               Int32 PDISPOSICAO,
                               Int32 PSITUACAO_AVALIACAO,// -- 1 Frente, 2 Fundos, 3 Sup. de frente, 4 Sup. de fundos, 5 Sobreloja, 6 Subsolo, 7 Galeria
                               Int32 PESTADO_CONSERVACAO,// -- 1-Ótimo, 2-Regular e 3-Precário
                               Int32 PID_IMOVEL_TIPOLOGIA,//-- tabela IMOVEL_TIPOLOGIA
                               Int32 PID_IMOVEL_STATUS,// -- tabela IMOVEL_STATUS
                               Int32 PID_ENDERECO_FISICO,
                               Int32 PID_ENDERECO_CORRESP,
            /* Características da Unidade de Avaliação*/
                               Int32 PID_CARACT_SUBITEM_COBERTURA,
                               Int32 PID_CARACT_SUBITEM_ESQUADRIAS,
                               Int32 PID_CARACT_SUBITEM_ESTRUTURA,
                               Int32 PID_CARACT_SUBITEM_PINTURA,
                               Int32 PID_CARACT_SUBITEM_REVESTIM,
                               Int32 PID_CARACT_SUBITEM_MATERIAL,
                               Int32 PID_IMOVEL_MENSAGEM,
                               String PSITUACAO,// -- Ativo S ou N
                               String PTIPO_OPERACAO,
                               String POBSERVACAO,
                               ITransaction transc)
        {
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);
                command.CommandText = "PK_FEESC.INSERT_IMOVEL_AND_UNIDADE_AVAL";
                command.CommandType = CommandType.StoredProcedure;
                //1
                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "PID_LOTE";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_LOTE);
                command.Parameters.Add(param);
                //2
                param = command.CreateParameter();
                param.ParameterName = "PINSCRICAO_CADASTRAL";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = PINSCRICAO_CADASTRAL;
                command.Parameters.Add(param);
                //3
                param = command.CreateParameter();
                param.ParameterName = "PUNIDADE_AVALIACAO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PUNIDADE_AVALIACAO);
                command.Parameters.Add(param);
                //4
                param = command.CreateParameter();
                param.ParameterName = "PAREA_TRIBUTAVEL";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = PAREA_TRIBUTAVEL;
                command.Parameters.Add(param);
                //5
                param = command.CreateParameter();
                param.ParameterName = "PID_IMOVEL";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_IMOVEL);
                command.Parameters.Add(param);
                //6
                param = command.CreateParameter();
                param.ParameterName = "PID_PESSOA_DIREITO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_PESSOA_DIREITO);
                command.Parameters.Add(param);
                //7
                param = command.CreateParameter();
                param.ParameterName = "PID_PESSOA_FATO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_PESSOA_FATO);
                command.Parameters.Add(param);
                //8
                param = command.CreateParameter();
                param.ParameterName = "PID_IMOVEL_PATRIMONIO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_IMOVEL_PATRIMONIO);
                command.Parameters.Add(param);
                //9
                param = command.CreateParameter();
                param.ParameterName = "PREGIME_UTILIZACAO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PREGIME_UTILIZACAO);
                command.Parameters.Add(param);
                //10
                param = command.CreateParameter();
                param.ParameterName = "PLOCALIZACAO_UNIDADE_LOTE";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PLOCALIZACAO_UNIDADE_LOTE);
                command.Parameters.Add(param);
                //11
                param = command.CreateParameter();
                param.ParameterName = "PID_IMOVEL_TIPO_USO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_IMOVEL_TIPO_USO);
                command.Parameters.Add(param);
                //12
                param = command.CreateParameter();
                param.ParameterName = "PPAV_NUMERO_UNIDADE";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PPAV_NUMERO_UNIDADE);
                command.Parameters.Add(param);
                //13
                param = command.CreateParameter();
                param.ParameterName = "PANO_CONSTRUCAO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PANO_CONSTRUCAO);
                command.Parameters.Add(param);
                //14
                param = command.CreateParameter();
                param.ParameterName = "PPAV_NUMERO_TOTAL";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PPAV_NUMERO_TOTAL);
                command.Parameters.Add(param);
                //15
                param = command.CreateParameter();
                param.ParameterName = "PPAV_LOCALIZACAO_UNID";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PPAV_LOCALIZACAO_UNID);
                command.Parameters.Add(param);
                //16
                param = command.CreateParameter();
                param.ParameterName = "PNUMERO_HIDROMETRO_SAMAE";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (PNUMERO_HIDROMETRO_SAMAE.Length > 0)
                    param.Value = PNUMERO_HIDROMETRO_SAMAE;
                param.Value = DBNull.Value;
                command.Parameters.Add(param);
                //17
                param = command.CreateParameter();
                param.ParameterName = "PCOMPLEMENTO_CONTRIBUINTE";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = PCOMPLEMENTO_CONTRIBUINTE;
                command.Parameters.Add(param);
                //18
                param = command.CreateParameter();
                param.ParameterName = "PDISPOSICAO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PDISPOSICAO);
                command.Parameters.Add(param);
                //19
                param = command.CreateParameter();
                param.ParameterName = "PSITUACAO_AVALIACAO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PSITUACAO_AVALIACAO);
                command.Parameters.Add(param);
                //20
                param = command.CreateParameter();
                param.ParameterName = "PESTADO_CONSERVACAO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PESTADO_CONSERVACAO);
                command.Parameters.Add(param);
                //21
                param = command.CreateParameter();
                param.ParameterName = "PID_IMOVEL_TIPOLOGIA";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_IMOVEL_TIPOLOGIA);
                command.Parameters.Add(param);
                //22
                param = command.CreateParameter();
                param.ParameterName = "PID_IMOVEL_STATUS";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_IMOVEL_STATUS);
                command.Parameters.Add(param);
                //23
                param = command.CreateParameter();
                param.ParameterName = "PID_ENDERECO_FISICO";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_ENDERECO_FISICO);
                command.Parameters.Add(param);
                //24
                param = command.CreateParameter();
                param.ParameterName = "PID_ENDERECO_CORRESP";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_ENDERECO_CORRESP);
                command.Parameters.Add(param);
                //25
                param = command.CreateParameter();
                param.ParameterName = "PID_CARACT_SUBITEM_COBERTURA";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_CARACT_SUBITEM_COBERTURA);
                command.Parameters.Add(param);
                //26
                param = command.CreateParameter();
                param.ParameterName = "PID_CARACT_SUBITEM_ESQUADRIAS";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_CARACT_SUBITEM_ESQUADRIAS);
                command.Parameters.Add(param);
                //27
                param = command.CreateParameter();
                param.ParameterName = "PID_CARACT_SUBITEM_ESTRUTURA";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_CARACT_SUBITEM_ESTRUTURA);
                command.Parameters.Add(param);
                //28
                param = command.CreateParameter();
                param.ParameterName = "PID_CARACT_SUBITEM_PINTURA";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_CARACT_SUBITEM_PINTURA);
                command.Parameters.Add(param);
                //29
                param = command.CreateParameter();
                param.ParameterName = "PID_CARACT_SUBITEM_REVESTIM";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_CARACT_SUBITEM_REVESTIM);
                command.Parameters.Add(param);
                //30
                param = command.CreateParameter();
                param.ParameterName = "PID_CARACT_SUBITEM_MATERIAL";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_CARACT_SUBITEM_MATERIAL);
                command.Parameters.Add(param);
                //31
                param = command.CreateParameter();
                param.ParameterName = "PID_IMOVEL_MENSAGEM";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(PID_IMOVEL_MENSAGEM);
                command.Parameters.Add(param);
                //32
                param = command.CreateParameter();
                param.ParameterName = "PSITUACAO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = PSITUACAO;
                command.Parameters.Add(param);
                //33
                param = command.CreateParameter();
                param.ParameterName = "PTIPO_OPERACAO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = PTIPO_OPERACAO;
                command.Parameters.Add(param);
                //34
                IDbDataParameter paramIdImovNovo = command.CreateParameter();
                paramIdImovNovo.ParameterName = "PID_IMOVEL_GERADO";
                paramIdImovNovo.DbType = DbType.Double;
                paramIdImovNovo.Direction = ParameterDirection.Output;
                command.Parameters.Add(paramIdImovNovo);
                //35
                IDbDataParameter paramErro = command.CreateParameter();
                paramErro.ParameterName = "ERROR";
                paramErro.DbType = DbType.String;
                paramErro.Size = 1000;
                paramErro.Direction = ParameterDirection.Output;
                command.Parameters.Add(paramErro);
                //36
                param = command.CreateParameter();
                param.ParameterName = "PAREA_TRIBUTAVEL_CARTOGRAFIA";
                param.DbType = DbType.Double;
                param.Direction = ParameterDirection.Input;
                param.Value = ConverDouble(0);
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "POBSERVACAO";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = POBSERVACAO;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();
                if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                    throw new Exception(paramErro.Value.ToString());

                return int.Parse(paramIdImovNovo.Value.ToString());
            }
            catch (Exception ex)
            {
                new Exception(ex.Message);
                return 0;
            }
        }


        #region Métodos usados para sistema de consultas web (Cartografia)


        public IList<ViImovelCDL> RetornaImoveisPorId(IList<int> pListaId)
        {
            StringBuilder sb = new StringBuilder();
            foreach (int id in pListaId)
                sb.Append(id.ToString() + ", ");
            if (!string.IsNullOrEmpty(sb.ToString()))
            {
                sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);

                string sql = "SELECT * FROM SIATUBLU.VI_IMOVEL WHERE ID_IMOVEL IN (" + sb.ToString() + ")";
                IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
                IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
                return lista;
            }
            else
                return new List<ViImovelCDL>();
        }

        /// <summary>
        /// Valida o IC no formato que está salvo na FeatureClass Lote
        /// e transformando o que for . em -
        /// </summary>
        /// <param name="IC">IC informado pelo usuário</param>
        /// <returns>IC do lote na base de dados da cartografia</returns>
        public string ValidaInscricaoCadastralLote(string IC)
        {
            if (IC.Contains("."))
            {
                string[] lista = IC.Split('.');
                string icValido = string.Empty;

                for (int i = 0; i <= lista.Length - 1; i++)
                {
                    int aux = Convert.ToInt32(lista[i]);
                    icValido += aux.ToString() + "-";
                }
                icValido = icValido.Remove(icValido.LastIndexOf('-'));
                return icValido;
            }
            else
                return IC;
        }

        public static string ValidaInscricaoCadastralLoteRemoveUnidade(string IC)
        {
            if (IC.Contains("."))
            {
                string[] lista = IC.Split('.');
                string icValido = string.Empty;

                for (int i = 0; i <= lista.Length - 1; i++)
                {
                    int aux = Convert.ToInt32(lista[i]);
                    icValido += aux.ToString() + "-";
                }
                icValido = icValido.Remove(icValido.LastIndexOf('-'));
                icValido = icValido.Remove(icValido.LastIndexOf('-'));
                return icValido;
            }
            else
                return IC;
        }

        /// <summary>
        /// Semelhante ao método SelectImovelUnidadeByIdLote porém sem Criteria
        /// Para fins de teste de performance.
        /// </summary>
        /// <param name="idLote"></param>
        /// <returns></returns>
        public IList<ViImovelCDL> RecuperaImoveisDoLote(int idLote)
        {
            string sql = @"SELECT * FROM SIATUBLU.VI_IMOVEL WHERE UNIDADE <> '000' AND ID_LOTE = " + idLote.ToString() + " AND ATIVO = 'SIM'";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
            IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
            return lista;
        }

        public IList<ViImovelCDL> RecuperaLoteTabelaImovel(IList<string> pListaIc)
        {
            StringBuilder ics = new StringBuilder();
            foreach (string ic in pListaIc)
                ics.Append("'" + ic + "', ");
            ics = ics.Remove(ics.ToString().LastIndexOf(", "), 2);


            string sql = @" SELECT * FROM SIATUBLU.VI_IMOVEL WHERE UNIDADE = '000' 
                            AND  ATIVO = 'SIM' 
                            AND  INSCRICAO_CADASTRAL IN (" + ics + ")";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL));
            IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
            return lista;

        }


        public int RetornaIdImovelPorIc(string pListaIc)
        {
            string icAux = pListaIc.Replace(".", string.Empty);
            string sql = "SELECT id_imovel FROM SIATUBLU.IMOVEL WHERE INSCRICAO_CADASTRAL = " + icAux;
            IQuery query = this.CurrentSession.CreateSQLQuery(sql);
            object r = query.UniqueResult();
            return int.Parse(r.ToString());
        }

        public int retornaNumeroLoteCartografia(string InscricaoCadastral)
        {
            string[] lista = null;
            int nro = 0;
            if (!string.IsNullOrEmpty(InscricaoCadastral))
            {
                lista = InscricaoCadastral.Split('.');
                nro = int.Parse(lista[4].ToString());
            }
            return nro;
        }

        public string retornaIcComPontos(string pIcSemPontos)
        {
            string sql = "select inscricao_cadastral from siatublu.vi_imovel i where i.INSC_CADASTRAL_PESQUISA like '" + pIcSemPontos + "'";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql);
            object o = query.UniqueResult();
            return o.ToString();
        }

        #endregion
    }
}

