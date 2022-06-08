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
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Model.BLL.Cartografia.Consultas.Construir
{
    public class CaConsultaConstruirBLL : GenericBLL<CaConsultaConstruirCDL>
    {


        #region Inicio consulta
        public CaConsultaConstruirCDL GravaInicioConsulta(CaConsultaConstruirCDL pConsulta, int? idPessoa, int? idContador, EnumTipoConsultaConstruir pTipoConsulta)
        {

            ITransaction transacao = this.CurrentSession.BeginTransaction();
            try
            {
                this.CurrentSession.Clear();
                pConsulta.TipoConsultaImob = Singleton<CaTipoConsultaImobBLL>.Instance.RetornaTipoConsulta(CartografiaConstantes.ConsultaConstruir);
                pConsulta.TipoConsultaConstruir = pTipoConsulta;

                if (idPessoa.HasValue)
                    pConsulta.IdPessoa = idPessoa.Value;

                if (idContador.HasValue)
                    pConsulta.IdPessoaContador = idContador.Value;

                pConsulta.DataConsulta = DateTime.Now;
                pConsulta.Situacao = Singleton<CaSituacaoBLL>.Instance.SelectByKey((int)CartografiaConstantes.SituacaoConsulta.EmAndamento);
                this.Insert(pConsulta);

                this.CurrentSession.Clear();
                pConsulta.NumeroConsulta = "C" + pConsulta.Id.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString();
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

        #region Métodos para gravação do endereço da consulta para construir
        public CaConsultaConstruirCDL GravaEndereco(CaConsultaConstruirCDL pConsulta, IList<CaConsultaLoteCDL> pLotes, IList<RetornoPesquisaCartografica> pInterferencias, byte[] pImagemMapa, int? idPessoa, int? idContador)
        {
            this.CurrentSession.Clear();
            ITransaction transacao = this.CurrentSession.BeginTransaction();

            try
            {
                if (pConsulta == null)
                    pConsulta = new CaConsultaConstruirCDL();

                if (idPessoa.HasValue)
                    pConsulta.IdPessoa = idPessoa.Value;

                if (idContador.HasValue)
                    pConsulta.IdPessoaContador = idContador.Value;

                pConsulta.DataConsulta = DateTime.Now;
                pConsulta.ImagemMapa = pImagemMapa;

                Singleton<CaConsultaConstruirBLL>.Instance.InsertOrUpdate(pConsulta);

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

        private void GravaPatrimoniosInterferencia(IList<RetornoPesquisaCartografica> pInterferencias, CaConsultaConstruirCDL pConsulta, IList<CaConsultaInterferenciasCDL> listaInterferencias)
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

        private void GravaZonasInterferencias(IList<RetornoPesquisaCartografica> pInterferencias, CaConsultaConstruirCDL pConsulta, out IList<CaConsultaInterferenciasCDL> consultaInterferencias)
        {
            consultaInterferencias = new List<CaConsultaInterferenciasCDL>();
            try
            {
                foreach (var r in pInterferencias)
                {
                    if (r.ZonasInterferencias != null)
                        foreach (var i in r.ZonasInterferencias)
                        {                            
                            CaConsultaInterferenciasCDL conInter = new CaConsultaInterferenciasCDL();
                            conInter.Consulta = pConsulta;
                            conInter.ZonaInterferencia = Singleton<CaZonaInterferenciaBLL>.Instance.SelectByKey(i.IdZonaInterferencia);
                            conInter.Detalhes = i.Detalhe;
                            conInter.IdImovelLote = r.IdImovelLote;                            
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

        private void RemoveZonaInterferenciaConsulta(CaConsultaConstruirCDL pConsulta, ITransaction transacao)
        {
            //apaga os patrimonios da interferencia
            string sql = "DELETE FROM CA_INTERFERENCIA_PATRIMONIO WHERE ID_CONSULTA_INTERFERENCIA IN(SELECT ID FROM CA_CONSULTA_INTERFERENCIAS WHERE ID_CONSULTA = " + pConsulta.Id + ")";
            ExecutaNaoQuery(sql, transacao);

            sql = "DELETE FROM CA_CONSULTA_INTERFERENCIAS WHERE ID_CONSULTA = " + pConsulta.Id.ToString();
            ExecutaNaoQuery(sql, transacao);
            CurrentSession.Refresh(pConsulta);
        }

        private void GravaLotesConsulta(IList<CaConsultaLoteCDL> pLotes, CaConsultaConstruirCDL pConsulta, ITransaction transacao)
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

        private void InsereLotesConsulta(IList<CaConsultaLoteCDL> pLotes, CaConsultaConstruirCDL pConsulta)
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

        #region Métodos para gravação dos dados do SEPLAN na consulta

        public CaConsultaConstruirCDL GravaDadosSeplan(CaConsultaConstruirCDL pConsulta, IList<Int32> pIdsUso, int? pIdPessoa, int? pIdContador)
        {
            ITransaction transacao = this.CurrentSession.BeginTransaction();
            try
            {
                Singleton<CaConsultaConstruirBLL>.Instance.CurrentSession.Clear();
                Singleton<CaConsultaConstruirBLL>.Instance.CurrentSession.Refresh(pConsulta);
                LimpaListaUsoSeplan(pConsulta);
                IList<CaAtividadeSeplanCDL> usoSeplan = Singleton<CaAtividadeSeplanBLL>.Instance.RetornaUsoPorId(pIdsUso);

                if (pIdPessoa.HasValue)
                    pConsulta.IdPessoa = pIdPessoa.Value;

                if (pIdContador.HasValue)
                    pConsulta.IdPessoaContador = pIdContador.Value;

                foreach (var uso in usoSeplan)
                {
                    Singleton<CaConsultaConstruirUsoSeplanBLL>.Instance.CurrentSession.Clear();
                    CaConsultaConstruirUsoSeplanCDL usoConsulta = new CaConsultaConstruirUsoSeplanCDL();
                    usoConsulta.AtividadeSeplan = uso;
                    usoConsulta.Consulta = pConsulta;
                    pConsulta.AtividadesSeplan.Add(usoConsulta);
                    Singleton<CaConsultaConstruirUsoSeplanBLL>.Instance.InsertOrUpdate(usoConsulta);
                }
                CurrentSession.Clear();
                //this.CurrentSession.Refresh(pConsulta);
                pConsulta.DataConsulta = DateTime.Now;
                pConsulta.TipoConsultaFaema = EnumTipoConsultaFAEMA.Nenhum;
                Singleton<CaConsultaConstruirBLL>.Instance.Update(pConsulta);
                transacao.Commit();
                return pConsulta;
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                throw new Exception("Erro ao gravar o uso do SEPLAN na consulta" + ex.Message);
            }
        }

        private void LimpaListaUsoSeplan(CaConsultaConstruirCDL pConsulta)
        {
            if (pConsulta.AtividadesSeplan != null)
            {
                foreach (var usoConsulta in pConsulta.AtividadesSeplan)
                {
                    CurrentSession.Clear();
                    Singleton<CaConsultaConstruirUsoSeplanBLL>.Instance.Delete(usoConsulta);
                }
                pConsulta.AtividadesSeplan.Clear();
            }
        }

        #endregion

        #region Métodos para gravação das informações da FAEMA Licenciamento

        public void GravaDadosFaemaLicenciamento(CaConsultaConstruirCDL pConsulta, Dictionary<string, string> pFormulario, IList<int> pAdequacao, ITransaction transacao)
        {            
            try
            {
                //limpa os dados de atividade da consulta
                IList<CaConsultaConstruirAtivFaemaCDL> listaAtivFaema = Singleton<CaConsultaConstruirAtivFaemaBLL>.Instance.retornaAtividadesFaemaConsulta(pConsulta.Id);
                if (listaAtivFaema != null)
                {
                    foreach (var ativ in listaAtivFaema)
                    {
                        if (ativ.Consema != null) //não é industrial
                        {
                            //excluir adequação com base no id_consulta_ativ_faema
                            Singleton<CaConsultaFaemaAdequacaoBLL>.Instance.excluirAdequacoesAtivFaemaConsulta(ativ.Id, transacao);

                            //excluir atividade
                            CurrentSession.Clear();
                            Singleton<CaConsultaConstruirAtivFaemaBLL>.Instance.Delete(ativ);
                        }
                    }
                }

                //limpa os campos da consulta
                IList<CaConsultaCampoCDL> listaCampos = Singleton<CaConsultaCampoBLL>.Instance.retornaCamposConsultaSecretaria(pConsulta.Id, 5, 4);
                if (listaCampos != null)
                    foreach (var c in listaCampos)
                    {
                        CurrentSession.Clear();
                        Singleton<CaConsultaCampoBLL>.Instance.Delete(c);
                    }

                foreach (var a in pAdequacao)
                {
                    CurrentSession.Clear();
                    CaAdequacaoAtivZonaCDL adequacao = Singleton<CaAdequacaoAtivZonaBLL>.Instance.SelectByKey(a);

                    CaConsultaConstruirAtivFaemaCDL consultaFaema = new CaConsultaConstruirAtivFaemaCDL();
                    consultaFaema.Consema = Singleton<FmConsemaBLL>.Instance.SelectByKey(adequacao.Atividade);
                    consultaFaema.Consulta = pConsulta;
                    consultaFaema.ObjAdequacao = adequacao;

                    //Insere CONSEMA
                    Singleton<CaConsultaConstruirAtivFaemaBLL>.Instance.Insert(consultaFaema);

                    GravaAdequacaoFaemaLicenciamento(consultaFaema, adequacao);
                }

                GravaFormularioFaema(pConsulta, pFormulario);
                
            }
            catch (Exception ex)
            {                
                throw new Exception(ex.Message);
            }
        }

        private void GravaAdequacaoFaemaLicenciamento(CaConsultaConstruirAtivFaemaCDL pAtivFaema, CaAdequacaoAtivZonaCDL pAdequacao)
        {
            try
            {
                CurrentSession.Clear();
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

        #region Métodos para gravação das informações da FAEMA Indústria



        public bool GravaDadosFaemaIndustria(CaConsultaConstruirCDL pConsulta, Dictionary<string, string> pFormulario, IList<int> pAdequacaoIndustria,
            IList<int> pListaEquipamentoSonoro, IList<int> pListaAdequacaoPotSonoro)
        {
            ITransaction transacao = this.CurrentSession.BeginTransaction();
            try
            {

                //quando fazer um update, não criar uma nova instancia, usar a q puxou do banco
                //ITAQUERA
                RemoveDadosAntigosConsultaFaemaIdustria(pConsulta, transacao);
                CaConsultaConstruirAtivFaemaCDL consultaFaema = null;

                if (!Singleton<CaConsultaConstruirAtivFaemaBLL>.Instance.ExisteAtividadeIndustria(pConsulta))
                {
                    CurrentSession.Clear();
                    consultaFaema = new CaConsultaConstruirAtivFaemaCDL();
                    consultaFaema.Consema = null;
                    consultaFaema.Consulta = pConsulta;
                    Singleton<CaConsultaConstruirAtivFaemaBLL>.Instance.Insert(consultaFaema);
                }
                else
                {
                    consultaFaema = Singleton<CaConsultaConstruirAtivFaemaBLL>.Instance.RetornaAtividadeIndustria(pConsulta);
                }
                CurrentSession.Clear();

                IList<FmGrupoPotencialSonoroCDL> listaGrupoPotSonoro = Singleton<FmGrupoPotencialSonoroBLL>.Instance.RetornaListaPorId(pListaEquipamentoSonoro);
                GravaFormularioFaema(pConsulta, pFormulario);
                GravaPotencialSonoroFaemaIndustria(listaGrupoPotSonoro, consultaFaema);
                GravaAdequacaoFaemaIndustria(consultaFaema, pAdequacaoIndustria);
                GravaAdequacaoFaemaIndustriaPotSonoro(pListaAdequacaoPotSonoro, consultaFaema);
                transacao.Commit();

                this.CurrentSession.Refresh(pConsulta);
                this.CurrentSession.Refresh(consultaFaema);

                return true;
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                throw new Exception(ex.Message);
            }
        }

        private void GravaAdequacaoFaemaIndustria(CaConsultaConstruirAtivFaemaCDL pAtivFaema, IList<int> pAdequacaoIndustria)
        {
            try
            {
                foreach (var id in pAdequacaoIndustria)
                {
                    CurrentSession.Clear();
                    CaAdequacaoAtivZonaCDL adequacao = Singleton<CaAdequacaoAtivZonaBLL>.Instance.SelectByKey(id);
                    CaConsultaFaemaAdequacaoCDL adequacaoFaema = new CaConsultaFaemaAdequacaoCDL();
                    adequacaoFaema.AdequacaoPotSonoro = null;
                    adequacaoFaema.Adequacao = adequacao;
                    adequacaoFaema.ConsultaAtivFaema = pAtivFaema;
                    Singleton<CaConsultaFaemaAdequacaoBLL>.Instance.Insert(adequacaoFaema);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void GravaAdequacaoFaemaIndustriaPotSonoro(IList<int> pIdListaAdequacaoPotSonoro, CaConsultaConstruirAtivFaemaCDL pAtivFaema)
        {
            try
            {
                IList<CaPortePotSonoroCDL> lista = Singleton<CaPortePotSonoroBLL>.Instance.RetornaPorteSonoroPorId(pIdListaAdequacaoPotSonoro);
                foreach (var porte in lista)
                {
                    CurrentSession.Clear();
                    CaConsultaFaemaAdequacaoCDL adequacao = new CaConsultaFaemaAdequacaoCDL();
                    adequacao.Adequacao = null;
                    adequacao.AdequacaoPotSonoro = porte;
                    adequacao.ConsultaAtivFaema = pAtivFaema;
                    Singleton<CaConsultaFaemaAdequacaoBLL>.Instance.Insert(adequacao);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void GravaFormularioFaema(CaConsultaConstruirCDL pConsulta, Dictionary<string, string> pFormulario)
        {
            try
            {
                foreach (var obj in pFormulario)
                {
                    CurrentSession.Clear();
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

        private void GravaPotencialSonoroFaemaIndustria(IList<FmGrupoPotencialSonoroCDL> pListaPotSonoro, CaConsultaConstruirAtivFaemaCDL pAtivFaema)
        {
            try
            {
                foreach (var pot in pListaPotSonoro)
                {
                    CurrentSession.Clear();
                    CaConsultaFaemaPotSonoroCDL consultaPotSonoro = new CaConsultaFaemaPotSonoroCDL();
                    consultaPotSonoro.ConsultaAtivFaema = pAtivFaema;
                    consultaPotSonoro.GrupoPotencialSonoro = pot;
                    Singleton<CaConsultaFaemaPotSonoroBLL>.Instance.Insert(consultaPotSonoro);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void RemoveDadosAntigosConsultaFaemaIdustria(CaConsultaConstruirCDL pConsulta, ITransaction transacao)
        {
            if (pConsulta.AtividadesFaema != null)
                if (pConsulta.AtividadesFaema.Count > 0)
                {
                    RemoveConsultaCampoIndustria(pConsulta, transacao);
                    RemoveDadosFaemaAdequacaoIndustria(pConsulta, transacao);
                    RemoveDadosFaemaPotSonoro(pConsulta, transacao);
                }
        }

        private void RemoveConsultaCampoIndustria(CaConsultaConstruirCDL pConsulta, ITransaction transacao)
        {
            string sql = @"DELETE FROM CA_CONSULTA_CAMPO WHERE id_atividade = 0 and id_secretaria = 5 and ID_CONSULTA = " + pConsulta.Id.ToString();
            try
            {
                ExecutaNaoQuery(sql, transacao);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void RemoveDadosFaemaPotSonoro(CaConsultaConstruirCDL pConsulta, ITransaction transacao)
        {
            try
            {
                string sql = string.Empty;
                if (pConsulta.AtividadesFaema[0].Consema == null)
                    sql = @"DELETE FROM CA_CONSULTA_FAEMA_POT_SONORO WHERE ID_CONSULTA_ATIV_FAEMA = " + pConsulta.AtividadesFaema[0].Id.ToString();
                else
                {
                    foreach (var ativ in pConsulta.AtividadesFaema)
                    {
                        if (ativ.Consema == null)
                            sql = @"DELETE FROM CA_CONSULTA_FAEMA_POT_SONORO WHERE ID_CONSULTA_ATIV_FAEMA = " + ativ.Id.ToString();
                    }
                }
                if (!string.IsNullOrEmpty(sql))
                {

                    ExecutaNaoQuery(sql, transacao);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void RemoveDadosFaemaAdequacaoIndustria(CaConsultaConstruirCDL pConsulta, ITransaction transacao)
        {

            string sql = @"DELETE FROM ca_consulta_faema_adequacao a
                          WHERE a.id_consulta_ativ_faema IN (SELECT faema.ID
                                                              FROM ca_consulta_faema_adequacao fa INNER JOIN ca_consulta_ativ_faema faema
                                                                   ON (faema.ID =
                                                                          fa.id_consulta_ativ_faema
                                                                      )
                                                                   INNER JOIN ca_consulta consulta
                                                                   ON (consulta.ID =
                                                                                 faema.id_consulta
                                                                      )
                                                             WHERE consulta.ID = " + pConsulta.Id.ToString() + ")";
            try
            {
                ExecutaNaoQuery(sql, transacao);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        #endregion

        #region Métodos de pesquisa por consulta

        public IList<CaConsultaConstruirCDL> FiltraConsultas(int? idPessoa)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(@"SELECT * FROM CA_CONSULTA WHERE  ID_TIPO_CONSULTA_IMOB = " + CartografiaConstantes.ConsultaConstruir.ToString());

            if (idPessoa.HasValue)
                sql.Append(" and ID_PESSOA = " + idPessoa.ToString());

            sql.Append(" ORDER BY ID DESC ");

            IQuery query = this.CurrentSession.CreateSQLQuery(sql.ToString()).AddEntity(typeof(CaConsultaConstruirCDL));
            IList<CaConsultaConstruirCDL> lista = query.List<CaConsultaConstruirCDL>();

            return lista;
        }

        public IList<ConsultaCDL> RetornaConsultasPessoa(int? idPessoa, int tipoConsulta)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append(@"SELECT * FROM CA_CONSULTA WHERE  ID_TIPO_CONSULTA_IMOB = " + tipoConsulta);

            if (idPessoa.HasValue)
                sql.Append(" and ID_PESSOA = " + idPessoa.ToString());

            sql.Append(" ORDER BY ID DESC ");

            IQuery query = this.CurrentSession.CreateSQLQuery(sql.ToString()).AddEntity(typeof(ConsultaCDL));
            IList<ConsultaCDL> lista = query.List<ConsultaCDL>();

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

        public string AvaliaConsultaConstruir(CaConsultaConstruirCDL pConsulta, int? pUsuarioLogado)
        {
            StringBuilder msgInadequada = new StringBuilder();
            this.CurrentSession.Clear();
            CurrentSession.Refresh(pConsulta);
            int situacaoFaema = AvaliaFaema(pConsulta, ref msgInadequada);
            int situacaoZonaInterferencia = AvaliaZonaInterferencia(pConsulta, ref msgInadequada);
            if (pConsulta.TipoConsultaFaema == EnumTipoConsultaFAEMA.NaoConheceAtividadeExecutadaNoLocal)
            {
                pConsulta.Situacao = Singleton<CaSituacaoBLL>.Instance.SelectByKey((int)CartografiaConstantes.SituacaoConsulta.ConsultaEspeculativa);
                msgInadequada.Append("Consulta considerada especulativa. Não conhece atividade que será executada no local");
            }

            if (situacaoFaema != (int)CartografiaConstantes.SituacaoConsulta.Adequada)
            {
                pConsulta.Situacao = Singleton<CaSituacaoBLL>.Instance.SelectByKey(situacaoFaema);
            }
            else
                pConsulta.Situacao = Singleton<CaSituacaoBLL>.Instance.SelectByKey(situacaoZonaInterferencia);
            try
            {
                Update(pConsulta);
                //CurrentSession.Refresh(pConsulta);
                Singleton<CaHistoricoConsultaBLL>.Instance.RegistraHistorico(pConsulta, null, msgInadequada.ToString(), pConsulta.Situacao.Id, pUsuarioLogado);
                return msgInadequada.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public int AvaliaZonaInterferencia(CaConsultaConstruirCDL pConsulta, ref StringBuilder msgInadequada)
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
                            msgInadequada.Append(" - Secretaria: " + inter.ZonaInterferencia.Secretaria.Descricao);
                        retorno = (int)CartografiaConstantes.SituacaoConsulta.AnaliseSEFAZ;
                    }
                    else
                        if (inter.SituacaoInterferencia.Id == (int)CartografiaConstantes.SituacaoConsulta.Inadequada)
                        {
                            msgInadequada.Append("Interferência: " + inter.ZonaInterferencia.Descricao + " - Situação: " + inter.SituacaoInterferencia.Descricao);
                            if (inter.ZonaInterferencia.Secretaria != null)
                                msgInadequada.Append(" - Secretaria: " + inter.ZonaInterferencia.Secretaria.Descricao);
                            return inter.SituacaoInterferencia.Id;
                        }
                }
                else {
                    //Caso tenha zonas de interferências e não tenha situação, a consulta será considerada como ESPECULATIVA, pois somente a oficialização da consulta configura a situação das interferências
                    return (int)CartografiaConstantes.SituacaoConsulta.ConsultaEspeculativa;
                }

            }
            return retorno;
        }

        private int AvaliaFaema(CaConsultaConstruirCDL pConsulta, ref StringBuilder msgInadequada)
        {
            StringBuilder sb = new StringBuilder();
            bool AdequacaoFaema = true;
            if (pConsulta.AtividadesFaema != null)
            {
                if (Singleton<CaConsultaConstruirAtivFaemaBLL>.Instance.ExisteAtividadeIndustria(pConsulta))
                {
                    if (pConsulta.AtividadesFaema.Count > 0)
                        AdequacaoFaema = FaemaIndustriaAdequado(pConsulta.Id);
                }
                else
                    AdequacaoFaema = true;
            }
            else
                AdequacaoFaema = true;


            if (AdequacaoFaema)
            {
                return (int)CartografiaConstantes.SituacaoConsulta.Adequada;
            }
            else
            {
                msgInadequada.Append("FAEMA: Inadequada; ");
                return (int)CartografiaConstantes.SituacaoConsulta.Inadequada;
            }
        }

        private bool FaemaIndustriaAdequado(int pIdConsulta)
        {
            bool industria = false;
            bool potSonoro = false;

            IList<CaConsultaFaemaAdequacaoCDL> adequacoes = Singleton<CaConsultaFaemaAdequacaoBLL>.Instance.retornaAdequacoesConsulta(pIdConsulta);
            foreach (var adequacao in adequacoes)
            {
                if (adequacao.Adequacao != null)
                {
                    if (adequacao.Adequacao.Situacao == "A")
                        industria = true;
                }
                else
                    if (adequacao.AdequacaoPotSonoro != null)
                        potSonoro = adequacao.AdequacaoPotSonoro.Adequacao;
            }

            return (industria && potSonoro);

        }

        #endregion

        #region Métodos para geração do lançamento da consula

        public void OficializaConsultaConstruir(CaConsultaConstruirCDL _consulta)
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

        public void FinalizaConsulta(CaConsultaConstruirCDL consulta)
        {
            Singleton<CaConsultaInterferenciasBLL>.Instance.atualizaSituacaoInterferenciaDaConsultaConstruir(consulta.Id);
            AvaliaConsultaConstruir(consulta, null);
            consulta.Finalizada = true;
            this.Update(consulta);
        }


        /// <summary>
        /// Gera o lançamento da consulta de viabilidade para estabelecer.
        /// o retorno é o ID_LANCAMENTO.
        /// </summary>
        /// <param name="_consulta"></param>
        /// <param name="transacao"></param>
        /// <returns></returns>
        public int GeraLancamentoConsultaConstruir(CaConsultaConstruirCDL _consulta, ITransaction transacao)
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
                        Int32 idLanc = GeraLancamentoConsulta.GeraProcessoELancamentoConsulta(chaveErp, _consulta.IdPessoa, "Consulta viabilidade - Construir. Sistema de consultas Web", 1, 61006, 1,_consulta.Id, transacao);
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

        public void enviaParaAnaliseCroqui(CaConsultaConstruirCDL consulta)
        {
            consulta.Situacao = Singleton<CaSituacaoBLL>.Instance.SelectByKey((int)CartografiaConstantes.SituacaoConsulta.AguardandoAnaliseCroqui);
            Update(consulta);
        }

        #endregion

    }
}
