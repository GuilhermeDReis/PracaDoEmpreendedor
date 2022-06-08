using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.BLL;
using FEESC.Framework;
using System.Data.OracleClient;
using NHibernate;
using NHibernate.Criterion;
using NHibernate.Transaction;

namespace FEESC.Model.BLL.Visa
{
    public class LoteReceituarioBLL : GenericBLL<LoteReceituarioCDL>
    {

        /// <summary>
        /// Classe responsável por zerar a sequence usada para a numeração dos receituários emitidos.
        /// A cada mudança de lote, este método deve ser chamado.
        /// </summary>
        public void ReiniciaNumeracao()
        {
            string criaSequence = "create sequence sq_vs_nro_receituario START WITH 1 MAXVALUE 999999999999999999999999999 NOCACHE";
            string deletaSequence = "drop sequence sq_vs_nro_receituario";
            OracleConnection conexao = (OracleConnection)Singleton<LoteReceituarioBLL>.Instance.CurrentSession.Connection;
            ITransaction transacao = this.CurrentSession.BeginTransaction();

            //Apaga a sequence
            OracleCommand comando = new OracleCommand(deletaSequence, conexao);
            transacao.Enlist(comando);
            try
            {
                comando.ExecuteNonQuery();
            }
            finally
            { //caso a sequence não exista, força a criação da mesma
                //Cria novamente a sequence para reinicia-la
                comando = new OracleCommand(criaSequence, conexao);
                transacao.Enlist(comando);
                comando.ExecuteNonQuery();
                transacao.Commit();
            }
        }


        /// <summary>
        /// Geração automárica de lote (ainda não está sendo usado!!!!!)
        /// </summary>
        private void CriaLoteExercicioCorrente()
        {
            try
            {
                ReiniciaNumeracao();
                int anoCorrente = DateTime.Now.Year;
                DateTime inicial = new DateTime(anoCorrente, 1, 1);
                DateTime final = new DateTime(anoCorrente, 12, 31);
                LoteReceituarioCDL lote = new LoteReceituarioCDL("Lote " + anoCorrente.ToString(), inicial, final);
                this.Insert(lote);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public LoteReceituarioCDL RetornaLoteAtivo()
        {
            try
            {
                //String = "select * from vc_lote_receituario where data_inicio >= " + DateTime.Now.ToString("dd/MM/yyyy"

                //IQuery query = this.CurrentSession.CreateSQLQuery("").AddEntity()
                ICriteria criteria = this.CreateCriteria();
                criteria.Add(Expression.Ge("DataFim", DateTime.Now));
                criteria.Add(Expression.Le("DataInicio", DateTime.Now));                
                IList<LoteReceituarioCDL> lista = criteria.List<LoteReceituarioCDL>();
                if (lista.Count != 0)
                {
                    if (lista.Count == 1)//Força a existência de somente um lote por período
                    {
                        if (lista[0].Ativo)
                        {
                            return lista[0];
                        }
                        else
                        {
                            lista[0].Ativo = true;
                            this.Update(lista[0]);
                            ReiniciaNumeracao();
                            return lista[0];
                        }
                    }
                    else
                        throw new Exception("Existe mais de um lote cadastrado para o exercício corrente.");
                }
                else
                {
                    throw new Exception("Não existe lote cadastrado para o período atual.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Int32 GeraNumeroReceituario()
        {
            try
            {
                IQuery query = this.CurrentSession.CreateSQLQuery("select sq_vs_nro_receituario.nextval n from dual").AddScalar("n", NHibernateUtil.Int32);                

                /*
                OracleConnection conexao = (OracleConnection)Singleton<LoteReceituarioBLL>.Instance.CurrentSession.Connection;
                OracleCommand comando = new OracleCommand("select sq_vs_nro_receituario.nextval from dual", conexao);
                ITransaction transacao = this.CurrentSession.BeginTransaction();
                transacao.Enlist(comando);
                */
                Object numero = query.UniqueResult();
                return Convert.ToInt32(numero);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

    }

}
