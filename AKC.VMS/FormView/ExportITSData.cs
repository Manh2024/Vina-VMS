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
using System.DirectoryServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using AKC.VMS.FormDialog;
using System.Diagnostics;
using System.Xml.Linq;
using System.Management.Instrumentation;
using System.Linq.Expressions;

namespace AKC.VMS.FormView
{
    
    public partial class frmExportITSData : FormBase
    {
        frmDetailDefect frmdetailDefect = new frmDetailDefect();
        DataTable dataTable = new DataTable();
        DataTable topITStable = new DataTable();
        DataTable botITStable = new DataTable();
        DataTable classtableTop = new DataTable();
        DataTable classtableBottom = new DataTable();
        DataTable reportttableTop = new DataTable();
        DataTable reportttableBottom = new DataTable();               
        string TopInspectionEnd = "NO";
        string TopClassificationEnd = "NO";
        string BottomInspectionEnd = "NO";
        string BottomClassificationEnd = "NO";
        string sidetop;
        string sidebottom;
        string resultfileTop;
        string ClassfileTop;
        string ITSfileTop;
        string ReportfileTop;
        string resultfileBottom;
        string ClassfileBottom;
        string ITSfileBottom;
        string ReportfileBottom;
        string Panel;
        string LayerTop;
        string LayerBottom;
        private bool gridChklag = false;
        string ITSFileTopOnSV;
        string ITSFileBottomOnSV;
        public class DataInfor
        {
            public DataInfor(string panel, string layer_Top, string layer_Bottom, string end_Top, string end_Bottom, string date, string ResultTop, string ClassificateTop, string ReportTop, string ITSTop, string ResultBottom, string ClassificateBottom, string ReportBottom, string ITSBottom, string ITSTopsv,string ITSBottomsv)
            {
                Layer_Top = layer_Top;
                Layer_Bottom = layer_Bottom;
                PanelNo = panel;
                End_Top = end_Top;
                End_Bottom = end_Bottom;
                Date = date;
                Result_path_Top = ResultTop;
                Classificate_path_Top = ClassificateTop;
                Report_path_Top = ReportTop;
                ITS_path_Top = ITSTop;
                Result_path_Bottom = ResultBottom;
                Classificate_path_Bottom = ClassificateBottom;
                Report_path_Bottom = ReportBottom;
                ITS_path_Bottom = ITSBottom;
                ITS_path_Bottom_SV = ITSBottomsv;
                ITS_path_Top_SV = ITSTopsv;
            }

            public string Result_path_Top { set; get; }
            public string Classificate_path_Top { set; get; }
            public string Report_path_Top { set; get; }
            public string ITS_path_Top { set; get; }
            public string Result_path_Bottom { set; get; }
            public string Classificate_path_Bottom { set; get; }
            public string Report_path_Bottom { set; get; }
            public string ITS_path_Bottom { set; get; }
            public string End_Top { set; get; }
            public string End_Bottom { set; get; }
            public string Layer_Top { set; get; }
            public string Layer_Bottom { set; get; }
            public string PanelNo { set; get; }
            public string Date { set; get; }
            public string ITS_path_Top_SV { set; get; }
            public string ITS_path_Bottom_SV { set; get; }
        }
        List<DataInfor> listDataInfor;
        public class LayerOverAll
        {
            public LayerOverAll(int TotalUnit = 0, int TotalUnitDefect = 0, double YeildTotalUnit = 0, int TotalStrip = 0, int TotalStripDefect = 0, double YeildTotalStrip = 0, int TotalPanelDefect = 0,int TotalDefect=0, Dictionary<string, int> DefectbyCode =null)
            {
                totalUnit = TotalUnit;
                totalUnitDefect = TotalUnitDefect;
                yeilTotalUnit = YeildTotalUnit;
                totalStrip = TotalStrip;
                totalStripDefect = TotalStripDefect;
                yeildTotalStrip = YeildTotalStrip;
                totalPanelDefect = TotalPanelDefect;
                totalDefect = TotalDefect;
                defectbyCode = DefectbyCode;
            }
            public int totalUnit { set; get; }
            public int totalUnitDefect { set; get; }
            public double yeilTotalUnit { set; get; }
            public int totalStrip { set; get; }
            public int totalStripDefect { set; get; }
            public double yeildTotalStrip { set; get; }
            public int totalPanelDefect { set; get; }
            public int totalDefect { set; get; }
            public Dictionary<string,int> defectbyCode { set; get; }
        }
        List<string> TopLayer;
        List<string> BottomLayer;
        LayerOverAll TopLayerOverAll;
        LayerOverAll BottomLayerOverAll;
        int TotalStrip = 0;
        int TotalUnit = 0;
        public class ProductTable
        {
            // Khai báo thuộc tính DataTable
            public DataTable DTable { get; set; }

            public ProductTable()
            {               
                DTable = new DataTable();
                DTable.Columns.Add("Class ID", typeof(string));
                DTable.Columns.Add("Class Name", typeof(string));
                DTable.Columns.Add("Quantity", typeof(int));
            }
        }
        ProductTable top_tbDefectDetail;
        ProductTable bot_tbDefectDetail;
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
        private void btnInit()
        {
            btnTopClassification.Enabled = false;
            btnBottomClassification.Enabled = false;
            btnTopReport.Enabled = false;
            btnBottomReport.Enabled = false;
            btnExportTopIts.Enabled = false;
            btnExportBottomIts.Enabled = false;        
            topITStable.Clear();
            botITStable.Clear();
            classtableTop.Clear();
            classtableBottom.Clear();
            reportttableTop.Clear();
            reportttableBottom.Clear();

        }
        private void btnSearchClassificated_Click(object sender, EventArgs e)
        {
            //search thông tin dữ liệu mà đã được Phân loại
            btnITSReport.Enabled = false;
            btnClassifiicateReport.Enabled = false;
            btnResult.Enabled = false;
            btnTopDetail.Enabled = false;
            btnBotDetail.Enabled = false;
            gdvworkPanelInfor.Rows.Clear();
            dgvtotalInfor.Rows.Clear();
            dgvbotInfor.Rows.Clear();
            dataTable.Clear();
            txtModel.Clear();
            txt_LotID.Clear();
            txt_JobID.Clear();
            txt_RecipeID.Clear();
            btnInit();
            using (var tb = DbMethod.LoadTableClassificatedSearchLotID(new ParamsValue(txtLotID.Text, txtTool.Text, txtRecipeID.Text, txtJobID.Text, "", "", dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"))))
            {
                dgvClassificatedSearchInfo.DataSource = tb;
            }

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
            var tbtopITSinfor = CommonData.ColsNameTable.tbTopITSinfor;
            var tbbotITSinfor = CommonData.ColsNameTable.tbBotITSinfor;
            dgvClassificatedSearchInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvtotalInfor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;//dgvtotalInfor
            dgvbotInfor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gdvworkPanelInfor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CreateDataTable(dgvTopReport, tbkccReport, reportttableTop);
            CreateDataTable(dgvBottomReport, tbkccReport, reportttableBottom);
            CreateDataTable(dgvTopClass, tbClassStatusInfor, classtableTop);
            CreateDataTable(dgvBottomClass, tbClassStatusInfor, classtableBottom);
            CreateDataTable(dgvTopITSReport, tbtopITSinfor, topITStable);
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

        private void LoadCsvToDataTable(string filePath, DataTable dataTable, bool NotReport,bool addHeader)
        {
            int index = 0;
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)+@"\Template\";
            string tempFile = Path.Combine(documentsPath, @"dowload.csv");
            if (!Directory.Exists(documentsPath))
            {
                Directory.CreateDirectory(documentsPath);
            }
            File.Copy(filePath, tempFile, true);
            using (var reader = new StreamReader(tempFile))
            {
                if (addHeader)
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
                    else//report file
                    {
                        string[] lines = File.ReadAllLines(tempFile);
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
                else//không thêm header
                {
                    if (NotReport)//không phải kiểu file Report
                    {
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine();
                            if (dataTable.Columns.Count > 1)
                            {
                                index++;
                                line = index.ToString() + "," + line;
                                var values = line.Split(',');
                                if ((values.Length == dataTable.Columns.Count)&& (!values.Contains("Defect Name")))
                                {
                                    var row = dataTable.NewRow();
                                    row.ItemArray = values;                                  
                                    dataTable.Rows.Add(row);
                                }
                                else
                                {

                                }
                            }
                            else
                            {
                                if(!line.Contains("Total Hole") && (!line.Contains("Lot ID")))
                                {
                                    if (line.First().ToString() == ",") line = line.Remove(0,1);
                                    var row = dataTable.NewRow();
                                    row[0] = line;
                                    dataTable.Rows.Add(row);
                                }
                               
                            }



                        }
                    }
                    else//report file
                    {
                        string[] lines = File.ReadAllLines(tempFile);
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
                                        dataTable.Rows.Add(row);
                                    }
                                    i = j;
                                }

                            }
                        }


                    }
                }
                
            }
            try
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
            catch
            {

            }
        }
        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (!File.Exists(ReportfileBottom))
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
                string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + Panel.Replace("-", "") + "_B_Report.csv";
                string destinationFilePath = Path.Combine(path, nameFileSave);
                try
                {
                    if(chkAddHeader.Checked)
                    {
                        File.Copy(ReportfileBottom, destinationFilePath, true);
                    }
                    else
                    {
                        savetoFile(ReportfileBottom, destinationFilePath, "Lot ID", "Total Hole");
                    }
                    
                    var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        Process.Start(path);
                    };
                }
                catch (IOException ex)
                {
                    MessageBox.Show($"An exception error occurred: {ex.Message}");
                }

            }

        }

        private void btnExportTopIts_Click(object sender, EventArgs e)
        {
            try          
            {
                File.Copy(ITSFileTopOnSV, ITSfileTop, true);
            }
            catch
            {

            }
            Process.Start(Path.GetDirectoryName(ITSfileTop));
            //Modify to "open ITS File Path" 2024.Dec.05
            /*string savePath = CommonData.ProgSetting.PathItsDownload+ @"\"+txtModel.Text+ @"\"+Panel+ @"\"+LayerTop;// PathITS\ToolNo\PanelNo\Layer\LotID.csv
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }
            string nameFileSave = txt_LotID.Text+".csv";
            string destinationFilePath = Path.Combine(savePath, nameFileSave);          
            try
            {
                if(chkAddHeader.Checked)
                {
                    File.Copy(ITSfileTop, destinationFilePath, true);
                }
                else
                {
                    savetoFile(ITSfileTop, destinationFilePath, "Lot ID", "Total Hole");
                }
                var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    Process.Start(savePath);
                };
            }
            catch (IOException ex)
            {
                MessageBox.Show($"An exception error occurred: {ex.Message}");
            }*/
        }

        private void btnExportBottomIts_Click(object sender, EventArgs e)
        {
            bool checkfile = true;
            try            
            {
                File.Copy(ITSFileBottomOnSV, ITSfileBottom, true);
            }
            catch
            {

            }
            Process.Start(Path.GetDirectoryName(ITSfileBottom));
            //Modify to "open ITS File Path" 2024.Dec.05
            /*string savePath = CommonData.ProgSetting.PathItsDownload + @"\" + txtModel.Text + @"\" + Panel + @"\" + LayerBottom;// PathITS\ToolNo\PanelNo\Layer\LotID.csv
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }
            string nameFileSave = txt_LotID.Text + ".csv";
            string destinationFilePath = Path.Combine(savePath, nameFileSave);
            try
            {
                File.Copy(ITSfileBottom, destinationFilePath, true);
                var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    Process.Start(savePath);
                };
            }
            catch (IOException ex)
            {
                MessageBox.Show($"An exception error occurred: {ex.Message}");
            }*/
        }

        private void btnExportClassificationStatus_Click(object sender, EventArgs e)
        {
            if (!File.Exists(ClassfileBottom))
            {
                MessageBox.Show("No Exist File");//sẽ làm checkfile từ database sau
                return;
            }
            FolderPicker folderPicker = new FolderPicker();
            DialogResult result;
            string path;
            result = folderPicker.ShowDialog();
            if (result == DialogResult.OK)//hiển thị folder muốn lưu trữ file
            {
                path = folderPicker.ResultPath;
                string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + Panel.Replace("-", "") + "_" + LayerBottom + "_BHoleClassificationStatus.csv";
                string destinationFilePath = Path.Combine(path, nameFileSave);
                try
                {
                    if(chkAddHeader.Checked)
                    {
                        File.Copy(ClassfileBottom, destinationFilePath, true);
                    }
                    else
                    {
                        savetoFile(ClassfileBottom, destinationFilePath, "Defect Name", "Defect ID");
                    }
                    
                    var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        Process.Start(path);
                    };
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
            dataTable.Clear();
            if (e.RowIndex < 0) return;
            btnITSReport.Enabled = true;
            btnClassifiicateReport.Enabled = true;
            btnBotDetail.Enabled = true;
            btnTopDetail.Enabled = true;
            btnResult.Enabled = true;
            btnInit();
            SplashWaitForm.Show();
            var dgvclassificated = sender as DataGridView;
            var row = dgvclassificated.Rows[e.RowIndex];
            var colsNameClassificated = CommonData.ColsNameTable.TbClassificatedWorkInfo;
            string tool = row.Cells[colsNameClassificated.Tool].Value.NullString();
            string lotID = row.Cells[colsNameClassificated.LotID].Value.NullString();
            string recipeID = row.Cells[colsNameClassificated.RecipeID].Value.NullString();
            string jobID = row.Cells[colsNameClassificated.JobID].Value.NullString();

            var ResultbyPanel = DbMethod.GetPanelByLotClassificated(lotID, tool, jobID);
            listDataInfor = new List<DataInfor>();
            for (int i = 0; i < ResultbyPanel.Rows.Count; i++)
            {
                string date = ResultbyPanel.Rows[i]["HDate"].ToString();
                string y = date.Substring(0, 4);
                string m = date.Substring(4, 2);
                string d = date.Substring(6, 2);
                var path = Path.Combine(CommonData.ProgSetting.PathImage, y, m, d, tool, lotID);//, panelNo, layer, "CSV"
                var endTop = ResultbyPanel.Rows[i]["End_Top"].ToString();
                var endBottom = ResultbyPanel.Rows[i]["End_Bottom"].ToString();
                var layerTop = ResultbyPanel.Rows[i]["Layer_Top"].ToString();
                var layerBottom = ResultbyPanel.Rows[i]["Layer_Bottom"].ToString();
                var panel = ResultbyPanel.Rows[i]["PanelNo"].ToString();
                var panel_path = panel.Replace("-", "");
                var resultTop = "";
                var classificateTop = "";
                var ITSTop = "";
                var ITSTopS = "";
                var reportTop = "";
                var resultBottom = "";
                var classificateBottom = "";
                var ITSBottom = "";
                var ITSBottomS = "";
                var reportBottom = "";
                if (endTop == "End")
                {
                    resultTop = Path.Combine(path, panel_path, layerTop, "CSV", "TResult.11");
                    classificateTop = Path.Combine(path, panel_path, layerTop, "CSV", "TClassificate.11");
                    ITSTop = Path.Combine(CommonData.ProgSetting.PathItsDownload,tool , panel.Replace("-",""), layerTop, recipeID+"_"+lotID + "-"+panel.Replace("-","")+".csv");
                    reportTop = Path.Combine(path, panel_path, layerTop, "CSV", "TReport.11");
                    ITSTopS= Path.Combine(path, panel_path, layerTop, "CSV", "TITS.11");
                }

                if (endBottom == "End")
                {
                    resultBottom = Path.Combine(path, panel_path, layerBottom, "CSV", "BResult.11");
                    classificateBottom = Path.Combine(path, panel_path, layerBottom, "CSV", "BClassificate.11");
                    ITSBottom = Path.Combine(CommonData.ProgSetting.PathItsDownload, tool, panel.Replace("-", ""), layerBottom, recipeID + "_" + lotID +"-"+ panel.Replace("-", "") + ".csv");
                    ITSBottomS= Path.Combine(path, panel_path, layerBottom, "CSV", "BITS.11");
                    reportBottom = Path.Combine(path, panel_path, layerBottom, "CSV", "BReport.11");
                }

                listDataInfor.Add(new DataInfor(panel, layerTop, layerBottom, endTop, endBottom, date, resultTop, classificateTop, reportTop, ITSTop, resultBottom, classificateBottom, reportBottom, ITSBottom,ITSTopS,ITSBottomS));
            }
            txtModel.Text = tool;
            txt_JobID.Text = jobID;
            txt_RecipeID.Text = recipeID;
            txt_LotID.Text = lotID;
            LoadFileToGridview(gdvworkPanelInfor, listDataInfor);
            SplashWaitForm.Close();
        }
        private List<string> CombineItsTopBottom(List<string> itsTop, List<string> itsBottom)//combine Top and Bottom
        {
            List<string> list = new List<string>();
            List<string> result = new List<string>();
            list = list.Concat(itsTop).ToList();
            list = list.Concat(itsBottom).ToList();
            for (int i = 0; i < list.Count; i++)
            {
                if (!list[i].Contains(",Layer Top/Bottom,"))
                {
                    var cutlist = list[i].Split(',');
                    if (cutlist.Length > 7) result.Add(list[i]);
                }
              
            }
            return result;
        }
        private List<string> CombineTopBottomResult(List<string> topResult, List<string> bottomResult, List<string> itsTop, List<string> itsBottom)
        {
            List<string> result = new List<string>();
            if (topResult.Count == 0 && bottomResult.Count > 5)
            {
                TotalUnit = int.Parse(bottomResult[1].Split(',').Last());
                TotalStrip = int.Parse(bottomResult[4].Split(',').Last());
                result = bottomResult;
            }
            if (topResult.Count > 5 && bottomResult.Count == 0)
            {
                TotalUnit = int.Parse(topResult[1].Split(',').Last());
                TotalStrip = int.Parse(topResult[4].Split(',').Last());
                result = topResult;
            }
            if (topResult.Count > 5 && bottomResult.Count > 5)
            {
                TotalUnit = int.Parse(topResult[1].Split(',').Last());
                TotalStrip = int.Parse(topResult[4].Split(',').Last());
                result.Add(topResult[0].Split(',').Last());//panel
                result.Add(topResult[1].Split(',').Last());//totalunit
                var its = CombineItsTopBottom(itsTop, itsBottom);
                //xử lý trong đây
                var groupedData = new Dictionary<string, List<string>>();
                foreach (var entry in its)
                {
                    var parts = entry.Split(',');
                    var key = parts[4];

                    if (!groupedData.ContainsKey(key))
                    {
                        groupedData[key] = new List<string>();
                    }
                    groupedData[key].Add(entry);
                }
                
                int totalUnitDefect = 0;
                foreach (var group in groupedData)
                {
                    var countByElements5_6 = new Dictionary<string, int>();
                    foreach (var entry in group.Value)
                    {
                        var parts = entry.Split(',');
                        var keyPair = $"{parts[5]}_{parts[6]}"; // Cặp phần tử thứ 5 và 6

                        if (!countByElements5_6.ContainsKey(keyPair))
                        {
                            countByElements5_6[keyPair] = 0;
                        }
                        countByElements5_6[keyPair]++;
                    }
                    totalUnitDefect = totalUnitDefect + countByElements5_6.Count();
                }
                var unitper = (Math.Round(100d - (totalUnitDefect * 100d / double.Parse(topResult[1].Split(',').Last())), 2) + "%");
                var stripper = (Math.Round(100d - (groupedData.Count() * 100d / double.Parse(topResult[4].Split(',').Last())), 2) + "%");

                result.Add(totalUnitDefect.ToString());
                result.Add(unitper.ToString());
                result.Add(topResult[4]);
                result.Add(groupedData.Count().ToString());
                result.Add(stripper.ToString());
                result.Add(topResult[7]);
                result.Add(topResult[8]);
                result.Add(topResult[9]);
                result.Add(topResult[10]);

            }

            return result;
        }
          
        private LayerOverAll TopBotLayerOverAll(List<string> LayerType, ProductTable tbDefect,int StripDefect, int UnitDefect, int count)//combine ITS by Top layer/Bot Layer
        {          
            int TotalDefect = 0;         
            LayerOverAll layerOverAll = new LayerOverAll();
            List<string> combineITS=new List<string>();
                foreach (string layerType in LayerType)
                {                    
                        if (!layerType.Contains("HoleId,Line,"))
                        {
                            var cutlist = layerType.Split(',');
                            if (cutlist.Length > 7) combineITS.Add(layerType);
                        }                                          
                }
                TotalDefect=combineITS.Count();                
                var defectType = new Dictionary<string, int>();//ClassID                             
                foreach (var entry in combineITS)
                {
                        var parts = entry.Split(',');                  
                        var keydefect = parts[19].ToString();                      
                        if (!defectType.ContainsKey(keydefect))
                        {
                            defectType[keydefect] =0;
                        }
                            defectType[keydefect]++;                       
                }             

                foreach (var sub in defectType)
                {
                tbDefect.DTable.Rows.Add(sub.Key, CommonMethod.GetDefectNameFromDefectID(sub.Key), sub.Value);                
                }
               
                double unitper = 0.0;
                double stripper = 0.0;
                if (LayerType.Count > 0)
                {
                     unitper = (Math.Round(100d - (UnitDefect * 100d / (double)(count * TotalUnit)), 2));
                     stripper = (Math.Round(100d - (StripDefect * 100d / (double)(count * TotalStrip)), 2));
                }                       
                layerOverAll = new LayerOverAll(count * TotalUnit,UnitDefect, unitper,count* TotalStrip,StripDefect, stripper,0,TotalDefect,defectType);
            return layerOverAll;
        }
        private void LoadFileToGridview(DataGridViewCustom gdvInfor, List<DataInfor> listDataInfor)
        {
            int topDefectStrip = 0;
            int topDefectUnit = 0;
            int botDefectStrip = 0;
            int botDefectUnit = 0;
            int countTop = 0;
            int countBot = 0;
            TotalUnit = 0;
            TotalStrip = 0;
            TopLayer = new List<string>();
            BottomLayer = new List<string>();
            TopLayerOverAll = new LayerOverAll();
            BottomLayerOverAll = new LayerOverAll();
            gdvInfor.Rows.Clear();
            dgvtotalInfor.Rows.Clear();
            dgvbotInfor.Rows.Clear();
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)+ @"\Template\";
            if (!Directory.Exists(documentsPath))
            {
                Directory.CreateDirectory(documentsPath);
            }
            int k = 0;
            foreach (var data in listDataInfor)
            {
                if (File.Exists(data.ITS_path_Bottom_SV)|| File.Exists(data.ITS_path_Top_SV))
                {

               
                    List<string> sideResultTop = new List<string>();
                    List<string> sideResultBottom = new List<string>();
                    List<string> itsTop = new List<string>();
                    List<string> itsBottom = new List<string>();
                    if (data.End_Top == "End")
                    {
                        TopInspectionEnd = "End";
                        TopClassificationEnd = "End";
                        countTop = countTop + 1;
                        string tempFile = Path.Combine(documentsPath, @"tempT.csv");
                        try
                        {
                            var linesTop = File.ReadAllLines(data.Result_path_Top);
                            File.Copy(data.ITS_path_Top_SV, tempFile, true);
                            var linesITSTop = File.ReadAllLines(tempFile);
                            sideResultTop = new List<string>(linesTop);
                            itsTop = new List<string>(linesITSTop);
                            TopLayer = TopLayer.Concat(linesITSTop).ToList();
                            topDefectStrip = topDefectStrip + int.Parse(linesTop[5].Split(',').Last());
                            topDefectUnit = topDefectUnit + int.Parse(linesTop[2].Split(',').Last());
                        }
                        catch (Exception ex)
                        {                            
                        }
                        finally
                        {
                            if (File.Exists(tempFile))
                            {
                                File.Delete(tempFile);
                            }
                        }

                    }
                    else
                    {
                        TopInspectionEnd = "No";
                        TopClassificationEnd = "No";
                    }
                    if (data.End_Bottom == "End")
                    {
                        BottomInspectionEnd = "End";
                        BottomClassificationEnd = "End";
                        countBot = countBot + 1;
                        string tempFile = Path.Combine(documentsPath, @"tempB.csv");
                        try
                        {
                            var linesBottom = File.ReadAllLines(data.Result_path_Bottom);
                            File.Copy(data.ITS_path_Bottom_SV, tempFile, true);
                            var linesITSBottom = File.ReadAllLines(tempFile);
                            sideResultBottom = new List<string>(linesBottom);
                            itsBottom = new List<string>(linesITSBottom);
                            BottomLayer = BottomLayer.Concat(linesITSBottom).ToList();
                            botDefectStrip = botDefectStrip + int.Parse(linesBottom[5].Split(',').Last());
                            botDefectUnit = botDefectUnit + int.Parse(linesBottom[2].Split(',').Last());
                        }
                        catch (Exception ex)
                        {
                          
                        }
                        finally
                        {
                            if (File.Exists(tempFile))
                            {
                                File.Delete(tempFile);
                            }
                        }
                    }
                    else
                    {
                        BottomInspectionEnd = "No";
                        BottomClassificationEnd = "No";
                    }

                    gdvInfor.Rows.Add();

                    // gộp 2 file ở đây
                    var sideResult = CombineTopBottomResult(sideResultTop, sideResultBottom, itsTop, itsBottom);
                    gdvInfor.Rows[k].Cells["PanelNo"].Value = sideResult[0].Split(',').Last();
                    gdvInfor.Rows[k].Cells["Top_Classification_End"].Value = TopClassificationEnd;
                    gdvInfor.Rows[k].Cells["Top_Inspection_End"].Value = TopInspectionEnd;
                    gdvInfor.Rows[k].Cells["BTM_Classification_End"].Value = BottomClassificationEnd;
                    gdvInfor.Rows[k].Cells["BTM_Inspection_End"].Value = BottomInspectionEnd;
                    gdvInfor.Rows[k].Cells["Total_Unit"].Value = sideResult[1].Split(',').Last();
                    gdvInfor.Rows[k].Cells["Defect_Unit"].Value = sideResult[2].Split(',').Last();
                    gdvInfor.Rows[k].Cells["Yeild_Unit"].Value = sideResult[3].Split(',').Last();
                    gdvInfor.Rows[k].Cells["Total_Strip"].Value = sideResult[4].Split(',').Last();
                    gdvInfor.Rows[k].Cells["Defect_Strip"].Value = sideResult[5].Split(',').Last();
                    gdvInfor.Rows[k].Cells["Yeild_Strip"].Value = sideResult[6].Split(',').Last();
                    gdvInfor.Rows[k].Cells["Defect_Panel"].Value = sideResult[7].Split(',').Last();
                    gdvInfor.Rows[k].Cells["chk"].Value = false;
                    gdvInfor.Rows[k].Cells["Date"].Value = data.Date;
                    
                    DataGridViewCellStyle style = new DataGridViewCellStyle();
                    style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    foreach (DataGridViewCell cell in gdvInfor.Rows[k].Cells)
                    {
                        cell.Style = style;
                    }
                    k = k + 1;
                }
                /*else
                {
                    MessageBox.Show("ITS File Path not Exist! Please classificate again!");
                }*/
            }
            if (k == 0)
            {
                MessageBox.Show("Data not found! Please check the ITS path setting or check the connection to the server.");
            }
            top_tbDefectDetail=new ProductTable();
            bot_tbDefectDetail =new ProductTable();

            TopLayerOverAll = TopBotLayerOverAll(TopLayer,top_tbDefectDetail,topDefectStrip,topDefectUnit,countTop);
            BottomLayerOverAll = TopBotLayerOverAll(BottomLayer,bot_tbDefectDetail,botDefectStrip,botDefectUnit, countBot);
            UpdateItemOverAllTopBot( TopLayerOverAll,"",dgvtotalInfor);
            UpdateItemOverAllTopBot(BottomLayerOverAll,"B_",dgvbotInfor);

        }
        private void UpdateItemOverAllTopBot(LayerOverAll layeroverall,string TopBot,DataGridViewCustom dgv)
        {
            //Hiển thị cho phần Layer Top
            int rowIndex = dgv.Rows.Add();
            DataGridViewRow row = dgv.Rows[rowIndex];

            row.Cells[TopBot+"LotTotalUnit"].Value = layeroverall.totalUnit.ToString();
            row.Cells[TopBot + "LotTotalDefectUnit"].Value = layeroverall.totalUnitDefect.ToString();
            row.Cells[TopBot + "LotTotalYeildUnit"].Value = layeroverall.yeilTotalUnit.ToString() + "%";
            row.Cells[TopBot + "LotTotalStrip"].Value = layeroverall.totalStrip.ToString();
            row.Cells[TopBot + "LotTotalDefectStrip"].Value = layeroverall.totalStripDefect.ToString();
            row.Cells[TopBot + "LotTotalYeildStrip"].Value = layeroverall.yeildTotalStrip.ToString() + "%";
            row.Cells[TopBot + "LotTotalPanelDefect"].Value = layeroverall.totalPanelDefect.ToString();
            row.Cells[TopBot + "TotalDefect"].Value = layeroverall.totalDefect.ToString();        
        }       
        private void gdvworkPanelInfor_CellClick(object sender, DataGridViewCellEventArgs e)//click dòng dữ liệu
        {            
            if (e.RowIndex < 0) return;
            btnTopReport.Enabled = true;
            btnTopClassification.Enabled = true;
            var row = gdvworkPanelInfor.Rows[e.RowIndex];
            btnInit();
            SplashWaitForm.Show();
            for (int i = 0; i < listDataInfor.Count; i++)
            {
                if (listDataInfor[i].PanelNo == row.Cells["PanelNo"].Value.NullString() && listDataInfor[i].Date == row.Cells["Date"].Value.NullString())
                {
                    ClassfileTop = listDataInfor[i].Classificate_path_Top;
                    ClassfileBottom = listDataInfor[i].Classificate_path_Bottom;
                    ITSfileTop = listDataInfor[i].ITS_path_Top;
                    ITSfileBottom = listDataInfor[i].ITS_path_Bottom;
                    ITSFileBottomOnSV = listDataInfor[i].ITS_path_Bottom_SV;
                    ITSFileTopOnSV = listDataInfor[i].ITS_path_Top_SV;
                    ReportfileTop = listDataInfor[i].Report_path_Top;
                    ReportfileBottom = listDataInfor[i].Report_path_Bottom;
                    sidetop = listDataInfor[i].End_Top;
                    sidebottom = listDataInfor[i].End_Bottom;
                    LayerTop = listDataInfor[i].Layer_Top;
                    LayerBottom = listDataInfor[i].Layer_Bottom;
                    Panel = listDataInfor[i].PanelNo;
                    if (listDataInfor[i].End_Top == "End")
                    {
                        btnExportTopIts.Enabled = true;
                        btnTopReport.Enabled = true;
                        btnTopClassification.Enabled = true;
                        LoadCsvToDataTable(listDataInfor[i].ITS_path_Top_SV, topITStable, true, chkAddHeader.Checked);
                        LoadCsvToDataTable(listDataInfor[i].Report_path_Top, reportttableTop, false, chkAddHeader.Checked);
                        LoadCsvToDataTable(listDataInfor[i].Classificate_path_Top, classtableTop, true, chkAddHeader.Checked);

                    }
                    if (listDataInfor[i].End_Bottom == "End")
                    {
                        btnExportBottomIts.Enabled = true;
                        btnBottomReport.Enabled = true;
                        btnBottomClassification.Enabled = true;
                        LoadCsvToDataTable(listDataInfor[i].ITS_path_Bottom_SV, botITStable, true, chkAddHeader.Checked);
                        LoadCsvToDataTable(listDataInfor[i].Report_path_Bottom, reportttableBottom, false, chkAddHeader.Checked);
                        LoadCsvToDataTable(listDataInfor[i].Classificate_path_Bottom, classtableBottom, true, chkAddHeader.Checked);
                    }
                }

            }
            SplashWaitForm.Close();

        }

        private void gdvworkPanelInfor_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex == -1 && !gridChklag)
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
            bool unclassificate = false;
            foreach (var element in listDataInfor)
            {
                if (slPanle.Contains(element.PanelNo))
                {
                    string time = DateTime.Now.ToString("hhmmss");
                    if ((element.End_Top == "")||(element.End_Bottom==""))
                    {
                        unclassificate = true;
                        break;
                    }
                }
            }
            if (unclassificate)
            {
                DialogResult result = MessageBox.Show("Exists Top Layer/Bottom Layer Unclassified.\nDo you want to continue exporting the ITS file? ", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    return;
                }
            }
            //_HoleClassificationStatus         
            bool hasError = false;
            string path = Path.Combine(CommonData.ProgSetting.PathItsDownload, txt_LotID.Text);
            Directory.CreateDirectory(path);
            foreach (var element in listDataInfor)
            {
                if (slPanle.Contains(element.PanelNo))
                {
                    string time = DateTime.Now.ToString("hhmmss");
                    if (element.End_Top == "End")
                    {

                        string nameFileSave = txt_LotID.Text + "_" + element.Layer_Top + "-" + "T-80" + "_" + element.PanelNo + "_T_akc" + "_PAVIS3_VMS_" + element.Date + time + ".csv";
                        try
                        {
                            var path_des = Path.Combine(path, nameFileSave);                                                      
                            if(chkAddHeader.Checked)
                            {
                                File.Copy(element.ITS_path_Top, path_des, true);
                            }
                            else
                            {                               
                                savetoFile(element.ITS_path_Top, path_des, "Lot ID", "Total Hole");                                
                            }
                            
                        }
                        catch (Exception ex)
                        {
                            hasError = true;
                            MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                        }
                    }
                    if (element.End_Bottom == "End")
                    {
                        string nameFileSave = txt_LotID.Text + "_" + element.Layer_Bottom + "-" + "B-80" + "_" + element.PanelNo + "_B_akc" + "_PAVIS3_VMS_" + element.Date + time + ".csv";
                        try
                        {
                            var path_des = Path.Combine(path, nameFileSave);
                            if (chkAddHeader.Checked)
                            {
                                File.Copy(element.ITS_path_Bottom, path_des, true);
                            }
                            else
                            {
                                savetoFile(element.ITS_path_Bottom, path_des, "Lot ID", "Total Hole");
                            }
                        }
                        catch (Exception ex)
                        {
                            hasError = true;
                            MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                        }
                    }

                }

            }
            if (!hasError)
            {
                var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                if (res == DialogResult.Yes)
                {
                    Process.Start(path);
                }
            }

        }
        private void savetoFile(string rootFile, string desFile, string detect1=null, string detect2=null)
        {
            var tempFile = Path.GetTempFileName();
            try
            {
                var lines = File.ReadAllLines(rootFile);
                var modifiedLines = lines
                    .Where(line => !line.Contains(detect1) && !line.Contains(detect2))  // Lọc bỏ các dòng chứa "Lot ID"
                    .Select(line =>
                    {
                        if (line.StartsWith(","))
                        {
                            return line.Substring(1);
                        }
                        return line;
                    })
                    .ToList();
                File.WriteAllLines(tempFile, modifiedLines);
                File.Copy(tempFile, desFile, true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during file operations: {ex.Message}");
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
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
                        if (element.End_Bottom == "End")
                        {
                            string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + element.PanelNo + "_" + element.Layer_Bottom + "_" + element.Date + "_BHoleClassificationStatus.csv";
                            try
                            {

                                var path_des = Path.Combine(path, nameFileSave);
                                if (chkAddHeader.Checked)
                                {
                                    File.Copy(element.Classificate_path_Bottom, path_des, true);
                                }
                                else
                                {
                                    savetoFile(element.Classificate_path_Bottom, path_des, "Defect Name", "Defect ID");
                                }

                            }
                            catch (Exception ex)
                            {
                                hasError = true;
                                MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                            }

                        }
                        if (element.End_Top == "End")
                        {
                            string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + element.PanelNo + "_" + element.Layer_Top + "_" + element.Date + "_THoleClassificationStatus.csv";
                            try
                            {

                                var path_des = Path.Combine(path, nameFileSave);
                                if (chkAddHeader.Checked)
                                {
                                    File.Copy(element.Classificate_path_Top, path_des, true);
                                }
                                else
                                {
                                    savetoFile(element.Classificate_path_Top, path_des, "Defect Name", "Defect ID");
                                }
                                

                            }
                            catch (Exception ex)
                            {
                                hasError = true;
                                MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                            }

                        }

                    }

                }
                if (!hasError)
                {
                    var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        Process.Start(path);
                    }
                }    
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
                        if (element.End_Top == "End")
                        {
                            string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + element.PanelNo + "_" + element.Layer_Top + "_" + element.Date + "_TReport.csv";
                            try
                            {
                                var path_des = Path.Combine(path, nameFileSave);
                                File.Copy(element.Report_path_Top, path_des, true);

                            }
                            catch (Exception ex)
                            {
                                hasError = true;
                                MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                            }
                        }
                        if (element.End_Bottom == "End")
                        {
                            string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + element.PanelNo + "_" + element.Layer_Bottom + "_" + element.Date + "_BReport.csv";
                            try
                            {
                                var path_des = Path.Combine(path, nameFileSave);
                                File.Copy(element.Report_path_Bottom, path_des, true);

                            }
                            catch (Exception ex)
                            {
                                hasError = true;
                                MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                            }
                        }

                    }

                }
                if (!hasError)
                {
                    var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        Process.Start(path);
                    }
                }    

            }
        }

        private void btnTopReport_Click(object sender, EventArgs e)
        {
            if (!File.Exists(ReportfileTop))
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
                string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + Panel.Replace("-","") + "_T_Report.csv";
                string destinationFilePath = Path.Combine(path, nameFileSave);
                try
                {
                    File.Copy(ReportfileTop, destinationFilePath, true);
                    var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        Process.Start(path);
                    };
                }
                catch (IOException ex)
                {
                    MessageBox.Show($"An exception error occurred: {ex.Message}");
                }

            }

        }

        private void btnTopClassification_Click(object sender, EventArgs e)
        {

            if (!File.Exists(ClassfileTop))
            {
                MessageBox.Show("No Exist File");
                return;
            }
            FolderPicker folderPicker = new FolderPicker();
            DialogResult result;
            string path;
            result = folderPicker.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = folderPicker.ResultPath;
                string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + Panel.Replace("-", "") + "_" + LayerTop + "_THoleClassificationStatus.csv";
                string destinationFilePath = Path.Combine(path, nameFileSave);
                try
                {
                    if(chkAddHeader.Checked)
                    {
                        File.Copy(ClassfileTop, destinationFilePath, true);
                    }
                    else
                    {
                        savetoFile(ClassfileTop, destinationFilePath, "Defect Name", "Defect ID");
                    }
                    var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        Process.Start(path);
                    };
                }
                catch (IOException ex)
                {
                    MessageBox.Show($"An exception error occurred: {ex.Message}");
                }

            }
        }                 
        private void buttonCustom2_Click(object sender, EventArgs e)
        {
            if (frmdetailDefect == null || frmdetailDefect.IsDisposed)
            frmdetailDefect = new frmDetailDefect();
            frmdetailDefect.LoadData(bot_tbDefectDetail.DTable);
            frmdetailDefect.ShowDialog();
            frmdetailDefect.Focus();
        }

        private void buttonCustom1_Click(object sender, EventArgs e)
        {
            if (frmdetailDefect == null || frmdetailDefect.IsDisposed)
            frmdetailDefect = new frmDetailDefect();
            frmdetailDefect.LoadData(top_tbDefectDetail.DTable);
            frmdetailDefect.ShowDialog();
            frmdetailDefect.Focus();
        }
    }
}
