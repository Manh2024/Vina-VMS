using AKC.VMS.AI;
using AKC.VMS.Common;
using AKC.VMS.Common.DataBase;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AKC.VMS.UserControls
{
    public partial class ucAiModels : UserControl
    {
        public ucAiModels()
        {
            InitializeComponent();
        }
        private void uc_AiModels_Load(object sender, EventArgs e)
        {
            chkbUseAiSR.Checked = CommonData.ProgSetting.UseAIForSR;

            dgvMapDefectCodeList.Visible = chkbUseAiClassif.Checked;

            chkbUseAiClassif.Checked = CommonData.ProgSetting.UseAIForClassification;

            dgvMapDefectCodeList.Rows.Clear();
            dgvMapDefectCodeList.Refresh();
            ColDefectCode.Items.Clear();

            foreach (var item in CommonData.DefectCodes)
            {
                if (item.DefectUse)
                {
                    if (CommonMethod.GetDefectType(item.Code) == DefectType.Defect ||
                        CommonMethod.GetDefectType(item.Code) == DefectType.NotDefect)
                    {
                        ColDefectCode.Items.Add(item.Code);
                    }
                }
            }
            Refresh_DefectName_DataGridView();
            dgvMapDefectCodeList.Select();
        }
        public bool Save()
        {
            bool bSave;
            if (chkbUseAiClassif.Checked)
            {
                if (!isValid())
                {
                    return false;
                }
                foreach (DataGridViewRow row in dgvMapDefectCodeList.Rows)
                {
                    var cells = row.Cells;
                    string defectClass = cells[ColDefectClass.Index].Value.NullString(); 
                    string defectCode = cells[ColDefectCode.Index].Value.NullString();
                    bSave = DbMethod.UpdateMappingDefectClassCode(defectClass, defectCode);
                    if (!bSave)
                    {
                        MessageBox.Show("Save MappingDefectClassCode to database Fail!");
                        return bSave;
                    }
                }
                bSave = CommonData.LoadMappingDefectClassCode();
                if (!bSave)
                {
                    MessageBox.Show("Load MappingDefectClassCode to database Fail!");
                    return bSave;
                }
            }

            ProgramSetting curSettingPath = new ProgramSetting(CommonData.ProgSetting)
            {
                UseAIForSR = chkbUseAiSR.Checked,
                UseAIForClassification = chkbUseAiClassif.Checked,
            };

            bSave = DbMethod.UpdateProgSetting(curSettingPath);
            if (!bSave)
            {
                MessageBox.Show("Save Active Models to database Fail!");
                return bSave;
            }
            CommonData.ProgSetting = curSettingPath;
            return bSave;
        }
        private bool isValid()
        {
            bool isValidCode = true;
            bool isValidNull = true;

            foreach (DataGridViewRow row in dgvMapDefectCodeList.Rows)
            {
                if (!string.IsNullOrEmpty((string)row.Cells[ColDefectCode.Index].Value))
                    foreach (DataGridViewRow r2 in dgvMapDefectCodeList.Rows)
                    {
                        if (row.Index != r2.Index && (string)row.Cells[ColDefectCode.Index].Value == (string)r2.Cells[ColDefectCode.Index].Value)
                        {
                            isValidCode = false;
                            break;
                        }
                    }
                else
                {
                    isValidNull = false;
                    break;
                }
            }

            if (!isValidCode) MessageBox.Show("Defect Code cannot be Duplicated!");
            if (!isValidNull) MessageBox.Show("Defect Code cannot be Null!");

            return isValidNull && isValidCode;
        }

        private void dgvMapDefectCodeList_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvMapDefectCodeList.CurrentCell is DataGridViewComboBoxCell && dgvMapDefectCodeList.IsCurrentCellDirty)
            {
                dgvMapDefectCodeList.CommitEdit(DataGridViewDataErrorContexts.Commit);

                var index = dgvMapDefectCodeList.CurrentCell.RowIndex;
                var newValue = dgvMapDefectCodeList.CurrentCell.Value.NullString();

                var cells = dgvMapDefectCodeList.Rows[index].Cells;
                cells[ColDefectName.Index].Value = CommonMethod.GetDefectName(newValue);
                cells[ColDefectType.Index].Value = CommonMethod.GetDefectType(newValue);
            }
        }

        private void chkbUseAiClassif_CheckedChanged(object sender, EventArgs e)
        {
            dgvMapDefectCodeList.Visible = chkbUseAiClassif.Checked;
            if (dgvMapDefectCodeList.Visible)
            {
                // Update Table MappingDefectClassCode with catalog into classification model
                var tmp = new Classification_Model();
                dgvMapDefectCodeList.Rows.Clear();
                Refresh_DefectName_DataGridView();
                dgvMapDefectCodeList.Select();
            }
        }
        private void Refresh_DefectName_DataGridView()
        {
            string[] defectClassArray = CommonData.dicDefectClassCode.Keys.ToArray();
            string[] defectCodeArray = CommonData.dicDefectClassCode.Values.ToArray();

            for (int i = 0; i < CommonData.dicDefectClassCode.Count; i++)
            {
                dgvMapDefectCodeList.Rows.Add();
                var cells = dgvMapDefectCodeList.Rows[i].Cells;
                cells[ColDefectClass.Index].Value = defectClassArray[i];
                cells[ColDefectCode.Index].Value = defectCodeArray[i];
                cells[ColDefectName.Index].Value = CommonMethod.GetDefectName(defectCodeArray[i]);
                cells[ColDefectType.Index].Value = CommonMethod.GetDefectType(defectCodeArray[i]);
            }
        }

        private void dgvMapDefectCodeList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int i = dgvMapDefectCodeList.CurrentRow.Index;
                dgvMapDefectCodeList.CurrentCell = dgvMapDefectCodeList.Rows[i].Cells[dgvMapDefectCodeList.Columns["ColDefectCode"].Index];
                dgvMapDefectCodeList.BeginEdit(true);
                e.SuppressKeyPress = true;
            }
        }

        private void dgvMapDefectCodeList_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvMapDefectCodeList.CurrentCell.ColumnIndex == dgvMapDefectCodeList.Columns["ColDefectCode"].Index)
            {
                ComboBox comboBox = e.Control as ComboBox;

                if (comboBox != null)
                {
                    comboBox.Select();
                }
            }
        }
    }
}
