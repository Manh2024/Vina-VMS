using AKC.VMS.Common.DataBase;
using AKC.VMS.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using AKC.VMS.UICustom;
using AKC.VMS.FormDialog;
using System.Diagnostics;
using AKC.VMS.Common.Tool;
using System.Reflection;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using Aspose.Cells;
using Aspose.Cells.Drawing;
using Aspose.Cells.Charts;
using System.Threading;
using System.Drawing.Imaging;
using SkiaSharp;
using System.Collections;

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

        string TopClassificationEnd = "NO";
        string BottomClassificationEnd = "NO";
        string ClassfileTop;
        string ITSfileTop;
        string ReportfileTop;
        string ClassfileBottom;
        string ITSfileBottom;
        string ReportfileBottom;
        string Panel;
        string LayerTop;
        string LayerBottom;
        private bool gridChklag = false;
        string ITSFileTopOnSV;
        string ITSFileBottomOnSV;

        bool isCombineFileITS = false;
        List<string> fileCSVs = new List<string>(); // Lưu trữ d/s file ITS

        public class DataInfor
        {
            public DataInfor(string endTop, string endBottom)
            {
                End_Top = endTop;
                End_Bottom = endBottom;
            }
            ParamsValue ParamsValue;
            public ParamsValue GetConfigDataInfo()
            {
                return ParamsValue;
            }
            public void ChangeConfigDataInfor(ParamsValue param)
            {
                if (param == null)
                    return;
                ParamsValue = param;
                PanelNo = param.PanelNo;
                Layer_Top = param.TopLayer;
                Layer_Bottom = param.BottomLayer;
                Date = param.Date;
                Time = param.Time;
                if (End_Top == "End")
                {
                    CommonData.IsTopLayer = true;
                    var inspFolderPath = CommonMethod.GetPathInspFolder(param);
                    Result_path_Top = Path.Combine(inspFolderPath, $"TResult_{Time}.11");
                    Classificate_path_Top = Path.Combine(inspFolderPath, $"TClassificate_{Time}.11");
                    ITS_path_Top = GetSMS_FilePath(param);
                    Report_path_Top = Path.Combine(inspFolderPath, $"TReport_{Time}.11");
                    ITS_path_Top_SV = Path.Combine(inspFolderPath, $"TITS_{Time}.11");
                }
                if (End_Bottom == "End")
                {
                    CommonData.IsTopLayer = false;
                    var inspFolderPath = CommonMethod.GetPathInspFolder(param);
                    Result_path_Bottom = Path.Combine(inspFolderPath, $"BResult_{Time}.11");
                    Classificate_path_Bottom = Path.Combine(inspFolderPath, $"BClassificate_{Time}.11");
                    ITS_path_Bottom = GetSMS_FilePath(param);
                    Report_path_Bottom = Path.Combine(inspFolderPath, $"BReport_{Time}.11");
                    ITS_path_Bottom_SV = Path.Combine(inspFolderPath, $"BITS_{Time}.11");
                }
            }
            public string GetSMS_FilePath(ParamsValue param)
            {
                string side = "";
                string panelBarcode = "";
                string userText = "";
                bool isAll = false;
                var tbMcsPanelInfo = DbMethod.GetMcsPanelInfo(param);
                if (!tbMcsPanelInfo.IsNullOrEmpty())
                {
                    var rowMcsPanelInfo = tbMcsPanelInfo.Rows[0];
                    side = rowMcsPanelInfo["Side"].ToString();
                    panelBarcode = rowMcsPanelInfo["PanelBarcode"].ToString();
                    userText = rowMcsPanelInfo["UserText"].ToString();
                    isAll = (bool)rowMcsPanelInfo["IsAll"];
                }
                string layerName = CommonData.IsTopLayer ? Layer_Top : Layer_Bottom;
                string nameFileSave = side + "_" + param.RecipeID + "_" + layerName + "_" + panelBarcode + "_" + userText + ".csv";
                string smsFolder = "";
                if (isAll)
                {
                    smsFolder = Path.Combine(CommonData.ProgSetting.PathItsDownload + "(ALL)", param.Tool, param.PanelNo, layerName);
                }
                else
                {
                    smsFolder = Path.Combine(CommonData.ProgSetting.PathItsDownload, param.Tool, param.PanelNo, layerName);
                }
                return Path.Combine(smsFolder, nameFileSave);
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
            public string Time { set; get; }
            public string Layer_Top { set; get; }
            public string Layer_Bottom { set; get; }
            public string PanelNo { set; get; }
            public string Date { set; get; }
            public string ITS_path_Top_SV { set; get; }
            public string ITS_path_Bottom_SV { set; get; }
        }
        List<DataInfor> listDataInfor;
        List<DataInfor> listDataInforSelected;
        public class LayerOverAll
        {
            public LayerOverAll(int TotalUnit = 0, int TotalUnitDefect = 0, double YeildTotalUnit = 0, int TotalStrip = 0, int TotalStripDefect = 0, double YeildTotalStrip = 0, int TotalPanelDefect = 0, int TotalDefect = 0, Dictionary<string, int> DefectbyCode = null)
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
            public Dictionary<string, int> defectbyCode { set; get; }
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
            UpdateComboBoxSubLayer();
        }
        
        private void btnInit()
        {
            btnTopClassification.Enabled = false;
            btnBottomClassification.Enabled = false;
            btnTopReport.Enabled = false;
            btnBottomReport.Enabled = false;
            btnExportTopIts.Enabled = false;
            btnExportBottomIts.Enabled = false;
            //cbHeader.Checked = false;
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
            using (var tb = DbMethod.LoadTableClassificatedSearchLotID(new ParamsValue(txtLotID.Text, txtTool.Text, txtRecipeID.Text,
                                                                       txtJobID.Text, "", "",
                                                                       dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd")), 
                                                                       CommonData.ProgSetting.Version.ToString()))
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
            dgv.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoadCsvToDataTable(string filePath, DataTable dataTable, bool NotReport, bool addHeader)
        {
            int index = 0;
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Template\";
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
                                if ((values.Length == dataTable.Columns.Count) && (!values.Contains("Defect Name")))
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
                                if (!line.Contains("Total Hole") && (!line.Contains("Lot ID")))
                                {
                                    if (line.First().ToString() == ",") line = line.Remove(0, 1);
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
                    if (chkAddHeader.Checked)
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
                string destFolder = Path.GetDirectoryName(ITSfileTop);
                if (!Directory.Exists(destFolder))
                {
                    Directory.CreateDirectory(destFolder);
                }

                if (isCombineFileITS)
                {
                    fileCSVs.Clear();
                    // Check xem có bao nhiêu panel được chọn để lấy danh sách file ITS tương ứng *************
                    if (gdvworkPanelInfor.Rows.Count > 0)
                    {
                        for (int i = 0; i < gdvworkPanelInfor.Rows.Count; i++)
                        {
                            if (Boolean.Parse(gdvworkPanelInfor.Rows[i].Cells[0].Value.ToString()))
                            {
                                ITSfileTop = listDataInfor[i].ITS_path_Top;
                                fileCSVs.Add(ITSfileTop);
                            }
                        }
                    }
                    if ((CommonData.ProgSetting.PathItsDownload != null) && (fileCSVs.Count > 1))
                    {
                        CommonMethod.CombineCSV(fileCSVs, CommonData.ProgSetting.PathItsDownload + "\\ITS_Combine.csv");
                        MessageBox.Show("ITS files combined! -->" + CommonData.ProgSetting.PathItsDownload);
                    }
                    // ****************************************************************************************
                }

                File.Copy(ITSFileTopOnSV, ITSfileTop, true);
                Process.Start(Path.GetDirectoryName(ITSfileTop));
            }
            catch
            {
                MessageBox.Show("Can Not Open to Top Layer ITS");
            }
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
            try
            {
                string destFolder = Path.GetDirectoryName(ITSfileBottom);
                if (!Directory.Exists(destFolder))
                {
                    Directory.CreateDirectory(destFolder);
                }
                File.Copy(ITSFileBottomOnSV, ITSfileBottom, true);
                Process.Start(Path.GetDirectoryName(ITSfileBottom));
            }
            catch
            {
                MessageBox.Show("Can Not Open to Bottom Layer ITS");
            }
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
                    if (chkAddHeader.Checked)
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
        // Xong giai đoạn load
        bool isLoadDgvWorkPanelInfor = false;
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

            var ResultbyPanel = DbMethod.GetPanelByLotClassificated(lotID, tool, jobID, CommonData.ProgSetting.Version.ToString());
            listDataInfor = new List<DataInfor>();
            listDataInforSelected = new List<DataInfor>();
            for (int i = 0; i < ResultbyPanel.Rows.Count; i++)
            {
                string date = ResultbyPanel.Rows[i]["HDate"].ToString();
                var layerTop = ResultbyPanel.Rows[i]["Layer_Top"].ToString();
                var layerBottom = ResultbyPanel.Rows[i]["Layer_Bottom"].ToString();
                var panel = ResultbyPanel.Rows[i]["PanelNo"].ToString();
                var endTop = ResultbyPanel.Rows[i]["End_Top"].ToString();
                var endBottom = ResultbyPanel.Rows[i]["End_Bottom"].ToString();
                var time = ResultbyPanel.Rows[i]["HTime"].ToString();
                if (CommonData.ProgSetting.Version == VmsVersion.TGV)
                {
                    var endSubLayer = ResultbyPanel.Rows[i]["End_SubLayer"].ToString();
                    if (endSubLayer == "T") currentSubLayer = SubLayer.T;
                    else if (endSubLayer == "W") currentSubLayer = SubLayer.W;
                    else if (endSubLayer == "B") currentSubLayer= SubLayer.B;
                }

                ParamsValue curParam = new ParamsValue();
                curParam.Date = date;
                curParam.Time = time;
                curParam.Tool = tool;
                curParam.RecipeID = recipeID;
                curParam.JobID = jobID;
                curParam.LotID = lotID;
                curParam.PanelNo = panel;
                curParam.TopLayer = layerTop;
                curParam.BottomLayer = layerBottom;
                curParam.SubLayer = currentSubLayer;
                var DataInfo = new DataInfor(endTop, endBottom);
                DataInfo.ChangeConfigDataInfor(curParam);
                listDataInfor.Add(DataInfo);
            }
            txtModel.Text = tool;
            txt_JobID.Text = jobID;
            txt_RecipeID.Text = recipeID;
            txt_LotID.Text = lotID;
            LoadFileToGridview(gdvworkPanelInfor, listDataInfor);
            UpdateDataGridView_TotalTopBottom(gdvworkPanelInfor);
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

        private LayerOverAll TopBotLayerOverAll(List<string> LayerType, ProductTable tbDefect, int StripDefect, int UnitDefect, int count)//combine ITS by Top layer/Bot Layer
        {
            int TotalDefect = 0;
            LayerOverAll layerOverAll = new LayerOverAll();
            List<string> combineITS = new List<string>();
            foreach (string layerType in LayerType)
            {
                if (!layerType.Contains("HoleId,Line,"))
                {
                    var cutlist = layerType.Split(',');
                    if (cutlist.Length > 19) combineITS.Add(layerType);
                }
            }
            TotalDefect = combineITS.Count();
            var defectType = new Dictionary<string, int>();//ClassID
            foreach (var entry in combineITS)
            {
                var parts = entry.Split(',');
                var keydefect = parts[19].ToString();
                if (!defectType.ContainsKey(keydefect))
                {
                    defectType[keydefect] = 0;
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
            layerOverAll = new LayerOverAll(count * TotalUnit, UnitDefect, unitper, count * TotalStrip, StripDefect, stripper, 0, TotalDefect, defectType);
            return layerOverAll;
        }
        private void LoadFileToGridview(DataGridViewCustom gdvInfor, List<DataInfor> listDataInfor)
        {
            isLoadDgvWorkPanelInfor = false;
            gdvInfor.Rows.Clear();

            int k = 0;
            // Group by Panel
            var grouped = listDataInfor
                .GroupBy(d => d.PanelNo)
                .Select(g => g.First())
                .ToList();

            foreach (var panelItem in grouped)
            {
                List<string> dates = new List<string>();
                // Date
                if (CommonData.ProgSetting.Version == VmsVersion.TGV)
                {
                    int index_selected = cbSubLayerTGV.SelectedIndex;
                    currentSubLayer = (SubLayer)index_selected;
                    dates = listDataInfor.Where(x => x.PanelNo == panelItem.PanelNo &&
                                                     x.GetConfigDataInfo().SubLayer == currentSubLayer)
                                         .Select(x => DateTime.ParseExact(x.Date, "yyyyMMdd", null)
                                                              .ToString("yyyy-MM-dd"))
                                         .Distinct()
                                         .ToList();
                }
                else
                    dates = listDataInfor.Where(x => x.PanelNo == panelItem.PanelNo)
                                         .Select(x => DateTime.ParseExact(x.Date, "yyyyMMdd", null)
                                                              .ToString("yyyy-MM-dd"))
                                         .Distinct()
                                         .ToList();

                if (dates.Count == 0) continue;

                gdvInfor.Rows.Add();

                // Panel No
                gdvInfor.Rows[k].Cells[PanelNo.Index].Value = panelItem.PanelNo;


                ((DataGridViewComboBoxCell)gdvInfor.Rows[k].Cells[Date.Index]).DataSource = dates;
                gdvInfor.Rows[k].Cells[Date.Index].Value = dates.FirstOrDefault();

                var date = DateTime.ParseExact(dates.FirstOrDefault(), "yyyy-MM-dd", null)
                                                  .ToString("yyyyMMdd");
                // Time
                var times = listDataInfor
                    .Where(x => x.PanelNo == panelItem.PanelNo &&
                                x.Date == date)
                    .Select(x => DateTime.ParseExact(x.Time, "HHmmss", null)
                                .ToString("HH:mm:ss"))
                    .ToList();

                ((DataGridViewComboBoxCell)gdvInfor.Rows[k].Cells[Time.Index]).DataSource = times;
                gdvInfor.Rows[k].Cells[Time.Index].Value = times.FirstOrDefault();

                var time = DateTime.ParseExact(times.FirstOrDefault(), "HH:mm:ss", null)
                                  .ToString("HHmmss");
                var data = listDataInfor
                    .Where(x => x.PanelNo == panelItem.PanelNo &&
                                x.Date == date &&
                                x.Time == time)
                    .FirstOrDefault();

                UpdateRowDgvWorkPanelInfor(gdvInfor.Rows[k++], data);
            }
            
            if (k == 0)
                MessageBox.Show("Data not found! Please check the ITS path setting or check the connection to the server.");
            else
                isLoadDgvWorkPanelInfor = true;
        }
        private void UpdateRowDgvWorkPanelInfor(DataGridViewRow row, DataInfor data)
        {
            if (File.Exists(data.ITS_path_Bottom_SV) || File.Exists(data.ITS_path_Top_SV))
            {
                List<string> sideResultTop = new List<string>();
                List<string> sideResultBottom = new List<string>();
                List<string> itsTop = new List<string>();
                List<string> itsBottom = new List<string>();
                if (data.End_Top == "End")
                {
                    TopClassificationEnd = "End";
                    try
                    {
                        var linesTop = File.ReadAllLines(data.Result_path_Top);
                        var linesITSTop = File.ReadAllLines(data.ITS_path_Top_SV);
                        sideResultTop = new List<string>(linesTop);
                        itsTop = new List<string>(linesITSTop);
                    }
                    catch (Exception ex)
                    {

                    }
                }
                else
                {
                    TopClassificationEnd = "No";
                }
                if (data.End_Bottom == "End")
                {
                    BottomClassificationEnd = "End";
                    try
                    {
                        var linesBottom = File.ReadAllLines(data.Result_path_Bottom);
                        var linesITSBottom = File.ReadAllLines(data.ITS_path_Bottom_SV);
                        sideResultBottom = new List<string>(linesBottom);
                        itsBottom = new List<string>(linesITSBottom);
                    }
                    catch (Exception ex)
                    {

                    }
                }
                else
                {
                    BottomClassificationEnd = "No";
                }

                // gộp 2 file ở đây
                var sideResult = CombineTopBottomResult(sideResultTop, sideResultBottom, itsTop, itsBottom);
                //gdvInfor.Rows[k].Cells["PanelNo"].Value = sideResult[0].Split(',').Last();
                row.Cells[Top_Classification_End.Index].Value = TopClassificationEnd;
                row.Cells[BTM_Classification_End.Index].Value = BottomClassificationEnd;
                row.Cells[Total_Unit.Index].Value = sideResult[1].Split(',').Last();
                row.Cells[Defect_Unit.Index].Value = sideResult[2].Split(',').Last();
                row.Cells[Yeild_Unit.Index].Value = sideResult[3].Split(',').Last();
                row.Cells[Total_Strip.Index].Value = sideResult[4].Split(',').Last();
                row.Cells[Defect_Strip.Index].Value = sideResult[5].Split(',').Last();
                row.Cells[Yeild_Strip.Index].Value = sideResult[6].Split(',').Last();
                row.Cells[Defect_Panel.Index].Value = sideResult[7].Split(',').Last();
                row.Cells[chk.Index].Value = false;

                DataGridViewCellStyle style = new DataGridViewCellStyle();
                style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style = style;
                }
            }
            else
            {
                MessageBox.Show("ITS File Path not Exist! Please classificate again!");
            }
        }
        private void UpdateDataGridView_TotalTopBottom(DataGridView dgvWorkPanelInfor)
        {
            int topDefectStrip = 0;
            int topDefectUnit = 0;
            int botDefectStrip = 0;
            int botDefectUnit = 0;
            int countTop = 0;
            int countBot = 0;
            //TotalUnit = 0;
            //TotalStrip = 0;
            TopLayer = new List<string>();
            BottomLayer = new List<string>();
            TopLayerOverAll = new LayerOverAll();
            BottomLayerOverAll = new LayerOverAll();
            dgvtotalInfor.Rows.Clear();
            dgvbotInfor.Rows.Clear();

            for (int i = 0; i < dgvWorkPanelInfor.Rows.Count; i++)
            {
                var data = ConvertRowDgvWorkPanelInfo2DataInfo(dgvWorkPanelInfor.Rows[i]);
                if (File.Exists(data.ITS_path_Bottom_SV) || File.Exists(data.ITS_path_Top_SV))
                {
                    List<string> sideResultTop = new List<string>();
                    List<string> sideResultBottom = new List<string>();
                    List<string> itsTop = new List<string>();
                    List<string> itsBottom = new List<string>();
                    if (data.End_Top == "End")
                    {
                        countTop = countTop + 1;
                        try
                        {
                            var linesTop = File.ReadAllLines(data.Result_path_Top);
                            var linesITSTop = File.ReadAllLines(data.ITS_path_Top_SV);
                            //sideResultTop = new List<string>(linesTop);
                            //itsTop = new List<string>(linesITSTop);
                            TopLayer = TopLayer.Concat(linesITSTop).ToList();
                            topDefectStrip = topDefectStrip + int.Parse(linesTop[5].Split(',').Last());
                            topDefectUnit = topDefectUnit + int.Parse(linesTop[2].Split(',').Last());
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    if (data.End_Bottom == "End")
                    {
                        countBot = countBot + 1;
                        try
                        {
                            var linesBottom = File.ReadAllLines(data.Result_path_Bottom);
                            var linesITSBottom = File.ReadAllLines(data.ITS_path_Bottom_SV);
                            //sideResultBottom = new List<string>(linesBottom);
                            //itsBottom = new List<string>(linesITSBottom);
                            BottomLayer = BottomLayer.Concat(linesITSBottom).ToList();
                            botDefectStrip = botDefectStrip + int.Parse(linesBottom[5].Split(',').Last());
                            botDefectUnit = botDefectUnit + int.Parse(linesBottom[2].Split(',').Last());
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    //CombineTopBottomResult(sideResultTop, sideResultBottom, itsTop, itsBottom);
                }
            }

            top_tbDefectDetail = new ProductTable();
            bot_tbDefectDetail = new ProductTable();

            TopLayerOverAll = TopBotLayerOverAll(TopLayer, top_tbDefectDetail, topDefectStrip, topDefectUnit, countTop);
            BottomLayerOverAll = TopBotLayerOverAll(BottomLayer, bot_tbDefectDetail, botDefectStrip, botDefectUnit, countBot);
            UpdateItemOverAllTopBot(TopLayerOverAll, "", dgvtotalInfor);
            UpdateItemOverAllTopBot(BottomLayerOverAll, "B_", dgvbotInfor);
        }
        private void UpdateItemOverAllTopBot(LayerOverAll layeroverall, string TopBot, DataGridViewCustom dgv)
        {
            //Hiển thị cho phần Layer Top
            int rowIndex = dgv.Rows.Add();
            DataGridViewRow row = dgv.Rows[rowIndex];

            row.Cells[TopBot + "LotTotalUnit"].Value = layeroverall.totalUnit.ToString();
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
            if (e.ColumnIndex == chk.Index) return;
            if (!isCombineFileITS)
            {
                for (int i = 0; i < gdvworkPanelInfor.Rows.Count; i++)
                {
                    gdvworkPanelInfor.Rows[i].Cells[chk.Index].Value = false;
                }
            }
            btnTopReport.Enabled = true;
            btnTopClassification.Enabled = true;
            var row = gdvworkPanelInfor.Rows[e.RowIndex];
            btnInit();
            SplashWaitForm.Show();

            var Current_DataInfor = ConvertRowDgvWorkPanelInfo2DataInfo(row);
            ClassfileTop = Current_DataInfor.Classificate_path_Top;
            ClassfileBottom = Current_DataInfor.Classificate_path_Bottom;
            ITSfileTop = Current_DataInfor.ITS_path_Top;
            ITSfileBottom = Current_DataInfor.ITS_path_Bottom;
            ITSFileBottomOnSV = Current_DataInfor.ITS_path_Bottom_SV;
            ITSFileTopOnSV = Current_DataInfor.ITS_path_Top_SV;
            ReportfileTop = Current_DataInfor.Report_path_Top;
            ReportfileBottom = Current_DataInfor.Report_path_Bottom;
            LayerTop = Current_DataInfor.Layer_Top;
            LayerBottom = Current_DataInfor.Layer_Bottom;
            Panel = Current_DataInfor.PanelNo;
            if (Current_DataInfor.End_Top == "End")
            {
                btnExportTopIts.Enabled = true;
                btnTopReport.Enabled = true;
                btnTopClassification.Enabled = true;
                LoadCsvToDataTable(Current_DataInfor.ITS_path_Top_SV, topITStable, true, chkAddHeader.Checked);
                LoadCsvToDataTable(Current_DataInfor.Report_path_Top, reportttableTop, false, chkAddHeader.Checked);
                LoadCsvToDataTable(Current_DataInfor.Classificate_path_Top, classtableTop, true, chkAddHeader.Checked);

            }
            if (Current_DataInfor.End_Bottom == "End")
            {
                btnExportBottomIts.Enabled = true;
                btnBottomReport.Enabled = true;
                btnBottomClassification.Enabled = true;
                LoadCsvToDataTable(Current_DataInfor.ITS_path_Bottom_SV, botITStable, true, chkAddHeader.Checked);
                LoadCsvToDataTable(Current_DataInfor.Report_path_Bottom, reportttableBottom, false, chkAddHeader.Checked);
                LoadCsvToDataTable(Current_DataInfor.Classificate_path_Bottom, classtableBottom, true, chkAddHeader.Checked);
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

                cbHeader.Size = new Size(nChkBoxWidth, nChkBoxHeight);
                cbHeader.Location = pt;
                cbHeader.CheckedChanged += new EventHandler(gridtPanelResultList_HeaderCheckedChanged);

                gridChklag = true;
                e.Handled = true;
            }
        }
        private void gridtPanelResultList_HeaderCheckedChanged(object sender, EventArgs e)//chekc vào dòng muốn lấy dữ liệu
        {
            if (listDataInforSelected != null) listDataInforSelected.Clear();
            foreach (DataGridViewRow row in gdvworkPanelInfor.Rows)
            {
                var check = ((System.Windows.Forms.CheckBox)sender).Checked;
                row.Cells[chk.Index].Value = check;
                var data = ConvertRowDgvWorkPanelInfo2DataInfo(row);
                if (check) listDataInforSelected.Add(data);
                else listDataInforSelected.Remove(data);
            }
        }
        private void gdvworkPanelInfor_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {   
            if (e.RowIndex < 0)
            {
                return;
            }

            if (e.ColumnIndex == chk.Index)
            {
                DataGridViewCell cell = gdvworkPanelInfor.Rows[e.RowIndex].Cells[e.ColumnIndex];
                bool currentValue = cell.Value != null && (bool)cell.Value;
                cell.Value = !currentValue;
                var data = ConvertRowDgvWorkPanelInfo2DataInfo(gdvworkPanelInfor.Rows[e.RowIndex]);
                btnInit();
                if ((bool)cell.Value) listDataInforSelected.Add(data);
                else listDataInforSelected.Remove(data);

                bool[] checkboxValues = gdvworkPanelInfor.Rows.Cast<DataGridViewRow>()
                                                              .Where(row => !row.IsNewRow)
                                                              .Select(row => Convert.ToBoolean(row.Cells[chk.Index].Value))
                                                              .ToArray();
                cbHeader.Checked = checkboxValues.All(x => x);
            }
            //btnExportTopIts.Enabled = true; // Hiển thị button để cho phép combine ITS files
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
                    if ((element.End_Top == "") || (element.End_Bottom == ""))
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
                            if (chkAddHeader.Checked)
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
        private void savetoFile(string rootFile, string desFile, string detect1 = null, string detect2 = null)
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

        private async void btClassifiicateReport_Click(object sender, EventArgs e)
        {
            if (listDataInforSelected.Count == 0)
            {
                MessageBox.Show("Please select the data to generate the report!");
                return;
            }
            FolderPicker folderPicker = new FolderPicker();
            DialogResult result;
            bool hasError = false;
            bool ret_merge = true;
            string path;
            result = folderPicker.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = folderPicker.ResultPath;
                foreach (var element in listDataInforSelected)
                {
                    // Export File ...HoleClassificationStatus.csv
                    foreach (var side in new[] {"Top", "Bottom"})
                    {
                        var isEnd = side == "Bottom" ? element.End_Bottom == "End" : element.End_Top == "End";
                        if (!isEnd) continue;

                        string layer = side == "Bottom" ? element.Layer_Bottom : element.Layer_Top;
                        string classifyPath = side == "Bottom" ? element.Classificate_path_Bottom : element.Classificate_path_Top;
                        string fileSuffix = side == "Bottom" ? "BHoleClassificationStatus.csv" : "THoleClassificationStatus.csv";

                        string nameFileSave = $"{txtModel.Text}_{txt_LotID.Text}_{element.PanelNo}_{layer}_{element.Date}_{fileSuffix}";
                        var path_des = Path.Combine(path, nameFileSave);

                        try
                        {
                            if (chkAddHeader.Checked)
                            {
                                File.Copy(classifyPath, path_des, true);
                            }
                            else
                            {
                                savetoFile(classifyPath, path_des, "Defect Name", "Defect ID");
                            }
                        }
                        catch (Exception ex)
                        {
                            hasError = true;
                            MessageBox.Show("Check file err: " + ex.Message + "\r\n" + ex.StackTrace);
                        }
                    }

                    // Merge file TGV
                    if (CommonData.ProgSetting.Version == VmsVersion.TGV)
                    {
                        // Check condition to Merge
                        // Check Have 3 End_subLayer (T/W/B) in Panel -> Merge
                        var sublayers = listDataInfor
                                        .Where(x => x.PanelNo == element.PanelNo)
                                        .Select(x => x.GetConfigDataInfo().SubLayer)
                                        .Distinct()
                                        .ToList();
                        var allSubLayers = Enum.GetValues(typeof(SubLayer)).Cast<SubLayer>().ToList();
                        bool isAllSubLayer = allSubLayers.All(s => sublayers.Contains(s));
                        if (!isAllSubLayer)
                        {
                            MessageBox.Show($"Panel {element.PanelNo} is not finished classification in {string.Join(", ", allSubLayers.Except(sublayers).Select(x => x.ToString()))} sublayers." +
                                            $"\nPlease check again.");
                            ret_merge = false;
                            continue;
                        }

                        string selectedSide = null;
                        if (element.End_Top == "End" && element.End_Bottom == "End")
                        {
                            DialogResult ret = MessageBox.Show(
                                    $"Do you want to Merge TGV at the TOP on Panel {element.PanelNo}",
                                    "Please Comfirm",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);

                            if (ret == DialogResult.Yes)
                            {
                                selectedSide = "Top";
                            }
                            else
                            {
                                selectedSide = "Bottom";
                            }
                        }
                        else if (element.End_Top == "End")
                        {
                            selectedSide = "Top";
                        }
                        else if (element.End_Bottom == "End")
                        {
                            selectedSide = "Bottom";
                        }

                        if (selectedSide != null)
                        {
                            CommonData.IsTopLayer = selectedSide == "Top";
                            var curParam = new ParamsValue
                            {
                                Date = element.Date,
                                Tool = txtModel.Text,
                                LotID = txt_LotID.Text,
                                PanelNo = element.PanelNo
                            };
                            if (selectedSide == "Top")
                                curParam.TopLayer = element.Layer_Top;
                            else
                                curParam.BottomLayer = element.Layer_Bottom;

                            SplashWaitForm.Show();
                            ret_merge &= await MergeFileTGVAsync(curParam);
                            SplashWaitForm.Close();
                        }
                    }
                }
                if (CommonData.ProgSetting.Version == VmsVersion.TGV)
                {
                    if (ret_merge) MessageBox.Show("Merge File TGV Success \n");
                    else MessageBox.Show("Merge File TGV Failure! \n");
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
            if (listDataInforSelected.Count == 0)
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
                foreach (var element in listDataInforSelected)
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
                string nameFileSave = txtModel.Text + "_" + txt_LotID.Text + "_" + Panel.Replace("-", "") + "_T_Report.csv";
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
                    if (chkAddHeader.Checked)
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

        #region TGV (Merge file)
        //======================== TGV - Merge File ====================//

        SubLayer currentSubLayer = SubLayer.T;

        private List<string> GetListUnitFullPathCSV(ParamsValue curParam)
        {
            var unitTgvFiles = Directory.GetFiles(CommonMethod.GetPathInspFolder(curParam),
                                                "*.csv", SearchOption.TopDirectoryOnly);
            var groupedFiles = unitTgvFiles
                                .Select(file => new
                                {
                                    FullPath = file,
                                    FileName = Path.GetFileNameWithoutExtension(file),
                                    Parts = Path.GetFileNameWithoutExtension(file).Split('_')
                                })
                                .GroupBy(x => x.Parts[0]);

            var sortedUnitFullPath = groupedFiles.LastOrDefault()
                                .Where(x => x.Parts.Length > 4) // Avoid IndexOutOfRange
                                .OrderBy(x => TryParseSafe(x.Parts[1]))
                                .ThenBy(x => TryParseSafe(x.Parts[2]))
                                .ThenBy(x => TryParseSafe(x.Parts[3]))
                                .ThenBy(x => TryParseSafe(x.Parts[4]))
                                .Select(x => x.FullPath)
                                .ToList();

            return sortedUnitFullPath;
        }
        
        int TryParseSafe(string input) => int.TryParse(input, out var num) ? num : int.MinValue;

        public async Task<bool> MergeFileTGVAsync(ParamsValue curParam)
        {
            taskReadCSVFile = ReadCSVDrillData(curParam);

            var pathMergeTGVFile = CommonMethod.GetPathMergeTGVFile(curParam);

            //****************************************************************************************//
            var ListLotDatas = PrepareLotDatas(curParam);

            var DrillDataTable = await taskReadCSVFile;

            ReportData rd = MakeReportData(ListLotDatas);

            var resultExportImg = ExportImage(ListLotDatas, curParam, rd);

            var ret = MakeExcel(pathMergeTGVFile, ListLotDatas, rd, CommonMethod.GetPathMergeTGVChartImage(curParam));

            if (resultExportImg && ret)
            {
                MessageBox.Show(ListLotDatas[0].LotNo + " Saved Success \n");
                return true;
            }
            else
            {
                MessageBox.Show(ListLotDatas[0].LotNo + " Save Failure! \n");
                return false;
            }
        }

        private List<LotData> PrepareLotDatas(ParamsValue curParam)
        {
            var subLayerName = Enum.GetNames(typeof(SubLayer));
            int subLayerNum = subLayerName.Length;

            List<string>[] ArrayListUnitFullPathCSVbySubLayer = new List<string>[subLayerNum];

            for (int i = 0; i < subLayerNum; i++)
            {
                curParam.SubLayer = (SubLayer)i;
                ArrayListUnitFullPathCSVbySubLayer[i] = GetListUnitFullPathCSV(curParam);
            }
            var unit_num = ArrayListUnitFullPathCSVbySubLayer[(int)SubLayer.T].Count;

            LotData[] lotDatas = new LotData[unit_num];

            Parallel.For(0, unit_num, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount / 2 }, (i) =>
            {
                List<HoleInspection>[] HoleTGVs = new List<HoleInspection>[subLayerNum];

                for (int j = 0; j < subLayerNum; j++)
                {
                    var dataTables = FileHelper.ReadCSVFileToTable(ArrayListUnitFullPathCSVbySubLayer[j][i]);
                    HoleTGVs[j] = DataTableHelper.DataTableToList<HoleInspection>(dataTables);
                }

                LotData lotData = new LotData();

                lotData.PnlNo = curParam.PanelNo;
                lotData.LotNo = curParam.LotID;
                lotData.Model = curParam.Tool;
                lotData.CouponID = (i + 1).ToString();

                int row_num = HoleTGVs[0].Count;
                for (int r = 0; r < row_num; r++)
                {
                    var TopHoleTGVs = HoleTGVs[(int)SubLayer.T];
                    var WaistHoleTGVs = HoleTGVs[(int)SubLayer.W];
                    var BottomHoleTGVs = HoleTGVs[(int)SubLayer.B];

                    #region Common Information
                    lotData.Line.Add(TopHoleTGVs[r].Line.ToString());
                    lotData.Row.Add(TopHoleTGVs[r].Row.ToString());
                    lotData.SX.Add(double.TryParse(TopHoleTGVs[r].SX, out double SX) ? SX : 0);
                    lotData.SY.Add(double.TryParse(TopHoleTGVs[r].SY, out double SY) ? SY : 0);
                    lotData.RX.Add(double.TryParse(TopHoleTGVs[r].RX, out double RX) ? RX : 0);
                    lotData.RY.Add(double.TryParse(TopHoleTGVs[r].RY, out double RY) ? RY : 0);
                    lotData.DX.Add(float.TryParse(TopHoleTGVs[r].DX, out float DX) ? DX : 0);
                    lotData.DY.Add(float.TryParse(TopHoleTGVs[r].DY, out float DY) ? DY : 0);
                    if (lotData.StripKey == "")
                    {
                        lotData.StripKey = CommonMethod.GetStripUnitKey(TopHoleTGVs[r].StripX, TopHoleTGVs[r].StripY);
                    }
                    if (lotData.UnitKey == "")
                    {
                        lotData.UnitKey = $"{lotData.StripKey}.{CommonMethod.GetStripUnitKey(TopHoleTGVs[r].UnitX, TopHoleTGVs[r].UnitY)}";
                    }

                    lotData.PositionAccuracyX.Add(lotData.SX[r] - lotData.RX[r]);
                    lotData.PositionAccuracyY.Add(lotData.SY[r] - lotData.RY[r]);
                    lotData.Result.Add(TopHoleTGVs[r].Result);
                    lotData.UnitNum.Add(TopHoleTGVs[r].UnitX.ToString());
                    lotData.ResultType.Add("");

                    lotData.ID.Add(TopHoleTGVs[r].ID.ToString());
                    #endregion

                    #region Top Information
                    //****************************** TOP ******************************//
                    lotData.TopDiameters.Add(Convert.ToDouble(TopHoleTGVs[r].BottomSize));
                    lotData.TopRoundness.Add(double.TryParse(TopHoleTGVs[r].Roundness, out double roundnessT) ? roundnessT : 0);
                    lotData.TopRoundness2.Add(double.TryParse(TopHoleTGVs[r].FixedHole, out double fixedHoleT) ? fixedHoleT : 0);
                    lotData.TopDevX.Add(Convert.ToDouble(TopHoleTGVs[r].DevX));
                    lotData.TopDevY.Add(Convert.ToDouble(TopHoleTGVs[r].DevY));
                    lotData.TopClassification.Add(TopHoleTGVs[r].ClassificationName);

                    if (TopHoleTGVs[r].Result == "NG")
                    {
                        lotData.Result[lotData.TopDiameters.Count - 1] = "NG";
                        lotData.TopNG += 1.0;
                        lotData.IsNGPnl = true;

                        if (TopHoleTGVs[r].BottomSizeR == "NG")
                        {
                            lotData.ResultType[lotData.TopDiameters.Count - 1] = "TSize";
                        }
                    }
                    #endregion

                    #region Waist Information
                    //****************************** WAIST ******************************//
                    lotData.WaistDiameters.Add(Convert.ToDouble(WaistHoleTGVs[r].BottomSize));
                    lotData.WaistRoundness.Add(double.TryParse(WaistHoleTGVs[r].Roundness, out double roundnessW) ? roundnessW : 0);
                    lotData.WaistRoundness2.Add(double.TryParse(WaistHoleTGVs[r].FixedHole, out double fixedHoleW) ? fixedHoleW : 0);
                    lotData.WaistDevX.Add(Convert.ToDouble(WaistHoleTGVs[r].DevX));
                    lotData.WaistDevY.Add(Convert.ToDouble(WaistHoleTGVs[r].DevY));
                    lotData.WaistClassification.Add(WaistHoleTGVs[r].ClassificationName);

                    if (WaistHoleTGVs[r].Result == "NG")
                    {
                        lotData.Result[lotData.WaistDiameters.Count - 1] = "NG";
                        lotData.WaistNG += 1.0;
                        lotData.IsNGPnl = true;

                        if (WaistHoleTGVs[r].BottomSizeR == "NG")
                        {
                            lotData.ResultType[lotData.WaistDiameters.Count - 1] = "WSize";
                        }
                    }
                    #endregion

                    #region Bottom Information
                    //****************************** BOTTOM ******************************//
                    lotData.BottomDiameters.Add(Convert.ToDouble(BottomHoleTGVs[r].BottomSize));
                    lotData.BottomRoundness.Add(double.TryParse(BottomHoleTGVs[r].Roundness, out double roundnessB) ? roundnessB : 0);
                    lotData.BottomRoundness2.Add(double.TryParse(BottomHoleTGVs[r].FixedHole, out double fixedHoleB) ? fixedHoleB : 0);
                    lotData.BottomClassification.Add(BottomHoleTGVs[r].ClassificationName);


                    if (BottomHoleTGVs[r].Result == "NG")
                    {
                        lotData.Result[lotData.BottomDiameters.Count - 1] = "NG";
                        lotData.BottomNG += 1.0;
                        lotData.IsNGPnl = true;

                        if (BottomHoleTGVs[r].BottomSizeR == "NG")
                        {
                            lotData.ResultType[lotData.BottomDiameters.Count - 1] = "BSize";
                        }
                    }
                    #endregion

                    lotDatas[i] = lotData;
                }
            });

            return lotDatas.ToList();
        }

        SKBitmap imgUnit;
        const int idxXMin = 0;
        const int idxXMax = 1;
        const int idxYMin = 2;
        const int idxYMax = 3;
        float radiusHoleUnit = 1f;
        float radiusHolePanel = 4f;
        const int sizeImgUnitExport = 1550;
        const int sizeImgPanelExport = 15500;
        Task<DataTable> taskReadCSVFile;
        Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel = new Dictionary<string, Dictionary<string, List<DataRow>>>();
        Dictionary<string, Dictionary<string, float[]>> areaPanel = new Dictionary<string, Dictionary<string, float[]>>();
        private async Task<DataTable> ReadCSVDrillData(ParamsValue param)
        {
            var tbHolesCSV = new DataTable();
            if (param != null)
            {
                var pathcsv = CommonMethod.GetPathCSVDrillDataFile(param);
                try
                {
                    tbHolesCSV = await FileHelper.ConvertCsvToDataTable(pathcsv, new CancellationToken());

                    string unitSample = string.Empty;
                    string stripSample = string.Empty;
                    await Task.Run(() =>
                    {
                        holesPanel.Clear();
                        areaPanel.Clear();
                        var cols = CommonData.ColsNameTable.TbHoleCSV;
                        //group row to dic
                        foreach (DataRow row in tbHolesCSV.Rows)
                        {
                            if ((row[cols.StripX].NullString() != "0" || row[cols.StripY].NullString() != "0")
                                && (row[cols.UnitX].NullString() != "0" || row[cols.UnitY].NullString() != "0"))
                            {
                                string rStrip = CommonMethod.GetStripUnitKey(row[cols.StripX], row[cols.StripY]);
                                string rUnit = $"{rStrip}.{CommonMethod.GetStripUnitKey(row[cols.UnitX], row[cols.UnitY])}";

                                if (!holesPanel.ContainsKey(rStrip))
                                {
                                    if (stripSample == "") stripSample = rStrip;
                                    holesPanel[rStrip] = new Dictionary<string, List<DataRow>>();
                                    areaPanel[rStrip] = new Dictionary<string, float[]>();
                                }
                                if (!holesPanel[rStrip].ContainsKey(rUnit))
                                {
                                    if (unitSample == "") unitSample = rUnit;
                                    holesPanel[rStrip][rUnit] = new List<DataRow>();
                                    areaPanel[rStrip][rUnit] = new float[4];
                                }
                                holesPanel[rStrip][rUnit].Add(row);
                            }
                        }
                        //set min max coordinate for each unit
                        foreach (var strip in holesPanel)
                        {
                            foreach (var unit in strip.Value)
                            {
                                try
                                {
                                    var listHoleUnit = unit.Value;
                                    areaPanel[strip.Key][unit.Key][idxXMin] = listHoleUnit.Min(r => r[cols.X].ToFloat());//xMin
                                    areaPanel[strip.Key][unit.Key][idxXMax] = listHoleUnit.Max(r => r[cols.X].ToFloat());//xMax
                                    areaPanel[strip.Key][unit.Key][idxYMin] = listHoleUnit.Min(r => r[cols.Y].ToFloat());//yMin
                                    areaPanel[strip.Key][unit.Key][idxYMax] = listHoleUnit.Max(r => r[cols.Y].ToFloat());//yMax
                                }
                                catch { }
                            }
                        }

                        GetImgUnitSample(stripSample, unitSample);


                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\r\n" + ex.StackTrace, "Read CSV drill data err!");
                }

            }
            return tbHolesCSV;
        }
        private void GetImgUnitSample(string stripName, string unitName)
        {
            imgUnit = new SKBitmap(sizeImgUnitExport, sizeImgUnitExport);
            if (holesPanel != null && holesPanel.TryGetValue(stripName, out Dictionary<string, List<DataRow>> strip)
                && strip.TryGetValue(unitName, out List<DataRow> listHoleUnit))
            {
                var cols = CommonData.ColsNameTable.TbHoleCSV;
                using (var canvas = new SKCanvas(imgUnit))
                using (var paint = new SKPaint())
                {
                    canvas.Clear(SKColors.White);
                    paint.IsAntialias = true;
                    paint.StrokeCap = SKStrokeCap.Round;
                    paint.StrokeJoin = SKStrokeJoin.Round;
                    paint.Color = SKColors.Black;

                    var fValues = areaPanel[stripName][unitName];
                    float xMin = fValues[idxXMin];
                    float xMax = fValues[idxXMax];
                    float yMin = fValues[idxYMin];
                    float yMax = fValues[idxYMax];

                    float ratio = CommonMethod.GetRatio(sizeImgUnitExport, sizeImgUnitExport, xMax, xMin, yMax, yMin);

                    var offsetX = CommonMethod.GetOffset(sizeImgUnitExport, xMax, xMin, ratio);
                    var offsetY = CommonMethod.GetOffset(sizeImgUnitExport, yMax, yMin, ratio);

                    foreach (DataRow row in listHoleUnit)
                    {
                        var x = CommonMethod.GetXCoordinate(row[cols.X].ToInt(), xMin, xMax, ratio, offsetX);
                        var y = CommonMethod.GetYCoordinate(row[cols.Y].ToInt(), yMin, yMax, ratio, offsetY);

                        canvas.DrawCircle(x, y, radiusHoleUnit, paint);
                    }   
                }
            }
        }
        public bool ExportImage(List<LotData> lotDatas, ParamsValue param, ReportData rd)
        {
            bool result = false;
            if (lotDatas == null || lotDatas.Count <= 0 || param == null)
            {
                return result;
            }

            var colDrillName = CommonData.ColsNameTable.TbHoleCSV;

            var pathFolderSave = CommonMethod.GetPathMergeTGVDataFolder(param);
            if (!Directory.Exists(pathFolderSave))
            {
                Directory.CreateDirectory(pathFolderSave);
            }
            string pathImgPanelSave = CommonMethod.GetPathMergeTGVChartImage(param);

            try
            {
                //draw image and save
                using (var bmPanel = SKSurface.Create(new SKImageInfo(sizeImgPanelExport, sizeImgPanelExport)))
                using (var paint = new SKPaint())
                {
                    var canvasPanel = bmPanel.Canvas;
                    canvasPanel.Clear(SKColors.White);

                    paint.IsAntialias = true;
                    paint.StrokeCap = SKStrokeCap.Round;
                    paint.StrokeJoin = SKStrokeJoin.Round;

                    float xMinPanel = areaPanel.Min(s => s.Value.Min(u => u.Value[idxXMin]));
                    float xMaxPanel = areaPanel.Max(s => s.Value.Max(u => u.Value[idxXMax]));
                    float yMinPanel = areaPanel.Min(s => s.Value.Min(u => u.Value[idxYMin]));
                    float yMaxPanel = areaPanel.Max(s => s.Value.Max(u => u.Value[idxYMax]));
                    float ratioPanel = CommonMethod.GetRatioMarginByPixel(sizeImgPanelExport, sizeImgPanelExport, xMaxPanel, xMinPanel, yMaxPanel, yMinPanel, 100f);
                    float offsetXPanel = CommonMethod.GetOffset(sizeImgPanelExport, xMaxPanel, xMinPanel, ratioPanel);
                    float offsetYPanel = CommonMethod.GetOffset(sizeImgPanelExport, yMaxPanel, yMinPanel, ratioPanel);

                    foreach (LotData lotData in lotDatas)
                    {
                        string stripKey = lotData.StripKey;
                        string unitKey = lotData.UnitKey;

                        if (!areaPanel.TryGetValue(stripKey, out var strip))
                        {
                            return false;
                        }
                        if (!strip.TryGetValue(unitKey, out var fValues))
                        {
                            return false;
                        }
                        float xMinUnit = fValues[idxXMin];
                        float xMaxUnit = fValues[idxXMax];
                        float yMinUnit = fValues[idxYMin];
                        float yMaxUnit = fValues[idxYMax];
                        float ratioUnit = CommonMethod.GetRatioMarginByPixel(sizeImgUnitExport, sizeImgUnitExport, xMaxUnit, xMinUnit, yMaxUnit, yMinUnit, 50f);
                        float offsetXUnit = CommonMethod.GetOffset(sizeImgUnitExport, xMaxUnit, xMinUnit, ratioUnit);
                        float offsetYUnit = CommonMethod.GetOffset(sizeImgUnitExport, yMaxUnit, yMinUnit, ratioUnit);

                        string pathImgUnitSave = CommonMethod.GetPathTGVUnitImage(param, lotData.CouponID);

                        using (var bmUnit = imgUnit.Copy())
                        using (var canvasUnit = new SKCanvas(bmUnit))
                        {
                            for (int i = 0; i < lotData.Result.Count; i++)
                            {
                                float dx = lotData.DX[i];
                                float dy = lotData.DY[i];

                                //draw panel
                                var xPanel = CommonMethod.GetXCoordinate(dx, xMinPanel, xMaxPanel, ratioPanel, offsetXPanel);
                                var yPanel = CommonMethod.GetYCoordinate(dy, yMinPanel, yMaxPanel, ratioPanel, offsetYPanel);

                                //drill hole
                                paint.Color = SKColors.LightGray;
                                float radiusHolePanel = this.radiusHolePanel * 5f;

                                //hole NG
                                if (lotData.ResultType[i] == "TSize")
                                {
                                    if (lotData.TopDiameters[i] > rd.topstandard)
                                    {
                                        paint.Color = SKColors.Red;
                                        rd.TopMaxNG++;
                                    }
                                    else
                                    {
                                        paint.Color = SKColors.Orange;
                                        rd.TopMinNG++;
                                    }
                                }
                                else if (lotData.ResultType[i] == "WSize")
                                {
                                    if (lotData.WaistDiameters[i] > rd.waiststandard)
                                    {
                                        paint.Color = SKColors.DarkGreen;
                                        rd.WaistMaxNG++;
                                    }
                                    else
                                    {
                                        paint.Color = SKColors.LightGreen;
                                        rd.WaistMinNG++;
                                    }
                                }
                                else if (lotData.ResultType[i] == "BSize")
                                {
                                    if (lotData.BottomDiameters[i] > rd.bottomstandard)
                                    {
                                        paint.Color = SKColors.DarkBlue;
                                        rd.BottomMaxNG++;
                                    }
                                    else
                                    {
                                        paint.Color = SKColors.DeepSkyBlue;
                                        rd.BottomMinNG++;
                                    }
                                }
                                else
                                {
                                    radiusHolePanel = this.radiusHolePanel;
                                }
                                canvasPanel.DrawCircle(xPanel, yPanel, radiusHolePanel, paint);
                                //**************

                                //draw unit
                                if (lotData.Result[i] == "NG")
                                {
                                    var xUnit = CommonMethod.GetXCoordinate(dx, xMinUnit, xMaxUnit, ratioUnit, offsetXUnit);
                                    var yUnit = CommonMethod.GetYCoordinate(dy, yMinUnit, yMaxUnit, ratioUnit, offsetYUnit);
                                    paint.Color = SKColors.Red;
                                    canvasUnit.DrawCircle(xUnit, yUnit, radiusHoleUnit * 3f, paint);
                                }
                            }
                            //save unit image
                            using (var image = SKImage.FromBitmap(bmUnit))
                            {
                                SaveSKImageToFile(image, pathImgUnitSave);
                            }
                        }
                    }
                    //save panel image
                    using (var image = bmPanel.Snapshot())
                    {
                        SaveSKImageToFile(image, pathImgPanelSave);
                    }
                }
                result = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n" + ex.StackTrace, "Export Image err!");
                return result;
            }
            return result;
        }
        private void SaveSKImageToFile(SKImage image, string path)
        {
            using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
            using (var stream = File.OpenWrite(path))
            {
                data.SaveTo(stream);
            }
        }

        public bool MakeExcel(string fileExcelPath, List<LotData> lotdatas, ReportData rd, string chartImagePath)
        {
            if (lotdatas == null || lotdatas.Count == 0)
                return false;

            var byteBaseFile = Properties.Resources.TGV_Base;
            var streamBaseFile = new MemoryStream(byteBaseFile, writable: false);
            Workbook workbook = new Workbook(streamBaseFile);

            #region Update (Remove/Create) Sheet Base
            if (lotdatas.Count() <= 25)
            {
                for (int i = 0; i < 25 - lotdatas.Count(); i++)
                {
                    workbook.Worksheets.RemoveAt(lotdatas.Count);
                }
            }
            else
            {
                for (int i = 0; i < lotdatas.Count() - 25; i++)
                {
                    var copiedSheet = workbook.Worksheets.Insert(25 + i, SheetType.Worksheet);
                    copiedSheet.Copy(workbook.Worksheets[24]);
                }
            }
            #endregion

            #region Chart Sheet
            Worksheet worksheet = workbook.Worksheets[lotdatas.Count()];

            //Model
            Cell cell = worksheet.Cells[3, 2];
            cell.PutValue(rd.model);

            //LotNo
            cell = worksheet.Cells[3, 6];
            cell.PutValue(rd.lotnum);

            //Max T W B
            cell = worksheet.Cells[8, 2];
            cell.PutValue(rd.t_max);

            cell = worksheet.Cells[8, 3];
            cell.PutValue(rd.w_max);

            cell = worksheet.Cells[8, 4];
            cell.PutValue(rd.b_max);

            //Avg
            cell = worksheet.Cells[9, 2];
            cell.PutValue(rd.t_ave);

            cell = worksheet.Cells[9, 3];
            cell.PutValue(rd.w_ave);

            cell = worksheet.Cells[9, 4];
            cell.PutValue(rd.b_ave);

            //Min
            cell = worksheet.Cells[10, 2];
            cell.PutValue(rd.t_min);

            cell = worksheet.Cells[10, 3];
            cell.PutValue(rd.w_min);

            cell = worksheet.Cells[10, 4];
            cell.PutValue(rd.b_min);

            //Range
            cell = worksheet.Cells[11, 2];
            cell.PutValue(rd.t_max - rd.t_min);

            cell = worksheet.Cells[11, 3];
            cell.PutValue(rd.w_max - rd.w_min);

            cell = worksheet.Cells[11, 4];
            cell.PutValue(rd.b_max - rd.b_min);

            //Cp
            cell = worksheet.Cells[12, 2];
            cell.PutValue(rd.t_cp);

            cell = worksheet.Cells[12, 3];
            cell.PutValue(rd.w_cp);

            cell = worksheet.Cells[12, 4];
            cell.PutValue(rd.b_cp);

            //Cpk
            cell = worksheet.Cells[13, 2];
            cell.PutValue(rd.t_cpk);

            cell = worksheet.Cells[13, 3];
            cell.PutValue(rd.w_cpk);

            cell = worksheet.Cells[13, 4];
            cell.PutValue(rd.b_cpk);

            //TW
            cell = worksheet.Cells[14, 2];
            cell.PutValue(rd.t_ave - rd.w_ave);

            cell = worksheet.Cells[14, 4];
            cell.PutValue(rd.b_ave - rd.w_ave);

            //TB
            cell = worksheet.Cells[15, 2];
            cell.PutValue(rd.t_ave - rd.b_ave);

            //Roundness
            cell = worksheet.Cells[16, 2];
            cell.PutValue(rd.t_roundness);

            cell = worksheet.Cells[16, 3];
            cell.PutValue(rd.w_roundness);

            cell = worksheet.Cells[16, 4];
            cell.PutValue(rd.b_roundness);

            //Thickness
            //TA

            // Total Quantity
            cell = worksheet.Cells[38, 1];
            cell.PutValue(rd.cnt_total);

            // OK Quantity
            cell = worksheet.Cells[38, 2];
            cell.PutValue(rd.cnt_total - rd.cnt_ng);

            // NG Quantity
            cell = worksheet.Cells[38, 3];
            cell.PutValue(rd.cnt_ng);

            // % OK
            cell = worksheet.Cells[39, 2];
            cell.PutValue(Convert.ToDouble(rd.cnt_total - rd.cnt_ng) / Convert.ToDouble(rd.cnt_total));

            // % NG
            cell = worksheet.Cells[39, 3];
            cell.PutValue(Convert.ToDouble(rd.cnt_ng) / Convert.ToDouble(rd.cnt_total));

            //DefectMap
            cell = worksheet.Cells[47, 7];
            cell.PutValue("Top Max Over");

            cell = worksheet.Cells[47, 8];
            cell.PutValue(rd.TopMaxNG);

            cell = worksheet.Cells[48, 7];
            cell.PutValue("Top Min Over");

            cell = worksheet.Cells[48, 8];
            cell.PutValue(rd.TopMinNG);

            cell = worksheet.Cells[49, 7];
            cell.PutValue("Waist Max Over");

            cell = worksheet.Cells[49, 8];
            cell.PutValue(rd.WaistMaxNG);

            cell = worksheet.Cells[50, 7];
            cell.PutValue("Waist Min Over");

            cell = worksheet.Cells[50, 8];
            cell.PutValue(rd.WaistMinNG);

            cell = worksheet.Cells[51, 7];
            cell.PutValue("Bottom Max Over");

            cell = worksheet.Cells[51, 8];
            cell.PutValue(rd.BottomMaxNG);

            cell = worksheet.Cells[52, 7];
            cell.PutValue("Bottom Min Over");

            cell = worksheet.Cells[52, 8];
            cell.PutValue(rd.BottomMinNG);

            // Image
            if (File.Exists(chartImagePath))
            {
                int Image = worksheet.Pictures.Add(47, 0, chartImagePath);
                // Change Size of Chart.png
                Picture picture = worksheet.Pictures[Image];
                picture.Width = 450;
                picture.Height = 450;
            }

            //Accuracy 
            //X MAX Min NG
            double DevXMax = 0;
            double DevXMin = 999;
            double DevXNG = 0;
            double DevYMax = 0;
            double DevYMin = 999;
            double DevYNG = 0;

            foreach (var d in lotdatas)
            {
                if (DevXMax < d.TopDevX.Max())
                    DevXMax = d.TopDevX.Max();

                if (DevXMin > d.TopDevX.Min())
                    DevXMin = d.TopDevX.Min();

                foreach (var n in d.TopDevX)
                {
                    if (n < -10 || n > 10)
                        DevXNG++;
                }

                if (DevYMax < d.TopDevY.Max())
                    DevYMax = d.TopDevY.Max();

                if (DevYMin > d.TopDevY.Min())
                    DevYMin = d.TopDevY.Min();

                foreach (var n in d.TopDevY)
                {
                    if (n < -10 || n > 10)
                        DevYNG++;
                }

            }

            cell = worksheet.Cells[8, 12];
            cell.PutValue(DevXMax);

            cell = worksheet.Cells[8, 13];
            cell.PutValue(DevXMin);

            cell = worksheet.Cells[8, 14];
            cell.PutValue(DevXNG);

            cell = worksheet.Cells[10, 12];
            cell.PutValue(DevYMax);

            cell = worksheet.Cells[10, 13];
            cell.PutValue(DevYMin);

            cell = worksheet.Cells[10, 14];
            cell.PutValue(DevYNG);

            //Distributon
            //Top 
            cell = worksheet.Cells[34, 11];
            cell.PutValue(rd.t_ave);

            cell = worksheet.Cells[34, 12];
            cell.PutValue(rd.t_max);

            cell = worksheet.Cells[34, 13];
            cell.PutValue(rd.t_min);

            //Waist
            cell = worksheet.Cells[44, 11];
            cell.PutValue(rd.w_ave);

            cell = worksheet.Cells[44, 12];
            cell.PutValue(rd.w_max);

            cell = worksheet.Cells[44, 13];
            cell.PutValue(rd.w_min);

            //Bottom
            cell = worksheet.Cells[54, 11];
            cell.PutValue(rd.b_ave);

            cell = worksheet.Cells[54, 12];
            cell.PutValue(rd.b_max);

            cell = worksheet.Cells[54, 13];
            cell.PutValue(rd.b_min);

            int tmp = 0;
            // Top Frequency
            foreach (var tf in rd.Tfrequency)
            {

                cell = worksheet.Cells[3 + tmp, 18];
                cell.PutValue(tf.Key.Item2);

                cell = worksheet.Cells[3 + tmp, 19];
                cell.PutValue(tf.Value);

                tmp++;

            }

            tmp = 0;
            // Waist Frequency
            foreach (var tf in rd.Wfrequency)
            {

                cell = worksheet.Cells[3 + tmp, 20];
                cell.PutValue(tf.Value);

                tmp++;
            }
            #endregion

            #region Data Sheet
            for (int i = 0; i < lotdatas.Count(); i++)
            {
                worksheet = workbook.Worksheets[i];
                worksheet.Cells.SetColumnWidth(1, 14);
                worksheet.Cells.SetColumnWidth(4, 12);
                worksheet.Cells.SetColumnWidth(14, 12);
                worksheet.Cells.SetColumnWidth(15, 12);

                worksheet.Name = lotdatas[i].CouponID;

                #region Header
                cell = worksheet.Cells[0, 0];
                cell.PutValue("ID");

                cell = worksheet.Cells[0, 1];
                cell.PutValue("Lot No");

                cell = worksheet.Cells[0, 2];
                cell.PutValue("Line");

                cell = worksheet.Cells[0, 3];
                cell.PutValue("Row");

                cell = worksheet.Cells[0, 4];
                cell.PutValue("X");

                cell = worksheet.Cells[0, 5];
                cell.PutValue("Y");

                cell = worksheet.Cells[0, 6];
                cell.PutValue("Top");

                cell = worksheet.Cells[0, 7];
                cell.PutValue("Waist");

                cell = worksheet.Cells[0, 8];
                cell.PutValue("Bottom");

                cell = worksheet.Cells[0, 9];
                cell.PutValue("T-R");

                cell = worksheet.Cells[0, 10];
                cell.PutValue("W-R");

                cell = worksheet.Cells[0, 11];
                cell.PutValue("B-R");

                cell = worksheet.Cells[0, 12];
                cell.PutValue("Result");

                cell = worksheet.Cells[0, 13];
                cell.PutValue("");

                cell = worksheet.Cells[0, 14];
                cell.PutValue("SX");

                cell = worksheet.Cells[0, 15];
                cell.PutValue("SY");

                cell = worksheet.Cells[0, 16];
                cell.PutValue("DevX");

                cell = worksheet.Cells[0, 17];
                cell.PutValue("DevY");

                cell = worksheet.Cells[0, 20];
                cell.PutValue("Top");

                cell = worksheet.Cells[0, 21];
                cell.PutValue("TNormal");

                cell = worksheet.Cells[0, 22];
                cell.PutValue("Waist");

                cell = worksheet.Cells[0, 23];
                cell.PutValue("WNormal");

                cell = worksheet.Cells[0, 24];
                cell.PutValue("Bottom");

                cell = worksheet.Cells[0, 25];
                cell.PutValue("BNormal");

                cell = worksheet.Cells[0, 27];
                cell.PutValue("DrillX");

                cell = worksheet.Cells[0, 28];
                cell.PutValue("DrillY");

                cell = worksheet.Cells[0, 30];
                cell.PutValue("Top Classification");

                cell = worksheet.Cells[0, 31];
                cell.PutValue("Waist Classification");

                cell = worksheet.Cells[0, 32];
                cell.PutValue("Bottom Classification");
                #endregion

                for (int j = 0; j < lotdatas[i].Result.Count; j++)
                {
                    cell = worksheet.Cells[1 + j, 0];
                    cell.PutValue(lotdatas[i].ID[j]);

                    cell = worksheet.Cells[1 + j, 1];
                    cell.PutValue(lotdatas[i].LotNo);

                    cell = worksheet.Cells[1 + j, 2];
                    cell.PutValue(lotdatas[i].Line[j]);

                    cell = worksheet.Cells[1 + j, 3];
                    cell.PutValue(lotdatas[i].Row[j]);

                    cell = worksheet.Cells[1 + j, 4];
                    cell.PutValue(lotdatas[i].RX[j]);

                    cell = worksheet.Cells[1 + j, 5];
                    cell.PutValue(lotdatas[i].RY[j]);

                    cell = worksheet.Cells[1 + j, 6];
                    if (lotdatas[i].TopDiameters.Count == 0)
                    {
                        cell.PutValue("0");

                    }
                    else
                    {
                        cell.PutValue(lotdatas[i].TopDiameters[j]);
                    }

                    cell = worksheet.Cells[1 + j, 7];
                    if (lotdatas[i].WaistDiameters.Count == 0)
                    {
                        cell.PutValue(0);
                    }
                    else
                    {
                        cell.PutValue(lotdatas[i].WaistDiameters[j]);
                    }

                    cell = worksheet.Cells[1 + j, 8];
                    if (lotdatas[i].BottomDiameters.Count == 0)
                    {
                        cell.PutValue("0");
                    }
                    else
                    {
                        cell.PutValue(lotdatas[i].BottomDiameters[j]);
                    }

                    cell = worksheet.Cells[1 + j, 9];
                    if (lotdatas[i].TopRoundness.Count == 0)
                    {
                        cell.PutValue("0");
                    }
                    else
                    {
                        cell.PutValue(lotdatas[i].TopRoundness[j]);
                    }
                    cell = worksheet.Cells[1 + j, 10];
                    if (lotdatas[i].WaistRoundness.Count == 0)
                    {
                        cell.PutValue(0);
                    }
                    else
                    {
                        cell.PutValue(lotdatas[i].WaistRoundness[j]);
                    }

                    cell = worksheet.Cells[1 + j, 11];
                    if (lotdatas[i].BottomRoundness.Count == 0)
                    {
                        cell.PutValue("0");
                    }
                    else
                    {
                        cell.PutValue(lotdatas[i].BottomRoundness[j]);
                    }

                    cell = worksheet.Cells[1 + j, 12];
                    cell.PutValue(lotdatas[i].Result[j]);

                    cell = worksheet.Cells[1 + j, 13];
                    cell.PutValue("");

                    cell = worksheet.Cells[1 + j, 14];
                    cell.PutValue(lotdatas[i].SX[j]);

                    cell = worksheet.Cells[1 + j, 15];
                    cell.PutValue(lotdatas[i].SY[j]);

                    cell = worksheet.Cells[1 + j, 16];
                    cell.PutValue(lotdatas[i].TopDevX[j]);

                    cell = worksheet.Cells[1 + j, 17];
                    cell.PutValue(lotdatas[i].TopDevY[j]);

                    //normal
                    cell = worksheet.Cells[1 + j, 20];
                    cell.PutValue(lotdatas[i].TopNormal[j].Key);

                    cell = worksheet.Cells[1 + j, 21];
                    cell.PutValue(lotdatas[i].TopNormal[j].Value);

                    cell = worksheet.Cells[1 + j, 22];
                    cell.PutValue(lotdatas[i].WaistNormal[j].Key);

                    cell = worksheet.Cells[1 + j, 23];
                    cell.PutValue(lotdatas[i].WaistNormal[j].Value);

                    cell = worksheet.Cells[1 + j, 24];
                    cell.PutValue(lotdatas[i].BottomNormal[j].Key);

                    cell = worksheet.Cells[1 + j, 25];
                    cell.PutValue(lotdatas[i].BottomNormal[j].Value);

                    cell = worksheet.Cells[1 + j, 27];
                    cell.PutValue(lotdatas[i].DX[j]);

                    cell = worksheet.Cells[1 + j, 28];
                    cell.PutValue(lotdatas[i].DY[j]);

                    // Classification Name
                    cell = worksheet.Cells[1 + j, 30];
                    cell.PutValue(lotdatas[i].TopClassification[j]);

                    cell = worksheet.Cells[1 + j, 31];
                    cell.PutValue(lotdatas[i].WaistClassification[j]);

                    cell = worksheet.Cells[1 + j, 32];
                    cell.PutValue(lotdatas[i].BottomClassification[j]);

                }
            }
            #endregion

            try
            {
                workbook.Save(fileExcelPath);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save Excel Merge File Error: " + ex.Message + "\r\n" + ex.StackTrace);
                return false;
            }
        }

        private ReportData MakeReportData(List<LotData> lotdatas)
        {
            ReportData rd = new ReportData();
            foreach (var lotdata in lotdatas)
            {

                rd.model = lotdata.Model;
                rd.lotnum = lotdata.LotNo;
                rd.t_roundness += lotdata.TopRoundness.Average();
                rd.w_roundness += lotdata.WaistRoundness.Average();
                rd.b_roundness += lotdata.BottomRoundness.Average();

                if (rd.t_max < lotdata.TopDiameters.Max())
                    rd.t_max = lotdata.TopDiameters.Max();
                if (rd.w_max < lotdata.WaistDiameters.Max())
                    rd.w_max = lotdata.WaistDiameters.Max();
                if (rd.b_max < lotdata.BottomDiameters.Max())
                    rd.b_max = lotdata.BottomDiameters.Max();

                try
                {
                    if (rd.t_min > lotdata.TopDiameters.Where(x => x != 0).Min())
                        rd.t_min = lotdata.TopDiameters.Where(x => x != 0).Min();
                    if (rd.w_min > lotdata.WaistDiameters.Where(x => x != 0).Min())
                        rd.w_min = lotdata.WaistDiameters.Where(x => x != 0).Min();
                    if (rd.b_min > lotdata.BottomDiameters.Where(x => x != 0).Min())
                        rd.b_min = lotdata.BottomDiameters.Where(x => x != 0).Min();
                }
                catch
                {
                    rd.t_min = rd.w_min = rd.b_min = 0;
                }

                rd.t_ave += lotdata.TopDiameters.Average();
                rd.w_ave += lotdata.WaistDiameters.Average();
                rd.b_ave += lotdata.BottomDiameters.Average();

                double tmpavg = lotdata.TopDiameters.Average();
                foreach (var td in lotdata.TopDiameters)
                    rd.temp_t_stdDev += (tmpavg - td) * (tmpavg - td);

                rd.t_stdev += Math.Sqrt((rd.temp_t_stdDev / lotdata.TopDiameters.Count()));
                rd.temp_t_stdDev = 0;

                tmpavg = lotdata.WaistDiameters.Average();
                foreach (var td in lotdata.WaistDiameters)
                    rd.temp_w_stdDev += (tmpavg - td) * (tmpavg - td);

                rd.w_stdev += Math.Sqrt((rd.temp_w_stdDev / lotdata.WaistDiameters.Count()));
                rd.temp_w_stdDev = 0;

                tmpavg = lotdata.BottomDiameters.Average();
                foreach (var td in lotdata.BottomDiameters)
                    rd.temp_b_stdDev += (tmpavg - td) * (tmpavg - td);

                rd.b_stdev += Math.Sqrt((rd.temp_b_stdDev / lotdata.BottomDiameters.Count()));
                rd.temp_b_stdDev = 0;

                rd.cnt_zero += lotdata.TopDiameters.Count(n => n == 0);
                rd.cnt_zero += lotdata.WaistDiameters.Count(n => n == 0);
                rd.cnt_zero += lotdata.BottomDiameters.Count(n => n == 0);

                rd.cnt_ng += lotdata.Result.Count(s => s == "NG");
                rd.cnt_total += lotdata.TopDiameters.Count();
            }

            rd.t_roundness = rd.t_roundness / lotdatas.Count;
            rd.w_roundness = rd.w_roundness / lotdatas.Count;
            rd.b_roundness = rd.b_roundness / lotdatas.Count;
            rd.t_ave = rd.t_ave / lotdatas.Count;
            rd.w_ave = rd.w_ave / lotdatas.Count;
            rd.b_ave = rd.b_ave / lotdatas.Count;
            rd.t_stdev = rd.t_stdev / lotdatas.Count;
            rd.w_stdev = rd.w_stdev / lotdatas.Count;
            rd.b_stdev = rd.b_stdev / lotdatas.Count;

            int TCount = 0, WCount = 0; ;
            rd.topstandard = (int)Math.Round(rd.t_ave / 5.0) * 5;
            rd.waiststandard = (int)Math.Round(rd.w_ave / 5.0) * 5;
            rd.bottomstandard = (int)Math.Round(rd.b_ave / 5.0) * 5;
            foreach (var lotdata in lotdatas)
            {
                for (int i = 0; i < lotdata.TopDiameters.Count; i++)
                {
                    rd.out_dev += Convert.ToDouble(rd.topstandard) - Convert.ToDouble(lotdata.TopDiameters[i]);
                    rd.in_dev += Convert.ToDouble(rd.waiststandard) - Convert.ToDouble(lotdata.WaistDiameters[i]);

                }
                TCount += lotdata.TopDiameters.Count;
                WCount += lotdata.WaistDiameters.Count;
            }

            rd.out_dev = rd.out_dev / TCount;
            rd.in_dev = rd.in_dev / WCount;

            double tusl = rd.topstandard + 10;
            double tlsl = rd.topstandard - 10;
            rd.t_cp = (tusl - tlsl) / (6 * rd.t_stdev);

            double tcpu = (tusl - rd.t_ave) / (3 * rd.t_stdev);
            double tcpl = (rd.t_ave - tlsl) / (3 * rd.t_stdev);
            rd.t_cpk = Math.Min(tcpu, tcpl);

            double wusl = rd.waiststandard + 10;
            double wlsl = rd.waiststandard - 10;
            rd.w_cp = (wusl - wlsl) / (6 * rd.w_stdev);

            double wcpu = (wusl - rd.w_ave) / (3 * rd.w_stdev);
            double wcpl = (rd.w_ave - wlsl) / (3 * rd.w_stdev);
            rd.w_cpk = Math.Min(wcpu, wcpl);

            double busl = rd.bottomstandard + 10;
            double blsl = rd.bottomstandard - 10;
            rd.b_cp = (busl - blsl) / (6 * rd.b_stdev);

            double bcpu = (busl - rd.b_ave) / (3 * rd.b_stdev);
            double bcpl = (rd.b_ave - blsl) / (3 * rd.b_stdev);
            rd.b_cpk = Math.Min(bcpu, bcpl);

            if (rd.cnt_ng == 0)
            {
                rd.okng = "OK";
                rd.result = "OK";
            }
            else
            {
                rd.okng = "NG";
                rd.result = "NG";
            }


            foreach (var lotdata in lotdatas)
            {
                double tavg = lotdata.TopDiameters.Average();
                double sum = 0;
                foreach (var td in lotdata.TopDiameters)
                {
                    sum += (td - tavg) * (td - tavg);

                }
                lotdata.TopStdev = Math.Sqrt((sum / lotdata.TopDiameters.Count()));

                sum = 0;
                double wavg = lotdata.WaistDiameters.Average();
                foreach (var wd in lotdata.WaistDiameters)
                {
                    sum += (wd - wavg) * (wd - wavg);

                }
                lotdata.WaistStdev = Math.Sqrt((sum / lotdata.WaistDiameters.Count()));

                sum = 0;
                double bavg = lotdata.BottomDiameters.Average();
                foreach (var bd in lotdata.BottomDiameters)
                {
                    sum += (bd - bavg) * (bd - bavg);

                }
                lotdata.BottomStdev = Math.Sqrt((sum / lotdata.BottomDiameters.Count()));

                for (int i = 0; i < lotdata.Line.Count(); i++)
                {

                    //d.TopNormal.Add(new KeyValuePair<double, double>(d.TopDiameters[i], d.MakeNormal(d.TopDiameters[i], tavg, d.TopStdev)));
                    //d.WaistNormal.Add(new KeyValuePair<double, double>(d.WaistDiameters[i], d.MakeNormal(d.WaistDiameters[i], wavg, d.WaistStdev)));
                    //d.BottomNormal.Add(new KeyValuePair<double, double>(d.BottomDiameters[i], d.MakeNormal(d.BottomDiameters[i], bavg, d.BottomStdev)));
                    lotdata.TopNormal.Add(new KeyValuePair<double, double>(lotdata.TopDiameters[i], lotdata.MakeNormal(lotdata.TopDiameters[i], rd.t_ave, rd.t_stdev)));
                    lotdata.WaistNormal.Add(new KeyValuePair<double, double>(lotdata.WaistDiameters[i], lotdata.MakeNormal(lotdata.WaistDiameters[i], rd.w_ave, rd.w_stdev)));
                    lotdata.BottomNormal.Add(new KeyValuePair<double, double>(lotdata.BottomDiameters[i], lotdata.MakeNormal(lotdata.BottomDiameters[i], rd.b_ave, rd.b_stdev)));

                }

                lotdata.TopNormal.Sort((a, b) => a.Key.CompareTo(b.Key));
                lotdata.WaistNormal.Sort((a, b) => a.Key.CompareTo(b.Key));
                lotdata.BottomNormal.Sort((a, b) => a.Key.CompareTo(b.Key));

                foreach (var td in lotdata.TopDiameters)
                {
                    for (int i = 10; i < 90; i += 2)
                    {

                        if (!rd.Tfrequency.ContainsKey((i, i + 1)))
                        {
                            rd.Tfrequency.Add((i, i + 1), 0);
                        }


                        if (td >= i && td <= i + 1)
                        {

                            rd.Tfrequency[(i, i + 1)]++;
                            break;
                        }
                    }
                }

                foreach (var wd in lotdata.WaistDiameters)
                {
                    for (int j = 10; j < 90; j += 2)
                    {
                        if (!rd.Wfrequency.ContainsKey((j, j + 1)))
                        {
                            rd.Wfrequency.Add((j, j + 1), 0);
                        }

                        if (wd >= j && wd <= j + 1)
                        {

                            rd.Wfrequency[(j, j + 1)]++;
                            break;
                        }
                    }
                }
            }
            return rd;
        }

        public void UpdateSettingChange()
        {
            UpdateComboBoxSubLayer();
            btnSearchClassificated_Click(null, null);
        }

        private void UpdateComboBoxSubLayer()
        {
            if (listDataInfor != null)
            {
                listDataInfor.Clear();
            }
            if (CommonData.ProgSetting.Version == VmsVersion.TGV)
            {
                cbSubLayerTGV.SelectedIndex = (int)SubLayer.T;
                currentSubLayer = SubLayer.T;
                pnlSubLayer.Visible = true;
            }
            else
            {
                pnlSubLayer.Visible = false;
            }
        }

        private void cbSubLayerTGV_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            int index_selected = cbSubLayerTGV.SelectedIndex;
            currentSubLayer = (SubLayer)index_selected;
            btnInit();
            if (listDataInfor == null || listDataInfor.Count == 0)
                return;
            LoadFileToGridview(gdvworkPanelInfor, listDataInfor);
            UpdateDataGridView_TotalTopBottom(gdvworkPanelInfor);
        }

        #endregion

        bool bShowSearchClassificated = true;
        private void btnShowSearch_Click(object sender, EventArgs e)
        {
            bShowSearchClassificated = !bShowSearchClassificated;
            if (bShowSearchClassificated)
            {
                pnlSearch.Visible = true;
                btnShowSearch.IconChar = FontAwesome.Sharp.IconChar.AnglesLeft;
            }
            else
            {
                pnlSearch.Visible = false;
                btnShowSearch.IconChar = FontAwesome.Sharp.IconChar.AnglesRight;
            }
            gridChklag = false;
        }

        private void gdvworkPanelInfor_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gdvworkPanelInfor.IsCurrentCellDirty)
            {
                gdvworkPanelInfor.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gdvworkPanelInfor_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!isLoadDgvWorkPanelInfor) return;
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (e.ColumnIndex != Date.Index &&
                    e.ColumnIndex != Time.Index) return;

                var row = gdvworkPanelInfor.Rows[e.RowIndex];
                if (e.ColumnIndex == Date.Index)
                {
                    var panelNo = row.Cells[PanelNo.Index].Value.NullString();
                    var date = DateTime.ParseExact(row.Cells[e.ColumnIndex].Value.NullString(), "yyyy-MM-dd", null)
                              .ToString("yyyyMMdd");
                    var times = listDataInfor.Where(x => x.PanelNo == panelNo &&
                                                         x.Date == date)
                                             .Select(x => DateTime.ParseExact(x.Time, "HHmmss", null)
                                                                  .ToString("HH:mm:ss"))
                                             .ToList();
                    ((DataGridViewComboBoxCell)row.Cells[Time.Index]).DataSource = times;
                    row.Cells[Time.Index].Value = times.FirstOrDefault();
                }
                var data = ConvertRowDgvWorkPanelInfo2DataInfo(row);
                btnInit();
                UpdateRowDgvWorkPanelInfor(row, data);
                UpdateDataGridView_TotalTopBottom(gdvworkPanelInfor);
            }
        }
        private DataInfor ConvertRowDgvWorkPanelInfo2DataInfo(DataGridViewRow RowDgvWorkPanelInfo)
        {
            var panelNo = RowDgvWorkPanelInfo.Cells[PanelNo.Index].Value.NullString();
            var date = DateTime.ParseExact(RowDgvWorkPanelInfo.Cells[Date.Index].Value.NullString(), "yyyy-MM-dd", null)
                              .ToString("yyyyMMdd");
            var time = DateTime.ParseExact(RowDgvWorkPanelInfo.Cells[Time.Index].Value.NullString(), "HH:mm:ss", null)
                                .ToString("HHmmss");
            return listDataInfor.Where(x => x.PanelNo == panelNo &&
                                            x.Date == date &&
                                            x.Time == time)
                                .FirstOrDefault();
        }
    }
}