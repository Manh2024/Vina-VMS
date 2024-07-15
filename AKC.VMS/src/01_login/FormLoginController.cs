using AKC.VMS.CommonData;
using AKC.VMS.src.common;
using AKC.VMS.src.service;
using AKC.VMS.src.service.impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.controller
{
    public class FormLoginController
    {
        private FormLoginService formLoginService = new ComServiceAop<FormLoginService>(typeof(FormLoginService), new FormLoginServiceImpl()).Create();

        public bool chkAndCreateAdminUser(UserInfo param)
        {
            bool result = false;
            try
            {
                result = formLoginService.chkAndCreateAdminUser(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }

        public UserInfo chkAndSelectUserInfo(UserInfo param)
        {
            UserInfo result = new UserInfo();
            try
            {
                result = formLoginService.chkAndSelectUserInfo(param);
                if(result == null)
                {
                    result = new UserInfo();
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return result;
        }

        public List<UserInfo> selectUserInfoList(UserInfo param)
        {
            List<UserInfo> result = new List<UserInfo>();
            try
            {
                result = formLoginService.selectUserInfoList(param);

                if (result == null)
                {
                    result = new List<UserInfo>();
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return result;
        }

        public bool updatePassword(UserInfo param)
        {
            bool result = false;
            try
            {
                result = formLoginService.updatePassword(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }

        public bool createUser(UserInfo param)
        {
            bool result = false;
            try
            {
                result = formLoginService.createUser(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }

        public bool deleteUser(UserInfo param)
        {
            bool result = false;
            try
            {
                result = formLoginService.deleteUser(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }
    }
}
