using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.CommonData.Info
{
    public class WorkInfoMst : UserInfo
    {
        public string Date { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string LotNo { get; set; }

        public string Tool { get; set; }

        public string Layer { get; set; }

        public string JobId { get; set; }

        public string RecipeId { get; set; }

        public string TopLayer { get; set; }

        public string BottomLayer { get; set; }

        public bool OkOnly { get; set; }

        public bool Distinct { get; set; }

        public int SortItem { get; set; }

        private int _UnitOKCount = -1;

        public int UnitOKCount { get { return _UnitOKCount;  } set { _UnitOKCount = value;  } }

        private int _StripOKCount = -1;
        public int StripOKCount { get { return _StripOKCount; } set { _StripOKCount = value; } }

        private int _PanelOKCount = -1;
        public int PanelOKCount { get { return _PanelOKCount; } set { _PanelOKCount = value; } }
    }
}
