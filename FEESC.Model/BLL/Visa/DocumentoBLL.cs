//     Runtime Version:2.0.50727.3082
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace FEESC.Model.BLL.Visa
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL;
    using FEESC.Model.CDL.Visa;
    using FEESC.Model.CDL.Faema;
    using FEESC.Framework;
    using NHibernate;
    using NHibernate.Criterion;
    using FEESC.Model.BLL.Faema;
    using FEESC.Model.CDL.Fluxo;
    using FEESC.Model.BLL.Fluxo;
    using FEESC.Framework.DAL;


    public class DocumentoBLL : GenericBLL<DocumentoCDL>
    {

        private bool ProcessoAlvaraLicencaInicial(TipoProcessoCDL tipoProcesso)
        {
            return (tipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial) ||
             (tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial);
        }

        private bool ProcessoAlvaraLicencaRevaldacao(TipoProcessoCDL tipoProcesso)
        {
            return (tipoProcesso.Id == TipoProcessoCDL.proc_alvara_revalidacao) ||
                 (tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao);
        }

        private bool DocAtoProcesso(TipoProcessoCDL tipoProcesso, IList<DocumentoCDL> doc)
        {

            bool fretorno = true;
            /*if ((ProcessoAlvaraLicencaInicial(tipoProcesso)) ||
                (ProcessoAlvaraLicencaRevaldacao(tipoProcesso))) {
                //IList<DocumentoCDL> docs = doc;
                DocumentoCDL docAux;
                int i = 0;
                while (i < doc.Count) {
                    docAux = doc[i];
                    if ((docAux.TipoProcessoImpressao == 1) && //Alvará/Licença - Inicial
                        (ProcessoAlvaraLicencaInicial(tipoProcesso)))
                        fretorno = true;
                    else
                        if ((docAux.TipoProcessoImpressao == 2) && //Alvará/Licença - Revalidação
                           (ProcessoAlvaraLicencaRevaldacao(tipoProcesso)))
                            fretorno = true;
                        else
                            fretorno = false;
                    i++;
                    }
                }*/
            return fretorno;
        }

        public IList<DocumentoCDL> GetDocumentos(IList<DocumentoCDL> docs, IList<AtoCDL> atos)
        {

            if (docs != null)
            {
                DocumentoCDL doc;
                int i = 0;
                while (i < docs.Count)
                {
                    doc = docs[i];
                    if (doc.Atos.Count != 0)
                    {
                        bool valido = false;
                        foreach (AtoCDL a in doc.Atos)
                        {
                            if ((atos.Contains(a)) /*&& (DocAtoProcesso(tipoProcesso, a.Documentos))*/)
                            {
                                valido = true;
                                break;
                            }
                            else
                                valido = false;
                        }
                        if (!valido)
                            docs.Remove(doc);
                    }
                    i++;
                }

                return docs;
            }
            else
                return null;
        }

        public IList<DocumentoCDL> GetDocumentosProcesso(TipoProcessoCDL tipoProcesso)
        {
            if (tipoProcesso.Documentos != null)
            {
                IList<DocumentoCDL> docs = tipoProcesso.Documentos;
                return docs;
            }
            else
                return null;
        }

        public IList<DocumentoCDL> GetDocumentosProcessoSemDataRecebimento(GnProcessoCDL processo)
        {


            IList<DocumentoCDL> documentos = new List<DocumentoCDL>();

            ICriteria criteira = Singleton<GnDocProcessoBLL>.Instance.CreateCriteria();


            criteira.Add(Expression.Eq("GnProcesso", processo));
            criteira.Add(Expression.IsNull("DataRecebimento"));

            IList<GnDocProcessoCDL> gnDocumentos = criteira.List<GnDocProcessoCDL>();

            foreach (GnDocProcessoCDL gnDoc in gnDocumentos)
            {
                if (!gnDoc.Documento.Fisico)
                {
                    documentos.Add(gnDoc.Documento);
                }
            }

            if (documentos.Count > 0)
                return documentos;
            else
                return null;
        }

        public string RetornaSqlDocFisicosGnProcesso(int idGnProcesso)
        {
            return @"select DP.ID, DP.ID_GN_PROCESSO, DP.DATA_RECEBIMENTO, FTP.OBRIGATORIO,  
                            (CASE
                               WHEN FA.CONCLUIDO = '1' THEN
                                  DECODE(DP.DEFERIDO,'S','Sim','Não') 
                                ELSE
                                  'n/a'
                            END) DEFERIDO,
                            (CASE WHEN V.ID = '454'  and DP.Descricao_Documento != 'OUTROS'
                                    THEN DP.Descricao_Documento
                                     ELSE V.DESCRICAO
                                  END) DESCRICAO 

                     from gn_doc_processo dp
                          INNER JOIN FEESC.GN_PROCESSO G ON G.ID = DP.ID_GN_PROCESSO   
                          LEFT JOIN FEESC.FM_ANALISE_PROCESSO FA ON FA.ID = DP.ID_FM_ANALISE_PROCESSO
                          INNER JOIN FEESC.VS_DOCUMENTO V ON V.ID = DP.ID_DOCUMENTO AND V.FISICO = '1'
                          LEFT JOIN FEESC.SW_FISC_DOC_TIPO_PROCESSO FTP ON FTP.ID_DOCUMENTO = V.ID
                                                                         AND FTP.ID_TIPO_PROCESSO = G.ID_TIPO_PROCESSO
                     where dp.id_gn_processo = " + idGnProcesso.ToString() +
                   @" and not
                            dp.id in (select id_doc_processo
                                        from fm_analise_processo ap
                                       inner join fm_item_analise ia
                                          on ap.id = ia.id_analise_processo
                                       where ap.concluido = '0'
                                         and ap.id_gn_processo = dp.id_gn_processo)
                     AND DP.SITUACAO = '1'
                     ORDER BY DP.ID";
        }

        public string RetornaSqlDocNaoFisicosGnProcesso(int idGnProcesso)
        {
            //V.DESCRICAO,
            return @"select UNIQUE DP.ID, DP.ID_GN_PROCESSO,DP.DATA_RECEBIMENTO, FTP.OBRIGATORIO,
                                 (CASE
                                     WHEN FA.CONCLUIDO = '1' THEN
                                        DECODE(DP.DEFERIDO,'S','Sim','Não') 
                                     ELSE
                                      'n/a'
                                   END) DEFERIDO,
                                 (CASE WHEN V.ID = '454' AND DP.Descricao_Documento != 'OUTROS'
                                     THEN DP.Descricao_Documento
                                     ELSE V.DESCRICAO
                                  END) DESCRICAO,
                                (V.MAX_SIZE_UPLOAD*1024*1024) MAXUPLOAD
                     from gn_doc_processo dp
                          INNER JOIN FEESC.GN_PROCESSO G ON G.ID = DP.ID_GN_PROCESSO   
                          LEFT JOIN FEESC.FM_ANALISE_PROCESSO FA ON FA.ID = DP.ID_FM_ANALISE_PROCESSO
                          INNER JOIN FEESC.VS_DOCUMENTO V ON V.ID = DP.ID_DOCUMENTO AND V.FISICO = '0'
                          LEFT JOIN FEESC.SW_FISC_DOC_TIPO_PROCESSO FTP ON FTP.ID_DOCUMENTO = V.ID
                                                                         AND FTP.ID_TIPO_PROCESSO = G.ID_TIPO_PROCESSO
                     where dp.id_gn_processo = " + idGnProcesso.ToString() +
                   @" and dp.id not in (select ia.id_doc_processo
                                        from fm_analise_processo ap
                                        inner join fm_item_analise ia
                                          on ap.id = ia.id_analise_processo
                                        where ap.concluido = '0'
                                        and ap.id_gn_processo = dp.id_gn_processo
                                        and ia.tipo_item = '1')
                      and dp.id not in (select ia.id_doc_processo
                                        from fm_analise_processo ap
                                        inner join fm_item_analise ia
                                          on ap.id = ia.id_analise_processo
                                        where ap.id_gn_processo = dp.id_gn_processo                       
                                        and ia.tipo_item = '2')
                     AND DP.SITUACAO = '1'
                     ORDER BY DP.ID";
        }

        //public IList<DocumentoCDL> GetDocumentosProcesso(GnProcessoCDL processo)
        //{
        //    IList<DocumentoCDL> documentos = new List<DocumentoCDL>();
        //    ICriteria criteira = Singleton<GnDocProcessoBLL>.Instance.CreateCriteria();
        //    criteira.Add(Expression.Eq("GnProcesso", processo));

        //    IList<GnDocProcessoCDL> gnDocumentos = criteira.List<GnDocProcessoCDL>();

        //    foreach (GnDocProcessoCDL gnDoc in gnDocumentos)
        //    {
        //        if (!gnDoc.Documento.Fisico)
        //        {
        //            documentos.Add(gnDoc.Documento);
        //        }
        //    }

        //    if (documentos.Count > 0)
        //        return documentos;
        //    else
        //        return null;
        //}

        public IList<GnDocProcessoCDL> GetDocumentosProcesso(GnProcessoCDL processo)
        {
            IList<GnDocProcessoCDL> documentos = new List<GnDocProcessoCDL>();
            //ICriteria criteira = Singleton<GnDocProcessoBLL>.Instance.CreateCriteria();
            //criteira.Add(Expression.Eq("GnProcesso", processo));
            //criteira.AddOrder(Order.Desc("Id"));

            String SQLquery = @"select * from gn_doc_processo dp
                                where dp.id_gn_processo = " + processo.Id.ToString() +
                                 @" and not dp.id in(
                                      select id_doc_processo
                                      from fm_analise_processo ap
                                      inner join fm_item_analise ia
                                            on ap.id = ia.id_analise_processo
                                      where ap.concluido = '0'
                                        and ap.id_gn_processo = dp.id_gn_processo
                                  )
                                AND DP.SITUACAO = '1'
                                order by dp.id";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(GnDocProcessoCDL));

            IList<GnDocProcessoCDL> gnDocumentos = query.List<GnDocProcessoCDL>();

            foreach (GnDocProcessoCDL gnDoc in gnDocumentos)
            {
                if (!gnDoc.Documento.Fisico)
                {
                    documentos.Add(gnDoc);
                }
            }

            if (documentos.Count > 0)
                return documentos;
            else
                return null;
        }

        public IList<DocumentoCDL> getDocumentosTipoProcesso(SwFiscTipoProcessoCDL tipoProcesso)
        {
            List<DocumentoCDL> list = new List<DocumentoCDL>();

            IList<SwFiscDocTipoProcessoCDL> documentosTipo;
            ICriteria criteria = Singleton<SwFiscDocTipoProcessoBLL>.Instance.CreateCriteria();
            criteria.Add(Expression.Eq("TipoProcesso", tipoProcesso));
            documentosTipo = criteria.List<SwFiscDocTipoProcessoCDL>();

            foreach (SwFiscDocTipoProcessoCDL docTipo in documentosTipo)
            {
                if (!list.Contains(docTipo.Documento))
                    list.Add(docTipo.Documento);
            }

            if (list.Count > 0)
                return list;
            else
                return null;
        }

        public IList<DocumentoCDL> RetornaDocumentoProcessoModalidade(int idTipoProcesso, string idModalidade,
            string idTipoSolicitacao, int pProcessoConjuto, string TipoSolicitacao, bool pLiLp, bool pLoLi)
        {
            StringBuilder SQLquery = new StringBuilder();
            SQLquery.AppendLine("SELECT v.* FROM FEESC.VS_DOCUMENTO V");
            SQLquery.AppendLine("INNER JOIN FEESC.SW_FISC_DOC_TIPO_PROCESSO DTP ON DTP.ID_DOCUMENTO = V.ID WHERE DTP.ID_TIPO_PROCESSO = " + idTipoProcesso.ToString());
            if (pProcessoConjuto == 1)
                SQLquery.AppendLine(" AND (DTP.DOC_EXLUSIVO = 1 OR DTP.DOC_EXLUSIVO  IS NULL)");
            else SQLquery.AppendLine(" AND DTP.DOC_EXLUSIVO IS NULL ");
            if (idModalidade.Length > 0)
                SQLquery.AppendLine("AND (DTP.id_fm_modalidade_processo IS NULL OR DTP.id_fm_modalidade_processo = '" + idModalidade + "')");
            if (TipoSolicitacao.Length > 0)
                SQLquery.AppendLine("AND (DTP.ID_FASE_DOCUMENTO IS NULL OR DTP.ID_FASE_DOCUMENTO in (" + TipoSolicitacao + "))");
            if (pLiLp)
                SQLquery.AppendLine(" AND (DTP.DOC_LI_LP IS NULL OR DTP.DOC_LI_LP = 1 )");
            else SQLquery.AppendLine(" AND DTP.DOC_LI_LP IS NULL");
            if (pLoLi)
                SQLquery.AppendLine(" AND (DTP.DOC_LO_LI IS NULL OR DTP.DOC_LO_LI = 1)");
            else SQLquery.AppendLine(" AND DTP.DOC_LO_LI IS NULL");
            SQLquery.AppendLine("ORDER BY V.DESCRICAO");
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery.ToString())
                    .AddEntity(typeof(DocumentoCDL));
            IList<DocumentoCDL> Documentos = query.List<DocumentoCDL>();
            if (Documentos.Count > 0)
                return Documentos;
            else
                return null;
        }

        public IList<DocumentoCDL> RetornaDocsPorTipoProcessoVisa(int idTipoProc)
        {
            string sql = @"select * from vs_documento doc
                        inner join vs_documento_tipo_processo tpProc on
                        tpProc.Id_Documento = doc.id
                        where tpProc.Id_Tipo_Processo = " + idTipoProc;

            return ExecutaSqlQuery(sql);
        }

        public IList<DocumentoCDL> GetDocumentacaoRequerida(int idTipoProcesso, string idModalidade,
            string idTipoSolicitacao, int pProcessoConjuto, string TipoSolicitacao, bool pLiLp, bool pLoLi)
        {
            string tiposProcesso = idTipoProcesso.ToString();
            if (pLoLi)
            {
                tiposProcesso += ",161";
            }
            if (pLiLp)
            {
                tiposProcesso += ",229";
            }
            StringBuilder SQLquery = new StringBuilder();
            SQLquery.AppendLine("SELECT unique v.* FROM FEESC.VS_DOCUMENTO V");
            SQLquery.AppendLine("INNER JOIN FEESC.SW_FISC_DOC_TIPO_PROCESSO DTP ON DTP.ID_DOCUMENTO = V.ID WHERE DTP.ID_TIPO_PROCESSO in (" + tiposProcesso + ")");
            if (pProcessoConjuto == 1)
                SQLquery.AppendLine(" AND (DTP.DOC_EXLUSIVO = 1 OR DTP.DOC_EXLUSIVO  IS NULL)");
            else SQLquery.AppendLine(" AND DTP.DOC_EXLUSIVO IS NULL ");
            if (idModalidade.Length > 0)
                SQLquery.AppendLine("AND (DTP.id_fm_modalidade_processo IS NULL OR DTP.id_fm_modalidade_processo = '" + idModalidade + "')");
            if (TipoSolicitacao.Length > 0)
                SQLquery.AppendLine("AND (DTP.ID_FASE_DOCUMENTO IS NULL OR DTP.ID_FASE_DOCUMENTO in (" + TipoSolicitacao + "))");
            if (pLiLp)
                SQLquery.AppendLine(" AND (DTP.DOC_LI_LP IS NULL OR DTP.DOC_LI_LP = 1 )");
            else SQLquery.AppendLine(" AND DTP.DOC_LI_LP IS NULL");
            if (pLoLi)
                SQLquery.AppendLine(" AND (DTP.DOC_LO_LI IS NULL OR DTP.DOC_LO_LI = 1)");
            else SQLquery.AppendLine(" AND DTP.DOC_LO_LI IS NULL");
            SQLquery.AppendLine("ORDER BY V.DESCRICAO");

            IQuery query = CurrentSession.CreateSQLQuery(SQLquery.ToString()).AddEntity(typeof(DocumentoCDL));
            return query.List<DocumentoCDL>();
        }


        public IList<DocumentoCDL> GetDocumentoProcessoByFase(int idProcessoMapeado, string fase)
        {
            String SQLquery = @"SELECT v.* 
                                  FROM VS_DOCUMENTO V
                                     INNER JOIN SW_FISC_DOC_TIPO_PROCESSO DTP ON DTP.ID_DOCUMENTO = V.ID
                                  WHERE 
                                  (DTP.ID_FASE_DOCUMENTO IS NULL OR DTP.ID_FASE_DOCUMENTO = '" + fase + "') AND " +
                                  " DTP.ID_TIPO_PROCESSO = " + idProcessoMapeado.ToString();

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(DocumentoCDL));

            IList<DocumentoCDL> Documentos = query.List<DocumentoCDL>();

            if (Documentos.Count > 0)
                return Documentos;
            else
                return null;
        }

        public DocumentoCDL GetTipoDocumentoAdicionalVisa()
        {
            String SQLquery = @"SELECT *
                                  FROM feesc.vs_documento
                                 WHERE id_aplicacao = 3 AND codigo_tipo_documento = 349";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(DocumentoCDL));

            DocumentoCDL Documentos = query.UniqueResult<DocumentoCDL>();

            return Documentos;
        }

        public IList<DocumentoCDL> RetornaTodosDocumentosPorAplicacao(int idAplicacao)
        {
            String SQLquery = @"SELECT * 
                                  FROM VS_DOCUMENTO WHERE ID_APLICACAO = " + idAplicacao + " order by descricao";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(DocumentoCDL));

            IList<DocumentoCDL> Documentos = query.List<DocumentoCDL>();

            if (Documentos.Count > 0)
                return Documentos;
            else
                return null;
        }
    }
}