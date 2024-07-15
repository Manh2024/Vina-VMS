using System.Collections.Generic;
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
    public partial class FormSetting : ComMainForm
    {
        private FormSettingController formSettingController = new FormSettingController();

        public FormSetting()
        {
            InitializeComponent();
        }

        /// <summary> 기존에 다루고 있는 정보들을 Load시 띄운다 </summary>
        private void FormSetting_Load(object sender, System.EventArgs e)
        {
            #region Read Use AI
            /*
            if (!ComGlobal.vmsSettingInfo.flagUseAI)
            {
                tbTrainingPath.Enabled     = false;
                btnTrainingPath.Enabled   = false;
                tbModelFilePath.Enabled   = false;
                btnModelFilePath.Enabled = false;
            }
            */
            cbUseAI.Checked = ComGlobal.vmsSettingInfo.flagUseAI;
            tbDelayTime.Text = ComGlobal.vmsSettingInfo.delayTime.ToString();
            #endregion

            #region Read Path
            tbDrillPath.Text           = ComGlobal.vmsSettingInfo.pathDrillData;
            tbImagePath.Text        = ComGlobal.vmsSettingInfo.pathImage;
            tbSkipDataPath.Text     = ComGlobal.vmsSettingInfo.pathSkipData;
            tbTrainingPath.Text      = ComGlobal.vmsSettingInfo.pathTraining;
            tbModelFilePath.Text    = ComGlobal.vmsSettingInfo.pathLatestModelFile;
            tbImageDownloadPath.Text         = ComGlobal.vmsSettingInfo.pathImageDownload;
            tbExcelDownloadPath.Text   = ComGlobal.vmsSettingInfo.pathExcelDownload;
            tbItsDownloadPath.Text = ComGlobal.vmsSettingInfo.pathItsDownload;
            chkDefectUnitPass.Checked = ComGlobal.vmsSettingInfo.defectUnitPass == 1 ? true : false;
            chk1Unit1Defect.Checked = ComGlobal.vmsSettingInfo.Unit1defect1 == 1 ? true : false;

            cbNomalColor.SelectedItem = ComGlobal.vmsSettingInfo.nomalColor == null ? "" : ComGlobal.vmsSettingInfo.nomalColor;
            cbDefectColor.SelectedItem = ComGlobal.vmsSettingInfo.defectColor == null ? "" : ComGlobal.vmsSettingInfo.defectColor;
            cbNotDefectColor.SelectedItem = ComGlobal.vmsSettingInfo.notDefectColor == null ? "" : ComGlobal.vmsSettingInfo.notDefectColor;
            cbManualKillColor.SelectedItem = ComGlobal.vmsSettingInfo.manualKillColor == null ? "" : ComGlobal.vmsSettingInfo.manualKillColor;
            cbSelectColor.SelectedItem = ComGlobal.vmsSettingInfo.selectColor == null ? "" : ComGlobal.vmsSettingInfo.selectColor;
            cbSkipDataColor.SelectedItem = ComGlobal.vmsSettingInfo.SkipDataColor == null ? "" : ComGlobal.vmsSettingInfo.SkipDataColor;
            cbOtherSideColor.SelectedItem = ComGlobal.vmsSettingInfo.OtherSideColor == null ? "" : ComGlobal.vmsSettingInfo.OtherSideColor;
            cbSkipDataType.SelectedItem = ComGlobal.vmsSettingInfo.SkipDataType == null ? "" : ComGlobal.vmsSettingInfo.SkipDataType;

            tbExcelDownloadPath.Text = ComGlobal.vmsSettingInfo.pathExcelDownload;
            #endregion

        }

        private void btnDrillPath_Click(object sender, System.EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                tbDrillPath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnImagePath_Click(object sender, System.EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                tbImagePath.Text = folderBrowserDialog.SelectedPath + @"\";
            }
        }

        private void btnSkipDataPath_Click(object sender, System.EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                tbSkipDataPath.Text = folderBrowserDialog.SelectedPath + @"\";
            }
        }

        private void btnTrainingPath_Click(object sender, System.EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                tbTrainingPath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnModelFilePath_Click(object sender, System.EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                tbModelFilePath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnResultPath_Click(object sender, System.EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                tbImageDownloadPath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnExportFilePath_Click(object sender, System.EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                tbExcelDownloadPath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnItsDownloadPath_Click(object sender, System.EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                tbItsDownloadPath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnOK_Click(object sender, System.EventArgs e)
        {
            //Class(Defect code) SAVE
            if (saveSetting())
            {
                MessageBox.Show("저장되었습니다.");

                //AI 사용 유무 DB에 update
                if (ComGlobal.vmsSettingInfo.flagUseAI != cbUseAI.Checked)
                {
                    if (MessageBox.Show("AI 적용 유무를 변경하여 프로그램을 종료합니다. \n프로그램을 재실행하여 주십시오.", "Close Program", MessageBoxButtons.OK, MessageBoxIcon.None) == DialogResult.OK)
                    {
                        Application.Exit();
                    }
                }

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
        private bool saveSetting()
        {
            //path SAVE
            VmsSettingInfo param = new VmsSettingInfo();

            param.delayTime = string.IsNullOrEmpty(tbDelayTime.Text) ? 0 : int.Parse(tbDelayTime.Text);
            param.pathTraining = tbTrainingPath.Text.Trim();
            param.pathDrillData = tbDrillPath.Text.Trim();
            param.pathImage = tbImagePath.Text.Trim();
            param.pathSkipData = tbSkipDataPath.Text.Trim();
            param.pathImageDownload = tbImageDownloadPath.Text.Trim();
            param.pathLatestModelFile = tbModelFilePath.Text.Trim();
            param.pathExcelDownload = tbExcelDownloadPath.Text.Trim();
            param.pathItsDownload =  tbItsDownloadPath.Text.Trim();
            param.defectUnitPass = chkDefectUnitPass.Checked ? 1 : -1;
            param.Unit1defect1 = chk1Unit1Defect.Checked ? 1 : -1;
            param.flagUseAI = cbUseAI.Checked;
            param.nomalColor = cbNomalColor.SelectedItem == null ? "" : cbNomalColor.SelectedItem.ToString();
            param.defectColor =  cbDefectColor.SelectedItem == null ? "" : cbDefectColor.SelectedItem.ToString();
            param.notDefectColor = cbNotDefectColor.SelectedItem == null ? "" : cbNotDefectColor.SelectedItem.ToString();
            param.manualKillColor =  cbManualKillColor.SelectedItem == null ? "" : cbManualKillColor.SelectedItem.ToString();
            param.selectColor = cbSelectColor.SelectedItem == null ? "" : cbSelectColor.SelectedItem.ToString();
            param.SkipDataColor = cbSkipDataColor.SelectedItem == null ? "" : cbSkipDataColor.SelectedItem.ToString();
            param.OtherSideColor = cbOtherSideColor.SelectedItem == null ? "" : cbOtherSideColor.SelectedItem.ToString();
            param.SkipDataType = cbSkipDataType.SelectedItem == null ? "" : cbSkipDataType.SelectedItem.ToString();

            if (!formSettingController.saveVmsSetting(param))
            {
                MessageBox.Show("VMS 환경설정 저장에 실패하였습니다.\n같은 현상이 지속될경우 업체에 문의해주세요");
                return false;
            }
            return true;
        }

        private void cbUseAI_CheckedChanged(object sender, System.EventArgs e)
        {
            CheckUseAI(cbUseAI.Checked);
        }

        public void CheckUseAI(bool Checked)
        {
            if (Checked)
            {
                tbTrainingPath.Enabled = true;
                tbModelFilePath.Enabled = true;
                btnTrainingPath.Enabled = true;
                btnModelFilePath.Enabled = true;
            }
            else
            {
                tbTrainingPath.Enabled = false;
                tbModelFilePath.Enabled = false;
                btnTrainingPath.Enabled = false;
                btnModelFilePath.Enabled = false;
            }
        }
    }
}