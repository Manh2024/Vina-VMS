using AKC.CommonTools;
using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.common;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace AKC.VMS.src.mapper
{
    public class FormMainMapper : ComDao
    {
        public FormMainMapper(string _connectionString) : base(_connectionString)
        {
        }

        public List<WorkInfoDtl> selectWorkInfoDtlList(WorkInfoMst param)
        {
            List<WorkInfoDtl> result = new List<WorkInfoDtl>();
            StringBuilder sql = new StringBuilder();
            try
            {

                sql.AppendLine(" SELECT  ");
                sql.AppendLine("         a.Tool  as Tool ");
                sql.AppendLine("        , a.LotNo  as LotNo ");
                sql.AppendLine("        , a.JobId  as JobId ");
                sql.AppendLine("        , a.Layer  as Layer ");
                sql.AppendLine("        , a.PanelNo as PanelNo ");
                sql.AppendLine("        , a.HDate  as HDate ");
                sql.AppendLine("        , a.HTime  as HTime ");
                sql.AppendLine("        , ISNULL(b.InspectCnt,0) as InspectCnt ");
                sql.AppendLine("        , ISNULL(b.ClassificationCnt,0)  as ClassificationCnt ");
                sql.AppendLine("        , a.InspectResult as InspectResult ");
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
                sql.AppendLine("               LotNo = @LotNo  ");
                sql.AppendLine("           AND Model = @Tool  ");
                sql.AppendLine("           AND JobId = @JobId  ");
                sql.AppendLine("           AND Layer = @Layer  ");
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
                sql.AppendLine("            , SUM(IIF(ISNULL(DefectCode, '') != '', 1, 0)) as ClassificationCnt  ");
                sql.AppendLine("          FROM HOLE_IMAGE_HISTORY  ");
                sql.AppendLine("         WHERE  ");
                sql.AppendLine("               LotNo = @LotNo  ");
                sql.AppendLine("           AND Tool = @Tool  ");
                sql.AppendLine("           AND JobId = @JobId  ");
                sql.AppendLine("           AND Layer = @Layer  ");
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
                    sql.AppendLine("                            LotNo = @LotNo  ");
                    sql.AppendLine("                        AND Model = @Tool  ");
                    sql.AppendLine("                        AND JobId = @JobId  ");
                    sql.AppendLine("                        AND Layer = @Layer  ");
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
                sql.AppendLine("        a.HDate DESC, a.HTime DESC  ");

                result = selectList<WorkInfoDtl>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public WorkInfoDtl selectWorkInfoDtl(WorkInfoDtl param)
        {
            WorkInfoDtl result = new WorkInfoDtl();
            StringBuilder sql = new StringBuilder();
            try
            {

                sql.AppendLine(" SELECT  ");
                sql.AppendLine("         a.Tool  as Tool ");
                sql.AppendLine("        , a.LotNo  as LotNo ");
                sql.AppendLine("        , a.JobId  as JobId ");
                sql.AppendLine("        , a.Layer  as Layer ");
                sql.AppendLine("        , a.PanelNo as PanelNo ");
                sql.AppendLine("        , a.HDate  as HDate ");
                sql.AppendLine("        , a.HTime  as HTime ");
                sql.AppendLine("        , ISNULL(b.InspectCnt,0) as InspectCnt ");
                sql.AppendLine("        , ISNULL(b.ClassificationCnt,0)  as ClassificationCnt ");
                sql.AppendLine("        , a.InspectResult as InspectResult ");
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
                sql.AppendLine("               LotNo = @LotNo  ");
                sql.AppendLine("           AND Model = @Tool  ");
                sql.AppendLine("           AND JobId = @JobId  ");
                sql.AppendLine("           AND Layer = @Layer  ");
                sql.AppendLine("           AND PanelNo = @PanelNo  ");
                sql.AppendLine("           AND Date = @HDate  ");
                sql.AppendLine("           AND Time = @HTime  ");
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
                sql.AppendLine("            , SUM(IIF(ISNULL(DefectCode, '') != '', 1, 0)) as ClassificationCnt  ");
                sql.AppendLine("          FROM HOLE_IMAGE_HISTORY  ");
                sql.AppendLine("         WHERE  ");
                sql.AppendLine("               LotNo = @LotNo  ");
                sql.AppendLine("           AND Tool = @Tool  ");
                sql.AppendLine("           AND JobId = @JobId  ");
                sql.AppendLine("           AND Layer = @Layer  ");
                sql.AppendLine("           AND PanelNo = @PanelNo  ");
                sql.AppendLine("           AND HDate = @HDate  ");
                sql.AppendLine("           AND HTime = @HTime  ");
                sql.AppendLine("        GROUP BY  ");
                sql.AppendLine("                Tool , LotNo , JobId  , Layer  , PanelNo  , HDate  , HTime  ");
                sql.AppendLine("    ) b ON      a.LotNo = b.LotNo  ");
                sql.AppendLine("            AND a.Tool = b.Tool  ");
                sql.AppendLine("            AND a.JobId = b.JobId  ");
                sql.AppendLine("            AND a.Layer = b.Layer  ");
                sql.AppendLine("            AND a.PanelNo = b.PanelNo  ");
                sql.AppendLine("            AND a.HDate = b.HDate  ");
                sql.AppendLine("            AND a.HTime = b.HTime  ");

                result = selectSingle<WorkInfoDtl>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<HoleImageHistory> selectHoleImageHistoryList(WorkInfoDtl param)
        {
            List<HoleImageHistory> result = new List<HoleImageHistory>();
            StringBuilder sql = new StringBuilder();
            try
            {
                //HDate, HTime, Tool, LotNo, PanelNo, Layer, StripArray_X, StripArray_Y, UnitArray_X, UnitArray_Y, DefectName
                sql.AppendLine(" SELECT");
                sql.AppendLine("     a.HDate                as HDate");
                sql.AppendLine("    ,a.HTime                as HTime");
                sql.AppendLine("    ,a.Tool                    as Tool");
                sql.AppendLine("    ,a.LotNo                 as LotNo");
                sql.AppendLine("    ,a.PanelNo              as PanelNo");
                sql.AppendLine("    ,a.Layer                  as Layer");
                sql.AppendLine("    ,a.Line                   as Line");
                sql.AppendLine("    ,a.HRows                as HRows");
                sql.AppendLine("    ,a.PosX                   as PosX");
                sql.AppendLine("    ,a.PosY                   as PosY");
                sql.AppendLine("    ,a.Classification       as Classification");
                sql.AppendLine("    ,a.DefectCode         as defectCode");
                sql.AppendLine("    ,b.ClassName         as defectName");
                sql.AppendLine("    ,b.ClassID              as defectID");
                sql.AppendLine("    ,b.ClassType           as defectType");
                sql.AppendLine("    ,a.PosRX                as PosRX");
                sql.AppendLine("    ,a.PosRY                as PosRY");
                sql.AppendLine("    ,a.ImagePath         as ImagePath");
                sql.AppendLine("    ,a.ISize                 as bottomSize");
                sql.AppendLine("    ,a.OSize                as topSize");
                sql.AppendLine("    ,a.Area                  as areaHole");
                sql.AppendLine("    ,a.Ratio                 as ratioCircle");
                sql.AppendLine("    ,a.ISizeR               as bottomSizeResult");
                sql.AppendLine("    ,a.OSizeR              as topSizeResult");
                sql.AppendLine("    ,a.AreaR                as areaResult");
                sql.AppendLine("    ,a.RatioR               as ratioResult");
                sql.AppendLine("    ,a.HoleID               as HoleID");
                sql.AppendLine("    ,a.StripArray_X      as StripArray_X");
                sql.AppendLine("    ,a.StripArray_Y      as StripArray_Y");
                sql.AppendLine("    ,a.UnitArray_X       as UnitArray_X");
                sql.AppendLine("    ,a.UnitArray_Y       as UnitArray_Y");
                sql.AppendLine(" FROM");
                sql.AppendLine("    HOLE_IMAGE_HISTORY              as       a");
                sql.AppendLine("    LEFT OUTER JOIN VMS_DEFECT_CODE_NAME       as       b");
                sql.AppendLine("        ON  a.DefectCode = b.ClassNo");
                sql.AppendLine(" WHERE");
                sql.AppendLine("       LotNo = @LotNo  ");
                sql.AppendLine("   AND Tool = @Tool  ");
                sql.AppendLine("   AND JobId = @JobId  ");
                sql.AppendLine("   AND Layer = @Layer  ");
                sql.AppendLine("   AND PanelNo = @PanelNo  ");
                sql.AppendLine("   AND HDate = @HDate  ");
                sql.AppendLine("   AND HTime = @HTime  ");
                sql.AppendLine(" ORDER BY");
                sql.AppendLine("    CONVERT(int,StripArray_X),CONVERT(int,StripArray_Y),CONVERT(int,UnitArray_X),CONVERT(int,UnitArray_Y)");

                result = selectList<HoleImageHistory>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public  VmsSettingInfo selectVmsSetting()
        {
            VmsSettingInfo result = null;

            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("     UseAI                       as flagUseAI");
                sql.AppendLine("    ,delayTime                as delayTime");
                sql.AppendLine("    ,pathDrillData            as pathDrillData");
                sql.AppendLine("    ,pathImage               as pathImage");
                sql.AppendLine("    ,pathTraining             as pathTraining");
                sql.AppendLine("    ,pathModelFile           as pathLatestModelFile");
                sql.AppendLine("    ,pathImageDownload        as pathImageDownload");
                sql.AppendLine("    ,pathExcelDownload          as pathExcelDownload");
                sql.AppendLine("    ,pathItsDownload          as pathItsDownload");
                sql.AppendLine("    ,nomalColor              as nomalColor");
                sql.AppendLine("    ,defectColor              as defectColor ");
                sql.AppendLine("    ,notDefectColor         as notDefectColor");
                sql.AppendLine("    ,manualKillColor        as manualKillColor");
                sql.AppendLine("    ,selectColor               as selectColor");
                sql.AppendLine("    ,defectUnitPass          as defectUnitPass");
                sql.AppendLine("    ,Unit1Defect1          as Unit1Defect1");
                sql.AppendLine("    ,pathSkipData          as pathSkipData");
                sql.AppendLine("    ,SkipDataColor          as SkipDataColor");
                sql.AppendLine("    ,OtherSideColor          as OtherSideColor");
                sql.AppendLine("    ,SkipDataType          as SkipDataType");
                sql.AppendLine(" FROM");
                sql.AppendLine("    VMS_SET");

                result = selectSingle<VmsSettingInfo>(sql.ToString());

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public Dictionary<int, ClassForClassification> selectClassCodeList()
        {
            Dictionary<int, ClassForClassification> result = null;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("        ClassNo          as classNo");
                sql.AppendLine("        ,ClassName     as className");
                sql.AppendLine("        ,ClassID          as classID");
                sql.AppendLine("        ,ClassType       as classType");
                sql.AppendLine("        ,ClassKey        as classKey");
                sql.AppendLine("        ,ClassUse        as classUse");
                sql.AppendLine(" FROM");
                sql.AppendLine("     VMS_DEFECT_CODE_NAME ");
                sql.AppendLine(" ORDER BY");
                sql.AppendLine("      ClassUse DESC");


                var dbResult = selectList<ClassForClassification>(sql.ToString());

                Dictionary<int, ClassForClassification> returnData = new Dictionary<int, ClassForClassification>();

                foreach (var resultItem in dbResult)
                {
                    returnData.Add(int.Parse(resultItem.classNo), resultItem);
                }

                result = returnData;
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateHoleImageHistoryClassCode(HoleImageHistory param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" UPDATE");
                sql.AppendLine("    HOLE_IMAGE_HISTORY");
                sql.AppendLine(" SET");
                sql.AppendLine("    DefectCode         = @defectCode");
                sql.AppendLine(" WHERE");
                sql.AppendLine("      HDate                = @HDate");
                sql.AppendLine("  AND HTime               = @HTime");
                sql.AppendLine("  AND HoleID               = @holeID");

                if (!string.IsNullOrEmpty(param.LotNo))
                {
                    sql.AppendLine("    AND LotNo                = @LotNo");
                }
                if (!string.IsNullOrEmpty(param.PanelNo))
                {
                    sql.AppendLine("    AND PanelNo             = @PanelNo");
                }
                if (!string.IsNullOrEmpty(param.Tool))
                {
                    sql.AppendLine("    AND Tool                   = @Tool");
                }
                if (!string.IsNullOrEmpty(param.Layer))
                {
                    sql.AppendLine("    AND Layer                 = @Layer");
                }

                DynamicParameters updateParam = new DynamicParameters();
                updateParam.Add("@HDate", param.HDate);
                updateParam.Add("@HTime", param.HTime);
                updateParam.Add("@holeID", param.holeID);
                updateParam.Add("@LotNo", param.LotNo);
                updateParam.Add("@PanelNo", param.PanelNo);
                updateParam.Add("@Tool", param.Tool);
                updateParam.Add("@Layer", param.Layer);
                updateParam.Add("@defectCode", param.defectCode);


                result = update(sql.ToString(), updateParam) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<ComMenuInfo> selectVmsMenu()
        {
            List<ComMenuInfo> result = null;

            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("     MenuId         as MenuId");
                sql.AppendLine("     , MenuNmKor    as MenuNmKor");
                sql.AppendLine("     , MenuNmEng    as MenuNmEng");
                sql.AppendLine("     , MenuAut      as MenuAut");
                sql.AppendLine("     , MenuLevel       as MenuLevel");
                sql.AppendLine("     , SortNo       as SortNo");
                sql.AppendLine("     , EventMethodNm as EventMethodNm");
                sql.AppendLine("     , ParentMenuId  as ParentMenuId");
                sql.AppendLine("     , UseYn        as UseYn");
                sql.AppendLine("     , RegDate      as RegDate");
                sql.AppendLine("     , RegUserID    as RegUserID");
                sql.AppendLine("     , RegUserName  as RegUserName");
                sql.AppendLine("     , UdtDate      as UdtDate");
                sql.AppendLine("     , UdtUserID    as UdtUserID");
                sql.AppendLine("     , UdtUserName  as UdtUserName");
                sql.AppendLine(" FROM");
                sql.AppendLine("    tbVmsMenuMst");
                sql.AppendLine(" ORDER BY ParentMenuId,MenuLevel,SortNo");

                result = selectList<ComMenuInfo>(sql.ToString());

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateHoleImageHistoryUnitPass(HoleImageHistory param)
        {
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" UPDATE");
                sql.AppendLine("    HOLE_IMAGE_HISTORY");
                sql.AppendLine(" SET");
                sql.AppendLine("    DefectCode         = @DefectCode ");
                sql.AppendLine(" WHERE");
                sql.AppendLine("      HDate               = @HDate");
                sql.AppendLine("  AND HTime               = @HTime");
                //sql.AppendLine("  AND Tool                = @Tool ");
                //sql.AppendLine("  AND Layer               = @Layer ");
                //sql.AppendLine("  AND LotNo               = @LotNo ");
                //sql.AppendLine("  AND PanelNo             = @PanelNo ");
                //sql.AppendLine("  AND JobId               = @JobId ");
                sql.AppendLine("  AND StripArray_X        = @StripArray_X");
                sql.AppendLine("  AND StripArray_Y        = @StripArray_Y");
                sql.AppendLine("  AND UnitArray_X         = @UnitArray_X");
                sql.AppendLine("  AND UnitArray_Y         = @UnitArray_Y");
                sql.AppendLine("  AND (DefectCode IS NULL or DefectCode = '') ");

                DynamicParameters updateParam = new DynamicParameters();
                updateParam.Add("@HDate", param.HDate);
                updateParam.Add("@HTime", param.HTime);
                //updateParam.Add("@Tool", param.Tool);
                //updateParam.Add("@Layer", param.Layer);
                //updateParam.Add("@LotNo", param.LotNo);
                //updateParam.Add("@PanelNo", param.PanelNo);
                //updateParam.Add("@JobId", param.JobId);
                updateParam.Add("@DefectCode", param.defectCode);
                updateParam.Add("@StripArray_X", param.StripArray_X);
                updateParam.Add("@StripArray_Y", param.StripArray_Y);
                updateParam.Add("@UnitArray_X", param.UnitArray_X);
                updateParam.Add("@UnitArray_Y", param.UnitArray_Y);

                update(sql.ToString(), updateParam);

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return true;
        }

        public bool updateHoleImageHistoryNotDefectAll(HoleImageHistory param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" UPDATE");
                sql.AppendLine("    HOLE_IMAGE_HISTORY");
                sql.AppendLine(" SET");
                sql.AppendLine("    DefectCode         = @DefectCode ");
                sql.AppendLine(" WHERE");
                sql.AppendLine("      HDate               = @HDate");
                sql.AppendLine("  AND HTime               = @HTime");
                //sql.AppendLine("  AND Tool                = @Tool ");
                //sql.AppendLine("  AND Layer               = @Layer ");
                //sql.AppendLine("  AND LotNo               = @LotNo ");
                //sql.AppendLine("  AND PanelNo             = @PanelNo ");
                //sql.AppendLine("  AND JobId               = @JobId ");
                sql.AppendLine("  AND (DefectCode IS NULL or DefectCode = '') ");

                DynamicParameters updateParam = new DynamicParameters();
                updateParam.Add("@HDate", param.HDate);
                updateParam.Add("@HTime", param.HTime);
                //updateParam.Add("@Tool", param.Tool);
                //updateParam.Add("@Layer", param.Layer);
                //updateParam.Add("@LotNo", param.LotNo);
                //updateParam.Add("@PanelNo", param.PanelNo);
                //updateParam.Add("@JobId", param.JobId);
                updateParam.Add("@DefectCode", param.defectCode);

                result = update(sql.ToString(), updateParam) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateHoleImageHistoryUnitPassCancel(HoleImageHistory param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" UPDATE");
                sql.AppendLine("    HOLE_IMAGE_HISTORY");
                sql.AppendLine(" SET");
                sql.AppendLine("    DefectCode         = '' ");
                sql.AppendLine(" WHERE");
                sql.AppendLine("      HDate               = @HDate");
                sql.AppendLine("  AND HTime               = @HTime");
                //sql.AppendLine("  AND Tool                = @Tool ");
                //sql.AppendLine("  AND Layer               = @Layer ");
                //sql.AppendLine("  AND LotNo               = @LotNo ");
                //sql.AppendLine("  AND PanelNo             = @PanelNo ");
                //sql.AppendLine("  AND JobId               = @JobId ");
                sql.AppendLine("  AND StripArray_X        = @StripArray_X");
                sql.AppendLine("  AND StripArray_Y        = @StripArray_Y");
                sql.AppendLine("  AND UnitArray_X         = @UnitArray_X");
                sql.AppendLine("  AND UnitArray_Y         = @UnitArray_Y");
                sql.AppendLine("  AND DefectCode IN (SELECT ClassNo FROM VMS_DEFECT_CODE_NAME WHERE ClassType = '40' ) ");

                DynamicParameters updateParam = new DynamicParameters();
                updateParam.Add("@HDate", param.HDate);
                updateParam.Add("@HTime", param.HTime);
                //updateParam.Add("@Tool", param.Tool);
                //updateParam.Add("@Layer", param.Layer);
                //updateParam.Add("@LotNo", param.LotNo);
                //updateParam.Add("@PanelNo", param.PanelNo);
                //updateParam.Add("@JobId", param.JobId);
                updateParam.Add("@StripArray_X", param.StripArray_X);
                updateParam.Add("@StripArray_Y", param.StripArray_Y);
                updateParam.Add("@UnitArray_X", param.UnitArray_X);
                updateParam.Add("@UnitArray_Y", param.UnitArray_Y);

                result = update(sql.ToString(), updateParam) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public string selectUnitNotDefectPassChk(HoleImageHistory param)
        {
            string result = null;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("     IIF(SUM(IIF(ClassType = '10', 1, 0)) = 0, IIF(SUM(IIF(ClassType = '40', 1, 0)) > 0, 'Y', 'N'), 'N') as DefectCnt ");
                sql.AppendLine("   FROM ");
                sql.AppendLine("     HOLE_IMAGE_HISTORY a ");
                sql.AppendLine("     LEFT OUTER JOIN VMS_DEFECT_CODE_NAME b ON a.DefectCode = b.ClassNo ");
                sql.AppendLine("  WHERE ");
                sql.AppendLine("         HDate = @HDate ");
                sql.AppendLine("     AND HTime = @HTime ");
                //sql.AppendLine("     AND Tool = @Tool ");
                //sql.AppendLine("     AND Layer = @Layer ");
                //sql.AppendLine("     AND LotNo = @LotNo ");
                //sql.AppendLine("     AND PanelNo = @PanelNo ");
                //sql.AppendLine("     AND JobId = @JobId ");
                sql.AppendLine("     AND StripArray_X = @StripArray_X ");
                sql.AppendLine("     AND StripArray_Y = @StripArray_Y ");
                sql.AppendLine("     AND UnitArray_X = @UnitArray_X ");
                sql.AppendLine("     AND UnitArray_Y = @UnitArray_Y ");

                DynamicParameters selectParam = new DynamicParameters();
                selectParam.Add("@HDate", param.HDate);
                selectParam.Add("@HTime", param.HTime);
                //selectParam.Add("@Tool", param.Tool);
                //selectParam.Add("@Layer", param.Layer);
                //selectParam.Add("@LotNo", param.LotNo);
                //selectParam.Add("@PanelNo", param.PanelNo);
                //selectParam.Add("@JobId", param.JobId);
                selectParam.Add("@StripArray_X", param.StripArray_X);
                selectParam.Add("@StripArray_Y", param.StripArray_Y);
                selectParam.Add("@UnitArray_X", param.UnitArray_X);
                selectParam.Add("@UnitArray_Y", param.UnitArray_Y);

                result = selectSingle<string>(sql.ToString(), selectParam);

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateHoleImageHistoryClassificationCancel(HoleImageHistory param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" UPDATE a");
                sql.AppendLine("    SET ");
                sql.AppendLine("     a.DefectCode = '' ");
                sql.AppendLine("   FROM ");
                sql.AppendLine("     HOLE_IMAGE_HISTORY a ");
                sql.AppendLine("     INNER JOIN VMS_DEFECT_CODE_NAME b ON a.DefectCode = b.ClassNo ");
                sql.AppendLine("  WHERE ");
                sql.AppendLine("        a.HDate = @HDate ");
                sql.AppendLine("    AND a.HTime = @HTime ");
                sql.AppendLine("    AND b.ClassType != '30' ");

                result = update(sql.ToString(), param) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<HoleImageHistory> selectPanelManualKillList(WorkInfoDtl param)
        {
            List<HoleImageHistory> result = new List<HoleImageHistory>();
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("     * ");
                sql.AppendLine("   FROM ");
                sql.AppendLine("     tbVmsPanelManualKill ");
                sql.AppendLine("  WHERE ");
                sql.AppendLine("         Tool = @Tool ");
                sql.AppendLine("     AND LotNo = @LotNo ");
                sql.AppendLine("     AND PanelNo = @PanelNo ");
                sql.AppendLine("     AND JobId = @JobId ");

                result = selectList<HoleImageHistory>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool deletePanelManualKillList(WorkInfoDtl param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" DELETE");
                sql.AppendLine("   FROM ");
                sql.AppendLine("     tbVmsPanelManualKill ");
                sql.AppendLine("  WHERE ");
                sql.AppendLine("         Tool = @Tool ");
                sql.AppendLine("     AND LotNo = @LotNo ");
                sql.AppendLine("     AND PanelNo = @PanelNo ");
                sql.AppendLine("     AND JobId = @JobId ");

                result = delete(sql.ToString(), param) > 0 ? true : false;
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateManualKillCancelHoleImageHistory(WorkInfoDtl param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" UPDATE a ");
                sql.AppendLine("    SET ");
                sql.AppendLine("     a.DefectCode = ''  ");
                sql.AppendLine("   FROM ");
                sql.AppendLine("     HOLE_IMAGE_HISTORY a ");
                sql.AppendLine("     LEFT OUTER JOIN tbVmsPanelManualKill b ON a.Tool = b.Tool ");
                sql.AppendLine("                                      AND a.LotNo = b.LotNo ");
                sql.AppendLine("                                      AND a.PanelNo = b.PanelNo ");
                sql.AppendLine("                                      AND a.JobId = b.JobId ");
                sql.AppendLine("                                      AND a.StripArray_X = b.StripArray_X ");
                sql.AppendLine("                                      AND a.StripArray_Y = b.StripArray_Y ");
                sql.AppendLine("                                      AND a.UnitArray_X = b.UnitArray_X ");
                sql.AppendLine("                                      AND a.UnitArray_Y = b.UnitArray_Y ");
                sql.AppendLine("     INNER JOIN VMS_DEFECT_CODE_NAME c ON a.DefectCode = c.ClassNo ");
                sql.AppendLine("  WHERE ");
                sql.AppendLine("        a.Tool = @Tool ");
                sql.AppendLine("    AND a.LotNo = @LotNo ");
                sql.AppendLine("    AND a.PanelNo = @PanelNo ");
                sql.AppendLine("    AND a.JobId = @JobId ");
                sql.AppendLine("    AND c.ClassType = '30' ");
                sql.AppendLine("    AND b.LotNo IS NULL ");

                result = update(sql.ToString(), param) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool insertPanelManualKill(HoleImageHistory param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" INSERT INTO");
                sql.AppendLine("     tbVmsPanelManualKill ");
                sql.AppendLine("     ( ");
                sql.AppendLine("       LotNo ");
                sql.AppendLine("     , PanelNo ");
                sql.AppendLine("     , Tool ");
                sql.AppendLine("     , JobId ");
                sql.AppendLine("     , StripArray_X ");
                sql.AppendLine("     , StripArray_Y ");
                sql.AppendLine("     , UnitArray_X ");
                sql.AppendLine("     , UnitArray_Y ");
                sql.AppendLine("     , regUserID ");
                sql.AppendLine("     , regUserName ");
                sql.AppendLine("     , udtUserID ");
                sql.AppendLine("     , udtUserName ");
                sql.AppendLine("     ) ");
                sql.AppendLine("  VALUES ");
                sql.AppendLine("     ( ");
                sql.AppendLine("       @LotNo ");
                sql.AppendLine("     , @PanelNo ");
                sql.AppendLine("     , @Tool ");
                sql.AppendLine("     , @JobId ");
                sql.AppendLine("     , @StripArray_X ");
                sql.AppendLine("     , @StripArray_Y ");
                sql.AppendLine("     , @UnitArray_X ");
                sql.AppendLine("     , @UnitArray_Y ");
                sql.AppendLine("     , @regUserID ");
                sql.AppendLine("     , @regUserName ");
                sql.AppendLine("     , @udtUserID ");
                sql.AppendLine("     , @udtUserName ");
                sql.AppendLine("     ) ");

                DynamicParameters insertParam = new DynamicParameters();
                insertParam.Add("@LotNo", param.LotNo);
                insertParam.Add("@PanelNo", param.PanelNo);
                insertParam.Add("@Tool", param.Tool);
                insertParam.Add("@JobId", param.JobId);
                insertParam.Add("@StripArray_X", param.StripArray_X);
                insertParam.Add("@StripArray_Y", param.StripArray_Y);
                insertParam.Add("@UnitArray_X", param.UnitArray_X);
                insertParam.Add("@UnitArray_Y", param.UnitArray_Y);
                insertParam.Add("@regUserID", param.UserID);
                insertParam.Add("@regUserName", param.UserName);
                insertParam.Add("@udtUserID", param.UserID);
                insertParam.Add("@udtUserName", param.UserName);

                result = insert(sql.ToString(), insertParam) > 0 ? true : false;
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateManualKillHoleImageHistory(WorkInfoDtl param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" UPDATE a ");
                sql.AppendLine("    SET ");
                sql.AppendLine("     a.DefectCode = (SELECT TOP 1 ClassNo FROM VMS_DEFECT_CODE_NAME WHERE ClassType = '30' AND ClassUse = 'True')  ");
                sql.AppendLine("   FROM ");
                sql.AppendLine("     HOLE_IMAGE_HISTORY a ");
                sql.AppendLine("     INNER JOIN tbVmsPanelManualKill b ON a.Tool = b.Tool ");
                sql.AppendLine("                                      AND a.LotNo = b.LotNo ");
                sql.AppendLine("                                      AND a.PanelNo = b.PanelNo ");
                sql.AppendLine("                                      AND a.JobId = b.JobId ");
                sql.AppendLine("                                      AND a.StripArray_X = b.StripArray_X ");
                sql.AppendLine("                                      AND a.StripArray_Y = b.StripArray_Y ");
                sql.AppendLine("                                      AND a.UnitArray_X = b.UnitArray_X ");
                sql.AppendLine("                                      AND a.UnitArray_Y = b.UnitArray_Y ");
                sql.AppendLine("  WHERE ");
                sql.AppendLine("        a.Tool = @Tool ");
                sql.AppendLine("    AND a.LotNo = @LotNo ");
                sql.AppendLine("    AND a.PanelNo = @PanelNo ");
                sql.AppendLine("    AND a.JobId = @JobId ");

                result = update(sql.ToString(), param) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public int chkClassCodeManualKill()
        {
            int result = 0;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine("    SELECT COUNT(*) as ChkCnt FROM VMS_DEFECT_CODE_NAME WHERE ClassType = '30' AND ClassUse = 'True' ");
                result = selectSingle<int>(sql.ToString());
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

    }
}
