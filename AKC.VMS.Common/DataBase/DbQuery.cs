using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.Common.DataBase
{
    internal class DbQuery
    {
        public static string GetDeleteUnitManualKill(ParamsValue param)
        {
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("DELETE  ");
            sql.AppendLine($"	tbVmsPanelManualKill ");
            sql.AppendLine("WHERE ");
            sql.AppendLine($"	LotNo = '{param.LotID}' ");
            sql.AppendLine($"	AND PanelNo = '{param.PanelNo}' ");
            sql.AppendLine($"	AND Tool = '{param.Tool}' ");
            sql.AppendLine($"	AND JobId = '{param.JobID}' ");

            return sql.ToString();

        }
        public static string GetUnitManualKill(ParamsValue param)
        {
            StringBuilder sql = new StringBuilder();
            var cols = CommonData.ColsNameTable.TbManualKill;

            sql.AppendLine("SELECT  ");
            sql.AppendLine($"	LotNo as '{cols.LotNo}', ");
            sql.AppendLine($"	PanelNo as '{cols.PanelNo}', ");
            sql.AppendLine($"	Tool as '{cols.Tool}', ");
            sql.AppendLine($"	JobId as '{cols.JobId}', ");
            sql.AppendLine($"	StripArray_X as '{cols.StripArray_X}', ");
            sql.AppendLine($"	StripArray_Y as '{cols.StripArray_Y}', ");
            sql.AppendLine($"	UnitArray_X as '{cols.UnitArray_X}', ");
            sql.AppendLine($"	UnitArray_Y as '{cols.UnitArray_Y}' ");
            sql.AppendLine("FROM  ");
            sql.AppendLine("	tbVmsPanelManualKill ");
            sql.AppendLine("WHERE ");
            sql.AppendLine($"	LotNo = '{param.LotID}' ");
            sql.AppendLine($"	AND PanelNo = '{param.PanelNo}' ");
            sql.AppendLine($"	AND Tool = '{param.Tool}' ");
            sql.AppendLine($"	AND JobId = '{param.JobID}' ");

            return sql.ToString();

        }
        public static string GetUpdateNotDefectAll(ParamsValue param, string notDefectCode)
        {
            StringBuilder sql = new StringBuilder();

            sql.AppendLine($" UPDATE");
            sql.AppendLine($"    HOLE_IMAGE_HISTORY");
            sql.AppendLine($" SET");
            sql.AppendLine($"    DefectCode       = '{notDefectCode}'");
            sql.AppendLine($" WHERE");
            sql.AppendLine($"      HDate          = '{param.Date}'");
            sql.AppendLine($"  AND HTime          = '{param.Time}'");
            sql.AppendLine($"  AND NOT EXISTS(SELECT 1 FROM VMS_DEFECT_CODE_NAME WHERE ClassNo = DefectCode) ");

            return sql.ToString();
        }
        public static string GetUpdateClearAllDefectCode(ParamsValue param)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" UPDATE a");
            sql.AppendLine("    SET ");
            sql.AppendLine("     a.DefectCode = '' ");
            sql.AppendLine("   FROM ");
            sql.AppendLine("     HOLE_IMAGE_HISTORY a ");
            sql.AppendLine("     INNER JOIN VMS_DEFECT_CODE_NAME b ON a.DefectCode = b.ClassNo ");
            sql.AppendLine("  WHERE ");
            sql.AppendLine($"        a.HDate = '{param.Date}' ");
            sql.AppendLine($"    AND a.HTime = '{param.Time}' ");
            sql.AppendLine($"    AND b.ClassType != '{(int)DefectType.ManualKill}' ");

            return sql.ToString();
        }
        public static string GetUpdatePassDefectCancel(ParamsValue param, string stripX, string stripY, string unitX, string unitY)
        {
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" UPDATE a");
            sql.AppendLine("    SET ");
            sql.AppendLine("     a.DefectCode = '' ");
            sql.AppendLine("   FROM ");
            sql.AppendLine("     HOLE_IMAGE_HISTORY a ");
            sql.AppendLine("     INNER JOIN VMS_DEFECT_CODE_NAME b ON a.DefectCode = b.ClassNo ");
            sql.AppendLine("  WHERE ");
            sql.AppendLine($"        a.HDate = '{param.Date}' ");
            sql.AppendLine($"    AND a.HTime = '{param.Time}' ");
            sql.AppendLine($"    AND a.StripArray_X   = '{stripX}'");
            sql.AppendLine($"    AND a.StripArray_Y   = '{stripY}'");
            sql.AppendLine($"    AND a.UnitArray_X    = '{unitX}'");
            sql.AppendLine($"    AND a.UnitArray_Y    = '{unitY}'");
            sql.AppendLine($"    AND b.ClassType = '{(int)DefectType.PassDefect}' ");

            return sql.ToString();
        }
        public static string GetUpdateHolesDefectPass(ParamsValue param, string stripX, string stripY, string unitX, string unitY, string codePassDefect)
        {
            StringBuilder sql = new StringBuilder();

            sql.AppendLine($" UPDATE");
            sql.AppendLine($"    HOLE_IMAGE_HISTORY");
            sql.AppendLine($" SET");
            sql.AppendLine($"    DefectCode       = '{codePassDefect}'");
            sql.AppendLine($" WHERE");
            sql.AppendLine($"      HDate          = '{param.Date}'");
            sql.AppendLine($"  AND HTime          = '{param.Time}'");
            sql.AppendLine($"  AND StripArray_X   = '{stripX}'");
            sql.AppendLine($"  AND StripArray_Y   = '{stripY}'");
            sql.AppendLine($"  AND UnitArray_X    = '{unitX}'");
            sql.AppendLine($"  AND UnitArray_Y    = '{unitY}'");
            sql.AppendLine($"  AND NOT EXISTS(SELECT 1 FROM VMS_DEFECT_CODE_NAME WHERE ClassNo = DefectCode) ");

            return sql.ToString();
        }
        public static string GetUpdateUserInfo(UserInfo userInfo)
        {
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("UPDATE [dbo].[Employee] ");
            sql.AppendLine($"   SET [UserPW] = '{userInfo.UserPW}' ");
            sql.AppendLine($"      ,[Picture] = '{userInfo.ProfileImage.ImageToB64()}' ");
            sql.AppendLine($" WHERE [UserID] = '{userInfo.UserID}' ");

            return sql.ToString();
        }
        public static string GetInsertUser(UserInfo userInfo)
        {
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("INSERT INTO [dbo].[Employee] ");
            sql.AppendLine("           ([UserName] ");
            sql.AppendLine("           ,[UserID] ");
            sql.AppendLine("           ,[UserPW] ");
            sql.AppendLine("           ,[UserLevel]) ");
            sql.AppendLine("     VALUES ");
            sql.AppendLine($"           ('{userInfo.UserName}' ");
            sql.AppendLine($"           ,'{userInfo.UserID}' ");
            sql.AppendLine($"           ,'{userInfo.UserPW}' ");
            sql.AppendLine($"           ,'{(int)userInfo.UserLevel}') ");

            return sql.ToString();

        }
        public static string GetUpdateProgSetting(ProgramSetting setting)
        {
            var paramsName = CommonData.ColsNameTable.TbSettingParam;
            StringBuilder sql = new StringBuilder();

            sql.AppendLine($"UPDATE [dbo].[VMS_SET]");
            sql.AppendLine($"   SET {paramsName.UseAI}                    = '{setting.UseAI}'");
            sql.AppendLine($"      ,{paramsName.delayTime}                = '{setting.DelayTime}'");
            sql.AppendLine($"      ,{paramsName.pathDrillData}            = '{setting.PathDrillData}'");
            sql.AppendLine($"      ,{paramsName.pathImage}                = '{setting.PathImage}'");
            sql.AppendLine($"      ,{paramsName.pathTraining}             = '{setting.PathTraining}'");
            sql.AppendLine($"      ,{paramsName.pathModelFile}            = '{setting.PathModelFile}'");
            sql.AppendLine($"      ,{paramsName.pathImageDownload}        = '{setting.PathImageDownload}'");
            sql.AppendLine($"      ,{paramsName.pathExcelDownload}        = '{setting.PathExcelDownload}'");
            sql.AppendLine($"      ,{paramsName.pathItsDownload}          = '{setting.PathItsDownload}'");
            sql.AppendLine($"      ,{paramsName.nomalColor}               = '{setting.NormalColor.Name}'");
            sql.AppendLine($"      ,{paramsName.defectColor}              = '{setting.DefectColor.Name}'");
            sql.AppendLine($"      ,{paramsName.notDefectColor}           = '{setting.NotDefectColor.Name}'");
            sql.AppendLine($"      ,{paramsName.manualKillColor}          = '{setting.ManualKillColor.Name}'");
            sql.AppendLine($"      ,{paramsName.selectColor}              = '{setting.SelectColor.Name}'");
            sql.AppendLine($"      ,{paramsName.defectUnitPass}           = '{(setting.DefectUnitPass ? 1 : 0)}'");
            sql.AppendLine($"      ,{paramsName.pathSkipData}             = '{setting.PathSkipData}'");
            sql.AppendLine($"      ,{paramsName.SkipDataColor}            = '{setting.SkipDataColor.Name}'");
            sql.AppendLine($"      ,{paramsName.OtherSideColor}           = '{setting.OtherSideColor.Name}'");
            sql.AppendLine($"      ,{paramsName.Unit1Defect1}             = '{(setting.Unit1Defect1 ? 1 : 0)}'");
            sql.AppendLine($"      ,{paramsName.SkipDataType}             = '{setting.SkipDataType}'");
            sql.AppendLine($"      ,{paramsName.Language}                 = '{setting.Language}'");
            sql.AppendLine($"      ,{paramsName.UseAIForSR}               = '{setting.UseAIForSR}'");
            sql.AppendLine($"      ,{paramsName.UseAIForClassification}   = '{setting.UseAIForClassification}'");
            sql.AppendLine($"      ,{paramsName.Version}                  = '{setting.Version}'");
            sql.AppendLine($"      ,{paramsName.pathLogDefectChange}      = '{setting.PathLogDefectChange}'");

            return sql.ToString();
        }
        public static string GetWorkSearch(ParamsValue param)
        {
            var colsName = CommonData.ColsNameTable.TbWorkSearch;
            StringBuilder sql = new StringBuilder();

            sql.AppendLine($" SELECT");
            sql.AppendLine($"     TOP 1000");
            sql.AppendLine($"      FORMAT(cast(MAX(a.Date) as date), 'yyyy-MM-dd') as '{colsName.Date}'");
            sql.AppendLine($"    , a.LotNo          as '{colsName.LotID}'");
            sql.AppendLine($"    , a.Model          as '{colsName.Tool}'");
            sql.AppendLine($"    , a.JobId          as '{colsName.JobID}'");
            sql.AppendLine($"    , b.RecipeId       as '{colsName.RecipeID}'");
            sql.AppendLine($"    , b.TopLayer       as '{colsName.TopLayer}'");
            sql.AppendLine($"    , b.BottomLayer    as '{colsName.BottomLayer}'");
            sql.AppendLine($"    , b.UnitOKCount    as '{colsName.UnitOKCount}'");
            sql.AppendLine($"    , b.StripOKCount   as '{colsName.StripOKCount}'");
            sql.AppendLine($"    , b.PanelOKCount   as '{colsName.PanelOKCount}'");
            sql.AppendLine($" FROM");
            sql.AppendLine($"    IpuInspectResult a");
            sql.AppendLine($"    LEFT OUTER JOIN McsRecipeInfo b ON a.JobId = b.JobId");
            sql.AppendLine($" WHERE");
            sql.AppendLine($"    1 = 1");

            if (!string.IsNullOrEmpty(param.LotID))
            {
                sql.AppendLine($"    AND a.LotNo LIKE '%{param.LotID}%'");
            }
            if (!string.IsNullOrEmpty(param.Tool))
            {
                sql.AppendLine($"    AND a.Model = '{param.Tool}'");
            }
            if (!string.IsNullOrEmpty(param.JobID))
            {
                sql.AppendLine($"    AND a.JobId = '{param.JobID}'");
            }
            if (!string.IsNullOrEmpty(param.RecipeID))
            {
                sql.AppendLine($"    AND b.RecipeId = '{param.RecipeID}'");
            }
            if (!string.IsNullOrEmpty(param.BottomLayer))
            {
                sql.AppendLine($"    AND b.BottomLayer = '{param.BottomLayer}'");
            }
            if (!string.IsNullOrEmpty(param.TopLayer))
            {
                sql.AppendLine($"    AND b.TopLayer = '{param.TopLayer}'");
            }
            if (!string.IsNullOrEmpty(param.StartDate) && !string.IsNullOrEmpty(param.EndDate))
            {
                sql.AppendLine($"    AND a.Date BETWEEN '{param.StartDate}' AND '{param.EndDate}'");
            }
            sql.AppendLine(" GROUP BY");
            sql.AppendLine("    a.Model , a.LotNo , a.JobId , b.RecipeId , b.TopLayer ,b.BottomLayer , b.UnitOKCount , b.StripOKCount , b.PanelOKCount");
            sql.AppendLine(" ORDER BY FORMAT(cast(MAX(a.Date) as date), 'yyyy-MM-dd') desc");

            return sql.ToString();
        }
        
        public static string GetClassificatedSearchLotID(ParamsValue param, string Version)
        {
            var colsName = CommonData.ColsNameTable.TbClassificatedWorkInfo;//sử dụng cột dữ liệu khai báo cho bảng Classificated
            StringBuilder sql = new StringBuilder();

            sql.AppendLine($" SELECT");
            sql.AppendLine($"     TOP 1000");
            //sql.AppendLine($"      FORMAT(cast(MIN(a.HDate) as date), 'yyyy-MM-dd') as '{colsName.Date}'");
            sql.AppendLine($"     a.LotNo          as '{colsName.LotID}'");
            sql.AppendLine($"    , a.Tool           as '{colsName.Tool}'");
            sql.AppendLine($"    , a.JobId          as '{colsName.JobID}'");
            sql.AppendLine($"    , b.RecipeId       as '{colsName.RecipeID}'");
            sql.AppendLine($" FROM");
            sql.AppendLine($"    ClassificationResult a");
            sql.AppendLine($"    LEFT OUTER JOIN McsRecipeInfo b ON a.JobId = b.JobId");
            sql.AppendLine($" WHERE");
            sql.AppendLine($"    1 = 1");

            if (!string.IsNullOrEmpty(param.LotID))
            {
                sql.AppendLine($"    AND a.LotNo LIKE '%{param.LotID}%'");
            }
            if (!string.IsNullOrEmpty(param.Tool))
            {
                sql.AppendLine($"    AND a.Tool = '{param.Tool}'");
            }
            if (!string.IsNullOrEmpty(param.JobID))
            {
                sql.AppendLine($"    AND a.JobId = '{param.JobID}'");
            }
            if (!string.IsNullOrEmpty(param.RecipeID))
            {
                sql.AppendLine($"    AND b.RecipeId = '{param.RecipeID}'");
            }

            if (!string.IsNullOrEmpty(param.StartDate) && !string.IsNullOrEmpty(param.EndDate))
            {
                sql.AppendLine($"    AND a.HDate BETWEEN '{param.StartDate}' AND '{param.EndDate}'");
            }
            sql.AppendLine($"    AND a.Version = '{Version}'");
            sql.AppendLine(" GROUP BY");
            sql.AppendLine("     a.Tool , a.LotNo , a.JobId , b.RecipeId ");
            // sql.AppendLine(" ORDER BY FORMAT(cast(MIN(a.HDate) as date), 'yyyy-MM-dd') desc");

            return sql.ToString();
        }
        public static string GetWorkInfoDetail(ParamsValue param, bool isTopLayer)
        {
            var colsName = CommonData.ColsNameTable.TbWorkInfo;

            var layer = isTopLayer ? param.TopLayer : param.BottomLayer;

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT  ");
            sql.AppendLine($"         a.PanelNo                       as '{colsName.PanelNo}' ");
            sql.AppendLine($"        , ISNULL(b.InspectCnt,0)         as '{colsName.InspectionCnt}' ");
            //sql.AppendLine($"        , a.Layer                        as '{colsName.Layer}' ");
            sql.AppendLine($"        , a.InspectResult                as '{colsName.InspectionResult}' ");
            sql.AppendLine($"        , FORMAT(cast(a.HDate as date), 'yyyy-MM-dd')                   as '{colsName.Date}' ");
            sql.AppendLine($"        ,STUFF(STUFF(a.HTime, 5, 0, ':'), 3, 0, ':')                        as '{colsName.Time}' ");
            //sql.AppendLine($"        , a.HDate                        as '{colsName.Date}' ");
            //sql.AppendLine($"        , a.HTime                        as '{colsName.Time}' ");
            //sql.AppendLine($"        , a.Tool                         as '{colsName.Tool}' ");
            //sql.AppendLine($"        , a.LotNo                        as '{colsName.LotID}' ");
            //sql.AppendLine($"        , a.JobId                        as '{colsName.JobID}' ");
            //sql.AppendLine($"        , ISNULL(b.ClassificationCnt,0)  as '{colsName.ClassificationCnt}' ");
            sql.AppendLine("   FROM  ");
            sql.AppendLine("    (  ");
            sql.AppendLine("        SELECT  ");
            sql.AppendLine("              Model as Tool  ");
            sql.AppendLine("            , LotNo as LotNo  ");
            sql.AppendLine("            , JobId as JobId  ");
            sql.AppendLine("            , Layer as Layer  ");
            sql.AppendLine("            , PanelNo as PanelNo  ");
            sql.AppendLine("            , Date as HDate  ");
            sql.AppendLine("            , Time as HTime  ");
            sql.AppendLine("            , IIF(SUM(IIF(ISNULL(Result, '') = 'OK', 1, 0)) = 3, 'OK', 'NG') as InspectResult  ");
            sql.AppendLine("          FROM  ");
            sql.AppendLine("            IpuInspectResult  ");
            sql.AppendLine("         WHERE  ");
            sql.AppendLine($"               LotNo = N'{param.LotID}'  ");
            sql.AppendLine($"           AND Model = N'{param.Tool}'  ");
            sql.AppendLine($"           AND JobId = N'{param.JobID}'  ");
            sql.AppendLine($"           AND Layer = N'{layer}'  ");
            sql.AppendLine("       GROUP BY  ");
            sql.AppendLine("            Model, LotNo, JobId, Layer, PanelNo, Date, Time  ");
            sql.AppendLine("        ) a  ");
            sql.AppendLine("    LEFT OUTER JOIN(  ");
            sql.AppendLine("        SELECT  ");
            sql.AppendLine("                Tool as Tool  ");
            sql.AppendLine("            , LotNo as LotNo  ");
            sql.AppendLine("            , JobId as JobId  ");
            sql.AppendLine("            , Layer as Layer ");
            sql.AppendLine("            , PanelNo as PanelNo  ");
            sql.AppendLine("            , HDate as HDate  ");
            sql.AppendLine("            , HTime as HTime  ");
            sql.AppendLine("            , Count(*) as InspectCnt  ");
            //sql.AppendLine("            , SUM(IIF(ISNULL(DefectCode, '') != '', 1, 0)) as ClassificationCnt  ");
            sql.AppendLine("          FROM HOLE_IMAGE_HISTORY  ");
            sql.AppendLine("         WHERE  ");
            sql.AppendLine($"               LotNo = N'{param.LotID}'  ");
            sql.AppendLine($"           AND Tool = N'{param.Tool}'  ");
            sql.AppendLine($"           AND JobId = N'{param.JobID}'  ");
            sql.AppendLine($"           AND Layer = N'{layer}'  ");

            if (CommonData.ProgSetting.Version == VmsVersion.TGV)
            {
                if (param.SubLayer == SubLayer.T)
                    sql.AppendLine($"           AND OSize is not null AND OSize != 'NA' AND OSize != ''  ");
                else if (param.SubLayer == SubLayer.B)
                    sql.AppendLine($"           AND ISize is not null AND ISize != 'NA' AND ISize != '' ");
                else if (param.SubLayer == SubLayer.W)
                    sql.AppendLine($"           AND WSize is not null AND WSize != 'NA' AND WSize != '' ");
            }

            sql.AppendLine("        GROUP BY  ");
            sql.AppendLine("                Tool , LotNo , JobId  , Layer  , PanelNo  , HDate  , HTime  ");
            sql.AppendLine("    ) b ON      a.LotNo = b.LotNo  ");
            sql.AppendLine("            AND a.Tool = b.Tool  ");
            sql.AppendLine("            AND a.JobId = b.JobId  ");
            sql.AppendLine("            AND a.Layer = b.Layer  ");
            sql.AppendLine("            AND a.PanelNo = b.PanelNo  ");
            sql.AppendLine("            AND a.HDate = b.HDate  ");
            sql.AppendLine("            AND a.HTime = b.HTime  ");
            if (param.Distinct)
            {
                sql.AppendLine("    INNER JOIN  ");
                sql.AppendLine("        (SELECT  ");
                sql.AppendLine("                *  ");
                sql.AppendLine("            FROM  ");
                sql.AppendLine("            (SELECT  ");
                sql.AppendLine("                    ROW_NUMBER() OVER (PARTITION BY  LotNo  ");
                sql.AppendLine("                                                    , JobId  ");
                sql.AppendLine("                                                    , Tool  ");
                sql.AppendLine("                                                    , Layer  ");
                sql.AppendLine("                                                    , PanelNo  ");
                sql.AppendLine("                                        ORDER BY HDate ");
                sql.AppendLine("                                            DESC, HTime  ");
                sql.AppendLine("                                        DESC) AS NUM  ");
                sql.AppendLine("                        , *  ");
                sql.AppendLine("                FROM  ");
                sql.AppendLine("                (  ");
                sql.AppendLine("                    SELECT  ");
                sql.AppendLine("                          Model as Tool  ");
                sql.AppendLine("                        , LotNo as LotNo  ");
                sql.AppendLine("                        , JobId as JobId  ");
                sql.AppendLine("                        , Layer as Layer  ");
                sql.AppendLine("                        , PanelNo as PanelNo  ");
                sql.AppendLine("                        , Date as HDate  ");
                sql.AppendLine("                        , Time as HTime  ");
                sql.AppendLine("                     FROM  ");
                sql.AppendLine("                        IpuInspectResult  ");
                sql.AppendLine("                     WHERE  ");
                sql.AppendLine($"                            LotNo = N'{param.LotID}'  ");
                sql.AppendLine($"                        AND Model = N'{param.Tool}'  ");
                sql.AppendLine($"                        AND JobId = N'{param.JobID}'  ");
                sql.AppendLine($"                        AND Layer = N'{layer}'  ");
                sql.AppendLine("                    GROUP BY ");
                sql.AppendLine("                        Model, LotNo, JobId, Layer, PanelNo, Date, Time  ");
                sql.AppendLine("                ) a  ");
                sql.AppendLine("            ) b  ");
                sql.AppendLine("            WHERE NUM = 1) c  ");
                sql.AppendLine("         ON a.LotNo = c.LotNo  ");
                sql.AppendLine("        AND a.Tool = c.Tool  ");
                sql.AppendLine("        AND a.JobId = c.JobId  ");
                sql.AppendLine("        AND a.Layer = c.Layer  ");
                sql.AppendLine("        AND a.PanelNo = c.PanelNo  ");
                sql.AppendLine("        AND a.HDate = c.HDate  ");
                sql.AppendLine("        AND a.HTime = c.HTime  ");
            }
            sql.AppendLine("    WHERE ");
            sql.AppendLine("          1=1 ");
            if (param.OkOnly)
            {
                sql.AppendLine("      AND a.InspectResult = 'OK' ");
            }
            sql.AppendLine("   ORDER BY  ");
            //sql.AppendLine("        a.HDate DESC, a.HTime DESC  ");
            sql.AppendLine("        a.PanelNo, a.HDate desc, a.HTime desc  ");
            sql.AppendLine(" ");

            return sql.ToString();
        }
        public static string GetUpdateManualKillToHoleHistory(ParamsValue param, bool isTopLayer)
        {
            StringBuilder sql = new StringBuilder();
            var layer = isTopLayer ? param.TopLayer : param.BottomLayer;
            var codeManualKill = (int)DefectType.ManualKill;

            sql.AppendLine(" UPDATE A ");
            sql.AppendLine(" SET DefectCode =  ");
            sql.AppendLine($"				CASE WHEN C.LotNo IS NOT NULL AND ISNULL(B.ClassType, '') != '{codeManualKill}' --trường hợp có manual kill và type hiện tại không phải là {codeManualKill} thì update code là manual kill đang use ");
            sql.AppendLine($"						THEN (SELECT TOP 1 CAST(ClassNo AS NVARCHAR(10)) FROM VMS_DEFECT_CODE_NAME WHERE ClassUse = 'True' AND ClassType = '{codeManualKill}') ");
            sql.AppendLine($"					 WHEN C.LotNo IS NULL AND B.ClassType = '{codeManualKill}' --không có manual kill mà dòng đó đang có type là {codeManualKill} thì xóa ");
            sql.AppendLine("						THEN '' ");
            sql.AppendLine("					 ELSE ");
            sql.AppendLine("						A.DefectCode ");
            sql.AppendLine("				END ");
            sql.AppendLine(" FROM HOLE_IMAGE_HISTORY A ");
            sql.AppendLine("	LEFT JOIN VMS_DEFECT_CODE_NAME B ");
            sql.AppendLine("		ON A.DefectCode = B.ClassNo ");
            sql.AppendLine("	LEFT JOIN tbVmsPanelManualKill C ");
            sql.AppendLine("		ON A.LotNo = C.LotNo ");
            sql.AppendLine("			AND A.PanelNo = C.PanelNo ");
            sql.AppendLine("			AND A.Tool = C.Tool ");
            sql.AppendLine("			AND A.JobId = C.JobId ");
            sql.AppendLine("			AND A.StripArray_X = C.StripArray_X ");
            sql.AppendLine("			AND A.StripArray_Y = C.StripArray_Y ");
            sql.AppendLine("			AND A.UnitArray_X = C.UnitArray_X ");
            sql.AppendLine("			AND A.UnitArray_Y = C.UnitArray_Y ");
            sql.AppendLine(" WHERE ");
            sql.AppendLine($"       A.LotNo = '{param.LotID}' ");
            sql.AppendLine($"   AND A.Tool = '{param.Tool}' ");
            sql.AppendLine($"   AND A.JobId = '{param.JobID}' ");
            sql.AppendLine($"   AND A.Layer = '{layer}' ");
            sql.AppendLine($"   AND A.PanelNo = '{param.PanelNo}' ");
            sql.AppendLine($"   AND A.HDate = '{param.Date}' ");
            sql.AppendLine($"   AND A.HTime = '{param.Time}' ");
            sql.AppendLine(" ");

            return sql.ToString();

        }
        public static string GetHoleNGInfo(ParamsValue param, bool isTopLayer)
        {
            var cols = CommonData.ColsNameTable.TbHoleNG;
            var layer = isTopLayer ? param.TopLayer : param.BottomLayer;

            StringBuilder sql = new StringBuilder();
            sql.AppendLine($" SELECT * ");
            sql.AppendLine($"     ,'false' as '{cols.Selected}'");
            sql.AppendLine($" FROM");
            sql.AppendLine($"    HOLE_IMAGE_HISTORY");
            sql.AppendLine($" WHERE");
            sql.AppendLine($"       {cols.LotNo} = '{param.LotID}'  ");
            sql.AppendLine($"   AND {cols.Tool} = '{param.Tool}'  ");
            sql.AppendLine($"   AND {cols.JobId} = '{param.JobID}'  ");
            sql.AppendLine($"   AND {cols.Layer} = '{layer}'  ");
            sql.AppendLine($"   AND {cols.PanelNo} = '{param.PanelNo}'  ");
            sql.AppendLine($"   AND {cols.HDate} = '{param.Date}'  ");
            sql.AppendLine($"   AND {cols.HTime} = '{param.Time}'  ");

            if (CommonData.ProgSetting.Version == VmsVersion.TGV)
            {
                if (param.SubLayer == SubLayer.T)
                    sql.AppendLine($"           AND OSize is not null AND OSize != 'NA' AND OSize != ''  ");
                else if (param.SubLayer == SubLayer.B)
                    sql.AppendLine($"           AND ISize is not null AND ISize != 'NA' AND ISize != '' ");
                else if (param.SubLayer == SubLayer.W)
                    sql.AppendLine($"           AND WSize is not null AND WSize != 'NA' AND WSize != '' ");
            }

            sql.AppendLine($" ORDER BY");
            sql.AppendLine($"    CONVERT(int,{cols.StripArray_X})");
            sql.AppendLine($"   ,CONVERT(int,{cols.StripArray_Y})");
            sql.AppendLine($"   ,CONVERT(int,{cols.UnitArray_X})");
            sql.AppendLine($"   ,CONVERT(int,{cols.UnitArray_Y})");
            sql.AppendLine($"   ,CONVERT(int,{cols.HoleID})");

            return sql.ToString();
        }
        public static string GetUpdateDefectCodeSetting(string code, string defectID, string defectName, string defectType, string hotKey, string use)
        {
            string query;
            if (string.IsNullOrWhiteSpace(code))
            {
                query =
                $"INSERT INTO VMS_DEFECT_CODE_NAME \r\n" +
                $"			(ClassNo, ClassName, ClassID, ClassKey, ClassUse, ClassType) \r\n" +
                $"	 VALUES ((SELECT CONVERT(NVARCHAR,ISNULL(MAX(CONVERT(INT,ClassNo)+1),1)) FROM VMS_DEFECT_CODE_NAME), N'{defectName}',N'{defectID}','{hotKey}','{use}', '{defectType}')";
            }
            else
            {
                query =
                   $"UPDATE VMS_DEFECT_CODE_NAME \r\n" +
                   $"	SET ClassKey = '{hotKey}', \r\n" +
                   $"		ClassUse = '{use}' \r\n" +
                   $"WHERE ClassNo = '{code}'";
            }
            return query;
        }
        public static string InsertIntoClassification_Result(ParamsValue param, string Version, string SubLayers)
        {
            StringBuilder sql = new StringBuilder();
            var panelNo = param.IsRemoveMinusPanelNo? param.PanelNo.Replace("-", "") : param.PanelNo;

            sql.AppendLine(" INSERT INTO");
            sql.AppendLine("     ClassificationResult ");
            sql.AppendLine("     ( ");
            sql.AppendLine("       HDate ");
            sql.AppendLine("     , Tool ");
            sql.AppendLine("     , Layer_Bottom ");
            sql.AppendLine("     , Layer_Top ");
            if (CommonData.IsTopLayer)
            {
                sql.AppendLine("     , End_Top ");
            }
            else
            {
                sql.AppendLine("     , End_Bottom ");
            }
            sql.AppendLine("     , PanelNo ");
            sql.AppendLine("     , LotNo ");
            sql.AppendLine("     , JobID");
            sql.AppendLine("     , Version");
            sql.AppendLine("     , End_SubLayer");
            sql.AppendLine("     , HTime");
            sql.AppendLine("     ) ");
            sql.AppendLine("  VALUES ");
            StringBuilder insert = new StringBuilder();
            insert.AppendLine("     ( ");
            insert.AppendLine("       '" + param.Date + "'");
            insert.AppendLine("       ,'" + param.Tool + "'");
            insert.AppendLine("       ,'" + param.BottomLayer + "'");
            insert.AppendLine("       ,'" + param.TopLayer + "'");
            insert.AppendLine("       ,'End'");
            insert.AppendLine("       ,'" + panelNo + "'");
            insert.AppendLine("       ,'" + param.LotID + "'");
            insert.AppendLine("       ,'" + param.JobID + "'");
            insert.AppendLine("       ,'" + Version + "'");
            insert.AppendLine("       ,'" + SubLayers + "'");
            insert.AppendLine("       ,'" + param.Time + "'");
            insert.AppendLine("     ) ");
            sql.Append(insert.ToString());
            //}
            sql.AppendLine(" ;");
            return sql.ToString();
        }
        public static string UpdateIntoClassification_Result(string LotID, string Tool, string PanelNo,
                                                             string Date, string BottomLayer, string TopLayer,
                                                             string JobID, string Version, string SubLayers, string Time)
        {
            StringBuilder sql = new StringBuilder();
            if (TopLayer.ToUpper() != BottomLayer.ToUpper())
            {
                if (CommonData.IsTopLayer)
                {
                    sql.AppendLine(" UPDATE ClassificationResult");
                    sql.AppendLine("     SET ");
                    sql.AppendLine("       End_Top= ");
                    sql.AppendLine("       'End',");
                    sql.AppendLine("       End_SubLayer= '" + SubLayers + "'");
                    sql.AppendLine("     WHERE ");
                    sql.AppendLine("       HDate= '" + Date + "'");
                    sql.AppendLine("     AND Tool= '" + Tool + "'");
                    sql.AppendLine("     AND PanelNo= '" + PanelNo + "'");
                    sql.AppendLine("     AND LotNo= '" + LotID + "'");
                    sql.AppendLine("     AND Layer_Bottom= '" + BottomLayer + "'");
                    sql.AppendLine("     AND Layer_Top= '" + TopLayer + "'");
                    sql.AppendLine("     AND JobId= '" + JobID + "'");
                    sql.AppendLine("     AND Version= '" + Version + "'");
                    sql.AppendLine("     AND HTime= '" + Time + "'");
                    sql.AppendLine(" ;");
                }
                else
                {
                    sql.AppendLine(" UPDATE ClassificationResult");
                    sql.AppendLine("     SET ");
                    sql.AppendLine("       End_Bottom= ");
                    sql.AppendLine("       'End',");
                    sql.AppendLine("       End_SubLayer= '" + SubLayers + "'");
                    sql.AppendLine("     WHERE ");
                    sql.AppendLine("       HDate= '" + Date + "'");
                    sql.AppendLine("     AND Tool= '" + Tool + "'");
                    sql.AppendLine("     AND PanelNo= '" + PanelNo + "'");
                    sql.AppendLine("     AND LotNo= '" + LotID + "'");
                    sql.AppendLine("     AND Layer_Bottom= '" + BottomLayer + "'");
                    sql.AppendLine("     AND Layer_Top= '" + TopLayer + "'");
                    sql.AppendLine("     AND JobId= '" + JobID + "'");
                    sql.AppendLine("     AND Version= '" + Version + "'");
                    sql.AppendLine("     AND HTime= '" + Time + "'");
                    sql.AppendLine(" ;");

                }
            }
            else//Layer Top và Bottom cùng là 1 layer
            {
                if (CommonData.IsTopLayer)
                {
                    sql.AppendLine(" UPDATE ClassificationResult");
                    sql.AppendLine("     SET ");
                    sql.AppendLine("       End_Top= ");
                    sql.AppendLine("       'End',");
                    sql.AppendLine("       End_Bottom= ");
                    sql.AppendLine("       NULL,");
                    sql.AppendLine("       End_SubLayer= '" + SubLayers + "'");
                    sql.AppendLine("     WHERE ");
                    sql.AppendLine("       HDate= '" + Date + "'");
                    sql.AppendLine("     AND Tool= '" + Tool + "'");
                    sql.AppendLine("     AND PanelNo= '" + PanelNo + "'");
                    sql.AppendLine("     AND LotNo= '" + LotID + "'");
                    sql.AppendLine("     AND Layer_Bottom= '" + BottomLayer + "'");
                    sql.AppendLine("     AND Layer_Top= '" + TopLayer + "'");
                    sql.AppendLine("     AND JobId= '" + JobID + "'");
                    sql.AppendLine("     AND Version= '" + Version + "'");
                    sql.AppendLine("     AND HTime= '" + Time + "'");
                    sql.AppendLine(" ;");
                }
                else
                {
                    sql.AppendLine(" UPDATE ClassificationResult");
                    sql.AppendLine("     SET ");
                    sql.AppendLine("       End_Bottom= ");
                    sql.AppendLine("       'End',");
                    sql.AppendLine("       End_Top= ");
                    sql.AppendLine("       NULL,");
                    sql.AppendLine("       End_SubLayer= '" + SubLayers + "'");
                    sql.AppendLine("     WHERE ");
                    sql.AppendLine("       HDate= '" + Date + "'");
                    sql.AppendLine("     AND Tool= '" + Tool + "'");
                    sql.AppendLine("     AND PanelNo= '" + PanelNo + "'");
                    sql.AppendLine("     AND LotNo= '" + LotID + "'");
                    sql.AppendLine("     AND Layer_Bottom= '" + BottomLayer + "'");
                    sql.AppendLine("     AND Layer_Top= '" + TopLayer + "'");
                    sql.AppendLine("     AND JobId= '" + JobID + "'");
                    sql.AppendLine("     AND Version= '" + Version + "'");
                    sql.AppendLine("     AND HTime= '" + Time + "'");
                    sql.AppendLine(" ;");

                }
            }

            return sql.ToString();
        }

        public static string ClearClassificationResult(ParamsValue param)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" DELETE FROM");
            sql.AppendLine("     ClassificationResult ");
            sql.AppendLine("     WHERE ");
            sql.AppendLine("       HDate= '" + param.Date + "'");
            sql.AppendLine("     AND Tool= '" + param.Tool + "'");
            sql.AppendLine("     AND PanelNO= '" + param.PanelNo + "'");
            sql.AppendLine("     AND LotNO= '" + param.LotID + "'");
            sql.AppendLine("     AND JobID= '" + param.JobID + "'");
            if (CommonData.IsTopLayer)
            {
                sql.AppendLine("     AND Layer= '" + param.TopLayer + "'");
            }
            else
                sql.AppendLine("     AND Layer= '" + param.BottomLayer + "'");
            return sql.ToString();
        }
        public static string CheckExistClassificationResult(ParamsValue param)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" Select * FROM");
            sql.AppendLine("     ClassificationResult ");
            sql.AppendLine("     WHERE ");
            sql.AppendLine("       HDate= '" + param.Date + "'");
            sql.AppendLine("     AND HTime= '" + param.Time + "'");
            sql.AppendLine("     AND Tool= '" + param.Tool + "'");
            sql.AppendLine("     AND PanelNO= '" + param.PanelNo + "'");
            sql.AppendLine("     AND LotNO= '" + param.LotID + "'");
            sql.AppendLine("     AND JobID= '" + param.JobID + "'");
            if (CommonData.IsTopLayer) sql.AppendLine("     AND Layer= '" + param.TopLayer + "';");
            else sql.AppendLine("     AND Layer= '" + param.BottomLayer + "';");

            return sql.ToString();
        }
        public static string GetPanelClassByLotNo(string LotNo, string Tool, string Date)
        {//select * from ClassificationResult where LotNo='00000000' AND Tool='W09-033-AC' and HDate='20240516' 
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" Select * FROM");
            sql.AppendLine("     ClassificationResult ");
            sql.AppendLine("     WHERE LotNo= '" + LotNo + "'");
            sql.AppendLine("     AND Tool= '" + Tool + "'");
            sql.AppendLine("     AND HDate= '" + Date + "'");
            sql.AppendLine(";");
            return sql.ToString();
        }
        public static string GetPanelByLotNoClassificated(string LotNo, string Tool, string JobID, string Version)
        {//select * from ClassificationResult where LotNo='00000000' AND Tool='W09-033-AC' and HDate='20240516' 
            StringBuilder sql = new StringBuilder();
            if (CommonData.ProgSetting.Version == VmsVersion.VMS)
            {
                sql.AppendLine(" Select * FROM");
                sql.AppendLine("     ClassificationResult ");
                sql.AppendLine("     WHERE LotNo= '" + LotNo + "'");
                sql.AppendLine("     AND Tool= '" + Tool + "'");
                sql.AppendLine("     AND JobId= '" + JobID + "'");
                sql.AppendLine("     AND Version= '" + Version + "'");
            }
            else
            {
                sql.AppendLine("SELECT HDate, Tool, PanelNo, LotNo, JobId, Layer_Bottom, Layer_Top, End_Bottom, End_Top,Version, SUBSTRING(End_SubLayer, n.n, 1) AS End_SubLayer, HTime");
                sql.AppendLine("FROM ClassificationResult");
                sql.AppendLine("CROSS APPLY (  SELECT ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n FROM sys.all_objects) n");
                sql.AppendLine("WHERE n.n <= LEN(End_SubLayer)");
                sql.AppendLine("     AND LotNo= '" + LotNo + "'");
                sql.AppendLine("     AND Tool= '" + Tool + "'");
                sql.AppendLine("     AND JobId= '" + JobID + "'");
                sql.AppendLine("     AND Version= '" + Version + "'");
            }
            sql.AppendLine(";");
            return sql.ToString();
        }
        public static string CheckClassificatedByLotNo(string LotNo, string Tool,string PanelNo,
                                                        string Date,string LayerTop, string LayerBottom,
                                                        string JobID, bool ckBotTopEnd, string Version, string Time)
        { 
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" Select * FROM");
            sql.AppendLine("     ClassificationResult ");
            sql.AppendLine("     WHERE LotNo= '" + LotNo + "'");
            sql.AppendLine("     AND Tool= '" + Tool + "'");
            sql.AppendLine("     AND HDate= '" + Date + "'");
            sql.AppendLine("     AND PanelNo= '" + PanelNo + "'");
            sql.AppendLine("     AND Layer_Bottom= '" + LayerBottom + "'");
            sql.AppendLine("     AND Layer_Top= '" + LayerTop + "'");
            sql.AppendLine("     AND HDate= '" + Date + "'");
            sql.AppendLine("     AND JobId= '" + JobID + "'");
            sql.AppendLine("     AND Version= '" + Version + "'");
            sql.AppendLine("     AND Htime= '" + Time + "'");
            if (ckBotTopEnd)
            {
                sql.AppendLine("     AND End_Top='End'");
                sql.AppendLine("     AND End_Bottom='End'");
            }
            return sql.ToString();
        }
        public static string JoinMappingDefect()
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("    SELECT VMS_DEFECT_CODE_NAME.ClassNo as DefectNo, VmsMappingDefectClassCode.DefectClass as DefectMapping,VMS_DEFECT_CODE_NAME.ClassID as DefectID,VMS_DEFECT_CODE_NAME.ClassName as DefectName");
            sql.AppendLine("    FROM VmsMappingDefectClassCode");
            sql.AppendLine("     JOIN VMS_DEFECT_CODE_NAME ON VmsMappingDefectClassCode.DefectCode = VMS_DEFECT_CODE_NAME.ClassNo;");
            return sql.ToString();
        }
        public static string ClearClassification_Result(string LotID, string Tool, string PanelNo,
                                                        string Date, string BottomLayer, string TopLayer,
                                                        string JobID, bool isTopBotEnd, string Version, string Time)
        {
            StringBuilder sql = new StringBuilder();
            if (isTopBotEnd && BottomLayer != TopLayer)
            {
                if (CommonData.IsTopLayer)
                {
                    sql.AppendLine(" UPDATE ClassificationResult");
                    sql.AppendLine("     SET ");
                    sql.AppendLine("       End_Top= ");
                    sql.AppendLine("       NULL");
                    sql.AppendLine("     WHERE ");
                    sql.AppendLine("     HDate= '" + Date + "'");
                    sql.AppendLine("     AND Tool= '" + Tool + "'");
                    sql.AppendLine("     AND PanelNo= '" + PanelNo + "'");
                    sql.AppendLine("     AND LotNo= '" + LotID + "'");
                    sql.AppendLine("     AND Layer_Bottom= '" + BottomLayer + "'");
                    sql.AppendLine("     AND Layer_Top= '" + TopLayer + "'");
                    sql.AppendLine("     AND JobId= '" + JobID + "'");
                    sql.AppendLine("     AND Version= '" + Version + "'");
                    sql.AppendLine("     AND HTime= '" + Time + "'");
                    sql.AppendLine(" ;");
                }
                else
                {
                    sql.AppendLine(" UPDATE ClassificationResult");
                    sql.AppendLine("     SET ");
                    sql.AppendLine("       End_Bottom= ");
                    sql.AppendLine("       NULL");
                    sql.AppendLine("     WHERE ");
                    sql.AppendLine("     HDate= '" + Date + "'");
                    sql.AppendLine("     AND Tool= '" + Tool + "'");
                    sql.AppendLine("     AND PanelNo= '" + PanelNo + "'");
                    sql.AppendLine("     AND LotNo= '" + LotID + "'");
                    sql.AppendLine("     AND Layer_Bottom= '" + BottomLayer + "'");
                    sql.AppendLine("     AND Layer_Top= '" + TopLayer + "'");
                    sql.AppendLine("     AND JobId= '" + JobID + "'");
                    sql.AppendLine("     AND Version= '" + Version + "'");
                    sql.AppendLine("     AND HTime= '" + Time + "'");
                    sql.AppendLine(" ;");
                }
            }

            else
            {
                sql.AppendLine(" DELETE ClassificationResult");
                sql.AppendLine("     WHERE ");
                sql.AppendLine("     HDate= '" + Date + "'");
                sql.AppendLine("     AND Tool= '" + Tool + "'");
                sql.AppendLine("     AND PanelNo= '" + PanelNo + "'");
                sql.AppendLine("     AND LotNo= '" + LotID + "'");
                sql.AppendLine("     AND Layer_Bottom= '" + BottomLayer + "'");
                sql.AppendLine("     AND Layer_Top= '" + TopLayer + "'");
                sql.AppendLine("     AND JobId= '" + JobID + "'");
                sql.AppendLine("     AND Version= '" + Version + "'");
                sql.AppendLine("     AND HTime= '" + Time + "'");
                sql.AppendLine(" ;");
            }

            return sql.ToString();
        }
        // Create & Check Exist Table/Column
        public static string CheckExistTable(string tableName, string[] strArrayColumn, string strPrimaryKey = "")
        {
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("IF NOT EXISTS");
            sql.AppendLine("(SELECT * FROM INFORMATION_SCHEMA.TABLES WITH(NOLOCK)");
            sql.AppendLine("    WHERE TABLE_SCHEMA = 'dbo'");
            sql.AppendLine("    AND TABLE_NAME = '" + tableName + "')");
            sql.AppendLine("CREATE TABLE dbo." + tableName + "(");
            for (int i = 0; i < strArrayColumn.Length; i++)
            {
                sql.AppendLine(strArrayColumn[i].Replace("$", " ") + ",");
            }
            if (!string.IsNullOrWhiteSpace(strPrimaryKey))
            {
                sql.AppendLine("    PRIMARY KEY (" + strPrimaryKey + ")");
            }
            else
            {
                sql.Remove(sql.Length - 1, 1);
            }
            sql.AppendLine(")");

            return sql.ToString();
        }
        public static string CheckExistColumn(string tableName, string columnName, string dataType, string allowNulls = "", string valueDefault = "")
        {
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("IF NOT EXISTS");
            sql.AppendLine("(SELECT * FROM INFORMATION_SCHEMA.COLUMNS");
            sql.AppendLine("    WHERE TABLE_NAME = '" + tableName + "'");
            sql.AppendLine("    AND COLUMN_NAME = '" + columnName + "')");
            sql.AppendLine($"ALTER TABLE [{tableName}] ADD [{columnName}] {dataType} {allowNulls} {valueDefault};");

            return sql.ToString();
        }
    }
}
