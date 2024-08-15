using AKC.VMS.Common;
using AKC.VMS.Common.DataBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace AKC.VMS.UserControls
{
    public partial class ucAiModels : UserControl
    {
        public ucAiModels()
        {
            InitializeComponent();
        }

        public bool Save()
        {
            ProgramSetting curSettingPath = new ProgramSetting(CommonData.ProgSetting)
            {
                UseAIForSR = chkbUseAiSR.Checked,
                UseAIForClassification = chkbUseAiClassif.Checked,
            };
            var result = DbMethod.UpdateProgSetting(curSettingPath);
            if (result)
                CommonData.ProgSetting = curSettingPath;
            return result;
        }

        private void uc_AiModels_Load(object sender, EventArgs e)
        {
            chkbUseAiSR.Checked = CommonData.ProgSetting.UseAIForSR;
            chkbUseAiClassif.Checked = CommonData.ProgSetting.UseAIForClassification;
        }
    }
}
