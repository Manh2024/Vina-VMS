using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.mapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.service.impl
{
    internal class FormSearchWorkInfoServiceImpl : FormSearchWorkInfoService
    {
        FormSearchWorkInfoMapper mapper = new FormSearchWorkInfoMapper(ComGlobal.connectionString);

        public List<WorkInfoMst> selectWorkInfoList(WorkInfoMst param)
        {
            List<WorkInfoMst> result = new List<WorkInfoMst>();
            try
            {
                result = mapper.selectWorkInfoList(param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<string> selectWorkInfoListDateAll(WorkInfoMst param)
        {
            List<string> result = new List<string>();
            try
            {
                result = mapper.selectWorkInfoListDateAll(param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }
    }
}
