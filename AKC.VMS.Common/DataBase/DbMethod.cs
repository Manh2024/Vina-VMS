using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.Common.DataBase
{
    public class DbMethod
    {
        public static bool UpdateDefectCodeAll(DataTable tbHoleHistory, ParamsValue param)
        {
            //delete first
            //string holeIDsUpdate = string.Join(",", tbHoleHistory.AsEnumerable().Select(r => "'" + r[CommonData.ColsNameTable.TbHoleNG.HoleID].NullString() + "'"));

            //string queryDelete = $"DELETE HOLE_IMAGE_HISTORY WHERE HDate = '{param.Date}'\r\n AND HTime = '{param.Time}'\r\n AND HoleID in ({holeIDsUpdate})";

            StringBuilder sql = new StringBuilder();
            sql.AppendLine($"DELETE HOLE_IMAGE_HISTORY");
            sql.AppendLine($"   WHERE HDate = '{param.Date}'");
            sql.AppendLine($"     AND HTime = '{param.Time}'");
            if (CommonData.ProgSetting.Version == VmsVersion.TGV)
            {
                if (param.SubLayer == SubLayer.T)
                    sql.AppendLine($"           AND OSize is not null AND OSize != 'NA' AND OSize != ''  ");
                else if (param.SubLayer == SubLayer.B)
                    sql.AppendLine($"           AND ISize is not null AND ISize != 'NA' AND ISize != '' ");
                else if (param.SubLayer == SubLayer.W)
                    sql.AppendLine($"           AND WSize is not null AND WSize != 'NA' AND WSize != '' ");
            }
            string queryDelete = sql.ToString();

            var count = DbExecute.ExecuteNonQuery(queryDelete);
            var result = count >= 0;

            if (result)
            {
                result = DbExecute.BulkCopy(tbHoleHistory, "HOLE_IMAGE_HISTORY");
            }

            return result;
        }
        public static DataTable LoadTableSetting()
        {
            string query =
                @"SELECT TOP 1 *FROM VMS_SET";
            return DbExecute.ExcuteQueryTable(query);
        }

        public static DataTable LoadTableLangData()
        {
            string query =
                @"SELECT [Code] 'Code'
                    ,[English]
                    ,[Vietnamese]
                    ,[Korean]
                    ,[Chinese]
                FROM VmsTranslation";

            var tb = DbExecute.ExcuteQueryTable(query);
            return tb;
        }
        public static bool InsertUser(UserInfo userInfo)
        {
            string query = DbQuery.GetInsertUser(userInfo);
            return DbExecute.ExecuteNonQuery(query) >= 0;
        }
        public static bool UpdateUserInfo(UserInfo userInfo)
        {
            string query = DbQuery.GetUpdateUserInfo(userInfo);
            return DbExecute.ExecuteNonQuery(query) >= 0;
        }
        public static DataTable LoadUserByUserID(string userID)
        {
            string query = $"select *from Employee where UserID = '{userID}'";
            return DbExecute.ExcuteQueryTable(query);
        }
        public static bool IsUserExist(string userID)
        {
            string query = $"select 1 from Employee where UserID = '{userID}'";
            var aaa = DbExecute.ExecuteScalar(query);

            return aaa != null;
        }
        public static bool IsUserExist(string userID, string pw)
        {
            string query = $"select 1 from Employee where UserID = '{userID}' and UserPW = '{pw}'";
            var aaa = DbExecute.ExecuteScalar(query);

            return aaa != null;
        }
        public static bool IsAllSampleType(ParamsValue param)
        {
            var layer = CommonData.IsTopLayer ? param.TopLayer : param.BottomLayer;
            string query = $"select top 1 * from McsLotInfo where JobId = '{param.JobID}' and RecipeId = '{param.RecipeID}' and LotNo = '{param.LotID}' and LayerName = '{layer}' order by Id desc";

            var tb = DbExecute.ExcuteQueryTable(query);

            if (tb.IsNullOrEmpty()) 
                return false;

            var row = tb.Rows[0];
            var isAll = (bool)row["IsAll"];

            return isAll;
        }
        public  static DataTable GetMcsPanelInfoLatest(ParamsValue param)
        {
            var side = CommonData.IsTopLayer ? "T" : "B";
            var layer = CommonData.IsTopLayer ? param.TopLayer : param.BottomLayer;
            string query = $"select top 1 * from McsPanelInfo where Side = '{side}' and RecipeName = '{param.RecipeID}' and LayerName = '{layer}' order by Date desc, Time desc";
            return DbExecute.ExcuteQueryTable(query);
        }
        public static bool UpdateProgSetting(string paramName, string value)
        {
            string query = $"update vms_set set {paramName} = '{value}'";
            return DbExecute.ExecuteNonQuery(query) >= 0;
        }

        public static bool UpdateProgSetting(ProgramSetting setting)
        {
            string query = DbQuery.GetUpdateProgSetting(setting);
            return DbExecute.ExecuteNonQuery(query) >= 0;
        }

        public static DataTable LoadTableWorkSearch(ParamsValue param)
        {
            string query = DbQuery.GetWorkSearch(param);
            return DbExecute.ExcuteQueryTable(query);
        }
        public static DataSet LoadDataSetWorkInfoDetail(ParamsValue param)
        {
            string queryTop = DbQuery.GetWorkInfoDetail(param, true);
            string queryBtm = DbQuery.GetWorkInfoDetail(param, false);
            string query = queryTop + queryBtm;
            return DbExecute.ExcuteQueryDataSet(query);
        }
        public static DataTable LoadTableWorkInfoDetail(ParamsValue param, bool isTopLayer)
        {
            string query = DbQuery.GetWorkInfoDetail(param, isTopLayer);
            return DbExecute.ExcuteQueryTable(query);
        }
        public static DataTable LoadTableHoleNGInfo(ParamsValue param, bool isTopLayer)
        {
            //string queryUpdateManualKill = DbQuery.GetUpdateManualKillToHoleHistory(param, isTopLayer);
            //string queryGetHoles = DbQuery.GetHoleNGInfo(param, isTopLayer);

            //string query = queryUpdateManualKill + queryGetHoles;

            string query = DbQuery.GetHoleNGInfo(param, isTopLayer);
            return DbExecute.ExcuteQueryTable(query);
        }
        public static DataTable LoadTableDefectCode()
        {
            string query =
@"SELECT [ClassNo]
      ,[ClassID]
      ,[ClassName]
      ,[ClassType]
      ,[ClassKey]
      ,[ClassUse]
  FROM VMS_DEFECT_CODE_NAME
  ORDER BY ClassType, ClassNo";
            return DbExecute.ExcuteQueryTable(query);
        }
        public static bool UpdateDefectCodeSetting(string code, string defectID, string defectName, string defectType, string hotKey, string use)
        {
            string query = DbQuery.GetUpdateDefectCodeSetting(code, defectID, defectName, defectType, hotKey, use);
            return DbExecute.ExecuteNonQuery(query) >= 0;
        }
        public static bool UpdateHoleDefectCode(string date, string time, string holeID, string defectCode)
        {
            string query = string.Format(
@"UPDATE HOLE_IMAGE_HISTORY
    SET DefectCode = '{0}'
  WHERE   HDate = '{1}'
	AND HTime = '{2}'
	AND HoleID = '{3}'", defectCode, date, time, holeID);
            return DbExecute.ExecuteNonQuery(query) >= 0;
        }
        public static bool UpdateHoleDefectCode(ParamsValue param, DataRow rowTbHoleNG, string defectCode)
        {
            var col = CommonData.ColsNameTable.TbHoleNG;
            return UpdateHoleDefectCode(param.Date, param.Time, rowTbHoleNG[col.HoleID].NullString(), defectCode);
        }
        public static bool UpdateHolesDefectPass(ParamsValue param, DataRow rowTbHoleNG, string codePassDefect)
        {
            var col = CommonData.ColsNameTable.TbHoleNG;
            string stripX = rowTbHoleNG[col.StripArray_X].NullString();
            string stripY = rowTbHoleNG[col.StripArray_Y].NullString();
            string unitX = rowTbHoleNG[col.UnitArray_X].NullString();
            string unitY = rowTbHoleNG[col.UnitArray_Y].NullString();
            string query = DbQuery.GetUpdateHolesDefectPass(param, stripX, stripY, unitX, unitY, codePassDefect);

            return DbExecute.ExecuteNonQuery(query) >= 0;
        }
        public static bool UpdateClearAllDefectCode(ParamsValue param)
        {
            string query = DbQuery.GetUpdateClearAllDefectCode(param);

            return DbExecute.ExecuteNonQuery(query) >= 0;
        }
        public static bool UpdatePassDefectCancel(ParamsValue param, DataRow rowTbHoleNG)
        {
            var col = CommonData.ColsNameTable.TbHoleNG;
            string stripX = rowTbHoleNG[col.StripArray_X].NullString();
            string stripY = rowTbHoleNG[col.StripArray_Y].NullString();
            string unitX = rowTbHoleNG[col.UnitArray_X].NullString();
            string unitY = rowTbHoleNG[col.UnitArray_Y].NullString();
            string query = DbQuery.GetUpdatePassDefectCancel(param, stripX, stripY, unitX, unitY);

            return DbExecute.ExecuteNonQuery(query) >= 0;
        }
        public static bool UpdateNotDefectAll(ParamsValue param, string notDefectCode)
        {
            string query = DbQuery.GetUpdateNotDefectAll(param, notDefectCode);

            return DbExecute.ExecuteNonQuery(query) >= 0;
        }
        public static DataTable LoadTableUnitManualKill(ParamsValue param)
        {
            string query = DbQuery.GetUnitManualKill(param);

            return DbExecute.ExcuteQueryTable(query);
        }
        public static bool UpdateUnitsManualKill(ParamsValue param, DataTable tbUnitsManualKill)
        {
            string queryDeleteManualKill = DbQuery.GetDeleteUnitManualKill(param);
            var result = DbExecute.ExecuteNonQuery(queryDeleteManualKill) >= 0;

            if (result)
            {
                result = DbExecute.BulkCopy(tbUnitsManualKill, "tbVmsPanelManualKill");
            }

            return result;
        }
        public static DataTable GetPanelClassByLotNo(string LotNo,string Tool,string Date)
        {
            string query = DbQuery.GetPanelClassByLotNo(LotNo,Tool,Date);
            return DbExecute.ExcuteQueryTable(query);
        }
        
        // Mapping Defect Class Code
        public static DataTable LoadTableMappingDefectClassCode()
        {
            string query =
            @"SELECT [DefectClass]
                  ,[DefectCode]
              FROM VmsMappingDefectClassCode";

            return DbExecute.ExcuteQueryTable(query);
        }
        public static bool UpdateMappingDefectClassCode(string defectClass, string defectCode)
        {
            string queryUpdate =
                $"UPDATE VmsMappingDefectClassCode \r\n" +
                $"	SET DefectCode = '{defectCode}'\r\n" +
                $"WHERE DefectClass = '{defectClass}'";

            return DbExecute.ExecuteNonQuery(queryUpdate) >= 0;
        }
        public static bool DeleteMappingDefectClassCode(string defectClass) 
        {
            string queryDelete = 
                $"DELETE VmsMappingDefectClassCode \r\n" +
                $"WHERE DefectClass = '{defectClass}'";

            return DbExecute.ExecuteNonQuery(queryDelete) >= 0;
        }
        public static bool InsertMappingDefectClassCode(string defectClass, string defectCode)
        {
            string queryInsert;
            if (defectCode == null)
            {
                queryInsert =
                $"INSERT INTO VmsMappingDefectClassCode (DefectClass, DefectCode) \r\n" +
                $"VALUES ('{defectClass}', null)";
            }
            else
                queryInsert =
                $"INSERT INTO VmsMappingDefectClassCode (DefectClass, DefectCode) \r\n" +
                $"VALUES ('{defectClass}', '{defectCode}')";

            return DbExecute.ExecuteNonQuery(queryInsert) >= 0;
        }
        
        // Classification Result
        public static DataTable LoadTableClassificatedSearchLotID(ParamsValue param, string Version)
        {
            string query = DbQuery.GetClassificatedSearchLotID(param, Version);
            return DbExecute.ExcuteQueryTable(query);
        }
        public static DataTable InsertIntoClassification_Result(ParamsValue param, string Version, string SubLayers)
        {
            string query = DbQuery.InsertIntoClassification_Result(param, Version, SubLayers);
            return DbExecute.ExcuteQueryTable(query);
        }
        public static DataTable GetPanelByLotClassificated(string LotNo, string Tool, string JobID, string Version)
        {
            string query = DbQuery.GetPanelByLotNoClassificated(LotNo, Tool, JobID, Version);
            return DbExecute.ExcuteQueryTable(query);
        }
        public static DataTable CheckClassificatedExist(ParamsValue param, bool ckTopBotEnd, string Version)
        {
            var panelNo = param.IsRemoveMinusPanelNo ? param.PanelNo.Replace("-", "") : param.PanelNo;
            string query = DbQuery.CheckClassificatedByLotNo(param.LotID, param.Tool, panelNo,
                                                             param.Date, param.TopLayer, param.BottomLayer,
                                                             param.JobID, ckTopBotEnd, Version);
            return DbExecute.ExcuteQueryTable(query);
        }
        public static DataTable UpdateIntoClassification_Result(ParamsValue param, string Version, string SubLayers)
        {
            var panelNo = param.IsRemoveMinusPanelNo ? param.PanelNo.Replace("-", "") : param.PanelNo;
            string query = DbQuery.UpdateIntoClassification_Result(param.LotID, param.Tool, panelNo,
                                                                   param.Date, param.BottomLayer, param.TopLayer,
                                                                   param.JobID, Version, SubLayers);
            return DbExecute.ExcuteQueryTable(query);
        }
        public static DataTable ClearClassificationResult(ParamsValue param, bool isTopBotEnd, string Version)
        {
            var panelNo = param.IsRemoveMinusPanelNo ? param.PanelNo.Replace("-", "") : param.PanelNo;
            string query = DbQuery.ClearClassification_Result(param.LotID, param.Tool, panelNo,
                                                              param.Date, param.BottomLayer, param.TopLayer,
                                                              param.JobID, isTopBotEnd, Version);
            return DbExecute.ExcuteQueryTable(query);
        }
        
        public static DataTable JoinMapingDefectCode()
        {
            string query = DbQuery.JoinMappingDefect();
            return DbExecute.ExcuteQueryTable(query);
        }
        public static bool BulkCopy(DataTable src, string desTableName)
        {
            return DbExecute.BulkCopy(src, desTableName);
        }

        // Create & Check Exist Table/Column
        public static bool CheckUpdateTable(string tableName, string[] strArrayColumn, string strPrimaryKeys = "")
        {
            string query = DbQuery.CheckExistTable(tableName, strArrayColumn, strPrimaryKeys);
            return DbExecute.ExecuteNonQueryReturnIsSuccess(query);
        }
        public static bool CheckUpdateColumn(string tableName, string[] strArrayColumn)
        {
            try
            {
                bool result = true;
                for (int i = 0; i < strArrayColumn.Length; i++)
                {
                    string[] strColumnInfo = strArrayColumn[i].Split('$');
                    int LengthInfo = strColumnInfo.Length;
                    string columnName = strColumnInfo[0];
                    string dataType = strColumnInfo[1];
                    string allowNull = "";
                    string defaultValue = "";
                    if (LengthInfo > 2) { allowNull = strColumnInfo[2]; }
                    if (LengthInfo > 3) { defaultValue = strColumnInfo[3]; }

                    string query = DbQuery.CheckExistColumn(tableName, columnName, dataType, allowNull, defaultValue);
                    result &= DbExecute.ExecuteNonQueryReturnIsSuccess(query);
                }
                return result;
            }
            catch
            {
                return false;
            }
        }
    }
}
