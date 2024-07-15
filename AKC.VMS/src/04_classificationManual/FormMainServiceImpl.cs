using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.mapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.service.impl
{
    internal class FormMainServiceImpl : FormMainService
    {
        FormMainMapper mapper = new FormMainMapper(ComGlobal.connectionString);

        public List<WorkInfoDtl> selectWorkInfoDtlList(WorkInfoMst param)
        {
            List<WorkInfoDtl> result = new List<WorkInfoDtl>();
            try
            {
                result = mapper.selectWorkInfoDtlList(param);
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
            try
            {
                result = mapper.selectWorkInfoDtl(param);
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
            try
            {
                mapper.updateManualKillHoleImageHistory(param);

                result = mapper.selectHoleImageHistoryList(param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public VmsSettingInfo selectVmsSetting()
        {
            VmsSettingInfo result = new VmsSettingInfo();
            try
            {
                result = mapper.selectVmsSetting();
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public Dictionary<int, ClassForClassification> selectClassCodeList()
        {
            Dictionary<int, ClassForClassification> result = new Dictionary<int, ClassForClassification>();
            try
            {
                result = mapper.selectClassCodeList();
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
            try
            {
                result = mapper.updateHoleImageHistoryClassCode(param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }


        public List<ComMenuInfo> selectVmsMenu()
        {
            List<ComMenuInfo> result = new List<ComMenuInfo>();
            try
            {
                result = mapper.selectVmsMenu();
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool updateHoleImageHistoryUnitPass(HoleImageHistory param)
        {
            bool result = false;
            try
            {
                result = mapper.updateHoleImageHistoryUnitPass(param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        public string selectUnitNotDefectPassCancelChk(HoleImageHistory param)
        {
            string result = null;
            try
            {
                result = mapper.selectUnitNotDefectPassChk(param);

                if (string.IsNullOrEmpty(result))
                {
                    throw new Exception("미불량 유닛 Pass처리 적용 여부 확인중 문제가 발생했습니다.");
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        public bool updateHoleImageHistoryNotDefectAll(HoleImageHistory param)
        {
            bool result = false;
            try
            {
                result = mapper.updateHoleImageHistoryNotDefectAll(param);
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
            try
            {
                result = mapper.updateHoleImageHistoryUnitPassCancel(param);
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
            try
            {
                result = mapper.updateHoleImageHistoryClassificationCancel(param);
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
            try
            {
                result = mapper.selectPanelManualKillList(param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        public bool savePanelManualKillList(WorkInfoDtl param1 , List<HoleImageHistory> param2)
        {
            try
            {
                int codeChkCnt = mapper.chkClassCodeManualKill();

                if (codeChkCnt == 0)
                {
                    throw new Exception("등록된 사용 가능한 ClassType Manual Kill Code가 없습니다.");
                }

                mapper.deletePanelManualKillList(param1);

                mapper.updateManualKillCancelHoleImageHistory(param1);

                for (int i = 0 ; i < param2.Count; i++)
                {
                    if (!mapper.insertPanelManualKill(param2[i]))
                    {
                        return false;
                    }
                }

                mapper.updateManualKillHoleImageHistory(param1);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return true;
        }
    }
}
