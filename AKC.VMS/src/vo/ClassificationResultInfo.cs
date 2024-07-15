using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.CommonData.Info
{
    public class ClassificationResultInfo
    {

        //Paging
        public int PageNo { get; set; }

        public int PageRow { get; set; }

        public int TotalRowCount { get; set; }

        //view Item

        public string LotNo { get; set; }

        public string JobId { get; set; }

        public string RecipeId { get; set; }

        public string Tool { get; set; }

        public string Layer { get; set; }

        public string TopLayer { get; set; }

        public string BottomLayer { get; set; }


        public bool chk { get; set; }


        public string PanelNo { get; set; }


        public string TopClassificationEnd { get; set; }


        public string BottomClassificationEnd { get; set; }

        public string TopInspectionEnd { get; set; }

        public string BottomInspectionEnd { get; set; }

        //Detail View Item
        public int UnitOKCount { get; set; }
        public int StripOKCount { get; set; }
        public int PanelOKCount { get; set; }

        public int OnePanelUnitCnt { get; set; }

        public int OnePanelStripCnt { get; set; }

        public int TotalLotPanelCnt { get; set; }

        public int TotalLotStripCnt { get; set; }

        public int TotalLotUnitCnt { get; set; }

        public int EndPanelCnt { get; set; }

        public int IngPanelCnt { get; set; }

        public int ScrUnitCnt { get; set; }
        public int ScrStripCnt { get; set; }
        public int ScrPanelCnt { get; set; }

        public string YeildUnit { get; set; }
        public string YeildStrip { get; set; }

        //not view item

        public string HDate { get; set; }

        public string HTime { get; set; }

        public string TopLayerHDate { get; set; }

        public string TopLayerHTime { get; set; }

        public string BottomLayerHDate { get; set; }

        public string BottomLayerHTime { get; set; }

        public string UnitXNumString { get; set; }
        public string UnitYNumString { get; set; }

        public string PanelDyingYn { get; set; }

        public List<ClassificationStatus> ClassificationStatusesList { get; set; }

        public List<string> topItsDataList { get; set; }

        public List<string> BottomItsDataList { get; set; }

        public List<KccReportInfo> KccReportDataList { get; set; }

    }
}
