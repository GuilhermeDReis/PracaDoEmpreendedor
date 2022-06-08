using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework.BLL;
using FEESC.Framework;
using NHibernate;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Cartografia.Consultas.Geral;
using FEESC.Model.BLL;
using FEESC.Model.BLL.Erp;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Cartografia.Consultas.Geral;
using FEESC.Model.CDL.Cartografia.Consultas.Lotear;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using Castle.DynamicProxy.Builder.CodeBuilder.SimpleAST;

namespace FEESC.Model.BLL.Cartografia.Consultas.Lotear
{
    public class CaConsultaLotearBLL : GenericBLL<CaConsultaLotearCDL>
    {


        #region Inicio consulta
        public CaConsultaLotearCDL GravaInicioConsulta(CaConsultaLotearCDL pConsulta, int? idPessoa, int? idContador)
        {
            ITransaction transacao = this.CurrentSession.BeginTransaction();
            try
            {
                this.CurrentSession.Clear();
                pConsulta.TipoConsultaImob = Singleton<CaTipoConsultaImobBLL>.Instance.RetornaTipoConsulta(CartografiaConstantes.ConsultaLotear);

                if (idPessoa.HasValue)
                    pConsulta.IdPessoa = idPessoa.Value;

                if (idContador.HasValue)
                    pConsulta.IdPessoaContador = idContador.Value;

                pConsulta.DataConsulta = DateTime.Now;
                pConsulta.Situacao = Singleton<CaSituacaoBLL>.Instance.SelectByKey((int)CartografiaConstantes.SituacaoConsulta.EmAndamento);
                this.Insert(pConsulta);

                this.CurrentSession.Clear();
                pConsulta.NumeroConsulta = "L" + pConsulta.Id.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString();
                pConsulta.Hash = Hash.gerarHash(pConsulta.NumeroConsulta + Hash.gerarSaltNumber());
                this.Update(pConsulta);


                transacao.Commit();
                return pConsulta;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region Métodos validar a consulta pra Lotear

        public static bool avaliaConsultaLotear(IList<ZonaInterferenciaLote> pInterferencias, IList<int> pZonas, out string msg)
        {
            msg = string.Empty;
            IList<CaZonaCDL> zonas = Singleton<CaZonaBLL>.Instance.InstanciaListaPorId(pZonas);
            List<String> descZonas = (zonas as List<CaZonaCDL>).Select(x => x.Cdzona).ToList();
            if (descZonas.Exists(x => x == "ZPA"))
            {
                msg = "Na Zona de Proteção Ambiental (ZPA) não serão permitios loteamentos, apenas desmembramentos.";
                return false;
            }

            foreach (var inter in pInterferencias)
            {
                CaZonaInterferenciaCDL interferencia = Singleton<CaZonaInterferenciaBLL>.Instance.SelectByKey(inter.IdZonaInterferencia);
                if (interferencia.NomeLayer == CartografiaConstantes.LayerRiscoGeologico)
                {
                    if (inter.Detalhe == CartografiaConstantes.GeologiaInterditada)
                    {
                        msg = "Área interditada pela secretaria de Geologia.";
                        return false;
                    }
                }
                if (interferencia.NomeLayer == CartografiaConstantes.OutrasRestricoesCityFigueiras)
                {
                    msg = "O imóvel está localizado em loteamento com restrições de atividades constantes no Memorial Descritivo do mesmo.";
                    return false;
                }
                if (interferencia.NomeLayer == CartografiaConstantes.LayerZEIS)
                {
                    msg = "O imóvel está localizado em loteamento irregular, onde não é permitido o fornecimento de alvará.";
                    return false;
                }
            }
            return true;
        }

        #endregion

        #region Métodos para gravação do endereço da consulta para lotear
        public CaConsultaLotearCDL GravaEndereco(CaConsultaLotearCDL pConsulta, IList<CaConsultaLoteCDL> pLotes, IList<RetornoPesquisaCartografica> pInterferencias, byte[] pImagemMapa, int? idPessoa, int? idContador)
        {
            ITransaction transacao = this.CurrentSession.BeginTransaction();

            try
            {
                if (pConsulta == null)
                    pConsulta = new CaConsultaLotearCDL();

                if (idPessoa.HasValue)
                    pConsulta.IdPessoa = idPessoa.Value;

                if (idContador.HasValue)
                    pConsulta.IdPessoaContador = idContador.Value;

                pConsulta.DataConsulta = DateTime.Now;
                pConsulta.ImagemMapa = pImagemMapa;

                Singleton<CaConsultaLotearBLL>.Instance.InsertOrUpdate(pConsulta);

                //Atualiza lista de lotes
                GravaLotesConsulta(pLotes, pConsulta, transacao);

                //Atualiza lista de interferências
                IList<CaConsultaInterferenciasCDL> consultaInterferencias;
                RemoveZonaInterferenciaConsulta(pConsulta, transacao);
                GravaZonasInterferencias(pInterferencias, pConsulta, out consultaInterferencias);

                //atualiza a lista de Patrimonios
                GravaPatrimoniosInterferencia(pInterferencias, pConsulta, consultaInterferencias);

                transacao.Commit();

                CurrentSession.Refresh(pConsulta);
                return pConsulta;
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                throw new Exception("Ocorreu o seguinte erro ao gravar os dados: " + ex.Message);
            }
        }

        private void GravaPatrimoniosInterferencia(IList<RetornoPesquisaCartografica> pInterferencias, CaConsultaLotearCDL pConsulta, IList<CaConsultaInterferenciasCDL> listaInterferencias)
        {
            try
            {
                foreach (var r in pInterferencias)
                {
                    CaConsultaInterferenciasCDL interferencia = BuscaInterferenciasConsultaLote(
                        listaInterferencias,
                        r.IdImovelLote,
                        Singleton<CaZonaInterferenciaBLL>.Instance.RetornaInterferenciaPorNomeLayer(CartografiaConstantes.LayerBufferPatriHist).Id
                    );

                    if (interferencia != null)
                        foreach (var p in r.Patrimonios)
                        {
                            CaInterferenciaPatrimonioCDL ip = new CaInterferenciaPatrimonioCDL();
                            ip.ConsultaInterferencia = interferencia;
                            ip.Patrimonio = p;

                            Singleton<CaInterferenciaPatrimonioBLL>.Instance.Insert(ip);
                        }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private CaConsultaInterferenciasCDL BuscaInterferenciasConsultaLote(IList<CaConsultaInterferenciasCDL> listaInterferencias, int idImovelLote, int idZonaInterferencia)
        {
            foreach (var i in listaInterferencias)
            {
                if (i.IdImovelLote == idImovelLote && i.ZonaInterferencia.Id == idZonaInterferencia)
                    return i;
            }

            return null;
        }

        private void GravaZonasInterferencias(IList<RetornoPesquisaCartografica> pInterferencias, CaConsultaLotearCDL pConsulta, out IList<CaConsultaInterferenciasCDL> consultaInterferencias)
        {
            consultaInterferencias = new List<CaConsultaInterferenciasCDL>();
            try
            {
                foreach (var r in pInterferencias)
                {
                    if (r.ZonasInterferencias != null)
                        foreach (var i in r.ZonasInterferencias)
                        {
                            CurrentSession.Clear();
                            CaConsultaInterferenciasCDL conInter = new CaConsultaInterferenciasCDL();
                            conInter.Consulta = pConsulta;
                            conInter.ZonaInterferencia = Singleton<CaZonaInterferenciaBLL>.Instance.SelectByKey(i.IdZonaInterferencia);
                            conInter.Detalhes = i.Detalhe;
                            conInter.IdImovelLote = r.IdImovelLote;
                            conInter.SituacaoInterferencia = Singleton<CaSituacaoBLL>.Instance.SelectByKey(i.IdSituacao);
                            conInter.DetalheInterferencia = Singleton<CaInterferenciaDetalheBLL>.Instance.SelectByKey(i.IdDetalheInterferencia);
                            Singleton<CaConsultaInterferenciasBLL>.Instance.Insert(conInter);
                            consultaInterferencias.Add(conInter);
                        }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void RemoveZonaInterferenciaConsulta(CaConsultaLotearCDL pConsulta, ITransaction transacao)
        {
            //apaga os patrimonios da interferencia
            string sql = "DELETE FROM CA_INTERFERENCIA_PATRIMONIO WHERE ID_CONSULTA_INTERFERENCIA IN(SELECT ID FROM CA_CONSULTA_INTERFERENCIAS WHERE ID_CONSULTA = " + pConsulta.Id + ")";
            ExecutaNaoQuery(sql, transacao);

            sql = "DELETE FROM CA_CONSULTA_INTERFERENCIAS WHERE ID_CONSULTA = " + pConsulta.Id.ToString();
            ExecutaNaoQuery(sql, transacao);
            CurrentSession.Refresh(pConsulta);
        }

        private void GravaLotesConsulta(IList<CaConsultaLoteCDL> pLotes, CaConsultaLotearCDL pConsulta, ITransaction transacao)
        {
            LimpaLotesConsulta(pConsulta.Id, transacao);
            InsereLotesConsulta(pLotes, pConsulta);
            GravaZoneamentosDosLotes(pLotes);
        }

        private void GravaZoneamentosDosLotes(IList<CaConsultaLoteCDL> pLotes)
        {
            try
            {
                foreach (CaConsultaLoteCDL lote in pLotes)
                {
                    if (lote.Zonas != null)
                        foreach (CaZonaCDL zona in lote.Zonas)
                        {
                            CurrentSession.Clear();
                            CaConsultaLoteZonaCDL zonaLote = new CaConsultaLoteZonaCDL();
                            zonaLote.Zona = zona;
                            zonaLote.ConsultaLote = lote;
                            Singleton<CaConsultaLoteZonaBLL>.Instance.Insert(zonaLote);
                        }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void LimpaLotesConsulta(int pIdConsulta, ITransaction transacao)
        {
            try
            {
                IList<CaConsultaLoteCDL> lotes = Singleton<CaConsultaLoteBLL>.Instance.RetornaListaLotesConsulta(pIdConsulta);
                foreach (CaConsultaLoteCDL lote in lotes)
                {
                    CurrentSession.Clear();
                    LimpaZonaeamentoLoteConsulta(lote.Id, transacao);
                    Singleton<CaConsultaLoteBLL>.Instance.Delete(lote);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void LimpaZonaeamentoLoteConsulta(int lote, ITransaction transacao)
        {
            if (lote > 0)
            {
                Singleton<CaConsultaLoteZonaBLL>.Instance.ApagaLoteZonaConsulta(lote, transacao);
            }
        }

        private void InsereLotesConsulta(IList<CaConsultaLoteCDL> pLotes, CaConsultaLotearCDL pConsulta)
        {
            try
            {
                foreach (CaConsultaLoteCDL lote in pLotes)
                {
                    CurrentSession.Clear();
                    lote.Consulta = pConsulta;
                    Singleton<CaConsultaLoteBLL>.Instance.Insert(lote);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region Métodos para gravação das informações da FAEMA Licenciamento

        public void GravaDadosFaemaLicenciamento(CaConsultaLotearCDL pConsulta, Dictionary<string, string> pFormulario, IList<int> pAdequacao)
        {
            ITransaction transacao = this.CurrentSession.BeginTransaction();
            try
            {
                //limpa os dados de atividade da consulta
                IList<CaConsultaLotearAtivFaemaCDL> listaAtivFaema = Singleton<CaConsultaLotearAtivFaemaBLL>.Instance.retornaAtividadesFaemaConsulta(pConsulta.Id);
                if (listaAtivFaema != null)
                {
                    foreach (var ativ in listaAtivFaema)
                    {
                        if (ativ.Consema != null) //não é industrial
                        {
                            //excluir adequação com base no id_consulta_ativ_faema
                            Singleton<CaConsultaFaemaAdequacaoBLL>.Instance.excluirAdequacoesAtivFaemaConsulta(ativ.Id, transacao);

                            //excluir atividade
                            Singleton<CaConsultaLotearAtivFaemaBLL>.Instance.Delete(ativ);
                        }
                    }
                }

                //limpa os campos da consulta
                IList<CaConsultaCampoCDL> listaCampos = Singleton<CaConsultaCampoBLL>.Instance.retornaCamposConsultaSecretaria(pConsulta.Id, 5, 4);
                if (listaCampos != null)
                    foreach (var c in listaCampos)
                    {
                        Singleton<CaConsultaCampoBLL>.Instance.Delete(c);
                    }

                foreach (var a in pAdequacao)
                {
                    CaAdequacaoAtivZonaCDL adequacao = Singleton<CaAdequacaoAtivZonaBLL>.Instance.SelectByKey(a);

                    CaConsultaLotearAtivFaemaCDL consultaFaema = new CaConsultaLotearAtivFaemaCDL();
                    consultaFaema.Consema = Singleton<FmConsemaBLL>.Instance.SelectByKey(adequacao.Atividade);
                    consultaFaema.Consulta = pConsulta;
                    consultaFaema.ObjAdequacao = adequacao;

                    //Insere CONSEMA
                    Singleton<CaConsultaLotearAtivFaemaBLL>.Instance.Insert(consultaFaema);

                    GravaAdequacaoFaemaLicenciamento(consultaFaema, adequacao);
                }

                GravaFormularioFaema(pConsulta, pFormulario);
                transacao.Commit();
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                throw new Exception(ex.Message);
            }
        }

        private void GravaAdequacaoFaemaLicenciamento(CaConsultaLotearAtivFaemaCDL pAtivFaema, CaAdequacaoAtivZonaCDL pAdequacao)
        {
            try
            {
                CaConsultaFaemaAdequacaoCDL adequacaoFaema = new CaConsultaFaemaAdequacaoCDL();

                adequacaoFaema.Adequacao = pAdequacao;
                adequacaoFaema.ConsultaAtivFaema = pAtivFaema;
                Singleton<CaConsultaFaemaAdequacaoBLL>.Instance.Insert(adequacaoFaema);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #endregion

        private void GravaFormularioFaema(CaConsultaLotearCDL pConsulta, Dictionary<string, string> pFormulario)
        {
            try
            {
                foreach (var obj in pFormulario)
                {
                    CaConsultaCampoCDL consultaCampo = new CaConsultaCampoCDL();
                    consultaCampo.Campo = Singleton<CaCampoBLL>.Instance.SelectByKey(Convert.ToInt32(obj.Key));
                    consultaCampo.Consulta = pConsulta;
                    consultaCampo.Secretaria = Singleton<GnSecretariaBLL>.Instance.SelectByKey(CartografiaConstantes.SecFaema);
                    consultaCampo.Valor = obj.Value;
                    Singleton<CaConsultaCampoBLL>.Instance.Insert(consultaCampo);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #region Métodos de pesquisa por consulta

        public IList<CaConsultaConstruirCDL> FiltraConsultas(int? idPessoa)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(@"SELECT * FROM CA_CONSULTA WHERE  ID_TIPO_CONSULTA_IMOB = " + CartografiaConstantes.ConsultaLotear.ToString());

            if (idPessoa.HasValue)
                sql.Append(" and ID_PESSOA = " + idPessoa.ToString());

            sql.Append(" ORDER BY ID DESC ");

            IQuery query = this.CurrentSession.CreateSQLQuery(sql.ToString()).AddEntity(typeof(CaConsultaConstruirCDL));
            IList<CaConsultaConstruirCDL> lista = query.List<CaConsultaConstruirCDL>();

            return lista;
        }

        public bool ExisteQuestoesPreenchidasConsulta(int pIdConsulta)
        {
            bool a = QuestoesPreenchidasConsulta(pIdConsulta);
            bool b = QuestoesMeioAmbPreenchidasConsulta(pIdConsulta);

            if (a || b)
                return true;
            else
                return false;

        }

        public bool QuestoesPreenchidasConsulta(int pIdConsulta)
        {
            string sql = "SELECT * FROM CA_CONSULTA_QUESTIONARIO WHERE ID_CONSULTA = " + pIdConsulta.ToString();
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaConsultaQuestionarioCDL));
            IList<CaConsultaQuestionarioCDL> lista = query.List<CaConsultaQuestionarioCDL>();

            if (lista.Count > 0)
            {
                return true;
            }
            else
                return false;
        }

        public bool QuestoesMeioAmbPreenchidasConsulta(int pIdConsulta)
        {
            string sql2 = "SELECT * FROM CA_CONSULTA_QUEST_MEIO_AMB WHERE ID_CONSULTA = " + pIdConsulta.ToString();
            IQuery query2 = this.CurrentSession.CreateSQLQuery(sql2).AddEntity(typeof(CaConsultaQuestMeioAmbCDL));
            IList<CaConsultaQuestMeioAmbCDL> lista2 = query2.List<CaConsultaQuestMeioAmbCDL>();

            if (lista2.Count > 0)
            {
                return true;
            }
            else
                return false;
        }

        #endregion

        #region Métodos para avaliação da consulta

        public void OficializaConsultaLotear(CaConsultaLotearCDL _consulta)
        {
            try
            {
                _consulta.Finalizada = true;
                this.Update(_consulta);
            }
            catch (Exception ex)
            {
                throw new Exception("Problemas ao oficializar a consulta. Erro: " + ex.Message, ex.InnerException);
            }
        }


        public string AvaliaConsultaLotear(CaConsultaLotearCDL pConsulta, int? pUsuarioLogado)
        {

            StringBuilder msgInadequada = new StringBuilder();
            //this.CurrentSession.Clear();
            //CurrentSession.Refresh(pConsulta);            
            int situacaoZonaInterferencia = AvaliaZonaInterferencia(pConsulta, ref msgInadequada);
            pConsulta.Situacao = Singleton<CaSituacaoBLL>.Instance.SelectByKey(situacaoZonaInterferencia);
            try
            {
                Update(pConsulta);
                //CurrentSession.Refresh(pConsulta);
                Singleton<CaHistoricoConsultaBLL>.Instance.RegistraHistorico(pConsulta, null, msgInadequada.ToString(), situacaoZonaInterferencia, pUsuarioLogado);
                return msgInadequada.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public int AvaliaZonaInterferencia(CaConsultaLotearCDL pConsulta, ref StringBuilder msgInadequada)
        {
            IList<CaConsultaInterferenciasCDL> interferencias = Singleton<CaConsultaInterferenciasBLL>.Instance.RetornaTodasInterferenciasConsulta(pConsulta.Id);
            int retorno = (int)CartografiaConstantes.SituacaoConsulta.Adequada;
            foreach (var inter in interferencias)
            {
                if (inter.SituacaoInterferencia != null)
                {
                    if ((inter.SituacaoInterferencia.Id != (int)CartografiaConstantes.SituacaoConsulta.Inadequada) &&
                         (inter.SituacaoInterferencia.Id != (int)CartografiaConstantes.SituacaoConsulta.Adequada))
                    {
                        msgInadequada.Append("Interferência: " + inter.ZonaInterferencia.Descricao + " - Situação: " + inter.SituacaoInterferencia.Descricao);
                        if (inter.ZonaInterferencia.Secretaria != null)
                            msgInadequada.Append(" - Secretaria: " + inter.ZonaInterferencia.Secretaria.Descricao + "; \n \n");
                        retorno = (int)CartografiaConstantes.SituacaoConsulta.AnaliseSEFAZ;
                    }
                    else
                        if (inter.SituacaoInterferencia.Id == (int)CartografiaConstantes.SituacaoConsulta.Inadequada)
                        {
                            msgInadequada.Append("Interferência: " + inter.ZonaInterferencia.Descricao + " - Situação: " + inter.SituacaoInterferencia.Descricao);
                            if (inter.ZonaInterferencia.Secretaria != null)
                                msgInadequada.Append(" - Secretaria: " + inter.ZonaInterferencia.Secretaria.Descricao + "; \n \n");
                            return inter.SituacaoInterferencia.Id;
                        }
                }
                else
                    throw new Exception("Não há uma situação definida para a zona de interferência " + inter.DescInterferencia);
            }
            return retorno;
        }

        private int AvaliaFaema(CaConsultaLotearCDL pConsulta, ref StringBuilder msgInadequada)
        {
            return (int)CartografiaConstantes.SituacaoConsulta.Adequada;
        }

        #endregion

        #region Métodos para geração do lançamento da consula


        public void FinalizaConsulta(CaConsultaLotearCDL consulta)
        {
            Singleton<CaConsultaInterferenciasBLL>.Instance.atualizaSituacaoInterferenciaDaConsultaLotear(consulta.Id);
            consulta.Finalizada = true;
            AvaliaConsultaLotear(consulta, null);
            this.Update(consulta);
        }


        /// <summary>
        /// Gera o lançamento da consulta de viabilidade para estabelecer.
        /// o retorno é o ID_LANCAMENTO.
        /// </summary>
        /// <param name="_consulta"></param>
        /// <param name="transacao"></param>
        /// <returns></returns>
        public int GeraLancamentoConsulta(CaConsultaLotearCDL _consulta, ITransaction transacao)
        {
            //ITransaction transacao = this.CurrentSession.BeginTransaction();

            //Geração do processo e do lançamento da taxa da consulta web para estabelecer
            try
            {
                Int32 chaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(_consulta.IdPessoa);
                if (chaveErp > 0)
                {
                    if (_consulta.Lancamento == null)
                    {
                        Int32 idLanc = FEESC.Model.BLL.Cartografia.Consultas.Geral.GeraLancamentoConsulta.GeraProcessoELancamentoConsulta(chaveErp, _consulta.IdPessoa, "Consulta viabilidade - Lotear. Sistema de consultas Web", 1, 61006, 1, _consulta.Id, transacao);
                        _consulta.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLanc);
                        this.Update(_consulta);
                        return idLanc;
                    }
                    else
                        return _consulta.Lancamento.Id;
                }
                else
                    throw new Exception("Não foi possível localizar o requerente na base de dados.");
            }
            catch (Exception ex)
            {
                //transacao.Rollback();
                throw new Exception("Problemas ao gerar o processo da consulta. Erro: " + ex.Message, ex.InnerException);
            }
        }
        #endregion

        #region Métodos para lotes sem desenho na cartografia

        public void enviaParaAnaliseCroqui(CaConsultaLotearCDL consulta)
        {
            consulta.Situacao = Singleton<CaSituacaoBLL>.Instance.SelectByKey((int)CartografiaConstantes.SituacaoConsulta.AguardandoAnaliseCroqui);
            Update(consulta);
        }

        #endregion
    }
}
