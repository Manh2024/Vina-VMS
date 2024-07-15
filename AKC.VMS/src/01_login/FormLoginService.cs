using AKC.VMS.CommonData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.service
{
    interface FormLoginService
    {
        bool chkAndCreateAdminUser(UserInfo param);

        UserInfo chkAndSelectUserInfo(UserInfo param);

        List<UserInfo> selectUserInfoList(UserInfo param);

        bool updatePassword(UserInfo param);

        bool createUser(UserInfo param);

        bool deleteUser(UserInfo param);
    }
}
