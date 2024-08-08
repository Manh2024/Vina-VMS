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

namespace AKC.VMS.FormView
{
    public partial class frmExportITSData : FormBase
    {
        DataTable dataTable = new DataTable();
        string TopInspectionEnd = "NO";
        string TopClassificationEnd = "NO";
        string BottomInspectionEnd = "NO";
        string BottomClassificationEnd = "NO";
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
            string layer= row.Cells[colsNameClassificated.Layer].Value.NullString();
            string recipeID = row.Cells[colsNameClassificated.RecipeID].Value.NullString();
            string jobID = row.Cells[colsNameClassificated.JobID].Value.NullString();
            txtModel.Text = tool;
            txt_JobID.Text = jobID;
            txt_RecipeID.Text = recipeID;
            txt_LotID.Text = lotID;
            txt_layer.Text = layer;
            var path = Path.Combine(CommonData.ProgSetting.PathImage, y, m, d, tool, lotID, panelNo, layer,"CSV");          
            SetWorkPanelInfoList(path);
        }   
        private void SetWorkPanelInfoList(string pathfile)//lấy dữ liệu cho vào list
        {
            dataTable.Clear();
            string[] datFiles = Directory.GetFiles(pathfile, "*.dat");
            string topside = pathfile + @"\TResult.dat";
            string botside = pathfile + @"\BResult.dat";
            if (datFiles.Length >= 3)//nếu file còn đủ
            {
                if (datFiles.Contains(topside))//nếu tồn tại file TITS.11
                {
                    TopInspectionEnd = "End";
                    TopClassificationEnd = "End";
                    string[] TResult = File.ReadAllLines(topside);
                    UpdateInfor(TResult);
                }              
                else if (File.Exists(botside))
                {
                    BottomInspectionEnd = "End";
                    BottomClassificationEnd = "End";                  
                }
            }                    
        }
        private void UpdateInfor(string[] a)
        {            
            DataRow row = dataTable.NewRow();
            row["Panel No"] = a[8];
            row["Top Classification End"] =TopClassificationEnd;
            row["Top Inspection End"] = TopInspectionEnd;
            row["BTM Classification End"] = BottomClassificationEnd;
            row["BTM Inspection End"] =  BottomInspectionEnd;
            row["Total Unit"] = a[1];
            row["Defect Unit"] = a[2];
            row["Yeild Unit"] = a[3];
            row["Total Strip"] = a[4];
            row["Defect Strip"] = a[5];
            row["Yeild Strip"] = a[6];
            row["Defect Panel"] = a[7];
            dataTable.Rows.Add(row);
        }

        private void frmExportITSData_Load(object sender, EventArgs e)
        {
            string[] headers = { "Panel No", "Top Inspection End", "Top Classification End", "BTM Inspection End", "BTM Classification End", "Total Unit", "Defect Unit", "Yeild Unit", "Total Strip", "Defect Strip", "Yeild Strip", "Defect Panel" };            
            foreach (string header in headers)
            {
                dataTable.Columns.Add(header, typeof(string));
            }
            gdvworkPanelInfor.DataSource = dataTable;
        }
    }
}
