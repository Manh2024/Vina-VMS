using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.Common
{
    public class UserInfo
    {
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string UserPW { get; set; }
        public UserLevel UserLevel { get; set; }
    }

    public class ProgramSetting
    {
        public bool UseAI { get; set; }
        public int DelayTime { get; set; }
        public string PathDrillData { get; set; }
        public string PathImage { get; set; }
        public string PathTraining { get; set; }
        public string PathModelFile { get; set; }
        public string PathImageDownload { get; set; }
        public string PathExcelDownload { get; set; }
        public string PathItsDownload { get; set; }
        public Color DefectColor { get; set; }
        public Color NotDefectColor { get; set; }
        public bool DefectUnitPass { get; set; }
        public bool Unit1Defect1 { get; set; }
        public string PathSkipData { get; set; }
        public string SkipDataType { get; set; }
        public Color NormalColor { get; set; }
        public Color ManualKillColor { get; set; }
        public Color SelectColor { get; set; }
        public Color SkipDataColor { get; set; }
        public Color OtherSideColor { get; set; }
        public Language Language { get; set; }
        public ProgramSetting()
        { }

        public ProgramSetting(ProgramSetting src)
        {
            UseAI = src.UseAI;
            DelayTime = src.DelayTime;
            PathDrillData = src.PathDrillData;
            PathImage = src.PathImage;
            PathTraining = src.PathTraining;
            PathModelFile = src.PathModelFile;
            PathImageDownload = src.PathImageDownload;
            PathExcelDownload = src.PathExcelDownload;
            PathItsDownload = src.PathItsDownload;
            DefectColor = src.DefectColor;
            NotDefectColor = src.NotDefectColor;
            DefectUnitPass = src.DefectUnitPass;
            Unit1Defect1 = src.Unit1Defect1;
            PathSkipData = src.PathSkipData;
            SkipDataType = src.SkipDataType;
            NormalColor = src.NormalColor;
            ManualKillColor = src.ManualKillColor;
            SelectColor = src.SelectColor;
            SkipDataColor = src.SkipDataColor;
            OtherSideColor = src.OtherSideColor;
            Language = src.Language;
        }
    }
    public class DefectCode
    {
        public string Code { get; set; }
        public string ClassificationID { get; set; }
        public string DefectName { get; set; }
        public DefectType? DefectType { get; set; }
        public string HotKey { get; set; }
        public bool DefectUse { get; set; }
    }
    public class ColumnsTableName
    {
        public ColumnsSettingProgParamName TbSettingParam { get; } = new ColumnsSettingProgParamName();
        public ColumnsNameWorkSearch TbWorkSearch { get; } = new ColumnsNameWorkSearch();
        public ColumnsNameWorkInfo TbWorkInfo { get; } = new ColumnsNameWorkInfo();
        public ColumnsNameHoleList TbHoleList { get; } = new ColumnsNameHoleList();
        public ColumnNameClassificatedWorkInfo TbClassificatedWorkInfo { get; set; }=new ColumnNameClassificatedWorkInfo();
        public class ColumnsNameWorkSearch
        {
            public string Date { get; } = "Date";
            public string Tool { get; } = "Tool (Model)";
            public string LotID { get; } = "Lot ID";
            public string JobID { get; } = "Job ID";
            public string RecipeID { get; } = "Recipe ID";
            public string TopLayer { get; } = "Top Layer";
            public string BottomLayer { get; } = "Bottom Layer";
            public string UnitOKCount { get; } = "Unit OK Count";
            public string StripOKCount { get; } = "Strip OK Count";
            public string PanelOKCount { get; } = "Panel OK Count";
        }
        public class ColumnsNameWorkInfo
        {
            public string Date { get; } = "Date";
            public string Time { get; } = "Time";
            public string Tool { get; } = "Tool";
            public string LotID { get; } = "Lot ID";
            public string JobID { get; } = "Job ID";
            public string Layer { get; } = "Layer";
            public string PanelNo { get; } = "Panel No.";
            public string InspectionCnt { get; } = "Inspection Count";
            public string InspectionResult { get; } = "Inspection Result";
            public string ClassificationCnt { get; } = "Classification Count";
        }
        public class ColumnsSettingProgParamName
        {
            public string UseAI { get; } = "UseAI";
            public string delayTime { get; } = "delayTime";
            public string pathDrillData { get; } = "pathDrillData";
            public string pathImage { get; } = "pathImage";
            public string pathTraining { get; } = "pathTraining";
            public string pathModelFile { get; } = "pathModelFile";
            public string pathImageDownload { get; } = "pathImageDownload";
            public string pathExcelDownload { get; } = "pathExcelDownload";
            public string pathItsDownload { get; } = "pathItsDownload";
            public string defectColor { get; } = "defectColor";
            public string notDefectColor { get; } = "notDefectColor";
            public string defectUnitPass { get; } = "defectUnitPass";
            public string Unit1Defect1 { get; } = "Unit1Defect1";
            public string pathSkipData { get; } = "pathSkipData";
            public string SkipDataType { get; } = "SkipDataType";
            public string nomalColor { get; } = "nomalColor";
            public string manualKillColor { get; } = "manualKillColor";
            public string selectColor { get; } = "selectColor";
            public string SkipDataColor { get; } = "SkipDataColor";
            public string OtherSideColor { get; } = "OtherSideColor";
            public string Language { get; } = "Language";
        }
        public class ColumnsNameHoleList
        {
            public string PosX { get; } = "PosX";
            public string PosY { get; } = "PosY";
            public string ImagePath { get; } = "ImagePath";
            public string DefectCode { get; } = "DefectCode";
            //public string DefectName { get; } = "DefectName";
            //public string DefectID { get; } = "DefectID";
            //public string DefectType { get; } = "DefectType";
            public string BottomSize { get; } = "BottomSize";
            public string TopSize { get; } = "TopSize";
            public string AreaHole { get; } = "AreaHole";
            public string RatioCircle { get; } = "RatioCircle";
            public string BottomSizeResult { get; } = "BottomSizeResult";
            public string TopSizeResult { get; } = "TopSizeResult";
            public string AreaResult { get; } = "AreaResult";
            public string RatioResult { get; } = "RatioResult";
            public string HoleID { get; } = "HoleID";
            //public string HDate { get; } = "HDate";
            //public string HTime { get; } = "HTime";
            public string StripArray_X { get; } = "StripArray_X";
            public string StripArray_Y { get; } = "StripArray_Y";
            public string UnitArray_X { get; } = "UnitArray_X";
            public string UnitArray_Y { get; } = "UnitArray_Y";
            public string Selected { get; } = "Selected";
        }
        public class ColumnNameClassificatedWorkInfo
        {
            public string Date { get; } = "Date";
            public string Time { get; } = "Time";
            public string Tool { get; } = "Tool";
            public string PanelNo { get; } = "Panel No";
            public string LotID { get; } = "Lot ID";
            public string JobID { get; } = "Job ID";
            public string RecipeID { get; } = "Recipe ID";
            public string TopLayer { get; } = "Top Layer";
            public string BottomLayer { get; } = "Bottom Layer";
            public string Total_Unit { get; } = "Total Unit";
            public string Total_Strip { get; } = "Total Strip";          
            public string InspectionCnt { get; } = "Inspection Count";
            public string InspectionResult { get; } = "Inspection Result";
            public string ClassificationCnt { get; } = "Classification Count";
        }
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
        public class ClassificationStatus : ColumnNameClassificatedWorkInfo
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
        public class ColumnNameClassificationToITS : ColumnNameClassificatedWorkInfo
        {
            public KccReportInfo kccReportInfoList;
            public ClassificationStatus ClassificationList;
            public List<string> TopITS { get; set; }
            public List<string> BottomITS { get;set; }
        }
    }
    public class ParamsValue
    {
        public ParamsValue() { }
        public ParamsValue(string lotID, string tool, string recipeID, string jobID, string topLayer, string bottomLayer, string startDate, string endDate)
        {
            LotID = lotID;
            Tool = tool;
            JobID = jobID;
            RecipeID = recipeID;
            TopLayer = topLayer;
            BottomLayer = bottomLayer;
            StartDate = startDate;
            EndDate = endDate;
        }

        public string LotID { get; set; } = "";
        public string Tool { get; set; } = "";
        public string JobID { get; set; } = "";
        public string RecipeID { get; set; } = "";
        public string TopLayer { get; set; } = "";
        public string BottomLayer { get; set; } = "";
        public string StartDate { get; set; } = "";
        public string EndDate { get; set; } = "";
        public bool OkOnly { get; set; } = false;
        public bool Distinct { get; set; } = false;
        public string Date { get; set; } = "";
        public string Time { get; set; } = "";
        public string PanelNo { get; set; } = "";

        public ParamsValue Copy()
        {
            return new ParamsValue
            {
                LotID = LotID,
                Tool = Tool,
                JobID = JobID,
                RecipeID = RecipeID,
                TopLayer = TopLayer,
                BottomLayer = BottomLayer,
                StartDate = StartDate,
                EndDate = EndDate,
                OkOnly = OkOnly,
                Distinct = Distinct,
                Date = Date,
                Time = Time,
                PanelNo = PanelNo
            };
        }
        public struct Shape
        {
            public string ID { get; set; }
            //public 
        }
    }

}