using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.service
{
    interface FormMainService
    {
        List<WorkInfoDtl> selectWorkInfoDtlList(WorkInfoMst param);

        WorkInfoDtl selectWorkInfoDtl(WorkInfoDtl param);

        List<HoleImageHistory> selectHoleImageHistoryList(WorkInfoDtl param);

        VmsSettingInfo selectVmsSetting();
        Dictionary<int, ClassForClassification> selectClassCodeList();

        bool updateHoleImageHistoryClassCode(HoleImageHistory param);

        List<ComMenuInfo> selectVmsMenu();

        bool updateHoleImageHistoryUnitPass(HoleImageHistory param);

        string selectUnitNotDefectPassCancelChk(HoleImageHistory param);

        bool updateHoleImageHistoryNotDefectAll(HoleImageHistory param);

        bool updateHoleImageHistoryUnitPassCancel(HoleImageHistory param);

        bool updateHoleImageHistoryClassificationCancel(HoleImageHistory param);

        List<HoleImageHistory> selectPanelManualKillList(WorkInfoDtl param);

        bool savePanelManualKillList(WorkInfoDtl param1, List<HoleImageHistory> param2);


    }
}
