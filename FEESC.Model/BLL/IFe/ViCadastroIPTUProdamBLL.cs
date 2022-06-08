namespace FEESC.Model.BLL.IFe
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL;
    using FEESC.Model.CDL.IFe;
    using NHibernate.Criterion;
    using NHibernate;
    using System.Data;   
    using System.Data.OracleClient;

    public class ViCadastroIPTUProdamBLL : GenericBLL<ViCadastroIPTUProdamCDL>
    {
        public IList<ViCadastroIPTUProdamCDL> RetornaCadastroIPTU()
        {
            try
            {
                string sqlIPTU = @" SELECT VIP.* FROM SIATUBLU.VI_CADASTROIPTU_PRODAM VIP ";

                IQuery query = this.CurrentSession.
                    CreateSQLQuery(sqlIPTU).
                    AddEntity(typeof(ViCadastroIPTUProdamCDL));

                return query.List<ViCadastroIPTUProdamCDL>();
            }
            catch (Exception e)
            {
                string mes = e.Message;//recupera o erro!
                return new List<ViCadastroIPTUProdamCDL>();
            }
        }

        /*
         * Método de atualização do campo ENVIADO_PRODAM para as guias que foram enviadas com sucesso!!!
         */
        public void ExecutaAtualizacaoImovel(int nroCadastro)
        {
            try
            {
                ITransaction transacao = CurrentSession.BeginTransaction();                                       
                OracleCommand command = (OracleCommand)this.CurrentSession.Connection.CreateCommand();
                transacao.Enlist(command);

                command.CommandText =
                @"UPDATE SIATUBLU.IMOVEL SET ENVIADO_PRODAM = 'S' WHERE NUMERO_CADASTRO = :pNumeroCadastro";

                command.CommandType = CommandType.Text;

                OracleParameter oppNumeroCadastro = new OracleParameter("pNumeroCadastro", OracleType.Int32);
                oppNumeroCadastro.Value = nroCadastro;
                command.Parameters.Add(oppNumeroCadastro);

                command.ExecuteNonQuery();

                transacao.Commit();
            }
            catch (Exception ex)
            {
                string mes = ex.Message;//recupera o erro!
            }
        }
    }
}

