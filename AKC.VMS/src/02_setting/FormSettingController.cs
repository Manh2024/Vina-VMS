using AKC.VMS.CommonData;
using AKC.VMS.src.common;
using AKC.VMS.src.service;
using AKC.VMS.src.service.impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.controller
{
    public class FormSettingController
    {

        FormSettingService formSettingService = new ComServiceAop<FormSettingService>(typeof(FormSettingService), new FormSettingServiceImpl()).Create();

        public Dictionary<int, ClassForClassification> selectClassCodeList()
        {
            Dictionary<int, ClassForClassification> result = new Dictionary<int, ClassForClassification>();
            try
            {
                result = formSettingService.selectClassCodeList();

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

        public Dictionary<int, ClassForClassification> selectUseClassCodeList()
        {
            Dictionary<int, ClassForClassification> result = new Dictionary<int, ClassForClassification>();
            try
            {
                result = formSettingService.selectUseClassCodeList();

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

        public Dictionary<int, ClassForClassification> selectUseNotDefectClassCodeList()
        {
            Dictionary<int, ClassForClassification> result = new Dictionary<int, ClassForClassification>();
            try
            {
                result = formSettingService.selectUseNotDefectClassCodeList();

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

        public bool saveVmsSetting(VmsSettingInfo param)
        {
            bool result = false;
            try
            {
                result = formSettingService.saveVmsSetting(param);
            }
            catch(Exception ex)
            {
                return false;
            }

            return result;
        }

        public bool saveDefectCodeList(List<ClassForClassification> param)
        {
            bool result = false;
            try
            {
                result = formSettingService.saveDefectCodeList(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }

        public bool updateClassificationCdHotKeyList(List<ClassForClassification> param)
        {
            bool result = false;
            try
            {
                result = formSettingService.updateClassificationCdHotKeyList(param);
            }
            catch (Exception ex)
            {
                return false;
            }

            return result;
        }
    }
}
