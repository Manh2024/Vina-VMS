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
        frmHoleImage frmHoleImage = new frmHoleImage();

        // Deep Learning: Super Resolution Model
        private SR_Model sr_Model;

        public frmDefectView()
        {
            InitializeComponent();
            Init();

            pagingLayout1.pageChangedEvent += PageChanged;

            flPanelDefectView.FlowDirection = FlowDirection.LeftToRight;
            flPanelDefectView.Paint += FlPanelDefectView_Paint;
        }
        public void Reload_SR_Model()
        {
            sr_Model = new SR_Model();
            if (sr_Model.ready == false)
            {
                MessageBox.Show("Super Resolution Model Init Fail !!!");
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

        private void Init()
        {
            panelDefectView.Dock = DockStyle.Fill;
            panelSearch.Dock = DockStyle.Fill;
            //btnShowDefectView_Click(btnShowSearchWork, null);
            btnShowSearchWork_Click(btnShowSearchWork, null);
            btnShowWorkInfo_Click(btnShowWorkInfoTop, null);
            dtpStart.Value = dtpEnd.Value.AddMonths(-6);

            // Init Super Resolution Model
            Reload_SR_Model();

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
        //private void SelectPic(int index, bool isSelect)
        //{
        //    //if (index < 0) index = 0;
        //    //if (index >= ucPicDefects.Count) index = ucPicDefects.Count - 1;
        //    //ucPicDefects[index].IsSelected = isSelect;
        //    //if (isSelect)
        //    //{
        //    //    curSelectedIndex = index;
        //    //    pagingLayout1.SelectItem(index);
        //    //    flPanelDefectView.Invalidate();
        //    //}
        //    if (index < 0) index = 0;
        //    if (index >= tbHoleNG.Rows.Count) index = tbHoleNG.Rows.Count - 1;
        //    tbHoleNG.Rows[index][selected] = isSelect;

        //    var uc = GetUcDefect(index);
        //    if (uc != null)
        //    {
        //        uc.IsSelected = isSelect;
        //    }
        //    if (isSelect)
        //    {
        //        curSelectedIndex = index;
        //        pagingLayout1.SelectItem(index);
        //        flPanelDefectView.Invalidate();
        //    }
        //}
        private void SelectPic(int index)
        {
            if (tbHoleNG.Rows.Count == 0) return;
            var colNameSelected = CommonData.ColsNameTable.TbHoleList.Selected;
            if (index < 0) index = 0;
            else if (index >= tbHoleNG.Rows.Count) index = tbHoleNG.Rows.Count - 1;

            tbHoleNG.Rows[index][colNameSelected] = true;
            var uc = GetUcDefect(index);
            if (uc != null)
            {
                uc.IsSelected = true;
            }

            if (index != curSelectedIndex)
            {
                tbHoleNG.Rows[curSelectedIndex][colNameSelected] = false;
                var uc1 = GetUcDefect(curSelectedIndex);
                if (uc1 != null)
                {
                    uc1.IsSelected = false;
                }
                curSelectedIndex = index;
            }

            pagingLayout1.SelectItem(index);
            flPanelDefectView.Invalidate();
        }
        private void Uc_Click(object sender, EventArgs e)
        {
            var uc = (sender as ucPicDefect);
            var index = uc.Index;
            SelectPic(index);
            if (pagingLayout1.isFocusText)
            {
                pagingLayout1.isFocusText = false;
            }
        }
        private void Uc_DoubleClick(object sender, EventArgs e)
        {
            //Stopwatch sw = new Stopwatch();
            //sw.Reset();
            //sw.Start();

            var uc = (sender as ucPicDefect);

            // Get BMP of Hole
            var lr_bmp = (Bitmap)uc.Image;

            Bitmap hole_bmp;

            if (sr_Model.ready == true)
            {
                hole_bmp = sr_Model.prediction(lr_bmp);
                if (hole_bmp == null) hole_bmp = lr_bmp;
            }
            else hole_bmp = lr_bmp;

            if (frmHoleImage == null || frmHoleImage.IsDisposed)
                frmHoleImage = new frmHoleImage();

            frmHoleImage.Image = hole_bmp;
            frmHoleImage.Text = "Super Resolution";
            frmHoleImage.Show();

            //frmHoleImage.BringToFront();
            //this.Focus();

            //sw.Stop();
            //Console.WriteLine("Measure time: " + sw.Elapsed.TotalMilliseconds + " ms");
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
        private void ShowHoleList(ParamsValue param, bool tableFromDB, bool imgFromPath)
        {
            //ucPicDefects = new List<ucPicDefect>();
            ////DataTable tbHoleNG;
            //var colsName = CommonData.ColsNameTable.TbHoleList;

            //if (tableFromDB)//tb from database
            //{
            //    imgFromPath = true;
            //    tbHoleNG = DbMethod.LoadTableHoleNGInfo(param);
            //}
            //else//tb from 3 file .insp
            //{
            //    var pathFiles = CommonMethod.GetPathInspFiles(param);
            //    //tbHoleNG = load tb from file
            //    tbHoleNG = new DataTable();
            //}

            //if (imgFromPath)//from path img
            //{
            //    var pathFolderImgs = CommonMethod.GetPathImagesFolder(param);
            //    var dirInfo = new DirectoryInfo(pathFolderImgs);
            //    var pathImgs = dirInfo.GetFiles("*.bmp");
            //    foreach (DataRow hole in tbHoleNG.Rows)
            //    {
            //        ucPicDefect uc = new ucPicDefect();

            //        string ngState = "";
            //        if (hole[colsName.TopSizeResult].NullString() == "NG")
            //            ngState = "TopNG: " + hole[colsName.TopSize].NullString() + "µm";
            //        else if (hole[colsName.BottomSizeResult].NullString() == "NG")
            //            ngState = "BtmNG: " + hole[colsName.BottomSize].NullString() + "µm";
            //        else if (hole[colsName.AreaResult].NullString() == "NG")
            //            ngState = "AreaNG: " + hole[colsName.AreaHole].NullString() + "%";
            //        else if (hole[colsName.RatioResult].NullString() == "NG")
            //            ngState = "RatioNG: " + hole[colsName.RatioCircle].NullString();
            //        uc.NgState = ngState;
            //        uc.ImagePath = pathImgs.FirstOrDefault(f => GetHoldIDFromFileName(f.Name) == hole[colsName.HoleID].NullString()).FullName;
            //        uc.DefectName = hole[colsName.DefectName].NullString();
            //        //images.Add(Image.FromFile(path));
            //        //uc. set cac thuoc tinh cua uc
            //        uc.Margin = new Padding(4, 10, 0, 0);
            //        uc.Click += Uc_Click;
            //        ucPicDefects.Add(uc);
            //    }
            //    holeIn1Page = 0;
            //    holeIn1Row = 0;
            //    ChangeDisplayDefectView();

            //DataTable tbHoleNG;
            var colsName = CommonData.ColsNameTable.TbHoleList;

            if (tableFromDB)//tb from database
            {
                imgFromPath = true;
                tbHoleNG = DbMethod.LoadTableHoleNGInfo(param);
            }
            else//tb from 3 file .insp
            {
                var pathFiles = CommonMethod.GetPathInspFiles(param);
                //tbHoleNG = load tb from file
                tbHoleNG = new DataTable();
            }

            if (imgFromPath)//from path img
            {
                //var pathFolderImgs = CommonMethod.GetPathImagesFolder(param);
                //var dirInfo = new DirectoryInfo(pathFolderImgs);
                //var pathImgs = dirInfo.GetFiles("*.bmp");
                //foreach (DataRow hole in tbHoleNG.Rows)
                //{
                //    ucPicDefect uc = new ucPicDefect();

                //    string ngState = "";
                //    if (hole[colsName.TopSizeResult].NullString() == "NG")
                //        ngState = "TopNG: " + hole[colsName.TopSize].NullString() + "µm";
                //    else if (hole[colsName.BottomSizeResult].NullString() == "NG")
                //        ngState = "BtmNG: " + hole[colsName.BottomSize].NullString() + "µm";
                //    else if (hole[colsName.AreaResult].NullString() == "NG")
                //        ngState = "AreaNG: " + hole[colsName.AreaHole].NullString() + "%";
                //    else if (hole[colsName.RatioResult].NullString() == "NG")
                //        ngState = "RatioNG: " + hole[colsName.RatioCircle].NullString();
                //    uc.NgState = ngState;
                //    uc.ImagePath = pathImgs.FirstOrDefault(f => GetHoldIDFromFileName(f.Name) == hole[colsName.HoleID].NullString()).FullName;
                //    uc.DefectName = hole[colsName.DefectName].NullString();
                //    //images.Add(Image.FromFile(path));
                //    //uc. set cac thuoc tinh cua uc
                //    uc.Margin = new Padding(4, 10, 0, 0);
                //    uc.Click += Uc_Click;
                //    ucPicDefects.Add(uc);
                //}
                //holeIn1Page = 0;
                //holeIn1Row = 0;
                ChangeDisplayDefectView();

            }
            else//from file .cimage
            {
                var pathFiles = CommonMethod.GetPathImageFiles(param, ".cimage");
            }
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

                var colNames = CommonData.ColsNameTable.TbHoleList;
                Color color;
                var code = GetDefectCodeFromCode(row[colNames.DefectCode].NullString());

                var defectName = code.DefectName.NullString();
                var type = code.DefectType;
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
                        color = CommonData.ProgSetting.NomalColor; break;
                }
                uc.DefectName = defectName;
                uc.BackColorDefectName = color;
            }
        }
        private void SetUcDefectParam(ucPicDefect uc, int rowIndex)
        {
            if (uc == null) return;
            var colsName = CommonData.ColsNameTable.TbHoleList;
            var pathFolderImgs = CommonMethod.GetPathImagesFolder(curWorkInfo);
            DataRow row = tbHoleNG.Rows[rowIndex];
            uc.Index = rowIndex;
            bool.TryParse(row[colsName.Selected].NullString(), out bool bSelected);
            uc.IsSelected = bSelected;
            string ngState = "";
            if (row[colsName.TopSizeResult].NullString() == "NG")
                ngState = "TopNG: " + row[colsName.TopSize].NullString() + "µm";
            else if (row[colsName.BottomSizeResult].NullString() == "NG")
                ngState = "BtmNG: " + row[colsName.BottomSize].NullString() + "µm";
            else if (row[colsName.AreaResult].NullString() == "NG")
                ngState = "AreaNG: " + row[colsName.AreaHole].NullString() + "%";
            else if (row[colsName.RatioResult].NullString() == "NG")
                ngState = "RatioNG: " + row[colsName.RatioCircle].NullString();
            uc.NgState = ngState;
            uc.ImagePath = Path.Combine(pathFolderImgs, row[colsName.ImagePath].NullString());

            SetUcChangeDefectCode(uc, rowIndex);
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
        private DefectCode GetDefectCodeFromCode(string code)
        {
            return CommonData.DefectCodes.FirstOrDefault(d => d.Code == code)?? new DefectCode();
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

                        var colNames = CommonData.ColsNameTable.TbHoleList;
                        DataRow curRow = tbHoleNG.Rows[curSelectedIndex];
                        string selectedCode = curRow[colNames.DefectCode].NullString();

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
                                curRow[colNames.DefectCode] = codePressKey;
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
                                    curRow[colNames.DefectCode] = codePressKey;
                                    SetUcChangeDefectCode(curSelectedIndex);
                                    if (defectUnitPass && countHoleInUnit > 1)
                                    {
                                        var codePassDefect = CommonData.DefectCodes.First
                                            (d => d.DefectType == DefectType.PassDefect && d.DefectUse).Code;
                                        for (int i = startIndexInUnit; i < startIndexInUnit + countHoleInUnit; i++)
                                        {
                                            if (i != curSelectedIndex && tbHoleNG.Rows[i][colNames.DefectCode].NullString() == "")
                                            {
                                                tbHoleNG.Rows[i][colNames.DefectCode] = codePassDefect;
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
            string colStripX = CommonData.ColsNameTable.TbHoleList.StripArray_X;
            string colStripY = CommonData.ColsNameTable.TbHoleList.StripArray_Y;
            string colUnitX = CommonData.ColsNameTable.TbHoleList.UnitArray_X;
            string colUnitY = CommonData.ColsNameTable.TbHoleList.UnitArray_Y;

            return r1[colStripX].Equals(r2[colStripX])
                && r1[colStripY].Equals(r2[colStripY])
                && r1[colUnitX].Equals(r2[colUnitX])
                && r1[colUnitY].Equals(r2[colUnitY]);
        }
        private bool IsDefectType(DataRow row, DefectType defectType)
        {
            string col = CommonData.ColsNameTable.TbHoleList.DefectCode;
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

            //Load file csv background here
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
            foreach (Control item in flPanelDefectView.Controls)
            {
                item.Visible = false;
                flPanelDefectView.Invalidate();
            }
        }

        private void btnShowWorkInfo_Click(object sender, EventArgs e)
        {
            if (sender.Equals(btnShowWorkInfoTop))
            {
                CommonData.IsTopLayer = true;
                btnShowWorkInfoTop.Checked = true;
                btnShowWorkInfoBottom.Checked = false;
            }
            else
            {
                CommonData.IsTopLayer = false;
                btnShowWorkInfoTop.Checked = false;
                btnShowWorkInfoBottom.Checked = true;
            }
        }


        private void dgvWorkInfoListPanel_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            curSelectedIndex = 0;
            var dgv = sender as DataGridView;
            var row = dgv.Rows[e.RowIndex];

            var colsName = CommonData.ColsNameTable.TbWorkInfo;

            btnShowDefectView_Click(btnShowDefectView, null);

            curWorkInfo.Date = row.Cells[colsName.Date].Value.NullString();
            curWorkInfo.Time = row.Cells[colsName.Time].Value.NullString();
            curWorkInfo.PanelNo = row.Cells[colsName.PanelNo].Value.NullString();

            ShowHoleList(curWorkInfo, true, true);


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
    }
}
