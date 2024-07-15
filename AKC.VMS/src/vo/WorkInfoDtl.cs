using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.CommonData.Info
{
    public class WorkInfoDtl : WorkInfoMst
    {
        public string PanelNo { get; set; }
        public string HDate { get; set; }
        public string HTime { get; set; }

        public string InspectResult { get; set; }
        public string InspectCnt { get; set; }
        public string ClassificationCnt { get; set; }
    }
}
