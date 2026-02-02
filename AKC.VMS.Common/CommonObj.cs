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
        public Image ProfileImage { get; set; }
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
        public SkipDataType SkipDataType { get; set; }
        public Color NormalColor { get; set; }
        public Color ManualKillColor { get; set; }
        public Color SelectColor { get; set; }
        public Color SkipDataColor { get; set; }
        public Color OtherSideColor { get; set; }
        public Language Language { get; set; }
        public bool UseAIForSR { get; set; }
        public bool UseAIForClassification { get; set; }
        public VmsVersion Version { get; set; }
        public int ZoomHoleValue { get; set; }
        public bool LotIDModify { get; set; }//nếu thêm 2 ký tự cuối của recipe vào lotid -> true else false
        public string PathLogDefectChange { get; set; } = @"C:\LogDefectChange";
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
            UseAIForSR = src.UseAIForSR;
            UseAIForClassification = src.UseAIForClassification;
            Version = src.Version;
            ZoomHoleValue = src.ZoomHoleValue;
            LotIDModify = src.LotIDModify;
            PathLogDefectChange = src.PathLogDefectChange;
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
    public class HoleInspection
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public int Line { get; set; }
        public int Row { get; set; }
        public string DX { get; set; }
        public string DY { get; set; }
        public string SX { get; set; }
        public string SY { get; set; }
        public string RX { get; set; }
        public string RY { get; set; }
        public string DevX { get; set; }
        public string DevY { get; set; }
        public string TopSize { get; set; }
        public string Ratio { get; set; }
        public string BottomSize { get; set; }
        public string Area { get; set; }
        public string TopSizeR { get; set; }
        public string RatioR { get; set; }
        public string BottomSizeR { get; set; }
        public string AreaR { get; set; }
        public string Result { get; set; }
        public int StripX { get; set; }
        public int StripY { get; set; }
        public int UnitX { get; set; }
        public int UnitY { get; set; }
        public string HoleSize { get; set; }
        public string JobID { get; set; }
        public string Roundness { get; set; }
        public string ShiftR { get; set; }
        public string FixedHole { get; set; }
        public string ClassificationName { get; set; }
        public HoleInspection() { }
        public HoleInspection(string[] splLine)
        {
            ID = splLine[0].ToInt();
            Code = splLine[1];
            Line = splLine[2].ToInt();
            Row = splLine[3].ToInt();
            DX = splLine[4];
            DY = splLine[5];
            SX = splLine[6];
            SY = splLine[7];
            RX = splLine[8];
            RY = splLine[9];
            DevX = splLine[10];
            DevY = splLine[11];
            TopSize = splLine[12];
            Ratio = splLine[13];
            BottomSize = splLine[14];
            Area = splLine[15];
            TopSizeR = splLine[16];
            RatioR = splLine[17];
            BottomSizeR = splLine[18];
            AreaR = splLine[19];
            Result = splLine[20];
            StripX = splLine[21].ToInt();
            StripY = splLine[22].ToInt();
            UnitX = splLine[23].ToInt();
            UnitY = splLine[24].ToInt();
            HoleSize = splLine[25];
            JobID = splLine[26];
            Roundness = splLine[27];
            ShiftR = splLine[28];

            if (splLine.Count() > 29)
            {
                FixedHole = splLine[29];
            }
            if (splLine.Count() > 30)
            {
                ClassificationName = splLine[30];
            }
        }
    }
    public class LotData
    {
        public List<string> Line = new List<string>();
        public List<string> Row = new List<string>();

        public List<string> Result = new List<string>();
        public List<string> ResultType = new List<string>();

        public List<float> DX = new List<float>();
        public List<float> DY = new List<float>();

        public List<double> RX = new List<double>();
        public List<double> RY = new List<double>();

        public List<double> SX = new List<double>();
        public List<double> SY = new List<double>();

        public string StripKey = "";
        public string UnitKey = "";

        public string Model = "";
        public string FileName = "";
        public List<string> ID = new List<string>();
        public bool IsNGPnl = false;

        public List<string> UnitNum = new List<string>();

        public string CouponID = "";
        public String LotNo = "";
        public String PnlNo = "";

        public double TopNG = 0.0;
        public double WaistNG = 0.0;
        public double BottomNG = 0.0;

        public List<double> TopRoundness = new List<double>();
        public List<double> WaistRoundness = new List<double>();
        public List<double> BottomRoundness = new List<double>();

        public List<double> TopRoundness2 = new List<double>();
        public List<double> WaistRoundness2 = new List<double>();
        public List<double> BottomRoundness2 = new List<double>();


        public List<double> PositionAccuracyX = new List<double>();
        public List<double> PositionAccuracyY = new List<double>();

        public List<double> TopDiameters = new List<double>();
        public List<double> WaistDiameters = new List<double>();
        public List<double> BottomDiameters = new List<double>();

        public List<double> WaistDevX = new List<double>();
        public List<double> WaistDevY = new List<double>();

        public List<double> TopDevX = new List<double>();
        public List<double> TopDevY = new List<double>();

        public List<KeyValuePair<double, double>> TopNormal = new List<KeyValuePair<double, double>>();
        public List<KeyValuePair<double, double>> WaistNormal = new List<KeyValuePair<double, double>>();
        public List<KeyValuePair<double, double>> BottomNormal = new List<KeyValuePair<double, double>>();

        public double TopStdev = 0;
        public double WaistStdev = 0;
        public double BottomStdev = 0;

        public List<string> TopClassification = new List<string>();
        public List<string> WaistClassification = new List<string>();
        public List<string> BottomClassification = new List<string>();

        public double MakeNormal(double x, double mean, double stdDev)
        {
            //double exponent = Math.Exp(-0.5 * Math.Pow((x - mean) / stdDev, 2));
            //return  (1 / (stdDev * Math.Sqrt(2 * Math.PI))) * exponent;

            double exponent = Math.Exp(-0.5 * Math.Pow((x - mean) / stdDev, 2));
            double coefficient = 1 / (stdDev * Math.Sqrt(2 * Math.PI));
            return coefficient * exponent;
        }
    }

    public class ReportData
    {
        public double t_roundness = 0;
        public double w_roundness = 0;
        public double b_roundness = 0;
        public double t_max = 0;
        public double w_max = 0;
        public double b_max = 0;
        public double t_min = 999;
        public double w_min = 999;
        public double b_min = 999;
        public double t_ave = 0;
        public double w_ave = 0;
        public double b_ave = 0;
        public double temp_t_stdDev = 0;
        public double temp_w_stdDev = 0;
        public double temp_b_stdDev = 0;
        public double t_stdev = 0;
        public double w_stdev = 0;
        public double b_stdev = 0;
        public double t_cp = 0;
        public double w_cp = 0;
        public double b_cp = 0;
        public double t_cpk = 0;
        public double w_cpk = 0;
        public double b_cpk = 0;
        public double out_dev = 0;
        public double in_dev = 0;

        public int cnt_total = 0;
        public int cnt_zero = 0;
        public int cnt_ng = 0;
        public int topstandard = 0;
        public int waiststandard = 0;
        public int bottomstandard = 0;
        public int total_cnt = 0;

        public string measure_time = "";
        public string input_ip = "";
        public string model = "";
        public string lotnum = "";
        public string okng = "";
        public string result = "";

        public int TopMaxNG = 0;
        public int TopMinNG = 0;
        public int WaistMaxNG = 0;
        public int WaistMinNG = 0;
        public int BottomMaxNG = 0;
        public int BottomMinNG = 0;
        public Dictionary<(int, int), int> Tfrequency = new Dictionary<(int, int), int>();
        public Dictionary<(int, int), int> Wfrequency = new Dictionary<(int, int), int>();
    }

    public class ColumnsTableName
    {
        public ColumnsNameSettingProg TbSettingParam { get; } = new ColumnsNameSettingProg();
        public ColumnsNameWorkSearch TbWorkSearch { get; } = new ColumnsNameWorkSearch();
        public ColumnsNameWorkInfo TbWorkInfo { get; } = new ColumnsNameWorkInfo();
        public ColumnsNameHoleHistory TbHoleNG { get; } = new ColumnsNameHoleHistory();
        public ColumnsNameManualKill TbManualKill { get; } = new ColumnsNameManualKill();
        public ColumnsNameLogDefectChange TbLogDefectChange { get; } = new ColumnsNameLogDefectChange();
        public ColumnsNameTbHoleCSV TbHoleCSV { get; } = new ColumnsNameTbHoleCSV();
        public ColumnNameClassificatedWorkInfo TbClassificatedWorkInfo { get; set; } = new ColumnNameClassificatedWorkInfo();
        public KccReportInfo tbKCCReport { get; set; } = new KccReportInfo();
        public ITSReportInfor tbItsInfor { get; set; } = new ITSReportInfor();
        public ClassStatusInfor tbClassStatusInfo { get; set; } = new ClassStatusInfor();
        public TopITSInfor tbTopITSinfor { get; set; } = new TopITSInfor();
        public BotITSInfor tbBotITSinfor { get; set; } = new BotITSInfor();
        public class ColumnsNameTbHoleCSV
        {
            public string ID { get; } = "ID";
            public string Code { get; } = "Code";
            public string StripX { get; } = "StripX";
            public string StripY { get; } = "StripY";
            public string UnitX { get; } = "UnitX";
            public string UnitY { get; } = "UnitY";
            public string X { get; } = "X";
            public string Y { get; } = "Y";
            public string Size { get; } = "Size";
            //test
        }
        public class ColumnsNameWorkSearch
        {
            public string Date { get; } = "Date";
            public string Time { get; } = "Time";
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
            //public string Tool { get; } = "Tool";
            //public string LotID { get; } = "Lot ID";
            //public string JobID { get; } = "Job ID";
            //public string Layer { get; } = "Layer";
            public string PanelNo { get; } = "Panel No.";
            public string InspectionCnt { get; } = "Inspection Count";
            public string InspectionResult { get; } = "Inspection Result";
            //public string ClassificationCnt { get; } = "Classification Count";
        }
        public class ColumnsNameSettingProg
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
            public string UseAIForSR { get; } = "UseAIForSR";
            public string UseAIForClassification { get; } = "UseAIForClassification";
            public string Version { get; } = "Version";
            public string pathLogDefectChange { get; } = "pathLogDefectChange";
        }
        public class ColumnsNameHoleHistory
        {
            public string HDate { get; } = "HDate";
            public string HTime { get; } = "HTime";
            public string Tool { get; } = "Tool";
            public string Layer { get; } = "Layer";
            public string PanelNo { get; } = "PanelNo";
            public string LotNo { get; } = "LotNo";
            public string Line { get; } = "Line";
            public string HRows { get; } = "HRows";

            public string PosX { get; } = "PosX";
            public string PosY { get; } = "PosY";
            public string PosRX { get; } = "PosRX";
            public string PosRY { get; } = "PosRY";

            public string ImagePath { get; } = "ImagePath";

            public string BottomSize { get; } = "ISize";
            public string TopSize { get; } = "OSize";
            public string WaistSize { get; } = "WSize";
            public string AreaHole { get; } = "Area";
            public string RatioCircle { get; } = "Ratio";

            public string BottomSizeResult { get; } = "ISizeR";
            public string TopSizeResult { get; } = "OSizeR";
            public string AreaResult { get; } = "AreaR";
            public string RatioResult { get; } = "RatioR";
            public string ShiftResult { get; } = "ShiftR";

            public string Classification { get; } = "Classification";
            public string DefectCode { get; } = "DefectCode";

            public string HoleID { get; } = "HoleID";
            public string StripArray_X { get; } = "StripArray_X";
            public string StripArray_Y { get; } = "StripArray_Y";
            public string UnitArray_X { get; } = "UnitArray_X";
            public string UnitArray_Y { get; } = "UnitArray_Y";

            public string JobId { get; } = "JobId";
            public string HoleRoundness { get; } = "HoleRoundness";

            //chỉ số thực theo file drill
            public string UnitArray_X_ID { get; } = "UnitArray_X_ID";
            public string UnitArray_Y_ID { get; } = "UnitArray_Y_ID";
            public string WaistSizeResult { get; } = "WSizeR";
            public string Selected { get; } = "Selected";

            public string DefectCode1 { get; } = "DefectCode1";
            public string DefectProb1 { get; } = "DefectProb1";
            public string DefectCode2 { get; } = "DefectCode2";
            public string DefectProb2 { get; } = "DefectProb2";
            public string DefectCode3 { get; } = "DefectCode3";
            public string DefectProb3 { get; } = "DefectProb3";

        }

        public class ColumnsNameManualKill
        {
            public string LotNo { get; } = "LotNo";
            public string PanelNo { get; } = "PanelNo";
            public string Tool { get; } = "Tool";
            public string JobId { get; } = "JobId";
            public string StripArray_X { get; } = "StripArray_X";
            public string StripArray_Y { get; } = "StripArray_Y";
            public string UnitArray_X { get; } = "UnitArray_X";
            public string UnitArray_Y { get; } = "UnitArray_Y";
        }
        public class ColumnsNameLogDefectChange
        {
            public string DateTime { get; } = "DateTime";
            public string LotNo { get; } = "LotNo";
            public string PanelNo { get; } = "PanelNo";
            public string Tool { get; } = "Tool";
            public string Layer { get; } = "Layer";
            public string HoleID { get; } = "HoleID";
            public string Change { get; } = "Change";
            public string UserName { get; } = "UserName";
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
            public string Layer { get; } = "Layer";
            public string Side { get; } = "Side";
            public string stripXmax { get; } = "Max_X_strip";
            public string stripYmax { get; } = "Max_Y_strip";
            public string unitXmax { get; } = "Max_X_unit";
            public string unitYmax { get; } = "Max_Y_unit";
        }
        public class KccReportInfo
        {
            public string no { get; } = "No";
            public string ClassName { get; } = "Defect Name";
            public string ClassID { get; } = "Error Code";

            public string topUnit { get; } = "Top Unit Defect";
            public string topStrip { get; } = "Top Strip Defect";
            public string topPanel { get; } = "Top Panel Defect";

            public string bottomdefectUnit { get; } = "BTM Unit Defect";
            public string bottomdefectStrip { get; } = "BTM Strip Defect";
            public string bottomdefectPanel { get; } = "BTM Panel Defect";
            public string Total { get; } = "Total";
        }
        public class ITSReportInfor
        {
            public bool IsChecked { get; set; } = false;
            public string PanelNO { get; } = "Panel No";
            public string topInspecEnd { get; } = "Top Inspection End";
            public string topClassEnd { get; } = "Top Classification End";

            public string BtmInspecEnd { get; } = "BTM Inspection End";
            public string BtmClassEnd { get; } = "BTM Classification End";
            public string totalUnit { get; } = "Total Unit";

            public string defectUnit { get; } = "Defect Unit";
            public string yeildUnit { get; } = "Yeild Unit";
            public string totalStrip { get; } = "Total Strip";

            public string defectStrip { get; } = "Defect Strip";
            public string yeildStrip { get; } = "Yeild Strip";
            public string DefectPanel { get; } = "Defect Panel";
        }
        public class TopITSInfor
        {
            public string Content { get; } = "TOP ITS GATHERING DATA";
        }
        public class BotITSInfor
        {
            public string Content { get; } = "BOTTOM ITS GATHERING DATA";
        }
        public class ClassStatusInfor
        {
            public string NO { get; } = "No";
            public string Defectname { get; } = "Defect Name";
            public string ErrorCode { get; } = "Error Code";

            public string TotalCount { get; } = "Total Count";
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
        public bool IsRemoveMinusPanelNo { get; set; } = false;
        public SubLayer SubLayer { get; set; } = SubLayer.T;
        public string ImagePath { get; set; } = "";
        public string CSVPath { get; set; } = "";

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
                PanelNo = PanelNo,
                SubLayer = SubLayer,
                ImagePath = ImagePath,
                CSVPath = CSVPath
            };
        }
        public struct Shape
        {
            public string ID { get; set; }
            //public 
        }
    }

    public class TableColumnsDatabaseConfig
    {
        public string TableName { get; set; }
        public string[] Columns { get; set; }
        public string PrimaryKey { get; set; }
    }
}