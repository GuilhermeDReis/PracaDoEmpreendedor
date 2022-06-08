namespace FEESC.Model.BLL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL.Siatu;
    using NHibernate;
    using NHibernate.Criterion;
    using NHibernate.Engine;
    using System.Collections;
    using NHibernate.Transform;
    using FEESC.Framework;
    using FEESC.Framework.DAL;
    using System.Data;

    public class VImovelBLL : GenericBLL<ViImovelCDL>
    {


        public ViImovelCDL SelectImovelByIq(string iq)
        {
            string unidade = "000";
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Trdsiq", iq));
            criteria.Add(Expression.Eq("Unidade", unidade));
            IList<ViImovelCDL> list = criteria.List<ViImovelCDL>();
            if (list.Count > 0)
                return list[0];
            else
                return null;
        }

        public IList<ViImovelCDL> SelectImovelUnidadeByIdLote(int idIdLote)
        {

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("IdLote", idIdLote));
            criteria.Add(Expression.Not(Expression.Eq("Unidade", "000")));
            criteria.AddOrder(Order.Asc("Unidade"));
            return criteria.List<ViImovelCDL>();
        }

        public IList<ViImovelCDL> SelectByProprietario(string nomeProprietario, string bairro)
        {
            if (nomeProprietario != null)
            {
                ICriteria criteria = this.CreateCriteria();
                if (string.IsNullOrEmpty(bairro))
                    criteria.Add(Expression.Like("ProprietarioDireito", "%" + nomeProprietario.ToUpper() + "%"));
                else
                    criteria.Add(Expression.Or(
                        Expression.Like("ProprietarioDireito", "%" + nomeProprietario.ToUpper() + "%"),
                        Expression.Eq("BairroImovel", "%" + bairro.ToUpper() + "%")));
                criteria.Add(Expression.Not(Expression.Eq("Unidade", "000")));
                criteria.AddOrder(Order.Asc("ProprietarioDireito"));
                criteria.AddOrder(Order.Asc("LogradouroImovel"));
                return criteria.List<ViImovelCDL>();
            }
            return null;
        }

        public IList<ViImovelCDL> GetImoveisByProprietario(int idPessoa)
        {
            string sql = @"select v.* from siatublu.vi_imovel v
                            inner join siatublu.imovel_proprietario ip
                            on ip.id_imovel = v.id_imovel
                            where ip.id_pessoa = " + idPessoa;
            return CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViImovelCDL)).List<ViImovelCDL>();
        }


        public ViImovelCDL SelectByNumeroCadastro(int NumeroCadastro)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("NumeroCadastro", NumeroCadastro));
            IList<ViImovelCDL> list = criteria.List<ViImovelCDL>();
            if (list.Count > 0)
                return list[0];
            else
                return null;
        }

        public bool ImovelExiste(int NumeroCadastro)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("NumeroCadastro", NumeroCadastro));
            IList<ViImovelCDL> list = criteria.List<ViImovelCDL>();
            if (list.Count > 0)
                return true;
            else
                return false;
        }

        public bool ImovelComDebitos(int NumeroCadastro)
        {

            IList lista = CurrentSession.GetNamedQuery("SqlQueryLancamentoImovel")
                                            .SetInt64("id_imovel", NumeroCadastro)
                                            .SetResultTransformer(Transformers.AliasToEntityMap)
                                            .List();

            if (lista.Count > 0)
                return true;
            else
                return false;
        }

        public String GeraTextoCertidao(int IdPessoa, int IdImovel, out String TipoCertidao)
        {

            IList lista = CurrentSession.GetNamedQuery("SqlQueryLancamentos")
                                            .SetInt64("id_pessoa", IdPessoa)
                                            .SetInt64("id_imovel", IdImovel)
                                            .SetResultTransformer(Transformers.AliasToEntityMap)
                                            .List();

            if (lista.Count == 0)
            {
                TipoCertidao = "Certidão Negativa de Débito";
                return "Certificamos, nos termos do artigo 205 do Código Tributário Nacional (CTN-Lei n.°5.172, de 25.10.1966), que inexiste débito impeditivo para a expedição desta Certidão em nome do contribuinte acima identificado.";
            }
            else
            {
                String sRetorno;
                bool ParcelaVencida = false;
                foreach (Hashtable reg in lista)
                {
                    if (DateTime.Compare((DateTime)reg["DATA_VENCIMENTO"], DateTime.Today) < 0)
                        ParcelaVencida = true;
                }

                if (ParcelaVencida)
                {
                    TipoCertidao = "Certidão Positiva de Débito";
                    sRetorno = "Certificamos que, em nome e/ou endereço do contribuinte supra, consta(m) o(s) seguinte(s) débito(s), exclusivamente no que se refere aos imóveis relacionados abaixo.";
                }
                else
                {
                    TipoCertidao = "Certidão Positiva de Débito com efeito de Negativa";
                    sRetorno = "Certificamos, nos termos do artigo 206 do Código Tributário Nacional (CTN-Lei n.°5.172, de 25.10.1966), que em nome e/ou endereço do contribuinte supra, e respectivo(s) cadastro(s) abaixo descrito(s), consta a existência de débito, não vencido, a seguir relacionado(s).";
                }

                sRetorno = sRetorno + "\n\n";
                int IdLancamento = 0;
                foreach (Hashtable reg in lista)
                {
                    if (int.Parse(reg["ID_LANCAMENTO"].ToString()) != IdLancamento)
                    {
                        sRetorno = sRetorno + "Exercício: " + reg["EXERCICIO"].ToString() + "     Tributo: " + reg["SIGLA"].ToString() + "\n";
                        IdLancamento = int.Parse(reg["ID_LANCAMENTO"].ToString());
                    }
                }
                return sRetorno;
            }
        }

        /// <summary>
        /// Pesquisa de imóvel 
        /// </summary>
        /// <param name="cpf_cnpj"></param>
        /// <param name="bairro"></param>
        /// <param name="logradouro"></param>
        /// <param name="numero"></param>
        /// <param name="cep"></param>
        /// <returns></returns>
        public IList<ViImovelCDL> PesquisaImovel(string cpf_cnpj, string numeroCadastro, string inscricaoCadastral,
                                    string bairro, string logradouro, string numeroInicial, string numeroFinal, string cep)
        {

            String SQLquery = @"  SELECT imov.*
                                  FROM siatublu.imovel_proprietario imopro,
                                       siatublu.VI_IMOVEL imov, siatublu.IMOVEL i, siatublu.pessoa pes
                                 WHERE imopro.id_imovel = imov.id_imovel
                                   AND imov.id_imovel = i.id_imovel
                                   AND i.numero_cadastro > 0
                                   AND i.ATIVO = 'S' 
                                   AND imopro.ID_PESSOA = pes.ID_PESSOA ";


            if (!string.IsNullOrEmpty(cpf_cnpj))
                SQLquery += " and pes.CPF_CNPJ = '" + cpf_cnpj + "'";
            if (!string.IsNullOrEmpty(numeroCadastro))
                SQLquery += " and i.NUMERO_CADASTRO = " + numeroCadastro;
            if (!string.IsNullOrEmpty(inscricaoCadastral) && inscricaoCadastral != "_._.__.____.____.___")
                SQLquery += " and i.INSCRICAO_CADASTRAL = '" + inscricaoCadastral.Replace(".", "") + "'";
            if (!string.IsNullOrEmpty(bairro))
                SQLquery += " and imov.BAIRRO_IMOVEL LIKE '%" + bairro + "%'";
            if ((!string.IsNullOrEmpty(logradouro)) && logradouro != "SELECIONE")
                SQLquery += " and imov.LOGRADOURO_IMOVEL like  '%" + logradouro + "%'";
            if (!string.IsNullOrEmpty(cep) && cep != "_____-___")
                SQLquery += " and imov.CEP_IMOVEL = '" + cep + "'";

            if (!string.IsNullOrEmpty(numeroInicial) && !string.IsNullOrEmpty(numeroFinal))
                SQLquery += " and imov.NUMERO_IMOVEL BETWEEN " + numeroInicial + " AND " + numeroFinal;
            else if (!string.IsNullOrEmpty(numeroInicial))
                SQLquery += " and imov.NUMERO_IMOVEL = " + numeroInicial;
            else if (!string.IsNullOrEmpty(numeroFinal))
                SQLquery += " and imov.NUMERO_IMOVEL = " + numeroFinal;

            SQLquery += " ORDER BY i.INSCRICAO_CADASTRAL ";
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViImovelCDL));

            IList<ViImovelCDL> lista = query.List<ViImovelCDL>();
            return lista;
        }

        public string RetornaIdEnderecoFisico(string numeroCadastro)
        {

            String SQLquery = @"  select vi.id_endereco_fisico from vi_imovel vi where numero_cadastro = " 
                + numeroCadastro;

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery);


            return query.ToString() ;
        }


    }
}

