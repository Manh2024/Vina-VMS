using AKC.VMS.common;
using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.FormMainTabWindows.kcc
{
    public partial class FormClassificationResult : Form
    {
        private FormClassificationResultController formClassificationResultController = new FormClassificationResultController();

        private List<ClassificationResultInfo> g_searchDataList;

        private bool gridChkAddFlag = false;

        public FormClassificationResult()
        {
            InitializeComponent();

            gridtPanelResultList.AutoGenerateColumns = false;
            gridtPanelResultList.Columns[0].Frozen = true;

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

                    ComFormUtill.setClassParameterView(tblpWorkInfo, param);

                    searchPanelResultList(param);

                    comWaitUtill.Close();
                    btnReSearch.Enabled = true;
                }
            }
        }

        private void gridtPanelResultList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.RowIndex < 0)
            {
                return;
            }

            if(e.Button == MouseButtons.Right)
            {
                return;
            }

            if (e.ColumnIndex == 0)
            {
                gridtPanelResultList.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = !bool.Parse(gridtPanelResultList.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString());
            }


            gridClassificationStatusPanel.DataSource = new List<ClassificationStatus>();

            int idx = int.Parse(gridtPanelResultList.Rows[e.RowIndex].Cells["idx"].Value.ToString());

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
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string savePath = "";
                    savePath = folderBrowserDialog.SelectedPath;

                    foreach (var row in exportList)
                    {
                        gridHiddenClassificationStatusPanel.DataSource = new List<ClassificationStatus>();
                        gridHiddenClassificationStatusPanel.DataSource = row.ClassificationStatusesList;

                        string contents = ComFormUtill.convertGridToCsv(gridHiddenClassificationStatusPanel);

                        if (string.IsNullOrEmpty(contents))
                        {
                            MessageBox.Show(row.PanelNo + "판넬 분류현황 로우데이터 파싱중 문제가 발생했습니다.");
                            return;
                        }

                        if (!exportClassificationStatus(row, savePath, contents))
                        {
                            MessageBox.Show(row.PanelNo + "판넬 분류현황 저장중 문제가 발생했습니다.");
                            return;
                        }
                    }
                    MessageBox.Show("저장되었습니다.");
                }
            }
        }

        private void btnReSearch_Click(object sender, EventArgs e)
        {
            ComWaitUtill comWaitUtill = new ComWaitUtill();
            comWaitUtill.Show(this);

            gridClassificationStatusPanel.DataSource = new List<ClassificationStatus>();

            tbSelectRowIdx.Text = "";

            ClassificationResultInfo param = new ClassificationResultInfo();

            param.LotNo = lbLotId.Text;
            param.Tool = lbTool.Text;
            param.JobId = lbJobId.Text;
            param.RecipeId = lbRecipeId.Text;
            param.TopLayer = lbTopLayer.Text;
            param.BottomLayer = lbBottomLayer.Text;
            param.UnitOKCount = string.IsNullOrEmpty(lbUnitOKCount.Text) ? 9999 : int.Parse(lbUnitOKCount.Text) ;
            param.StripOKCount = string.IsNullOrEmpty(lbStripOKCount.Text) ? 9999 : int.Parse(lbStripOKCount.Text);
            param.PanelOKCount = string.IsNullOrEmpty(lbPanelOKCount.Text) ? 9999 : int.Parse(lbPanelOKCount.Text);

            searchPanelResultList(param);
            comWaitUtill.Close();
        }

        private void btnExportClassificationStatus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbSelectRowIdx.Text))
            {
                MessageBox.Show("다운로드 진행할 자료를 선택해주세요.");
                return;
            }

            int idx = int.Parse(tbSelectRowIdx.Text);

            if(idx != gridtPanelResultList.CurrentRow.Index)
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

                    if (exportClassificationStatus(g_searchDataList[idx] , savePath , contents))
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

        private bool searchPanelResultList(ClassificationResultInfo param)
        {
            ComFormUtill.setClassParameterView(tblbLotTotalYeild, new ClassificationResultInfo());

            Dictionary<string, object> result = formClassificationResultController.selectPanelResultList(param);

            g_searchDataList = result["panelResultListKcc"] as List<ClassificationResultInfo>;
            ClassificationResultInfo lotTotalYeildInfo = result["lotTotalYeildInfo"] as ClassificationResultInfo;

            if (g_searchDataList == null)
            {
                MessageBox.Show("해당 LOT의 판넬 분류 이력 조회에 실패하였습니다.");
                return false;
            }

            if (g_searchDataList.Count == 0)
            {
                MessageBox.Show("해당 LOT의 검사OK 판정 판넬이 존재하지 않습니다.");
                return false;
            }

            if (gridtPanelResultList.Rows.Count > 0)
            {
                gridtPanelResultList.Rows.Clear();
            }

            tbSelectRowIdx.Text = "";

            ComFormUtill.setClassParameterView(tblbLotTotalYeild, lotTotalYeildInfo);

            for (int i = 0; i < g_searchDataList.Count; i++)
            {
                int idx = gridtPanelResultList.Rows.Add();

                gridtPanelResultList.Rows[idx].Cells["PanelNo"].Value = g_searchDataList[i].PanelNo;
                gridtPanelResultList.Rows[idx].Cells["TopInspectionEnd"].Value = g_searchDataList[i].TopInspectionEnd;
                gridtPanelResultList.Rows[idx].Cells["BottomInspectionEnd"].Value = g_searchDataList[i].BottomInspectionEnd;
                gridtPanelResultList.Rows[idx].Cells["TopClassificationEnd"].Value = g_searchDataList[i].TopClassificationEnd;
                gridtPanelResultList.Rows[idx].Cells["BottomClassificationEnd"].Value = g_searchDataList[i].BottomClassificationEnd;
                gridtPanelResultList.Rows[idx].Cells["TotalLotUnitCnt"].Value = g_searchDataList[i].TotalLotUnitCnt;
                gridtPanelResultList.Rows[idx].Cells["ScrUnitCnt"].Value = g_searchDataList[i].ScrUnitCnt;
                gridtPanelResultList.Rows[idx].Cells["YeildUnit"].Value = g_searchDataList[i].YeildUnit;
                gridtPanelResultList.Rows[idx].Cells["TotalLotStripCnt"].Value = g_searchDataList[i].TotalLotStripCnt;
                gridtPanelResultList.Rows[idx].Cells["ScrStripCnt"].Value = g_searchDataList[i].ScrStripCnt;
                gridtPanelResultList.Rows[idx].Cells["YeildStrip"].Value = g_searchDataList[i].YeildStrip;
                gridtPanelResultList.Rows[idx].Cells["ScrPanelCnt"].Value = g_searchDataList[i].ScrPanelCnt;
                gridtPanelResultList.Rows[idx].Cells["LotNo"].Value = g_searchDataList[i].LotNo;
                gridtPanelResultList.Rows[idx].Cells["Tool"].Value = g_searchDataList[i].Tool;
                gridtPanelResultList.Rows[idx].Cells["JobId"].Value = g_searchDataList[i].JobId;
                gridtPanelResultList.Rows[idx].Cells["RecipeId"].Value = g_searchDataList[i].RecipeId;
                gridtPanelResultList.Rows[idx].Cells["TopLayer"].Value = g_searchDataList[i].TopLayer;
                gridtPanelResultList.Rows[idx].Cells["BottomLayer"].Value = g_searchDataList[i].BottomLayer;
                gridtPanelResultList.Rows[idx].Cells["idx"].Value = i;
                gridtPanelResultList.Rows[idx].Cells["chk"].Value = false;
            }

            gridtPanelResultList.CurrentCell = null;

            return true;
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
    }
}
