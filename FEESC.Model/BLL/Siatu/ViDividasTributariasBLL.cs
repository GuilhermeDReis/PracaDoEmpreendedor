using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Framework.DAL;

namespace FEESC.Model.BLL.Siatu
{
    public class ViDividasTributariasBLL : GenericBLL<ViDividasTributariasCDL>
    {

        public IList<ViDividasTributariasCDL> GetDividasNaoParceladasTributariasPorPessoa(int idPessoa)
        {
            String SQLquery = @" select v.* from siatublu.vi_dividas_tributarias_pessoa v
                                    where    exists (select 0
          from siatublu.lancamento l
         where l.id_lancamento = v.id_lancamento
           and l.id_lancamento_situacao_motivo = 1 and l.id_lancamento_situacao = 1)
   and not exists (select 0
          from siatublu.lancamento l
         where l.id_lancamento = v.id_lancamento
           and l.id_tributo in (1, 3, 26)) and v.id_pessoa = " + idPessoa.ToString() + " order by id_lancamento desc";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViDividasTributariasCDL));

            IList<ViDividasTributariasCDL> list = query.List<ViDividasTributariasCDL>();
            if (list != null)
                return list;
            else
                return null;
        }


        public IList<ViDividasTributariasCDL> GetDividasParceladasTributariasPorPessoa(int idPessoa)
        {
            String SQLquery = @" select v.* from siatublu.vi_dividas_tributarias_pessoa v
                                    where not exists (select 0
          from siatublu.da_parc_lanc dpl, siatublu.da_parcelamento dp
         where dpl.id_lancamento = v.id_lancamento
           and dpl.id_da_parcelamento = dp.id_da_parcelamento
           and dp.id_da_parc_situacao = 1
           and dp.id_tipo_parcelamento = 5)
           and not exists (select 0
                   from siatublu.iss_parc_lanc dpl, siatublu.iss_parcelamento dp
                  where dpl.id_lancamento = v.id_lancamento
                    and dpl.id_iss_parcelamento = dp.id_iss_parcelamento
                    and dp.id_iss_parc_situacao = 1
                    and dp.id_tipo_parcelamento = 5)
            and exists (select 0 from siatublu.lancamento l where l.id_lancamento=v.id_lancamento and ((l.id_lancamento_situacao_motivo = 8)or(l.id_tributo in (1,3,26,21)))) and v.id_pessoa = " + idPessoa.ToString() + " order by id_lancamento desc";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViDividasTributariasCDL));

            IList<ViDividasTributariasCDL> list = query.List<ViDividasTributariasCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public IList<ViDividasTributariasCDL> GetDividasRenovarBlumenauPorPessoa(int idPessoa)
        {
            String SQLquery = @" select v.* from siatublu.vi_dividas_tributarias_pessoa v
 where ((exists
        (select 0
            from siatublu.da_parc_lanc dpl, siatublu.da_parcelamento dp
           where dpl.id_lancamento = v.id_lancamento
             and dpl.id_da_parcelamento = dp.id_da_parcelamento
             and dp.id_da_parc_situacao = 1
             and dp.id_tipo_parcelamento = 5)) or
       (exists (select 0
                   from siatublu.iss_parc_lanc dpl, siatublu.iss_parcelamento dp
                  where dpl.id_lancamento = v.id_lancamento
                    and dpl.id_iss_parcelamento = dp.id_iss_parcelamento
                    and dp.id_iss_parc_situacao = 1
                    and dp.id_tipo_parcelamento = 5)))
and v.id_pessoa = " + idPessoa.ToString() + " order by id_lancamento desc";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViDividasTributariasCDL));

            IList<ViDividasTributariasCDL> list = query.List<ViDividasTributariasCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public IList<ViDividasTributariasCDL> GetDividasTributariasPorPessoaTributo(int idPessoa, int idTributo)
        {
            String SQLquery = @" select v.* from siatublu.vi_dividas_tributarias_pessoa v
                                    where v.id_pessoa = " + idPessoa.ToString() +
                                                          " and v.id_tributo = " + idTributo.ToString() +
                                                          " order by id_lancamento desc";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViDividasTributariasCDL));

            IList<ViDividasTributariasCDL> list = query.List<ViDividasTributariasCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public IList<TributoCDL> GetTributosDividasTributariasPorPessoa(int idPessoa)
        {
            String SQLquery = @" select t.* from siatublu.tributo t
                                where t.id_tributo in (select distinct v.id_tributo from siatublu.vi_dividas_tributarias_pessoa v
                                    where v.id_pessoa = " + idPessoa.ToString() + ") ";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(TributoCDL));

            IList<TributoCDL> list = query.List<TributoCDL>();
            if (list != null)
                return list;
            else
                return null;
        }


        public string RetornaMotivosLancamentosPortributo(int idPessoa)
        {
            String SQLquery = @" select distinct t.descricao as tributo,
                (select siatublu.rowtocol('select distinct lsm.descricao from siatublu.lancamento_situacao_motivo lsm, siatublu.lancamento l,
        siatublu.vi_dividas_tributarias_pessoa v where v.id_lancamento = l.id_lancamento
   and v.id_tributo = ' ||
                                          v.id_tributo || '
   and lsm.id_lancamento_situacao_motivo = l.id_lancamento_situacao_motivo
   and not exists (select 0
          from siatublu.lancamento ll
         where ll.id_lancamento = v.id_lancamento
           and ll.id_tributo  in (1, 2, 3, 4, 16,26)
           and ll.id_lancamento_situacao_motivo in (1,8))
     and not exists
 (select 0
          from siatublu.da_parcelamento dp, siatublu.da_parc_lanc dpl
         where dp.id_da_parcelamento = dpl.id_da_parcelamento
           and dpl.id_lancamento = v.id_lancamento
           and dp.id_da_parc_situacao = 1
           and dp.id_tipo_parcelamento = 5)
   and v.id_pessoa = ' || v.id_pessoa ||
                                          ' order by lsm.descricao')
                   from dual) motivos
  from siatublu.vi_dividas_tributarias_pessoa v,
       siatublu.tributo                       t,
       siatublu.lancamento                             l
 where v.id_tributo = t.id_tributo
   and v.id_lancamento = l.id_lancamento
   and not exists (select 0
          from siatublu.lancamento ll
         where ll.id_lancamento = v.id_lancamento
           and ll.id_tributo  in (1, 2, 3, 4, 16,26)
           and ll.id_lancamento_situacao_motivo in (1,8))
     and not exists
 (select 0
          from siatublu.da_parcelamento dp, siatublu.da_parc_lanc dpl
         where dp.id_da_parcelamento = dpl.id_da_parcelamento
           and dpl.id_lancamento = v.id_lancamento
           and dp.id_da_parc_situacao = 1
           and dp.id_tipo_parcelamento = 5)
   and v.id_pessoa = " + idPessoa.ToString() + " order by t.descricao";
            return SQLquery; ;
        }
    }
}
