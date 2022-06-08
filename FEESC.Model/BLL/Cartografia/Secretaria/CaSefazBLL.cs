using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using FEESC.Model.CDL.Cartografia.Secretaria;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Framework;
using NHibernate.Criterion;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.Util.Email;
using FEESC.Framework.Util;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Erp;
using FEESC.Model.CDL.Bombeiro;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;


namespace FEESC.Model.BLL.Cartografia.Secretaria
{
    public class CaSefazBLL : GenericBLL<CaSefazCDL>
    {
        public int RetornaNumeroDeFuncionariosPorNumeroConsulta(string numeroConsulta)
        {
            var sql = @"select numero_funcionarios from ca_sefaz where numero_consulta = '" + numeroConsulta + "'";

            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));
        }

        public string GetAtividadeSEFAZConsulta(int pIdConsulta)
        {
            string sql = @"select to_char(Z.descricao_atividade) descricao_atividade 
                           from ca_sefaz Z
                              inner join ca_consulta c on c.id_sefaz = z.id
                           WHERE C.ID = " + pIdConsulta.ToString();
            IQuery query = this.CurrentSession.CreateSQLQuery(sql);
            Object res = query.UniqueResult();
            if (res != null)
                return res.ToString();
            else
                return "Atividade não descrita com origem a SEFAZ.";
        }

        /// <summary>
        /// Retorna cosultas CNAE de uma consulta de viabilidade
        /// </summary>
        /// <param name="pIdConsultaViabilidade"></param>
        /// <returns></returns>
        public IList<int> retornaListaIdsSefazDeUmaConsulta(int pIdConsultaViabilidade)
        {
            string sql = "SELECT SEF.ID FROM CA_SEFAZ SEF INNER JOIN CA_CONSULTA CON ON ( CON.ID_SEFAZ = SEF.ID ) WHERE CON.ID = " + pIdConsultaViabilidade.ToString();
            IQuery query = this.CurrentSession.CreateSQLQuery(sql);
            IList<object> retorno = query.List<object>();
            IList<int> lista = new List<int>();
            foreach (object id in retorno)
                lista.Add(int.Parse(id.ToString()));
            return lista;
        }

        /// <summary>
        /// Retorna instância dos objetos
        /// </summary>
        /// <param name="pListaId"></param>
        /// <returns></returns>
        public IList<CaSefazCDL> instanciaListaPorId(IList<int> pListaId)
        {
            StringBuilder sb = new StringBuilder();
            foreach (int id in pListaId)
                sb.Append(id.ToString() + ", ");
            sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);

            string sql = "SELECT * FROM CA_SEFAZ WHERE ID IN (" + sb.ToString() + ")";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
            IList<CaSefazCDL> lista = query.List<CaSefazCDL>();
            return lista;
        }

        public void AtualizarConsultaSefaz(CaSefazCDL sefaz)
        {
            CurrentSession.Clear();
            try
            {
                this.Update(sefaz);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private string RetornaNumeroAleatorio()
        {
            Random rnd = new Random();
            return rnd.Next((DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Second * 2), (DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second * 10)).ToString();
        }

        public void CorrigeConsultaCNAE(CaSefazCDL sefaz)
        {
            CurrentSession.Clear();

            CaConsultaCDL c = Singleton<CaConsultaBLL>.Instance.retornaConsultaPeloIdSefaz(sefaz.Id);
            try
            {
                int idConsultaAnterior = sefaz.Id;
                this.Insert(sefaz);

                sefaz.NumeroConsulta = c.NumeroConsulta + "-" + sefaz.Id.ToString();
                CaSefazCDL sefazAnterior = Singleton<CaSefazBLL>.Instance.SelectByKey(idConsultaAnterior);
                sefaz.ConsultaAnterior = sefazAnterior;
                sefaz.DataConsulta = DateTime.Now;
                sefaz.Situacao = Singleton<CaSituacaoBLL>.Instance.SelectByKey((int)CartografiaConstantes.SituacaoConsulta.CorrigidoPeloCidadao);

                this.Update(sefaz);
                c.Sefaz = sefaz;
                Singleton<CaConsultaBLL>.Instance.Update(c);
                GravaOcorrencia(sefaz);
                copiaCnaesSelecionados(sefaz);



            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void copiaCnaesSelecionados(CaSefazCDL _sefaz)
        {
            //Clona os cnaes da consulta anterior e cria vinculo com a nova consulta
            foreach (var c in _sefaz.ConsultaAnterior.CnaeSelecionados)
            {
                CaSefazCnaeSelecionadoCDL clone = new CaSefazCnaeSelecionadoCDL();
                clone.Cnae = c.Cnae;
                clone.CnaeLocal = c.CnaeLocal;
                clone.CnaeSomenteEscritorio = c.CnaeSomenteEscritorio;
                clone.EstabeleceLocalConsulta = c.EstabeleceLocalConsulta;
                clone.Mei = c.Mei;
                clone.Primario = c.Primario;
                clone.RespostaCNAE = c.RespostaCNAE;
                clone.Sefaz = _sefaz;
                Singleton<CaSefazCnaeSelecionadoBLL>.Instance.Insert(clone);
                _sefaz.CnaeSelecionados.Add(clone);

                if (c.Primario)
                {
                    CaSefazCnaeSelecionadoCDL cnaePrimAnterior = _sefaz.ConsultaAnterior.CnaeSelecionados.First(x => x.Primario);
                    clone.AtividadesAuxiliares = Singleton<CaSefazAtividadeAuxiliarBLL>.Instance.retornaAtividadesConsulta(cnaePrimAnterior.Id);
                    GravaAtividadeAuxiliar(_sefaz.CnaeSelecionados);
                }

            }
        }

        public void GravaConsultaSefaz(CaSefazCDL sefaz)
        {
            CurrentSession.Clear();
            try
            {
                this.Insert(sefaz);
                if (string.IsNullOrEmpty(sefaz.NumeroConsulta))
                    sefaz.NumeroConsulta = "E" + sefaz.Id.ToString() + DateTime.Now.DayOfYear.ToString() + RetornaNumeroAleatorio();
                sefaz.DataConsulta = DateTime.Now;
                sefaz.SaltNumber = Hash.gerarSaltNumber();
                sefaz.Hash = Hash.gerarHash(sefaz.NumeroConsulta + sefaz.SaltNumber);
                if (sefaz.ConsultaAnterior != null)
                    sefaz.ConsultaAnterior.Situacao = null;
                this.Update(sefaz);

                try
                {
                    GravaCnaeSecundario(sefaz);
                }
                catch (Exception ex)
                {

                    throw new Exception("Erro ao gravar os CNAEs selecionados. " + ex.Message);
                }

                try
                {
                    GravaAtividadeAuxiliar(sefaz.CnaeSelecionados);
                }
                catch (Exception ex)
                {

                    throw new Exception("Erro ao gravar os cnaes auxiliares. " + ex.Message);
                }

                try
                {
                    GravaCnaesSelecionados(sefaz.CnaeSelecionados, sefaz);
                }
                catch (Exception ex)
                {

                    throw new Exception("Erro ao gravar os ocorrência. " + ex.Message);
                }

                try
                {
                    GravarInformacoesAdicionais(sefaz);
                }
                catch (Exception ex)
                {

                    throw new Exception("Erro ao gravar os bombeiros. " + ex.Message);
                }

                try
                {
                    GravaOcorrencia(sefaz);
                }
                catch (Exception ex)
                {

                    throw new Exception("Erro ao gravar os ocorrência. " + ex.Message);
                }

                try
                {
                    if (sefaz.ListaSocioRegin.Count > 0)
                        GravaSocios(sefaz);
                }
                catch (Exception ex)
                {

                    throw new Exception("Erro ao gravar os Socios. " + ex.Message);
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void GravarInformacoesAdicionais(CaSefazCDL pSefaz)
        {
            try
            {
                if (pSefaz.ListaAtividadeBombeiros != null)
                    foreach (BbAtividadeSefazCDL item in pSefaz.ListaAtividadeBombeiros)
                    {
                        if (!(string.IsNullOrEmpty(item.Valor)))
                            item.TipoAtividadeBombeiro = null;
                        item.Sefaz = pSefaz;
                        Singleton<BbAtividadeSefazBLL>.Instance.Insert(item);
                    }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao gravar os bombeiros. " + ex.Message);
            }
        }

        private void GravaCnaesSelecionados(IList<CaSefazCnaeSelecionadoCDL> cnaeSel, CaSefazCDL pSefaz)
        {
            try
            {
                foreach (CaSefazCnaeSelecionadoCDL cnaePrim in cnaeSel)
                {
                    cnaePrim.Sefaz = pSefaz;
                    Singleton<CaSefazCnaeSelecionadoBLL>.Instance.Insert(cnaePrim);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao gravar os ocorrência. " + ex.Message);
            }
        }

        private void GravaAtividadeAuxiliar(IList<CaSefazCnaeSelecionadoCDL> cnaeSel)
        {
            try
            {
                foreach (CaSefazCnaeSelecionadoCDL cnaePrim in cnaeSel)
                    if (cnaePrim.Primario)
                    {
                        foreach (AtividadeCnaeAuxiliarCDL aux in cnaePrim.AtividadesAuxiliares)
                        {
                            CaSefazAtividadeAuxiliarCDL cnaeAux = new CaSefazAtividadeAuxiliarCDL();
                            cnaeAux.AtividadeAuxiliar = aux;
                            cnaeAux.CaSefazCnae = cnaePrim;
                            Singleton<CaSefazAtividadeAuxiliarBLL>.Instance.Insert(cnaeAux);
                        }
                        break; //Existe somente um CNAE principal
                    }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao gravar os cnaes auxiliares. " + ex.Message);
            }
        }

        private void GravaOcorrencia(CaSefazCDL pSefaz)
        {
            try
            {
                CaOcorrenciaCDL ocorrencia = new CaOcorrenciaCDL();
                ocorrencia.ConsultaCnae = pSefaz;
                ocorrencia.Data = DateTime.Now;
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(pSefaz.ObjetoSocial);
                sb.AppendLine("Número de funcionários: " + pSefaz.NumeroFuncionarios);
                sb.AppendLine("Quantidade de veículos: " + pSefaz.QtdVeiculo.ToString());
                sb.AppendLine("Descrição dos veículos: " + pSefaz.TextoTipoVeiculo);
                sb.AppendLine("Quantidade de máquinas: " + pSefaz.QtdMaquina.ToString());
                sb.AppendLine("Descrição máquinas: " + pSefaz.TextoTipoMaquina);
                ocorrencia.Descricao = sb.ToString();
                Singleton<CaOcorrenciaBLL>.Instance.Insert(ocorrencia);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao gravar os ocorrência. " + ex.Message);
            }
        }

        private void GravaSocios(CaSefazCDL pSefaz)
        {
            try
            {
                foreach (CaReginSocioCDL socio in pSefaz.ListaSocioRegin)
                {
                    socio.IdConsultaCNAE = pSefaz;
                    Singleton<CaReginSocioBLL>.Instance.Insert(socio);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao gravar os Socios. " + ex.Message);
            }
        }

        private void GravaCnaeSecundario(CaSefazCDL pSefaz)
        {
            try
            {
                foreach (CaSefazCnaeSelecionadoCDL cnae in pSefaz.CnaeSelecionados)
                {
                    cnae.Sefaz = pSefaz;
                    Singleton<CaSefazCnaeSelecionadoBLL>.Instance.Insert(cnae);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao registrar as atividades secundárias: " + ex.Message);
            }
        }


        /// <summary>
        /// Recupera a consulta sefaz de acordo com o numero de aprovação da consulta.        
        /// </summary>
        /// <param name="nroConsulta">Número de aprovação da consulta</param>
        /// <returns></returns>
        public CaSefazCDL RecuperaSefazPorNroConsulta(string nroConsulta)
        {
            CaSefazCDL sefaz = null;
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("NumeroConsulta", nroConsulta));
            sefaz = criteria.UniqueResult<CaSefazCDL>();
            return sefaz;
        }

        private string GeraNumeroConsulta(string numeroConsulta)
        {
            return Hash.gerarHash(numeroConsulta);

        }

        /// <summary>
        /// Retorna todas as consultas prévias de uma pessoa
        /// </summary>
        /// <param name="id_pessoa"></param>
        /// <returns></returns>
        public IList<CaSefazCDL> RetornaConsultasPreviasPorPessoa(Int32 id_pessoa)
        {
            ViPessoaPfPjSiatuCDL pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(id_pessoa);
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Requerente", pessoa));
            IList<CaSefazCDL> retorno = new List<CaSefazCDL>();

            IList<CaSefazCDL> lista = criteria.List<CaSefazCDL>();
            foreach (CaSefazCDL s in lista)
            { //só adiciona sefaz sem consulta (realizadas na consulta prévia)
                if (s.Consulta.Count == 0)
                    retorno.Add(s);
            }

            if (retorno != null)
                if (retorno.Count > 0)
                    return retorno;
                else
                    return null;
            else
                return null;
        }

        /// <summary>
        /// Retorna as consultas CNAE conforme filtro passado como parâmetro
        /// </summary>
        /// <param name="idPessoa"></param>
        /// <param name="idCnae"></param>
        /// <returns></returns>
        public IList<CaSefazCDL> RetornaSefazFiltro(string idPessoa, string idCnae, string adequacao, string jaAvaliadas, DateTime inicio, DateTime fim)
        {
            string sql = @"select cs.* 
                             from ca_sefaz cs left 
                                  join ca_sefaz_cnae csc on ( cs.id = csc.id_sefaz ) 
                            where 0 = 0";

            if (!string.IsNullOrEmpty(idPessoa))
            {
                sql += " and cs.id_pessoa = " + idPessoa;
            }

            if (!string.IsNullOrEmpty(idCnae))
            {
                sql += " and csc.id_cnae = " + idCnae;
            }
            if (!string.IsNullOrEmpty(adequacao))
            {
                sql += " and cs.ADEQUACAO = '" + adequacao + "'";
            }

            if ((!inicio.Date.ToString().Contains("01/01/0001")) && (!fim.Date.ToString().Contains("01/01/0001")))
            {
                sql += " and DATA_CONSULTA BETWEEN '" + inicio.ToString("dd/MM/yyyy") + "' AND '" + fim.ToString("dd/MM/yyyy") + "'";
            }

            sql += " and CONSULTA_AVALIADA = " + jaAvaliadas + " ";
            sql += " ORDER BY DATA_CONSULTA DESC ";

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
            IList<CaSefazCDL> lista = query.List<CaSefazCDL>();
            return lista;
        }

        public void GravaAvaliacaoSefaz(CaSefazCDL sefaz, ITransaction transacao)
        {
            try
            {
                Update(sefaz);

                /* Removido método para gerar taxa somente após avaliação da SEFAZ. Diego Paulin - 11/04/2013
                CaConsultaCDL c = Singleton<CaConsultaBLL>.Instance.retornaConsultaPeloIdSefaz(sefaz.Id);
                if (sefaz.Situacao.Id == (int)CartografiaConstantes.SituacaoConsulta.Adequada)
                {
                    geraTaxaConsultaOficial(c, transacao);
                } */

                CaOcorrenciaCDL Ocorrencia = new CaOcorrenciaCDL();
                Ocorrencia.ConsultaCnae = sefaz;
                Ocorrencia.Descricao = sefaz.Parecer;
                Ocorrencia.Data = DateTime.Now;
                Singleton<CaOcorrenciaBLL>.Instance.Insert(Ocorrencia);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /*
        public IList<CaSefazCDL> RetornaUltimasConsultas(Int32 nroRegistros)
        {
            string sql = @"select * from ca_sefaz cs where id_situacao = 1 ORDER BY DATA_CONSULTA DESC";

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
            IList<CaSefazCDL> lista = query.List<CaSefazCDL>();
            return lista;
        }
        */

        /// <summary>
        /// Retorna as consultas que já foram avaliadas pelo menos uma vez pelo SEFAZ
        /// Consultas com situação (SEFAZ) corrigidas pelo requerente ( 34 - Corrigida )
        /// </summary>
        /// <param name="nroRegistros"></param>
        /// <returns></returns>
        public IList<CaSefazCDL> RetornaConsultasJaAvaliadasSEFAZ(int pIdUsuarioAvaliacao)
        {
            string sql = string.Format(@"select s.*
                                  from ca_sefaz s
                                  left join ca_ocorrencia o
                                    on (s.id = o.id_consulta_cnae)
                                  inner join ca_consulta c 
                                    on ( c.id_sefaz = s.id )
                                 where s.id_situacao = 34
                                   and (ID_USUARIO_AVALIACAO is null or ID_USUARIO_AVALIACAO = {0})
                                 order by o.data desc", pIdUsuarioAvaliacao.ToString());

            /*
            string sql = @"
                SELECT * 
                FROM CA_SEFAZ 
                WHERE ID IN ( SELECT ID FROM 
                    (
                        SELECT MAX(ID) AS  ID ,  
                               NUMERO_CONSULTA
                        FROM CA_SEFAZ 
                        WHERE NUMERO_CONSULTA IN 
                            (
                                SELECT NUMERO_CONSULTA 
                                FROM CA_SEFAZ WHERE ID_SITUACAO = 5
                           )
                        AND ID_SITUACAO = 1 GROUP BY NUMERO_CONSULTA
                    ) TABELA
                )
                ";
            */
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
            IList<CaSefazCDL> lista = query.List<CaSefazCDL>();
            return lista;
        }


        /// <summary>
        /// Retorna as consultas que estão disponiveis para avaliação pela primeira vez
        /// Consultas que são oficiais e que estão com situação 1 (Em análise SEFAZ)
        /// </summary>
        /// <param name="nroRegistros"></param>
        /// <returns></returns>
        public IList<CaSefazCDL> RetornaConsultasNovasSEFAZ(int pIdUsuarioAvaliacao)
        {
            string sql = string.Format(@"select s.*
                              from ca_sefaz s
                              left join ca_ocorrencia o
                                on (s.id = o.id_consulta_cnae)
                              inner join ca_consulta c on (s.id = c.id_sefaz)  
                             where s.id_situacao = 1 and c.finalizada = 1
                                   and (ID_USUARIO_AVALIACAO is null or ID_USUARIO_AVALIACAO = {0})
                             order by s.id desc", pIdUsuarioAvaliacao.ToString());

            /*
            string sql = @"
                SELECT *
                FROM CA_SEFAZ WHERE ID NOT IN (
                    SELECT id
                    FROM CA_SEFAZ 
                    WHERE ID IN ( SELECT ID FROM 
                        (
                            SELECT MAX(ID) AS  ID   
                         
                            FROM CA_SEFAZ 
                            WHERE NUMERO_CONSULTA IN 
                                (
                                    SELECT NUMERO_CONSULTA 
                                    FROM CA_SEFAZ WHERE ID_SITUACAO = 5
                               )
                            AND ID_SITUACAO = 1 
                        ) TABELA
                    )           
                )
                AND ID NOT IN (
                    SELECT id_consulta_anterior
                    FROM CA_SEFAZ 
                    WHERE ID IN ( SELECT ID FROM 
                        (
                            SELECT MAX(ID) AS  ID 
                            FROM CA_SEFAZ 
                            WHERE NUMERO_CONSULTA IN 
                                (
                                    SELECT NUMERO_CONSULTA 
                                    FROM CA_SEFAZ WHERE ID_SITUACAO = 5
                               )
                            AND ID_SITUACAO = 1 
                        ) TABELA
                    )          
                )
                AND ID_SITUACAO = 1
                
                ";
            */
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
            IList<CaSefazCDL> lista = query.List<CaSefazCDL>();
            return lista;
        }

        #region Envio de e-mail
        /*
        public void EnvioEmailAvaliacaoSefaz(CaSefazCDL sefaz)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder strCnae = new StringBuilder();
            CaParametroCDL parametroConclusao = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.DicaConclusaoConsultaCnae);
            CaParametroCDL parametroCorpoEmail = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.EmailInstrucaoCnaeCorpo);
            CaParametroCDL parametroAssuntoEmail = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.EmailInstrucaoCnaeAssunto);

            BairroCDL bairro = null;
            LogradouroCDL logradouro = null;


            if (sefaz.Consulta.Count > 0)
            {
                if (sefaz.Consulta[0].Localizacao.IdBairroInformado != null)
                    bairro = Singleton<BairroBLL>.Instance.SelectByKey(sefaz.Consulta[0].Localizacao.IdBairroInformado);
                if (sefaz.Consulta[0].Localizacao.IdLogradouroInformado != null)
                    logradouro = Singleton<LogradouroBLL>.Instance.SelectByKey(sefaz.Consulta[0].Localizacao.IdLogradouroInformado);

                //Caso não tenha ocorrida a consulta prévia;

                sb.AppendLine("<br />");
                sb.AppendLine(parametroCorpoEmail.Valor);
                sb.AppendLine("<br />");
                sb.AppendLine("<br />");
                sb.AppendLine("Dados da consulta: ");
                sb.AppendLine("Data da consulta: " + sefaz.Consulta[0].DataConsulta.ToString());
                sb.AppendLine("Data de validade: " + sefaz.Consulta[0].DataValidade.ToString());
                sb.AppendLine("Tipo da consuta: " + sefaz.Consulta[0].DescTipoConsulta);
                sb.AppendLine("Bairro: " + bairro.Descricao);
                sb.AppendLine("Logradouro: " + logradouro.Descricao);
                sb.AppendLine("Número parede: " + sefaz.Consulta[0].Localizacao.Numero);

                foreach (CaSefazCnaeSelecionadoCDL cnae in sefaz.CnaeSelecionados)
                {
                    strCnae.Append(cnae.Cnae.Codigo + ", ");
                }
                strCnae = strCnae.Remove(strCnae.ToString().LastIndexOf(", "), 2);
                sb.AppendLine(strCnae.ToString() + ".");

                if (sefaz.Adequacao == 'A')
                {
                    sb.Append("<br />");
                    sb.AppendLine("Sua consulta foi considerada ADEQUADA pelo município. <br /><br />");
                }
                else
                {
                    sb.Append("<br />");
                    sb.AppendLine("Sua consulta foi considerada inadequada pelo município. <br /><br />");
                }
                sb.AppendLine("Parecer: <br />");
                sb.AppendLine(sefaz.Parecer);
            }
            else
            {
                //Realizada a consulta prévia
                if (sefaz.Adequacao == 'A')
                {
                    sb.AppendLine(parametroCorpoEmail.Valor);
                    sb.AppendLine("<br />");
                    sb.AppendLine("Sua consulta foi considerada ADEQUADA pelo município. <br /><br />");
                    sb.AppendLine("O código de aprovação das atividades econômicas : <br /> <br /> " + sefaz.NumeroConsulta + "<br /> <br />");
                    sb.AppendLine("Insira este código na sua consulta para ter os CNAEs selecionados aprovados. ");
                    sb.AppendLine("Parecer: <br />");
                    sb.AppendLine(sefaz.Parecer);
                }
                else
                {
                    sb.AppendLine(parametroCorpoEmail.Valor);
                    sb.Append("<br />");
                    sb.AppendLine("Sua consulta foi considerada inadequada pelo município. <br /><br />");
                    sb.AppendLine("Número da consulta: " + sefaz.NumeroConsulta);
                    sb.AppendLine("<br />Parecer: <br />");
                    sb.AppendLine(sefaz.Parecer);
                }
            }

            List<String> d = new List<string>();
            d.Add(sefaz.Email);
            //Envio de e-mail            

            ConfiguracaoEmail email = new ConfiguracaoEmail();
            email.Assunto = parametroAssuntoEmail.Valor;
            email.CorpoEmail = sb.ToString();
            email.Destinatarios = d;
            ConfiguraEmailCartografia(email);
            EnvioEmail.EnviarEmailCartografia(email);
        }*/

        /// <summary>
        /// Configura o envio de e-mail para a conta da cartografia.
        /// Descriptografa a senha
        /// </summary>
        /// <param name="email"></param>
        public static void ConfiguraEmailCartografia(ConfiguracaoEmail email)
        {
            CaParametroCDL parametroRemetente = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailRemetente);
            CaParametroCDL parametroHost = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailHost);
            CaParametroCDL parametroUsuario = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailUsuario);
            CaParametroCDL parametroSenha = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailSenha);

            email.Remetente = parametroRemetente.Valor;
            email.Host = parametroHost.Valor;
            email.Usuario = parametroUsuario.Valor;
            if (parametroSenha.Valor != string.Empty)
                email.Senha = Singleton<UserManager>.Instance.UnEncodePassword(parametroSenha.Valor);
        }

        /// <summary>
        /// Altera as configurações de e-mail. Criptografa a senha
        /// </summary>
        /// <param name="remetente"></param>
        /// <param name="host"></param>
        /// <param name="usuario"></param>
        /// <param name="senha"></param>
        public void AlteraConfiguracaoEmailCartografia(string remetente, string host, string usuario, string senha)
        {
            CaParametroCDL parametroRemetente = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailRemetente);
            CaParametroCDL parametroHost = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailHost);
            CaParametroCDL parametroUsuario = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailUsuario);
            CaParametroCDL parametroSenha = Singleton<CaParametroBLL>.Instance.SelectByKey(CartografiaConstantes.ConfigEmailSenha);

            parametroRemetente.Valor = remetente;
            parametroHost.Valor = host;
            parametroUsuario.Valor = usuario;
            parametroSenha.Valor = new UserManager().EncodePassword(senha);

            ITransaction transacao = this.CurrentSession.BeginTransaction();
            try
            {
                Singleton<CaParametroBLL>.Instance.Update(parametroRemetente);
                Singleton<CaParametroBLL>.Instance.Update(parametroHost);
                Singleton<CaParametroBLL>.Instance.Update(parametroUsuario);
                Singleton<CaParametroBLL>.Instance.Update(parametroSenha);
                transacao.Commit();
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                throw new Exception(ex.Message);
            }
        }

        #endregion

        public CaSefazCDL RetornaConsultaCNAE(string numeroConsulta)
        {
            try
            {
                string sql = "SELECT * FROM CA_SEFAZ WHERE ID = (SELECT MAX(ID) ID FROM CA_SEFAZ WHERE NUMERO_CONSULTA = '" + numeroConsulta + "' )";

                IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
                IList<CaSefazCDL> lista = query.List<CaSefazCDL>();

                if (lista.Count <= 0)
                    return null;

                return lista[0];
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public IList<CaSefazCDL> SelectCaSefazRangeID(int idInicio, int idFim)
        {
            try
            {
                string sql = "SELECT * FROM CA_SEFAZ WHERE ID BETWEEN " + idInicio + " AND " + idFim;

                IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
                IList<CaSefazCDL> lista = query.List<CaSefazCDL>();

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public CaSefazCDL RetornaConsultaCNAEAprovada(string numeroConsulta)
        {
            try
            {
                string sql = "SELECT * FROM CA_SEFAZ WHERE ID = (SELECT MAX(ID) ID FROM CA_SEFAZ WHERE NUMERO_CONSULTA = '" + numeroConsulta + "' )";
                sql = sql + " AND ID_SITUACAO in ( 6 , 21 )";

                IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
                IList<CaSefazCDL> lista = query.List<CaSefazCDL>();

                if (lista.Count <= 0)
                    return null;

                return lista[0];
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public bool ConsultaCnaeAprovadaPMB(string numeroConsulta)
        {
            try
            {
                string sql = "SELECT *  FROM CA_SEFAZ WHERE NUMERO_CONSULTA = '" + numeroConsulta + "' AND ID_SITUACAO = 2";

                IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
                IList<CaSefazCDL> lista = query.List<CaSefazCDL>();

                if (lista.Count <= 0)
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool ExisteConsultaEmAnalise(string numeroConsulta)
        {
            try
            {
                string sql = "SELECT *  FROM CA_SEFAZ WHERE NUMERO_CONSULTA = '" + numeroConsulta + "' AND ID_SITUACAO = 5";

                IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
                IList<CaSefazCDL> lista = query.List<CaSefazCDL>();

                if (lista.Count <= 0)
                    return true;

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Retorna as consultas SEFAZ conforme os parâmetros informados.
        /// Caso for necessário, insira os parâmetros necessários para fazer a consulta.
        /// </summary>
        /// <param name="pIdPessoaRequerente"></param>
        /// <returns></returns>
        public IList<CaSefazCDL> RetornaConsultaCNAE(int? pIdPessoaRequerente)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.Append(@"SELECT sefaz.* FROM (
                                            SELECT MAX(ID) AS ID , NUMERO_CONSULTA FROM CA_SEFAZ A
                                            GROUP BY NUMERO_CONSULTA
                                            ORDER BY ID) A,
                                            CA_SEFAZ sefaz
                           WHERE A.ID = sefaz.ID ");


                //Adicionar aqui o tratamento dos parâmetros da consulta
                if (pIdPessoaRequerente.HasValue)
                    sql.Append("and sefaz.id_requerente = " + pIdPessoaRequerente.ToString());
                sql.Append(" ORDER BY DATA_CONSULTA DESC");

                IQuery query = this.CurrentSession.CreateSQLQuery(sql.ToString()).AddEntity(typeof(CaSefazCDL));
                IList<CaSefazCDL> lista = query.List<CaSefazCDL>();
                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        /// <summary>
        /// Retorna os IDs dos cnaes selecionados separados por virgula para utilizar em um SQL IN
        /// </summary>
        /// <param name="listaCnaesSelecionados"></param>
        /// <returns></returns>
        public String RetornaCnaesSelecionadosSQL(IList<CaSefazCnaeSelecionadoCDL> listaCnaesSelecionados)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                foreach (CaSefazCnaeSelecionadoCDL cnaesSelecionados in listaCnaesSelecionados)
                    sb.Append(cnaesSelecionados.Cnae.Id.ToString() + ", ");

                if (!string.IsNullOrEmpty(sb.ToString()))
                    sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);
                return sb.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public IList<CaSefazCDL> RetornaConsultasCNAEAtivas()
        {
            string sql = @"SELECT * FROM CA_SEFAZ WHERE NUMERO_CONSULTA <> 'TESTE' ORDER BY DATA_CONSULTA DESC, NUMERO_CONSULTA";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaSefazCDL));
            IList<CaSefazCDL> lista = query.List<CaSefazCDL>();
            return lista;
        }
    }
}
