namespace FEESC.Model.BLL
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL;
    using FEESC.Model.CDL.Siatu;
    using NHibernate.Criterion;
    using NHibernate;
    using System.Data;
    using FEESC.Framework.DAL;


    public class ViImovelUnidadePessoaBLL : GenericBLL<ViImovelUnidadePessoaCDL>
    {

        public IList<ViImovelUnidadePessoaCDL> PesquisaImovelPessoaContrib(string cpf_cnpj)
        {
            return PesquisaImovelPessoaContribInterna(cpf_cnpj);
        }

        public ViImovelUnidadePessoaCDL SelecionaPrimeiraUnidade(int idImovelUnidade)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Id", idImovelUnidade));
            IList<ViImovelUnidadePessoaCDL> lista = criteria.List<ViImovelUnidadePessoaCDL>();
            if (lista.Count > 0)
            {
                return lista[0];
            }
            else
                return null;
        }

        //Método para buscar imóveis e unidades de avaliacao de contribuintes pessoa jurídica
        private IList<ViImovelUnidadePessoaCDL> PesquisaImovelPessoaContribInterna(string cpf_cnpj)
        {
            string msg = "";
            try
            {
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Eq("CpfCnpj", cpf_cnpj));
                return criteria.List<ViImovelUnidadePessoaCDL>();
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(string.Concat(msg, ",", e.InnerException.Message.ToString()));
                else
                    throw new Exception(string.Concat(msg, ",", e.Message.ToString()));
            }
        }


        //Método para buscar imóveis de contribuintes pessoa jurídica
        public IList<Int32> GetImovelByImovelUnidade(string IdImovelUnidade)
        {
           string msg = "";
                    try
                    {
                        String SQLquery = @"  SELECT UNIQUE vi.id_imovel
                                                FROM siatublu.VI_IMOVEL_UNIDADE_PESSOA vi
                                               WHERE vi.id_imovel_unidade IN (" + IdImovelUnidade + ")";

                        IQuery query = ConnectionFactory.Instance().
                            Session.
                            GetCurrentSession().
                            CreateSQLQuery(SQLquery).AddScalar("id", NHibernateUtil.Int32);                      

                        IList<Int32> ids = query.List<Int32>();
                        return ids;

                    }
                    catch (Exception e)
                    {
                        if (e.InnerException != null)
                            throw new Exception(string.Concat(msg, ",", e.InnerException.Message.ToString()));
                        else
                            throw new Exception(string.Concat(msg, ",", e.Message.ToString()));
                    }
        }   
        

        public IList<ViImovelUnidadePessoaCDL> SelectByCPFCNPJ(string CPFCNPJ)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("cpf_cnpj", CPFCNPJ));
            IList<ViImovelUnidadePessoaCDL> list = criteria.List<ViImovelUnidadePessoaCDL>();
            if (list.Count > 0)
                return list;
            else
                return null;
        }

        /// <summary>
        /// Imóvel (somente para pessoas jurídicas). 
        /// Verificação se o endereço permite que o alvará possa ser revalidado.
        /// </summary>
        /// <param name="idImovelUnidade">id da imovel unidade</param>
        /// <param name="idPessoa">id da pessoa</param>
        /// <returns></returns>
        public bool VerificaImovelUnidadePessoa(int idPessoa, int idImovelUnidade)
        {
//            string sql = @" select count(*)
//                            from   siatublu.pessoa_pj_imovel_unidade a
//                            where  a.id_pessoa_pj_contribuinte = " + idPessoa + @"
//                            and    a.id_imovel_unidade = " + idImovelUnidade;

            string sql = @"select count(*)
                            from siatublu.imovel_unidade uni
                            inner join siatublu.pessoa_pj_imovel imv 
                            on imv.id_imovel = uni.id_imovel
                            where imv.id_pessoa_pj_contribuinte = " + idPessoa + @"
                            and uni.id_imovel_unidade = " + idImovelUnidade;

            //IQuery query = ConnectionFactory.Instance().
            //    Session.
            //    GetCurrentSession().
            //    CreateSQLQuery(sql);
            //Int32 count = Convert.ToInt32(query.UniqueResult());

            var list = ExecutaSqlQueryAsHashtable(sql);
            return list != null && list.Count > 0;
        }


    }


}

