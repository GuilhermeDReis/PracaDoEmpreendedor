using System;
using System.Data;
using System.Configuration;
using System.Web;
using FEESC.Framework.DAL;
using NHibernate;
using System.Data.Common;
using NHibernate.Criterion;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;

namespace FEESC.Model.BLL.ERP
{
    public class ProcessoErpBLL
    {

        public string GetInfoProcesso(string tipo_processo, int processo, string exercicio)
        {
            ISQLQuery query = ConnectionFactory.
                Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery("select erp.pro$_informacao_processo_f (0, ?, ?, ?, '', 'HTML') AS texto FROM DUAL");
            query.AddScalar("texto", NHibernateUtil.String);
            query.SetString(0, exercicio);
            query.SetInt32(1, processo);
            query.SetString(2, tipo_processo);

            Object res = query.UniqueResult();

            if (res != null)
                return res.ToString();
            else
                return "";
        }

        public int CriaProcessoVisa(int assunto, int grupo, int inscricao, string obs, string dpto_origem,
            string dpto_destino, ITransaction transc)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);
            command.CommandText = "PK_FEESC.cria_processo_visa";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "assunto";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = assunto;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "grupo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = grupo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "inscricao";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = inscricao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "dpto_origem";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            if (dpto_origem.Length > 0)
                param.Value = dpto_origem;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "dpto_destino";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            if (dpto_destino.Length > 0)
                param.Value = dpto_destino;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "observacao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            if (!String.IsNullOrEmpty(obs))
                param.Value = obs;
            else
                param.Value = "Processo aberto pelo PORTAL DO CIDADÃO";
            command.Parameters.Add(param);

            IDbDataParameter paramNumero = command.CreateParameter();
            paramNumero.ParameterName = "idprocesso";
            paramNumero.DbType = DbType.Int32;
            paramNumero.Size = 10;
            paramNumero.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramNumero);

            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "erro";
            paramErro.DbType = DbType.String;
            paramErro.Size = 1000;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);

            command.ExecuteNonQuery();

            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            return int.Parse(paramNumero.Value.ToString());
        }


        public int  CriaProcessoERP(
            string tipo,
            int grupo,
            int assunto,
            int inscricao,
            string observacao,
            string sintese,
            string dpto_origem,
            string dpto_destino,
            string anonimo,
            int prazo,
            ITransaction transc)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            if (transc != null)
                transc.Enlist(command);

            command.CommandText = "PK_FEESC.CRIA_PROCESSO_ERP";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "tipoERP";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = tipo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "grupoERP";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = grupo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "assuntoERP";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = assunto;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "inscricao";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = inscricao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "observacao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            if (observacao.Length > 0)
                param.Value = observacao;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "sintese";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = sintese;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "dpto_origem";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dpto_origem;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "dpto_destino";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dpto_destino;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "anonimo";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = anonimo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "prazo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = prazo;
            command.Parameters.Add(param);

            IDbDataParameter paramNumero = command.CreateParameter();
            paramNumero.ParameterName = "idprocesso";
            paramNumero.DbType = DbType.Int32;
            paramNumero.Size = 10;
            paramNumero.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramNumero);

            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "erro";
            paramErro.DbType = DbType.String;
            paramErro.Size = 1000;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);

            command.ExecuteNonQuery();

            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            return int.Parse(paramNumero.Value.ToString());
        }

        public int CriaProcessoERPEndereco(
              string tipo,
              int grupo,
              int assunto,
              int inscricao,
              string observacao,
              string sintese,
              string dpto_origem,
              string dpto_destino,
              string anonimo,
              int idLogradouro,
              string Logradouro,
              int idBairro,
              string Bairro,
              string Cep,
              string NumeroImovel,
              int prazo)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            command.CommandText = "PK_FEESC.CRIA_PROCESSO_ERP_ENDERECO";
            command.CommandType = CommandType.StoredProcedure;

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "tipoERP";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = tipo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "grupoERP";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = grupo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "assuntoERP";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = assunto;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "inscricao";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = inscricao;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "observacao";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            if (observacao.Length > 0)
                param.Value = observacao;
            else
                param.Value = DBNull.Value;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "sintese";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = sintese;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "dpto_origem";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dpto_origem;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "dpto_destino";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = dpto_destino;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "anonimo";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = anonimo;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "id_codigo_logradouro";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = idLogradouro;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "logradouro";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = Logradouro;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "id_bairro";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = Bairro;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "bairro";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = Bairro;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "CEP";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = Cep;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "numeroIMOVEL";
            param.DbType = DbType.String;
            param.Direction = ParameterDirection.Input;
            param.Value = NumeroImovel;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "prazo";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = prazo;
            command.Parameters.Add(param);

            IDbDataParameter paramNumero = command.CreateParameter();
            paramNumero.ParameterName = "idprocesso";
            paramNumero.DbType = DbType.Int32;
            paramNumero.Size = 10;
            paramNumero.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramNumero);

            IDbDataParameter paramErro = command.CreateParameter();
            paramErro.ParameterName = "erro";
            paramErro.DbType = DbType.String;
            paramErro.Size = 1000;
            paramErro.Direction = ParameterDirection.Output;
            command.Parameters.Add(paramErro);

            command.ExecuteNonQuery();

            if (paramErro.Value != null && paramErro.Value.ToString().Trim() != "")
                throw new Exception(paramErro.Value.ToString());
            return int.Parse(paramNumero.Value.ToString());
        }

        public static string retornaNumeroProtocolo(int pIdProcessoSiatu)
        {
            string sql = string.Format(@"SELECT p.numero || '/' || p.exercicio nro_protocolo
                      FROM siatublu.PROCESSO p, erp.ERP$_PROTOCOLO_CONSULTA_V v
                    where p.CHAVE_ERP_PROTOCOLO = v.CHAVE_UNICA(+)
                       and p.id_processo = {0}", pIdProcessoSiatu);
            object o = Singleton<BancoDados>.Instance.ExecuteScalar(sql);
            return Convert.ToString(o);
        }
    }
}
