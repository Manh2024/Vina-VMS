using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.CommonData.Info
{
    public class ClassificationStatus : ClassificationResultInfo
    {
        public int no { get; set; }

        public string StripArray_X { get; set; }
        public string StripArray_Y { get; set; }
        public string UnitArray_X { get; set; }
        public string UnitArray_Y { get; set; }
        public string PosX { get; set; }
        public string PosY { get; set; }

        public string ClassNo { get; set; }
        public string ClassID { get; set; }
        public string ClassName { get; set; }

        public string ClassType { get; set; }

        public int TotalCnt { get; set; }
    }
}
