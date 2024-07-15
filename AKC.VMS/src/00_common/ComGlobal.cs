namespace AKC.VMS.CommonData
{
    using AKC.VMS.CommonData.Info;
    using System.Collections.Generic;
    public class ComGlobal
    {
        #region 현재 정보

        //현재 VMS SW 버전
        public static string currentEquipNo = "PAVIS_03";

        //DB 커넥션 String
        public static string connectionString = "";
        #endregion

        public static UserInfo loggedInUser = null;                                                                               //현재 로그인한 User 정보

        //SETTING 탭 파라미터
        public static VmsSettingInfo vmsSettingInfo = new VmsSettingInfo();


        public enum DefectType
        {
            OK,
            SkipData,
            Defect,
            ManualKill,
            Mirror
        }
    }
} 