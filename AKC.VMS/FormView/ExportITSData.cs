using AKC.VMS.Common.DataBase;
using AKC.VMS.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static AKC.VMS.Common.ColumnsTableName;
using AKC.VMS.UICustom;
using System.Data.Common;
using System.Globalization;
using AKC.VMS.Common.Tool;


namespace AKC.VMS.FormView
{
    public partial class frmExportITSData : FormBase
    {
        DataTable dataTable = new DataTable();
        DataTable topITStable = new DataTable();
        DataTable botITStable = new DataTable();
        DataTable classtable = new DataTable();
        DataTable reportttable = new DataTable();
        string TopInspectionEnd = "NO";
        string TopClassificationEnd = "NO";
        string BottomInspectionEnd = "NO";
        string BottomClassificationEnd = "NO";
        string Side;
        string resultfile;
        string Classfile;
        string ITSfile;
        string Reportfile;
        public frmExportITSData()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewCustom5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSearchClassificated_Click(object sender, EventArgs e)
        {
            //search thông tin dữ liệu mà đã được Phân loại
            using (var tb = DbMethod.LoadTableClassificatedSearch(new ParamsValue(txtLotID.Text, txtTool.Text, txtRecipeID.Text, txtJobID.Text, "", "", dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"))))
            {
                dgvClassificatedSearchInfo.DataSource = tb;
            }

        }

        private void dataGridViewCustom6_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvClassificatedSearchInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dgvclassificated = sender as DataGridView;
            var row = dgvclassificated.Rows[e.RowIndex];
            var colsNameClassificated = CommonData.ColsNameTable.TbClassificatedWorkInfo;
            string date = row.Cells[colsNameClassificated.Date].Value.NullString().Replace("-", "");
            string y = date.Substring(0, 4);
            string m = date.Substring(4, 2);
            string d = date.Substring(6, 2);
            string tool = row.Cells[colsNameClassificated.Tool].Value.NullString();
            string lotID = row.Cells[colsNameClassificated.LotID].Value.NullString();
            string panelNo = row.Cells[colsNameClassificated.PanelNo].Value.NullString();
            string layer = row.Cells[colsNameClassificated.Layer].Value.NullString();
            string recipeID = row.Cells[colsNameClassificated.RecipeID].Value.NullString();
            string side = row.Cells[colsNameClassificated.Side].Value.NullString();
            string jobID = row.Cells[colsNameClassificated.JobID].Value.NullString();
            Side = row.Cells[colsNameClassificated.Side].Value.NullString();
            txtModel.Text = tool;
            txt_JobID.Text = jobID;
            txt_RecipeID.Text = recipeID;
            txt_LotID.Text = lotID;
            txt_layer.Text = layer;
            txt_PanelNo.Text = panelNo;
            if (side == "T")
            {
                btnExportTopIts.Enabled = true;
                btnExportBottomIts.Enabled = false;
            }
            else
            {
                btnExportTopIts.Enabled = false;
                btnExportBottomIts.Enabled = true;
            }
            var path = Path.Combine(CommonData.ProgSetting.PathImage, y, m, d, tool, lotID, panelNo, layer, "CSV");
            SetWorkPanelInfoList(path);
        }
        private void SetWorkPanelInfoList(string pathfile)//lấy dữ liệu cho vào list
        {
            dataTable.Clear();
            topITStable.Clear();
            botITStable.Clear();
            classtable.Clear();
            reportttable.Clear();
            string[] datFiles = Directory.GetFiles(pathfile, "*.11");
            resultfile = pathfile + @"\" + Side + "Result.11";
            Classfile = pathfile + @"\" + Side + "Classificate.11";
            ITSfile = pathfile + @"\" + Side + "ITS.11";
            Reportfile = pathfile + @"\" + Side + "Report.11";
            if (CheckFilesInFolder(resultfile, Classfile, ITSfile))//nếu file còn đủ
            {
                if (Side == "T")
                {
                    TopInspectionEnd = "End";
                    TopClassificationEnd = "End";
                    BottomInspectionEnd = "No";
                    BottomClassificationEnd = "No";
                }
                else
                {
                    TopInspectionEnd = "No";
                    TopClassificationEnd = "No";
                    BottomInspectionEnd = "End";
                    BottomClassificationEnd = "End";
                }
                string[] sideResult = File.ReadAllLines(resultfile);
                string[] sideClassification = File.ReadAllLines(Classfile);
                string[] sideITS = File.ReadAllLines(ITSfile);
                string[] sideReport = File.ReadAllLines(Reportfile);
                UpdateInfor(sideResult, sideClassification, sideITS,sideReport);//update cho phần hiển thị thông tin                                             
            }
        }
        private void UpdateInfor(string[] sideResult, string[] sideClassification, string[] sideITS,string[] sideReport)
        {
            DataRow row = dataTable.NewRow();
            row["Panel No"] = sideResult[8];
            row["Top Classification End"] = TopClassificationEnd;
            row["Top Inspection End"] = TopInspectionEnd;
            row["BTM Classification End"] = BottomClassificationEnd;
            row["BTM Inspection End"] = BottomInspectionEnd;
            row["Total Unit"] = sideResult[1];
            row["Defect Unit"] = sideResult[2];
            row["Yeild Unit"] = sideResult[3];
            row["Total Strip"] = sideResult[4];
            row["Defect Strip"] = sideResult[5];
            row["Yeild Strip"] = sideResult[6];
            row["Defect Panel"] = sideResult[7];
            dataTable.Rows.Add(row);
            LoadCsvToDataTable(Classfile, classtable,true);            
            if (Side == "T") LoadCsvToDataTable(ITSfile, topITStable, true );
            else LoadCsvToDataTable(ITSfile, botITStable, true);
            LoadCsvToDataTable(Reportfile, reportttable, false);

        }

        private void frmExportITSData_Load(object sender, EventArgs e)
        {
            var tbkccReport = CommonData.ColsNameTable.tbKCCReport;
            var tbItsInfor = CommonData.ColsNameTable.tbItsInfor;
            var tbClassStatusInfor = CommonData.ColsNameTable.tbClassStatusInfo;
            var tbtopITSinfor=CommonData.ColsNameTable. tbTopITSinfor;
            var tbbotITSinfor = CommonData.ColsNameTable.tbBotITSinfor;
            CreateDataTable(dgvReport, tbkccReport, reportttable);
            CreateDataTable(gdvworkPanelInfor, tbItsInfor, dataTable);
            CreateDataTable(dgvClassificationReport, tbClassStatusInfor, classtable);
            CreateDataTable(dgvTopITSReport,tbtopITSinfor,topITStable );
            CreateDataTable(dgvbotITSReport, tbbotITSinfor, botITStable);
        }
        private bool CheckFilesInFolder(string file1, string file2, string file3)
        {
            if (!File.Exists(file1))
            {
                return false;
            }
            if (!File.Exists(file2))
            {
                return false;
            }
            if (!File.Exists(file3))
            {
                return false;
            }

            return true;
        }
        private void CreateDataTable(DataGridViewCustom dgv, object a, DataTable dataTable)
        {
            // Add columns using reflection
            foreach (var prop in a.GetType().GetProperties())
            {
                dataTable.Columns.Add(prop.GetValue(a)?.ToString() ?? prop.Name, typeof(string));
            }

            dgv.Dock = DockStyle.Fill;
            dgv.DataSource = dataTable;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            //dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void LoadCsvToDataTable(string filePath, DataTable dataTable,bool NotReport)
        {
            int index = 0;
            using (var reader = new StreamReader(filePath))
            {
                if (NotReport)
                {
                    while (!reader.EndOfStream)
                    {   
                    
                        string line = reader.ReadLine();
                        if (dataTable.Columns.Count > 1)
                        {
                            index++;
                            line = index.ToString() + "," + line;
                            var values = line.Split(',');
                            if (values.Length == dataTable.Columns.Count)
                            {
                                var row = dataTable.NewRow();
                                for (int i = 0; i < dataTable.Columns.Count; i++)
                                {
                                    row[i] = values[i];
                                }
                                dataTable.Rows.Add(row);
                            }
                            else
                            {

                            }
                        }
                        else
                        {
                            var row = dataTable.NewRow();
                            row[0] = line;
                            dataTable.Rows.Add(row);
                        }
                    
                   
                   
                    }
                }
                else
                {
                    string[] lines = File.ReadAllLines(filePath);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        if (lines[i].EndsWith(","))
                        {
                            for (int j = i + 1; j < lines.Length; j++)
                            {
                                var values = lines[j].Split(',');
                                if (values.Length == dataTable.Columns.Count)
                                {
                                    var row = dataTable.NewRow();
                                    for (int k = 0; k < dataTable.Columns.Count; k++)
                                    {
                                        row[k] = values[k];
                                    }
                                    dataTable.Rows.Add(row);
                                }
                                i = j;
                            }

                        }
                    }


                }
            }

        }        
        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (!File.Exists(Reportfile))
            {
                MessageBox.Show("No Exist File");//sẽ làm checkfile từ database sau
                return;
            }
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string savePath = folderBrowserDialog.SelectedPath;
                    string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + txt_PanelNo.Text + "_Report.csv";
                    string destinationFilePath = Path.Combine(savePath, nameFileSave);
                    try
                    {                       
                        File.Copy(Reportfile, destinationFilePath, true); 
                        MessageBox.Show($"File đã được sao lưu thành công đến {destinationFilePath}");
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"Lỗi ngoại lệ xảy ra khi sao lưu file: {ex.Message}");
                    }

                }
            }
        }

        private void btnExportTopIts_Click(object sender, EventArgs e)
        {
            if (!File.Exists(ITSfile))
            {
                MessageBox.Show("No Exist File");//sẽ làm checkfile từ database sau
                return;
            }
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
               
                    string savePath = CommonData.ProgSetting.PathItsDownload;
                    string nameFileSave = txtModel.Text + "_" + txt_LotID.Text +"_"+txt_layer.Text+"_"+Side+ "-80" + "_" + txt_PanelNo.Text +"_"+CommonData.CurUser.UserID + "_PAVIS3_VMS_"+ DateTime.Now.ToString("yyyyMMdd") + DateTime.Now.ToString("hhmmss")+".dat";
                    string destinationFilePath = Path.Combine(savePath, nameFileSave);
                    try
                    {                     
                        File.Copy(ITSfile, destinationFilePath, true); 
                        MessageBox.Show($"File đã được sao lưu thành công đến {destinationFilePath}");
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"Lỗi ngoại lệ xảy ra khi sao lưu file: {ex.Message}");
                    }

                
            }
        }

        private void btnExportBottomIts_Click(object sender, EventArgs e)
        {
            if (!File.Exists(ITSfile))
            {
                MessageBox.Show("No Exist File");//sẽ làm checkfile từ database sau
                return;
            }
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {

                string savePath = CommonData.ProgSetting.PathItsDownload;
                string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + txt_layer.Text + "_" + Side + "-80" + "_" + txt_PanelNo.Text + "_" + CommonData.CurUser.UserID + "_PAVIS3_VMS_" + DateTime.Now.ToString("yyyyMMdd") + DateTime.Now.ToString("hhmmss") + ".dat";
                string destinationFilePath = Path.Combine(savePath, nameFileSave);
                try
                {                    
                    File.Copy(ITSfile, destinationFilePath, true);
                    MessageBox.Show($"File đã được sao lưu thành công đến {destinationFilePath}");
                }
                catch (IOException ex)
                {
                    MessageBox.Show($"Lỗi ngoại lệ xảy ra khi sao lưu file: {ex.Message}");
                }


            }
        }

        private void btnExportClassificationStatus_Click(object sender, EventArgs e)
        {
            if (!File.Exists(Classfile))
            {
                MessageBox.Show("No Exist File");//sẽ làm checkfile từ database sau
                return;
            }
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)//hiển thị folder muốn lưu trữ file
                {
                    string savePath = folderBrowserDialog.SelectedPath;
                    string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + txt_PanelNo.Text+ txt_layer.Text + "_HoleClassificationStatus.csv";
                    string destinationFilePath = Path.Combine(savePath, nameFileSave);
                    try
                    {                        
                        File.Copy(Classfile, destinationFilePath, true);
                        MessageBox.Show($"File đã được sao lưu thành công đến {destinationFilePath}");
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"Lỗi ngoại lệ xảy ra khi sao lưu file: {ex.Message}");
                    }

                }
            }
        }

        private void dgvClassificatedSearchInfo_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //xử lý mới ở đây

        }
    }
}
