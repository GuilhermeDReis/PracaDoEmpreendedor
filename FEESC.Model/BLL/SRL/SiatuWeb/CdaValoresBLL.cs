using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Framework;
using FEESC.Model.CDL.SiatuWeb;

namespace FEESC.Model.BLL.SiatuWeb
{
    public class CdaValoresBLL
    {
        public IList<CdaValoresCDL> GetTermosCDA(int idDACDA)
        {
            string textoSQL = @" select lD.DATA_INSCRICAO,
                                        lD.NUMERO,
                                        siatublu.pk_siatu.to_real(ld.valor_inscrito, ld.data_inscricao) valor_inscrito_da                
                                 FROM siatublu.LANCAMENTO L, 
                                 siatublu.LANC_DA lD, 
                                 siatublu.LANC_DA_CDA LDC, 
                                 siatublu.DA_CDA DC 
                                 where dc.ID_DA_CDA = :ID_DA_CDA
                                   and dc.id_da_cda = ldc.id_da_cda
                                   and ldc.ID_LANC_DA = l.ID_LANCAMENTO
                                   and l.ID_LANCAMENTO = ld.ID_LANC_DA
                                ";
            IList lista = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(textoSQL)
                .AddScalar("DATA_INSCRICAO", NHibernateUtil.Date)
                .AddScalar("NUMERO", NHibernateUtil.Int32)
                .AddScalar("valor_inscrito_da", NHibernateUtil.Double)
                .SetInt32("ID_DA_CDA", idDACDA)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
               .List();

            IList<CdaValoresCDL> t = new List<CdaValoresCDL>();

            foreach (Hashtable reg in lista)
            {
                CdaValoresCDL t1 = new CdaValoresCDL();
                if (reg["DATA_INSCRICAO"] == null)
                {
                    t1.DataInscricaoDA = null;
                }
                else
                {
                    t1.DataInscricaoDA = (DateTime)reg["DATA_INSCRICAO"];
                }

                t1.NumeroDA = Convert.ToInt32(reg["NUMERO"]);               
                t1.ValorInscritoDA = (Double)reg["valor_inscrito_da"];
                t.Add(t1);
            }
            return t;
        }
        public CdaValoresCDL GetDaCdaLancValoresByView(int IdDaCda)
        {
            String textoSQL = @"
                                SELECT  v.id_da_cda, v.id_lancamento, v.numero_da,
                                        v.data_inscricao_da,
                                        v.valor_inscrito_da,
                                        v.data_emissao_cda, 
                                        v.numero_cda,
                                        v.exercicio_cda,
                                        v.vl_original_cda,
                                        v.data_atualizacao_cda,
                                        v.vl_corrigido_cda,
                                        v.vl_juros_cda,
                                        v.vl_multa_cda,
                                        v.vl_total_cda,
                                        v.nome_arquivo,
                                        v.arquivo, 
                                        v.VL_DESCONTO     
                                   FROM SIATUBLU.VI_VALOR_CDA V
                                  where V.ID_DA_CDA = :ID_DA_CDA";

            IList lista = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(textoSQL)
                .AddScalar("ID_DA_CDA", NHibernateUtil.Int32)
                .AddScalar("ID_LANCAMENTO", NHibernateUtil.Int32)
                .AddScalar("NUMERO_DA", NHibernateUtil.Int32)
                .AddScalar("DATA_INSCRICAO_DA", NHibernateUtil.Date)
                .AddScalar("VALOR_INSCRITO_DA", NHibernateUtil.Double)
                .AddScalar("DATA_EMISSAO_CDA", NHibernateUtil.Date)
                .AddScalar("NUMERO_CDA", NHibernateUtil.Int32)
                .AddScalar("EXERCICIO_CDA", NHibernateUtil.Int32)
                .AddScalar("VL_ORIGINAL_CDA", NHibernateUtil.Double)
                .AddScalar("DATA_ATUALIZACAO_CDA", NHibernateUtil.Date)
                .AddScalar("VL_CORRIGIDO_CDA", NHibernateUtil.Double)
                .AddScalar("VL_JUROS_CDA", NHibernateUtil.Double)
                .AddScalar("VL_MULTA_CDA", NHibernateUtil.Double)
                .AddScalar("VL_TOTAL_CDA", NHibernateUtil.Double)
                .AddScalar("VL_DESCONTO", NHibernateUtil.Double)
                .AddScalar("NOME_ARQUIVO", NHibernateUtil.String)
                .AddScalar("ARQUIVO", NHibernateUtil.BinaryBlob)
                .SetInt32("ID_DA_CDA", IdDaCda)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                .List();
            CdaValoresCDL t = new CdaValoresCDL();
            foreach (Hashtable reg in lista)
            {
                t.IdDaCda = (int)reg["ID_DA_CDA"];
                t.IdLancamento = (int)reg["ID_LANCAMENTO"];
                t.NumeroDA = Convert.ToInt32(reg["NUMERO_DA"]);
                if (reg["DATA_INSCRICAO_DA"] == null)
                    t.DataInscricaoDA = (DateTime)reg["DATA_EMISSAO_CDA"];
                else
                    t.DataInscricaoDA = (DateTime)reg["DATA_INSCRICAO_DA"];
                t.ValorInscritoDA = t.ValorInscritoDA + Convert.ToDouble(reg["VALOR_INSCRITO_DA"]);
                t.DataEmissaoCDA = (DateTime)reg["DATA_EMISSAO_CDA"];
                t.NumeroCDA = (int)reg["NUMERO_CDA"];
                t.ExercicioCDA = (int)reg["EXERCICIO_CDA"];
                t.ValorOriginalCDA = t.ValorOriginalCDA + Convert.ToDouble(reg["VL_ORIGINAL_CDA"]);
                t.DataAtualizacaoCDA = (DateTime)reg["DATA_ATUALIZACAO_CDA"];
                t.ValorCorrigidoCDA = t.ValorCorrigidoCDA + Convert.ToDouble(reg["VL_CORRIGIDO_CDA"]);
                t.ValorJurosCDA = t.ValorJurosCDA + Convert.ToDouble(reg["VL_JUROS_CDA"]);
                t.ValorMultaCDA = t.ValorMultaCDA + Convert.ToDouble(reg["VL_MULTA_CDA"]);
                t.ValorTotalCDA = t.ValorTotalCDA + Convert.ToDouble(reg["VL_TOTAL_CDA"]);
                t.NomeArquivo = (string)reg["NOME_ARQUIVO"];
                t.Arquivo = (byte[])reg["ARQUIVO"];
                t.ValorDescontoCDA = Convert.ToDouble(reg["VL_DESCONTO"]);
            }
            return t;
        }

        public CdaValoresCDL GetDaCdaLancValores(int IdDaCda)
        {
            String textoSQL = @"
                                SELECT  ldc.id_da_cda, l.id_lancamento, ld.numero numero_da,
                                        ld.data_inscricao data_inscricao_da,
                                        siatublu.pk_siatu.to_real (ld.valor_inscrito,
                                        ld.data_inscricao
                                            ) valor_inscrito_da,
                                        dc.data_emissao data_emissao_cda, dc.numero numero_cda,
                                        dc.exercicio exercicio_cda,
                                        siatublu.pk_siatu.to_real (ldc.valor_cda,
                                        l.data_emissao
                                            ) vl_original_cda,
                                        dc.data_emissao data_atualizacao_cda,
                                        siatublu.pk_siatu.to_real (ldc.valor_cda) vl_corrigido_cda,
                                        siatublu.pk_siatu.to_real(ldc.vlr_juros) vl_juros_cda,
                                        siatublu.pk_siatu.to_real(ldc.vlr_multa) vl_multa_cda,
                                        siatublu.pk_siatu.to_real(ldc.vlr_total) vl_total_cda,
                                        a.descricao nome_arquivo,
                                        a.arquivo, 
                                        NVL(DC.VALOR_DESCONTO,0) VL_DESCONTO     
                                   FROM siatublu.da_cda dc,
                                        siatublu.lanc_da_cda ldc,
                                        siatublu.lancamento l,
                                        siatublu.lanc_da ld,
                                        siatublu.da_cda_arquivo dca,
                                        siatublu.arquivo a     
                                  where dc.ID_DA_CDA = :ID_DA_CDA
                                    and dc.id_da_cda = ldc.id_da_cda 
                                    and ldc.ID_LANC_DA = l.ID_LANCAMENTO
                                    and l.ID_LANCAMENTO = ld.ID_LANC_DA
                                    and dca.id_da_cda = dc.id_da_cda
                                    and a.id_arquivo = dca.id_arquivo";

            IList lista = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(textoSQL)
                .AddScalar("ID_DA_CDA", NHibernateUtil.Int32)
                .AddScalar("ID_LANCAMENTO", NHibernateUtil.Int32)
                .AddScalar("NUMERO_DA", NHibernateUtil.Int32)
                .AddScalar("DATA_INSCRICAO_DA", NHibernateUtil.Date)
                .AddScalar("VALOR_INSCRITO_DA", NHibernateUtil.Double)
                .AddScalar("DATA_EMISSAO_CDA", NHibernateUtil.Date)
                .AddScalar("NUMERO_CDA", NHibernateUtil.Int32)
                .AddScalar("EXERCICIO_CDA", NHibernateUtil.Int32)
                .AddScalar("VL_ORIGINAL_CDA", NHibernateUtil.Double)
                .AddScalar("DATA_ATUALIZACAO_CDA", NHibernateUtil.Date)
                .AddScalar("VL_CORRIGIDO_CDA", NHibernateUtil.Double)
                .AddScalar("VL_JUROS_CDA", NHibernateUtil.Double)
                .AddScalar("VL_MULTA_CDA", NHibernateUtil.Double)
                .AddScalar("VL_TOTAL_CDA", NHibernateUtil.Double)
                .AddScalar("VL_DESCONTO", NHibernateUtil.Double)
                .AddScalar("NOME_ARQUIVO", NHibernateUtil.String)
                .AddScalar("ARQUIVO", NHibernateUtil.BinaryBlob)
                .SetInt32("ID_DA_CDA", IdDaCda)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                .List();
            CdaValoresCDL t = new CdaValoresCDL();
            foreach (Hashtable reg in lista)
            {
                t.IdDaCda = (Int32)reg["ID_DA_CDA"];
                t.IdLancamento = (Int32)reg["ID_LANCAMENTO"];
                t.NumeroDA = (Int32)reg["NUMERO_DA"];
                t.DataInscricaoDA = (DateTime)reg["DATA_INSCRICAO_DA"];
                t.ValorInscritoDA = t.ValorInscritoDA + (Double)reg["VALOR_INSCRITO_DA"];
                t.DataEmissaoCDA = (DateTime)reg["DATA_EMISSAO_CDA"];
                t.NumeroCDA = (Int32)reg["NUMERO_CDA"];
                t.ExercicioCDA = (Int32)reg["EXERCICIO_CDA"];
                t.ValorOriginalCDA = t.ValorOriginalCDA + (Double)reg["VL_ORIGINAL_CDA"];
                t.DataAtualizacaoCDA = (DateTime)reg["DATA_ATUALIZACAO_CDA"];
                t.ValorCorrigidoCDA = t.ValorCorrigidoCDA + (Double)reg["VL_CORRIGIDO_CDA"];
                t.ValorJurosCDA = t.ValorJurosCDA + (Double)reg["VL_JUROS_CDA"];
                t.ValorMultaCDA = t.ValorMultaCDA + (Double)reg["VL_MULTA_CDA"];
                t.ValorTotalCDA = t.ValorTotalCDA + (Double)reg["VL_TOTAL_CDA"];
                t.NomeArquivo = (String)reg["NOME_ARQUIVO"];
                t.Arquivo = (byte[])reg["ARQUIVO"];
                t.ValorDescontoCDA = (Double)reg["VL_DESCONTO"];
            }
            return t;
        }

    }
}