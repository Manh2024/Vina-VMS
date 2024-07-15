using AKC.VMS.CommonData.Info;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.service
{
    interface FormSearchWorkInfoService
    {
        List<WorkInfoMst> selectWorkInfoList(WorkInfoMst param);

        List<string> selectWorkInfoListDateAll(WorkInfoMst param);
    }
}
