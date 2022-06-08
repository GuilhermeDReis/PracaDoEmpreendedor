using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Framework.DAL;
using System.Data;
using FEESC.Framework.CDL;
using FEESC.Framework;

namespace FEESC.Model.BLL.Siatu
{
    public class ViParcelamentosAbertoPessoaBLL : GenericBLL<ViParcelamentosAbertoPessoaCDL>
    {

        public IList<ViParcelamentosAbertoPessoaCDL> GetParcelamentosAbertoPorPessoa(int idPessoa)
        {
            String SQLquery = @" select v.* from siatublu.vi_parcelamentos_aberto_pessoa v
                                    where v.id_pessoa = " + idPessoa.ToString() + "order by v.tributo";

            IQuery query = ConnectionFactory.Instance().
                Session.
                GetCurrentSession().
                CreateSQLQuery(SQLquery)
                    .AddEntity(typeof(ViParcelamentosAbertoPessoaCDL));

            IList<ViParcelamentosAbertoPessoaCDL> list = query.List<ViParcelamentosAbertoPessoaCDL>();
            if (list != null)
                return list;
            else
                return null;
        }

        public void CancelaDaParcelamento(int idParcelamento, int idUsuario, int idTributo, string NomeUsuario)
        {
            ITransaction transc = CurrentSession.BeginTransaction();
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);

                if (idUsuario == 0)
                {
                    //SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    idUsuario = 110376;//PORTAL DO CIDADÃO //int.Parse(usuario.IdUsuarioSiatu);
                }

                command.CommandText = "SIATUBLU.PK_LANC_SALDO.PR_CANCELA_PARCELAMENTO_DA";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pidusuario";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = idUsuario;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pid_da_parcelamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idParcelamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pidTributo";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idTributo;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pNomeUsuario";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                if (NomeUsuario == null)
                    param.Value = DBNull.Value;
                else
                    param.Value = NomeUsuario;
                command.Parameters.Add(param);

                command.ExecuteNonQuery();

                transc.Commit();
            }
            catch (Exception e)
            {
                transc.Rollback();
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }

        public void AtualizaFichaHomologado(int idLancamento, string dataReferencia)
        {
            ITransaction transc = CurrentSession.BeginTransaction();
            try
            {
                IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
                if (transc != null)
                    transc.Enlist(command);

                command.CommandText = "SIATUBLU.PK_LANC_SALDO.pr_ReajustaSaldoISSHomologado";
                command.CommandType = CommandType.StoredProcedure;

                IDbDataParameter param;
                param = command.CreateParameter();
                param.ParameterName = "pidLancamento";
                param.DbType = DbType.Int32;
                param.Direction = ParameterDirection.Input;
                param.Value = idLancamento;
                command.Parameters.Add(param);

                param = command.CreateParameter();
                param.ParameterName = "pDataReferencia";
                param.DbType = DbType.String;
                param.Direction = ParameterDirection.Input;
                param.Value = dataReferencia;
                command.Parameters.Add(param);              

                command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                if (e.InnerException != null)
                    throw new Exception(e.InnerException.Message.ToString());
                else
                    throw new Exception(e.Message.ToString());
            }
        }
    }
}
