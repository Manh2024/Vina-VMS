using AKC.VMS.CommonData.Info;
using AKC.VMS.src.common;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace AKC.VMS.src.mapper 
{
    public class FormSearchWorkInfoMapper : ComDao
    {
        public FormSearchWorkInfoMapper(string _connectionString) : base(_connectionString)
        {
        }

        public List<WorkInfoMst> selectWorkInfoList(WorkInfoMst param)
        {
            List<WorkInfoMst> result = new List<WorkInfoMst>();
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("     TOP 1000");
                sql.AppendLine("      a.Model as Tool");
                sql.AppendLine("    , a.LotNo as LotNo");
                sql.AppendLine("    , a.JobId as JobId");
                sql.AppendLine("    , b.RecipeId as RecipeId");
                sql.AppendLine("    , b.TopLayer as TopLayer");
                sql.AppendLine("    , b.BottomLayer as BottomLayer");
                sql.AppendLine("    , b.UnitOKCount as UnitOKCount");
                sql.AppendLine("    , b.StripOKCount as StripOKCount");
                sql.AppendLine("    , b.PanelOKCount as PanelOKCount");
                sql.AppendLine("    , MIN(a.Date) as Date");  // a.Date의 최소값 선택
                sql.AppendLine(" FROM");
                sql.AppendLine("    IpuInspectResult a");
                sql.AppendLine("    LEFT OUTER JOIN McsRecipeInfo b ON a.JobId = b.JobId");
                sql.AppendLine(" WHERE");
                sql.AppendLine("    1 = 1");

                if (!string.IsNullOrEmpty(param.LotNo))
                {
                    sql.AppendLine("    AND a.LotNo LIKE CONCAT('%',@LotNo,'%')");
                }
                if (!string.IsNullOrEmpty(param.Tool))
                {
                    sql.AppendLine("    AND a.Model = @Tool");
                }
                if (!string.IsNullOrEmpty(param.JobId))
                {
                    sql.AppendLine("    AND a.JobId = @JobId");
                }
                if (!string.IsNullOrEmpty(param.RecipeId))
                {
                    sql.AppendLine("    AND b.RecipeId = @RecipeId");
                }
                if (!string.IsNullOrEmpty(param.StartDate) && !string.IsNullOrEmpty(param.EndDate))
                {
                    sql.AppendLine("    AND a.Date BETWEEN @StartDate AND @EndDate");
                }
                sql.AppendLine(" GROUP BY");
                sql.AppendLine("    a.Model , a.LotNo , a.JobId , b.RecipeId , b.TopLayer ,b.BottomLayer , b.UnitOKCount , b.StripOKCount , b.PanelOKCount");

                result = selectList<WorkInfoMst>(sql.ToString(),param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<string> selectWorkInfoListDateAll(WorkInfoMst param)//2024.06.30 SHIN.JW 추출된 날짜 별로 ITS 임시 파일 검색
        {
            List<string> result = new List<string>();
            StringBuilder sql = new StringBuilder();
            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("     Date");
                sql.AppendLine(" FROM");
                sql.AppendLine("    IpuInspectResult");
                sql.AppendLine(" WHERE");
                sql.AppendLine("   LotNo = @LotNo");
                sql.AppendLine(" GROUP BY");
                sql.AppendLine("   Date");
                sql.AppendLine(" ORDER BY");
                sql.AppendLine("   Date");

                result = selectList<string>(sql.ToString(), param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }
    }
}
