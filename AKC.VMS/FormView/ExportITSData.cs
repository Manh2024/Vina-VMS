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
            string jobID = row.Cells[colsNameClassificated.JobID].Value.NullString();
            Side = row.Cells[colsNameClassificated.Side].Value.NullString();
            txtModel.Text = tool;
            txt_JobID.Text = jobID;
            txt_RecipeID.Text = recipeID;
            txt_LotID.Text = lotID;
            txt_layer.Text = layer;
            var path = Path.Combine(CommonData.ProgSetting.PathImage, y, m, d, tool, lotID, panelNo, layer, "CSV");
            SetWorkPanelInfoList(path);
        }
        private void SetWorkPanelInfoList(string pathfile)//lấy dữ liệu cho vào list
        {
            dataTable.Clear();
            topITStable.Clear();
            botITStable.Clear();
            classtable.Clear();
            string[] datFiles = Directory.GetFiles(pathfile, "*.dat");
            resultfile = pathfile + @"\" + Side + "Result.dat";
            Classfile = pathfile + @"\" + Side + "Classificate.dat";
            ITSfile = pathfile + @"\" + Side + "ITS.dat";
            if (CheckFilesInFolder(resultfile, Classfile, ITSfile))//nếu file còn đủ
            {
                if (Side == "T")
                {
                    TopInspectionEnd = "End";
                    TopClassificationEnd = "End";
                }
                else
                {
                    BottomInspectionEnd = "End";
                    BottomClassificationEnd = "End";
                }
                string[] sideResult = File.ReadAllLines(resultfile);
                string[] sideClassification = File.ReadAllLines(Classfile);
                string[] sideITS = File.ReadAllLines(ITSfile);
                UpdateInfor(sideResult, sideClassification, sideITS);//update cho phần hiển thị thông tin                                             
            }
        }
        private void UpdateInfor(string[] sideResult, string[] sideClassification, string[] sideITS)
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
            LoadCsvToDataTable(Classfile, classtable);            
            if (Side == "T") LoadCsvToDataTable(ITSfile, topITStable);
            else LoadCsvToDataTable(ITSfile, botITStable);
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

        private void LoadCsvToDataTable(string filePath, DataTable dataTable)
        {
            int index = 0;
            using (var reader = new StreamReader(filePath))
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

        }
    }
}
