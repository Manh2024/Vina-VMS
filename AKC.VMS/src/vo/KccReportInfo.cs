using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.CommonData.Info
{
    public class KccReportInfo
    {
        public int no { get; set; }
        public string ClassNo { get; set; }
        public string ClassID { get; set; }
        public string ClassName { get; set; }

        public int topPcb { get; set; }
        public int topStrip { get; set; }
        public int topPanel { get; set; }

        public int bottomPcb { get; set; }
        public int bottomStrip { get; set; }
        public int bottomPanel { get; set; }

        public int Total { get; set; }
    }
}
