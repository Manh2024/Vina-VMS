using AKC.VMS.CommonData;
using AKC.VMS.src.common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.mapper
{
    public class FormLoginMapper : ComDao
    {
        public FormLoginMapper(string _connectionString) : base(_connectionString)
        {
        }

        public int chkUserInfo(UserInfo param)
        {
            int result = 0;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("    COUNT(*) ");
                sql.AppendLine("   FROM");
                sql.AppendLine("    Employee ");
                sql.AppendLine(" WHERE");
                sql.AppendLine("      UserID       = @UserID");
                sql.AppendLine("  AND UserPW       = @UserPW");


                result = selectSingle<int>(sql.ToString(), param);

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<UserInfo> selectUserInfoList(UserInfo param)
        {
            List<UserInfo> result = null;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("        UserID ");
                sql.AppendLine("        ,UserPW ");
                sql.AppendLine("        ,UserName ");
                sql.AppendLine("        ,UserLevel ");
                sql.AppendLine("   FROM");
                sql.AppendLine("      Employee ");
                sql.AppendLine(" WHERE");
                sql.AppendLine("      UserLevel    < @UserLevel");


                result = selectList<UserInfo>(sql.ToString(), param);

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public int chkSameId(UserInfo param)
        {
            int result = 0;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("    COUNT(*) ");
                sql.AppendLine("   FROM");
                sql.AppendLine("    Employee ");
                sql.AppendLine(" WHERE");
                sql.AppendLine("      UserID       = @UserID");


                result = selectSingle<int>(sql.ToString(), param);

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public UserInfo selectUserInfo(UserInfo param)
        {
            UserInfo result = new UserInfo();
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("        UserID ");
                sql.AppendLine("        ,UserPW ");
                sql.AppendLine("        ,UserName ");
                sql.AppendLine("        ,UserLevel ");
                sql.AppendLine("   FROM");
                sql.AppendLine("    Employee ");
                sql.AppendLine(" WHERE");
                sql.AppendLine("      UserID       = @UserID");
                sql.AppendLine("  AND UserPW       = @UserPW");


                result = selectSingle<UserInfo>(sql.ToString(), param);

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updatePassword(UserInfo param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" UPDATE ");
                sql.AppendLine("     Employee ");
                sql.AppendLine("    SET ");
                sql.AppendLine("      UserPW = @newUserPW ");
                sql.AppendLine("  WHERE ");
                sql.AppendLine("      UserID       = @UserID");

                result = update(sql.ToString(), param) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool createUser(UserInfo param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" INSERT INTO ");
                sql.AppendLine("     Employee ");
                sql.AppendLine("    ( ");
                sql.AppendLine("      UserID ");
                sql.AppendLine("      ,UserPW ");
                sql.AppendLine("      ,UserName ");
                sql.AppendLine("      ,UserLevel ");
                sql.AppendLine("    ) ");
                sql.AppendLine("     VALUES ");
                sql.AppendLine("    ( ");
                sql.AppendLine("      @UserID ");
                sql.AppendLine("      ,@UserPW ");
                sql.AppendLine("      ,@UserName ");
                sql.AppendLine("      ,@UserLevel ");
                sql.AppendLine("    ) ");

                result = insert(sql.ToString(), param) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool deleteUser(UserInfo param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" DELETE ");
                sql.AppendLine("   FROM ");
                sql.AppendLine("     Employee ");
                sql.AppendLine("  WHERE ");
                sql.AppendLine("      UserID       = @UserID");

                result = delete(sql.ToString(), param) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }
    }
}
