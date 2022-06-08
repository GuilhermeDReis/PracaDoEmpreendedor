using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.DAL;
using NHibernate;
using System.Collections;
using System.Data.OracleClient;
using System.Data;
using System.Web;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Model.BLL.Erp
{
    public class PessoaErpBLL
    {
        public int GetIdPessoaByChaveErp(int chaveErp)
        {
            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery("select max(ie.chave_origem) id_pessoa " +
                    "from erp.bas$_integracao_e ie " +
                    "where ie.chave_destino =?")
                    .AddScalar("id_pessoa", NHibernateUtil.Int32)
                    .SetInt32(0, chaveErp);
            object res = query.UniqueResult();
            if (res != null)
            {
                return (int)res;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// Verifica se existe registro na tabela de integração do Siatu com o ERP
        /// </summary>
        /// <param name="pChaveErp">Chave do ERP</param>
        /// <returns></returns>
        public bool VerificaIntegracaoERP_Siatu(string pChaveErp)
        {
            string sql = @"select er.CHAVE_DESTINO from erp.bas$_integracao_e er where er.CHAVE_DESTINO = :chaveErp";
            IQuery query = ConnectionFactory.Instance().Session.GetCurrentSession().
                CreateSQLQuery(sql)
                    .AddScalar("CHAVE_DESTINO", NHibernateUtil.String)
                    .SetString("chaveErp", pChaveErp);
            IList res = query.List();
            if (res.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Verifica se existe cadastro no Siatu a partir de uma chave ERP
        /// </summary>
        /// <param name="pChaveErp"></param>
        /// <returns></returns>
        public Int32 SelectIdPessoaSiatuByChaveErp(Int32 pChaveErp)
        {
            string sql = @"SELECT pess.ID_PESSOA
                  FROM erp.bas$_cadastrogeral_e erca INNER JOIN siatublu.pessoa pess
                       ON (pess.cpf_cnpj = erca.cpf OR pess.cpf_cnpj = erca.cgc)
                 WHERE erca.inscricao = :chaveErp
                 ORDER BY PESS.PESSOA_TIPO DESC";
            IQuery query = ConnectionFactory.Instance().Session.GetCurrentSession().
                CreateSQLQuery(sql)
                    .AddScalar("ID_PESSOA", NHibernateUtil.Int32)
                    .SetInt32("chaveErp", pChaveErp);
            IList res = query.List();
            if (res.Count > 0)
            {
                return (Int32)res[0];
            }
            else
                return 0;
        }

        public bool CriaIntegracaoERP_Siatu(string pChaveERP, string pIdPessoaSiatu)
        {
            try
            {
                OracleCommand command = (OracleCommand)ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                command.CommandText = "ERP.ENS_PACK.BAS$_REGISTRA_INTEGRACAO";
                command.CommandType = CommandType.StoredProcedure;

                OracleParameter param_avOrigem = new OracleParameter();
                param_avOrigem.ParameterName = "avOrigem";
                param_avOrigem.OracleType = OracleType.VarChar;
                param_avOrigem.Direction = ParameterDirection.Input;
                param_avOrigem.Value = "SIATU";
                command.Parameters.Add(param_avOrigem);

                OracleParameter param_avAcao = new OracleParameter();
                param_avAcao.ParameterName = "avAcao";
                param_avAcao.OracleType = OracleType.VarChar;
                param_avAcao.Direction = ParameterDirection.Input;
                param_avAcao.Value = "INSERT";
                command.Parameters.Add(param_avAcao);

                OracleParameter param_avtagIntegracao = new OracleParameter();
                param_avtagIntegracao.ParameterName = "avtagIntegracao";
                param_avtagIntegracao.OracleType = OracleType.VarChar;
                param_avtagIntegracao.Direction = ParameterDirection.Input;
                param_avtagIntegracao.Value = "SIATU_PJF";
                command.Parameters.Add(param_avtagIntegracao);

                OracleParameter param_anChaveChaveOrigem = new OracleParameter();
                param_anChaveChaveOrigem.ParameterName = "anChaveChaveOrigem";
                param_anChaveChaveOrigem.OracleType = OracleType.Number;
                param_anChaveChaveOrigem.Direction = ParameterDirection.Input;
                param_anChaveChaveOrigem.Value = Convert.ToInt32(pIdPessoaSiatu);
                command.Parameters.Add(param_anChaveChaveOrigem);

                OracleParameter param_anChaveDestino = new OracleParameter();
                param_anChaveDestino.ParameterName = "anChaveDestino";
                param_anChaveDestino.OracleType = OracleType.Number;
                param_anChaveDestino.Direction = ParameterDirection.Input;
                param_anChaveDestino.Value = Convert.ToInt32(pChaveERP);
                command.Parameters.Add(param_anChaveDestino);

                OracleParameter param_AV_RETORNO = new OracleParameter();
                param_AV_RETORNO.ParameterName = "AV_RETORNO";
                param_AV_RETORNO.OracleType = OracleType.Int32;
                param_AV_RETORNO.Direction = ParameterDirection.Output;
                //param_AV_RETORNO.Value = string.Empty;
                command.Parameters.Add(param_AV_RETORNO);

                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool possuiChaveERP(int idPessoa)
        {
            int c = GetChaveERPByIdPessoa(idPessoa);
            if (c == -1)
            {
                throw new Exception("Seu usuário está com problemas de cadastro da prefeitura. Favor entrar em contato com o suporte das consultas online e relate o problema. Informe o número da sua consulta.");
            }
            else
                if (c == 0)
                {
                    return false;
                }
                else
                    return true;
        }

        public int GetChaveERPByIdPessoa(int idPessoa)
        {
            int ChaveErp = 0;
            string sql = @"select ie.chave_destino chaveErp 
                               from erp.bas$_integracao_e ie 
                               inner join siatublu.pessoa p on
                               ie.chave_origem=to_char(p.id_pessoa)
                               where p.ID_PESSOA = " + idPessoa;
            IQuery query = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(sql);

            IList res = query.List();
            if (res.Count > 0)
            {
                if (res.Count > 1)
                    ChaveErp = -1;
                else
                    ChaveErp = int.Parse(res[0].ToString());
            }
            else
            {
                string update = "update siatublu.pessoa set nome = nome where id_pessoa = " + idPessoa;
                query = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(update);
                query.ExecuteUpdate();
                res = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(sql).List();
                if (res.Count > 0)
                {
                    ChaveErp = int.Parse(res[0].ToString());
                }
            }

            return ChaveErp;
        }
    }
}
