namespace AKC.VMS.CommonData
{
    public class UserInfo
    {
        public string UserID { get; set; } = "";            //PK
        public string UserName { get; set; } = "";
        public string UserPW { get; set; } = "";

        public string newUserPW { get; set; } = "";
        public int UserLevel { get; set; } = 0;

    }
}
