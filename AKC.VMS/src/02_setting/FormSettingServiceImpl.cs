using AKC.VMS.CommonData;
using AKC.VMS.src.controller;
using AKC.VMS.src.mapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.service.impl
{
    public class FormSettingServiceImpl : FormSettingService
    {

        FormSettingMapper mapper = new FormSettingMapper(ComGlobal.connectionString);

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

        public Dictionary<int, ClassForClassification> selectUseClassCodeList()
        {
            Dictionary<int, ClassForClassification> result = new Dictionary<int, ClassForClassification>();
            try
            {
                result = mapper.selectUseClassCodeList();
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public Dictionary<int, ClassForClassification> selectUseNotDefectClassCodeList()
        {
            Dictionary<int, ClassForClassification> result = new Dictionary<int, ClassForClassification>();
            try
            {
                result = mapper.selectUseNotDefectClassCodeList();
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool saveVmsSetting(VmsSettingInfo param)
        {
            bool result = false;
            try
            {
                if (mapper.selectChkExistVmsSet())
                {
                    result = mapper.updateVmsSetting(param);
                }
                else
                {
                    result = mapper.insertVmsSetting(param);
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public bool saveDefectCodeList(List<ClassForClassification> param)
        {
            bool result = false;
            try
            {
                foreach(var saveData in param)
                {
                    if ("U".Equals(saveData.saveFlag))
                    {
                        result = mapper.updateClassificationCdUseYn(saveData);
                    }
                    else
                    {
                        result = mapper.insertClassificationCd(saveData);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }

        public bool updateClassificationCdHotKeyList(List<ClassForClassification> param)
        {
            bool result = false;
            try
            {
                foreach (var saveData in param)
                {
                     result = mapper.updateClassificationCdHotKey(saveData);
                }
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
            return result;
        }
    }
}
