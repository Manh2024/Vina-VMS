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
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Web.UI.WebControls;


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
        string Panel;
        string Layer;
        private bool gridChklag = false;
        public class DataInfor
        {
            public DataInfor(string panel,string layer,string side,string date,string time,string Result, string Classificate, string Report, string ITS)
            {
                Layer = layer;
                PanelNo = panel;
                Side = side;
                Date = date;
                Time = time;
                Result_path = Result;
                Classificate_path = Classificate;
                Report_path = Report;
                ITS_path = ITS;
            }

            public string Result_path { set; get; }
            public string Classificate_path { set; get; }
            public string Report_path { set; get; }
            public string ITS_path { set; get; }
            public string Side { set; get; }
            public string Layer { set; get; }
            public string PanelNo { set; get; }
            public string Date { set; get; }
            public string Time { set; get; }
        }
        List<DataInfor> listDataInfor;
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
            btnITSReport.Enabled = false;
            btnClassifiicateReport.Enabled = false;
            btnResult.Enabled = false;
            btnExportReport.Enabled = false;
            btnExportTopIts.Enabled = false;
            btnExportBottomIts.Enabled = false;
            btnExportClassificationStatus.Enabled = false;
            gdvworkPanelInfor.Rows.Clear();
            dgvtotalInfor.Rows.Clear();
            dataTable.Clear();
            topITStable.Clear();
            botITStable.Clear();
            classtable.Clear();
            reportttable.Clear();
            txtModel.Clear();
            txt_LotID.Clear();
            txt_JobID.Clear();
            txt_RecipeID.Clear();            
            using (var tb = DbMethod.LoadTableClassificatedSearchLotID(new ParamsValue(txtLotID.Text, txtTool.Text, txtRecipeID.Text, txtJobID.Text, "", "", dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"))))
            {
                dgvClassificatedSearchInfo.DataSource = tb;
            }

        }

        private void dataGridViewCustom6_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
       
        
     /*   private void UpdateInfor(string[] sideResult, string[] sideClassification, string[] sideITS,string[] sideReport,string Side)
        {
            LoadFileToGridview(gdvworkPanelInfor, listDataInfor);            
            LoadCsvToDataTable(Classfile, classtable,true);            
            if (Side == "T") LoadCsvToDataTable(ITSfile, topITStable, true );
            else LoadCsvToDataTable(ITSfile, botITStable, true);
            LoadCsvToDataTable(Reportfile, reportttable, false);

        }*/

        private void frmExportITSData_Load(object sender, EventArgs e)
        {
            var tbkccReport = CommonData.ColsNameTable.tbKCCReport;
            var tbItsInfor = CommonData.ColsNameTable.tbItsInfor;
            var tbClassStatusInfor = CommonData.ColsNameTable.tbClassStatusInfo;
            var tbtopITSinfor=CommonData.ColsNameTable. tbTopITSinfor;
            var tbbotITSinfor = CommonData.ColsNameTable.tbBotITSinfor;
            dgvClassificatedSearchInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvtotalInfor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;//dgvtotalInfor
            gdvworkPanelInfor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CreateDataTable(dgvReport, tbkccReport, reportttable);           
            CreateDataTable(dgvClassificationReport, tbClassStatusInfor, classtable);
            CreateDataTable(dgvTopITSReport,tbtopITSinfor,topITStable );
            CreateDataTable(dgvbotITSReport, tbbotITSinfor, botITStable);
            gdvworkPanelInfor.CellPainting += gdvworkPanelInfor_CellPainting;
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
            foreach (var prop in a.GetType().GetProperties())
            {
                dataTable.Columns.Add(prop.GetValue(a)?.ToString() ?? prop.Name, typeof(string));
            }

            dgv.Dock = DockStyle.Fill;
            dgv.DataSource = dataTable;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);            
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
                                row.ItemArray = values;
                                /*for (int i = 0; i < dataTable.Columns.Count; i++)
                                {
                                    row[i] = values[i];
                                }*/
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
                                    row.ItemArray = values;
                                  /*  for (int k = 0; k < dataTable.Columns.Count; k++)
                                    {
                                        row[k] = values[k];
                                    }*/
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
            FolderPicker folderPicker = new FolderPicker();
            DialogResult result;
            string path;
            result = folderPicker.ShowDialog();
            if (result == DialogResult.OK)
                {
                path = folderPicker.ResultPath;
                string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + Panel + "_Report.csv";
                    string destinationFilePath = Path.Combine(path, nameFileSave);
                    try
                    {                       
                        File.Copy(Reportfile, destinationFilePath, true); 
                        MessageBox.Show($"Successfully Exported file to {destinationFilePath}");
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"An exception error occurred: {ex.Message}");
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
            
            string savePath = CommonData.ProgSetting.PathItsDownload;
            string nameFileSave = txtModel.Text + "_" + txt_LotID.Text +"_"+Layer+"_"+Side+ "-80" + "_" + Panel +"_"+CommonData.CurUser.UserID + "_PAVIS3_VMS_"+ DateTime.Now.ToString("yyyyMMdd") + DateTime.Now.ToString("hhmmss")+".dat";
            string destinationFilePath = Path.Combine(savePath, nameFileSave);
            try
            {                     
                File.Copy(ITSfile, destinationFilePath, true); 
                MessageBox.Show($"Successfully Exported file to {destinationFilePath}");
            }
            catch (IOException ex)
            {
                MessageBox.Show($"An exception error occurred: {ex.Message}");
            }                            
        }

        private void btnExportBottomIts_Click(object sender, EventArgs e)
        {           
            
        }

        private void btnExportClassificationStatus_Click(object sender, EventArgs e)
        {
            if (!File.Exists(Classfile))
            {
                MessageBox.Show("No Exist File");//sẽ làm checkfile từ database sau
                return;
            }
            FolderPicker folderPicker = new FolderPicker();
            DialogResult result;
            string path;
            result = folderPicker.ShowDialog();
            if (result== DialogResult.OK)//hiển thị folder muốn lưu trữ file
                {
                    path = folderPicker.ResultPath;
                    string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + Panel+"_"+ Layer + "_HoleClassificationStatus.csv";
                    string destinationFilePath = Path.Combine(path, nameFileSave);
                    try
                    {                        
                        File.Copy(Classfile, destinationFilePath, true);
                        MessageBox.Show($"Successfully Exported file to {destinationFilePath}");
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"An exception error occurred: {ex.Message}");
                    }

                }
            
        }
        //xây dựng kiểu dữ liệu listData
        
        private void dgvClassificatedSearchInfo_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)/////////////////////////
        {
            //
            dataTable.Clear();
            topITStable.Clear();
            botITStable.Clear();
            classtable.Clear();
            reportttable.Clear();
            btnITSReport.Enabled = true;
            btnClassifiicateReport.Enabled = true;
            btnResult.Enabled = true;
            btnExportReport.Enabled = false;
            btnExportTopIts.Enabled = false;
            btnExportBottomIts.Enabled = false;
            btnExportClassificationStatus.Enabled = false;
            if (e.RowIndex < 0) return;
           
            var dgvclassificated = sender as DataGridView;
            var row = dgvclassificated.Rows[e.RowIndex];
            var colsNameClassificated = CommonData.ColsNameTable.TbClassificatedWorkInfo;           
            string tool = row.Cells[colsNameClassificated.Tool].Value.NullString();
            string lotID = row.Cells[colsNameClassificated.LotID].Value.NullString();           
            string recipeID = row.Cells[colsNameClassificated.RecipeID].Value.NullString();            
            string jobID = row.Cells[colsNameClassificated.JobID].Value.NullString();

            var ResultbyPanel = DbMethod.GetPanelByLotClassificated(lotID,tool);
            listDataInfor = new List<DataInfor>();
            for(int i=0;i< ResultbyPanel.Rows.Count;i++) 
            {
                string date = ResultbyPanel.Rows[i]["HDate"].ToString();
                string time = ResultbyPanel.Rows[i]["HTime"].ToString();
                string y = date.Substring(0, 4);
                string m = date.Substring(4, 2);
                string d = date.Substring(6, 2);               
                var path = Path.Combine(CommonData.ProgSetting.PathImage, y, m, d, tool, lotID);//, panelNo, layer, "CSV"                                                                                                    
                var result = Path.Combine(path, ResultbyPanel.Rows[i]["PanelNo"].ToString(), ResultbyPanel.Rows[i]["Layer"].ToString(), "CSV", ResultbyPanel.Rows[i]["Side"].ToString() + "Result.11");
                var classificate = Path.Combine(path, ResultbyPanel.Rows[i]["PanelNo"].ToString(), ResultbyPanel.Rows[i]["Layer"].ToString(), "CSV", ResultbyPanel.Rows[i]["Side"].ToString() + "Classificate.11");
                var ITS = Path.Combine(path, ResultbyPanel.Rows[i]["PanelNo"].ToString(), ResultbyPanel.Rows[i]["Layer"].ToString(), "CSV", ResultbyPanel.Rows[i]["Side"].ToString() + "ITS.11");
                var report = Path.Combine(path, ResultbyPanel.Rows[i]["PanelNo"].ToString(), ResultbyPanel.Rows[i]["Layer"].ToString(), "CSV", ResultbyPanel.Rows[i]["Side"].ToString() + "Report.11");
                var side = ResultbyPanel.Rows[i]["Side"].ToString();
                var layer = ResultbyPanel.Rows[i]["Layer"].ToString();
                var panel = ResultbyPanel.Rows[i]["PanelNo"].ToString();
                listDataInfor.Add(new DataInfor(panel, layer, side,date,time, result, classificate, report, ITS));               
            }                           
            txtModel.Text = tool;
            txt_JobID.Text = jobID;
            txt_RecipeID.Text = recipeID;
            txt_LotID.Text = lotID;
            LoadFileToGridview(gdvworkPanelInfor, listDataInfor);
        }       
        private void LoadFileToGridview(DataGridViewCustom gdvInfor, List<DataInfor> listDataInfor)
        {
            int totalUnit = 0;
            int totaldeUnit = 0;
            int totalyUnit=0;
            int totalStrip = 0;
            int totaldeStrip = 0;
            int totalyStrip=0;
            int totaldePanel=0;
            gdvInfor.Rows.Clear();
            dgvtotalInfor.Rows.Clear();
            for (int k = 0; k < listDataInfor.Count; k++)
            {
              
                if (listDataInfor[k].Side == "T")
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
                gdvInfor.Rows.Add();              
                string[] sideResult = File.ReadAllLines(listDataInfor[k].Result_path);               
                gdvInfor.Rows[k].Cells["PanelNo"].Value = sideResult[0];         
                gdvInfor.Rows[k].Cells["Top_Classification_End"].Value = TopClassificationEnd;
                gdvInfor.Rows[k].Cells["Top_Inspection_End"].Value = TopInspectionEnd;
                gdvInfor.Rows[k].Cells["BTM_Classification_End"].Value = BottomClassificationEnd;
                gdvInfor.Rows[k].Cells["BTM_Inspection_End"].Value = BottomInspectionEnd;
                gdvInfor.Rows[k].Cells["Total_Unit"].Value = sideResult[1];
                totalUnit = totalUnit + int.Parse(sideResult[1]);
                gdvInfor.Rows[k].Cells["Defect_Unit"].Value = sideResult[2];
                totaldeUnit = totaldeUnit + int.Parse(sideResult[2]);
                gdvInfor.Rows[k].Cells["Yeild_Unit"].Value = sideResult[3];                           
                gdvInfor.Rows[k].Cells["Total_Strip"].Value = sideResult[4];
                totalStrip = totalStrip + int.Parse(sideResult[4]);
                gdvInfor.Rows[k].Cells["Defect_Strip"].Value = sideResult[5];
                totaldeStrip = totaldeStrip + int.Parse(sideResult[5]);                
                gdvInfor.Rows[k].Cells["Yeild_Strip"].Value = sideResult[6];                
                gdvInfor.Rows[k].Cells["Defect_Panel"].Value = sideResult[7];
                totaldePanel = totaldePanel + int.Parse(sideResult[7]);
                gdvInfor.Rows[k].Cells["chk"].Value =false;
                gdvInfor.Rows[k].Cells["Date"].Value = listDataInfor[k].Date;
                gdvInfor.Rows[k].Cells["Time"].Value = listDataInfor[k].Time;
                DataGridViewCellStyle style = new DataGridViewCellStyle();
                style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                foreach (DataGridViewCell cell in gdvInfor.Rows[k].Cells)
                {
                    cell.Style = style;
                }
            }
            int rowIndex = dgvtotalInfor.Rows.Add();
            DataGridViewRow row = dgvtotalInfor.Rows[rowIndex];

            double Unitpercentage = (double)totaldeUnit * 100 / (double)totalUnit;
            double Unitresult = 100 - Unitpercentage;
            double UnitroundedResult = Math.Round(Unitresult, 2);

            double Strippercentage = (double)totaldeStrip * 100 / (double)totalStrip;
            double Stripresult = 100 - Strippercentage;
            double StriproundedResult = Math.Round(Stripresult, 2);

            row.Cells["LotTotalUnit"].Value = totalUnit.ToString();
            row.Cells["LotTotalDefectUnit"].Value = totaldeUnit.ToString();
            row.Cells["LotTotalYeildUnit"].Value = UnitroundedResult.ToString()+"%";
            row.Cells["LotTotalStrip"].Value = totalStrip.ToString();
            row.Cells["LotTotalDefectStrip"].Value = totaldeStrip.ToString();
            row.Cells["LotTotalYeildStrip"].Value = StriproundedResult.ToString()+"%";
            row.Cells["LotTotalPanelDefect"].Value = totaldePanel.ToString();
            //dgvtotalInfor.Rows.Add(row);
        }

        private void gdvworkPanelInfor_CellClick(object sender, DataGridViewCellEventArgs e)//click
        {
            btnExportReport.Enabled = true;            
            btnExportClassificationStatus.Enabled = true;
            if (e.RowIndex <0) return;
            
                var row = gdvworkPanelInfor.Rows[e.RowIndex];
                topITStable.Clear();
                botITStable.Clear();
                classtable.Clear();
                reportttable.Clear();
            for (int i = 0; i < listDataInfor.Count; i++)
            {
                if (listDataInfor[i].PanelNo ==  row.Cells["PanelNo"].Value.NullString()&& listDataInfor[i].Date == row.Cells["Date"].Value.NullString()&&listDataInfor[i].Time == row.Cells["Time"].Value.NullString())
                {
                    LoadCsvToDataTable(listDataInfor[i].Classificate_path, classtable, true);
                    Classfile = listDataInfor[i].Classificate_path;
                    ITSfile = listDataInfor[i].ITS_path;
                    Reportfile = listDataInfor[i].Report_path;
                    Side = listDataInfor[i].Side;
                    Layer = listDataInfor[i].Layer;
                    Panel = listDataInfor[i].PanelNo;
                    if (listDataInfor[i].Side == "T")
                    {
                        btnExportTopIts.Enabled = true;
                        btnExportBottomIts.Enabled = false;
                        LoadCsvToDataTable(listDataInfor[i].ITS_path, topITStable, true);

                    }
                    else
                    {
                        btnExportTopIts.Enabled = false;
                        btnExportBottomIts.Enabled = true;
                        LoadCsvToDataTable(listDataInfor[i].ITS_path, botITStable, true);
                    }
                    LoadCsvToDataTable(listDataInfor[i].Report_path, reportttable, false);
                }
            
        }
          
        }

        private void gdvworkPanelInfor_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex == -1 && ! gridChklag)
            {
                e.PaintBackground(e.ClipBounds, false);

                Point pt = e.CellBounds.Location; 

                int nChkBoxWidth = 15;
                int nChkBoxHeight = 15;
                int offsetx = (e.CellBounds.Width - nChkBoxWidth) / 2;
                int offsety = (e.CellBounds.Height - nChkBoxHeight) / 2;                                            
                pt.X += offsetx;
                pt.Y += offsety;

                System.Windows.Forms.CheckBox cb = new System.Windows.Forms.CheckBox();
                cb.Size = new Size(nChkBoxWidth, nChkBoxHeight);
                cb.Location = pt;
                cb.CheckedChanged += new EventHandler(gridtPanelResultList_HeaderCheckedChanged);

                ((DataGridView)sender).Controls.Add(cb);
                gridChklag = true;
                e.Handled = true;
            }
        }
        private void gridtPanelResultList_HeaderCheckedChanged(object sender, EventArgs e)//chekc vào dòng muốn lấy dữ liệu
        {
            foreach (DataGridViewRow row in gdvworkPanelInfor.Rows)
            {
                row.Cells["chk"].Value = ((System.Windows.Forms.CheckBox)sender).Checked;
            }
        }      
        private void gdvworkPanelInfor_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }        

            if (e.ColumnIndex == 0)
            {              
                DataGridViewCell cell = gdvworkPanelInfor.Rows[e.RowIndex].Cells[e.ColumnIndex];
                bool currentValue = cell.Value != null && (bool)cell.Value;
                cell.Value = !currentValue;
            }
        }
        

        private void btITSReport_Click(object sender, EventArgs e)
        {           
            List<string> slPanle=new List<string>();
            for(int i=0;i< gdvworkPanelInfor.Rows.Count;i++)
            {
                if (bool.Parse(gdvworkPanelInfor.Rows[i].Cells["chk"].Value.ToString()))
                {
                    slPanle.Add(gdvworkPanelInfor.Rows[i].Cells["PanelNo"].Value.ToString());
                }
            }
            if (slPanle.Count <= 0)
            {
                MessageBox.Show("Please select the data to generate the report!");
                return;
            }
            //_HoleClassificationStatus         
            bool hasError = false;                  
            string   path = Path.Combine(CommonData.ProgSetting.PathItsDownload,txtModel.Text);
            Directory.CreateDirectory(path);
            foreach (var element in listDataInfor)
                {                    
                    if (slPanle.Contains(element.PanelNo))
                    {
                    string nameFileSave =txt_LotID.Text + "_" + element.Layer + "_" + element.Side + "-80" + "_" + element.PanelNo + "_" + CommonData.CurUser.UserID + "_PAVIS3_VMS_" + element.Date +"_"+element.Time+ ".dat";                    
                        try
                        {                            
                        var path_des = Path.Combine(path, nameFileSave);                       
                        File.Copy(element.ITS_path, path_des, true);                            
                        }
                        catch (Exception ex)
                        {
                            hasError=true;
                            MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                        }
                        
                    }
                   
                }
                if (!hasError) MessageBox.Show($"Successfully Exported!");
            
        }

        private void btClassifiicateReport_Click(object sender, EventArgs e)
        {
            List<string> slPanle = new List<string>();
            for (int i = 0; i < gdvworkPanelInfor.Rows.Count; i++)
            {
                if (bool.Parse(gdvworkPanelInfor.Rows[i].Cells["chk"].Value.ToString()))
                {
                    slPanle.Add(gdvworkPanelInfor.Rows[i].Cells["PanelNo"].Value.ToString());
                }
            }
            if (slPanle.Count <= 0)
            {
                MessageBox.Show("Please select the data to generate the report!");
                return;
            }           
            FolderPicker folderPicker = new FolderPicker();
            DialogResult result;
            bool hasError = false;
            string path;
            result = folderPicker.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = folderPicker.ResultPath;
                foreach (var element in listDataInfor)
                {
                    if (slPanle.Contains(element.PanelNo))
                    {
                        
                        string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + element.PanelNo + "_" + element.Layer+"_"+ element.Date+element.Time+"_"+element.Side+"HoleClassificationStatus.csv";
                        try
                        {
                            
                            var path_des = Path.Combine(path, nameFileSave);
                            File.Copy(element.Classificate_path, path_des, true);
                            
                        }
                        catch (Exception ex)
                        {
                            hasError = true;
                            MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                        }

                    }

                }
                if (!hasError) MessageBox.Show($"Successfully Exported!");
            }
        }

        private void btResult_Click(object sender, EventArgs e)
        {
            List<string> slPanle = new List<string>();
            for (int i = 0; i < gdvworkPanelInfor.Rows.Count; i++)
            {
                if (bool.Parse(gdvworkPanelInfor.Rows[i].Cells["chk"].Value.ToString()))
                {
                    slPanle.Add(gdvworkPanelInfor.Rows[i].Cells["PanelNo"].Value.ToString());
                }
            }
            if (slPanle.Count <= 0)
            {
                MessageBox.Show("Please select the data to generate the report!");
                return;
            }
            //_HoleClassificationStatus
            FolderPicker folderPicker = new FolderPicker();
            DialogResult result;
            string path;
            result = folderPicker.ShowDialog();
            bool hasError = false;
            if (result == DialogResult.OK)
            {
                path = folderPicker.ResultPath;
                foreach (var element in listDataInfor)
                {
                    if (slPanle.Contains(element.PanelNo))
                    {
                        string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + element.PanelNo+"_"+element.Layer+"_"+element.Date+element.Time+"_" + element.Side+ "Report.csv";                    
                        try
                        {
                            var path_des = Path.Combine(path, nameFileSave);
                            File.Copy(element.Report_path, path_des, true);
                            
                        }
                        catch (Exception ex)
                        {
                            hasError = true;
                            MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                        }

                    }

                }
                if(!hasError) MessageBox.Show($"Successfully Exported!");

            }
        }
        
    }
}
