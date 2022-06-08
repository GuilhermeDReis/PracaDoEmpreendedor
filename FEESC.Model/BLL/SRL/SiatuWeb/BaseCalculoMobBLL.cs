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
    public class BaseCalculoMobBLL
    {
        public IList<BaseCalculoMobCDL> SelectByCpfCnpj(string CpfCnpj)
        {
            String textoSQL = @"
                SELECT lanc.id_lancamento, lanc.exercicio, lanc.data_emissao, im.area_utilizada,
                  ls.descricao as lancamento_situacao, lsm.descricao as lancamento_situacao_motivo
                FROM siatublu.PESSOA pes, siatublu.LANCAMENTO lanc, siatublu.LANC_IMAGEM_MOB im, 
                     siatublu.LANCAMENTO_SITUACAO ls, siatublu.LANCAMENTO_SITUACAO_MOTIVO lsm
                WHERE pes.id_pessoa = lanc.id_pessoa
                  AND lanc.id_lancamento = im.id_lancamento
                  AND lanc.id_lancamento_situacao = ls.id_lancamento_situacao
                  AND lanc.id_lancamento_situacao_motivo = lsm.id_lancamento_situacao_motivo
                  AND lanc.id_tributo = 3
                  AND lanc.exercicio >= 2008
                  AND pes.cpf_cnpj = :cpf_cnpj
                ORDER BY lanc.exercicio, lanc.data_emissao ";

            IList lista = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(textoSQL)
                .AddScalar("id_lancamento", NHibernateUtil.Int32)
                .AddScalar("exercicio", NHibernateUtil.Int32)
                .AddScalar("data_emissao", NHibernateUtil.Date)
                .AddScalar("area_utilizada", NHibernateUtil.Double)
                .AddScalar("lancamento_situacao", NHibernateUtil.String)
                .AddScalar("lancamento_situacao_motivo", NHibernateUtil.String)
                .SetString("cpf_cnpj", CpfCnpj)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                .List();

            IList<BaseCalculoMobCDL> listaCDL = new List<BaseCalculoMobCDL>();
            foreach (Hashtable reg in lista)
            {
                BaseCalculoMobCDL t = new BaseCalculoMobCDL();
                t.IdLancamento = (Int32)reg["id_lancamento"];
                t.Exercicio = (Int32)reg["exercicio"];
                t.DataEmissao = (DateTime)reg["data_emissao"];
                t.AreaUtilizada = (Double)reg["area_utilizada"];
                t.LancamentoSituacao = (String)reg["lancamento_situacao"];
                t.LancamentoSituacaoMotivo = (String)reg["lancamento_situacao_motivo"];
                listaCDL.Add(t);
            }
            return listaCDL;
        }

    } 
}