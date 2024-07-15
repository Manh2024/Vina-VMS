using AKC.VMS.CommonData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.service
{
    interface FormSettingService
    {

        Dictionary<int, ClassForClassification> selectClassCodeList();

        Dictionary<int, ClassForClassification> selectUseClassCodeList();

        Dictionary<int, ClassForClassification> selectUseNotDefectClassCodeList();

        bool saveVmsSetting(VmsSettingInfo param);

        bool saveDefectCodeList(List<ClassForClassification> param);

        bool updateClassificationCdHotKeyList(List<ClassForClassification> param);
    }
}
