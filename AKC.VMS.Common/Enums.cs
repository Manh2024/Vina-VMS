using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.Common
{
    public enum UserLevel
    {
        Guest,
        Operator,
        Engineer,
        Maker,
        Developer
    }
    public enum Language
    {
        None,
        English,
        Vietnamese,
        Korean,
        Chinese
    }
    public enum DefectType
    {
        Defect = 10,
        NotDefect = 20,
        ManualKill = 30,
        PassDefect = 40
    }
    public enum AIModels
    {
        SuperResolution,
        Classification
    }
    public enum VmsVersion
    {
        VMS,
        TGV
    }
    public enum SkipDataType
    {
        KCC_P2,
        SS_SEB
    }
    public enum SubLayer
    {
        T,
        W,
        B
    }
}
