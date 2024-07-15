using AKC.VMS.common;
using AKC.VMS.common.layout;
using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZedGraph;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AKC.VMS.FormMainTabWindows
{
    public partial class FormBcrInput : ComMainForm
    {
        FormClassificationManual formClassificationManual;

        public FormBcrInput(FormClassificationManual _formClassificationManual)
        {
            InitializeComponent();

            tbBcrData.Focus();

            formClassificationManual = _formClassificationManual;
        }

        private void tbBcrData_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOk_Click(null,null);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (selectInspectionInfoMst())
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                btnCancel_Click(null, null);
            }
        }

        private bool selectInspectionInfoMst()
        {
            string bcrInputData = tbBcrData.Text;

            if (!string.IsNullOrEmpty(bcrInputData))
            {
                string[] data = bcrInputData.Split(',');

                if (data.Length < 6)
                {
                    MessageBox.Show("BCR DATA Format과 상이한 입력값입니다.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnCancel_Click(null, null);
                    return false;
                }

                var tempInspectionInfoMst = new WorkInfoDtl();

                //tempInspectionInfoMst.HDate = data[0];
                //tempInspectionInfoMst.HTime = data[1];
                tempInspectionInfoMst.Tool = data[2];
                tempInspectionInfoMst.LotNo = data[3];
                tempInspectionInfoMst.PanelNo = data[4];
                tempInspectionInfoMst.Layer = data[5];

                if(string.IsNullOrEmpty(data[0]))
                {
                    MessageBox.Show("BCR Data중 검사일자 정보가 없습니다.");
                    return false;
                }

                if (string.IsNullOrEmpty(data[1]))
                {
                    MessageBox.Show("BCR Data중 검사시간 정보가 없습니다.");
                    return false;
                }
                /*
                // 읽은 데이터 기준으로 SELECT
                var tempTable = formClassificationManual.formMainController.selectInspectionInfoDetailList(tempInspectionInfoMst);

                //ReadDB성공 시 변수 저장
                if (tempTable.Count > 0)
                {
                    //LotRegi → Global → LotRegisterTool
                    Global.currentInspectionInfoMst = tempInspectionInfoMst;
                    //Global.holeImageTable = tempTable;
                }
                else
                {
                    MessageBox.Show($"바코드 정보와 일치하는 작업이 존재하지 않습니다.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                */
            }
            else
            {
                MessageBox.Show("Data를 확인해주십시오.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
    }
}
