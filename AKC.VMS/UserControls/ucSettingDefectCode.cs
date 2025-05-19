using AKC.VMS.Common;
using AKC.VMS.Common.DataBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Windows.Forms;

namespace AKC.VMS.UserControls
{
    public partial class ucSettingDefectCode : UserControl
    {
        public ucSettingDefectCode()
        {
            InitializeComponent();
            foreach (string name in Enum.GetNames(typeof(DefectType)))
            {
                cbDefectType.Items.Add(Regex.Replace(name, "([a-z])([A-Z])", "$1 $2"));
            }
            cbDefectType.SelectedIndex = 0;
            foreach (var item in ColHotKey.Items)
            {
                cbHotKey.Items.Add(item);
            }
        }

        private void ucSettingDefectCode_Load(object sender, EventArgs e)
        {
            UserLevel userLevel = CommonData.CurUser.UserLevel;
            ChangeDisplayByUserLevel(userLevel);
            LoadListDefectCode();
        }
        private void ChangeDisplayByUserLevel(UserLevel level)
        {

        }
        private void LoadListDefectCode()
        {
            dgvDefectCodeList.CellValueChanged -= dgvDefectCodeList_CellValueChanged;
            dgvDefectCodeList.Rows.Clear();
            //ColSaveFlag.Visible = true;
            //ColSaveFlag.ReadOnly = true;
            //ColUse.ReadOnly = false;
            foreach (var defectCode in CommonData.DefectCodes)
            {
                int rIndex = dgvDefectCodeList.Rows.Add();
                var cells = dgvDefectCodeList.Rows[rIndex].Cells;
                cells[ColCode.Index].Value = defectCode.Code;
                cells[ColDefectID.Index].Value = defectCode.ClassificationID;
                cells[ColDefectName.Index].Value = defectCode.DefectName;
                cells[ColDefectType.Index].Value = defectCode.DefectType.ToNameDisplay();
                cells[ColHotKey.Index].Value = defectCode.HotKey;
                cells[ColUse.Index].Value = defectCode.DefectUse;
                cells[ColSaveFlag.Index].Value = false;
                if (defectCode.DefectType == DefectType.ManualKill || defectCode.DefectType == DefectType.PassDefect)
                {
                    cells[ColHotKey.Index].ReadOnly = true;
                    if (defectCode.DefectUse)
                    {
                        cells[ColUse.Index].ReadOnly = true;
                    }
                }
            }
            dgvDefectCodeList.CellValueChanged += dgvDefectCodeList_CellValueChanged;
        }
        private void dgvDefectCodeList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex == ColSaveFlag.Index) return;
            dgvDefectCodeList[ColSaveFlag.Index, e.RowIndex].Value = true;

            //Chỉ được chọn một manual kill và một pass defect
            if (e.ColumnIndex == ColUse.Index && (bool)dgvDefectCodeList[ColUse.Index, e.RowIndex].Value)
            {
                var defectType = dgvDefectCodeList[ColDefectType.Index, e.RowIndex].Value.NullString();
                var manualKillName = DefectType.ManualKill.ToNameDisplay();
                var passDefectName = DefectType.PassDefect.ToNameDisplay();
                if (defectType == manualKillName || defectType == passDefectName)
                {
                    dgvDefectCodeList[ColUse.Index, e.RowIndex].ReadOnly = true;
                    for (int i = 0; i < dgvDefectCodeList.RowCount; i++)
                    {
                        if (i == e.RowIndex) { continue; }
                        if (dgvDefectCodeList[ColDefectType.Index, i].Value.NullString() == defectType)
                        {
                            dgvDefectCodeList[ColUse.Index, i].ReadOnly = false;
                            dgvDefectCodeList[ColUse.Index, i].Value = false;
                        }
                    }
                }
            }
        }
        private bool CheckValidText()
        {
            if (string.IsNullOrWhiteSpace(txtDefectID.Text))
            {
                MessageBox.Show("Classification ID cannot be blank");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDefectName.Text))
            {
                MessageBox.Show("Defect name cannot be blank");
                return false;
            }
            return true;
        }
        private void ClearText()
        {
            txtDefectID.Text = string.Empty;
            txtDefectName.Text = string.Empty;
            cbHotKey.SelectedIndex = 0;
            cbDefectType.SelectedIndex = 0;
            chkUse.Checked = true;
        }
        private void btnAddDefect_Click(object sender, EventArgs e)
        {
            if (!CheckValidText()) { return; }

            int rIndex = dgvDefectCodeList.Rows.Add();
            var row = dgvDefectCodeList.Rows[rIndex].Cells;
            row[ColDefectID.Index].Value = txtDefectID.Text;
            row[ColDefectName.Index].Value = txtDefectName.Text;
            row[ColDefectType.Index].Value = cbDefectType.Text;
            row[ColHotKey.Index].Value = cbHotKey.Text;
            row[ColUse.Index].Value = chkUse.Checked;
            row[ColSaveFlag.Index].Value = true;
            var defectType = cbDefectType.Text.ToEnum<DefectType>();
            if (defectType == DefectType.ManualKill || defectType == DefectType.PassDefect)
            {
                row[ColHotKey.Index].Value = "";
                row[ColHotKey.Index].ReadOnly = true;
            }
            //dgvDefectCodeList.Rows[rIndex].Selected = true;
            dgvDefectCodeList.CurrentCell = dgvDefectCodeList.Rows[rIndex].Cells[0];
            ClearText();
        }

        private void dgvDefectCodeList_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == ColUse.Index)
                dgvDefectCodeList.EndEdit();
        }
        private bool isValid()
        {
            bool isValidNotDefect = false;
            bool isValidHotkey = true;
            //đảm bảo có not defect
            foreach (DataGridViewRow row in dgvDefectCodeList.Rows)
            {
                if ((bool)row.Cells[ColUse.Index].Value)
                {
                    if (!isValidNotDefect && row.Cells[ColDefectType.Index].Value.ToEnum<DefectType>() == DefectType.NotDefect)
                    {
                        isValidNotDefect = true;
                    }

                    if (isValidHotkey && !string.IsNullOrEmpty((string)row.Cells[ColHotKey.Index].Value))
                        foreach (DataGridViewRow r2 in dgvDefectCodeList.Rows)
                        {
                            if ((bool)r2.Cells[ColUse.Index].Value && row.Index != r2.Index && (string)row.Cells[ColHotKey.Index].Value == (string)r2.Cells[ColHotKey.Index].Value)
                            {
                                isValidHotkey = false;

                            }
                        }

                }
            }
            if (!isValidNotDefect) MessageBox.Show("No 'Not Defect' has been used yet!");
            if (!isValidHotkey) MessageBox.Show("Hotkeys in use cannot be duplicated!");

            return isValidNotDefect && isValidHotkey;
        }
        public bool Save()
        {
            bool bSave;
            if (!isValid())
            {
                bSave = false;
                return bSave;
            }
            foreach (DataGridViewRow row in dgvDefectCodeList.Rows)
            {
                var cells = row.Cells;
                if ((bool)cells[ColSaveFlag.Index].Value)
                {
                    string code = cells[ColCode.Index].Value.NullString();
                    string defectID = cells[ColDefectID.Index].Value.NullString();
                    string defectName = cells[ColDefectName.Index].Value.NullString();
                    string defectType = ((int)(cells[ColDefectType.Index].Value.ToEnum<DefectType>() ?? 0)).ToString();
                    string hotKey = cells[ColHotKey.Index].Value.NullString();
                    string use = cells[ColUse.Index].Value.NullString();

                    bSave = DbMethod.UpdateDefectCodeSetting(code, defectID, defectName, defectType, hotKey, use);
                    if (!bSave)
                    {
                        MessageBox.Show("Failed to save data to database!");
                        return bSave;
                    }
                    if (use == "False")
                    {
                        var DefectClassesMapping = CommonData.dicDefectClassCode
                                    .Where(x => x.Value == cells[ColCode.Index].Value.NullString())
                                    .Select(x => x.Key)
                                    .ToList();
                        bool bSaveMappingDefectClassCode = true;
                        foreach (var DefectClass in DefectClassesMapping)
                        {
                            var isSave = DbMethod.UpdateMappingDefectClassCode(DefectClass, "0");
                            bSaveMappingDefectClassCode &= isSave;
                        }

                        if (!bSaveMappingDefectClassCode)
                            MessageBox.Show("Save MappingDefectClassCode to database Fail!");
                        else
                        {
                            var isLoad = CommonData.LoadMappingDefectClassCode();
                            if (!isLoad)
                            {
                                MessageBox.Show("Load MappingDefectClassCode to database Fail!");
                            }
                        }
                    }
                }
            }
            bSave = CommonData.LoadDefectCode();
            if (bSave)
            {
                LoadListDefectCode();
            }
            return bSave;
        }
    }
}
