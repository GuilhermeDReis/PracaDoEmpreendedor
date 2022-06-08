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
    public class UnidadeAvaliacaoPessoaBLL
    {
        public IList<UnidadeAvaliacaoPessoaCDL> SelectByIdImovel(int idImovel)
        {
            String textoSQL = @"
                select pjc.id_pessoa_pj_contribuinte as id_pessoa, pjc.cmc, formatacpf_cnpj(pjc.cpf_cnpj) as cpf_cnpj, 
                       pjc.nome, pjc.nome_fantasia, iu.unidade_avaliacao, iu.id_imovel_unidade
                from siatublu.pessoa_pj_contribuinte pjc, siatublu.pessoa_pj_imovel_unidade pjiu, siatublu.imovel_unidade iu, siatublu.imovel i
                where pjc.id_pessoa_pj_contribuinte = pjiu.id_pessoa_pj_contribuinte
                  and pjiu.id_imovel_unidade = iu.id_imovel_unidade
                  and iu.id_imovel = i.id_imovel
                  and i.id_imovel = :id_imovel
                order by iu.unidade_avaliacao ";

            IList lista = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(textoSQL)
                .AddScalar("id_imovel_unidade", NHibernateUtil.Int32)
                .AddScalar("unidade_avaliacao", NHibernateUtil.Int32)
                .AddScalar("id_pessoa", NHibernateUtil.Int32)
                .AddScalar("cmc", NHibernateUtil.String)
                .AddScalar("cpf_cnpj", NHibernateUtil.String)
                .AddScalar("nome", NHibernateUtil.String)
                .AddScalar("nome_fantasia", NHibernateUtil.String)
                .SetInt32("id_imovel", idImovel)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                .List();

            IList<UnidadeAvaliacaoPessoaCDL> listaCDL = new List<UnidadeAvaliacaoPessoaCDL>();
            foreach (Hashtable reg in lista)
            {
                UnidadeAvaliacaoPessoaCDL t = new UnidadeAvaliacaoPessoaCDL();
                t.IdImovelUnidade = (Int32)reg["id_imovel_unidade"];
                t.UnidadeAvaliacao = (Int32)reg["unidade_avaliacao"];
                t.IdPessoa = (Int32)reg["id_pessoa"];
                t.Cmc = (String)reg["cmc"];
                t.CpfCnpj = (String)reg["cpf_cnpj"];
                t.Nome = (String)reg["nome"];
                t.NomeFantasia = (String)reg["nome_fantasia"];
                listaCDL.Add(t);
            }
            return listaCDL;
        }

    } 
}