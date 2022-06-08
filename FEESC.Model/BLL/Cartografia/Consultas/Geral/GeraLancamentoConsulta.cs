using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Fluxo;
using FEESC.Framework;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Model.BLL.Cartografia.Consultas.Construir;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.BLL.Erp;

namespace FEESC.Model.BLL.Cartografia.Consultas.Geral
{
    public class GeraLancamentoConsulta
    {
        #region Métodos para geração do lançamento da consula

        

        /// <summary>
        /// Gera o processo da consulta efetivada, gerando o lançamento e a guia para cobrança 
        /// da taxa de expediente da prefeitura.
        /// </summary>
        /// <param name="chaveERP"></param>
        /// <param name="idPessoa"></param>
        /// <param name="DescricaoConsulta"></param>
        /// <param name="_grupoErp"></param>
        /// <param name="_assuntoErp"></param>
        /// <param name="qtdTaxasCobradas">Quantas taxas de expediente serão cobradas na consulta</param>
        /// <returns></returns>
        public static Int32 GeraProcessoELancamentoConsulta(int chaveERP, Int32 idPessoa, string DescricaoConsulta, int _grupoErp, int _assuntoErp, int _qtdTaxasCobradas, int pIdConsulta ,ITransaction transacao)
        {
            Int32 idProcesso = GeraProcessoConsulta(transacao, chaveERP, " Geração processo para " + DescricaoConsulta, "Geração de processo para " + DescricaoConsulta, _grupoErp, _assuntoErp);
            Int32 idLancamento = GeraTaxasDiversasConsulta(idProcesso, idPessoa, DescricaoConsulta, _qtdTaxasCobradas, transacao);
            Singleton<GnProcessoBLL>.Instance.cartoIntegracaoGnProcesso(Singleton<ConsultaBLL>.Instance.SelectByKey(pIdConsulta), idProcesso, idLancamento, idPessoa); 
            return idLancamento;
        }        
        

        public static int GeraProcessoConsulta(ITransaction transacao, int _chaveErp, string _observacao, string _sintese, int _grupoErp, int _assuntoErp)
        {
            SwFiscTipoProtocoloERPCDL TipoProtERP = Singleton<SwFiscTipoProtocoloERPBLL>.Instance.GetTipoProtocoloERP(14);
            try
            {
                //TIPO: 14 - PRAÇA DO CIDADÃO WEB, GRUPO: 1 - CONSULTAS, ASSUNTO: 1014 - Estabelecer - Alvará de localização, DEPTO ORIGEM cadastrado no siatuweb
                //TIPO: 14 - PRAÇA DO CIDADÃO WEB, GRUPO: 1 - CONSULTAS, ASSUNTO: 61006 - Construir - Alvará de localização, DEPTO ORIGEM cadastrado no siatuweb
                ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.CriaProcessoERPComTransacao("14", _grupoErp, _assuntoErp, _chaveErp, _observacao, _sintese, "4874", "4874", false, TipoProtERP.Prazo, transacao);
                return processo.Id;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public static int GeraProcessoConsultaMEI(ITransaction transacao, string _observacao, string _sintese, int _grupoErp, int _assuntoErp, CaConsultaCDL _consulta )
        {
            Int32 chaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(_consulta.Sefaz.IdRequerente);
            SwFiscTipoProtocoloERPCDL TipoProtERP = Singleton<SwFiscTipoProtocoloERPBLL>.Instance.GetTipoProtocoloERP(14);
            try
            {
                //TIPO: 14 - PRAÇA DO CIDADÃO WEB, GRUPO: 1 - CONSULTAS, ASSUNTO: 1014 - Estabelecer - Alvará de localização, DEPTO ORIGEM cadastrado no siatuweb
                //TIPO: 14 - PRAÇA DO CIDADÃO WEB, GRUPO: 1 - CONSULTAS, ASSUNTO: 61006 - Construir - Alvará de localização, DEPTO ORIGEM cadastrado no siatuweb
                ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.CriaProcessoERPComTransacao("14", _grupoErp, _assuntoErp, chaveErp, _observacao, _sintese, "4874", "4874", false, TipoProtERP.Prazo, transacao);
                return processo.Id;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        

        /// <summary>
        /// Gera o lançamento para a cobrança da consulta para estabelecer
        /// </summary>
        /// <param name="idProcesso"></param>
        /// <param name="idPessoa"></param>
        private static int GeraTaxasDiversasConsulta(int idProcesso,
                                              int idPessoa, string DescricaoConsulta, int quantidadeTaxaExpediente, ITransaction transacao)
        {            
            try
            {
                double valorTaxaDiversas = Math.Round(Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversa(21, 11), 4);
                valorTaxaDiversas = valorTaxaDiversas * quantidadeTaxaExpediente; //VALOR DA CONSULTA PARA ESTABELCER É COBRADO 2 TAXAS DE EXPEDIENTE.
                TributoTaxaDiversaCDL tributoTaxaDiversa = Singleton<TributoTaxaDiversaBLL>.Instance.SelectByKey(11); //taxa expediente
                TributoClassContabilCDL classifContabil = LancamentoVisaBLL.GetClassificacaoContabilExercicio(21);

                DateTime dateVenc;
                if (DateTime.Now.Date.Day > 25)
                {
                    dateVenc = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 10);
                    dateVenc.AddMonths(1);
                }
                else
                {
                    if (DateTime.Now.Date.Month == 2)
                        dateVenc = new DateTime(DateTime.Now.Year, DateTime.Now.Date.Month, 28);
                    else
                        dateVenc = new DateTime(DateTime.Now.Year, DateTime.Now.Date.Month, 30);
                }

                int idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                        DateTime.Now.Date,
                        DateTime.Now.Date.Year,
                        valorTaxaDiversas,
                        idPessoa,
                        idProcesso,
                        21,//tributo TAXAS DIVERSAS
                        transacao);

                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                idLancamento,
                                valorTaxaDiversas,
                                100,
                                tributoTaxaDiversa.Descricao.ToString(),
                                classifContabil.ContaReceitaPrincipal.Id,
                                transacao);

                Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(
                                                    Convert.ToString(idLancamento),
                                                    dateVenc,
                                                    dateVenc,
                                                    "Taxa referente a:" + DescricaoConsulta,
                                                    0,
                                                    0,
                                                    valorTaxaDiversas,
                                                    0,
                                                    0,
                                                    0,
                                                    0,
                                                    valorTaxaDiversas,
                                                    0,
                                                    idLancamento,
                                                    transacao);                
                return idLancamento;
            }
            catch (Exception ex)
            {                
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        #endregion
    }
}
