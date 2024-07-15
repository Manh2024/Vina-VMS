using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.CommonData.Info
{
    public class ComMenuInfo
    {
        public string MenuId { get; set; }

        public string MenuNmKor { get; set; }

        public string MenuNmEng { get; set; }

        public int MenuAut { get; set; }
        public int MenuLevel { get; set; }

        public int SortNo { get; set; }

        public string EventMethodNm { get; set; }

        public string ParentMenuId { get; set; }

        public string UseYn { get; set; }

        public string RegDate { get; set; }

        public string RegUserID { get; set; }

        public string RegUserName { get; set; }

        public string UdtDate { get; set; }

        public string UdtUserID { get; set; }

        public string UdtUserName { get; set; }
    }
}
