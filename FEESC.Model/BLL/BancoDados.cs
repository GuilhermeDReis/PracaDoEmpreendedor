using System;
using System.Collections.Generic;
using System.Text;
using System.Data.OracleClient;
using System.Configuration;
using NHibernate;
using System.Data.Common;
using System.Data;

namespace FEESC.Model
{
    public class BancoDados
    {
        //private string strConexao = "Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=172.17.2.89)(PORT=1521)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=ORADEV)));User ID=FEESC;Password=t0m4h4wk;";
        private string strConexao = ConfigurationManager.ConnectionStrings["Aquarium"].ToString();
        private string strConexaoCartografia = ConfigurationManager.ConnectionStrings["Cartografia"] != null ? ConfigurationManager.ConnectionStrings["Cartografia"].ToString() : string.Empty;

        public static string STR_CONEXAO_FEESC = ConfigurationManager.ConnectionStrings["Aquarium"].ToString();
        public static string STR_CONEXAO_CARTOGRAFIA = ConfigurationManager.ConnectionStrings["Cartografia"] != null ? ConfigurationManager.ConnectionStrings["Cartografia"].ToString() : string.Empty;

        private string _consulta;
        private string _executar;
        private OracleConnection conexao;
        private OracleDataReader _reader = null;
        private OracleCommand comando;

        public string executar
        {
            get
            {
                return _executar;
            }
            set
            {
                if (_executar == value)
                    return;
                _executar = value;

                comando = new OracleCommand(_executar, conexao);
                comando.ExecuteNonQuery();
            }
        }



        public string Consulta
        {
            get
            {
                return _consulta;
            }
            set
            {
                _consulta = value;
                comando = new OracleCommand(_consulta, conexao);
                _reader = comando.ExecuteReader();
            }
        }

        public OracleDataReader Reader
        {
            get
            {
                return _reader;
            }
        }

        public BancoDados()
        {
            conexao = new OracleConnection(strConexao);
            conexao.Open();
        }

        public BancoDados(string pConexao)
        {
            conexao = new OracleConnection(pConexao);
            conexao.Open();
        }

        public void Close()
        {
            conexao.Close();
        }

        /// <summary>
        /// Retorna data table de um select
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string sql)
        {
            OracleDataAdapter da = new OracleDataAdapter();
            OracleCommand cmd = new OracleCommand(sql);
            cmd.Connection = conexao;
            DataTable dt = new DataTable();
            da.SelectCommand = cmd;
            da.Fill(dt);
            if (!dt.HasErrors)
            {
                if (dt.Rows.Count > 0)
                    return dt;
                else
                    return null;
            }
            else
                return null;
        }

        public object ExecuteScalar(string sql)
        {
            OracleDataAdapter da = new OracleDataAdapter();
            OracleCommand cmd = new OracleCommand(sql);
            cmd.Connection = conexao;
            return cmd.ExecuteScalar();
        }
    }
}
