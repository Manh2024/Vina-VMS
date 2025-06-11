using AKC.VMS.Common.DataBase;
using AKC.VMS.Common.Tool;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.Common
{
    public static class CommonData
    {
        public static UserInfo CurUser { get; } = new UserInfo();
        public static ProgramSetting ProgSetting { get; set; } = new ProgramSetting();
        public static ColumnsTableName ColsNameTable { get; } = new ColumnsTableName();
        public static bool IsTopLayer { get; set; } = true;
        public static List<DefectCode> DefectCodes { get; } = new List<DefectCode>();
        public static Dictionary<string, string> dicDefectClassCode { get; set; } = new Dictionary<string, string>();

        public static bool FlipY { get; } = true;//true if origin point is top-left, false if origin point is bottom-left
        public static bool LoadProgSetting()
        {
            using (var tb = DbMethod.LoadTableSetting())
            {
                if (tb == null || tb.Rows.Count == 0) return false;

                var row = tb.Rows[0];
                var paramsName = ColsNameTable.TbSettingParam;
                ProgSetting.UseAI = (bool)(row[paramsName.UseAI] ?? false);
                ProgSetting.DelayTime = row[paramsName.delayTime].ToInt();
                ProgSetting.PathDrillData = row[paramsName.pathDrillData].NullString();
                ProgSetting.PathImage = row[paramsName.pathImage].NullString();
                ProgSetting.PathTraining = row[paramsName.pathTraining].NullString();
                ProgSetting.PathModelFile = row[paramsName.pathModelFile].NullString();
                ProgSetting.PathImageDownload = row[paramsName.pathImageDownload].NullString();
                ProgSetting.PathExcelDownload = row[paramsName.pathExcelDownload].NullString();
                ProgSetting.PathItsDownload = row[paramsName.pathItsDownload].NullString();
                ProgSetting.NormalColor = row[paramsName.nomalColor].ToColorFromName();
                ProgSetting.DefectColor = row[paramsName.defectColor].ToColorFromName();
                ProgSetting.NotDefectColor = row[paramsName.notDefectColor].ToColorFromName();
                ProgSetting.ManualKillColor = row[paramsName.manualKillColor].ToColorFromName();
                ProgSetting.SelectColor = row[paramsName.selectColor].ToColorFromName();
                ProgSetting.DefectUnitPass = row[paramsName.defectUnitPass].NullString() == "1";
                ProgSetting.PathSkipData = row[paramsName.pathSkipData].NullString();
                ProgSetting.SkipDataColor = row[paramsName.SkipDataColor].ToColorFromName();
                ProgSetting.OtherSideColor = row[paramsName.OtherSideColor].ToColorFromName();
                ProgSetting.Unit1Defect1 = row[paramsName.Unit1Defect1].NullString() == "1";
                ProgSetting.SkipDataType = row[paramsName.SkipDataType].ToEnum<SkipDataType>() ?? SkipDataType.KCC_P2;
                ProgSetting.Language = row[paramsName.Language].ToEnum<Language>() ?? Language.English;
                if (ProgSetting.Language == Language.None) ProgSetting.Language = Language.English;//default lang
                ProgSetting.UseAIForSR = (bool)(row[paramsName.UseAIForSR] ?? false);
                ProgSetting.UseAIForClassification = (bool)(row[paramsName.UseAIForClassification] ?? false);
                ProgSetting.Version = row[paramsName.Version].ToEnum<VmsVersion>() ?? VmsVersion.VMS;
            }
            string section = "Config";
            string strZoomValue = "ZoomHoleValue";
            IniFile iniFile = new IniFile(@"Config\Config.ini");
            int zoomValue = iniFile.GetValue(strZoomValue, section).ToInt();
            if (zoomValue > 0)
            {
                ProgSetting.ZoomHoleValue = zoomValue;
            }
            else
            {
                ProgSetting.ZoomHoleValue = 50; //default value
                iniFile.Write(strZoomValue, ProgSetting.ZoomHoleValue.ToString(), section);
            }
            return true;
        }
        public static void SaveZoomValueToFile(int zoomValue)
        {
            string section = "Config";
            string strZoomValue = "ZoomHoleValue";
            IniFile iniFile = new IniFile(@"Config\Config.ini");
            iniFile.Write(strZoomValue, zoomValue.ToString(), section);
        }
        public static bool LoadLanguage()
        {
            return TranslateHelper.GetLangData();
        }
        public static bool LoadDefectCode()
        {
            DefectCodes.Clear();
            using (var tb = DbMethod.LoadTableDefectCode())
            {
                if (tb != null)
                {
                    foreach (DataRow row in tb.Rows)
                    {
                        DefectCodes.Add(
                            new DefectCode
                            {
                                Code = row[0].NullString(),
                                ClassificationID = row[1].NullString(),
                                DefectName = row[2].NullString(),
                                DefectType = (DefectType)row[3].ToInt(),
                                HotKey = row[4].NullString(),
                                DefectUse = bool.Parse(row[5].NullString())
                            });

                    }
                    return true;
                }
            }
            return false;
        }

        public static bool LoadMappingDefectClassCode()
        {
            using (var tb = DbMethod.LoadTableMappingDefectClassCode())
            {
                dicDefectClassCode.Clear();
                if (tb == null) return false;
                foreach (DataRow row in tb.Rows)
                {
                    dicDefectClassCode[row[0].NullString()] = row[1].NullString();
                }
            }
            return true;
        }

        public static bool LoadCommonData(out string error)
        {
            error = string.Empty;
            //load progsetting
            if (!LoadProgSetting()) { error = "Load program setting fail!"; return false; }
            //load language
            if (!LoadLanguage()) { error = "Load language fail!"; return false; }
            //load defect code
            if (!LoadDefectCode()) { error = "Load defect code fail!"; return false; }
            //load mapping defect class code (AI Model)
            if (!LoadMappingDefectClassCode()) { error = "Load mapping defect class-code fail!"; return false; }
            return true;
        }
    }

}
