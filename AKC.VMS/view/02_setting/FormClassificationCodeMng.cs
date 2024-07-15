using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AKC.CommonTools;
using AKC.VMS.common;
using AKC.VMS.common.layout;
using AKC.VMS.CommonData;
using AKC.VMS.src.controller;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AKC.VMS
{
    public partial class FormClassificationCodeMng : ComMainForm
    {
        private FormSettingController formSettingController = new FormSettingController();

        public FormClassificationCodeMng()
        {
            InitializeComponent();

            var dgvClassListClassTypeItems = new[]
            {
                    new { codeNm = "Defect", code = "10" },
                    new { codeNm = "Not Defect", code = "20" },
                    new { codeNm = "Manual Kill", code = "30" },
                    new { codeNm = "Pass", code = "40" },

             };

            DataGridViewComboBoxColumn dgvClassListClassType = (dgvClassList.Columns["dgvClassType"] as DataGridViewComboBoxColumn);
            dgvClassListClassType.Items.AddRange(dgvClassListClassTypeItems);
            dgvClassListClassType.DisplayMember = "codeNm"; // 보이는 값
            dgvClassListClassType.ValueMember = "code"; // 안보이는 값
        }

        /// <summary> 기존에 다루고 있는 정보들을 Load시 띄운다 </summary>
        private void FormSetting_Load(object sender, System.EventArgs e)
        {

            Dictionary<int, ClassForClassification> classCodeDic = formSettingController.selectClassCodeList();
            
            if (classCodeDic != null)
            {
                dgvClassList.Rows.Clear();

                foreach (var classCode in classCodeDic)
                {
                    int idx = dgvClassList.Rows.Add();
                    dgvClassList.Rows[idx].Cells[dgvClassNo.Index].Value = classCode.Value.classNo;
                    dgvClassList.Rows[idx].Cells[dgvClassName.Index].Value = classCode.Value.className;
                    dgvClassList.Rows[idx].Cells[dgvClassID.Index].Value      = classCode.Value.classID;  
                    dgvClassList.Rows[idx].Cells[dgvClassType.Index].Value = classCode.Value.classType == null ? "" : classCode.Value.classType;
                    dgvClassList.Rows[idx].Cells[dgvClassUse.Index].Value    = classCode.Value.classUse;
                    dgvClassList.Rows[idx].Cells[dgvSaveFlag.Index].Value = classCode.Value.saveFlag;
                    dgvClassList.Rows[idx].ReadOnly = true;
                    dgvClassList.Rows[idx].Cells[dgvClassUse.Index].ReadOnly = false;
                }
            }
        }

        private void btnAdd_Click(object sender, System.EventArgs e)
        {
            var index = dgvClassList.Rows.Add();
            dgvClassList.Rows[index].Cells[dgvClassName.Index].Value = "";
            dgvClassList.Rows[index].Cells[dgvClassType.Index].Value = "10";
            dgvClassList.Rows[index].Cells[dgvClassUse.Index].Value = true;
            dgvClassList.Rows[index].Cells[dgvSaveFlag.Index].Value = "I";
            dgvClassList.Rows[index].DefaultCellStyle.BackColor = Color.Blue;
            dgvClassList.Rows[index].DefaultCellStyle.SelectionBackColor = Color.Blue;
        }

        private void btnDelete_Click(object sender, System.EventArgs e)
        {
            if (dgvClassList.CurrentRow.Index==-1)
            {
                return;
            }
            if ("U".Equals(dgvClassList.Rows[dgvClassList.CurrentRow.Index].Cells[dgvSaveFlag.Index].Value.ToString()))
            {
                MessageBox.Show("신규 등록중인 행만 삭제 가능합니다.");
                return;
            }
            else
            {
                dgvClassList.Rows.RemoveAt(dgvClassList.CurrentRow.Index);
            }
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            //Class(Defect code) SAVE
            if (saveClassificationCode())
            {
                MessageBox.Show("저장되었습니다.");

                CloseForm(true);
            }
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            CloseForm(false);
        }

        private void CloseForm(bool dialogResult)
        {

            if (dialogResult)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.Close();
            }
            this.Dispose();
        }

        /// <summary> 클래스 LIst에 넣어둔 ADD CLASS한하여 DB INSERT </summary>
        private bool saveClassificationCode()
        {
            //path SAVE

            List<ClassForClassification> classForClassificationList = new List<ClassForClassification>();

            foreach (DataGridViewRow row in dgvClassList.Rows)
            {

                ClassForClassification classForClassification = new ClassForClassification();

                classForClassification.classNo = row.Cells[dgvClassNo.Index].Value == null ? "" : row.Cells[dgvClassNo.Index].Value.ToString().Trim();
                if (row.Cells[dgvClassName.Index].Value == null || string.IsNullOrEmpty(row.Cells[dgvClassName.Index].Value.ToString().Trim()))
                {
                    MessageBox.Show("Class Name이 입력되지 않은 항목이 있습니다. ");
                    return false;
                }

                classForClassification.className = row.Cells[dgvClassName.Index].Value.ToString().Trim();
                classForClassification.classID = row.Cells[dgvClassID.Index].Value == null ? "" : row.Cells[dgvClassID.Index].Value.ToString().Trim();
                classForClassification.classType = row.Cells[dgvClassType.Index].Value == null ? "" : row.Cells[dgvClassType.Index].Value.ToString().Trim();
                classForClassification.classKey = "";
                classForClassification.classUse = row.Cells[dgvClassUse.Index].Value.ToString().Trim();
                classForClassification.saveFlag = row.Cells[dgvSaveFlag.Index].Value.ToString().Trim();

                if(!chkClassRowData(row.Index, classForClassification))
                {
                    return false;
                }

                classForClassificationList.Add(classForClassification);
            }

            if (classForClassificationList.Count > 0)
            {
                if (!formSettingController.saveDefectCodeList(classForClassificationList))
                {
                    MessageBox.Show("VMS 분류코드 저장에 실패하였습니다.\n같은 현상이 지속될경우 업체에 문의해주세요");
                    return false;
                }
            }
            return true;
        }


        /// <summary> 찾고자하는 Class(className)가 이미 등록되어있는 지 확인 </summary>
        private bool chkClassRowData(int idx,ClassForClassification classForClassification)
        {
            bool result = true;
            foreach (DataGridViewRow row in dgvClassList.Rows)
            {
                if(row.Index != idx)
                {
                    string classID = row.Cells[dgvClassID.Index].Value == null ? "" : row.Cells[dgvClassID.Index].Value.ToString().Trim();
                    string useYn = row.Cells[dgvClassUse.Index].Value.ToString().Trim();
                    string classType = row.Cells[dgvClassType.Index].Value == null ? "" : row.Cells[dgvClassType.Index].Value.ToString().Trim();

                    if (classForClassification.classID.Equals(classID)
                         && classForClassification.classUse.Equals(useYn)
                         && bool.Parse(useYn))
                    {

                        MessageBox.Show("Class중 ID가 동일하며 사용여부가 체크된 항목이 존재합니다.\n동일한 ClassID는 한개의 항목만 사용 가능합니다.");
                        return false;
                    }

                    if ("40".Equals(classType) 
                         && "40".Equals(classForClassification.classType)
                         && classForClassification.classUse.Equals(useYn)
                         && bool.Parse(useYn))
                    {

                        MessageBox.Show("Pass Code는 하나만 사용 가능합니다.");
                        return false;
                    }

                    if ("30".Equals(classType)
                         && "30".Equals(classForClassification.classType)
                         && classForClassification.classUse.Equals(useYn)
                         && bool.Parse(useYn))
                    {

                        MessageBox.Show("Manual Kill Code는 하나만 사용 가능합니다.");
                        return false;
                    }
                }
            }
            return result;
        }

    }
}