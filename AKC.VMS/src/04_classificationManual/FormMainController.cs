using AKC.VMS.CommonData;
using AKC.VMS.src.common;
using AKC.VMS.src.service.impl;
using AKC.VMS.src.service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AKC.VMS.CommonData.Info;

namespace AKC.VMS.src.controller
{
    public class FormMainController
    {

        private FormMainService formMainService = new ComServiceAop<FormMainService>(typeof(FormMainService), new FormMainServiceImpl()).Create();

        public List<WorkInfoDtl> selectWorkInfoDtlList(WorkInfoMst param)
        {
            List<WorkInfoDtl> result;
            try
            {
                result = formMainService.selectWorkInfoDtlList(param);

                if (result == null)
                {
                    result = new List<WorkInfoDtl>();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }

        public Dictionary<string , object> selectWorkInfoDtl(WorkInfoDtl param)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            try
            {
                WorkInfoDtl workInfoDtl = formMainService.selectWorkInfoDtl(param);

                if (workInfoDtl == null)
                {
                    return null;
                }

                List<HoleImageHistory> HoleImageHistoryList = formMainService.selectHoleImageHistoryList(workInfoDtl);

                if (HoleImageHistoryList == null)
                {
                    HoleImageHistoryList = new List<HoleImageHistory>();
                }

                result.Add(nameof(workInfoDtl), workInfoDtl);

                result.Add(nameof(HoleImageHistoryList), HoleImageHistoryList);
            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }

        public VmsSettingInfo selectVmsSetting()
        {
            VmsSettingInfo result;
            try
            {
                result = formMainService.selectVmsSetting();

                if(result == null)
                {
                    result = new VmsSettingInfo();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }
        public Dictionary<int, ClassForClassification>  selectClassCodeList()
        {
            Dictionary<int, ClassForClassification> result = new Dictionary<int, ClassForClassification>();
            try
            {
                result = formMainService.selectClassCodeList();

                if (result == null)
                {
                    result = new Dictionary<int, ClassForClassification>();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }

        public bool updateHoleImageHistoryClassCode(HoleImageHistory param)
        {
            bool result = false;
            try
            {
                result = formMainService.updateHoleImageHistoryClassCode(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }

        public List<ComMenuInfo> selectVmsMenu()
        {
            List<ComMenuInfo> result = new List<ComMenuInfo>();
            try
            {
                result = formMainService.selectVmsMenu();

                if (result == null)
                {
                    result = new List<ComMenuInfo>();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }

        public bool updateHoleImageHistoryUnitPass(HoleImageHistory param)
        {
            bool result = false;
            try
            {
                result = formMainService.updateHoleImageHistoryUnitPass(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }

        public string selectUnitNotDefectPassCancelChk(HoleImageHistory param)
        {
            string result = null;

            try
            {
                result = formMainService.selectUnitNotDefectPassCancelChk(param);
            }
            catch (Exception ex)
            {
                return null;
            }

            return result;
        }

        public bool updateHoleImageHistoryNotDefectAll(HoleImageHistory param)
        {
            bool result = false;
            try
            {
                result = formMainService.updateHoleImageHistoryNotDefectAll(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }

        public bool updateHoleImageHistoryUnitPassCancel(HoleImageHistory param)
        {
            bool result = false;
            try
            {
                result = formMainService.updateHoleImageHistoryUnitPassCancel(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }

        public bool updateHoleImageHistoryClassificationCancel(HoleImageHistory param)
        {
            bool result = false;
            try
            {
                result = formMainService.updateHoleImageHistoryClassificationCancel(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }


        public List<HoleImageHistory> selectPanelManualKillList(WorkInfoDtl param)
        {
            List<HoleImageHistory> result;
            try
            {
                result = formMainService.selectPanelManualKillList(param);

                if (result == null)
                {
                    result = new List<HoleImageHistory>();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }

        public bool savePanelManualKillList(WorkInfoDtl param1, List<HoleImageHistory> param2)
        {
            bool result = false;
            try
            {
                result = formMainService.savePanelManualKillList(param1, param2);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }

    }
}
