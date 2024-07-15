using AKC.VMS.common;
using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.controller;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using ZedGraph;
using static System.Windows.Forms.AxHost;

namespace AKC.VMS.FormMainTabWindows.kcc
{
    public partial class FormClassificationResultKcc : Form
    {
        private FormClassificationResultController formClassificationResultController = new FormClassificationResultController();

        private List<ClassificationResultInfo> g_searchDataList;

        private bool gridChkAddFlag = false;

        List<string> g_ResultDateList;

        public FormClassificationResultKcc()
        {
            InitializeComponent();

            gridtPanelResultList.AutoGenerateColumns = false;
            gridtPanelResultList.Columns[0].Frozen = true;
            gridKccReport.AutoGenerateColumns = false;
            gridHiddenKccReport.AutoGenerateColumns = false;
            gridClassificationStatusPanel.AutoGenerateColumns = false;
            gridHiddenClassificationStatusPanel.AutoGenerateColumns = false;
        }

        private void gridtPanelResultList_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            {
                if (e.ColumnIndex == 0 && e.RowIndex == -1 && !gridChkAddFlag)
                {
                    e.PaintBackground(e.ClipBounds, false);

                    Point pt = e.CellBounds.Location;  // where you want the bitmap in the cell

                    int nChkBoxWidth = 15;
                    int nChkBoxHeight = 15;
                    int offsetx = (e.CellBounds.Width - nChkBoxWidth) / 2;
                    int offsety = (e.CellBounds.Height - nChkBoxHeight) / 2;

                    pt.X += offsetx;
                    pt.Y += offsety;

                    CheckBox cb = new CheckBox();
                    cb.Size = new Size(nChkBoxWidth, nChkBoxHeight);
                    cb.Location = pt;
                    cb.CheckedChanged += new EventHandler(gridtPanelResultList_HeaderCheckedChanged);

                    ((DataGridView)sender).Controls.Add(cb);
                    gridChkAddFlag = true;
                    e.Handled = true;
                }
            }
        }

        private void gridtPanelResultList_HeaderCheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in gridtPanelResultList.Rows)
            {
                row.Cells["chk"].Value = ((CheckBox)sender).Checked;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            WorkInfoMst result = new WorkInfoMst();

            using (var formSearchJob = new FormSearchWorkInfo(result))
            {
                formSearchJob.Owner = this;

                if (ComFormUtill.callModal(this, formSearchJob) == DialogResult.OK)
                {
                    ComWaitUtill comWaitUtill = new ComWaitUtill();
                    comWaitUtill.Show(this);

                    g_searchDataList = null;
                    gridtPanelResultList.Rows.Clear();

                    if (result == null)
                    {
                        comWaitUtill.Close();
                        MessageBox.Show("LOT 기준 작업정보 설정에 실패하였습니다.");
                        return;
                    }

                    g_ResultDateList = formSearchJob.GetResultDate();//2024.06.30 SHIN.JW Lot 작업 결과 리스트에서 날짜만 추출, 오름차순 정렬

                    ClassificationResultInfo param = new ClassificationResultInfo();

                    param.LotNo = result.LotNo;
                    param.Tool = result.Tool;
                    param.JobId = result.JobId;
                    param.RecipeId = result.RecipeId;
                    param.TopLayer = result.TopLayer;
                    param.BottomLayer = result.BottomLayer;
                    param.UnitOKCount = result.UnitOKCount;
                    param.StripOKCount = result.StripOKCount;
                    param.PanelOKCount = result.PanelOKCount;
                    param.HDate = result.Date;
                    ComFormUtill.setClassParameterView(tblpWorkInfo, param);

                    searchPanelResultListKcc(param);

                    comWaitUtill.Close();
                    btnReSearch.Enabled = true;
                }
            }
        }

        private void gridtPanelResultList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (e.Button == MouseButtons.Right)
            {
                return;
            }

            if (e.ColumnIndex == 0)
            {
                gridtPanelResultList.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = !bool.Parse(gridtPanelResultList.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString());
            }

            gridKccReport.DataSource = new List<KccReportInfo>();
            gridTopItsData.DataSource = new List<string>().Select(s => new { itsGatheringData = s }).ToList();
            gridBottomItsData.DataSource = new List<string>().Select(s => new { itsGatheringData = s }).ToList();
            gridClassificationStatusPanel.DataSource = new List<ClassificationStatus>();

            int idx = int.Parse(gridtPanelResultList.Rows[e.RowIndex].Cells["idx"].Value.ToString());

            if (g_searchDataList[idx].KccReportDataList != null)
            {
                gridKccReport.DataSource = g_searchDataList[idx].KccReportDataList;
            }
            else
            {
                MessageBox.Show("해당 자료는 성적서 조회 실패한 자료입니다.");
                return;
            }

            if (g_searchDataList[idx].topItsDataList != null)
            {
                var topItsData = g_searchDataList[idx].topItsDataList.Select(s => new { itsGatheringData = s }).ToList();
                gridTopItsData.DataSource = topItsData;
            }
            else
            {
                MessageBox.Show("해당 자료는 TOP ITS 조회 실패한 자료입니다.");
                return;
            }

            if (g_searchDataList[idx].BottomItsDataList != null)
            {
                var bottomItsData = g_searchDataList[idx].BottomItsDataList.Select(s => new { itsGatheringData = s }).ToList();
                gridBottomItsData.DataSource = bottomItsData;
            }
            else
            {
                MessageBox.Show("해당 자료는 BOTTOM ITS 조회 실패한 자료입니다.");
                return;
            }

            if (g_searchDataList[idx].ClassificationStatusesList != null)
            {
                gridClassificationStatusPanel.DataSource = g_searchDataList[idx].ClassificationStatusesList;
            }
            else
            {
                MessageBox.Show("해당 자료는 분류현황 조회 실패한 자료입니다.");
                return;
            }
            tbSelectRowIdx.Text = idx.ToString();
        }

        private void btnExportReportAll_Click(object sender, EventArgs e)
        {
            List<ClassificationResultInfo> exportList = new List<ClassificationResultInfo>();
            for (int i = 0; i < gridtPanelResultList.Rows.Count; i++)
            {
                if (bool.Parse(gridtPanelResultList.Rows[i].Cells["chk"].Value.ToString()))
                {
                    int idx = int.Parse(gridtPanelResultList.Rows[i].Cells["idx"].Value.ToString());

                    if ("NO".Equals(g_searchDataList[idx].TopClassificationEnd) || "NO".Equals(g_searchDataList[idx].BottomClassificationEnd))
                    {
                        MessageBox.Show(g_searchDataList[idx].PanelNo + " 판넬은 Top/Bottm Layer 분류 작업이 완료되지 않았습니다.");
                        return;
                    }

                    exportList.Add(g_searchDataList[idx]);
                }
            }

            if (exportList.Count < 1)
            {
                MessageBox.Show("체크박스 선택된 데이터가 존재하지 않습니다.");
                return;
            }

            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string savePath = folderBrowserDialog.SelectedPath;

                    foreach (var row in exportList)
                    {
                        gridHiddenKccReport.DataSource = new List<KccReportInfo>();

                        gridHiddenKccReport.DataSource = row.KccReportDataList;

                        string contents = ComFormUtill.convertGridToCsv(gridHiddenKccReport);

                        if (string.IsNullOrEmpty(contents))
                        {
                            MessageBox.Show(row.PanelNo + " 판넬 성적서 로우데이터 파싱중 문제가 발생했습니다.");
                            return;
                        }
                        if (!Directory.Exists(savePath))
                        {
                            Directory.CreateDirectory(savePath);
                        }
                        if (!exportReport(row, savePath, contents))
                        {
                            MessageBox.Show(row.PanelNo + " 판넬 성적서 저장에 실패하였습니다.");
                            return;
                        }
                    }
                    MessageBox.Show("저장되었습니다.");
                }
            }
        }

        private void btnExportTopItsAll_Click(object sender, EventArgs e)
        {
            string savePath = ComGlobal.vmsSettingInfo.pathItsDownload;

            if (string.IsNullOrEmpty(savePath))
            {
                MessageBox.Show("환경설정에서 ITS File Download 경로를 지정해주세요");
                return;
            }

            List<ClassificationResultInfo> exportList = new List<ClassificationResultInfo>();

            for (int i = 0; i < gridtPanelResultList.Rows.Count; i++)
            {
                if (bool.Parse(gridtPanelResultList.Rows[i].Cells["chk"].Value.ToString()))
                {
                    int idx = int.Parse(gridtPanelResultList.Rows[i].Cells["idx"].Value.ToString());

                    if ("NO".Equals(g_searchDataList[idx].TopClassificationEnd))
                    {
                        MessageBox.Show(g_searchDataList[idx].PanelNo + " 판넬은 Top Layer 분류 작업이 완료되지 않았습니다.");
                        return;
                    }

                    exportList.Add(g_searchDataList[idx]);
                }
            }

            if (exportList.Count < 1)
            {
                MessageBox.Show("체크박스 선택된 데이터가 존재하지 않습니다.");
                return;
            }

            foreach (var row in exportList)
            {
                //gridHiddenTopItsData.DataSource = new List<string>().Select(s => new { itsGatheringData = s }).ToList();
                //gridHiddenTopItsData.DataSource = row.topItsDataList.Select(s => new { itsGatheringData = s }).ToList();

                ///////////////////////////
                try
                {
                    //string directoryPath = ComGlobal.vmsSettingInfo.pathImage + "/" + DateTime.Now.Year.ToString() + "/" + DateTime.Now.Month.ToString("00") + "/" + DateTime.Now.Day.ToString("00") + "/" + row.Tool + "/"
                    //   + row.LotNo + "/" + row.PanelNo + "/" + row.TopLayer + "/CSV/";
                    string FolderYear = row.HDate.Substring(0, 4);
                    string FolderMonth = row.HDate.Substring(4, 2);
                    string FolderDay = row.HDate.Substring(6, 2);

                    string directoryPath = ComGlobal.vmsSettingInfo.pathImage + "/" + FolderYear + "/" + FolderMonth + "/" + FolderDay + "/" + row.Tool + "/"
                       + row.LotNo + "/" + row.PanelNo + "/" + row.TopLayer + "/CSV/";


                    string[] lines = File.ReadAllLines(directoryPath + "TITS.11");
                    if (!Directory.Exists(savePath + "/" + row.LotNo))
                    {
                        Directory.CreateDirectory(savePath + "/" + row.LotNo);
                    }

                    string fileName = savePath + "/" + row.LotNo + "/" + getTopITSFileName(row);

                    foreach (string line in lines)
                    {
                        File.AppendAllText(fileName + ".dat", line + "\n");
                    }
                }
                catch (IOException ex)
                {
                    //MessageBox.Show("저장된 파일이 없습니다. " + ex.Message);
                    //return;
                }

            }

            MessageBox.Show("저장되었습니다.");
        }

        private void btnExportBtmItsAll_Click(object sender, EventArgs e)
        {
            string savePath = ComGlobal.vmsSettingInfo.pathItsDownload;

            if (string.IsNullOrEmpty(savePath))
            {
                MessageBox.Show("환경설정에서 ITS File Download 경로를 지정해주세요");
                return;
            }
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }
            List<ClassificationResultInfo> exportList = new List<ClassificationResultInfo>();

            for (int i = 0; i < gridtPanelResultList.Rows.Count; i++)
            {
                if (bool.Parse(gridtPanelResultList.Rows[i].Cells["chk"].Value.ToString()))
                {
                    int idx = int.Parse(gridtPanelResultList.Rows[i].Cells["idx"].Value.ToString());

                    if ("NO".Equals(g_searchDataList[idx].BottomClassificationEnd))
                    {
                        MessageBox.Show(g_searchDataList[idx].PanelNo + " 판넬은 Bottm Layer 분류 작업이 완료되지 않았습니다.");
                        return;
                    }

                    exportList.Add(g_searchDataList[idx]);
                }
            }

            if (exportList.Count < 1)
            {
                MessageBox.Show("체크박스 선택된 데이터가 존재하지 않습니다.");
                return;
            }

            foreach (var row in exportList)
            {
                try
                {

                    string FolderYear = row.HDate.Substring(0, 4);
                    string FolderMonth = row.HDate.Substring(4, 2);
                    string FolderDay = row.HDate.Substring(6, 2);

                    string directoryPath = ComGlobal.vmsSettingInfo.pathImage + "/" + FolderYear + "/" + FolderMonth + "/" + FolderDay
                        + "/" + row.Tool + "/" + row.LotNo + "/" + row.PanelNo + "/" + row.BottomLayer + "/CSV/";

                    string[] lines = File.ReadAllLines(directoryPath + "BITS.11");

                    if (!Directory.Exists(savePath + "/" + row.LotNo))
                    {
                        Directory.CreateDirectory(savePath + "/" + row.LotNo);
                    }

                    string fileName = savePath + "/" + row.LotNo + "/" + getBottomITSFileName(row);

                    foreach (string line in lines)
                    {
                        File.AppendAllText(fileName + ".dat", line + "\n");
                    }
                }

                catch (IOException ex)
                {
                    //MessageBox.Show("저장된 파일이 없습니다. " + ex.Message);
                    //return;
                }
                //gridHiddenBottomItsData.DataSource = new List<string>().Select(s => new { itsGatheringData = s }).ToList();
                //gridHiddenBottomItsData.DataSource = row.BottomItsDataList.Select(s => new { itsGatheringData = s }).ToList();

                //string contents = ComFormUtill.convertGridToCsv(gridHiddenBottomItsData);

                //if (string.IsNullOrEmpty(contents))
                //{
                //    MessageBox.Show("Bottom ITS 로우데이터 파싱중 문제가 발생했습니다.");
                //    return;
                //}

                //string fileName = getBottomITSFileName(row);

                //if (!ComFormUtill.saveFile(savePath, fileName, ".dat", contents))
                //{
                //    MessageBox.Show(row.PanelNo + " 판넬 BOTTOM ITS 저장 실패하였습니다.");
                //}
            }

            MessageBox.Show("저장되었습니다.");

        }

        private void btnExportClassificationStatusAll_Click(object sender, EventArgs e)
        {
            List<ClassificationResultInfo> exportList = new List<ClassificationResultInfo>();
            for (int i = 0; i < gridtPanelResultList.Rows.Count; i++)
            {
                if (bool.Parse(gridtPanelResultList.Rows[i].Cells["chk"].Value.ToString()))
                {
                    int idx = int.Parse(gridtPanelResultList.Rows[i].Cells["idx"].Value.ToString());

                    if ("NO".Equals(g_searchDataList[idx].TopClassificationEnd) || "NO".Equals(g_searchDataList[idx].BottomClassificationEnd))
                    {
                        MessageBox.Show(g_searchDataList[idx].PanelNo + " 판넬은 Top/Bottm Layer 분류 작업이 완료되지 않았습니다.");
                        return;
                    }

                    exportList.Add(g_searchDataList[idx]);
                }
            }

            if (exportList.Count < 1)
            {
                MessageBox.Show("체크박스 선택된 데이터가 존재하지 않습니다.");
                return;
            }

            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                bool saveError = false;
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string savePath = folderBrowserDialog.SelectedPath;


                    foreach (var row in exportList)
                    {
                        string directoryPath = ComGlobal.vmsSettingInfo.pathImage + "/" + DateTime.Now.Year.ToString() + "/" + DateTime.Now.Month.ToString("00") + "/" + DateTime.Now.Day.ToString("00")
                            + "/" + row.Tool + "/" + row.LotNo + "/" + row.PanelNo + "/" + row.TopLayer + "/CSV/";


                        string fileName = savePath + "/" + row.LotNo + "/" + lbTool.Text + "_" + lbLotId.Text + "_" + row.PanelNo + "_HoleClassificationStatus";
                        File.WriteAllText(fileName + ".csv", ""); //파일 초기화
                        try
                        {

                            string[] lines = File.ReadAllLines(directoryPath + "TClassification.11", Encoding.UTF8);

                            if (!Directory.Exists(savePath + "/" + row.LotNo))
                            {
                                Directory.CreateDirectory(savePath + "/" + row.LotNo);
                            }

                            File.AppendAllText(fileName + ".csv", "TOP" + "\n", Encoding.UTF8);
                            foreach (string line in lines)
                            {
                                File.AppendAllText(fileName + ".csv", line + "\n", Encoding.UTF8);
                            }
                            File.AppendAllText(fileName + ".csv", "\n\n", Encoding.UTF8);
                        }
                        catch (IOException ex)
                        {
                            MessageBox.Show("TopClassification 없습니다.");
                            saveError = true;
                        }

                        try
                        {
                            directoryPath = ComGlobal.vmsSettingInfo.pathImage + "/" + DateTime.Now.Year.ToString() + "/" + DateTime.Now.Month.ToString("00") + "/" + DateTime.Now.Day.ToString("00") + "/"
                                + row.Tool + "/" + row.LotNo + "/" + row.PanelNo + "/" + row.BottomLayer + "/CSV/";

                            string[] lines = File.ReadAllLines(directoryPath + "BClassification.11", Encoding.UTF8);

                            if (!Directory.Exists(savePath))
                            {
                                Directory.CreateDirectory(savePath);
                            }

                            File.AppendAllText(fileName + ".csv", "Bottom" + "\n", Encoding.UTF8);
                            foreach (string line in lines)
                            {

                                File.AppendAllText(fileName + ".csv", line + "\n", Encoding.UTF8);
                            }
                        }
                        catch (IOException ex)
                        {
                            MessageBox.Show("BottomClassification 없습니다.");
                            if (saveError)
                            {
                                MessageBox.Show("저장 실패");
                                return;
                            }
                        }
                        //gridHiddenClassificationStatusPanel.DataSource = new List<ClassificationStatus>();
                        //gridHiddenClassificationStatusPanel.DataSource = row.ClassificationStatusesList;

                        //string contents = ComFormUtill.convertGridToCsv(gridHiddenClassificationStatusPanel);

                        //if (string.IsNullOrEmpty(contents))
                        //{
                        //    MessageBox.Show(row.PanelNo + "판넬 분류현황 로우데이터 파싱중 문제가 발생했습니다.");
                        //    return;
                        //}

                        //if (!exportClassificationStatus(row, savePath, contents))
                        //{
                        //    MessageBox.Show(row.PanelNo + "판넬 분류현황 저장중 문제가 발생했습니다.");
                        //    return;
                        //}
                    }
                    MessageBox.Show("저장되었습니다.");
                }
            }
        }

        private void btnReSearch_Click(object sender, EventArgs e)
        {
            ComWaitUtill comWaitUtill = new ComWaitUtill();
            comWaitUtill.Show(this);

            gridKccReport.DataSource = new List<KccReportInfo>();
            gridTopItsData.DataSource = new List<string>().Select(s => new { itsGatheringData = s }).ToList();
            gridBottomItsData.DataSource = new List<string>().Select(s => new { itsGatheringData = s }).ToList();
            gridClassificationStatusPanel.DataSource = new List<ClassificationStatus>();

            tbSelectRowIdx.Text = "";

            ClassificationResultInfo param = new ClassificationResultInfo();

            param.LotNo = lbLotId.Text;
            param.Tool = lbTool.Text;
            param.JobId = lbJobId.Text;
            param.RecipeId = lbRecipeId.Text;
            param.TopLayer = lbTopLayer.Text;
            param.BottomLayer = lbBottomLayer.Text;
            param.UnitOKCount = string.IsNullOrEmpty(lbUnitOKCount.Text) ? 9999 : int.Parse(lbUnitOKCount.Text);
            param.StripOKCount = string.IsNullOrEmpty(lbStripOKCount.Text) ? 9999 : int.Parse(lbStripOKCount.Text);
            param.PanelOKCount = string.IsNullOrEmpty(lbPanelOKCount.Text) ? 9999 : int.Parse(lbPanelOKCount.Text);

            searchPanelResultListKcc(param);
            comWaitUtill.Close();
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbSelectRowIdx.Text))
            {
                MessageBox.Show("다운로드 진행할 자료를 선택해주세요.");
                return;
            }

            int idx = int.Parse(tbSelectRowIdx.Text);

            if (idx != gridtPanelResultList.CurrentRow.Index)
            {
                MessageBox.Show("선택한 자료와 다운로드 진행할 자료가 일치하지 않습니다.\n업체에 문의해주세요");
                return;
            }

            if ("NO".Equals(g_searchDataList[idx].TopClassificationEnd) || "NO".Equals(g_searchDataList[idx].BottomClassificationEnd))
            {
                MessageBox.Show("Top/Bottm Layer 분류 작업이 완료되지 않은 PANEL 입니다.");
                return;
            }

            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string savePath = folderBrowserDialog.SelectedPath;

                    gridHiddenKccReport.DataSource = new List<KccReportInfo>();

                    gridHiddenKccReport.DataSource = g_searchDataList[idx].KccReportDataList;

                    string contents = ComFormUtill.convertGridToCsv(gridHiddenKccReport);

                    if (string.IsNullOrEmpty(contents))
                    {
                        MessageBox.Show("성적서 로우데이터 파싱중 문제가 발생했습니다.");
                        return;
                    }

                    if (exportReport(g_searchDataList[idx], savePath, contents))
                    {
                        MessageBox.Show("저장되었습니다.");
                    }
                    else
                    {
                        MessageBox.Show("저장 실패하였습니다.");
                    }
                }
            }
        }

        private void btnExportTopIts_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbSelectRowIdx.Text))
            {
                MessageBox.Show("다운로드 진행할 자료를 선택해주세요.");
                return;
            }

            int idx = int.Parse(tbSelectRowIdx.Text);

            if (idx != gridtPanelResultList.CurrentRow.Index)
            {
                MessageBox.Show("선택한 자료와 다운로드 진행할 자료가 일치하지 않습니다.\n업체에 문의해주세요");
                return;
            }

            if ("NO".Equals(g_searchDataList[idx].TopClassificationEnd))
            {
                MessageBox.Show("Top Layer 분류 작업이 완료되지 않은 PANEL 입니다.");
                return;
            }

            string savePath = ComGlobal.vmsSettingInfo.pathItsDownload;

            if (string.IsNullOrEmpty(savePath))
            {
                MessageBox.Show("환경설정에서 ITS File Download 경로를 지정해주세요");
                return;
            }

            gridHiddenTopItsData.DataSource = new List<string>().Select(s => new { itsGatheringData = s }).ToList();
            gridHiddenTopItsData.DataSource = g_searchDataList[idx].topItsDataList.Select(s => new { itsGatheringData = s }).ToList();

            string contents = ComFormUtill.convertGridToCsv(gridHiddenTopItsData);

            if (string.IsNullOrEmpty(contents))
            {
                MessageBox.Show("Top ITS 로우데이터 파싱중 문제가 발생했습니다.");
                return;
            }

            string fileName = getTopITSFileName(g_searchDataList[idx]);

            if (ComFormUtill.saveFile(savePath, fileName, ".dat", contents))
            {
                MessageBox.Show("저장되었습니다.");
            }
            else
            {
                MessageBox.Show("저장에 실패하였습니다.");
            }
        }

        private void btnExportBottomIts_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbSelectRowIdx.Text))
            {
                MessageBox.Show("다운로드 진행할 자료를 선택해주세요.");
                return;
            }

            int idx = int.Parse(tbSelectRowIdx.Text);

            if (idx != gridtPanelResultList.CurrentRow.Index)
            {
                MessageBox.Show("선택한 자료와 다운로드 진행할 자료가 일치하지 않습니다.\n업체에 문의해주세요");
                return;
            }

            if ("NO".Equals(g_searchDataList[idx].BottomClassificationEnd))
            {
                MessageBox.Show("Bottm Layer 분류 작업이 완료되지 않은 PANEL 입니다.");
                return;
            }

            string savePath = ComGlobal.vmsSettingInfo.pathItsDownload;

            if (string.IsNullOrEmpty(savePath))
            {
                MessageBox.Show("환경설정에서 ITS File Download 경로를 지정해주세요");
                return;
            }

            gridHiddenBottomItsData.DataSource = new List<string>().Select(s => new { itsGatheringData = s }).ToList();
            gridHiddenBottomItsData.DataSource = g_searchDataList[idx].BottomItsDataList.Select(s => new { itsGatheringData = s }).ToList();

            string contents = ComFormUtill.convertGridToCsv(gridHiddenBottomItsData);

            if (string.IsNullOrEmpty(contents))
            {
                MessageBox.Show("Bottom ITS 로우데이터 파싱중 문제가 발생했습니다.");
                return;
            }

            string fileName = getBottomITSFileName(g_searchDataList[idx]);


            if (ComFormUtill.saveFile(savePath, fileName, ".dat", contents))
            {
                MessageBox.Show("저장되었습니다.");
            }
            else
            {
                MessageBox.Show("저장에 실패하였습니다.");
            }
        }

        private void btnExportClassificationStatus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbSelectRowIdx.Text))
            {
                MessageBox.Show("다운로드 진행할 자료를 선택해주세요.");
                return;
            }

            int idx = int.Parse(tbSelectRowIdx.Text);

            if (idx != gridtPanelResultList.CurrentRow.Index)
            {
                MessageBox.Show("선택한 자료와 다운로드 진행할 자료가 일치하지 않습니다.\n업체에 문의해주세요");
                return;
            }


            if ("NO".Equals(g_searchDataList[idx].TopClassificationEnd) || "NO".Equals(g_searchDataList[idx].BottomClassificationEnd))
            {
                MessageBox.Show("Top/Bottm Layer 분류 작업이 완료되지 않은 PANEL 입니다.");
                return;
            }

            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string savePath = "";
                    savePath = folderBrowserDialog.SelectedPath;

                    gridHiddenClassificationStatusPanel.DataSource = new List<ClassificationStatus>();
                    gridHiddenClassificationStatusPanel.DataSource = g_searchDataList[idx].ClassificationStatusesList;

                    string contents = ComFormUtill.convertGridToCsv(gridHiddenClassificationStatusPanel);

                    if (string.IsNullOrEmpty(contents))
                    {
                        MessageBox.Show("분류현황 로우데이터 파싱중 문제가 발생했습니다.");
                        return;
                    }

                    if (exportClassificationStatus(g_searchDataList[idx], savePath, contents))
                    {
                        MessageBox.Show("저장되었습니다.");
                    }
                    else
                    {
                        MessageBox.Show("저장 실패하였습니다.");
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool searchPanelResultListKcc(ClassificationResultInfo param)
        {

            g_searchDataList = new List<ClassificationResultInfo>();

            //   Dictionary<string,object> result = formClassificationResultController.selectPanelResultListKcc(param);
            //    g_searchDataList = result["panelResultListKcc"] as List<ClassificationResultInfo>;
            //    ClassificationResultInfo lotTotalYeildInfo = result["lotTotalYeildInfo"] as ClassificationResultInfo;

            ClassificationResultInfo lotTotalYeildInfo = new ClassificationResultInfo();

            //시작날짜
            //DateTime LotDate = DateTime.ParseExact(param.HDate, "yyyyMMdd", null);

            //// 판넬 총 몇개인지 확인 - 원본
            //String filePath = ComGlobal.vmsSettingInfo.pathImage + "/" + DateTime.Now.Year.ToString() + "/" + DateTime.Now.Month.ToString("00") + "/" + DateTime.Now.Day.ToString("00") + "/"
            //            + lbTool.Text + "/" + param.LotNo;

            if (gridtPanelResultList.Rows.Count > 0)
            {
                gridtPanelResultList.Rows.Clear();
            }

            int filecount = 0;
            //lot 시작 날짜로부터 2일까지 추가 검사
            for (int k = 0; k < g_ResultDateList.Count; k++)
            {
                string newDateString = g_ResultDateList[k];//2024.06.30 SHIN.JW 추출된 날짜 별로 ITS 임시 파일 검색
                string FolderYear = newDateString.Substring(0, 4);
                string FolderMonth = newDateString.Substring(4, 2);
                string FolderDay = newDateString.Substring(6, 2);

                //데이터 파일 저장 경로
                String filePath = ComGlobal.vmsSettingInfo.pathImage + "/" + FolderYear + "/" + FolderMonth + "/" + FolderDay + "/"
                            + lbTool.Text + "/" + param.LotNo;

                string[] directories = null;
                try
                {
                    directories = Directory.GetDirectories(filePath);
                }
                catch (Exception ex)
                {
                    //MessageBox.Show("분류 파일이 없습니다");
                    //return false;
                    continue;
                }
                int directoryCount = Directory.GetDirectories(filePath).Length;
                string TopInspectionEnd = "NO";
                string TopClassificationEnd = "NO";
                string BottomInspectionEnd = "NO";
                string BottomClassificationEnd = "NO";

                for (int i = 0; i < directoryCount; i++)
                {
                    TopInspectionEnd = "NO";
                    TopClassificationEnd = "NO";
                    BottomInspectionEnd = "NO";
                    BottomClassificationEnd = "NO";
                    List<string> TITSList = new List<string>();
                    List<string> BITSList = new List<string>();
                    List<ClassificationStatus> ClassificationList = new List<ClassificationStatus>();
                    List<KccReportInfo> kccReportInfoList = new List<KccReportInfo>();
                    g_searchDataList.Add(new ClassificationResultInfo());
                    bool existfile = false;

                    filePath = directories[i] + "/" + param.TopLayer + "/CSV/TITS.11";

                    if (File.Exists(filePath))
                    {
                        TopInspectionEnd = "End";
                        TopClassificationEnd = "End";
                        existfile = true;
                    }

                    filePath = directories[i] + "/" + param.BottomLayer + "/CSV/BITS.11";

                    if (File.Exists(filePath))
                    {
                        BottomInspectionEnd = "End";
                        BottomClassificationEnd = "End";
                        existfile = true;
                    }

                    if (!existfile) continue;
                    //임시 크기 지정
                    string[] lines = new string[500];
                    string[] Classificationlines = new string[500];

                    try
                    {
                        try
                        {
                            lines = File.ReadAllLines(directories[i] + "/" + param.TopLayer + "/CSV/TResult.11");
                        }
                        catch
                        {
                            lines = File.ReadAllLines(directories[i] + "/" + param.BottomLayer + "/CSV/BResult.11");
                        }
                    }
                    catch
                    {
                        //MessageBox.Show("분류결과 파일이 없습니다");
                        //return false;
                    }


                    try
                    {
                        try
                        {
                            Classificationlines = File.ReadAllLines(directories[i] + "/" + param.TopLayer + "/CSV/TClassification.11");
                        }
                        catch
                        {
                            Classificationlines = File.ReadAllLines(directories[i] + "/" + param.BottomLayer + "/CSV/BClassification.11");
                        }

                    }
                    catch
                    {
                        //MessageBox.Show("분류결과 파일이 없습니다");
                        //return false;
                    }
                    try
                    {
                        string[] TITS = File.ReadAllLines(directories[i] + "/" + param.TopLayer + "/CSV/TITS.11");

                        foreach (var d in TITS)
                        {
                            TITSList.Add(d);
                        }
                    }
                    catch
                    {
                    }

                    try
                    {
                        string[] BITS = File.ReadAllLines(directories[i] + "/" + param.BottomLayer + "/CSV/BITS.11");

                        foreach (var d in BITS)
                        {
                            BITSList.Add(d);
                        }
                    }
                    catch
                    {
                    }



                    string[] word = new string[500];
                    for (int j = 0; j < Classificationlines.Length; j++)
                    {
                        ClassificationList.Add(new ClassificationStatus());
                        kccReportInfoList.Add(new KccReportInfo());
                        word = Classificationlines[j].Split(',');
                        ClassificationList[j].no = j;
                        ClassificationList[j].ClassName = word[0];
                        ClassificationList[j].ClassID = word[1];
                        ClassificationList[j].TotalCnt = int.Parse(word[2]);
                        kccReportInfoList[j].ClassID = word[1];
                        kccReportInfoList[j].ClassName = word[0];
                        kccReportInfoList[j].no = j;
                        kccReportInfoList[j].topPcb = int.Parse(word[2]);
                        kccReportInfoList[j].Total = int.Parse(word[2]);//////////////++++다른것도 
                    }

                    tbSelectRowIdx.Text = "";
                    gridtPanelResultList.Rows.Add();

                    g_searchDataList[filecount].PanelNo = lines[0];
                    g_searchDataList[filecount].TopInspectionEnd = TopInspectionEnd;
                    g_searchDataList[filecount].BottomInspectionEnd = BottomInspectionEnd;
                    g_searchDataList[filecount].TopClassificationEnd = TopClassificationEnd;
                    g_searchDataList[filecount].BottomClassificationEnd = BottomClassificationEnd;
                    g_searchDataList[filecount].TotalLotUnitCnt = int.Parse(lines[1]);
                    g_searchDataList[filecount].ScrUnitCnt = int.Parse(lines[2]);
                    g_searchDataList[filecount].YeildUnit = lines[3];
                    g_searchDataList[filecount].TotalLotStripCnt = int.Parse(lines[4]);
                    g_searchDataList[filecount].ScrStripCnt = int.Parse(lines[5]);
                    g_searchDataList[filecount].YeildStrip = lines[6];
                    g_searchDataList[filecount].ScrPanelCnt = int.Parse(lines[7]);
                    g_searchDataList[filecount].LotNo = lines[8];
                    g_searchDataList[filecount].Tool = lines[9];
                    g_searchDataList[filecount].JobId = lines[10];
                    g_searchDataList[filecount].RecipeId = lines[11];
                    g_searchDataList[filecount].TopLayer = lines[12];
                    g_searchDataList[filecount].BottomLayer = lines[13];
                    g_searchDataList[filecount].topItsDataList = TITSList;
                    g_searchDataList[filecount].BottomItsDataList = BITSList;
                    g_searchDataList[filecount].ClassificationStatusesList = ClassificationList;
                    g_searchDataList[filecount].KccReportDataList = kccReportInfoList;
                    lotTotalYeildInfo.TotalLotUnitCnt += int.Parse(lines[1]);
                    lotTotalYeildInfo.ScrUnitCnt += int.Parse(lines[2]);
                    lotTotalYeildInfo.ScrStripCnt += int.Parse(lines[5]);

                    gridtPanelResultList.Rows[filecount].Cells["PanelNo"].Value = g_searchDataList[filecount].PanelNo;
                    gridtPanelResultList.Rows[filecount].Cells["TopInspectionEnd"].Value = g_searchDataList[filecount].TopInspectionEnd;
                    gridtPanelResultList.Rows[filecount].Cells["BottomInspectionEnd"].Value = g_searchDataList[filecount].BottomInspectionEnd;
                    gridtPanelResultList.Rows[filecount].Cells["TopClassificationEnd"].Value = g_searchDataList[filecount].TopClassificationEnd;
                    gridtPanelResultList.Rows[filecount].Cells["BottomClassificationEnd"].Value = g_searchDataList[filecount].BottomClassificationEnd;
                    gridtPanelResultList.Rows[filecount].Cells["TotalLotUnitCnt"].Value = g_searchDataList[filecount].TotalLotUnitCnt;
                    gridtPanelResultList.Rows[filecount].Cells["ScrUnitCnt"].Value = g_searchDataList[filecount].ScrUnitCnt;
                    gridtPanelResultList.Rows[filecount].Cells["YeildUnit"].Value = g_searchDataList[filecount].YeildUnit;
                    gridtPanelResultList.Rows[filecount].Cells["TotalLotStripCnt"].Value = g_searchDataList[filecount].TotalLotStripCnt;
                    gridtPanelResultList.Rows[filecount].Cells["ScrStripCnt"].Value = g_searchDataList[filecount].ScrStripCnt;
                    gridtPanelResultList.Rows[filecount].Cells["YeildStrip"].Value = g_searchDataList[filecount].YeildStrip;
                    gridtPanelResultList.Rows[filecount].Cells["ScrPanelCnt"].Value = g_searchDataList[filecount].ScrPanelCnt;
                    gridtPanelResultList.Rows[filecount].Cells["LotNo"].Value = g_searchDataList[filecount].LotNo;
                    gridtPanelResultList.Rows[filecount].Cells["Tool"].Value = g_searchDataList[filecount].Tool;
                    gridtPanelResultList.Rows[filecount].Cells["JobId"].Value = g_searchDataList[filecount].JobId;
                    gridtPanelResultList.Rows[filecount].Cells["RecipeId"].Value = g_searchDataList[filecount].RecipeId;
                    gridtPanelResultList.Rows[filecount].Cells["TopLayer"].Value = g_searchDataList[filecount].TopLayer;
                    gridtPanelResultList.Rows[filecount].Cells["BottomLayer"].Value = g_searchDataList[filecount].BottomLayer;
                    gridtPanelResultList.Rows[filecount].Cells["idx"].Value = filecount;
                    gridtPanelResultList.Rows[filecount].Cells["chk"].Value = false;
                    lotTotalYeildInfo.TotalLotStripCnt += g_searchDataList[filecount].TotalLotStripCnt;
                    g_searchDataList[filecount].HDate = newDateString;
                    filecount++;
           
                }
            }
            lotTotalYeildInfo.YeildUnit = ((int)(100 - (float)lotTotalYeildInfo.ScrUnitCnt / (float)lotTotalYeildInfo.TotalLotUnitCnt * 100)).ToString() + "%";
            lotTotalYeildInfo.YeildStrip = ((int)(100 - (float)lotTotalYeildInfo.ScrStripCnt / (float)lotTotalYeildInfo.TotalLotStripCnt * 100)).ToString() + "%";

            ComFormUtill.setClassParameterView(tblbLotTotalYeild, lotTotalYeildInfo);

            gridtPanelResultList.CurrentCell = null;

            return true;
        }

        private bool exportReport(ClassificationResultInfo param, string savePath, string contents)
        {
            string fileName = lbTool.Text + "_" + lbLotId.Text + "_" + param.PanelNo + "_Report";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Job," + lbTool.Text);
            sb.AppendLine("Lot," + lbLotId.Text);
            sb.AppendLine("Total PCS," + param.TotalLotUnitCnt.ToString());
            sb.AppendLine("Scrapped PCS," + param.ScrUnitCnt.ToString());
            sb.AppendLine("Scrapped STRIP," + param.ScrStripCnt.ToString());
            sb.AppendLine("Scrapped PNL," + param.ScrPanelCnt.ToString());
            sb.AppendLine("No,Defect,E Code," + lbTopLayer.Text + ",,," + lbBottomLayer.Text + ",,,Total");
            sb.AppendLine(",,,PCS,STRIP,PNL,PCS,STRIP,PNL,");
            sb.AppendLine(contents);

            if (!ComFormUtill.saveFile(savePath, fileName, ".csv", sb.ToString()))
            {
                return false;
            }

            return true;
        }

        private string getTopITSFileName(ClassificationResultInfo param)
        {
            return lbLotId.Text + "_" + lbTopLayer.Text + "-T-80_" + param.PanelNo + "_T_" + ComGlobal.loggedInUser.UserID + "_PAVIS3_VMS_" + DateTime.Now.ToString("yyyyMMdd") + DateTime.Now.ToString("hhmmss");
        }

        private string getBottomITSFileName(ClassificationResultInfo param)
        {
            return lbLotId.Text + "_" + lbBottomLayer.Text + "-B-80_" + param.PanelNo + "_B_" + ComGlobal.loggedInUser.UserID + "_PAVIS3_VMS_" + DateTime.Now.ToString("yyyyMMdd") + DateTime.Now.ToString("hhmmss");
        }

        private bool exportClassificationStatus(ClassificationResultInfo param, string savePath, string contents)
        {
            string fileName = lbTool.Text + "_" + lbLotId.Text + "_" + param.PanelNo + "_HoleClassificationStatus";

            if (!ComFormUtill.saveFile(savePath, fileName, ".csv", contents))
            {
                return false;
            }

            return true;
        }

        private void gridHiddenKccReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
