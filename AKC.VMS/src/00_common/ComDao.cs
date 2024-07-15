using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AKC.VMS.src.common
{
    public class ComDao
    {
        private string connectionString = "";

        protected ComDao(string _connectionString)
        {
            connectionString = _connectionString;
        }

        protected DataTable selectDataTable(string sql)
        {
            DataTable result = new DataTable();
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Ss][Ee][Ll][Ee][Cc][Tt]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("Select Query가 아닙니다.");
                }
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter sqlReturn = new SqlDataAdapter(sql, conn);
                    sqlReturn.Fill(result);
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected T callProcedureSingle<T>(string sql, object param)
        {
            T result = default(T);
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Ee][Xx][Ee][Cc]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("프로시저 호출 형식이 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.QuerySingleOrDefault<T>(sql, new DynamicParameters(param));
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected List<T> callProcedureList<T>(string sql, object param)
        {
            List<T> result = new List<T>();
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Ee][Xx][Ee][Cc]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("프로시저 호출 형식이 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.Query<T>(sql, new DynamicParameters(param)).AsList<T>();
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected List<T> selectList<T>(string sql, object param)
        {
            List<T> result = new List<T>();
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Ss][Ee][Ll][Ee][Cc][Tt]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("Select Query가 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.Query<T>(sql, new DynamicParameters(param)).AsList<T>();
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected T selectSingle<T>(string sql, object param)
        {
            T result = default(T);
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Ss][Ee][Ll][Ee][Cc][Tt]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("Select Query가 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.QuerySingleOrDefault<T>(sql, new DynamicParameters(param));
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected List<T> selectList<T>(string sql)
        {
            List<T> result = new List<T>();
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Ss][Ee][Ll][Ee][Cc][Tt]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("Select Query가 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.Query<T>(sql).AsList<T>();
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected T selectSingle<T>(string sql)
        {
            T result = default(T);
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Ss][Ee][Ll][Ee][Cc][Tt]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("Select Query가 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.QuerySingleOrDefault<T>(sql);
                }
            } 
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected int insert(string sql, object param)
        {
            int result = 0;
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Ii][Nn][Ss][Ee][Rr][Tt]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("Insert Query가 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.Execute(sql, new DynamicParameters(param));
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected int update(string sql, object param)
        {
            int result = 0;
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Uu][Pp][Dd][Aa][Tt][Ee]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("Update Query가 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.Execute(sql, new DynamicParameters(param));
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected int update(string sql)
        {
            int result = 0;
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Uu][Pp][Dd][Aa][Tt][Ee]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("Update Query가 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.Execute(sql);
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        protected int delete(string sql, object param)
        {
            int result = 0;
            try
            {
                if (string.IsNullOrEmpty(sql))
                {
                    throw new Exception("쿼리 구문이 없거나 null입니다.");
                }
                string pattern = @"^[Dd][Ee][Ll][Ee][Tt][Ee]";

                var match = Regex.IsMatch(sql.Trim(), pattern);

                if (!match)
                {
                    throw new Exception("Delete Query가 아닙니다.");
                }

                using (IDbConnection conn = new SqlConnection(connectionString))
                {
                    result = conn.Execute(sql, new DynamicParameters(param));
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }
    }
}
