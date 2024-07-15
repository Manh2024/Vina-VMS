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
using System.IO;
using System;
using OpenCvSharp;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Shapes;
using Path = System.IO.Path;
using AKC.VMS.CommonData.Info;
using AKC.VMS.FormMainTabWindows;


namespace AKC.VMS
{
    public partial class FormSelectNotDefectCode : ComMainForm
    {
        private FormSettingController formSettingController = new FormSettingController();

        public ClassForClassification _result;
        public FormSelectNotDefectCode(ClassForClassification result)
        {
            InitializeComponent();
            this._result = result;

            var dgvClassListClassTypeItems = new[]
{
                    new { codeNm = "Defect", code = "10" },
                    new { codeNm = "Not Defect", code = "20" },
                    new { codeNm = "Manual Kill", code = "30" },
                    new { codeNm = "Pass", code = "40" },
                    new { codeNm = "Mirror", code = "50" },

             };
            DataGridViewComboBoxColumn dgvClassListClassType = (dgvClassList.Columns["dgvClassType"] as DataGridViewComboBoxColumn);
            dgvClassListClassType.Items.AddRange(dgvClassListClassTypeItems);
            dgvClassListClassType.DisplayMember = "codeNm"; // 보이는 값
            dgvClassListClassType.ValueMember = "code"; // 안보이는 값

            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(eKeyDown);
        }

        private void eKeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Tab)
            {
                btnSelect_Click(this, EventArgs.Empty);
            }
        }

        /// <summary> 기존에 다루고 있는 정보들을 Load시 띄운다 </summary>
        private void FormSetting_Load(object sender, System.EventArgs e)
        {
            Dictionary<int, ClassForClassification> useNotDefectClassCodeDic = formSettingController.selectUseNotDefectClassCodeList();

            if (useNotDefectClassCodeDic != null)
            {
                dgvClassList.Rows.Clear();

                foreach (var classCode in useNotDefectClassCodeDic)
                {
                    int idx = dgvClassList.Rows.Add();
                    dgvClassList.Rows[idx].Cells[dgvClassNo.Index].Value = classCode.Value.classNo;
                    dgvClassList.Rows[idx].Cells[dgvClassName.Index].Value = classCode.Value.className;
                    dgvClassList.Rows[idx].Cells[dgvClassID.Index].Value = classCode.Value.classID;
                    dgvClassList.Rows[idx].Cells[dgvClassType.Index].Value = classCode.Value.classType == null ? "" : classCode.Value.classType;
                    dgvClassList.Rows[idx].ReadOnly = true;
                }
            }
            
        }

        private void btnSelect_Click(object sender, System.EventArgs e)
        {
            //Class(Defect code) SAVE
            DataGridViewRow row = dgvClassList.CurrentRow;

            if (dgvClassList.RowCount == 0)
            {
                return;
            }

            if (row == null)
            {
                MessageBox.Show("선택된 행이 없습니다.");
                dgvClassList.Focus();
                return;
            }

            _result.classNo = row.Cells[dgvClassNo.Index].Value.ToString();
            _result.className = row.Cells[dgvClassName.Index].Value.ToString();
            _result.classID = row.Cells[dgvClassID.Index].Value.ToString();
            _result.classType = row.Cells[dgvClassType.Index].Value.ToString();

            this.DialogResult = DialogResult.OK;

        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void dgvClassList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            btnSelect_Click(null, null);
        }
    }
}