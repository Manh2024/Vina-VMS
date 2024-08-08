using AKC.VMS.Common;
using AKC.VMS.Common.DataBase;
using AKC.VMS.FormDialog;
using AKC.VMS.UICustom;
using AKC.VMS.UserControls;
using AKC.VMS.AI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AKC.VMS.Common.Tool;
using System.Threading;
using System.Reflection;

namespace AKC.VMS.FormView
{
    public partial class frmDefectView : FormBase
    {
        ParamsValue curWorkInfo;
        //List<ucPicDefect> ucPicDefects = new List<ucPicDefect>();
        int curSelectedIndex = 0;
        int holeIn1Page = 0;
        int holeIn1Row = 0;
        DataTable tbHoleNG = CommonData.TableHoleListNG;
        Dictionary<string, Bitmap> holeImages = new Dictionary<string, Bitmap>();
        frmHoleImage frmHoleImage = new frmHoleImage();

        bool useGetTbFromDb = true;
        bool usePathImage = true;

        DataTable tbHolesCSV;
        Task<DataTable> TaskGetHolesCSV;
        ColumnsTableName.ColumnsNameHoleList colTbHoles;

        private CancellationTokenSource cts;

        // Deep Learning:
        // ---- Super Resolution Model
        private SR_Model sr_Model;
        // ---- Classification Model
        private Classification_Model classif_Model;

        public frmDefectView()
        {
            InitializeComponent();
            Init();
        }
        private void Init()
        {
            panelDefectView.Dock = DockStyle.Fill;
            panelSearch.Dock = DockStyle.Fill;
            //btnShowDefectView_Click(btnShowSearchWork, null);
            btnShowSearchWork_Click(btnShowSearchWork, null);
            btnShowWorkInfo_Click(btnShowWorkInfoTop, null);
            dtpStart.Value = dtpEnd.Value.AddMonths(-12);

            // Init Super Resolution Model
            Reload_SR_Model();

            pagingLayout1.pageChangedEvent += PageChanged;
            flPanelDefectView.FlowDirection = FlowDirection.LeftToRight;
            flPanelDefectView.Paint += FlPanelDefectView_Paint;
            colTbHoles = CommonData.ColsNameTable.TbHoleList;
        }
        public async void Reload_SR_Model()
        {
            using (var task = Task.Run(() =>
            {
                sr_Model = new SR_Model();
                classif_Model = new Classification_Model();
                if (sr_Model.ready == false)
                {
                    MessageBox.Show("Super Resolution Model Init Fail !!!");
                }
                if (classif_Model.ready == false)
                {
                    MessageBox.Show("Classification Model Init Fail !!!");
                }
            }))
            {
                await task;
            }
        }
        public void RefreshPage()
        {
            PageChanged(pagingLayout1.CurrentPageNo);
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
                using (var dt = DbMethod.LoadTableWorkInfoDetail(param))
                {
                    dgvWorkInfoListPanel.DataSource = dt;
                }
            }
        }
        private string GetStripKey(DataRow r)
        {
            return $"{r[colTbHoles.StripArray_X]}.{r[colTbHoles.StripArray_Y]}";
        }
        private string GetUnitKey(DataRow r)
        {
            return $"{GetStripKey(r)}.{r[colTbHoles.UnitArray_X]}.{r[colTbHoles.UnitArray_Y]}";
        }

        private void SelectPic(int index)
        {
            if (tbHoleNG.Rows.Count == 0) return;
            if (index < 0) index = 0;
            else if (index >= tbHoleNG.Rows.Count) index = tbHoleNG.Rows.Count - 1;

            var rowIndex = tbHoleNG.Rows[index];
            rowIndex[colTbHoles.Selected] = true;
            var uc = GetUcDefect(index);
            if (uc != null)
            {
                uc.IsSelected = true;
            }

            pointSelected = new Point(rowIndex[colTbHoles.PosX].ToInt(), rowIndex[colTbHoles.PosY].ToInt());
            curStrip = GetStripKey(rowIndex);
            curUnit = GetUnitKey(rowIndex);

            if (index != curSelectedIndex)
            {
                tbHoleNG.Rows[curSelectedIndex][colTbHoles.Selected] = false;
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
            Stopwatch sw = new Stopwatch();

            var uc = (sender as ucPicDefect);
            var lr_bmp = (Bitmap)uc.Image;

            // Using Classification Model
            sw.Start();
            string NG_Type = classif_Model.prediction(lr_bmp);
            sw.Stop();

            string classification_time = sw.ElapsedMilliseconds.ToString();
            sw.Restart();

            // Using Super Resolution Model
            Bitmap hole_bmp;

            if (sr_Model.ready == true)
            {
                sw.Start();
                hole_bmp = sr_Model.prediction(lr_bmp);
                sw.Stop();
                if (hole_bmp == null) hole_bmp = lr_bmp;
            }
            else hole_bmp = lr_bmp;

            if (frmHoleImage == null || frmHoleImage.IsDisposed)
                frmHoleImage = new frmHoleImage();

            string super_resolution_time = sw.ElapsedMilliseconds.ToString();
            sw.Restart();
            string log = "NG Type: " + NG_Type + " - Time Classific|SR: " + classification_time + "ms" + "|" + super_resolution_time + "ms";

            frmHoleImage.Image = hole_bmp;
            //frmHoleImage.Text = "Super Resolution";
            frmHoleImage.Text = log;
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableFromDB">True: lấy data hole NG từ database, false: từ file .insp</param>
        /// <param name="imgFromPath">True: lấy ảnh từ path img, false: lấy ảnh từ file .cimage</param>

        private void ShowHoleList(ParamsValue param)
        {
            using (Task task1 = new Task(() =>
            {
                if (useGetTbFromDb)//tb from database
                {
                    tbHoleNG = DbMethod.LoadTableHoleNGInfo(param);
                    if (tbHoleNG == null)
                    {
                        MessageBox.Show("Get list hole from database err!");
                    }
                }
                else//tb from 3 file .insp
                {
                    var pathResult = CommonMethod.GetPathClassificationFile(param);
                    if (File.Exists(pathResult))
                    {
                        //read file result
                        tbHoleNG = FileHelper.ReadResultClassification(pathResult);
                    }
                    else
                    {
                        var pathFiles = CommonMethod.GetPathInspFiles(param);
                        //read insp file và tạo file result
                        tbHoleNG = FileHelper.ReadInspFileToTable(pathFiles, pathResult);
                    }
                }
            }))
            using (Task task2 = new Task(() =>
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
                task1.Start();
                task2.Start();

                task1.Wait();
                task2.Wait();
            }

            ChangeDisplayDefectView();
        }
        private void ChangeDisplayDefectView()
        {
            //var parent = flPanelDefectView;
            //var holeCnt = ucPicDefects.Count;
            //var curPage = 1;
            //var holeCntInPage = 0;
            //if (holeCnt > 0)
            //{
            //    var uc = ucPicDefects[0];
            //    var w = uc.Width + uc.Margin.Left + uc.Margin.Right;
            //    var h = uc.Height + uc.Margin.Top + uc.Margin.Bottom;

            //    var x = parent.Width / w;
            //    var y = parent.Height / h;
            //    holeCntInPage = x * y;
            //    if (holeCntInPage > 0)
            //    {
            //        holeIn1Page = holeCntInPage;
            //        holeIn1Row = x;
            //        curPage = curSelectedIndex / holeCntInPage + 1;
            //        SelectPic(curSelectedIndex, true);
            //    }
            //}
            //pagingLayout1.createPaging(curPage, holeCnt, holeCntInPage);
            //flPanelDefectView.Focus();

            if (tbHoleNG == null) return;
            var parent = flPanelDefectView;
            var holeCnt = tbHoleNG.Rows.Count;
            var curPage = 1;
            var holeCntInPage = 0;
            if (holeCnt > 0)
            {
                var uc = new ucPicDefect();
                var w = uc.Width + uc.Margin.Left + uc.Margin.Right;
                var h = uc.Height + uc.Margin.Top + uc.Margin.Bottom;

                var x = parent.Width / w;
                var y = parent.Height / h;
                holeCntInPage = x * y;
                if (holeCntInPage > 0 && (holeIn1Page != holeCntInPage || holeIn1Row != x))
                {
                    holeIn1Page = holeCntInPage;
                    holeIn1Row = x;
                    curPage = curSelectedIndex / holeCntInPage + 1;

                    flPanelDefectView.Controls.Clear();
                    for (int i = 0; i < holeCntInPage; i++)
                    {
                        uc = new ucPicDefect();
                        uc.Click += Uc_Click;
                        uc.DoubleClick += Uc_DoubleClick;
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
            }
            pagingLayout1.createPaging(curPage, holeCnt, holeCntInPage);
            flPanelDefectView.Focus();
        }

        private void PageChanged(int pageNo)
        {

            //flPanelDefectView.Controls.Clear();
            //if (holeIn1Page > 0)
            //{
            //    int indexStartPage = (pageNo - 1) * holeIn1Page;
            //    int indexEndPage = indexStartPage + holeIn1Page;

            //    if (indexEndPage > ucPicDefects.Count) indexEndPage = ucPicDefects.Count;
            //    //flPanelDefectView.Visible = false;
            //    flPanelDefectView.SuspendLayout();
            //    for (int i = indexStartPage; i < indexEndPage; i++)
            //    {
            //        var uc = ucPicDefects[i];
            //        //uc.Index = i;
            //        //if (uc.Image ==null)
            //        //   uc.Image = images[i];
            //        flPanelDefectView.Controls.Add(uc);
            //    }
            //    flPanelDefectView.ResumeLayout(false);
            //    flPanelDefectView.PerformLayout();
            //    flPanelDefectView.Visible = true;
            //    if (indexStartPage > curSelectedIndex || indexEndPage <= curSelectedIndex)
            //        ChangeSelectPic(indexStartPage);
            //}

            if (holeIn1Page > 0)
            {
                int indexStartPage = (pageNo - 1) * holeIn1Page;
                int indexEndPage = indexStartPage + holeIn1Page;

                if (indexEndPage > tbHoleNG.Rows.Count) indexEndPage = tbHoleNG.Rows.Count;

                for (int i = 0; i < flPanelDefectView.Controls.Count; i++)
                {
                    int rowIndex = i + indexStartPage;
                    ucPicDefect uc = flPanelDefectView.Controls[i] as ucPicDefect;

                    if (rowIndex >= indexEndPage) { uc.Visible = false; continue; }
                    else uc.Visible = true;
                    SetUcDefectParam(uc, rowIndex);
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
                DataRow row = tbHoleNG.Rows[rowIndex];


                var code = GetDefectCodeFromCode(row[colTbHoles.DefectCode].NullString());

                var defectName = code.DefectName.NullString();
                var type = code.DefectType;
                Color color = GetColorFromDefectType(type);
                uc.DefectName = defectName;
                uc.BackColorDefectName = color;
            }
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
        private DefectType? GetDefectType(string code)
        {
            DefectCode dc = GetDefectCodeFromCode(code);
            return dc.DefectType;
        }
        private DefectType? GetDefectType(DataRow row)
        {
            return GetDefectType(row[colTbHoles.DefectCode].NullString());
        }
        private void SetUcDefectParam(ucPicDefect uc, int rowIndex)
        {
            if (uc == null) return;
            var pathFolderImgs = CommonMethod.GetPathImagesFolder(curWorkInfo);
            DataRow row = tbHoleNG.Rows[rowIndex];
            uc.Index = rowIndex;
            uc.HoleID = row[colTbHoles.HoleID].NullString();
            bool.TryParse(row[colTbHoles.Selected].NullString(), out bool bSelected);
            uc.IsSelected = bSelected;
            string ngType = "SizeNG";
            string ngState = "";
            if (row[colTbHoles.TopSizeResult].NullString() == "NG")
            {
                ngState = "TopNG: " + row[colTbHoles.TopSize].NullString() + "µm";
            }
            else if (row[colTbHoles.BottomSizeResult].NullString() == "NG")
            {
                ngState = "BtmNG: " + row[colTbHoles.BottomSize].NullString() + "µm";
            }
            else if (row[colTbHoles.AreaResult].NullString() == "NG")
            {
                ngState = "AreaNG: " + row[colTbHoles.AreaHole].NullString() + "%";
                ngType = "AreaNG";
            }
            else if (row[colTbHoles.RatioResult].NullString() == "NG")
            {
                ngState = "RatioNG: " + row[colTbHoles.RatioCircle].NullString();
                ngType = "RatioNG";
            }
            uc.NgState = ngState;

            if (usePathImage)
            {
                string imagePath;
                if (useGetTbFromDb)
                {
                    imagePath = row[colTbHoles.ImagePath].NullString();
                }
                else
                {
                    imagePath = $"Q({row[colTbHoles.StripArray_X]},{row[colTbHoles.StripArray_Y]})_U({row[colTbHoles.UnitArray_X]},{row[colTbHoles.UnitArray_Y]})_{row[colTbHoles.HoleID]}_{ngType}.bmp";
                }
                imagePath = Path.Combine(pathFolderImgs, imagePath);
                uc.ImagePath = imagePath;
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
        DefectCode dcNew { get; } = new DefectCode();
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
        private DefectCode GetDefectCodeFromCode(string code)
        {
            return CommonData.DefectCodes.FirstOrDefault(d => d.Code == code) ?? dcNew;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (pagingLayout1.isFocusText)
                return base.ProcessCmdKey(ref msg, keyData);
            if (keyData == Keys.Left)
            {
                var selectIndex = curSelectedIndex - 1;
                SelectPic(selectIndex);

            }
            else if (keyData == Keys.Right)
            {
                var selectIndex = curSelectedIndex + 1;
                SelectPic(selectIndex);
            }
            else if (keyData == Keys.Up)
            {
                var selectIndex = curSelectedIndex - holeIn1Row;
                SelectPic(selectIndex);
            }
            else if (keyData == Keys.Down)
            {
                var selectIndex = curSelectedIndex + holeIn1Row;
                SelectPic(selectIndex);
            }
            else if (keyData == Keys.PageUp)
            {
                var selectIndex = curSelectedIndex - holeIn1Page;
                SelectPic(selectIndex);
            }
            else if (keyData == Keys.PageDown)
            {
                var selectIndex = curSelectedIndex + holeIn1Page;
                SelectPic(selectIndex);
            }
            else
            {
                string key = keyData.KeyToString();
                if (CommonData.DefectCodes.Count(d => d.HotKey == key && d.DefectUse) > 0)
                {
                    if (tbHoleNG.Rows.Count > 0)
                    {
                        //Check other side      
                        //need update

                        //load func
                        bool defectUnitPass = CommonData.ProgSetting.DefectUnitPass;
                        bool unit1Defect1 = CommonData.ProgSetting.Unit1Defect1;

                        var defectCode = CommonData.DefectCodes.First(d => d.HotKey == key && d.DefectUse);
                        string codePressKey = defectCode.Code;
                        var defectTypePressKey = defectCode.DefectType;

                        DataRow curRow = tbHoleNG.Rows[curSelectedIndex];
                        string selectedCode = curRow[colTbHoles.DefectCode].NullString();

                        if (IsDefectType(curRow, DefectType.ManualKill))
                        {
                            MessageBox.Show("Hole này đã được phân loại manual kill");//need update
                        }
                        else
                        {
                            //trường hợp not defect hoặc không chọn function nào
                            if (defectTypePressKey == DefectType.NotDefect || !defectUnitPass && !unit1Defect1)
                            {
                                //if(update database)
                                curRow[colTbHoles.DefectCode] = codePressKey;
                                SetUcChangeDefectCode(curSelectedIndex);
                                SelectPic(curSelectedIndex + 1);
                            }
                            //trường hợp là defect và chọn một trong các function
                            else
                            {
                                //var allHoleInUnit = tbHoleNG.AsEnumerable()
                                //    .Count(r => IsSameUnit(r, curRow)
                                //             && IsDefectType(r, DefectType.Defect));

                                bool haveDefect = false;
                                int startIndexInUnit = -1;
                                int countHoleInUnit = 0;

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
                                    MessageBox.Show("unit này đã có hole là 'Defect', không thể chọn lại do chọn unit1defect1 ");//need update
                                }
                                else
                                {
                                    curRow[colTbHoles.DefectCode] = codePressKey;
                                    SetUcChangeDefectCode(curSelectedIndex);
                                    if (defectUnitPass && countHoleInUnit > 1)
                                    {
                                        var codePassDefect = CommonData.DefectCodes.First
                                            (d => d.DefectType == DefectType.PassDefect && d.DefectUse).Code;
                                        for (int i = startIndexInUnit; i < startIndexInUnit + countHoleInUnit; i++)
                                        {
                                            if (i != curSelectedIndex && tbHoleNG.Rows[i][colTbHoles.DefectCode].NullString() == "")
                                            {
                                                tbHoleNG.Rows[i][colTbHoles.DefectCode] = codePassDefect;
                                                SetUcChangeDefectCode(i);
                                            }
                                        }
                                        SelectPic(startIndexInUnit + countHoleInUnit);
                                    }
                                    else
                                    {
                                        SelectPic(curSelectedIndex + 1);
                                    }

                                }


                            }
                        }


                    }
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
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
            using (var tb = DbMethod.LoadTableWorkSearch(new ParamsValue(txtLotID.Text, txtTool.Text, txtRecipeID.Text, txtJobID.Text, txtTopLayer.Text, txtBottomLayer.Text, dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"))))
            {
                dgvWorkSearchList.DataSource = tb;
                //dgvWorkSearchList.Columns[CommonData.ColumnsTableName.ColsNameWorkSearch.LotID].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }
        }

        private void dgvWorkSearchList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dgv = sender as DataGridView;
            var row = dgv.Rows[e.RowIndex];

            var colsName = CommonData.ColsNameTable.TbWorkSearch;

            if (curWorkInfo == null) curWorkInfo = new ParamsValue();
            curWorkInfo.LotID = row.Cells[colsName.LotID].Value.NullString();
            curWorkInfo.Tool = row.Cells[colsName.Tool].Value.NullString();
            curWorkInfo.JobID = row.Cells[colsName.JobID].Value.NullString();
            curWorkInfo.RecipeID = row.Cells[colsName.RecipeID].Value.NullString();
            curWorkInfo.TopLayer = row.Cells[colsName.TopLayer].Value.NullString();
            curWorkInfo.BottomLayer = row.Cells[colsName.BottomLayer].Value.NullString();
            curWorkInfo.OkOnly = chkbOkOnly.Checked;
            curWorkInfo.Distinct = chkbDistinct.Checked;

            SetTextWorkInfo(curWorkInfo);
            SetListWorkDetail(curWorkInfo);

            //Load file csv background
            ReadCSVDrillData();
        }
        private bool IsTopLayer
        {
            get => CommonData.IsTopLayer;
            set
            {

                if (value != CommonData.IsTopLayer)
                {
                    CommonData.IsTopLayer = value;
                    InitControls();
                    ReadCSVDrillData();
                }
                btnShowWorkInfoTop.Checked = value;
                btnShowWorkInfoBottom.Checked = !value;
            }
        }
        string curPathCsv = "";
        private async void ReadCSVDrillData()
        {
            if (curWorkInfo != null)
            {
                var pathcsv = CommonMethod.GetPathCSVDrillDataFile(curWorkInfo);
                if (pathcsv == curPathCsv) { return; }
                curPathCsv = pathcsv;
                cts?.Cancel();
                cts = new CancellationTokenSource();
                var token = cts.Token;
                try
                {
                    holesPanel = new Dictionary<string, Dictionary<string, List<DataRow>>>();
                    areaPanel = new Dictionary<string, Dictionary<string, float[]>>();

                    TaskGetHolesCSV = FileHelper.ConvertCsvToDataTable(pathcsv, token);

                    tbHolesCSV = await TaskGetHolesCSV;
                    string unitSample = string.Empty;
                    string stripSample = string.Empty;
                    //group row to dic
                    foreach (DataRow row in tbHolesCSV.Rows)
                    {
                        if ((row[2].ToString() != "0" || row[3].ToString() != "0") && (row[4].ToString() != "0" || row[5].ToString() != "0"))
                        {
                            string rStrip = $"{row[2]}.{row[3]}";
                            string rUnit = $"{rStrip}.{row[4]}.{row[5]}";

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
                        foreach (var unit in strip.Value)
                        {
                            var listHoleUnit = unit.Value;
                            areaPanel[strip.Key][unit.Key][indexXMin] = listHoleUnit.Min(r => r[6].ToFloat());//xMin
                            areaPanel[strip.Key][unit.Key][indexXMax] = listHoleUnit.Max(r => r[6].ToFloat());//xMax
                            areaPanel[strip.Key][unit.Key][indexYMin] = listHoleUnit.Min(r => r[7].ToFloat());//yMin
                            areaPanel[strip.Key][unit.Key][indexYMax] = listHoleUnit.Max(r => r[7].ToFloat());//yMax
                        }
                    //make image
                    GetImgSample(stripSample, unitSample);

                    pbUnit.Image = null;
                    pbStrip.Image = null;
                    pbPanel.Image = null;
                }
                catch
                {
                }
            }
        }
        Bitmap imgUnit;
        Bitmap imgStrip;
        Bitmap imgPanel;

        Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel;
        Dictionary<string, Dictionary<string, float[]>> areaPanel;
        PointF pointSelected;
        string curStrip;
        string curUnit;
        private async void GetImgSample(string stripSample, string unitSample)
        {
            var tUnit = GetImgUnitSample(pbUnit, stripSample, unitSample);
            var tStrip = GetImgStripSample(pbStrip, stripSample);
            imgUnit = await tUnit;
            imgStrip = await tStrip;
        }
        private async Task<Bitmap> GetImgUnitSample(PictureBox pic, string stripName, string unitName)
        {
            Bitmap bm = new Bitmap(pic.Width, pic.Height);
            await Task.Run(() =>
            {
                if (holesPanel!= null && holesPanel.TryGetValue(stripName, out Dictionary<string, List<DataRow>> strip)
                    && strip.TryGetValue(unitName, out List<DataRow> listHoleUnit))
                {
                    var g = Graphics.FromImage(bm);

                    var fValues = areaPanel[stripName][unitName];
                    float xMin = fValues[indexXMin];
                    float xMax = fValues[indexXMax];
                    float yMin = fValues[indexYMin];
                    float yMax = fValues[indexYMax];

                    float ratio = Math.Min((float)pic.Width / ((xMax - xMin) * 1.05f), (float)pic.Height / ((yMax - yMin) * 1.05f));

                    var offsetX = (pic.Width - (xMax - xMin) * ratio) / 2;
                    var offsetY = (pic.Height - (yMax - yMin) * ratio) / 2;

                    float radius = 2;
                    foreach (DataRow row in listHoleUnit)
                    {
                        var x = GetXCoordinate(row[6].ToInt(), xMin, ratio, offsetX);
                        var y = GetYCoordinate(row[7].ToInt(), yMax, ratio, offsetY);
                        var rect = new RectangleF(x - radius, y - radius, radius * 2, radius * 2);
                        g.FillEllipse(Brushes.Gainsboro, rect);
                    }
                }
            });
            return bm;
        }
        private async Task<Bitmap> GetImgStripSample(PictureBox pic, string stripName)
        {
            Bitmap bm = new Bitmap(pic.Width, pic.Height);
            await Task.Run(() =>
            {
                if (holesPanel != null && holesPanel.TryGetValue(stripName, out Dictionary<string, List<DataRow>> strip))
                {
                    var g = Graphics.FromImage(bm);

                    var s = areaPanel[stripName];
                    float xMin = s.Min(u => u.Value[indexXMin]);
                    float xMax = s.Max(u => u.Value[indexXMax]);
                    float yMin = s.Min(u => u.Value[indexYMin]);
                    float yMax = s.Max(u => u.Value[indexYMax]);

                    float ratio = Math.Min((float)pic.Width / ((xMax - xMin) * 1.05f), (float)pic.Height / ((yMax - yMin) * 1.05f));

                    var offsetX = (pic.Width - (xMax - xMin) * ratio) / 2;
                    var offsetY = (pic.Height - (yMax - yMin) * ratio) / 2;

                    float radius = 1f;


                    foreach (var listHoleUnit in strip.Values)
                        foreach (DataRow row in listHoleUnit)
                        {
                            var x = GetXCoordinate(row[6].ToInt(), xMin, ratio, offsetX);
                            var y = GetYCoordinate(row[7].ToInt(), yMax, ratio, offsetY);
                            var rect = new RectangleF(x - radius, y - radius, radius * 2, radius * 2);
                            g.FillEllipse(Brushes.Gainsboro, rect);
                        }
                }
            });
            return bm;
        }
        private void pbUnit_Paint(object sender, PaintEventArgs e)
        {
            if (areaPanel != null)
            {
                var g = e.Graphics;
                var pic = (sender as PictureBox);
                if (!areaPanel.TryGetValue(curStrip, out var strip))
                {
                    return;
                }
                if (!strip.TryGetValue(curUnit, out var fValues))
                {
                    return;
                }

                float xMin = fValues[indexXMin];
                float xMax = fValues[indexXMax];
                float yMin = fValues[indexYMin];
                float yMax = fValues[indexYMax];

                float ratio = Math.Min((float)pic.Width / ((xMax - xMin) * 1.05f), (float)pic.Height / ((yMax - yMin) * 1.05f));

                var offsetX = (pic.Width - (xMax - xMin) * ratio) / 2;
                var offsetY = (pic.Height - (yMax - yMin) * ratio) / 2;

                float radius = 2;
                //foreach (DataRow row in listHoleUnit)
                //{
                //    var x = GetXCoordinate(row[6].ToInt(), xMin, ratio, offsetX);
                //    var y = GetYCoordinate(row[7].ToInt(), yMax, ratio, offsetY);
                //    var rect = new RectangleF(x - radius, y - radius, radius * 2, radius * 2);
                //    g.FillEllipse(Brushes.Gainsboro, rect);
                //}
                if (imgUnit != null) g.DrawImageUnscaled(imgUnit, 0, 0);

                var tbHoleNGInUnit = tbHoleNG.AsEnumerable().Where(r => GetUnitKey(r) == curUnit);
                foreach (DataRow row in tbHoleNGInUnit)
                {
                    var x = GetXCoordinate(row[colTbHoles.PosX].ToInt(), xMin, ratio, offsetX);
                    var y = GetYCoordinate(row[colTbHoles.PosY].ToInt(), yMax, ratio, offsetY);
                    var rect = new RectangleF(x - radius * 2, y - radius, radius * 4, radius * 4);
                    g.FillEllipse(Brushes.Red, rect);
                }
                if (!pointSelected.IsEmpty)
                {
                    var x = (pointSelected.X - xMin) * ratio + offsetX;
                    var y = (yMax - pointSelected.Y) * ratio + offsetY;
                    var rect = new RectangleF(x - radius * 2, y - radius, radius * 4, radius * 4);
                    g.FillEllipse(Brushes.Lime, rect);
                }
            }
        }
        private void pbStrip_Paint(object sender, PaintEventArgs e)
        {
            if (areaPanel != null)
            {
                var g = e.Graphics;
                var pic = (sender as PictureBox);
                if (!areaPanel.TryGetValue(curStrip, out var strip))
                {
                    return;
                }

                //var strip = areaPanel[curStrip];
                float xMin = strip.Min(u => u.Value[indexXMin]);
                float xMax = strip.Max(u => u.Value[indexXMax]);
                float yMin = strip.Min(u => u.Value[indexYMin]);
                float yMax = strip.Max(u => u.Value[indexYMax]);

                float ratio = Math.Min((float)pic.Width / ((xMax - xMin) * 1.05f), (float)pic.Height / ((yMax - yMin) * 1.05f));

                var offsetX = (pic.Width - (xMax - xMin) * ratio) / 2;
                var offsetY = (pic.Height - (yMax - yMin) * ratio) / 2;

                float radius = 1f;


                //foreach (var listHoleUnit in strip.Values)
                //    foreach (DataRow row in listHoleUnit)
                //    {
                //        var x = GetXCoordinate(row[6].ToInt(), xMin, ratio, offsetX);
                //        var y = GetYCoordinate(row[7].ToInt(), yMax, ratio, offsetY);
                //        var rect = new RectangleF(x - radius, y - radius, radius * 2, radius * 2);
                //        g.FillEllipse(Brushes.Gainsboro, rect);
                //    }
                if (imgStrip != null) g.DrawImageUnscaled(imgStrip, 0, 0);

                var tbHoleNGInStrip = tbHoleNG.AsEnumerable().Where(r => GetStripKey(r) == curStrip);
                foreach (DataRow row in tbHoleNGInStrip)
                {
                    var x = GetXCoordinate(row[colTbHoles.PosX].ToInt(), xMin, ratio, offsetX);
                    var y = GetYCoordinate(row[colTbHoles.PosY].ToInt(), yMax, ratio, offsetY);
                    var rect = new RectangleF(x - radius * 3, y - radius, radius * 6, radius * 6);
                    g.FillEllipse(Brushes.Red, rect);
                }
                if (!pointSelected.IsEmpty)
                {
                    var x = (pointSelected.X - xMin) * ratio + offsetX;
                    var y = (yMax - pointSelected.Y) * ratio + offsetY;
                    var rect = new RectangleF(x - radius * 3, y - radius, radius * 6, radius * 6);
                    g.FillEllipse(Brushes.Lime, rect);
                }
            }
        }
        const int indexXMin = 0;
        const int indexXMax = 1;
        const int indexYMin = 2;
        const int indexYMax = 3;
        private void pbPanel_Paint(object sender, PaintEventArgs e)
        {
            if (areaPanel != null && areaPanel.Count > 0 && curUnit != "")
            {
                var g = e.Graphics;
                var pic = (sender as PictureBox);


                float xMin = areaPanel.Min(s => s.Value.Min(u => u.Value[indexXMin]));
                float xMax = areaPanel.Max(s => s.Value.Max(u => u.Value[indexXMax]));
                float yMin = areaPanel.Min(s => s.Value.Min(u => u.Value[indexYMin]));
                float yMax = areaPanel.Max(s => s.Value.Max(u => u.Value[indexYMax]));

                float ratio = Math.Min((float)pic.Width / ((xMax - xMin) * 1.05f), (float)pic.Height / ((yMax - yMin) * 1.05f));

                var offsetX = (pic.Width - (xMax - xMin) * ratio) / 2;
                var offsetY = (pic.Height - (yMax - yMin) * ratio) / 2;

                Dictionary<string, DefectType?> dicUnitsType = new Dictionary<string, DefectType?>();
                //check color tbHoleNG
                foreach (DataRow row in tbHoleNG.Rows)
                {
                    string unit = GetUnitKey(row);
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
                        var fUnit = areaUnit.Value;
                        var x = (fUnit[indexXMin] - xMin) * ratio + offsetX;
                        var y = (yMax - fUnit[indexYMax]) * ratio + offsetY;
                        var w = (fUnit[indexXMax] - fUnit[indexXMin]) * ratio - 1;
                        var h = (fUnit[indexYMax] - fUnit[indexYMin]) * ratio - 1;
                        var rect = new RectangleF(x, y, w, h);

                        if (areaUnit.Key == curUnit)
                        {
                            //var brush = new SolidBrush(Color.FromArgb(200, CommonData.ProgSetting.SelectColor));
                            var brush = new SolidBrush(CommonData.ProgSetting.SelectColor);
                            g.FillRectangle(brush, rect);
                            brush.Dispose();
                        }
                        else if (dicUnitsType.ContainsKey(areaUnit.Key))
                        {
                            var brush = new SolidBrush(GetColorFromDefectType(dicUnitsType[areaUnit.Key]));
                            g.FillRectangle(brush, rect);
                            brush.Dispose();
                        }

                        g.DrawRectangle(Pens.White, rect.X, rect.Y, rect.Width, rect.Height);
                    }
            }
        }
        private float GetXCoordinate(float x, float xMin, float ratio, float offsetX)
        {
            return (x - xMin) * ratio + offsetX;
        }
        private float GetYCoordinate(float y, float yMax, float ratio, float offsetY)
        {
            return (yMax - y) * ratio + offsetY;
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
                    SetListWorkDetail(curWorkInfo);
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
                curWorkInfo.OkOnly = chkbOkOnly.Checked;
                curWorkInfo.Distinct = chkbDistinct.Checked;
                SetListWorkDetail(curWorkInfo);
            }
        }

        private void txtInfoTool_TextChanged(object sender, EventArgs e)
        {
            InitControls();
        }
        private void InitControls()
        {
            foreach (Control item in flPanelDefectView.Controls)
            {
                item.Visible = false;
            }
            tbHoleNG.Clear();
            curUnit = "";
            curStrip = "";
            pbUnit.Invalidate();
            pbStrip.Invalidate();
            pbPanel.Invalidate();
            flPanelDefectView.Invalidate();
        }
        private void btnShowWorkInfo_Click(object sender, EventArgs e)
        {
            IsTopLayer = sender.Equals(btnShowWorkInfoTop);
        }


        private void dgvWorkInfoListPanel_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (!TaskGetHolesCSV.IsCompleted)
            {
                pbUnit.Image = Properties.Resources.Loading01;
                pbStrip.Image = Properties.Resources.Loading01;
                pbPanel.Image = Properties.Resources.Loading01;
            }

            curSelectedIndex = 0;
            var dgv = sender as DataGridView;
            var row = dgv.Rows[e.RowIndex];

            var colsName = CommonData.ColsNameTable.TbWorkInfo;

            btnShowDefectView_Click(btnShowDefectView, null);

            curWorkInfo.Date = row.Cells[colsName.Date].Value.NullString();
            curWorkInfo.Time = row.Cells[colsName.Time].Value.NullString();
            curWorkInfo.PanelNo = row.Cells[colsName.PanelNo].Value.NullString();

            ShowHoleList(curWorkInfo);


            var pathFolderImgs = CommonMethod.GetPathImagesFolder(curWorkInfo);
            //var dirInfo = new DirectoryInfo(pathFolderImgs)''
            //var pathImgs = dirInfo.get(pathFolderImgs, "*.bmp");


        }

        private void buttonCustom3_Click(object sender, EventArgs e)
        {
        }

        private void flPanelDefectView_Resize(object sender, EventArgs e)
        {
            ChangeDisplayDefectView();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var row = dgvWorkInfoListPanel.CurrentRow;
            var colsName = CommonData.ColsNameTable.TbWorkInfo;
            ParamsValue paramsValue = curWorkInfo.Copy();
            paramsValue.Date = row.Cells[colsName.Date].Value.NullString();
            paramsValue.Time = row.Cells[colsName.Time].Value.NullString();
            paramsValue.PanelNo = row.Cells[colsName.PanelNo].Value.NullString();

            var open = CommonMethod.GetPathInspFolder(paramsValue);
            Process.Start(open);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            useGetTbFromDb = checkBox1.Checked;
            usePathImage = checkBox2.Checked;
        }


    }
}
