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
    public partial class FormClassificationCodeHotKetSetting : ComMainForm
    {
        private FormSettingController formSettingController = new FormSettingController();

        public FormClassificationCodeHotKetSetting()
        {
            InitializeComponent();
        }

        /// <summary> 기존에 다루고 있는 정보들을 Load시 띄운다 </summary>
        private void FormSetting_Load(object sender, System.EventArgs e)
        {
            Dictionary<int, ClassForClassification> useClassCodeDic = formSettingController.selectUseClassCodeList();

            if (useClassCodeDic != null)
            {
                dgvClassList.Rows.Clear();

                Dictionary<string, string> dgvClassListClassTypeMap = new Dictionary<string, string>();

                dgvClassListClassTypeMap.Add("10", "Defect");
                dgvClassListClassTypeMap.Add("20", "Not Defect");
                dgvClassListClassTypeMap.Add("30", "Manual Kill");
                dgvClassListClassTypeMap.Add("40", "Pass");


                foreach (var classCode in useClassCodeDic)
                {
                    int idx = dgvClassList.Rows.Add();
                    dgvClassList.Rows[idx].Cells[dgvClassNo.Index].Value      = classCode.Value.classNo;
                    dgvClassList.Rows[idx].Cells[dgvClassName.Index].Value = classCode.Value.className;
                    dgvClassList.Rows[idx].Cells[dgvClassID.Index].Value      = classCode.Value.classID;
                    dgvClassList.Rows[idx].Cells[dgvClassTypeCd.Index].Value = classCode.Value.classType;
                    dgvClassList.Rows[idx].Cells[dgvClassType.Index].Value = dgvClassListClassTypeMap.ContainsKey(classCode.Value.classType) ? dgvClassListClassTypeMap[classCode.Value.classType] : "";
                    dgvClassList.Rows[idx].Cells[dgvClassKey.Index].Value    = classCode.Value.classKey;
                    dgvClassList.Rows[idx].Cells[dgvSaveFlag.Index].Value = classCode.Value.saveFlag;
                    dgvClassList.Rows[idx].ReadOnly = true;
                    if(!"30".Equals(dgvClassList.Rows[idx].Cells[dgvClassTypeCd.Index].Value.ToString())
                        && !"40".Equals(dgvClassList.Rows[idx].Cells[dgvClassTypeCd.Index].Value.ToString())){
                        dgvClassList.Rows[idx].Cells[dgvClassKey.Index].ReadOnly = false;
                    }
                }
            }
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            //Class(Defect code) SAVE
            if (updateClassificationCdHotKeyList())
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
        private bool updateClassificationCdHotKeyList()
        {
            //path SAVE

            List<ClassForClassification> classForClassificationList = new List<ClassForClassification>();

            foreach (DataGridViewRow row in dgvClassList.Rows)
            {

                ClassForClassification classForClassification = new ClassForClassification();

                classForClassification.classNo = row.Cells[dgvClassNo.Index].Value == null ? "" : row.Cells[dgvClassNo.Index].Value.ToString().Trim();
                classForClassification.classKey = row.Cells[dgvClassKey.Index].Value==null? "" : row.Cells[dgvClassKey.Index].Value.ToString().Trim();

                if(!chkSameKey(row.Index, classForClassification.classKey))
                {
                    MessageBox.Show("동일한 단축키로 설정된 항목이 존재합니다.");
                    return false;
                }

                classForClassificationList.Add(classForClassification);
            }

            if (classForClassificationList.Count > 0)
            {
                if (!formSettingController.updateClassificationCdHotKeyList(classForClassificationList))
                {
                    MessageBox.Show("VMS 분류코드 HotKey 저장에 실패하였습니다.\n같은 현상이 지속될경우 업체에 문의해주세요");
                    return false;
                }
            }
            return true;
        }

        private bool chkSameKey(int idx , string hotKey)
        {
            bool result = true;

            foreach (DataGridViewRow row in dgvClassList.Rows)
            {

                if (row.Index == idx)
                {
                    continue;
                }
               
                string rowKey = row.Cells[dgvClassKey.Index].Value == null ? "" : row.Cells[dgvClassKey.Index].Value.ToString().Trim();
                
                if (!string.IsNullOrEmpty(rowKey) && !string.IsNullOrEmpty(hotKey))
                {
                    if (rowKey.Equals(hotKey))
                    {
                        result = false;
                    }
                }
            }

            return result;
        }

        private void dgvClassList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.ColumnIndex == dgvClassKey.Index 
                && ("30".Equals(dgvClassList.Rows[e.RowIndex].Cells[dgvClassTypeCd.Index].Value.ToString()) || "40".Equals(dgvClassList.Rows[e.RowIndex].Cells[dgvClassTypeCd.Index].Value.ToString())) )
            {
                MessageBox.Show("분류코드 Type Pass와 Manual Kill은 단축키 설정이 불가능합니다.");
                return;
            }
        }
    }
}