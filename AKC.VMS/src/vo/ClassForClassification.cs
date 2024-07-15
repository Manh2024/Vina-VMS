using System.Xml.Linq;
using System.Collections.Generic;

namespace AKC.VMS.CommonData
{
    public class ClassForClassification
    {
        public string classNo { get; set; }
        public string className { get; set; }
        public string classID { get; set; }

        public string classType { get; set; }
        public string classKey{ get; set; }
        public string classUse { get; set; }

        public string saveFlag { get; set; }

        //public string classThreshold { get; set; } //현재 전체 Threshold로 관리 중
    }
}