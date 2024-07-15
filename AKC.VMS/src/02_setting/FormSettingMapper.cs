using AKC.VMS.CommonData;
using AKC.VMS.src.common;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.src.mapper
{
    internal class FormSettingMapper : ComDao
    {
        public FormSettingMapper(string _connectionString) : base(_connectionString)
        {
        }

        public Dictionary<int, ClassForClassification> selectClassCodeList()
        {
            Dictionary<int, ClassForClassification> result = null;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("        ClassNo          as classNo");
                sql.AppendLine("        ,ClassName       as className");
                sql.AppendLine("        ,ClassID         as classID");
                sql.AppendLine("        ,ClassType       as classType");
                sql.AppendLine("        ,ClassKey        as classKey");
                sql.AppendLine("        ,ClassUse        as classUse");
                sql.AppendLine("        ,'U'             as saveFlag");
                sql.AppendLine(" FROM");
                sql.AppendLine("     VMS_DEFECT_CODE_NAME ");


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

        public Dictionary<int, ClassForClassification> selectUseClassCodeList()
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
                sql.AppendLine(" WHERE");
                sql.AppendLine("      ClassUse = 'True'");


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

        public Dictionary<int, ClassForClassification> selectUseNotDefectClassCodeList()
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
                sql.AppendLine(" WHERE");
                sql.AppendLine("       ClassUse = 'True'");
                sql.AppendLine("   AND ClassType = '20'");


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

        public bool selectChkExistVmsSet()
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" SELECT");
                sql.AppendLine("     count(*)   ");
                sql.AppendLine(" FROM");
                sql.AppendLine("    VMS_SET");

                result = selectSingle<int>(sql.ToString()) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool insertVmsSetting(VmsSettingInfo param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" INSERT INTO");
                sql.AppendLine("    VMS_SET");
                sql.AppendLine(" ( ");
                sql.AppendLine("     UseAI ");
                sql.AppendLine("    ,delayTime ");
                sql.AppendLine("    ,pathDrillData ");
                sql.AppendLine("    ,pathImage ");
                sql.AppendLine("    ,pathTraining ");
                sql.AppendLine("    ,pathModelFile ");
                sql.AppendLine("    ,pathImageDownload ");
                sql.AppendLine("    ,pathExcelDownload ");
                sql.AppendLine("    ,nomalColor ");
                sql.AppendLine("    ,defectColor ");
                sql.AppendLine("    ,notDefectColor ");
                sql.AppendLine("    ,manualKillColor ");
                sql.AppendLine("    ,selectColor ");
                sql.AppendLine("    ,defectUnitPass ");
                sql.AppendLine("    ,Unit1Defect1");
                sql.AppendLine("    ,pathSkipData ");
                sql.AppendLine("    ,SkipDataColor ");
                sql.AppendLine("    ,OtherSideColor ");
                sql.AppendLine("    ,SkipDataType ");
                sql.AppendLine("  ) ");
                sql.AppendLine(" VALUES ");
                sql.AppendLine(" ( ");
                sql.AppendLine("     @UseAI ");
                sql.AppendLine("    ,@delayTime ");
                sql.AppendLine("    ,@pathDrillData ");
                sql.AppendLine("    ,@pathImage ");
                sql.AppendLine("    ,@pathTraining ");
                sql.AppendLine("    ,@pathModelFile ");
                sql.AppendLine("    ,@pathImageDownload ");
                sql.AppendLine("    ,@pathExcelDownload ");
                sql.AppendLine("    ,@pathItsDownload ");
                sql.AppendLine("    ,@nomalColor ");
                sql.AppendLine("    ,@defectColor ");
                sql.AppendLine("    ,@notDefectColor ");
                sql.AppendLine("    ,@manualKillColor ");
                sql.AppendLine("    ,@selectColor ");
                sql.AppendLine("    ,@defectUnitPass ");
                sql.AppendLine("    ,@Unit1Defect1");
                sql.AppendLine("    ,@pathSkipData ");
                sql.AppendLine("    ,@SkipDataColor ");
                sql.AppendLine("    ,@OtherSideColor ");
                sql.AppendLine("    ,@SkipDataType ");
                sql.AppendLine("  ) ");

                DynamicParameters insertParam = new DynamicParameters();
                insertParam.Add("@UseAI", param.flagUseAI);
                insertParam.Add("@delayTime", param.delayTime);
                insertParam.Add("@pathDrillData", param.pathDrillData);
                insertParam.Add("@pathImage", param.pathImage);
                insertParam.Add("@pathTraining", param.pathTraining);
                insertParam.Add("@pathModelFile", param.pathLatestModelFile);
                insertParam.Add("@pathImageDownload", param.pathImageDownload);
                insertParam.Add("@pathExcelDownload", param.pathExcelDownload);
                insertParam.Add("@pathItsDownload", param.pathItsDownload);
                insertParam.Add("@nomalColor", param.nomalColor);
                insertParam.Add("@defectColor", param.defectColor);
                insertParam.Add("@notDefectColor", param.notDefectColor);
                insertParam.Add("@manualKillColor", param.manualKillColor);
                insertParam.Add("@selectColor", param.selectColor);
                insertParam.Add("@defectUnitPass", param.defectUnitPass);
                insertParam.Add("@Unit1Defect1", param.Unit1defect1);
                insertParam.Add("@pathSkipData", param.pathSkipData);
                insertParam.Add("@SkipDataColor", param.SkipDataColor);
                insertParam.Add("@OtherSideColor", param.OtherSideColor);
                insertParam.Add("@SkipDataType", param.SkipDataType);

                result = insert(sql.ToString(), insertParam) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateVmsSetting(VmsSettingInfo param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {
                sql.AppendLine(" UPDATE");
                sql.AppendLine("    VMS_SET");
                sql.AppendLine(" SET");
                sql.AppendLine("     UseAI = @UseAI ");
                sql.AppendLine("    ,delayTime = @delayTime ");
                sql.AppendLine("    ,pathDrillData = @pathDrillData ");
                sql.AppendLine("    ,pathImage = @pathImage ");
                sql.AppendLine("    ,pathTraining = @pathTraining ");
                sql.AppendLine("    ,pathModelFile = @pathModelFile ");
                sql.AppendLine("    ,pathImageDownload = @pathImageDownload");
                sql.AppendLine("    ,pathExcelDownload = @pathExcelDownload");
                sql.AppendLine("    ,pathItsDownload = @pathItsDownload");
                sql.AppendLine("    ,defectUnitPass = @defectUnitPass");
                sql.AppendLine("    ,Unit1Defect1 = @Unit1Defect1");
                sql.AppendLine("    ,nomalColor = @nomalColor");
                sql.AppendLine("    ,defectColor = @defectColor");
                sql.AppendLine("    ,notDefectColor = @notDefectColor");
                sql.AppendLine("    ,selectColor = @selectColor");
                sql.AppendLine("    ,manualKillColor = @manualKillColor");
                sql.AppendLine("    ,pathSkipData = @pathSkipData");
                sql.AppendLine("    ,SkipDataColor = @SkipDataColor");
                sql.AppendLine("    ,OtherSideColor = @OtherSideColor");
                sql.AppendLine("    ,SkipDataType = @SkipDataType");

                DynamicParameters updateParam = new DynamicParameters();
                updateParam.Add("@UseAI", param.flagUseAI);
                updateParam.Add("@delayTime", param.delayTime);
                updateParam.Add("@pathDrillData", param.pathDrillData);
                updateParam.Add("@pathImage", param.pathImage);
                updateParam.Add("@pathTraining", param.pathTraining);
                updateParam.Add("@pathModelFile", param.pathLatestModelFile);
                updateParam.Add("@pathImageDownload", param.pathImageDownload);
                updateParam.Add("@pathExcelDownload", param.pathExcelDownload);
                updateParam.Add("@pathItsDownload", param.pathItsDownload);
                updateParam.Add("@nomalColor", param.nomalColor);
                updateParam.Add("@defectColor", param.defectColor);
                updateParam.Add("@notDefectColor", param.notDefectColor);
                updateParam.Add("@manualKillColor", param.manualKillColor);
                updateParam.Add("@selectColor", param.selectColor);
                updateParam.Add("@defectUnitPass", param.defectUnitPass);
                updateParam.Add("@Unit1Defect1", param.Unit1defect1);
                updateParam.Add("@pathSkipData", param.pathSkipData);
                updateParam.Add("@SkipDataColor", param.SkipDataColor);
                updateParam.Add("@OtherSideColor", param.OtherSideColor);
                updateParam.Add("@SkipDataType", param.SkipDataType);

                result = update(sql.ToString(), updateParam) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }



        public bool insertClassificationCd(ClassForClassification param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {

                sql.AppendLine(" INSERT INTO");
                sql.AppendLine("    VMS_DEFECT_CODE_NAME");
                sql.AppendLine(" ( ");
                sql.AppendLine("        ClassNo          ");
                sql.AppendLine("        ,ClassName     ");
                sql.AppendLine("        ,ClassID          ");
                sql.AppendLine("        ,ClassType");
                sql.AppendLine("        ,ClassKey        ");
                sql.AppendLine("        ,ClassUse        ");
                sql.AppendLine("  ) ");
                sql.AppendLine(" VALUES ");
                sql.AppendLine(" (");
                sql.AppendLine("     (SELECT CONVERT(NVARCHAR,ISNULL(MAX(CONVERT(INT,ClassNo)+1),1)) FROM VMS_DEFECT_CODE_NAME) ");
                sql.AppendLine("    ,@ClassName ");
                sql.AppendLine("    ,@ClassID ");
                sql.AppendLine("    ,@ClassType ");
                sql.AppendLine("    ,@ClassKey ");
                sql.AppendLine("    ,@ClassUse ");
                sql.AppendLine("  ) ");

                DynamicParameters insertParam = new DynamicParameters();
                insertParam.Add("@ClassNo", param.classNo);
                insertParam.Add("@ClassName", param.className);
                insertParam.Add("@ClassID", param.classID);
                insertParam.Add("@ClassType", param.classType);
                insertParam.Add("@ClassKey", param.classKey);
                insertParam.Add("@ClassUse", param.classUse);


                result = insert(sql.ToString(), insertParam) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateClassificationCdUseYn(ClassForClassification param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {

                sql.AppendLine(" UPDATE");
                sql.AppendLine("    VMS_DEFECT_CODE_NAME");
                sql.AppendLine(" SET");
                sql.AppendLine("        ClassUse       = @ClassUse");
                sql.AppendLine("        ,ClassKey       = IIF(@ClassUse = 'False','',ClassKey) ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("        ClassNo         = @ClassNo ");
 
                DynamicParameters updateParam = new DynamicParameters();
                updateParam.Add("@ClassNo", param.classNo);
                updateParam.Add("@ClassUse", param.classUse);


                result = update(sql.ToString(), updateParam) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateClassificationCdHotKey(ClassForClassification param)
        {
            bool result = false;
            StringBuilder sql = new StringBuilder();

            try
            {

                sql.AppendLine(" UPDATE");
                sql.AppendLine("    VMS_DEFECT_CODE_NAME");
                sql.AppendLine(" SET");
                sql.AppendLine("        ClassKey       = @ClassKey");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("        ClassNo         = @ClassNo ");

                DynamicParameters updateParam = new DynamicParameters();
                updateParam.Add("@ClassNo", param.classNo);
                updateParam.Add("@ClassKey", param.classKey);


                result = update(sql.ToString(), updateParam) > 0 ? true : false;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }


    }
}
