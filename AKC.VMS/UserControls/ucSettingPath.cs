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
        OpenFileDialog openFileDialog1 = new OpenFileDialog 
        {
            Title = "Browse Model",
            CheckFileExists = true,
            CheckPathExists = true,
            RestoreDirectory = true,
            Filter = "Json files (*.json)|*.json",
        };
        string strSelectFolder;
        string strSelectFile;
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
            buttonCustom9.Tag = txtLogDefectChangePath;

            strSelectFolder = "Select Folder".Translate();
            strSelectFile = "Select File".Translate();
            toolTip1.SetToolTip(this.buttonCustom1, strSelectFolder);
            toolTip1.SetToolTip(this.buttonCustom2, strSelectFolder);
            toolTip1.SetToolTip(this.buttonCustom3, strSelectFolder);
            toolTip1.SetToolTip(this.buttonCustom4, strSelectFolder);
            toolTip1.SetToolTip(this.buttonCustom5, strSelectFile);
            toolTip1.SetToolTip(this.buttonCustom6, strSelectFolder);
            toolTip1.SetToolTip(this.buttonCustom7, strSelectFolder);
            toolTip1.SetToolTip(this.buttonCustom8, strSelectFolder);
            toolTip1.SetToolTip(this.buttonCustom9, strSelectFolder);
        }

        private void UcSettingPath_Load(object sender, EventArgs e)
        {
            txtDrillPath.Text = CommonData.ProgSetting.PathDrillData;
            txtImagePath.Text = CommonData.ProgSetting.PathImage;
            txtSkipDataPath.Text = CommonData.ProgSetting.PathSkipData;
            txtTrainingPath.Text = CommonData.ProgSetting.PathTraining;
            txtModelFilePath.Text = CommonData.ProgSetting.PathModelFile;
            txtImageDownLoadPath.Text = CommonData.ProgSetting.PathImageDownload;
            txtExcelDownloadPath.Text = CommonData.ProgSetting.PathExcelDownload;
            txtITSDownloadPath.Text = CommonData.ProgSetting.PathItsDownload;
            txtLogDefectChangePath.Text = CommonData.ProgSetting.PathLogDefectChange;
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
                PathItsDownload = txtITSDownloadPath.Text,
                PathLogDefectChange = txtLogDefectChangePath.Text
            };
            var result = DbMethod.UpdateProgSetting(curSettingPath);
            if (result)
                CommonData.ProgSetting = curSettingPath;
            return result;
        }
        private void btnSelect_Click(object sender, EventArgs e)
        {
            DialogResult result;
            string path;
            if (toolTip1.GetToolTip(sender as Control) == strSelectFile)
            {
                result = openFileDialog1.ShowDialog();
                path = openFileDialog1.FileName;
            }
            else
            {
                result = folderPicker.ShowDialog();
                path = folderPicker.ResultPath;
            }
            if (result == DialogResult.OK)
            {
                ((sender as Control).Tag as Control).Text = path;
            }
        }
    }
}
