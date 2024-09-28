using AKC.VMS.Common.Tool;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.Common.DataBase
{
    internal static class DbConnection
    {
        private static string connectionString = null;
        private static int commandTimeout = 30;
        internal static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }
        internal static SqlCommand GetCommand(SqlConnection connection, string cmdText, CommandType cmdType, string[] paramsName = null, object[] paramsValue = null)
        {
            SqlCommand cmd = new SqlCommand(cmdText, connection);
            cmd.CommandTimeout = commandTimeout;
            cmd.CommandType = cmdType;
            if (paramsName != null && paramsValue != null)
            {
                for (int i = 0; i < paramsName.Length; i++)
                {
                    cmd.Parameters.AddWithValue(paramsName[i], paramsValue[i]);
                }
            }
            return cmd;
        }
        private static string GetConnectionString()
        {
            if (connectionString == null)
            {
                IniFile sqlInfo = new IniFile(@"Config\SqlServer.ini");
                string section = "ConnectionInfo";
                string dataSource = sqlInfo.GetValue("DataSource", section);
                string initialCatalog = sqlInfo.GetValue("InitialCatalog", section);
                string userId = sqlInfo.GetValue("UserId", section);
                string password = sqlInfo.GetValue("Password", section);

                connectionString = $"Data Source={dataSource};Initial Catalog={initialCatalog};User Id={userId};Password={password};Connect Timeout=3";

                int cmdTimeout = 30;
                if (sqlInfo.ContainsKey("CommandTimeout", section))
                {
                    cmdTimeout = sqlInfo.GetValue("CommandTimeout", section).ToInt();
                }
                else
                {
                    sqlInfo.Write("CommandTimeout", "30", section);
                }
                if (cmdTimeout < 30)
                {
                    cmdTimeout = 30;
                }
                commandTimeout = cmdTimeout;
            }
            return connectionString;
        }
    }
}
