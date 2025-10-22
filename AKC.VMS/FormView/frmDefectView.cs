using AKC.VMS.Common;
using AKC.VMS.Common.DataBase;
using AKC.VMS.FormDialog;
using AKC.VMS.UICustom;
using AKC.VMS.UserControls;
using AKC.VMS.AI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AKC.VMS.Common.Tool;
using System.Threading;
using System.IO.Compression;

namespace AKC.VMS.FormView
{
    public partial class frmDefectView : FormBase
    {
        #region Consts
        const int idxXMin = 0;
        const int idxXMax = 1;
        const int idxYMin = 2;
        const int idxYMax = 3;
        const float radiusHoleUnit = 2f;
        const float radiusHoleStrip = 1f;

        private readonly DefectCode dcNew = new DefectCode();
        #endregion

        #region Field
        DataRow rowSelected;
        string curStrip = "";
        string curUnit = "";
        ParamsValue curParam;
        string curPathCsv = "";
        int curSelectedIndex = 0;

        int holeIn1Page = 0;
        int holeIn1Row = 0;

        Bitmap imgUnit;
        Bitmap imgStrip;
        Bitmap imgPanel;
        Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel = new Dictionary<string, Dictionary<string, List<DataRow>>>();
        Dictionary<string, Dictionary<string, float[]>> areaPanel = new Dictionary<string, Dictionary<string, float[]>>();
        List<string> listSkipData = new List<string>(); // 1.2.3: 1->unitNo (1.2 -> 1 || 2.0 -> 2); 2.3->unitKey
        List<string> listUnitOtherSide = new List<string>();

        DataTable tbHoleNGOrigin = new DataTable(); //các hole trước khi thay đổi
        DataTable tbHoleNG = new DataTable();      //các hole đã thay đổi
        DataTable tbHoleRemoved = new DataTable(); //các hole đã bị bỏ qua (mirror, skipdata)
        DataTable tbHoleNGDisplay = new DataTable(); //các hole đang hiển thị
        DataTable tbUnitsManualKill = new DataTable();

        Dictionary<string, Bitmap> holeImages = new Dictionary<string, Bitmap>();
        frmHoleImage frmHoleImage = new frmHoleImage();

        bool useGetTbFromDb = true;
        bool usePathImage = true;

        DataTable tbHolesCSV;
        readonly ColumnsTableName.ColumnsNameHoleHistory colTbHoles;

        private CancellationTokenSource cts;

        bool changeFlag = false;

        // Deep Learning:
        // ---- Super Resolution Model
        private SR_Model sr_Model;
        // ---- Classification Model
        private Classification_Model classif_Model;

        CheckBox cb = new CheckBox
        {
            Size = new Size(15, 15),
        };
        #endregion
        public frmDefectView()
        {
            InitializeComponent();

            colTbHoles = CommonData.ColsNameTable.TbHoleNG;
            Init();
        }
        private void Init()
        {
            ratio = zoomStep2;

            panelDefectView.Dock = DockStyle.Fill;
            panelSearch.Dock = DockStyle.Fill;
            btnHoleSizeFix.Visible = CommonData.ProgSetting.Version == VmsVersion.TGV;
            panelSubLayer.Visible = CommonData.ProgSetting.Version == VmsVersion.TGV;

            cb.CheckStateChanged += dgvClfResult_HeaderCheckboxChanged;
            cb.MouseClick += Cb_MouseClick;
            dgvClfResult.Controls.Add(cb);

            btnShowSearchWork_Click(btnShowSearchWork, null);
            btnShowWorkInfo_Click(btnShowWorkInfoTop, null);
            //dtpStart.Value = dtpEnd.Value.AddMonths(-12);

            if (CommonData.CurUser.UserLevel != UserLevel.Developer)
            {
                button1.Visible = false;
                checkBox1.Visible = false;
                checkBox2.Visible = false;
            }
            //trackBarZoomHoleMap.Value = CommonData.ProgSetting.ZoomHoleValue;
            trackBarZoomHoleMap.Visible = false;

            tbUnitsManualKill = CommonMethod.GetTableFromColumnNameClass(CommonData.ColsNameTable.TbManualKill);

            // Init AI Models
            Reload_AI_Models();

            pagingLayout1.pageChangedEvent += PageChanged;
            flPanelDefectView.FlowDirection = FlowDirection.LeftToRight;
            flPanelDefectView.Paint += FlPanelDefectView_Paint;
            flPanelDefectView.Resize += flPanelDefectView_Resize;
            //flPanelDefectView.MouseWheel += FlPanelDefectView_MouseWheel;

            lbPanelNo.Text = "";
            lbStripNo.Text = "";
            lbUnitNo.Text = "";

            LoadHotKeyTable();

            btnManualKill.Enabled = false;
            btnHoleSizeFix.Enabled = false;
            isReadCSVCompleted = false;

            rbTop.Tag = SubLayer.T;
            rbBottom.Tag = SubLayer.B;
            rbWaist.Tag = SubLayer.W;
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (pagingLayout1.isFocusText || !panelDefectView.Visible)
                return base.ProcessCmdKey(ref msg, keyData);
            if (keyData == Keys.Left)
            {
                var selectIndex = curSelectedIndex - 1;
                SelectPic(selectIndex);
                return true;
            }
            else if (keyData == Keys.Right)
            {
                var selectIndex = curSelectedIndex + 1;
                SelectPic(selectIndex);
                return true;
            }
            else if (keyData == Keys.Up)
            {
                var selectIndex = curSelectedIndex - holeIn1Row;
                SelectPic(selectIndex);
                return true;
            }
            else if (keyData == Keys.Down)
            {
                var selectIndex = curSelectedIndex + holeIn1Row;
                SelectPic(selectIndex);
                return true;
            }
            else if (keyData == Keys.PageUp || keyData == (Keys.Alt | Keys.Left))
            {
                var selectIndex = curSelectedIndex - holeIn1Page;
                SelectPic(selectIndex);
                return true;
            }
            else if (keyData == Keys.PageDown || keyData == (Keys.Alt | Keys.Right))
            {
                var selectIndex = curSelectedIndex + holeIn1Page;
                SelectPic(selectIndex);
                return true;
            }
            else if (keyData == Keys.End || keyData == (Keys.Alt | Keys.Right))
            {
                SelectPic(tbHoleNGDisplay.Rows.Count - 1);
                return true;
            }
            else if (keyData == Keys.Home || keyData == (Keys.Alt | Keys.Left))
            {
                SelectPic(0);
                return true;
            }
            else if (keyData == Keys.Tab)
            {
                btnSave_Click(btnSave, null);
                return true;
            }
            else
            {
                string key = keyData.KeyToString();
                if (keyData == (Keys.Control | Keys.ControlKey) || CommonData.DefectCodes.Count(d => d.HotKey == key && d.DefectUse) > 0)
                {
                    if (tbHoleNGDisplay.Rows.Count > 0)
                    {
                        if (cb.CheckState != CheckState.Checked)
                        {
                            cb.CheckState = CheckState.Checked;
                            ChangeDisplayDefectView();
                        }

                        DataRow curRow = tbHoleNG.Rows[curSelectedIndex];
                        string selectedCode = curRow[colTbHoles.DefectCode].NullString();
                        string curUnitKey = GetUnitKeyDrillFile(curRow);

                        if (IsDefectType(curRow, DefectType.ManualKill))
                        {
                            MessageBox.Show("MSG_WARNING_008".Translate());
                        }
                        else if (listUnitOtherSide.Contains(curUnitKey))
                        {
                            MessageBox.Show("MSG_WARNING_009".Translate());
                        }
                        else if (keyData == (Keys.Control | Keys.ControlKey))
                        {
                            for (int i = 0; i < tbHoleNG.Rows.Count; i++)
                            {
                                if (GetUnitKeyDrillFile(tbHoleNG.Rows[i]) == curUnitKey)
                                {
                                    var row = tbHoleNG.Rows[i];
                                    if (!changeFlag && GetDefectType(row) != null)
                                    {
                                        changeFlag = true;
                                    }
                                    row[colTbHoles.DefectCode] = "";
                                    tbHoleNGDisplay.Rows[i][colTbHoles.DefectCode] = "";
                                    bClassifiByAiHoleFlags[i] = false;
                                }
                            }
                            RefreshViewPage();
                            UpdateClfCount();
                        }
                        else
                        {
                            bool defectUnitPass = CommonData.ProgSetting.DefectUnitPass;
                            bool unit1Defect1 = CommonData.ProgSetting.Unit1Defect1;

                            var defectCode = CommonData.DefectCodes.First(d => d.HotKey == key && d.DefectUse);
                            string codePressKey = defectCode.Code;
                            var defectTypePressKey = defectCode.DefectType;

                            bool updateDbSucess = true;
                            //trường hợp not defect hoặc không chọn function nào
                            if (defectTypePressKey == DefectType.NotDefect || !defectUnitPass && !unit1Defect1)
                            {
                                changeFlag = true;
                                if (useGetTbFromDb)
                                {
                                    //updateDbSucess = DbMethod.UpdateHoleDefectCode(curParam, curRow, codePressKey);
                                }
                                if (updateDbSucess)
                                {
                                    curRow[colTbHoles.DefectCode] = codePressKey;
                                    tbHoleNGDisplay.Rows[curSelectedIndex][colTbHoles.DefectCode] = codePressKey;

                                    bClassifiByAiHoleFlags[curSelectedIndex] = false;
                                    SetUcActiveLabelAI(curSelectedIndex);
                                    if (defectTypePressKey == DefectType.NotDefect)
                                    {
                                        PassDefectCancel();
                                        RefreshViewPage();
                                    }
                                    SetUcChangeDefectCode(curSelectedIndex);

                                    if (curSelectedIndex + 1 >= tbHoleNG.Rows.Count)
                                    {
                                        SelectPic(curSelectedIndex + 1);
                                    }
                                    else
                                    {
                                        for (int i = curSelectedIndex + 1; i < tbHoleNG.Rows.Count; i++)
                                        {
                                            if (!listUnitOtherSide.Contains(GetUnitKeyDrillFile(tbHoleNG.Rows[i])) || i == tbHoleNG.Rows.Count - 1)
                                            {
                                                SelectPic(i);
                                                break;
                                            }
                                        }
                                    }
                                    UpdateClfCount();
                                }
                                else
                                {
                                    MessageBox.Show("Update database set code err!");
                                    return true;
                                }
                            }
                            //trường hợp là defect và chọn một trong các function
                            else
                            {
                                bool haveDefect = false;
                                int startIndexInUnit = -1;
                                int countHoleInUnit = 0;
                                //check hole in unit exists defect
                                for (int i = 0; i < tbHoleNG.Rows.Count; i++)
                                {
                                    var r = tbHoleNG.Rows[i];
                                    if (IsSameUnit(r, curRow))
                                    {
                                        if (startIndexInUnit < 0)
                                        {
                                            startIndexInUnit = i;
                                        }
                                        countHoleInUnit++;
                                        if (unit1Defect1 && IsDefectType(r, DefectType.Defect))
                                        {
                                            haveDefect = true;
                                        }
                                    }
                                    else if (startIndexInUnit >= 0)
                                        break; //do đã order by unit từ lúc get bảng tbHoleNG. nếu không order thì bỏ dòng này.
                                }
                                if (unit1Defect1 && haveDefect)
                                {
                                    MessageBox.Show("MSG_WARNING_010".Translate());
                                }
                                else
                                {
                                    changeFlag = true;
                                    if (useGetTbFromDb)
                                    {
                                        //updateDbSucess = DbMethod.UpdateHoleDefectCode(curParam, curRow, codePressKey);
                                    }
                                    if (updateDbSucess)
                                    {
                                        curRow[colTbHoles.DefectCode] = codePressKey;
                                        tbHoleNGDisplay.Rows[curSelectedIndex][colTbHoles.DefectCode] = codePressKey;

                                        bClassifiByAiHoleFlags[curSelectedIndex] = false;
                                        SetUcActiveLabelAI(curSelectedIndex);
                                        SetUcChangeDefectCode(curSelectedIndex);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Update database set code err!");
                                        return true;
                                    }
                                    //set unit defect pass
                                    if (defectUnitPass && countHoleInUnit > 1)
                                    {
                                        var codePassDefect = CommonData.DefectCodes.First
                                            (d => d.DefectType == DefectType.PassDefect && d.DefectUse).Code;

                                        if (useGetTbFromDb)
                                        {
                                            //updateDbSucess = DbMethod.UpdateHolesDefectPass(curParam, curRow, codePassDefect);
                                        }
                                        if (updateDbSucess)
                                        {
                                            for (int i = startIndexInUnit; i < startIndexInUnit + countHoleInUnit; i++)
                                            {
                                                if (i != curSelectedIndex && GetDefectType(tbHoleNG.Rows[i]) == null)
                                                {
                                                    tbHoleNG.Rows[i][colTbHoles.DefectCode] = codePassDefect;
                                                    tbHoleNGDisplay.Rows[i][colTbHoles.DefectCode] = codePassDefect;

                                                    bClassifiByAiHoleFlags[i] = false;
                                                    //SetUcChangeDefectCode(i);
                                                }
                                            }

                                            if (startIndexInUnit + countHoleInUnit >= tbHoleNG.Rows.Count)
                                            {
                                                SelectPic(startIndexInUnit + countHoleInUnit);
                                            }
                                            else
                                            {
                                                for (int i = startIndexInUnit + countHoleInUnit; i < tbHoleNG.Rows.Count; i++)
                                                {
                                                    if (!listUnitOtherSide.Contains(GetUnitKeyDrillFile(tbHoleNG.Rows[i])) || i == tbHoleNG.Rows.Count - 1)
                                                    {
                                                        SelectPic(i);
                                                        break;
                                                    }
                                                }
                                            }
                                            RefreshViewPage();
                                        }
                                        else
                                        {
                                            MessageBox.Show("Update database set defect pass err!");
                                            return true;
                                        }
                                    }
                                    else
                                    {
                                        if (curSelectedIndex + 1 >= tbHoleNG.Rows.Count)
                                        {
                                            SelectPic(curSelectedIndex + 1);
                                        }
                                        else
                                        {
                                            for (int i = curSelectedIndex + 1; i < tbHoleNG.Rows.Count; i++)
                                            {
                                                if (!listUnitOtherSide.Contains(GetUnitKeyDrillFile(tbHoleNG.Rows[i])) || i == tbHoleNG.Rows.Count - 1)
                                                {
                                                    SelectPic(i);
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                    UpdateClfCount();
                                }
                            }
                        }


                    }
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public async void Reload_AI_Models()
        {
            using (var task = Task.Run(() =>
            {
                if (CommonData.ProgSetting.UseAIForSR)
                {
                    if (sr_Model == null || sr_Model.ready == false)
                        sr_Model = new SR_Model();
                }
                if (CommonData.ProgSetting.UseAIForClassification)
                {
                    if (classif_Model == null || classif_Model.ready == false)
                        classif_Model = new Classification_Model();
                }
                UpdateVisibleButton_AutoClassification();
            }))
            {
                await task;
            }
        }
        private void RefreshViewPage()
        {
            PageChanged(pagingLayout1.CurrentPageNo);
        }
        public void UpdateSettingChange()
        {
            RefreshViewPage();
            LoadHotKeyTable();
            UpdateClfCount();
            btnHoleSizeFix.Visible = CommonData.ProgSetting.Version == VmsVersion.TGV;
            panelSubLayer.Visible = CommonData.ProgSetting.Version == VmsVersion.TGV;
        }
        public bool CheckAndSaveChangePanelData()
        {
            bool saveSucess = true;
            //Check change flag to save
            if (changeFlag && MessageBox.Show($"Some changes have not been saved!\r\nDo you want to save?", "Warning!", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                saveSucess = Save(false);
            }
            if (saveSucess)
                changeFlag = false;
            return saveSucess;
        }
        private void LoadHotKeyTable()
        {
            dgvHotKey.Rows.Clear();
            foreach (var defectCode in CommonData.DefectCodes)
            {
                if (defectCode.DefectUse && !string.IsNullOrEmpty(defectCode.HotKey))
                {
                    int rIndex = dgvHotKey.Rows.Add();
                    var row = dgvHotKey.Rows[rIndex];
                    var cells = row.Cells;
                    cells[colNo.Index].Value = defectCode.Code;
                    cells[colName.Index].Value = defectCode.DefectName;
                    cells[colKey.Index].Value = defectCode.HotKey;

                    cells[colNo.Index].Style.BackColor = GetColorFromDefectType(defectCode.DefectType);
                    cells[colNo.Index].Style.SelectionBackColor = GetColorFromDefectType(defectCode.DefectType);
                    cells[colNo.Index].Style.ForeColor = Color.Blue;
                    cells[colNo.Index].Style.SelectionForeColor = Color.Blue;
                    cells[colNo.Index].Style.Font = new Font(dgvHotKey.RowTemplate.DefaultCellStyle.Font.FontFamily, 9.75f);
                }
            }
        }
        private void UpdateClfCount()
        {
            dgvClfResult.Rows.Clear();
            if (tbHoleNG.IsNullOrEmpty()) return;
            var groupedData = from r in tbHoleNG.AsEnumerable()
                              group r by new { DefectCode = r[colTbHoles.DefectCode].NullString() } into g
                              orderby GetDefectType(g.Key.DefectCode)
                              select new
                              {
                                  Code = g.Key.DefectCode,
                                  DefectName = GetDefectName(g.Key.DefectCode),
                                  Count = g.Count(),

                              };
            foreach (var item in groupedData)
            {
                int rIndex = dgvClfResult.Rows.Add();
                var row = dgvClfResult.Rows[rIndex];
                var cells = row.Cells;

                cells[colNoResult.Index].Value = item.Code;
                cells[colNameResult.Index].Value = item.DefectName;
                cells[colCount.Index].Value = item.Count;

                cells[colCount.Index].Style.BackColor = GetColorFromDefectCode(item.Code);
                cells[colCount.Index].Style.SelectionBackColor = GetColorFromDefectCode(item.Code);
                cells[colCount.Index].Style.ForeColor = Color.Blue;
                cells[colCount.Index].Style.SelectionForeColor = Color.Blue;
                cells[colCount.Index].Style.Font = new Font(dgvClfResult.RowTemplate.DefaultCellStyle.Font.FontFamily, 9.75f);

                cells[chk.Index].Value = true;
            }

            //DataTable dtGroup = new DataTable();
            //dtGroup.Columns.Add("No");
            //dtGroup.Columns.Add("Defect Name");
            //dtGroup.Columns.Add("Count");

            //dtGroup = tbHoleNG.AsEnumerable()
            //                  .GroupBy(r => new { DefectCode = r[colTbHoles.DefectCode].NullString() })
            //                  .Select(g =>
            //                  {
            //                      var row = dtGroup.NewRow();
            //                      row[0] = g.Key.DefectCode;
            //                      row[1] = GetDefectName(g.Key.DefectCode);
            //                      row[2] = g.Count();
            //                      return row;
            //                  })
            //                  .CopyToDataTable();
        }

        private void SetTextWorkInfo(ParamsValue param)
        {
            ParamsValue paramsValue;
            paramsValue = param ?? new ParamsValue();
            txtInfoTool.Text = paramsValue.Tool;
            txtInfoJobID.Text = paramsValue.JobID;
            txtInfoRecipeID.Text = paramsValue.RecipeID;
            txtInfoLotID.Text = paramsValue.LotID;
            txtInfoTopLayer.Text = paramsValue.TopLayer;
            txtInfoBottomLayer.Text = paramsValue.BottomLayer;
        }
        private void SetListWorkDetail(ParamsValue param)
        {
            if (param == null)
            {
                dgvWorkInfoListPanel.DataSource = null;
            }
            else
            {
                SplashWaitForm.Show();
                using (var dt = DbMethod.LoadTableWorkInfoDetail(param, CommonData.IsTopLayer))
                {
                    dgvWorkInfoListPanel.DataSource = dt;
                    if (dt != null)
                    {
                        var colsName = CommonData.ColsNameTable.TbWorkInfo;
                        dgvWorkInfoListPanel.Columns[colsName.PanelNo].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        dgvWorkInfoListPanel.Columns[colsName.PanelNo].MinimumWidth = 40;
                        dgvWorkInfoListPanel.Columns[colsName.InspectionCnt].Width = 80;
                        dgvWorkInfoListPanel.Columns[colsName.InspectionResult].Width = 80;
                        dgvWorkInfoListPanel.Columns[colsName.Date].Width = 80;
                        dgvWorkInfoListPanel.Columns[colsName.Time].Width = 70;
                        //dgvWorkInfoListPanel.Columns[colsName.ClassificationCnt].Visible = false;
                    }
                }
                SplashWaitForm.Close();
            }
        }

        private string GetStripKey(DataRow r)
        {
            return CommonMethod.GetStripKey(r);
        }
        private string GetUnitKeyDrillFile(DataRow r)
        {
            return CommonMethod.GetUnitKeyDrillFile(r);
        }
        private string GetUnitKeyDisplay(DataRow r)
        {
            return CommonMethod.GetUnitKey(r);
        }
        private void SelectPic(int index)
        {
            if (tbHoleNGDisplay.IsNullOrEmpty()) return;
            if (index < 0) index = 0;
            else if (index >= tbHoleNGDisplay.Rows.Count) index = tbHoleNGDisplay.Rows.Count - 1;

            var rowIndex = tbHoleNGDisplay.Rows[index];
            rowIndex[colTbHoles.Selected] = true;
            var uc = GetUcDefect(index);
            if (uc != null)
            {
                uc.IsSelected = true;
                //pbCurHole.ImageLocation = uc.ImagePath;
            }


            rowSelected = rowIndex;
            curStrip = GetStripKey(rowIndex);
            curUnit = GetUnitKeyDrillFile(rowIndex);

            var panelNo = curParam.IsRemoveMinusPanelNo ? curParam.PanelNo.Replace("-", "") : curParam.PanelNo;
            lbPanelNo.Text = "Panel No: " + panelNo;
            lbStripNo.Text = "Strip No: " + curStrip;
            lbUnitNo.Text = "Unit No: " + GetUnitKeyDisplay(rowIndex);

            if (index != curSelectedIndex)
            {
                if (curSelectedIndex < tbHoleNGDisplay.Rows.Count)
                    tbHoleNGDisplay.Rows[curSelectedIndex][colTbHoles.Selected] = false;
                var uc1 = GetUcDefect(curSelectedIndex);
                if (uc1 != null)
                {
                    uc1.IsSelected = false;
                }
                curSelectedIndex = index;
            }

            pagingLayout1.SelectItem(index);
            flPanelDefectView.Invalidate();
            pbUnit.Invalidate();
            pbStrip.Invalidate();
            pbPanel.Invalidate();
            pbCurHole.Invalidate();
        }
        private void Uc_Click(object sender, EventArgs e)
        {
            var uc = (sender as ucPicDefect);
            var index = uc.Index;
            SelectPic(index);

            flPanelDefectView.Focus();
        }
        private void Uc_DoubleClick(object sender, EventArgs e)
        {
            var uc = (sender as ucPicDefect);
            var lr_bmp = (Bitmap)uc.Image;

            // Using Super Resolution Model
            Bitmap hole_bmp;

            if (CommonData.ProgSetting.UseAIForSR && sr_Model.ready)
            {
                hole_bmp = sr_Model.prediction(lr_bmp);

                if (hole_bmp == null) hole_bmp = lr_bmp;
            }
            else hole_bmp = lr_bmp;

            if (frmHoleImage == null || frmHoleImage.IsDisposed)
                frmHoleImage = new frmHoleImage();

            frmHoleImage.Image = hole_bmp;
            frmHoleImage.Text = "ID: " + uc.HoleID + " - " + "Defect Name: " + uc.DefectName;
            frmHoleImage.Show();
            flPanelDefectView.Focus();
            if (pagingLayout1.isFocusText)
            {
                pagingLayout1.isFocusText = false;
            }
        }
        private string GetHoldIDFromFileName(string fileName)
        {
            string holdID = "-1";
            var spl = fileName.Split('_');
            if (spl.Length == 4)
            {
                holdID = spl[2];
            }
            return holdID;
        }
        private List<string> GetListUnitOtherSide(ParamsValue param)
        {
            List<string> result = new List<string>();
            if (param == null) return result;
            if (param.TopLayer == param.BottomLayer) return result;

            //get list panel other side
            var tbPanelsOtherSide = DbMethod.LoadTableWorkInfoDetail(curParam, !CommonData.IsTopLayer);
            if (tbPanelsOtherSide.IsNullOrEmpty()) return result;

            var cols = CommonData.ColsNameTable.TbWorkInfo;
            DataTable tbHoleNGOtherSide = null;
            if (tbPanelsOtherSide.AsEnumerable().Count(r => r[cols.PanelNo].NullString() == param.PanelNo) > 0)
            {
                var rowOtherSide = tbPanelsOtherSide.AsEnumerable().First(r => r[cols.PanelNo].NullString() == param.PanelNo);
                ParamsValue paramOtherSide = curParam.Copy();
                paramOtherSide.Date = rowOtherSide[cols.Date].NullString().Replace("-", "");
                paramOtherSide.Time = rowOtherSide[cols.Time].NullString().Replace(":", "");

                if (useGetTbFromDb)
                {
                    tbHoleNGOtherSide = DbMethod.LoadTableHoleNGInfo(paramOtherSide, !CommonData.IsTopLayer);
                }
                else
                {
                    var pathResult = CommonMethod.GetPathClassificationFile(paramOtherSide);
                    if (File.Exists(pathResult))
                    {
                        tbHoleNGOtherSide = FileHelper.ReadResultClassification(paramOtherSide);
                    }
                }

                if (!tbHoleNGOtherSide.IsNullOrEmpty())
                {
                    //result = tbHoleNGOtherSide.AsEnumerable().Count(r => (GetDefectType(r) != DefectType.ManualKill) && (GetDefectType(r) != null)) > 0;

                    foreach (DataRow r in tbHoleNGOtherSide.Rows)
                    {
                        if (GetDefectType(r) == DefectType.Defect)
                        {
                            var unitKey = GetUnitKeyDrillFile(r);
                            if (!result.Contains(unitKey))
                            {
                                result.Add(unitKey);
                            }
                        }
                    }

                    tbHoleNGOtherSide.Clear();
                    tbHoleNGOtherSide.Dispose();
                }
            }
            return result;
        }
        private async Task<List<string>> GetListSkipData(ParamsValue param)
        {
            var result = new List<string>();

            string pathSkip = CommonData.ProgSetting.PathSkipData;
            if (!string.IsNullOrEmpty(param.LotID) && Directory.Exists(pathSkip))
            {
                DirectoryInfo dir = new DirectoryInfo(pathSkip);
                var fileSkipInfo = dir.GetFiles().FirstOrDefault(f => f.Name.Contains(param.LotID));
                if (fileSkipInfo != null)
                {
                    string pathFileSkip = fileSkipInfo.FullName;
                    var lines = File.ReadAllLines(pathFileSkip);

                    await taskReadCSVFile;

                    var skipDataType = CommonData.ProgSetting.SkipDataType;

                    //9661220101 0102,3,4 -> 9661220101: LotID, 01: PanelNo, 02: StripNo, 3: y, 4: x
                    //result: 2.4.3
                    if (skipDataType == SkipDataType.KCC_P2)
                    {
                        int totalStripNum = areaPanel.Count;

                        for (int i = 5; i < lines.Length; i++)
                        {
                            string line = lines[i];
                            var lineSplit = line.Split(',');
                            if (lineSplit.Length >= 3 && lineSplit[0].Split(' ').Length >= 2)
                            {
                                int panelNo = lineSplit[0].Split(' ')[1].Substring(0, 2).ToInt();
                                if (panelNo == param.PanelNo.ToInt())
                                {
                                    int stripNo = lineSplit[0].Split(' ')[1].Substring(2, 2).ToInt();
                                    stripNo = GetSkipDataStripNo(stripNo, totalStripNum);
                                    var x = lineSplit[2].ToInt();
                                    var y = lineSplit[1].ToInt();
                                    string unitKey = CommonMethod.GetStripUnitKey(x, y);
                                    string key = $"{stripNo}.{unitKey}";

                                    if (!result.Contains(key))
                                    {
                                        result.Add(key);
                                    }
                                }
                            }
                        }
                    }
                    //F4A022033-01,03,09,4785 -> F4A022033-01: LotID-PanelNo, 03: y, 09: x, 4785: defectcode
                    //result: 9.3
                    else if (skipDataType == SkipDataType.SS_SEB)
                    {
                        for (int i = 0; i < lines.Length; i++)
                        {
                            string line = lines[i];
                            var lineSplit = line.Split(',');
                            if (lineSplit.Length >= 3 && lineSplit[0].Split('-').Length >= 2)
                            {
                                int panelNo = lineSplit[0].Split('-')[1].ToInt();
                                if (panelNo == param.PanelNo.ToInt())
                                {
                                    var x = lineSplit[2].ToInt();
                                    var y = lineSplit[1].ToInt();
                                    string unitKey = CommonMethod.GetStripUnitKey(x, y);
                                    if (!result.Contains(unitKey))
                                    {
                                        result.Add(unitKey);
                                    }
                                }
                            }
                        }
                    }

                }
            }

            return result;
        }
        private int GetSkipDataStripNo(int stripNo, int totalStripNum)
        {
            int skipStripNo = -1;
            if (CommonData.ProgSetting.SkipDataType == SkipDataType.KCC_P2)
            {
                int[] KCCP2 = null;
                switch (totalStripNum)
                {
                    case 8:
                        KCCP2 = new int[] { 5, 6, 7, 8, 4, 3, 2, 1 };
                        break;
                    case 10:
                        KCCP2 = new int[] { 6, 7, 8, 9, 10, 5, 4, 3, 2, 1 };
                        break;
                }
                if (KCCP2 != null)
                {
                    skipStripNo = KCCP2[stripNo - 1];
                }
            }
            return skipStripNo;
        }
        private string GetUnitKeySkipData(string unitKey)
        {
            string result = "";

            var skipDataType = CommonData.ProgSetting.SkipDataType;
            if (skipDataType == SkipDataType.KCC_P2)
            {
                //bỏ đi phần tử thứ 2 của unitKey (2.1.3.4 -> 2.3.4)
                result = string.Join(".", unitKey.Split('.').Where((x, idx) => idx != 1).ToArray());
            }
            else if (skipDataType == SkipDataType.SS_SEB)
            {
                //bỏ đi strip key (2.1.3.4 -> 3.4)
                var split = unitKey.Split('.');
                result = $"{split[2]}.{split[3]}";
            }

            return result;
        }
        private string GetUnitKeySkipData(DataRow rowTbHoleNG)
        {
            string unitKey = "";

            var skipDataType = CommonData.ProgSetting.SkipDataType;
            if (skipDataType == SkipDataType.KCC_P2)
            {
                unitKey = GetUnitKeyDrillFile(rowTbHoleNG);
            }
            else if (skipDataType == SkipDataType.SS_SEB)
            {
                unitKey = GetUnitKeyDisplay(rowTbHoleNG);
            }

            return GetUnitKeySkipData(unitKey);
        }
        private async Task LoadHolesData(ParamsValue param)
        {
            ClearTable(tbHoleNG);
            rowSelected = null;
            listUnitOtherSide.Clear();
            listSkipData.Clear();

            using (Task task1 = Task.Run(async () =>
            {
                if (useGetTbFromDb)//tb from database
                {
                    tbHoleNG = DbMethod.LoadTableHoleNGInfo(param, CommonData.IsTopLayer);
                    if (tbHoleNG == null)
                    {
                        MessageBox.Show("Get list hole from database err!");
                    }

                }
                else//tb from 3 file .insp
                {
                    tbHoleNG = FileHelper.ReadResultClassification(param);
                    //test
                    var cols = CommonData.ColsNameTable.TbHoleNG;
                    foreach (DataRow r in tbHoleNG.Rows)
                    {
                        r[cols.HDate] = param.Date;
                        r[cols.HTime] = param.Time;
                        r[cols.Layer] = CommonData.IsTopLayer ? param.TopLayer : param.BottomLayer;
                        r[cols.Line] = "1";
                        r[cols.HRows] = "1";
                        r[cols.UnitArray_X_ID] = r[cols.UnitArray_X].NullString();
                        r[cols.UnitArray_Y_ID] = r[cols.UnitArray_Y].NullString();
                        r[cols.LotNo] = param.LotID;
                        r[cols.PanelNo] = param.PanelNo;
                        r[cols.Tool] = param.Tool;
                        r[cols.JobId] = param.JobID;
                        r[cols.ImagePath] = GetImageFileName(r);
                        if (param.SubLayer == SubLayer.T)
                        {
                            r[cols.TopSize] = r[cols.BottomSize].NullString();
                            r[cols.TopSizeResult] = r[cols.BottomSizeResult].NullString();
                            r[cols.BottomSize] = "NA";
                            r[cols.BottomSizeResult] = "NA";
                        }
                        else if (param.SubLayer == SubLayer.W)
                        {
                            r[cols.WaistSize] = r[cols.BottomSize].NullString();
                            r[cols.WaistSizeResult] = r[cols.BottomSizeResult].NullString();
                            r[cols.BottomSize] = "NA";
                            r[cols.BottomSizeResult] = "NA";
                        }
                    }
                }

                if (!tbHoleNG.IsNullOrEmpty())
                {
                    tbHoleRemoved = tbHoleNG.Clone();

                    if (chkbLoadSkipData.Checked)
                    {
                        listSkipData = await GetListSkipData(param);
                        if (listSkipData.Count > 0)
                        {
                            var rowsRemove = tbHoleNG.AsEnumerable()
                                        .Where(r =>
                                            listSkipData.Contains(GetUnitKeySkipData(r)))
                                        .ToArray();
                            foreach (DataRow r in rowsRemove)
                            {
                                tbHoleRemoved.Rows.Add(r.ItemArray);
                                tbHoleNG.Rows.Remove(r);
                            }
                        }
                    }

                    listUnitOtherSide = GetListUnitOtherSide(param);
                    if (chkbMirrorFilter.Checked)
                    {
                        var rowsRemove = tbHoleNG.AsEnumerable().Where(r => listUnitOtherSide.Contains(GetUnitKeyDrillFile(r))).ToArray();
                        foreach (DataRow r in rowsRemove)
                        {
                            tbHoleRemoved.Rows.Add(r.ItemArray);
                            tbHoleNG.Rows.Remove(r);
                        }
                    }

                    tbUnitsManualKill = DbMethod.LoadTableUnitManualKill(param);
                    UpdateUnitManualKill();
                }
            }))
            using (Task task2 = Task.Run(() =>
            {
                if (usePathImage)//from path img
                {
                }
                else//from file .cimage
                {
                    var pathFiles = CommonMethod.GetPathImageFilesWithoutExt(param);
                    holeImages = FileHelper.GetHoleImages(pathFiles);
                }
            }))
            {
                await task1;
                await task2;
            }
            tbHoleNGOrigin = tbHoleNG.Copy();
            if (cb.CheckState != CheckState.Checked)
            {
                cb.CheckState = CheckState.Checked;
            }
            else
            {
                tbHoleNGDisplay = tbHoleNG.Copy();
            }
            UpdateClfCount();
        }
        private void UpdateUnitManualKill()
        {
            if (tbUnitsManualKill != null && !tbHoleNG.IsNullOrEmpty())
            {
                DefectCode codeManualKill = CommonData.DefectCodes.FirstOrDefault(c => c.DefectUse && c.DefectType == DefectType.ManualKill);
                if (codeManualKill != null)
                {
                    string code = codeManualKill.Code;
                    foreach (DataRow row in tbHoleNG.Rows)
                    {
                        //unit là manual kill
                        if (tbUnitsManualKill.AsEnumerable().Count(r => GetUnitKeyDisplay(r) == GetUnitKeyDrillFile(row)) > 0)
                        {
                            //nếu defect code hiện tại không là manual kill thì set defect code là code manual kill hiện tại.
                            if (GetDefectType(row) != DefectType.ManualKill)
                            {
                                row[colTbHoles.DefectCode] = code;
                            }
                        }
                        //unit không là manual kill mà có defect code là manual kill thì xóa defect code.
                        else if (GetDefectType(row) == DefectType.ManualKill)
                        {
                            row[colTbHoles.DefectCode] = "";
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No manual kill code is being used!\r\nSetting defect code and try again!");
                }
            }
        }
        private async Task ShowHoleList(ParamsValue param)
        {
            if (param == null) return;

            if (!CheckAndSaveChangePanelData())
            {
                return;
            }
            SplashWaitForm.Show();

            await LoadHolesData(param);
            if (tbHoleNG == null)
            {
                SplashWaitForm.Close();
                return;
            }
            bClassifiByAiHoleFlags = new bool[tbHoleNG.Rows.Count];
            ChangeDisplayDefectView();

            SplashWaitForm.Close();
        }
        public void UpdateVisibleButton_AutoClassification()
        {
            if (!this.Created) return;
            if (classif_Model == null || classif_Model.ready == false)
                btnAutoClassify.BeginInvoke((MethodInvoker)(() =>
                btnAutoClassify.Visible = false));
            else
                btnAutoClassify.BeginInvoke((MethodInvoker)(() =>
                btnAutoClassify.Visible = CommonData.ProgSetting.UseAIForClassification));
        }
        private void AutoClassification_Click(object sender, EventArgs e)
        {
            if (CommonData.dicDefectClassCode.Values.Any(item => item == "0"))
                MessageBox.Show("Mapping Defect Class - Defect Code Null \nPlease setting mapping at AI Models", "Warning");
            else
            {
                SplashWaitForm.Show();
                btnAutoClassify.Enabled = false;

                try
                {
                    AutoClassification();
                }
                finally
                {
                    btnAutoClassify.Enabled = true;
                }
                SplashWaitForm.Close();
                RefreshViewPage();
                UpdateClfCount();
            }
        }
        bool[] bClassifiByAiHoleFlags;
        private void ClearAllClassifyByAiHoleFlags()
        {
            if (bClassifiByAiHoleFlags != null)
            {
                for (int i = 0; i < bClassifiByAiHoleFlags.Length; i++)
                {
                    bClassifiByAiHoleFlags[i] = false;
                }
            }
        }
        private void AutoClassification()
        {
            if (tbHoleNG.IsNullOrEmpty())
                return;

            //Stopwatch sw = new Stopwatch();

            Dictionary<int, Bitmap> dicHoleBmp = new Dictionary<int, Bitmap>();
            string[] predict_outputs;

            //sw.Restart();

            // Get Hole Images and Hole ID
            if (usePathImage)
            {
                for (int index = 0; index < tbHoleNG.Rows.Count; index++)
                {
                    DataRow row = tbHoleNG.Rows[index];
                    if ((GetDefectType(row) == null) && !listUnitOtherSide.Contains(GetUnitKeyDrillFile(row)))
                    {
                        dicHoleBmp.Add(index, null);
                    }
                }

                // Get Haven't Classification Hole & No Other Side
                Parallel.For(0, tbHoleNG.Rows.Count, index =>
                {
                    DataRow row = tbHoleNG.Rows[index];
                    if ((GetDefectType(row) == null) && !listUnitOtherSide.Contains(GetUnitKeyDrillFile(row)))
                    {
                        string imagePath = GetImageFullPath(row);
                        dicHoleBmp[index] = new Bitmap(imagePath);
                    }
                });
            }
            else
            {
                // Get Haven't Classification Hole & No Other Side
                for (int i = 0; i < tbHoleNG.Rows.Count; i++)
                {
                    DataRow row = tbHoleNG.Rows[i];
                    if ((GetDefectType(row) == null) && !listUnitOtherSide.Contains(GetUnitKeyDrillFile(row)))
                    {
                        var holeID = row[colTbHoles.HoleID].ToString();
                        dicHoleBmp[i] = holeImages[holeID];
                    }
                }
            }

            if (dicHoleBmp.Count == 0)
                MessageBox.Show("MSG_WARNING_011".Translate(), "WARNING".Translate(),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.None,
                                MessageBoxDefaultButton.Button1,
                                MessageBoxOptions.ServiceNotification);
            else
            {
                //sw.Stop();
                //Console.WriteLine("Time Get Hole: " + sw.ElapsedMilliseconds.ToString());

                //sw.Restart();
                predict_outputs = classif_Model.prediction(dicHoleBmp.Values.ToList());
                //sw.Stop();
                //Console.WriteLine("Time Classify: " + sw.ElapsedMilliseconds.ToString());

                if (predict_outputs == null || predict_outputs.Any(item => item == null)) return;

                var indexes = dicHoleBmp.Keys.ToArray();

                // Update flag classify by AI
                foreach (var index in indexes)
                {
                    bClassifiByAiHoleFlags[index] = true;
                }

                for (int i = 0; i < predict_outputs.Length; i++)
                {
                    tbHoleNG.Rows[indexes[i]][colTbHoles.DefectCode] = CommonData.dicDefectClassCode[predict_outputs[i]];
                    changeFlag = true;
                }
            }
            tbHoleNGDisplay = tbHoleNG.Copy();
        }

        float ratio;
        ucPicDefect ucPicSample = new ucPicDefect();
        float radiusHoleSizeInZoomMap = 4f;
        private void ChangeDisplayDefectView()
        {
            var parent = flPanelDefectView;
            var holeCnt = tbHoleNGDisplay.Rows.Count;
            var curPage = 1;
            var holeCntInPage = 0;
            if (!tbHoleNGDisplay.IsNullOrEmpty())
            {
                //var uc = new ucPicDefect();
                int w = (int)(ucPicSample.Width * ratio);
                int h = (int)(ucPicSample.Height * ratio);

                radiusHoleSizeInZoomMap = w * 0.55f / 2f;

                int x = parent.Width / (w + ucPicSample.Margin.Left + ucPicSample.Margin.Right);
                int y = parent.Height / (h + ucPicSample.Margin.Top + ucPicSample.Margin.Bottom);
                holeCntInPage = x * y;
                if (holeCntInPage > 0)
                {
                    holeIn1Page = holeCntInPage;
                    holeIn1Row = x;
                    curPage = curSelectedIndex / holeCntInPage + 1;

                    flPanelDefectView.Controls.Clear();
                    for (int i = 0; i < holeCntInPage; i++)
                    {
                        var uc = new ucPicDefect();
                        uc.Click += Uc_Click;
                        uc.DoubleClick += Uc_DoubleClick;
                        uc.Font = new Font(uc.Font.FontFamily, uc.Font.Size * ratio);
                        uc.Width = w;
                        uc.Height = h;

                        flPanelDefectView.Controls.Add(uc);
                    }
                }
            }
            else
            {
                foreach (Control item in flPanelDefectView.Controls)
                {
                    item.Visible = false;
                }
                flPanelDefectView.Invalidate();
                RedrawAllMapImage();
            }
            pagingLayout1.createPaging(curPage, holeCnt, holeCntInPage);
            flPanelDefectView.Focus();
        }
        private void PageChanged(int pageNo)
        {
            if (holeIn1Page > 0 && pageNo > 0 && !tbHoleNGDisplay.IsNullOrEmpty())
            {
                int indexStartPage = (pageNo - 1) * holeIn1Page;
                int indexEndPage = indexStartPage + holeIn1Page;

                if (indexEndPage > tbHoleNGDisplay.Rows.Count) indexEndPage = tbHoleNGDisplay.Rows.Count;

                for (int i = 0; i < flPanelDefectView.Controls.Count; i++)
                {
                    int rowIndex = i + indexStartPage;
                    ucPicDefect uc = flPanelDefectView.Controls[i] as ucPicDefect;

                    if (rowIndex >= indexEndPage) { uc.Visible = false; continue; }
                    else uc.Visible = true;
                    SetUcDefectParam(uc, rowIndex);
                    SetUcActiveLabelAI(rowIndex);
                }

                if (indexStartPage > curSelectedIndex || indexEndPage <= curSelectedIndex)
                {
                    SelectPic(indexStartPage);
                }
                else
                {
                    SelectPic(curSelectedIndex);
                }
            }
        }
        private void SetUcChangeDefectCode(int rowIndex)
        {
            var uc = GetUcDefect(rowIndex);
            SetUcChangeDefectCode(uc, rowIndex);
        }
        private void SetUcChangeDefectCode(ucPicDefect uc, int rowIndex)
        {
            if (uc != null)
            {
                DataRow row = tbHoleNGDisplay.Rows[rowIndex];

                var code = GetDefectCodeFromCode(row[colTbHoles.DefectCode].NullString());

                var defectName = code.DefectName.NullString();
                var type = code.DefectType;
                Color color;

                if(defectName == "")
                {
                    var codetemp = GetDefectCodeFromCode(row[colTbHoles.DefectCode1].NullString());
                    var defectNametemp = codetemp.DefectName.NullString();
                    uc.DefectName = defectNametemp;
                    type = codetemp.DefectType;                  
                }
                else
                {
                    uc.DefectName = defectName;
                    type = code.DefectType;
                }
                
                var code1 = GetDefectCodeFromCode(row[colTbHoles.DefectCode1].NullString());
                var defectName1 = code1.DefectName.NullString();
                uc.Defect1 = defectName1;


                var code2 = GetDefectCodeFromCode(row[colTbHoles.DefectCode2].NullString());
                var defectName2 = code2.DefectName.NullString();
                uc.Defect2 = defectName2;

                var code3 = GetDefectCodeFromCode(row[colTbHoles.DefectCode3].NullString());
                var defectName3 = code3.DefectName.NullString();
                uc.Defect3 = defectName3;


                if (listUnitOtherSide.Contains(GetUnitKeyDrillFile(row)))
                {
                    color = CommonData.ProgSetting.OtherSideColor;
                }
                else
                {
                    color = GetColorFromDefectType(type);
                }
                uc.BackColorDefectName = color;
            }
        }
        private void SetUcActiveLabelAI(int rowIndex)
        {
            var uc = GetUcDefect(rowIndex);
            if (uc != null)
            {
                if (bClassifiByAiHoleFlags[rowIndex])
                    uc.ActiveLabelAI();
                else
                    uc.DeactiveLabelAI();
            }
        }
        private string GetNgState(DataRow rowTbHoleNG)
        {
            return CommonMethod.GetNgState(rowTbHoleNG);
        }
        private string GetImageFileName(DataRow rowTbHoleNG)
        {
            return CommonMethod.GetImageFileName(rowTbHoleNG);
        }
        private string GetImageFullPath(DataRow rowTbHoleNG)
        {
            return CommonMethod.GetImageFullPath(rowTbHoleNG, curParam);
        }

        private void SetUcDefectParam(ucPicDefect uc, int rowIndex)
        {
            if (uc == null) return;
            DataRow row = tbHoleNGDisplay.Rows[rowIndex];
            uc.Index = rowIndex;
            uc.HoleID = row[colTbHoles.HoleID].NullString();
            uc.Defect = row[colTbHoles.DefectCode].NullString();
           
            uc.Defect1 = row[colTbHoles.DefectCode1].NullString();
            if (row[colTbHoles.DefectProb1].NullString() == "")
                uc.DefectProb1 = "0";
            else 
                uc.DefectProb1 = (Convert.ToDouble(row[colTbHoles.DefectProb1]) * 100).NullString();

            uc.Defect2 = row[colTbHoles.DefectCode2].NullString();
            if (row[colTbHoles.DefectProb2].NullString() == "")
                uc.DefectProb2 = "0";
            else
                uc.DefectProb2 = (Convert.ToDouble(row[colTbHoles.DefectProb2]) * 100).NullString();
            
            uc.Defect3 = row[colTbHoles.DefectCode3].NullString();
            if (row[colTbHoles.DefectProb3].NullString() == "")
                uc.DefectProb3 = "0";
            else
                uc.DefectProb3 = (Convert.ToDouble(row[colTbHoles.DefectProb3]) * 100).NullString();


            bool.TryParse(row[colTbHoles.Selected].NullString(), out bool bSelected);
            uc.IsSelected = bSelected;
            uc.NgState = GetNgState(row);

            if (usePathImage)
            {
                uc.ImagePath = GetImageFullPath(row);
            }
            else
            {
                if (holeImages.TryGetValue(uc.HoleID, out Bitmap img))
                {
                    uc.Image = img;
                }
            }

            SetUcChangeDefectCode(uc, rowIndex);
        }

        private Color GetColorFromDefectType(DefectType? type)
        {
            Color color;
            switch (type)
            {
                case DefectType.Defect:
                case DefectType.PassDefect:
                    color = CommonData.ProgSetting.DefectColor; break;
                case DefectType.NotDefect:
                    color = CommonData.ProgSetting.NotDefectColor; break;
                case DefectType.ManualKill:
                    color = CommonData.ProgSetting.ManualKillColor; break;
                default:
                    color = CommonData.ProgSetting.NormalColor; break;
            }
            return color;
        }
        private Color GetColorFromDefectCode(string defectCode)
        {
            var type = GetDefectType(defectCode);
            return GetColorFromDefectType(type);
        }
        private DefectType? GetDefectType(string code)
        {
            return CommonMethod.GetDefectType(code);
        }
        private DefectType? GetDefectType(DataRow row)
        {
            return CommonMethod.GetDefectType(row);
        }

        private string GetDefectName(string code)
        {
            return CommonMethod.GetDefectName(code);
        }
        private string GetDefectName(DataRow row)
        {
            return CommonMethod.GetDefectName(row);
        }
        private DefectCode GetDefectCodeFromCode(string code)
        {
            return CommonMethod.GetDefectCodeFromCode(code);
        }
        private ucPicDefect GetUcDefect(int index)
        {
            ucPicDefect uc = null;
            foreach (ucPicDefect ucc in flPanelDefectView.Controls)
            {
                if (ucc.Index == index)
                {
                    uc = ucc;
                    break;
                }
            }
            return uc;
        }

        private bool IsSameUnit(DataRow r1, DataRow r2)
        {
            string colStripX = colTbHoles.StripArray_X;
            string colStripY = colTbHoles.StripArray_Y;
            string colUnitX = colTbHoles.UnitArray_X;
            string colUnitY = colTbHoles.UnitArray_Y;

            return r1[colStripX].Equals(r2[colStripX])
                && r1[colStripY].Equals(r2[colStripY])
                && r1[colUnitX].Equals(r2[colUnitX])
                && r1[colUnitY].Equals(r2[colUnitY]);
        }

        private bool IsDefectType(DataRow row, DefectType defectType)
        {
            string col = colTbHoles.DefectCode;
            var type = GetDefectCodeFromCode(row[col].NullString()).DefectType;
            return type == defectType;
        }
        Task taskReadCSVFile;

        private void ChangeTopBotLayer(bool isTop)
        {
            if (isTop != CommonData.IsTopLayer)
            {
                if (!CheckAndSaveChangePanelData()) return;

                CommonData.IsTopLayer = isTop;
                InitWhenChangeModel();
                taskReadCSVFile = ReadCSVDrillData();
            }
            btnShowWorkInfoTop.Checked = isTop;
            btnShowWorkInfoBottom.Checked = !isTop;
        }

        bool isReadCSVCompleted = false;

        private async Task ReadCSVDrillData()
        {
            if (curParam != null)
            {
                var pathcsv = CommonMethod.GetPathCSVDrillDataFile(curParam);
                if (pathcsv == curPathCsv) { return; }

                btnManualKill.Enabled = false;
                btnHoleSizeFix.Enabled = false;
                isReadCSVCompleted = false;
                curPathCsv = pathcsv;
                cts?.Cancel();
                cts = new CancellationTokenSource();
                var token = cts.Token;
                try
                {
                    imgUnit = null;
                    imgStrip = null;

                    if (!tbHolesCSV.IsNullOrEmpty())
                    {
                        tbHolesCSV.Clear();
                        tbHolesCSV.Dispose();
                    }

                    tbHolesCSV = await FileHelper.ConvertCsvToDataTable(pathcsv, token);

                    if (!token.IsCancellationRequested)
                    {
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
                                if (token.IsCancellationRequested)
                                {
                                    holesPanel.Clear();
                                    areaPanel.Clear();
                                    break;
                                }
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
                                if (token.IsCancellationRequested)
                                {
                                    areaPanel.Clear();
                                    break;
                                }
                                foreach (var unit in strip.Value)
                                {
                                    if (token.IsCancellationRequested)
                                    {
                                        areaPanel.Clear();
                                        break;
                                    }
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
                            //make image
                            if (!token.IsCancellationRequested)
                                GetImgSample(stripSample, unitSample, token);
                            try
                            {
                                btnManualKill.BeginInvoke(new Action(() =>
                                {
                                    btnManualKill.Enabled = true;
                                }));
                                btnHoleSizeFix.BeginInvoke(new Action(() =>
                                {
                                    btnHoleSizeFix.Enabled = true;
                                }));
                            }
                            catch { }
                            isReadCSVCompleted = true;

                        }, token);
                    }
                }
                catch
                {
                }
            }
        }

        private async void GetImgSample(string stripSample, string unitSample, CancellationToken token)
        {
            using (var task1 = GetImgUnitSampleAsync(pbUnit.Size, stripSample, unitSample, token))
            using (var task2 = GetImgStripSampleAsync(pbStrip.Size, stripSample, token))
            {
                pbCurHole.Image = null;

                imgUnit = await task1;
                pbUnit.Image = null;
                pbPanel.Image = null;
                imgStrip = await task2;
                pbStrip.Image = null;
            }
        }
        private float GetXCoordinate(float x, float xMin, float xMax, float ratio, float offsetX)
        {
            return CommonMethod.GetXCoordinate(x, xMin, xMax, ratio, offsetX);
        }
        private float GetYCoordinate(float y, float yMin, float yMax, float ratio, float offsetY)
        {
            return CommonMethod.GetYCoordinate(y, yMin, yMax, ratio, offsetY);
        }
        private void GetImgUnitSample(PictureBox pic, string stripName, string unitName)
        {
            imgUnit = new Bitmap(pic.Width, pic.Height);
            if (holesPanel != null && holesPanel.TryGetValue(stripName, out Dictionary<string, List<DataRow>> strip)
                && strip.TryGetValue(unitName, out List<DataRow> listHoleUnit))
            {
                var cols = CommonData.ColsNameTable.TbHoleCSV;
                using (var g = Graphics.FromImage(imgUnit))
                {
                    var fValues = areaPanel[stripName][unitName];
                    float xMin = fValues[idxXMin];
                    float xMax = fValues[idxXMax];
                    float yMin = fValues[idxYMin];
                    float yMax = fValues[idxYMax];

                    float ratio = CommonMethod.GetRatio(pic.Width, pic.Height, xMax, xMin, yMax, yMin);

                    var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
                    var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

                    foreach (DataRow row in listHoleUnit)
                    {
                        var x = GetXCoordinate(row[cols.X].ToInt(), xMin, xMax, ratio, offsetX);
                        var y = GetYCoordinate(row[cols.Y].ToInt(), yMin, yMax, ratio, offsetY);
                        DrawCircle(g, x, y, radiusHoleUnit, Color.Gainsboro);
                    }
                }
            }
        }
        private void GetImgStripSample(PictureBox pic, string stripName)
        {
            imgStrip = new Bitmap(pic.Width, pic.Height);
            if (holesPanel != null && holesPanel.TryGetValue(stripName, out Dictionary<string, List<DataRow>> strip))
            {
                var cols = CommonData.ColsNameTable.TbHoleCSV;
                using (var g = Graphics.FromImage(imgStrip))
                {
                    var s = areaPanel[stripName];
                    float xMin = s.Min(u => u.Value[idxXMin]);
                    float xMax = s.Max(u => u.Value[idxXMax]);
                    float yMin = s.Min(u => u.Value[idxYMin]);
                    float yMax = s.Max(u => u.Value[idxYMax]);

                    float ratio = CommonMethod.GetRatio(pic.Width, pic.Height, xMax, xMin, yMax, yMin);

                    var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
                    var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

                    foreach (var listHoleUnit in strip.Values)
                        foreach (DataRow row in listHoleUnit)
                        {
                            var x = GetXCoordinate(row[cols.X].ToInt(), xMin, xMax, ratio, offsetX);
                            var y = GetYCoordinate(row[cols.Y].ToInt(), yMin, yMax, ratio, offsetY);
                            DrawCircle(g, x, y, radiusHoleStrip, Color.Gainsboro);
                        }
                }
            }
        }
        private async Task<Bitmap> GetImgUnitSampleAsync(Size picSize, string stripName, string unitName, CancellationToken token)
        {
            Bitmap bm = new Bitmap(picSize.Width, picSize.Height);
            await Task.Run(() =>
            {
                if (holesPanel != null && holesPanel.TryGetValue(stripName, out Dictionary<string, List<DataRow>> strip)
                    && strip.TryGetValue(unitName, out List<DataRow> listHoleUnit))
                {
                    var cols = CommonData.ColsNameTable.TbHoleCSV;
                    using (var g = Graphics.FromImage(bm))
                    {
                        var fValues = areaPanel[stripName][unitName];
                        float xMin = fValues[idxXMin];
                        float xMax = fValues[idxXMax];
                        float yMin = fValues[idxYMin];
                        float yMax = fValues[idxYMax];

                        float ratio = CommonMethod.GetRatio(picSize.Width, picSize.Height, xMax, xMin, yMax, yMin);

                        var offsetX = CommonMethod.GetOffset(picSize.Width, xMax, xMin, ratio);
                        var offsetY = CommonMethod.GetOffset(picSize.Height, yMax, yMin, ratio);

                        foreach (DataRow row in listHoleUnit)
                        {
                            if (token.IsCancellationRequested) break;
                            var x = GetXCoordinate(row[cols.X].ToInt(), xMin, xMax, ratio, offsetX);
                            var y = GetYCoordinate(row[cols.Y].ToInt(), yMin, yMax, ratio, offsetY);
                            DrawCircle(g, x, y, radiusHoleUnit, Color.Gainsboro);
                        }
                    }
                }
            }, token);
            return bm;
        }
        private async Task<Bitmap> GetImgStripSampleAsync(Size picSize, string stripName, CancellationToken token)
        {
            Bitmap bm = new Bitmap(picSize.Width, picSize.Height);
            await Task.Run(() =>
            {
                if (holesPanel != null && holesPanel.TryGetValue(stripName, out Dictionary<string, List<DataRow>> strip))
                {
                    var cols = CommonData.ColsNameTable.TbHoleCSV;
                    using (var g = Graphics.FromImage(bm))
                    {
                        var s = areaPanel[stripName];
                        float xMin = s.Min(u => u.Value[idxXMin]);
                        float xMax = s.Max(u => u.Value[idxXMax]);
                        float yMin = s.Min(u => u.Value[idxYMin]);
                        float yMax = s.Max(u => u.Value[idxYMax]);

                        float ratio = CommonMethod.GetRatio(picSize.Width, picSize.Height, xMax, xMin, yMax, yMin);

                        var offsetX = CommonMethod.GetOffset(picSize.Width, xMax, xMin, ratio);
                        var offsetY = CommonMethod.GetOffset(picSize.Height, yMax, yMin, ratio);

                        foreach (var listHoleUnit in strip.Values)
                        {
                            if (token.IsCancellationRequested) break;
                            foreach (DataRow row in listHoleUnit)
                            {
                                if (token.IsCancellationRequested) break;
                                var x = GetXCoordinate(row[cols.X].ToInt(), xMin, xMax, ratio, offsetX);
                                var y = GetYCoordinate(row[cols.Y].ToInt(), yMin, yMax, ratio, offsetY);
                                DrawCircle(g, x, y, radiusHoleStrip, Color.Gainsboro);
                            }
                        }
                    }
                }
            }, token);

            return bm;
        }
        private bool UpdateTableHoleNGToDB(DataTable tbUpdate)
        {
            bool saveSucess;
            if (useGetTbFromDb)
            {
                saveSucess = DbMethod.UpdateDefectCodeAll(tbUpdate, curParam);
            }
            else
            {
                //lưu vào file .result
                string fileName = CommonMethod.GetPathClassificationFile(curParam);
                saveSucess = FileHelper.WriteDataTableToFile(tbHoleNG, fileName);
            }
            return saveSucess;
        }
        private DataTable GetUpdateTable()
        {
            var tbUpdate = tbHoleNG.Copy();
            foreach (DataRow row in tbHoleRemoved.Rows)
            {
                tbUpdate.Rows.Add(row.ItemArray);
            }
            tbUpdate.Columns.Remove(colTbHoles.Selected);
            return tbUpdate;
        }
        private void SaveLogChangeDefect()
        {
            if (!changeFlag || tbHoleNGOrigin.IsNullOrEmpty())
            {
                return;
            }
            var colsTbLogChange = CommonData.ColsNameTable.TbLogDefectChange;
            DataTable tbLogChange = CommonMethod.GetTableFromColumnNameClass(colsTbLogChange);
            for (int i = 0; i < tbHoleNGOrigin.Rows.Count; i++)
            {
                var orgRow = tbHoleNGOrigin.Rows[i];
                string orgDefectCode = orgRow[colTbHoles.DefectCode].NullString();
                if (orgDefectCode != "")
                {
                    string newDefectCode = tbHoleNG.Rows[i][colTbHoles.DefectCode].NullString();
                    if (orgDefectCode != newDefectCode)
                    {
                        DataRow rowLog = tbLogChange.NewRow();

                        rowLog[colsTbLogChange.DateTime] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        rowLog[colsTbLogChange.LotNo] = orgRow[colTbHoles.LotNo];
                        rowLog[colsTbLogChange.PanelNo] = orgRow[colTbHoles.PanelNo];
                        rowLog[colsTbLogChange.Tool] = orgRow[colTbHoles.Tool];
                        rowLog[colsTbLogChange.Layer] = orgRow[colTbHoles.Layer];
                        rowLog[colsTbLogChange.HoleID] = orgRow[colTbHoles.HoleID];
                        rowLog[colsTbLogChange.Change] = $"{GetDefectName(orgDefectCode)} -> {GetDefectName(newDefectCode)}";
                        rowLog[colsTbLogChange.UserName] = CommonData.CurUser.UserName;

                        tbLogChange.Rows.Add(rowLog);
                    }
                }
            }
            if (!tbLogChange.IsNullOrEmpty())
            {
                var folderSave = CommonData.ProgSetting.PathLogDefectChange;
                if (!Directory.Exists(folderSave))
                {
                    Directory.CreateDirectory(folderSave);
                }
                var pathLogSave = Path.Combine(folderSave, $"{DateTime.Now:yyyyMMdd}.csv");

                FileHelper.WriteDataTableToFile(tbLogChange, pathLogSave, ",", true);
            }

            tbHoleNGOrigin = tbHoleNG.Copy();
        }
        private bool Save(bool refreshPage = true)
        {
            //if (!changeFlag)
            //{
            //    MessageBox.Show("Save success!");
            //    return true;
            //}

            SplashWaitForm.Show();

            bool saveSucess;
            var tbUpdate = GetUpdateTable();

            if (tbUpdate.IsNullOrEmpty())
                return true;

            saveSucess = UpdateTableHoleNGToDB(tbUpdate);

            if (saveSucess)
            {
                SaveLogChangeDefect();
                saveSucess = DbMethod.UpdateUnitsManualKill(curParam, tbUnitsManualKill);
            }
            if (saveSucess)
            {
                //kiểm tra xem đã phân loại xong chưa
                bool isFinish = true;
                foreach (DataRow row in tbHoleNG.Rows)
                {
                    if (GetDefectType(row) == null && !listUnitOtherSide.Contains(GetUnitKeyDrillFile(row)))
                    {
                        isFinish = false;
                        break;
                    }
                }
                var x = DbMethod.CheckClassificatedExist(curParam, false);

                if (isFinish)
                {
                    if (!isReadCSVCompleted)
                    {
                        RefreshViewPage();
                        SplashWaitForm.Close();
                        MessageBox.Show("Save report error! Please wait load panel map complete and try again!");
                        return false;
                    }
                    else
                    {
                        var EndSubLayers = "";
                        // Save File CSV Unit for TGV
                        if (CommonData.ProgSetting.Version == VmsVersion.TGV)
                        {
                            EndSubLayers = (!x.IsNullOrEmpty()) ? x.Rows[0]["End_SubLayer"].ToString() : "";
                            EndSubLayers = CommonMethod.AddUniqueCharToString(EndSubLayers, curParam.SubLayer.ToString()[0]);
                            // Save File CSV Unit for TGV
                            var ret = SaveUnitFileTGV();
                            if (!ret) MessageBox.Show("Save Unit File TGV Failure");
                        }

                        if (!x.IsNullOrEmpty())
                        {
                            DbMethod.UpdateIntoClassification_Result(curParam, EndSubLayers);
                        }
                        else
                        {
                            DbMethod.InsertIntoClassification_Result(curParam, EndSubLayers);
                        }
                        ClassifitionResultSaveToFile(tbUpdate);
                    }
                }
                else//phân loại chưa xong
                {
                    var layerClass = DbMethod.CheckClassificatedExist(curParam, true);
                    if (!x.IsNullOrEmpty())
                    {
                        var EndSubLayers = x.Rows[0]["End_SubLayer"].ToString();
                        EndSubLayers = CommonMethod.RemoveCharFromString(EndSubLayers, curParam.SubLayer.ToString()[0]);
                        if (CommonData.ProgSetting.Version == VmsVersion.TGV && EndSubLayers.Length > 0)
                        {
                            DbMethod.UpdateIntoClassification_Result(curParam, EndSubLayers);
                        }
                        else
                            DbMethod.ClearClassificationResult(curParam, !layerClass.IsNullOrEmpty());
                    }
                }
                SplashWaitForm.Close();
                MessageBox.Show("Save success!");
                changeFlag = false;
            }
            else
            {
                saveSucess = false;
                SplashWaitForm.Close();
                MessageBox.Show("Save fail!");
            }
            ClearTable(tbUpdate);

            if (refreshPage)
            {
                RefreshViewPage();
            }
            return saveSucess;
        }

        private bool SaveUnitFileTGV()
        {
            bool saveSucess = true;
            List<HoleInspection> holeInspections = FileHelper.ReadInspFileToTable(curParam);

            // Fill Classification Name / TopSize / WaistSize / BottomSize from tbHoleNG to TbHoleTGV
            var idToNameMap = tbHoleNG.AsEnumerable()
             .Where(r => !r.IsNull(colTbHoles.HoleID) && !r.IsNull(colTbHoles.DefectCode))
             .ToDictionary(
                 r => r[colTbHoles.HoleID].ToString(),
                 r => r[colTbHoles.DefectCode].ToString()
             );
            string columnName = null;
            switch (curParam.SubLayer)
            {
                case SubLayer.T:
                    columnName = colTbHoles.TopSize;
                    break;
                case SubLayer.W:
                    columnName = colTbHoles.WaistSize;
                    break;
                case SubLayer.B:
                    columnName = colTbHoles.BottomSize;
                    break;
                default:
                    break;
            }
            Dictionary<string, string> idToHoleSize = null;
            if (columnName != null)
            {
                idToHoleSize = tbHoleNG.AsEnumerable()
                    .Where(r => !r.IsNull(colTbHoles.HoleID) && !r.IsNull(columnName))
                    .ToDictionary(
                        r => r[colTbHoles.HoleID].ToString(),
                        r => r[columnName].ToString()
                    );
            }
            // Group By Unit
            var UnitGrouped = holeInspections.GroupBy(row => new
            {
                StripX = row.StripX,
                StripY = row.StripY,
                UnitX = row.UnitX,
                UnitY = row.UnitY
            });

            int unit_number = UnitGrouped.Count();
            bool[] isSuccesses = new bool[unit_number];

            Parallel.For(0, unit_number, (i) =>
            {
                var group = UnitGrouped.ElementAt(i);
                int stripX = group.Key.StripX;
                int stripY = group.Key.StripY;
                int unitX = group.Key.UnitX;
                int unitY = group.Key.UnitY;

                var holeInsps = group.ToList();

                foreach (var row in holeInsps)
                {
                    var id = row.ID.ToString();
                    if (row.Result == "NG")
                    {
                        var defectCode = idToNameMap.ContainsKey(id) ? idToNameMap[id] : "";
                        string DefectName = CommonMethod.GetDefectName(defectCode);
                        row.ClassificationName = DefectName;
                    }
                    else
                    {
                        row.ClassificationName = "OK";
                    }
                    row.BottomSize = idToHoleSize.ContainsKey(id) ? idToHoleSize[id] : "0";
                }

                string CSVfileName = CommonMethod.GetPathClassificationTGVFile(curParam,
                                                stripX.ToString(), stripY.ToString(), unitX.ToString(), unitY.ToString());
                isSuccesses[i] = FileHelper.WriteDataTableToFile(DataTableHelper.ToDataTable(holeInsps), CSVfileName, ",");
            });
            saveSucess = isSuccesses.All(x => x);
            return saveSucess;
        }

        private void InitWhenChangeModel()
        {
            foreach (Control item in flPanelDefectView.Controls)
            {
                item.Visible = false;
            }
            curUnit = "";
            curStrip = "";
            ClearTable(tbHoleNG);
            RedrawAllMapImage();
            flPanelDefectView.Invalidate();

            lbPanelNo.Text = "";
            lbStripNo.Text = "";
            lbUnitNo.Text = "";

            dgvClfResult.Rows.Clear();
        }

        private void ClearTable(DataTable dt)
        {
            if (!dt.IsNullOrEmpty())
            {
                dt.Clear();
                dt.Dispose();
            }
        }
        private void RedrawAllMapImage()
        {
            pbUnit.Invalidate();
            pbStrip.Invalidate();
            pbPanel.Invalidate();
            pbCurHole.Invalidate();
        }

        //paint

        private void DrawCircle(Graphics g, float x, float y, float radius, Color color)
        {
            CommonMethod.DrawCircle(g, x, y, radius, color);
        }
        private void FlPanelDefectView_Paint(object sender, PaintEventArgs e)
        {
            foreach (var item in flPanelDefectView.Controls)
            {
                if (item is ucPicDefect uc)
                {
                    if (uc.Visible && uc.IsSelected)
                    {
                        using (Pen pen = new Pen(uc.BackColorSelected, 2))
                            e.Graphics.DrawRectangle(pen, new Rectangle(uc.Bounds.X - 1, uc.Bounds.Y - 1, uc.Bounds.Width + 2, uc.Bounds.Height + 2));
                    }
                }
            }
        }

        //private void pbCurHole_Paint(object sender, PaintEventArgs e)
        //{
        //    var pic = (sender as PictureBox);
        //    if (pic.Image != null) return;
        //    if (!tbHoleNGDisplay.IsNullOrEmpty() && areaPanel != null && holesPanel != null
        //        && holesPanel.TryGetValue(curStrip, out Dictionary<string, List<DataRow>> strip1)
        //        && strip1.TryGetValue(curUnit, out List<DataRow> listHoleUnit)
        //        && areaPanel.TryGetValue(curStrip, out var strip)
        //        && strip.TryGetValue(curUnit, out var fValues)
        //        )
        //    {
        //        var zoomValue = trackBarZoomHoleMap.Value;
        //        var g = e.Graphics;
        //        float xMin = fValues[idxXMin];
        //        float xMax = fValues[idxXMax];
        //        float yMin = fValues[idxYMin];
        //        float yMax = fValues[idxYMax];

        //        float ratio = this.ratio * CommonMethod.GetRatio(pic.Width, pic.Height, xMax, xMin, yMax, yMin) * 600f / zoomValue; //trackbar có 200 giá trị từ 1 đến 200. giá trị là 600f tương ứng zoom max là 300 lần, min là 3 lần.


        //        var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
        //        var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

        //        var xCurHole = GetXCoordinate(pointSelected.X, xMin, xMax, ratio, offsetX);
        //        var yCurHole = GetYCoordinate(pointSelected.Y, yMin, yMax, ratio, offsetY);

        //        offsetX += pic.Width / 2f - xCurHole;
        //        offsetY += pic.Height / 2f - yCurHole;

        //        //draw drill hole
        //        var cols = CommonData.ColsNameTable.TbHoleCSV;
        //        foreach (DataRow row in listHoleUnit)
        //        {
        //            var x = GetXCoordinate(row[cols.X].ToInt(), xMin, xMax, ratio, offsetX);
        //            var y = GetYCoordinate(row[cols.Y].ToInt(), yMin, yMax, ratio, offsetY);
        //            //var radius = row[cols.Size].ToFloat() * ratio;

        //            DrawCircle(g, x, y, radiusHoleSizeInZoomMap, Color.Gainsboro);
        //        }

        //        var holesNGInUnit = tbHoleNGDisplay.AsEnumerable().Where(r => GetUnitKeyDrillFile(r) == curUnit);
        //        foreach (DataRow row in holesNGInUnit)
        //        {
        //            var x = GetXCoordinate(row[colTbHoles.PosX].ToInt(), xMin, xMax, ratio, offsetX);
        //            var y = GetYCoordinate(row[colTbHoles.PosY].ToInt(), yMin, yMax, ratio, offsetY);
        //            DrawCircle(g, x, y, radiusHoleSizeInZoomMap, Color.Red);
        //        }
        //        if (!pointSelected.IsEmpty)
        //        {
        //            var x = GetXCoordinate(pointSelected.X, xMin, xMax, ratio, offsetX);
        //            var y = GetYCoordinate(pointSelected.Y, yMin, yMax, ratio, offsetY);
        //            DrawCircle(g, x, y, radiusHoleSizeInZoomMap, Color.Lime);
        //        }
        //    }
        //}
        private void pbCurHole_Paint(object sender, PaintEventArgs e)
        {
            var pic = (sender as PictureBox);
            if (pic.Image != null) return;
            if (!tbHoleNGDisplay.IsNullOrEmpty() && areaPanel != null && holesPanel != null
                && holesPanel.TryGetValue(curStrip, out Dictionary<string, List<DataRow>> strip1)
                && strip1.TryGetValue(curUnit, out List<DataRow> listHoleUnit)
                && areaPanel.TryGetValue(curStrip, out var strip)
                && strip.TryGetValue(curUnit, out var fValues)
                )
            {
                var colsTbDrill = CommonData.ColsNameTable.TbHoleCSV;

                var holesNGInUnit = tbHoleNGDisplay.AsEnumerable().Where(r => GetUnitKeyDrillFile(r) == curUnit);
                var joinedHolesNGInUnit = holesNGInUnit.Join(listHoleUnit, r => r[colTbHoles.HoleID], r => r[colsTbDrill.ID], 
                    (r1, r2) => new 
                    {
                        HoleID = r2[colsTbDrill.ID].ToString(),
                        X = r2[colsTbDrill.X].ToFloat(),
                        Y = r2[colsTbDrill.Y].ToFloat(),
                        Radius = r2[colsTbDrill.Size].ToFloat() / 2f,
                    });

                var g = e.Graphics;
                float xMin = fValues[idxXMin];
                float xMax = fValues[idxXMax];
                float yMin = fValues[idxYMin];
                float yMax = fValues[idxYMax];

                var holeSelected = joinedHolesNGInUnit.FirstOrDefault(r => r.HoleID == rowSelected[colTbHoles.HoleID].ToString());

                float ratio = radiusHoleSizeInZoomMap / holeSelected.Radius;

                var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
                var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

                var xCurHole = GetXCoordinate(holeSelected.X, xMin, xMax, ratio, offsetX);
                var yCurHole = GetYCoordinate(holeSelected.Y, yMin, yMax, ratio, offsetY);

                offsetX += pic.Width / 2f - xCurHole;
                offsetY += pic.Height / 2f - yCurHole;

                //draw drill hole
                foreach (DataRow row in listHoleUnit)
                {
                    var x = GetXCoordinate(row[colsTbDrill.X].ToFloat(), xMin, xMax, ratio, offsetX);
                    var y = GetYCoordinate(row[colsTbDrill.Y].ToFloat(), yMin, yMax, ratio, offsetY);
                    //var radius = row[cols.Size].ToFloat() * ratio;

                    DrawCircle(g, x, y, row[colsTbDrill.Size].ToFloat() / 2f * ratio, Color.Gainsboro);
                }

                
                foreach (var holeNG in joinedHolesNGInUnit)
                {
                    var x = GetXCoordinate(holeNG.X, xMin, xMax, ratio, offsetX);
                    var y = GetYCoordinate(holeNG.Y, yMin, yMax, ratio, offsetY);
                    DrawCircle(g, x, y, holeNG.Radius * ratio, Color.Red);
                }
                if (true)
                {
                    var x = GetXCoordinate(holeSelected.X, xMin, xMax, ratio, offsetX);
                    var y = GetYCoordinate(holeSelected.Y, yMin, yMax, ratio, offsetY);
                    DrawCircle(g, x, y, radiusHoleSizeInZoomMap, Color.Lime);
                }
            }
        }
        private void pbUnit_Paint(object sender, PaintEventArgs e)
        {
            var pic = (sender as PictureBox);
            if (pic.Image != null) return;
            if (!tbHoleNGDisplay.IsNullOrEmpty() && areaPanel != null && imgUnit != null)
            {
                if (!areaPanel.TryGetValue(curStrip, out var strip))
                {
                    return;
                }
                if (!strip.TryGetValue(curUnit, out var fValues))
                {
                    return;
                }

                var g = e.Graphics;
                float xMin = fValues[idxXMin];
                float xMax = fValues[idxXMax];
                float yMin = fValues[idxYMin];
                float yMax = fValues[idxYMax];

                float ratio = CommonMethod.GetRatio(pic.Width, pic.Height, xMax, xMin, yMax, yMin);

                var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
                var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

                if (Math.Abs(pic.Width - imgUnit.Width) > 4 || Math.Abs(pic.Height - imgUnit.Height) > 4)
                {
                    GetImgUnitSample(pic, curStrip, curUnit);
                }
                g.DrawImage(imgUnit, 0, 0, pic.Width, pic.Height);

                var holesNGInUnit = tbHoleNGDisplay.AsEnumerable().Where(r => GetUnitKeyDrillFile(r) == curUnit);
                foreach (DataRow row in holesNGInUnit)
                {
                    var x = GetXCoordinate(row[colTbHoles.PosX].ToInt(), xMin, xMax, ratio, offsetX);
                    var y = GetYCoordinate(row[colTbHoles.PosY].ToInt(), yMin, yMax, ratio, offsetY);
                    DrawCircle(g, x, y, radiusHoleUnit * 2, Color.Red);
                }
                if (rowSelected != null)
                {
                    var x = GetXCoordinate(rowSelected[colTbHoles.PosX].ToFloat(), xMin, xMax, ratio, offsetX);
                    var y = GetYCoordinate(rowSelected[colTbHoles.PosY].ToFloat(), yMin, yMax, ratio, offsetY);
                    DrawCircle(g, x, y, radiusHoleUnit * 2, Color.Lime);
                }
            }
        }
        private void pbStrip_Paint(object sender, PaintEventArgs e)
        {
            var pic = (sender as PictureBox);
            if (pic.Image != null) return;
            if (!tbHoleNGDisplay.IsNullOrEmpty() && areaPanel != null && imgStrip != null)
            {
                if (!areaPanel.TryGetValue(curStrip, out var strip))
                {
                    return;
                }

                var g = e.Graphics;

                float xMin = strip.Min(u => u.Value[idxXMin]);
                float xMax = strip.Max(u => u.Value[idxXMax]);
                float yMin = strip.Min(u => u.Value[idxYMin]);
                float yMax = strip.Max(u => u.Value[idxYMax]);

                float ratio = CommonMethod.GetRatio(pic.Width, pic.Height, xMax, xMin, yMax, yMin);

                var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
                var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

                if (Math.Abs(pic.Width - imgStrip.Width) > 4 || Math.Abs(pic.Height - imgStrip.Height) > 4)
                {
                    GetImgStripSample(pic, curStrip);
                }
                g.DrawImage(imgStrip, 0, 0, pic.Width, pic.Height);

                var holesNGInStrip = tbHoleNGDisplay.AsEnumerable().Where(r => GetStripKey(r) == curStrip);
                foreach (DataRow row in holesNGInStrip)
                {
                    var x = GetXCoordinate(row[colTbHoles.PosX].ToInt(), xMin, xMax, ratio, offsetX);
                    var y = GetYCoordinate(row[colTbHoles.PosY].ToInt(), yMin, yMax, ratio, offsetY);
                    DrawCircle(g, x, y, radiusHoleStrip * 3, Color.Red);
                }
                //draw border unit selected
                if (strip.TryGetValue(curUnit, out var curUnitArea))
                {
                    var xu = GetXCoordinate(curUnitArea[idxXMin], xMin, xMax, ratio, offsetX);
                    var yu = GetYCoordinate(CommonData.FlipY ? curUnitArea[idxYMin] : curUnitArea[idxYMax], yMin, yMax, ratio, offsetY);
                    var wu = (curUnitArea[idxXMax] - curUnitArea[idxXMin]) * ratio - 1;
                    var hu = (curUnitArea[idxYMax] - curUnitArea[idxYMin]) * ratio - 1;
                    Color colorDraw = CommonData.ProgSetting.SelectColor;
                    using (var pen = new Pen(colorDraw, 2.5f))
                    {
                        g.DrawRectangle(pen, xu, yu, wu + radiusHoleStrip, hu + radiusHoleStrip);
                    }
                }
                if (rowSelected != null)
                {
                    var x = GetXCoordinate(rowSelected[colTbHoles.PosX].ToFloat(), xMin, xMax, ratio, offsetX);
                    var y = GetYCoordinate(rowSelected[colTbHoles.PosY].ToFloat(), yMin, yMax, ratio, offsetY);
                    DrawCircle(g, x, y, radiusHoleUnit * 2, Color.Lime);
                }
            }
        }
        private void pbPanel_Paint(object sender, PaintEventArgs e)
        {
            unitMouseHover = null;
            var pic = (sender as PictureBox);
            if (pic.Image != null) return;
            if (tbHoleNGDisplay != null && areaPanel != null && areaPanel.Count > 0 && curUnit != "" && imgUnit != null)
            {
                var g = e.Graphics;

                float xMin = areaPanel.Min(s =>
                {
                    Func<KeyValuePair<string, float[]>, float> selector = u => u.Value[idxXMin];
                    return s.Value.Min(selector);
                });
                float xMax = areaPanel.Max(s => s.Value.Max(u => u.Value[idxXMax]));
                float yMin = areaPanel.Min(s => s.Value.Min(u => u.Value[idxYMin]));
                float yMax = areaPanel.Max(s => s.Value.Max(u => u.Value[idxYMax]));

                float ratio = CommonMethod.GetRatio(pic.Width, pic.Height, xMax, xMin, yMax, yMin);

                var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
                var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

                Dictionary<string, DefectType?> dicUnitsType = new Dictionary<string, DefectType?>();
                //check color tbHoleNG
                foreach (DataRow row in tbHoleNGDisplay.Rows)
                {
                    string unit = GetUnitKeyDrillFile(row);
                    DefectType? type = GetDefectType(row);
                    if (!dicUnitsType.TryGetValue(unit, out DefectType? unitType))
                    {
                        unitType = type;
                        dicUnitsType.Add(unit, type);
                    }

                    switch (type)
                    {
                        case DefectType.ManualKill:
                            dicUnitsType[unit] = type;
                            break;
                        case DefectType.Defect:
                            if (unitType != DefectType.ManualKill)
                            {
                                dicUnitsType[unit] = type;
                            }
                            break;
                        case DefectType.NotDefect:
                            if (unitType != DefectType.ManualKill && unitType != DefectType.Defect)
                            {
                                dicUnitsType[unit] = type;
                            }
                            break;
                        default:
                            dicUnitsType[unit] = type;
                            break;
                    }
                }

                foreach (var areaStrip in areaPanel)
                    foreach (var areaUnit in areaStrip.Value)
                    {
                        string unitKey = areaUnit.Key;
                        var fUnit = areaUnit.Value;
                        //var x = (fUnit[idxXMin] - xMin) * ratio + offsetX;
                        //var y = (yMax - fUnit[idxYMax]) * ratio + offsetY;
                        var x = GetXCoordinate(fUnit[idxXMin], xMin, xMax, ratio, offsetX);
                        var y = GetYCoordinate(CommonData.FlipY ? fUnit[idxYMin] : fUnit[idxYMax], yMin, yMax, ratio, offsetY);
                        var w = (fUnit[idxXMax] - fUnit[idxXMin]) * ratio - 1;
                        var h = (fUnit[idxYMax] - fUnit[idxYMin]) * ratio - 1;
                        var rect = new RectangleF(x, y, w, h);

                        if (dicUnitsType.ContainsKey(unitKey))
                        {
                            Color colorFill = GetColorFromDefectType(dicUnitsType[unitKey]);
                            using (var brush = new SolidBrush(colorFill))
                            {
                                g.FillRectangle(brush, x, y, w, h);
                            }
                        }
                        if (listUnitOtherSide.Contains(unitKey))
                        {
                            Color colorFill = CommonData.ProgSetting.OtherSideColor;
                            using (var brush = new SolidBrush(colorFill))
                            {
                                g.FillRectangle(brush, x, y, w, h);
                            }
                        }
                        if (listSkipData.Count > 0 && listSkipData.Contains(GetUnitKeySkipData(unitKey)))
                        {
                            Color colorFill = CommonData.ProgSetting.SkipDataColor;
                            using (var brush = new SolidBrush(colorFill))
                            {
                                g.FillRectangle(brush, x, y, w, h);
                            }
                        }
                        if (unitKey == curUnit && tbHoleNGDisplay.Rows.Count > 0)
                        {
                            //var brush = new SolidBrush(Color.FromArgb(200, CommonData.ProgSetting.SelectColor));
                            using (var brush = new SolidBrush(Color.FromArgb(220, CommonData.ProgSetting.SelectColor)))
                            {
                                g.FillRectangle(brush, x, y, w, h);
                            }
                        }
                        if (rect.Contains(mouseX, mouseY))
                        {
                            using (var brush = new SolidBrush(Color.FromArgb(200, Color.White)))
                            {
                                g.FillRectangle(brush, x, y, w, h);
                            }
                            unitMouseHover = unitKey;
                        }

                        g.DrawRectangle(Pens.White, x, y, w, h);
                    }
            }
        }
        float mouseX;
        float mouseY;
        string unitMouseHover;
        private void pbPanel_MouseMove(object sender, MouseEventArgs e)
        {
            mouseX = e.X; mouseY = e.Y;
            pbPanel.Invalidate();
        }

        private void pbPanel_MouseLeave(object sender, EventArgs e)
        {
            mouseX = 0; mouseY = 0;
            pbPanel.Invalidate();
        }
        private void pbPanel_Click(object sender, EventArgs e)
        {
            if (unitMouseHover == null || tbHoleNGDisplay.IsNullOrEmpty()) return;
            for (int i = 0; i < tbHoleNGDisplay.Rows.Count; i++)
            {
                if (GetUnitKeyDrillFile(tbHoleNGDisplay.Rows[i]) == unitMouseHover)
                {
                    SelectPic(i); break;
                }
            }
        }
        //end paint

        private void btnShowDefectView_Click(object sender, EventArgs e)
        {
            btnShowDefectView.BackColor = panelDefectView.BackColor;
            btnShowDefectView.ForeColor = Color.Violet;
            btnShowDefectView.IconColor = Color.Plum;
            btnShowDefectView.BorderSize = 0;
            btnShowDefectView.Checked = true;

            btnShowSearchWork.BackColor = Color.Transparent;
            btnShowSearchWork.ForeColor = Color.Gainsboro;
            btnShowSearchWork.IconColor = Color.Gainsboro;
            btnShowSearchWork.BorderSize = 1;
            btnShowSearchWork.Checked = false;

            panelDefectView.Visible = true;
            panelSearch.Visible = false;
        }

        private void btnShowSearchWork_Click(object sender, EventArgs e)
        {
            btnShowSearchWork.BackColor = panelSearch.BackColor;
            btnShowSearchWork.ForeColor = Color.Violet;
            btnShowSearchWork.IconColor = Color.Plum;
            btnShowSearchWork.BorderSize = 0;
            btnShowSearchWork.Checked = true;

            btnShowDefectView.BackColor = Color.Transparent;
            btnShowDefectView.ForeColor = Color.Gainsboro;
            btnShowDefectView.IconColor = Color.Gainsboro;
            btnShowDefectView.BorderSize = 1;
            btnShowDefectView.Checked = false;

            panelSearch.Visible = true;
            panelDefectView.Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SplashWaitForm.Show();
            using (var tb = DbMethod.LoadTableWorkSearch(new ParamsValue(txtLotID.Text, txtTool.Text, txtRecipeID.Text, txtJobID.Text, txtTopLayer.Text, txtBottomLayer.Text, dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"))))
            {
                dgvWorkSearchList.DataSource = tb;
                //dgvWorkSearchList.Columns[CommonData.ColumnsTableName.ColsNameWorkSearch.LotID].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }
            SplashWaitForm.Close();
        }

        private void OptionWorkListDisp_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is ButtonCustom btn)
            {
                if (btn.Checked)
                {
                    btn.BackColor = panelSearch.BackColor;
                    btn.ForeColor = Color.Violet;
                    btn.IconColor = Color.Plum;
                    btn.BorderSize = 0;
                    SetListWorkDetail(curParam);
                }
                else
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.Gainsboro;
                    btn.IconColor = Color.Gainsboro;
                    btn.BorderSize = 1;
                }
            }
            else
            {
                if (curParam != null)
                {
                    curParam.OkOnly = chkbOkOnly.Checked;
                    curParam.Distinct = chkbDistinct.Checked;
                }
                SetListWorkDetail(curParam);
            }
        }

        private void btnShowWorkInfo_Click(object sender, EventArgs e)
        {
            bool isTop = sender.Equals(btnShowWorkInfoTop);
            ChangeTopBotLayer(isTop);
        }

        private void dgvWorkSearchList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (!CheckAndSaveChangePanelData()) return;

            var dgv = sender as DataGridView;
            var row = dgv.Rows[e.RowIndex];

            var colsName = CommonData.ColsNameTable.TbWorkSearch;
            if (curParam == null) curParam = new ParamsValue();

            string lotID = row.Cells[colsName.LotID].Value.NullString();
            string Tool = row.Cells[colsName.Tool].Value.NullString();
            string JobID = row.Cells[colsName.JobID].Value.NullString();
            string RecipeID = row.Cells[colsName.RecipeID].Value.NullString();
            string TopLayer = row.Cells[colsName.TopLayer].Value.NullString();
            string BottomLayer = row.Cells[colsName.BottomLayer].Value.NullString();

            if (curParam.LotID != lotID ||
                curParam.Tool != Tool ||
                curParam.JobID != JobID ||
                curParam.RecipeID != RecipeID ||
                curParam.TopLayer != TopLayer ||
                curParam.BottomLayer != BottomLayer)
            {
                curParam.LotID = lotID;
                curParam.Tool = Tool;
                curParam.JobID = JobID;
                curParam.RecipeID = RecipeID;
                curParam.TopLayer = TopLayer;
                curParam.BottomLayer = BottomLayer;
                curParam.OkOnly = chkbOkOnly.Checked;
                curParam.Distinct = chkbDistinct.Checked;
                curParam.IsRemoveMinusPanelNo = chkbRemoveMinusPanelNo.Checked;
                InitWhenChangeModel();

                SetTextWorkInfo(curParam);
                SetListWorkDetail(curParam);

                //Load file csv background
                taskReadCSVFile = ReadCSVDrillData();
            }
        }

        private async void dgvWorkInfoListPanel_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (!CheckAndSaveChangePanelData()) return;

            if (!taskReadCSVFile.IsCompleted)
            {
                pbUnit.Image = Properties.Resources.Loading01;
                pbStrip.Image = Properties.Resources.Loading01;
                pbPanel.Image = Properties.Resources.Loading01;
                pbCurHole.Image = Properties.Resources.Loading01;
            }
            curSelectedIndex = 0;
            btnShowDefectView_Click(btnShowDefectView, null);

            var dgv = sender as DataGridView;
            var row = dgv.Rows[e.RowIndex];
            var colsName = CommonData.ColsNameTable.TbWorkInfo;
            curParam.Date = row.Cells[colsName.Date].Value.NullString().Replace("-", "");
            curParam.Time = row.Cells[colsName.Time].Value.NullString().Replace(":", "");
            curParam.PanelNo = row.Cells[colsName.PanelNo].Value.NullString();

            await ShowHoleList(curParam);
            btnAutoClassify.Enabled = true;
        }

        private void flPanelDefectView_Resize(object sender, EventArgs e)
        {
            ChangeDisplayDefectView();
        }

        private void FlPanelDefectView_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
            {
                btnZoomIn_Click(btnZoomIn, null);
            }
            else
            {
                btnZoomOut_Click(btnZoomOut, null);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var row = dgvWorkInfoListPanel.CurrentRow;
            var colsName = CommonData.ColsNameTable.TbWorkInfo;
            ParamsValue paramsValue = curParam.Copy();
            paramsValue.Date = row.Cells[colsName.Date].Value.NullString().Replace("-", "");
            paramsValue.Time = row.Cells[colsName.Time].Value.NullString().Replace(":", "");
            paramsValue.PanelNo = row.Cells[colsName.PanelNo].Value.NullString();

            var open = CommonMethod.GetPathInspFolder(paramsValue);
            Process.Start(open);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            useGetTbFromDb = checkBox1.Checked;
            usePathImage = checkBox2.Checked;
            btnAutoClassify.Enabled = false;
        }

        private void frmDefectView_Resize(object sender, EventArgs e)
        {
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (tbHoleNG.IsNullOrEmpty()) return;

            ClearAllClassifyByAiHoleFlags();
            bool updateDbSucess = true;
            if (useGetTbFromDb)
            {
                //updateDbSucess = DbMethod.UpdateClearAllDefectCode(curParam);
            }
            if (updateDbSucess)
            {
                foreach (DataRow row in tbHoleNG.Rows)
                {
                    if (GetDefectType(row) != DefectType.ManualKill)
                        row[colTbHoles.DefectCode] = "";
                }
                if (cb.CheckState == CheckState.Checked)
                {
                    tbHoleNGDisplay = tbHoleNG.Copy();
                }
                else
                {
                    cb.CheckState = CheckState.Checked;
                    ChangeDisplayDefectView();
                }

                PageChanged(1);
                changeFlag = true;
                UpdateClfCount();

            }
            else
            {
                MessageBox.Show("Update database err!");
            }

        }

        private void PassDefectCancel()
        {
            var holesNGInUnit = tbHoleNG.AsEnumerable().Where(r => GetUnitKeyDrillFile(r) == curUnit);
            foreach (DataRow row in holesNGInUnit)
            {
                if (GetDefectType(row) == DefectType.PassDefect)
                {
                    if (!changeFlag) changeFlag = true;
                    row[colTbHoles.DefectCode] = "";
                }
            }
            if (cb.CheckState == CheckState.Checked)
            {
                tbHoleNGDisplay = tbHoleNG.Copy();
            }
            else
            {
                cb.CheckState = CheckState.Checked;
                ChangeDisplayDefectView();
            }
        }
        private void btnPassDefectCancel_Click(object sender, EventArgs e)
        {
            bool updateDbSucess = true;
            if (useGetTbFromDb)
            {
                //updateDbSucess = DbMethod.UpdatePassDefectCancel(curParam, tbHoleNG.Rows[curSelectedIndex]);
            }
            if (updateDbSucess)
            {
                PassDefectCancel();
                if (changeFlag)
                {
                    RefreshViewPage();
                    UpdateClfCount();
                }
            }
            else
            {
                MessageBox.Show("Update database err!");
            }
        }
        private void btnManualKill_Click(object sender, EventArgs e)
        {
            if (tbHoleNG.IsNullOrEmpty()) return;
            frmManualKill f = new frmManualKill(areaPanel, curParam, tbUnitsManualKill);
            var result = f.ShowDialog();
            if (result == DialogResult.OK)
            {
                changeFlag = true;
                tbUnitsManualKill = f.tbUnitsManualKill;
                UpdateUnitManualKill();
                if (cb.CheckState == CheckState.Checked)
                {
                    tbHoleNGDisplay = tbHoleNG.Copy();
                    RefreshViewPage();
                }
                else
                {
                    cb.CheckState = CheckState.Checked;
                    ChangeDisplayDefectView();
                }
                UpdateClfCount();
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (tbHoleNG.IsNullOrEmpty()) return;

            frmSelectNotDefect f = new frmSelectNotDefect();
            var result = f.ShowDialog();
            if (result == DialogResult.OK)
            {
                ClearAllClassifyByAiHoleFlags();

                if (f.NotDefectCodeSelected != "") //trường hợp chọn not defect
                {
                    bool updateDbSucess = true;
                    if (useGetTbFromDb)
                    {
                        //updateDbSucess = DbMethod.UpdateNotDefectAll(curParam, f.NotDefectCodeSelected);
                    }
                    if (updateDbSucess)
                    {
                        foreach (DataRow row in tbHoleNG.Rows)
                        {
                            if (GetDefectType(row) == null)
                            {
                                if (!changeFlag) changeFlag = true;
                                row[colTbHoles.DefectCode] = f.NotDefectCodeSelected;
                            }
                        }
                        foreach (DataRow row in tbHoleRemoved.Rows)
                        {
                            if (!changeFlag) changeFlag = true;
                            row[colTbHoles.DefectCode] = f.NotDefectCodeSelected;
                        }
                        if (changeFlag)
                        {
                            if (cb.CheckState != CheckState.Checked)
                            {
                                cb.CheckState = CheckState.Checked;
                                ChangeDisplayDefectView();
                            }
                            else
                            {
                                tbHoleNGDisplay = tbHoleNG.Copy();
                            }
                            UpdateClfCount();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Update database err!");
                    }
                }

                Save();
            }
        }

        private void btnImgDownload_Click(object sender, EventArgs e)
        {
            var imgSaveFolder = CommonData.ProgSetting.PathImageDownload;
            if (string.IsNullOrEmpty(imgSaveFolder))
            {
                MessageBox.Show("Chưa cài đặt path image download!");
                return;
            }
            if (curParam == null || tbHoleNG.IsNullOrEmpty()) return;

            SplashWaitForm.Show();

            var layer = CommonData.IsTopLayer ? curParam.TopLayer : curParam.BottomLayer;
            var imgSaveFolderZip = Path.Combine(imgSaveFolder, $"{curParam.Tool}_{curParam.LotID}_{curParam.PanelNo}_{layer}_{curParam.Date}_{curParam.Time}_{DateTime.Now:yyyyMMddhhmmss}");


            foreach (DataRow row in tbHoleNG.Rows)
            {
                try
                {
                    string defectName = GetDefectName(row) ?? "NON_CLASSIFICATION";
                    string imgName = GetImageFileName(row);

                    string srcFullPath = GetImageFullPath(row);
                    if (File.Exists(srcFullPath))
                    {
                        string destFolder = Path.Combine(imgSaveFolderZip, defectName);
                        if (!Directory.Exists(destFolder))
                        {
                            Directory.CreateDirectory(destFolder);
                        }
                        string destFullPath = Path.Combine(destFolder, imgName);

                        File.Copy(srcFullPath, destFullPath, true);
                    }
                    else
                    {
                        //MessageBox.Show("Không tồn tại ảnh: " + srcFullPath);
                    }
                }
                catch { }

            }
            try
            {
                ZipFile.CreateFromDirectory(imgSaveFolderZip, imgSaveFolderZip + ".zip");
            }
            finally
            {
                Directory.Delete(imgSaveFolderZip, true);
            }
            SplashWaitForm.Close();

            if (MessageBox.Show("Download complete!\r\nDo you want to open the folder?", "INFORMATION".Translate(), MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                try
                {
                    Process.Start(imgSaveFolder);
                }
                catch { }
            }
        }

        private void ClassifitionResultSaveToFile(DataTable tbUpdate)
        {
            int totalStrip = holesPanel.Count;

            //var MaxStripX = areaPanel.GroupBy(s => s.Value.Min(u => u.Value[idxXMin])).Count();
            //var MaxStripY = areaPanel.GroupBy(s => s.Value.Min(u => u.Value[idxYMin])).Count();

            //var MaxUnitX = areaPanel.First().Value.GroupBy(s => s.Value[idxXMin]).Count();
            //var MaxUnitY = areaPanel.First().Value.GroupBy(s => s.Value[idxYMin]).Count();

            //var totalUnitX = MaxStripX * MaxUnitX;
            //var totalUnitY = MaxStripY * MaxStripY;

            var totalUnitX = areaPanel.SelectMany(s => s.Value.Values).GroupBy(u => u[idxXMin]).Count();
            var totalUnitY = areaPanel.SelectMany(s => s.Value.Values).GroupBy(u => u[idxYMin]).Count();

            FileHelper.WriteReportToFile(tbUpdate, curParam, totalStrip, totalUnitX, totalUnitY);
        }
        private void frmDefectView_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void pagingLayout1_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void btn_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.Handled = true;
                    break;
            }
        }


        private void btn_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    e.IsInputKey = true;
                    break;
            }
        }

        private void btnClearText_Click(object sender, EventArgs e)
        {
            txtLotID.Text = "";
            txtTool.Text = "";
            txtRecipeID.Text = "";
            txtJobID.Text = "";
            txtTopLayer.Text = "";
            txtBottomLayer.Text = "";
        }
        const float zoomStep1 = 0.683f;
        const float zoomStep2 = 0.91f;
        const float zoomStep3 = 1.331f;
        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            if (tbHoleNGDisplay.IsNullOrEmpty()) return;
            switch (ratio)
            {
                case zoomStep1:
                    ratio = zoomStep2;
                    break;
                case zoomStep2:
                    ratio = zoomStep3;
                    break;
                case zoomStep3:
                    return;
            }
            ChangeDisplayDefectView();
        }

        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            if (tbHoleNGDisplay.IsNullOrEmpty()) return;
            switch (ratio)
            {
                case zoomStep3:
                    ratio = zoomStep2;
                    break;
                case zoomStep2:
                    ratio = zoomStep1;
                    break;
                case zoomStep1:
                    return;
            }
            ChangeDisplayDefectView();
        }

        private void btnResetZoom_Click(object sender, EventArgs e)
        {
            if (!tbHoleNGDisplay.IsNullOrEmpty() && ratio != zoomStep2)
            {
                ratio = zoomStep2;
                ChangeDisplayDefectView();
            }
        }

        private async void chkbMirrorFilter_CheckedChanged(object sender, EventArgs e)
        {
            await ShowHoleList(curParam);
        }

        private async void chkbLoadSkipData_CheckedChanged(object sender, EventArgs e)
        {
            await ShowHoleList(curParam);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SetListWorkDetail(curParam);
        }

        private async void chkbRemoveMinusPanelNo_CheckedChanged(object sender, EventArgs e)
        {
            if (curParam != null)
            {
                curParam.IsRemoveMinusPanelNo = chkbRemoveMinusPanelNo.Checked;
                await ShowHoleList(curParam);
                dgvWorkInfoListPanel.Invalidate();
            }
        }

        private void dgvWorkInfoListPanel_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var dgv = sender as DataGridView;
            var colsName = CommonData.ColsNameTable.TbWorkInfo;
            if (chkbRemoveMinusPanelNo.Checked && dgv.Columns[e.ColumnIndex].HeaderText == colsName.PanelNo)
            {
                e.Value = e.Value.NullString().Replace("-", "");
                e.FormattingApplied = true;
            }
        }

        private void pbUnit_DoubleClick(object sender, EventArgs e)
        {
            frmUnitView frmUnitView = new frmUnitView(areaPanel, holesPanel, curStrip, curUnit, tbHoleNG, rowSelected);
            frmUnitView.ShowDialog();
        }

        private void pbStrip_DoubleClick(object sender, EventArgs e)
        {
            frmStripView frmStripView = new frmStripView(areaPanel, holesPanel, curStrip, curUnit, tbHoleNG, rowSelected);
            frmStripView.ShowDialog();
        }

        private void btnHoleSizeFix_Click(object sender, EventArgs e)
        {
            frmHoleSizeFix frmHoleSizeFix = new frmHoleSizeFix(areaPanel, holesPanel, tbHoleNG, curParam);
            if (frmHoleSizeFix.ShowDialog() == DialogResult.OK)
            {
                var tbUpdate = GetUpdateTable();
                if (UpdateTableHoleNGToDB(tbUpdate))
                {
                    MessageBox.Show("Save success!");
                    RefreshViewPage();
                }
                ClearTable(tbUpdate);
            }
        }

        private void rbChooseSubLayer_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                if (curParam == null) curParam = new ParamsValue();
                curParam.SubLayer = (SubLayer)rb.Tag;

                if (!CheckAndSaveChangePanelData()) return;
                InitWhenChangeModel();
                SetListWorkDetail(curParam);
            }
        }

        private void trackBarZoomHoleMap_ValueChanged(object sender, EventArgs e)
        {
            int value = trackBarZoomHoleMap.Value;
            pbCurHole.Invalidate();
            CommonData.SaveZoomValueToFile(value);
        }

        private void dgvClfResult_HeaderCheckboxChanged(object sender, EventArgs e)
        {
            if (cb.CheckState == CheckState.Indeterminate) return;
            foreach (DataGridViewRow row in dgvClfResult.Rows)
            {
                row.Cells[chk.Index].Value = cb.Checked;
            }
            if (cb.CheckState == CheckState.Checked)
            {
                if (!tbHoleNGDisplay.IsNullOrEmpty())
                {
                    var rowSelected = tbHoleNGDisplay.Rows[curSelectedIndex];
                    for (int i = 0; i < tbHoleNG.Rows.Count; i++)
                    {
                        var row = tbHoleNG.Rows[i];
                        if (row[colTbHoles.HoleID].NullString() == rowSelected[colTbHoles.HoleID].NullString())
                        {
                            curSelectedIndex = i;
                            break;
                        }
                    }
                }
                tbHoleNGDisplay = tbHoleNG.Copy();
            }
            else
            {
                tbHoleNGDisplay.Clear();
            }
        }

        private void dgvClfResult_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == chk.Index && e.RowIndex == -1)
            {
                e.PaintBackground(e.ClipBounds, false);

                Point pt = e.CellBounds.Location;

                int nChkBoxWidth = 15;
                int nChkBoxHeight = 15;
                int offsetx = (e.CellBounds.Width - nChkBoxWidth) / 2;
                int offsety = (e.CellBounds.Height - nChkBoxHeight) / 2;
                pt.X += offsetx;
                pt.Y += offsety;

                cb.Location = pt;
            }
        }
        private void Cb_MouseClick(object sender, MouseEventArgs e)
        {
            ChangeDisplayDefectView();
        }

        private void dgvClfResult_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.ColumnIndex == chk.Index)
            {
                if (e.RowIndex < 0) //header checkbox
                {
                    cb.Checked = !cb.Checked;
                    ChangeDisplayDefectView();
                }
                else
                {
                    DataGridViewCheckBoxCell chkCell = dgvClfResult.Rows[e.RowIndex].Cells[chk.Index] as DataGridViewCheckBoxCell;
                    if (chkCell != null)
                    {
                        chkCell.Value = !(chkCell.Value != null && (bool)chkCell.Value);
                        //dgvClfResult.InvalidateCell(chkCell);
                    }

                    List<string> listDefectCodeSelected = new List<string>();
                    foreach (DataGridViewRow row in dgvClfResult.Rows)
                    {
                        bool isSelect = row.Cells[chk.Index].Value == null ? false : (bool)row.Cells[chk.Index].Value;
                        if (isSelect)
                        {
                            listDefectCodeSelected.Add(row.Cells[colNoResult.Index].Value.NullString());
                        }
                    }
                    int countChecked = listDefectCodeSelected.Count;
                    CheckState state;
                    if (countChecked == 0)
                    {
                        state = CheckState.Unchecked;
                    }
                    else if (countChecked != dgvClfResult.Rows.Count)
                    {
                        state = CheckState.Indeterminate;
                    }
                    else
                    {
                        state = CheckState.Checked;
                    }
                    cb.CheckState = state;

                    if (state == CheckState.Indeterminate)
                    {
                        var holeIDSelected = "";
                        if (!tbHoleNGDisplay.IsNullOrEmpty())
                        {
                            holeIDSelected = tbHoleNGDisplay.Rows[curSelectedIndex][colTbHoles.HoleID].NullString();
                        }
                        tbHoleNGDisplay = tbHoleNG.AsEnumerable()
                            .Where(r => listDefectCodeSelected.Contains(r[colTbHoles.DefectCode].NullString()))
                            .CopyToDataTable();
                        for (int i = 0; i < tbHoleNGDisplay.Rows.Count; i++)
                        {
                            if (tbHoleNGDisplay.Rows[i][colTbHoles.HoleID].NullString() == holeIDSelected)
                            {
                                curSelectedIndex = i;
                                break;
                            }
                        }
                    }
                    ChangeDisplayDefectView();
                }

            }
        }
    }
}
