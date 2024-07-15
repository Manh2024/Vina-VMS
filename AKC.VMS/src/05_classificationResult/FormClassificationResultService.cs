using AKC.VMS.CommonData.Info;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.service
{
    internal interface FormClassificationResultService
    {
        List<ClassificationResultInfo> selectPanelResultList(ClassificationResultInfo param);

        ClassificationResultInfo selectPanelYeildInfo(ClassificationResultInfo param);

        List<KccReportInfo> selectKccReportList(ClassificationResultInfo param);

        List<string> selectKccItsDataList(ClassificationResultInfo param);

        List<ClassificationStatus> selectClassificationStatusList(ClassificationResultInfo param);
    }
}
