using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Cartografia.Importacoes;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.BLL.Fluxo;
using NHibernate;
using FEESC.Model.BLL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;

namespace FEESC.Model.BLL.Faema.Importacao
{
    public class ImportacaoConsema
    {
        private StringBuilder log;

        public void ImportaConsema(int pResolucaoConsema)
        {
            IList<TmpConsemaCDL> consemasImportacao = Singleton<TmpConsemaBLL>.Instance.RetornaDadosOrdenadosImportacao(pResolucaoConsema);
            if (consemasImportacao.Count > 0)
            {
                log = new StringBuilder();
                recursivoInsereConsema(consemasImportacao, pResolucaoConsema);
            }
            else
                throw new Exception("Não foi possível localizar dados para importação com a resolução selecionada");

        }

        private void recursivoInsereConsema(IList<TmpConsemaCDL> pListaImportacao, int pIdResolucaoCONSEMA)
        {
            if (pListaImportacao.Count > 0)
            {
                if (pListaImportacao[0] != null)
                {
                    ITransaction transacao = Singleton<TmpConsemaBLL>.Instance.CurrentSession.BeginTransaction();
                    try
                    {
                        //recupera os registros do primeiro CONSEMA da lista
                        IList<TmpConsemaCDL> lista = pListaImportacao.Where(x => x.Consema == pListaImportacao[0].Consema).ToList<TmpConsemaCDL>();

                        if (!string.IsNullOrEmpty(lista[0].Porte))
                        {

                            if (!lista[0].Importado)
                            {
                                //Executa ações                                
                                registraConsema(lista[0], pIdResolucaoCONSEMA);
                                registraPotencialPoluidor(lista, pIdResolucaoCONSEMA);
                                registraIntegracaoConsemaCnae(lista, pIdResolucaoCONSEMA);
                                registraEstudo(lista);
                                registraCampo(lista, pIdResolucaoCONSEMA);
                                if (!string.IsNullOrEmpty(lista[0].Campo))
                                    registraCriterio(lista, pIdResolucaoCONSEMA);
                                registraLicencas(lista, pIdResolucaoCONSEMA);

                                //Registra como importado as linhas processadas
                                registraComoImportado(lista);

                                //Remove da lista os registros que já foram importados                                
                                ((List<TmpConsemaCDL>)pListaImportacao).RemoveAll(x => x.Consema == lista[0].Consema);

                                transacao.Commit();
                                Singleton<CaCondicaoBLL>.Instance.CurrentSession.Clear();
                            }
                        }
                        else
                            ((List<TmpConsemaCDL>)pListaImportacao).RemoveAll(x => x.Consema == lista[0].Consema);
                    }
                    catch (Exception ex)
                    {
                        transacao.Rollback();
                        throw new Exception(ex.Message);
                    }
                    finally
                    {
                        if (transacao.IsActive)
                            transacao.Dispose();
                    }
                    //chama recursicamente método para importar o próximo CONSEMA
                    recursivoInsereConsema(pListaImportacao, pIdResolucaoCONSEMA);
                }
            }
        }


        /// <summary>
        /// Configura os registros do TMP_CONSEMA como importado
        /// </summary>
        /// <param name="pListaImportacao"></param>
        private void registraComoImportado(IList<TmpConsemaCDL> pListaImportacao)
        {
            try
            {
                foreach (TmpConsemaCDL i in pListaImportacao)
                {
                    i.Importado = true;
                    Singleton<TmpConsemaBLL>.Instance.Update(i);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #region Registra os CONSEMAs (FAEMA)

        /// <summary>
        /// Registra o novo CONSEMA nas tabelas da FAEMA
        /// </summary>
        /// <param name="pRegistroConsema"></param>
        private void registraConsema(TmpConsemaCDL pRegistroConsema, int pIdResolucaoConsema)
        {
            try
            {
                FmConsemaCDL novoConsema = Singleton<FmConsemaBLL>.Instance.RetornaConsemaPeloCodigoResolucaoAtivos(pRegistroConsema.Consema, pIdResolucaoConsema);
                if (novoConsema == null)
                {
                    novoConsema = new FmConsemaCDL();
                    novoConsema.Ativo = true;
                    novoConsema.Codigo = pRegistroConsema.Consema;
                    novoConsema.CompetenciaMunicipal = pRegistroConsema.Competencia == "FAEMA";
                    novoConsema.Descricao = pRegistroConsema.DescricaoConsema;
                    novoConsema.GrupoConsema = registraGrupoConsema(pRegistroConsema);
                    novoConsema.ResolucaoConsema = Singleton<FmResolucaoConsemaBLL>.Instance.SelectByKey(pIdResolucaoConsema);
                    Singleton<FmConsemaBLL>.Instance.Insert(novoConsema);                    
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private FmGrupoConsemaCDL registraGrupoConsema(TmpConsemaCDL pRegistroConsema)
        {
            try
            {
                FmGrupoConsemaCDL existeGrupoConsema = Singleton<FmGrupoConsemaBLL>.Instance.existeGrupoConsema(pRegistroConsema.CodigoGrupoConsema.ToString(), pRegistroConsema.DescricaoGrupoConsema);
                if (existeGrupoConsema == null)
                {
                    FmGrupoConsemaCDL novoGrupoConsema = new FmGrupoConsemaCDL();
                    novoGrupoConsema.Codigo = pRegistroConsema.CodigoGrupoConsema.ToString();
                    novoGrupoConsema.Descricao = pRegistroConsema.DescricaoGrupoConsema;
                    Singleton<FmGrupoConsemaBLL>.Instance.Insert(novoGrupoConsema);
                    return novoGrupoConsema;
                }
                else
                    return existeGrupoConsema;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao registrar o Grupo Consema: " + ex.Message);
            }
        }




        private void registraPotencialPoluidor(IList<TmpConsemaCDL> pRegistrosConsema, int pIdResolucaoConsema)
        {
            try
            {                
                FmConsemaCDL novoConsema = Singleton<FmConsemaBLL>.Instance.RetornaConsemaPeloCodigoResolucaoAtivos(pRegistrosConsema[0].Consema, pIdResolucaoConsema);
                if (novoConsema == null)
                {
                    foreach (TmpConsemaCDL t in pRegistrosConsema)
                    {
                        if (!string.IsNullOrEmpty(t.PotencialPoluidor))
                            inserePotencialPoluidorConsema("GERAL", novoConsema, Singleton<CaPorteBLL>.Instance.RetornaPortePelaSigla(t.PotencialPoluidor));
                        if (!string.IsNullOrEmpty(t.PotencialPoluidorAr))
                            inserePotencialPoluidorConsema("AR", novoConsema, Singleton<CaPorteBLL>.Instance.RetornaPortePelaSigla(t.PotencialPoluidorAr));
                        if (!string.IsNullOrEmpty(t.PotencialPoluidorSolo))
                            inserePotencialPoluidorConsema("SOLO", novoConsema, Singleton<CaPorteBLL>.Instance.RetornaPortePelaSigla(t.PotencialPoluidorSolo));
                        if (!string.IsNullOrEmpty(t.PotencialPoluidorAgua))
                            inserePotencialPoluidorConsema("AGUA", novoConsema, Singleton<CaPorteBLL>.Instance.RetornaPortePelaSigla(t.PotencialPoluidorAgua));
                    }
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }

        private void inserePotencialPoluidorConsema(string pDescricaoPotencial, FmConsemaCDL pConsema, CaPorteCDL porte)
        {
            try
            {
                FmPotPoluidorConsemaCDL novoPotencialPoluidorConsema = new FmPotPoluidorConsemaCDL();
                novoPotencialPoluidorConsema.Consema = pConsema.Id;
                novoPotencialPoluidorConsema.PotencialPoluidor = Singleton<FmPotencialPoluidorBLL>.Instance.retornaPotencialPoluidorPelaDescricao(pDescricaoPotencial);
                novoPotencialPoluidorConsema.Porte = porte;
                Singleton<FmPotPoluidorConsemaBLL>.Instance.Insert(novoPotencialPoluidorConsema);
            }
            catch (Exception ex) { throw new Exception(ex.Message); }

        }

        #endregion

        #region Registra a integração entre CNAE e CONSEMA

        /// <summary>
        /// Registra integração entre CNAE e CONSEMA
        /// </summary>
        /// <param name="pListaImportacao"></param>
        private void registraIntegracaoConsemaCnae(IList<TmpConsemaCDL> pListaImportacao, int pIdResolucao)
        {
            try
            {
                string codigoConsema = pListaImportacao.Select(x => x.Consema).ToList<String>()[0];
                FmConsemaCDL consema = Singleton<FmConsemaBLL>.Instance.RetornaConsemaPeloCodigoResolucaoAtivos(codigoConsema, pIdResolucao);
                if (consema != null)
                {
                    IList<string> listaCNAE = pListaImportacao.Select(x => x.Cnae).Distinct().ToList<String>();
                    foreach (string c in listaCNAE)
                    {
                        if (!string.IsNullOrEmpty(c))
                        {
                            string aux = c.Replace("-", string.Empty);
                            aux = aux.Replace("/", string.Empty);
                            AtividadeEconomicaCNAECDL cnae = Singleton<AtividadeEconomicaCNAEBLL>.Instance.RetornaCnaePeloCodigo(aux);
                            if (cnae != null)
                            {
                                FmConsemaCnaeCDL novaIntegracaoConsemaCnae = new FmConsemaCnaeCDL();
                                novaIntegracaoConsemaCnae.Cnae = cnae;
                                novaIntegracaoConsemaCnae.Consema = consema;
                                Singleton<FmConsemaCnaeBLL>.Instance.Insert(novaIntegracaoConsemaCnae);
                            }
                            else
                                throw new Exception("CNAE " + c + " não localizado");
                        }//Caso não tenha ligação com CNAE. Existem vários casos.
                    }
                }
                else
                    throw new Exception("Não foi possível localizar o CONSEMA " + codigoConsema);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region Registro dos critérios, portes, campos relacionados ao CONSEMA


        private void registraCampo(IList<TmpConsemaCDL> pListaImportacao, int pIdResolucao)
        {
            try
            {
                List<string> nomeCampo = pListaImportacao.Select(x => x.Campo).ToList<string>();
                List<string> nomeCampoUnico = nomeCampo.Distinct().ToList<string>();

                foreach (string c in nomeCampoUnico)
                {
                    if (!string.IsNullOrEmpty(c))
                    {
                        CaCampoCDL campo = Singleton<CaCampoBLL>.Instance.RetornaCampoPeloNome(c);
                        if (campo == null)
                        {
                            campo = new CaCampoCDL();
                            campo.Descricao = c;
                            campo.Secretaria = Singleton<GnSecretariaBLL>.Instance.SelectByKey(CartografiaConstantes.SecFaema);
                            Singleton<CaCampoBLL>.Instance.Insert(campo);
                        }
                        CaConsemaCampoCDL novoConsemaCampo = new CaConsemaCampoCDL();
                        novoConsemaCampo.Campo = campo;
                        novoConsemaCampo.Consema = Singleton<FmConsemaBLL>.Instance.RetornaConsemaPeloCodigoResolucaoAtivos(pListaImportacao[0].Consema, pIdResolucao);
                        Singleton<CaConsemaCampoBLL>.Instance.Insert(novoConsemaCampo);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// Importa todos os critérios de UM CONSEMA
        /// </summary>
        /// <param name="pListaImportacao">Lista contendo as linhas de importação de UM CONSEMA </param>
        private void registraCriterio(IList<TmpConsemaCDL> pListaImportacao, int pIdResolucao)
        {
            try
            {
                IList<string> portes = pListaImportacao.OrderBy(x => x.Porte).Select(x => x.Porte).Distinct().ToList<String>();
                foreach (string p in portes)
                {
                    StringBuilder sb = new StringBuilder();

                    //garante que irá trazer somente do primeiro CNAE relacionado a CONSEMA.
                    string unicoCnaePorConsema = string.Empty;
                    if (!string.IsNullOrEmpty(pListaImportacao[0].Cnae))
                    {
                        List<string> cnaes = pListaImportacao.Select(x => x.Cnae).Distinct().ToList<string>();
                        unicoCnaePorConsema = cnaes[0];
                    }

                    IList<TmpConsemaCDL> listaAImportar = new List<TmpConsemaCDL>();

                    //Lista que contem vários CNAEs para o mesmo CONSEMA
                    IList<TmpConsemaCDL> arquivosDoCriterioPorte = pListaImportacao.Where(x => x.Porte == p).OrderBy(x => x.Id).ToList<TmpConsemaCDL>();
                    if (!string.IsNullOrEmpty(unicoCnaePorConsema))
                    {
                        listaAImportar = arquivosDoCriterioPorte.Where(x => x.Cnae == unicoCnaePorConsema).ToList<TmpConsemaCDL>();
                    }
                    else
                        listaAImportar = arquivosDoCriterioPorte;

                    for (int i = 0; i <= listaAImportar.Count - 1; i++)
                    {
                        sb.Append(listaAImportar[i].Campo + " ");
                        sb.Append(listaAImportar[i].Operador + " ");
                        sb.Append(listaAImportar[i].Valor);
                        if (i < listaAImportar.Count - 1)//Se não for a última condição da lista
                            sb.Append(" e ");
                    }
                    CaCriterioCDL novoCriterio = new CaCriterioCDL();
                    novoCriterio.Ativo = true;
                    novoCriterio.Descricao = sb.ToString();
                    novoCriterio.Secretaria = Singleton<GnSecretariaBLL>.Instance.SelectByKey(CartografiaConstantes.SecFaema);
                    novoCriterio.TipoCriterio = Singleton<CaTipoCriterioBLL>.Instance.SelectByKey((int)CartografiaConstantes.EnumTipoCriterio.LicencaAmbiental);

                    Singleton<CaCriterioBLL>.Instance.Insert(novoCriterio);
                    registraCriterioPorteAtividade(novoCriterio, p, listaAImportar[0].Consema, listaAImportar[0].Estudo, pIdResolucao);
                    registraCondicao(novoCriterio, listaAImportar);
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }

        private void registraCriterioPorteAtividade(CaCriterioCDL pCriterio, string pPorte, string pConsema, string pEstudo, int pIdResolucao)
        {

            try
            {
                CaCriterioPorteAtividadeCDL novoCPA = new CaCriterioPorteAtividadeCDL();
                novoCPA.Atividade = Singleton<FmConsemaBLL>.Instance.RetornaConsemaPeloCodigoResolucaoAtivos(pConsema, pIdResolucao).Id;
                novoCPA.Criterio = pCriterio;
                novoCPA.Porte = Singleton<CaPorteBLL>.Instance.RetornaPortePelaDesc(pPorte);
                novoCPA.Secretaria = Singleton<GnSecretariaBLL>.Instance.SelectByKey(CartografiaConstantes.SecFaema);
                novoCPA.TipoEstudo = Singleton<CaTipoEstudoConsultaBLL>.Instance.retornaTipoEstudoPelaDescricao(pEstudo);
                Singleton<CaCriterioPorteAtividadeBLL>.Instance.Insert(novoCPA);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// Importa as condições de um critério
        /// </summary>
        /// <param name="pCriterio">Critério que receberá as condições</param>
        /// <param name="pListaImportacao">Lista das linhas de importação DO CRITÉRIO</param>
        private void registraCondicao(CaCriterioCDL pCriterio, IList<TmpConsemaCDL> pListaImportacao)
        {
            try
            {
                foreach (TmpConsemaCDL tmp in pListaImportacao)
                {
                    CaCondicaoCDL novaCondicao = new CaCondicaoCDL();
                    novaCondicao.Campo = Singleton<CaCampoBLL>.Instance.RetornaCampoPeloNome(tmp.Campo);
                    novaCondicao.Operador = tmp.Operador;
                    novaCondicao.Valor = tmp.Valor;
                    novaCondicao.Ativo = true;
                    Singleton<CaCondicaoBLL>.Instance.Insert(novaCondicao);

                    CaCriterioCondicaoCDL crico = new CaCriterioCondicaoCDL();
                    crico.Condicao = novaCondicao;
                    crico.Criterio = pCriterio;
                    Singleton<CaCriterioCondicaoBLL>.Instance.Insert(crico);
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }
        #endregion

        #region Registra Licenças necessárias para CONSEMA/Porte

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pListaImportacao">Lista contendo somente os registros únicos de CONSEMA/Porte</param>
        private void registraLicencas(IList<TmpConsemaCDL> pListaImportacao, int pIdResolucao)
        {
            try
            {
                IList<string> portes = pListaImportacao.Select(x => x.Porte).Distinct().ToList<String>();

                foreach (string p in portes)
                {
                    IList<TmpConsemaCDL> arquivosDoPorte = pListaImportacao.Where(x => x.Porte.ToUpper() == p.ToUpper()).ToList<TmpConsemaCDL>();
                    TmpConsemaCDL arquivoDaAdequacao = arquivosDoPorte[0];
                    CaAdequacaoAtivZonaCDL novaAdequacao = new CaAdequacaoAtivZonaCDL();
                    switch (arquivoDaAdequacao.Porte)
                    {
                        case "MÉDIO":
                        case "PEQUENO":
                        case "GRANDE":
                        case "LOCAL":
                        case "ÚNICO":
                            {

                                novaAdequacao = insereAdequacao(arquivoDaAdequacao, pIdResolucao);
                                insereLicencaPorTipoConsulta(CartografiaConstantes.ConsultaEstabelecer, novaAdequacao, CartografiaConstantes.EnumLicencaFaema.LicencaInstalacao);
                                insereLicencaPorTipoConsulta(CartografiaConstantes.ConsultaConstruir, novaAdequacao, CartografiaConstantes.EnumLicencaFaema.LicencaInstalacao);
                                break;
                            }
                        case "MÍNIMO":
                            novaAdequacao = insereAdequacao(arquivoDaAdequacao, pIdResolucao);
                            insereLicencaPorTipoConsulta(CartografiaConstantes.ConsultaConstruir, novaAdequacao, CartografiaConstantes.EnumLicencaFaema.LicencaAutorizacaoAmbiental);
                            insereLicencaPorTipoConsulta(CartografiaConstantes.ConsultaEstabelecer, novaAdequacao, CartografiaConstantes.EnumLicencaFaema.LicencaAutorizacaoAmbiental);
                            break;
                    }
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }

        private CaAdequacaoAtivZonaCDL insereAdequacao(TmpConsemaCDL pRegistro, int pIdResolucao)
        {
            try
            {
                CaAdequacaoAtivZonaCDL novaAdequacao = new CaAdequacaoAtivZonaCDL();
                novaAdequacao.Atividade = Singleton<FmConsemaBLL>.Instance.RetornaConsemaPeloCodigoResolucaoAtivos(pRegistro.Consema, pIdResolucao).Id;
                novaAdequacao.CompetenciaMunicipal = pRegistro.Competencia == "FAEMA";
                novaAdequacao.Porte = Singleton<CaPorteBLL>.Instance.RetornaPortePelaDesc(pRegistro.Porte);
                novaAdequacao.Secretaria = Singleton<GnSecretariaBLL>.Instance.SelectByKey(CartografiaConstantes.SecFaema);
                Singleton<CaAdequacaoAtivZonaBLL>.Instance.Insert(novaAdequacao);
                return novaAdequacao;
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }

        private void insereLicencaPorTipoConsulta(int pIdTipoConsulta, CaAdequacaoAtivZonaCDL pNovaAdequacao, CartografiaConstantes.EnumLicencaFaema pLicencaFaema)
        {
            try
            {
                CaFaemaAdequacaTipoProcCDL novoConsemaLicenca = new CaFaemaAdequacaTipoProcCDL();
                novoConsemaLicenca.Adequacao = pNovaAdequacao;
                switch (pIdTipoConsulta)
                {
                    case CartografiaConstantes.ConsultaConstruir:
                        novoConsemaLicenca.FiscTipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey((int)pLicencaFaema);
                        break;
                    case CartografiaConstantes.ConsultaEstabelecer:
                        novoConsemaLicenca.FiscTipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey((int)pLicencaFaema);
                        break;
                }
                novoConsemaLicenca.TipoConsulta = Singleton<CaTipoConsultaImobBLL>.Instance.SelectByKey(pIdTipoConsulta);
                Singleton<CaFaemaAdequacaTipoProcBLL>.Instance.Insert(novoConsemaLicenca);
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }
        #endregion

        #region Estudos

        private void registraEstudo(IList<TmpConsemaCDL> pListaImportacao)
        {
            try
            {
                foreach (TmpConsemaCDL t in pListaImportacao)
                {
                    CaTipoEstudoConsultaCDL estudo = Singleton<CaTipoEstudoConsultaBLL>.Instance.retornaTipoEstudoPelaDescricao(t.Estudo);
                    if (estudo == null)
                    {
                        CaTipoEstudoConsultaCDL novoEstudo = new CaTipoEstudoConsultaCDL();
                        novoEstudo.Descricao = t.Estudo;
                        //novoEstudo.Sigla = t.Estudo;
                        novoEstudo.Secretaria = Singleton<GnSecretariaBLL>.Instance.SelectByKey((int)CartografiaConstantes.SecFaema);
                        Singleton<CaTipoEstudoConsultaBLL>.Instance.Insert(novoEstudo);
                    }
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }
        #endregion

    }
}
