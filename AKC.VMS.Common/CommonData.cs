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
                ProgSetting.PathLogDefectChange = row[paramsName.pathLogDefectChange].NullString() == ""? ProgSetting.PathLogDefectChange : row[paramsName.pathLogDefectChange].NullString();
            }
            string section = "Config";
            string strZoomValue = "ZoomHoleValue";
            string strLotIDModify = "LotIDModify";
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

            bool lotIDModify = false;
            if (!iniFile.ContainsKey(strLotIDModify, section))
            {
                iniFile.Write(strLotIDModify, lotIDModify.ToString(), section);
            }
            else
            {
                lotIDModify = iniFile.GetValue(strLotIDModify, section).ToUpper() == true.ToString().ToUpper();
            }
            ProgSetting.LotIDModify = lotIDModify;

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

        public static bool UpdateTableColumnDataBase(out List<string> TableConfigFailed)
        {
            TableConfigFailed = new List<string>();
            List<TableColumnsDatabaseConfig> ListTableColumnsDatabase = new List<TableColumnsDatabaseConfig>
            {
                #region Employee
                new TableColumnsDatabaseConfig {
                        TableName = "Employee",
                        Columns = new[]
                        {
                            "UserName$nvarchar(50)$NOT NULL",
                            "UserID$nvarchar(50)$NOT NULL",
                            "UserPW$nvarchar(50)$NOT NULL",
                            "UserLevel$int$NOT NULL",
                            "Picture$varchar(MAX)"
                        },
                        PrimaryKey = "UserID"
                },
                #endregion

                #region VMS_SET
                new TableColumnsDatabaseConfig {
                        TableName = "VMS_SET",
                        Columns = new[]
                        {
                            "UseAI$bit$NOT NULL",
                            "delayTime$int",
                            "pathDrillData$nvarchar(500)",
                            "pathImage$nvarchar(500)",
                            "pathTraining$nvarchar(500)",
                            "pathModelFile$nvarchar(500)",
                            "pathImageDownload$nvarchar(500)",
                            "pathExcelDownload$nvarchar(500)",
                            "pathItsDownload$nvarchar(500)",
                            "nomalColor$nvarchar(20)",
                            "defectColor$nvarchar(20)",
                            "notDefectColor$nvarchar(20)",
                            "manualKillColor$nvarchar(20)",
                            "selectColor$nvarchar(20)",
                            "defectUnitPass$int",
                            "pathSkipData$nvarchar(500)",
                            "SkipDataColor$nvarchar(20)",
                            "OtherSideColor$nvarchar(20)",
                            "Unit1Defect1$int",
                            "SkipDataType$nvarchar(20)",
                            "Language$nvarchar(20)",
                            "USEAIForSR$bit",
                            "UseAIForClassification$bit",
                            "Version$nvarchar(20)",
                            "pathLogDefectChange$nvarchar(500)",
                        },
                        PrimaryKey = ""
                },
                #endregion
            
                #region VmsTranslation
                new TableColumnsDatabaseConfig {
                        TableName = "VmsTranslation",
                        Columns = new[]
                        {
                            "Code$nvarchar(250)$NOT NULL",
                            "English$nvarchar(500)",
                            "Vietnamese$nvarchar(500)",
                            "Korean$nvarchar(500)",
                            "Chinese$nvarchar(500)"
                        },
                        PrimaryKey = "Code"
                },
                #endregion

                #region HOLE_IMAGE_HISTORY
                new TableColumnsDatabaseConfig {
                        TableName = "HOLE_IMAGE_HISTORY",
                        Columns = new[]
                        {
                            "HDate$nvarchar(8)$NOT NULL",
                            "HTime$nchar(6)$NOT NULL",
                            "Tool$nvarchar(50)$NOT NULL",
                            "Layer$nvarchar(50)$NOT NULL",
                            "PanelNo$nvarchar(50)$NOT NULL",
                            "LotNo$nvarchar(50)$NOT NULL",
                            "Line$nvarchar(50)$NOT NULL",
                            "HRows$nvarchar(50)$NOT NULL",
                            "PosX$nvarchar(50)$NOT NULL",
                            "PosY$nvarchar(50)$NOT NULL",
                            "PosRX$nvarchar(50)",
                            "PosRY$nvarchar(50)",
                            "ImagePath$nvarchar(MAX)",
                            "ISize$nvarchar(50)",
                            "OSize$nvarchar(50)",
                            "Area$nvarchar(50)",
                            "Ratio$nvarchar(50)",
                            "ISizeR$nvarchar(50)",
                            "OSizeR$nvarchar(50)",
                            "AreaR$nvarchar(50)",
                            "RatioR$nvarchar(50)",
                            "ShiftR$nvarchar(50)",
                            "Classification$nvarchar(50)",
                            "DefectCode$nvarchar(50)",
                            "HoleID$nvarchar(50)$NOT NULL",
                            "StripArray_X$nvarchar(50)",
                            "StripArray_Y$nvarchar(50)",
                            "UnitArray_X$nvarchar(50)",
                            "UnitArray_Y$nvarchar(50)",
                            "JobId$int",
                            "HoleRoundness$nvarchar(50)",
                            "UnitArray_X_ID$nvarchar(50)",
                            "UnitArray_Y_ID$nvarchar(50)",
                            "WSize$nvarchar(50)",
                            "DefectCode1$nvarchar(50)",
                            "DefectProb1$nvarchar(50)",
                            "DefectCode2$nvarchar(50)",
                            "DefectProb2$nvarchar(50)",
                            "DefectCode3$nvarchar(50)",
                            "DefectProb3$nvarchar(50)",

                        },
                        PrimaryKey = "HDate, HTime, HoleID"
                },
                #endregion

                #region tbVmsPanelManualKill
                new TableColumnsDatabaseConfig {
                        TableName = "tbVmsPanelManualKill",
                        Columns = new[]
                        {
                            "LotNo$nvarchar(50)$NOT NULL",
                            "PanelNo$nvarchar(20)$NOT NULL",
                            "Tool$nvarchar(50)$NOT NULL",
                            "JobId$int$NOT NULL",
                            "StripArray_X$nvarchar(10)$NOT NULL",
                            "StripArray_Y$nvarchar(10)$NOT NULL",
                            "UnitArray_X$nvarchar(10)$NOT NULL",
                            "UnitArray_Y$nvarchar(10)$NOT NULL",
                            "regDate$datetime",
                            "regUserID$nvarchar(20)",
                            "regUserName$nvarchar(20)",
                            "udtDate$datetime",
                            "udtUserID$nvarchar(20)",
                            "udtUserName$nvarchar(20)"
                        },
                        PrimaryKey = "LotNo, PanelNo, Tool, JobId, StripArray_X, StripArray_Y, UnitArray_X, UnitArray_Y"
                },
                #endregion

                #region McsRecipeInfo
                new TableColumnsDatabaseConfig {
                        TableName = "McsRecipeInfo",
                        Columns = new[]
                        {
                            "JobId$int$NOT NULL",
                            "RecipeId$nvarchar(50)",
                            "ToolNo$nvarchar(50)",
                            "TopLayer$nvarchar(50)",
                            "BottomLayer$nvarchar(50)",
                            "PanelSizeX$float",
                            "PanelSizeY$float",
                            "PanelThickness$float",
                            "HoleDepth$float",
                            "BottomHoleSizeToleranceMax$int",
                            "BottomHoleSizeToleranceMin$int",
                            "BottomHoleAreaToleranceMin$float",
                            "RegisteredDateTime$smalldatetime",
                            "ModifiedDateTime$smalldatetime",
                            "UnitOKCount$int",
                            "StripOKCount$int",
                            "PanelOKCount$int",
                            "Top_BCR_X$float",
                            "Top_BCR_Y$float",
                            "Bottom_BCR_X$float",
                            "Bottom_BCR_Y$float",
                            "Enable$bit"
                        },
                        PrimaryKey = ""
                },
                #endregion

                #region IpuInspectResult
                new TableColumnsDatabaseConfig {
                        TableName = "IpuInspectResult",
                        Columns = new[]
                        {
                            "Date$nvarchar(8)$NOT NULL",
                            "Time$nvarchar(6)$NOT NULL",
                            "Model$nvarchar(50)$NOT NULL",
                            "Layer$nvarchar(50)$NOT NULL",
                            "Path$nvarchar(MAX)$NOT NULL",
                            "IPUNum$int$NOT NULL",
                            "PanelNo$nvarchar(50)$NOT NULL",
                            "LotNo$nvarchar(50)$NOT NULL",
                            "JobId$int$NOT NULL",
                            "Result$nvarchar(50)$NOT NULL",
                            "HoleNGCount$int"
                        },
                        PrimaryKey = "Date, Time, Model, Layer, IPUNum"
                },
                #endregion

                #region ClassificationResult
                new TableColumnsDatabaseConfig {
                        TableName = "ClassificationResult",
                        Columns = new[]
                        {
                            "HDate$nvarchar(8)$NOT NULL",
                            "Tool$nvarchar(50)$NOT NULL",
                            "PanelNo$nvarchar(50)$NOT NULL",
                            "LotNo$nvarchar(50)$NOT NULL",
                            "JobId$int",
                            "Layer_Bottom$nvarchar(50)",
                            "Layer_Top$nvarchar(50)",
                            "End_Bottom$nvarchar(50)",
                            "End_Top$nvarchar(50)",
                            "Version$nvarchar(20)$NOT NULL$DEFAULT 'VMS'",
                            "End_SubLayer$nvarchar(3)",
                            "HTime$nvarchar(6)$NOT NULL",
                        },
                        PrimaryKey = ""
                },
                #endregion

                #region VMS_DEFECT_CODE_NAME
                new TableColumnsDatabaseConfig {
                        TableName = "VMS_DEFECT_CODE_NAME",
                        Columns = new[]
                        {
                            "ClassNo$int$NOT NULL",
                            "ClassName$nvarchar(50)$NOT NULL",
                            "ClassID$nvarchar(50)",
                            "ClassKey$nvarchar(100)",
                            "ClassUse$nvarchar(20)",
                            "ClassType$nvarchar(10)",
                            "regUserID$nvarchar(50)",
                            "regUserNm$nvarchar(50)",
                            "regDate$datetime",
                            "uptUserID$nvarchar(50)",
                            "uptUserNm$nvarchar(50)",
                            "uptDate$datetime"
                        },
                        PrimaryKey = "ClassNo"
                },
                #endregion

                #region VmsMappingDefectClassCode
                new TableColumnsDatabaseConfig {
                        TableName = "VmsMappingDefectClassCode",
                        Columns = new[]
                        {
                            "DefectClass$nvarchar(50)$NOT NULL",
                            "DefectCode$int"
                        },
                        PrimaryKey = "DefectClass"
                },
                #endregion

                #region McsPanelInfo
                new TableColumnsDatabaseConfig {
                        TableName = "McsPanelInfo",
                        Columns = new[]
                        {
                            "Date$nvarchar(10)NOT NULL",
                            "Time$nvarchar(10)NOT NULL",
                            "Side$nvarchar(10)",
                            "RecipeName$nvarchar(50)",
                            "LayerName$nvarchar(20)",
                            "PanelBarcode$nvarchar(50)",
                            "UserText$nvarchar(50)",
                            "IsAll$bit",
                            "ImagePath$nvarchar(MAX)",
                            "CSVPath$nvarchar(MAX)"
                        },
                        PrimaryKey = "Date, Time"
                },
                #endregion

            };

            foreach (var config in ListTableColumnsDatabase)
            {
                var ret = DbMethod.CheckUpdateTable(config.TableName, config.Columns, config.PrimaryKey);
                ret &= DbMethod.CheckUpdateColumn(config.TableName, config.Columns);
                if (ret == false)
                {
                    TableConfigFailed.Add(config.TableName);
                }
            }
            return (TableConfigFailed.Count == 0) ? true : false;
        }

        public static bool LoadCommonData(out string error)
        {
            error = string.Empty;
            //update table/column database
            if (!UpdateTableColumnDataBase(out List<string> failedTablesConfig))
                { error = "Update table/column dataBase fail! At Table " + string.Join(" | ", failedTablesConfig); return false; }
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
