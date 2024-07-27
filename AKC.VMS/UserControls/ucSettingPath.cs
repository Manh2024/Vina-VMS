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
    public partial class ucSettingPath : UserControl
    {
        FolderPicker folderPicker = new FolderPicker();
        public ucSettingPath()
        {
            InitializeComponent();
            this.Load += UcSettingPath_Load;
            buttonCustom1.Tag = txtDrillPath;
            buttonCustom2.Tag = txtImagePath;
            buttonCustom3.Tag = txtSkipDataPath;
            buttonCustom4.Tag = txtTrainingPath;
            buttonCustom5.Tag = txtModelFilePath;
            buttonCustom8.Tag = txtImageDownLoadPath;
            buttonCustom7.Tag = txtExcelDownloadPath;
            buttonCustom6.Tag = txtITSDownloadPath;
            string strTooltip = "Select Folder".Translate();
            toolTip1.SetToolTip(this.buttonCustom1, strTooltip);
            toolTip1.SetToolTip(this.buttonCustom2, strTooltip);
            toolTip1.SetToolTip(this.buttonCustom3, strTooltip);
            toolTip1.SetToolTip(this.buttonCustom4, strTooltip);
            toolTip1.SetToolTip(this.buttonCustom5, strTooltip);
            toolTip1.SetToolTip(this.buttonCustom6, strTooltip);
            toolTip1.SetToolTip(this.buttonCustom7, strTooltip);
            toolTip1.SetToolTip(this.buttonCustom8, strTooltip);
        }

        private void UcSettingPath_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        public bool Save()
        {
            ProgramSetting curSettingPath = new ProgramSetting(CommonData.ProgSetting)
            {
                PathDrillData = txtDrillPath.Text,
                PathImage = txtImagePath.Text,
                PathSkipData = txtSkipDataPath.Text,
                PathTraining = txtTrainingPath.Text,
                PathModelFile = txtModelFilePath.Text,
                PathImageDownload = txtImageDownLoadPath.Text,
                PathExcelDownload = txtExcelDownloadPath.Text,
                PathItsDownload = txtITSDownloadPath.Text
            };
            var result = DbMethod.UpdateProgSetting(curSettingPath);
            if (result)
                CommonData.ProgSetting = curSettingPath;
            return result;
        }
        private void LoadData()
        {
            txtDrillPath.Text = CommonData.ProgSetting.PathDrillData;
            txtImagePath.Text = CommonData.ProgSetting.PathImage;
            txtSkipDataPath.Text = CommonData.ProgSetting.PathSkipData;
            txtTrainingPath.Text = CommonData.ProgSetting.PathTraining;
            txtModelFilePath.Text = CommonData.ProgSetting.PathModelFile;
            txtImageDownLoadPath.Text = CommonData.ProgSetting.PathImageDownload;
            txtExcelDownloadPath.Text = CommonData.ProgSetting.PathExcelDownload;
            txtITSDownloadPath.Text = CommonData.ProgSetting.PathItsDownload;
        }
        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            //folderPicker = new FolderPicker();
            if (folderPicker.ShowDialog() == DialogResult.OK)
            {
                ((sender as Control).Tag as Control).Text = folderPicker.ResultPath;
            }
        }
        private void btnSelectConfigModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog
            {
                InitialDirectory = @"D:\",
                Title = "Browse Json File",

                CheckFileExists = true,
                CheckPathExists = true,

                DefaultExt = "Json",
                Filter = "Json files (*.json)|*.json",
                FilterIndex = 2,
                RestoreDirectory = true,

                ReadOnlyChecked = true,
                ShowReadOnly = true
            };

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtModelFilePath.Text = openFileDialog1.FileName;
            }
        }
    }
}
