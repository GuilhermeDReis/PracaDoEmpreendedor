using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Framework;
using System.Data;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Model.BLL.Visa
{
    public class ControleProdutividadeBLL
    {
        public void InsertControleProdutividadeInterno(int IdPontuacaoProdTabela, int Identificador, string Texto, int IdUsuario, int? IdProcesso, int? Idpalestra)
        {
            IDbCommand command = ConnectionFactory.Instance().Session.GetCurrentSession().Connection.CreateCommand();
            command.CommandText = "SIATUBLU.PK_PONTUACAO_PROD.PR_INSERE_PONT_PROD_CONTR_VS";
            command.CommandType = CommandType.StoredProcedure;

            if (ConnectionFactory.Instance().Session.GetCurrentSession().Transaction != null)
                ConnectionFactory.Instance().Session.GetCurrentSession().Transaction.Enlist(command);

            IDbDataParameter param;
            param = command.CreateParameter();
            param.ParameterName = "pID_PONTUACAO_PROD_TABELA";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = IdPontuacaoProdTabela;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pID_USUARIO";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = IdUsuario;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pID_VIGILANCIA_SANITARIA";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = Identificador;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pDESCRICAO";
            param.DbType = DbType.String;
            param.Size = 1000;
            param.Direction = ParameterDirection.Input;
            param.Value = Texto;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pID_PROCESSO";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = IdProcesso;
            command.Parameters.Add(param);

            param = command.CreateParameter();
            param.ParameterName = "pID_PALESTRA";
            param.DbType = DbType.Int32;
            param.Direction = ParameterDirection.Input;
            param.Value = Idpalestra;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }

        public void InsertControleProdutividade(int IdPontuacaoProdTabela, int Identificador, string Texto,int IdProcesso,int? idpalestra)
        {
            SisUsuarioCDL usr = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            if (string.IsNullOrEmpty(usr.IdUsuarioSiatu))
                throw new Exception("Usuário para controle de produtividade não definido corretamente.");

            InsertControleProdutividadeInterno(IdPontuacaoProdTabela, Identificador, Texto, int.Parse(usr.IdUsuarioSiatu), IdProcesso, idpalestra);
        }

        public void InsertControleProdutividadeByFiscais(int IdPontuacaoProdTabela, int Identificador, string Texto, IList<FiscalCDL> lFiscais, int Idprocesso)
        {
            if (lFiscais.Count == 0)
                throw new Exception("Lista de Fiscais para controle de produtividade não definida corretamente.");

            ITransaction trans = null;
            bool comitar = (!ConnectionFactory.Instance().Session.GetCurrentSession().Transaction.IsActive && lFiscais.Count > 1);
            if (comitar)
                trans = ConnectionFactory.Instance().Session.GetCurrentSession().BeginTransaction();

            try {
                int? idpalestra = null;
                foreach (FiscalCDL f in lFiscais) {
                    InsertControleProdutividadeInterno(IdPontuacaoProdTabela, Identificador, Texto, f.Usuario.Id, Idprocesso, idpalestra);
                }
                if (comitar)
                    trans.Commit();
            }
            catch (Exception ex) {
                if (comitar)
                    trans.Rollback();
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public void InsertControleProdutividadeByFiscal(int IdPontuacaoProdTabela, int Identificador, string Texto, FiscalCDL fiscal, int Idprocesso, int? Idpalestra)
        {
            InsertControleProdutividadeInterno(IdPontuacaoProdTabela, Identificador, Texto, fiscal.Usuario.Id, Idprocesso, Idpalestra);
        }

        public void InsertControleProdutividadeByUsuario(int IdPontuacaoProdTabela, int Identificador, string Texto, UsuarioCDL usuario, int? Idprocesso,int? Idpalestra)
        {
            InsertControleProdutividadeInterno(IdPontuacaoProdTabela, Identificador, Texto, usuario.Id, Idprocesso, Idpalestra);
        }
    } 
}