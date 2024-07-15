using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.common;
using Dapper;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace AKC.VMS.src.mapper
{
    public class FormClassificationResultMapper : ComDao
    {
        public FormClassificationResultMapper(string _connectionString) : base(_connectionString)
        {
        }
       
        public List<ClassificationResultInfo> selectPanelResultList(ClassificationResultInfo param)
        {
            List<ClassificationResultInfo> result = new List<ClassificationResultInfo>();
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" SELECT ");
                sql.AppendLine("     *");
                sql.AppendLine("    , IIF(TopInspectionEnd = 'NO' AND TopClassification = 'END', 'NO', TopClassification) as TopClassificationEnd");
                sql.AppendLine("    , IIF(BottomInspectionEnd = 'NO' AND BottomClassification = 'END', 'NO', BottomClassification) as BottomClassificationEnd");
                sql.AppendLine("FROM");
                sql.AppendLine("(SELECT");
                sql.AppendLine("      a.Tool as Tool");
                sql.AppendLine("    , a.LotNo as LotNo");
                sql.AppendLine("    , a.JobId as JobId");
                sql.AppendLine("    , a.PanelNo as PanelNo");
                sql.AppendLine("    , a.RecipeId as RecipeId");
                sql.AppendLine("    , a.TopLayer as TopLayer");
                sql.AppendLine("    , a.BottomLayer as BottomLayer");
                sql.AppendLine("    , a.UnitOKCount     as UnitOKCount");
                sql.AppendLine("    , a.StripOKCount    as StripOKCount");
                sql.AppendLine("    , a.PanelOKCount    as PanelOKCount");
                sql.AppendLine("    , IIF(tLayer.InspectResult = 'OK', 'END', 'NO') as TopInspectionEnd");
                sql.AppendLine("    , IIF(bLayer.InspectResult = 'OK', 'END', 'NO') as BottomInspectionEnd");
                sql.AppendLine("    , tLayer.HDate as TopLayerHDate");
                sql.AppendLine("    , tLayer.HTime as TopLayerHTime");
                sql.AppendLine("    , bLayer.HDate as BottomLayerHDate");
                sql.AppendLine("    , bLayer.HTime as BottomLayerHTime");
                sql.AppendLine("    , (SELECT IIF(COUNT(*) = ISNULL(SUM(IIF(ISNULL(DefectCode, '') != '', 1, 0)), 0), 'END', 'NO')    FROM HOLE_IMAGE_HISTORY WHERE HDate = tLayer.HDate AND HTime = tLayer.HTime) as TopClassification");
                sql.AppendLine("    , (SELECT IIF(COUNT(*) = ISNULL(SUM(IIF(ISNULL(DefectCode, '') != '', 1, 0)), 0), 'END', 'NO')    FROM HOLE_IMAGE_HISTORY WHERE HDate = bLayer.HDate AND HTime = bLayer.HTime) as BottomClassification");
                sql.AppendLine("  FROM");
                sql.AppendLine("       (SELECT");
                sql.AppendLine("              a.Model as Tool");
                sql.AppendLine("            , a.LotNo as LotNo");
                sql.AppendLine("            , a.JobId as JobId");
                sql.AppendLine("            , a.PanelNo as PanelNo");
                sql.AppendLine("            , b.TopLayer as TopLayer");
                sql.AppendLine("            , b.BottomLayer as BottomLayer");
                sql.AppendLine("            , b.RecipeId        as RecipeId ");
                sql.AppendLine("            , b.UnitOKCount     as UnitOKCount");
                sql.AppendLine("            , b.StripOKCount    as StripOKCount");
                sql.AppendLine("            , b.PanelOKCount    as PanelOKCount");
                sql.AppendLine("          FROM");
                sql.AppendLine("            IpuInspectResult a");
                sql.AppendLine("            LEFT OUTER JOIN McsRecipeInfo b ON a.JobId = b.JobId");
                sql.AppendLine("         WHERE");
                sql.AppendLine("               a.Model = @Tool");
                sql.AppendLine("           AND a.LotNo = @LotNo");
                sql.AppendLine("           AND a.JobId = @JobId");
                sql.AppendLine("       GROUP BY");
                sql.AppendLine("            a.Model, a.LotNo, a.JobId, a.PanelNo, b.TopLayer, b.BottomLayer , b.RecipeId , b.UnitOKCount , b.StripOKCount , b.PanelOKCount) a");
                sql.AppendLine("  LEFT OUTER JOIN");
                sql.AppendLine("  (SELECT");
                sql.AppendLine("         *");
                sql.AppendLine("     FROM");
                sql.AppendLine("     (SELECT");
                sql.AppendLine("          ROW_NUMBER() OVER (PARTITION BY  LotNo");
                sql.AppendLine("                                         , JobId");
                sql.AppendLine("                                        , Tool");
                sql.AppendLine("                                        , Layer");
                sql.AppendLine("                                         , PanelNo");
                sql.AppendLine("                             ORDER BY HDate DESC");
                sql.AppendLine("                             , HTime");
                sql.AppendLine("                             DESC) AS NUM");
                sql.AppendLine("          , *");
                sql.AppendLine("       FROM");
                sql.AppendLine("            (SELECT");
                sql.AppendLine("                   Model as Tool");
                sql.AppendLine("                 , LotNo as LotNo");
                sql.AppendLine("                 , JobId as JobId");
                sql.AppendLine("                 , Layer as Layer");
                sql.AppendLine("                 , PanelNo as PanelNo");
                sql.AppendLine("                 , Date as HDate");
                sql.AppendLine("                 , Time as HTime");
                sql.AppendLine("                 , IIF(SUM(IIF(ISNULL(Result, '') = 'OK', 1, 0)) = 3, 'OK', 'NG') as InspectResult");
                sql.AppendLine("               FROM");
                sql.AppendLine("                 IpuInspectResult");
                sql.AppendLine("              WHERE");
                sql.AppendLine("                    LotNo = @LotNo");
                sql.AppendLine("                AND Model = @Tool");
                sql.AppendLine("                AND JobId = @JobId");
                sql.AppendLine("                AND Layer = @TopLayer");
                sql.AppendLine("            GROUP BY");
                sql.AppendLine("                 Model, LotNo, JobId, Layer, PanelNo, Date, Time");
                sql.AppendLine("             ) a");
                sql.AppendLine("      WHERE");
                sql.AppendLine("        a.InspectResult = 'OK'");
                sql.AppendLine("     ) b");
                sql.AppendLine("   WHERE");
                sql.AppendLine("     NUM = 1");
                sql.AppendLine("   ) tLayer ON a.Tool = tLayer.Tool");
                sql.AppendLine("            AND a.LotNo = tLayer.LotNo");
                sql.AppendLine("            AND a.JobId = tLayer.JobId");
                sql.AppendLine("            AND a.PanelNo = tLayer.PanelNo");
                sql.AppendLine("            AND a.TopLayer = tLayer.Layer");
                sql.AppendLine(" LEFT OUTER JOIN");
                sql.AppendLine(" (SELECT");
                sql.AppendLine("        *");
                sql.AppendLine("    FROM");
                sql.AppendLine("    (SELECT");
                sql.AppendLine("         ROW_NUMBER() OVER(PARTITION BY  LotNo");
                sql.AppendLine("                                        , JobId");
                sql.AppendLine("                                        , Tool");
                sql.AppendLine("                                        , Layer");
                sql.AppendLine("                                        , PanelNo");
                sql.AppendLine("                            ORDER BY HDate DESC");
                sql.AppendLine("                            , HTime");
                sql.AppendLine("                            DESC) AS NUM");
                sql.AppendLine("         , *");
                sql.AppendLine("      FROM");
                sql.AppendLine("           (SELECT");
                sql.AppendLine("                  Model as Tool");
                sql.AppendLine("                , LotNo as LotNo");
                sql.AppendLine("                , JobId as JobId");
                sql.AppendLine("                , Layer as Layer");
                sql.AppendLine("                , PanelNo as PanelNo");
                sql.AppendLine("                , Date as HDate");
                sql.AppendLine("                , Time as HTime");
                sql.AppendLine("               , IIF(SUM(IIF(ISNULL(Result, '') = 'OK', 1, 0)) = 3, 'OK', 'NG') as InspectResult");
                sql.AppendLine("              FROM");
                sql.AppendLine("                IpuInspectResult");
                sql.AppendLine("             WHERE");
                sql.AppendLine("                   LotNo = @LotNo");
                sql.AppendLine("               AND Model = @Tool");
                sql.AppendLine("               AND JobId = @JobId");
                sql.AppendLine("               AND Layer = @BottomLayer");
                sql.AppendLine("           GROUP BY");
                sql.AppendLine("                Model, LotNo, JobId, Layer, PanelNo, Date, Time");
                sql.AppendLine("            ) a");
                sql.AppendLine("     WHERE");
                sql.AppendLine("        a.InspectResult = 'OK'");
                sql.AppendLine("     ) b");
                sql.AppendLine("   WHERE");
                sql.AppendLine("     NUM = 1");
                sql.AppendLine("   ) bLayer ON a.Tool = bLayer.Tool");
                sql.AppendLine("            AND a.LotNo = bLayer.LotNo");
                sql.AppendLine("            AND a.JobId = bLayer.JobId");
                sql.AppendLine("            AND a.PanelNo = bLayer.PanelNo");
                sql.AppendLine("            AND a.BottomLayer = bLayer.Layer");
                sql.AppendLine(" WHERE");
                sql.AppendLine("    tLayer.InspectResult = 'OK' or bLayer.InspectResult = 'OK'");
                sql.AppendLine(") outputSql ");

                result = selectList<ClassificationResultInfo>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public Dictionary<string, KccReportInfo> selectDefectClassCodeList()
        {
            Dictionary<string, KccReportInfo> result = null;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("        ClassNo          as ClassNo");
                sql.AppendLine("        ,ClassName     as ClassName");
                sql.AppendLine("        ,ClassID          as ClassID");
                sql.AppendLine("        ,ClassType       as ClassType");
                sql.AppendLine("        ,ClassKey        as ClassKey");
                sql.AppendLine("        ,ClassUse        as ClassUse");
                sql.AppendLine(" FROM");
                sql.AppendLine("     VMS_DEFECT_CODE_NAME ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("       ClassType = '10' ");
                sql.AppendLine("    OR ClassType = '30' ");


                var dbResult = selectList<KccReportInfo>(sql.ToString());

                Dictionary<string, KccReportInfo> returnData = new Dictionary<string, KccReportInfo>();

                foreach (var resultItem in dbResult)
                {
                    returnData.Add(resultItem.ClassNo, resultItem);
                }

                result = returnData;
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public ClassificationResultInfo selectTotUnitString(ClassificationResultInfo param)
        {
            ClassificationResultInfo result = new ClassificationResultInfo();
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" SELECT ");
                sql.AppendLine("    top 1 ");
                sql.AppendLine("  REPLACE(REPLACE(UnitXNum, '[', ''), ']', '') as UnitXNumString ");
                sql.AppendLine("  , REPLACE(REPLACE(UnitYNum, '[', ''), ']', '') as UnitYNumString ");
                sql.AppendLine(" FROM ");
                sql.AppendLine("     IpuRecipeList ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("     Model = @Tool ");
                result = selectSingle<ClassificationResultInfo>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public int selectDyingStatusUnitCnt(ClassificationResultInfo param)
        {
            int result = 0;
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" EXEC PROC_selectDyingStatusUnitCnt @LotNo,@JobId,@Tool ,@PanelNo,@UnitOKCount");

                result = callProcedureSingle<int>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public int selectDyingStatusStripCnt(ClassificationResultInfo param)
        {
            int result = 0;
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" EXEC PROC_selectDyingStatusStripCnt @LotNo,@JobId,@Tool ,@PanelNo,@UnitOKCount,@StripOKCount");

                result = callProcedureSingle<int>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public int selectDyingStatusPanelCnt(ClassificationResultInfo param)
        {
            int result = 0;
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" EXEC PROC_selectDyingStatusPanelCnt @LotNo,@JobId,@Tool ,@PanelNo,@UnitOKCount,@StripOKCount,@PanelOKCount");

                result = callProcedureSingle<int>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<ClassificationStatus> selectClassificationHoleDataList(ClassificationResultInfo param)
        {
            List<ClassificationStatus> result = new List<ClassificationStatus>();
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" EXEC PROC_selectClassificationHoleDataList @HDate,@HTime,@LotNo,@JobId,@Tool ,@PanelNo,@Layer");
                result = callProcedureList<ClassificationStatus>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<ClassificationStatus> selectClassificationStatusPanel(ClassificationResultInfo param)
        {
            List<ClassificationStatus> result = new List<ClassificationStatus>();
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" EXEC PROC_selectDefectStatusPanel @LotNo,@JobId,@Tool ,@PanelNo");

                result = callProcedureList<ClassificationStatus>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

    }
}
