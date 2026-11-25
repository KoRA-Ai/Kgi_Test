using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaseLogic
{
    public static class SqlFuncs
    {
        private static readonly string SettingFilePath = Path.Combine(Application.StartupPath, "dbsetting.txt");

        private static readonly object _lock = new object();
        private static string _connectionString;

        private static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                {
                    lock (_lock)
                    {
                        if (_connectionString == null)
                        {
                            SqlParams sqlParams = GetDBSettings();
                            if (sqlParams == null)
                            {
                                throw new Exception("dbsetting.txt設定檔有誤");
                            }
                            _connectionString = GetConnectionString(sqlParams);
                        }
                    }
                }
                return _connectionString;
            }
        }

        public static bool DoExecSql(string sql, params SqlParameter[] parameters)
        {
            int cnt = 0;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (SqlTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    cmd.Transaction = transaction;
                    try
                    {
                        cnt = cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            return (cnt != -1);
        }

        public static DataTable GetQueryTable(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                conn.Open();
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                da.Fill(dt);
            }
            return dt;
        }

        public static DataSet GetQueryDataSet(string sql, params SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                conn.Open();

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                da.Fill(ds);
            }
            return ds;
        }

        private static string GetConnectionString(SqlParams sqlParams)
        {
            string sql = string.Format(@"Data Source={0}; Initial Catalog={1}; User={2};Password={3}", sqlParams.ServerName, sqlParams.DatabaseName, sqlParams.Username, sqlParams.Password);
            return sql;
        }

        private static SqlParams GetDBSettings()
        {
            string[] lines = File.ReadAllLines(SettingFilePath);
            if (lines.Count() != 4)
            {
                return null;
            }
            string serverName = lines[0];
            string databaseName = lines[1];
            string username = lines[2];
            string psw = lines[3];

            return new SqlParams(serverName, databaseName, username, psw);
        }

        private class SqlParams
        {
            public string ServerName;
            public string DatabaseName;
            public string Username;
            public string Password;

            public SqlParams(string serverName, string databaseName, string username, string password)
            {
                ServerName = serverName;
                DatabaseName = databaseName;
                Username = username;
                Password = password;
            }
        }
    }
}