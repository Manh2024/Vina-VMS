using AKC.VMS.Common;
using AKC.VMS.Common.DataBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.UserControls
{
    public partial class ucSettingProgram : UserControl
    {
        public ucSettingProgram()
        {
            InitializeComponent();
            cbSkipDataType.Items.AddRange(Enum.GetNames(typeof(SkipDataType)));
            cbVersion.Items.AddRange(Enum.GetNames(typeof(VmsVersion)));

            this.Load += UcSettingProgram_Load;
            toolTip1.SetToolTip(this.chkbDefectUnitPass, "MSG_INFO_001".Translate());
            toolTip1.SetToolTip(this.chkbUnit1Defect1, "MSG_INFO_002".Translate());
        }

        private void UcSettingProgram_Load(object sender, EventArgs e)
        {
            cbSkipDataType.SelectedIndex = (int)CommonData.ProgSetting.SkipDataType;
            cbVersion.SelectedIndex = (int)CommonData.ProgSetting.Version;
            chkbDefectUnitPass.Checked = CommonData.ProgSetting.DefectUnitPass;
            chkbUnit1Defect1.Checked = CommonData.ProgSetting.Unit1Defect1;
            cbNomalColor.SelectedItem = CommonData.ProgSetting.NormalColor.Name;
            cbDefectColor.SelectedItem = CommonData.ProgSetting.DefectColor.Name;
            cbNotDefectColor.SelectedItem = CommonData.ProgSetting.NotDefectColor.Name;
            cbManualKillColor.SelectedItem = CommonData.ProgSetting.ManualKillColor.Name;
            cbSelectColor.SelectedItem = CommonData.ProgSetting.SelectColor.Name;
            cbSkipDataColor.SelectedItem = CommonData.ProgSetting.SkipDataColor.Name;
            cbOtherSideColor.SelectedItem = CommonData.ProgSetting.OtherSideColor.Name;
            
        }
        public bool Save()
        {
            ProgramSetting curSettingPath = new ProgramSetting(CommonData.ProgSetting)
            {
                SkipDataType = (SkipDataType)cbSkipDataType.SelectedIndex,
                Version = (VmsVersion)cbVersion.SelectedIndex,
                DefectUnitPass = chkbDefectUnitPass.Checked,
                Unit1Defect1 = chkbUnit1Defect1.Checked,
                NormalColor = Color.FromName(cbNomalColor.Text),
                DefectColor = Color.FromName(cbDefectColor.Text),
                NotDefectColor = Color.FromName(cbNotDefectColor.Text),
                ManualKillColor = Color.FromName(cbManualKillColor.Text),
                SelectColor = Color.FromName(cbSelectColor.Text),
                SkipDataColor = Color.FromName(cbSkipDataColor.Text),
                OtherSideColor = Color.FromName(cbOtherSideColor.Text)
            };
            var result = DbMethod.UpdateProgSetting(curSettingPath);
            if (result)
                CommonData.ProgSetting = curSettingPath;
            return result;
        }
    }
}
