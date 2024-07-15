using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using AKC.VMS.CommonData;
using AKC.VMS.src.mapper;

namespace AKC.VMS.src.service.impl
{
    internal class FormLoginServiceImpl : FormLoginService
    {
        FormLoginMapper mapper = new FormLoginMapper(ComGlobal.connectionString);

        public bool chkAndCreateAdminUser(UserInfo param)
        {
            bool result = false;
            try
            {
                int chkUserCount = mapper.chkSameId(param);

                if (chkUserCount < 1)
                {
                    result = mapper.createUser(param);
                }
                result = true;
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public UserInfo chkAndSelectUserInfo(UserInfo param)
        {
            UserInfo result = new UserInfo();
            try
            {
                int chkUserCount = mapper.chkUserInfo(param);

                if(chkUserCount > 1)
                {
                    throw new Exception("해당 ID,PASSWORD를 가진 계정이 2개 이상 존재합니다.\n업체에 문의해주세요");
                }

                if (chkUserCount < 1)
                {
                    throw new Exception("해당 ID,PASSWORD에 일치하는 정보가 없습니다.");
                }

                result = mapper.selectUserInfo(param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<UserInfo> selectUserInfoList(UserInfo param)
        {
            List<UserInfo> result = new List<UserInfo>();
            try
            {
                result = mapper.selectUserInfoList(param);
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
            try
            {
                int chkSameId = mapper.chkSameId(param);

                if (chkSameId > 1)
                {
                    throw new Exception("해당 ID의 계정이 2개 이상 존재합니다.\n업체에 문의해주세요");
                }

                int chkUserCount = mapper.chkUserInfo(param);

                if (chkUserCount < 1)
                {
                    throw new Exception("해당 ID,PASSWORD에 일치하는 정보가 없습니다.");
                }

                result = mapper.updatePassword(param);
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
            try
            {
                int chkSameId = mapper.chkSameId(param);

                if (chkSameId > 0)
                {
                    throw new Exception("해당 ID의 계정이 이미 존재합니다.");
                }

                result = mapper.createUser(param);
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
            try
            {
                result = mapper.deleteUser(param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }
    }
}
