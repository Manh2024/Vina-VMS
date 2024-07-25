using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.Common.DataBase
{
    internal static class DbExecute
    {
        public static DataSet ExecuteProcDataSet(string procName, string[] paramsName = null, object[] paramsValue = null)
        {
            if (!IsValidParams(paramsName, paramsValue)) return null;
            try
            {
                DataSet ds = new DataSet();
                using (var connection = DbConnection.GetConnection())
                using (var cmd = DbConnection.GetCommand(connection, procName, CommandType.StoredProcedure, paramsName, paramsValue))
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    connection.Open();
                    sda.Fill(ds);
                }
                return ds;
            }
            catch
            {
                return null;
            }
        }
        public static DataTable ExecuteProcTable(string procName, string[] paramsName = null, object[] paramsValue = null)
        {
            if (!IsValidParams(paramsName, paramsValue)) return null;
            try
            {
                DataTable dt = new DataTable();
                using (var connection = DbConnection.GetConnection())
                using (var cmd = DbConnection.GetCommand(connection, procName, CommandType.StoredProcedure, paramsName, paramsValue))
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    connection.Open();
                    sda.Fill(dt);
                }
                return dt;
            }
            catch
            {
                return null;
            }
        }
        public static DataSet ExcuteQueryDataSet(string query)
        {
            try
            {
                DataSet ds = new DataSet();
                using (var connection = DbConnection.GetConnection())
                using (var cmd = DbConnection.GetCommand(connection, query, CommandType.Text))
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    connection.Open();
                    sda.Fill(ds);
                }
                return ds;
            }
            catch
            {
                return null;
            }
        }
        public static DataTable ExcuteQueryTable(string query)
        {
            try
            {
                DataTable dt = new DataTable();
                using (var connection = DbConnection.GetConnection())
                using (var cmd = DbConnection.GetCommand(connection, query, CommandType.Text))
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    connection.Open();
                    sda.Fill(dt);
                }
                return dt;
            }
            catch
            {
                return null;
            }
        }
        /// <summary>
        /// Truy vấn sql bằng query text.
        /// </summary>
        /// <param name="query"></param>
        /// <returns>Trả về số row ảnh hưởng bởi truy vấn hoặc -1 nếu xảy ra lỗi</returns>
        public static int ExecuteNonQuery(string query)
        {
            try
            { 
            using (var connection = DbConnection.GetConnection())
            using (var cmd = DbConnection.GetCommand(connection, query, CommandType.Text))
            {
                connection.Open();
                return cmd.ExecuteNonQuery();
            }
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// Truy vấn sql bằng query text.
        /// </summary>
        /// <param name="query"></param>
        /// <returns>Trả về giá trị của hàng đầu tiên và cột đầu tiên của câu lệnh truy vấn được.
        /// Null nếu không có giá trị hoặc xảy ra lỗi truy vấn.</returns>
        public static object ExecuteScalar(string query)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                using (var cmd = DbConnection.GetCommand(connection, query, CommandType.Text))
                {
                    connection.Open();
                    return cmd.ExecuteScalar();
                }
            }
            catch
            {
                return null;
            }
        }
        private static bool IsValidParams(string[] paramsName, object[] paramsValue)
        {
            if (paramsName is null && paramsValue is null)
                return true;
            else if (paramsName is null || paramsValue is null)
                return false;
            else if (paramsName.Length == paramsValue.Length)
                return true;
            else 
                return false;
        }
    }
}
