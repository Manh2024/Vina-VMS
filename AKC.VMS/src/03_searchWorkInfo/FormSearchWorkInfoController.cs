using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.common;
using AKC.VMS.src.service;
using AKC.VMS.src.service.impl;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.controller
{
    public class FormSearchWorkInfoController
    {
        FormSearchWorkInfoService formSearchService = new ComServiceAop<FormSearchWorkInfoService>(typeof(FormSearchWorkInfoService), new FormSearchWorkInfoServiceImpl()).Create();

        public List<WorkInfoMst> selectWorkInfoList(WorkInfoMst param)
        {
            List<WorkInfoMst> result = new List<WorkInfoMst>();
            try
            {
                result = formSearchService.selectWorkInfoList(param);

                if (result == null)
                {
                    result = new List<WorkInfoMst>();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }

        public List<string> selectWorkInfoListDateAll(WorkInfoMst param)
        {
            List<string> result = new List<string>();
            try
            {
                result = formSearchService.selectWorkInfoListDateAll(param);

                if (result == null)
                {
                    result = new List<string>();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }
    }
}
