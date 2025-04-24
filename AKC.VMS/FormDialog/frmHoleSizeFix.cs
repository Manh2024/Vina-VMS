using System;
using System.Windows.Forms;
using AKC.VMS.Common;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using FontAwesome.Sharp;
using AKC.VMS.Common.DataBase;
using System.Text.RegularExpressions;
using System.Threading;
using AKC.VMS.UICustom;

namespace AKC.VMS.FormDialog
{
    public partial class frmHoleSizeFix : FormBase
    {
        const int idxXMin = 0;
        const int idxXMax = 1;
        const int idxYMin = 2;
        const int idxYMax = 3;

        float radiusHoleStrip = 1f;
        float radiusHoleUnit = 3f;

        int curSelectedIndex = 0;
        string curStrip;
        string curUnit;
        Bitmap imgUnit;
        Bitmap imgStrip;
        ParamsValue curParam;
        Dictionary<string, Dictionary<string, float[]>> areaPanel;
        Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel;
        DataTable tbHoleNG;
        PointF pointSelected;
        public frmHoleSizeFix(Dictionary<string, Dictionary<string, float[]>> areaPanel, Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel, DataTable tbHoleNG, ParamsValue curParam)
        {
            InitializeComponent();

            AllowMoveFormByControl(panelHeader, FormBorderStyle.Sizable);

            this.areaPanel = areaPanel;
            this.holesPanel = holesPanel;
            this.tbHoleNG = tbHoleNG;
            this.curParam = curParam;

            this.Resize += frm_SizeChanged;

            lbTool.Text = curParam.Tool;
            lbLotID.Text = curParam.LotID;
            lbPanelNo1.Text = curParam.PanelNo;
            lbInspDate.Text = curParam.Date;
            lbInspTime.Text = curParam.Time;
            lbDefectCount.Text = tbHoleNG.Rows.Count.ToString();

            SelectHole(0);
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left)
            {
                btnPrev_Click(sender: null, e: null);
                return true;
            }
            else if (keyData == Keys.Right)
            {
                btnNext_Click(sender: null, e: null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SelectHole(int index)
        {
            if (tbHoleNG.Rows.Count == 0) return;
            if (index < 0) index = 0;
            else if (index >= tbHoleNG.Rows.Count) index = tbHoleNG.Rows.Count - 1;

            curSelectedIndex = index;

            var colTbHoles = CommonData.ColsNameTable.TbHoleNG;
            var rowIndex = tbHoleNG.Rows[index];
            pointSelected = new Point(rowIndex[colTbHoles.PosX].ToInt(), rowIndex[colTbHoles.PosY].ToInt());
            curStrip = CommonMethod.GetStripKey(rowIndex);
            curUnit = CommonMethod.GetUnitKeyDrillFile(rowIndex);

            lbPanelNo.Text = "Panel No: " + curParam.PanelNo;
            lbStripNo.Text = "Strip No: " + curStrip;
            lbUnitNo.Text = "Unit No: " + CommonMethod.GetUnitKey(rowIndex);

            lbArray.Text = CommonMethod.GetUnitKey(rowIndex);
            lbPosition.Text = $"X: {pointSelected.X}    Y: {pointSelected.Y}";
            lbDefectType.Text = CommonMethod.GetNgType(rowIndex);
            lbDefectSize.Text = rowIndex[colTbHoles.BottomSizeResult].NullString().ToUpper() == "NA" ? rowIndex[colTbHoles.TopSize].NullString() : rowIndex[colTbHoles.BottomSize].NullString();

            lbIndexInfo.Text = $"{index + 1} / {tbHoleNG.Rows.Count}";



            pbHoleImage.ImageLocation = CommonMethod.GetImageFullPath(rowIndex, curParam);

            pbUnit.Invalidate();
            pbStrip.Invalidate();
            pbPanel.Invalidate();
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            curSelectedIndex++;
            if (curSelectedIndex >= tbHoleNG.Rows.Count)
            {
                curSelectedIndex = 0;
            }
            SelectHole(curSelectedIndex);
        }
        private void btnPrev_Click(object sender, EventArgs e)
        {
            curSelectedIndex--;
            if (curSelectedIndex < 0)
            {
                curSelectedIndex = tbHoleNG.Rows.Count - 1;
            }
            SelectHole(curSelectedIndex);
        }
        private void btnMinimizeForm_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnMaximumSizeForm_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
            }
        }
        private void frm_SizeChanged(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                btnMaximumSizeForm.IconChar = IconChar.WindowMaximize;
            }
            else
            {
                btnMaximumSizeForm.IconChar = IconChar.WindowRestore;
            }
            pbUnit.Invalidate();
        }
        private void btnCloseForm_Click_1(object sender, EventArgs e)
        {
            this.Close();
            DialogResult = DialogResult.Cancel;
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
                            var x = CommonMethod.GetXCoordinate(row[cols.X].ToInt(), xMin, xMax, ratio, offsetX);
                            var y = CommonMethod.GetYCoordinate(row[cols.Y].ToInt(), yMin, yMax, ratio, offsetY);
                            CommonMethod.DrawCircle(g, x, y, radiusHoleStrip, Color.Gainsboro);
                        }
                }
            }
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
                        var x = CommonMethod.GetXCoordinate(row[cols.X].ToInt(), xMin, xMax, ratio, offsetX);
                        var y = CommonMethod.GetYCoordinate(row[cols.Y].ToInt(), yMin, yMax, ratio, offsetY);
                        CommonMethod.DrawCircle(g, x, y, radiusHoleUnit, Color.Gainsboro);
                    }
                }
            }
        }
        string unitMouseHover;
        float mouseX, mouseY;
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
            if (unitMouseHover == null || tbHoleNG.IsNullOrEmpty()) return;
            for (int i = 0; i < tbHoleNG.Rows.Count; i++)
            {
                if (CommonMethod.GetUnitKeyDrillFile(tbHoleNG.Rows[i]) == unitMouseHover)
                {
                    SelectHole(i); break;
                }
            }
        }
        private void pbPanel_Paint(object sender, PaintEventArgs e)
        {
            unitMouseHover = null;
            var pic = (sender as PictureBox);
            if (!tbHoleNG.IsNullOrEmpty() && areaPanel != null && areaPanel.Count > 0 && curUnit != null)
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

                var listUnits = new List<string>();
                foreach (DataRow row in tbHoleNG.Rows)
                {
                    string unit = CommonMethod.GetUnitKeyDrillFile(row);
                    if (!listUnits.Contains(unit))
                    {
                        listUnits.Add(unit);
                    }
                }
                foreach (var areaStrip in areaPanel)
                    foreach (var areaUnit in areaStrip.Value)
                    {
                        string unitKey = areaUnit.Key;
                        var fUnit = areaUnit.Value;
                        //var x = (fUnit[idxXMin] - xMin) * ratio + offsetX;
                        //var y = (yMax - fUnit[idxYMax]) * ratio + offsetY;
                        var x = CommonMethod.GetXCoordinate(fUnit[idxXMin], xMin, xMax, ratio, offsetX);
                        var y = CommonMethod.GetYCoordinate(CommonData.FlipY ? fUnit[idxYMin] : fUnit[idxYMax], yMin, yMax, ratio, offsetY);
                        var w = (fUnit[idxXMax] - fUnit[idxXMin]) * ratio - 1;
                        var h = (fUnit[idxYMax] - fUnit[idxYMin]) * ratio - 1;
                        var rect = new RectangleF(x, y, w, h);

                        if (listUnits.Contains(unitKey))
                        {
                            Color colorFill = CommonData.ProgSetting.NormalColor;
                            using (var brush = new SolidBrush(colorFill))
                            {
                                g.FillRectangle(brush, x, y, w, h);
                            }
                        }
                        if (unitKey == curUnit)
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

        private void pbStrip_Paint(object sender, PaintEventArgs e)
        {
            var pic = (sender as PictureBox);
            var g = e.Graphics;

            if (curStrip != null && holesPanel != null && holesPanel.TryGetValue(curStrip, out Dictionary<string, List<DataRow>> strip))
            {
                
                var colTbHoleCSV = CommonData.ColsNameTable.TbHoleCSV;
                var colTbHoleNG = CommonData.ColsNameTable.TbHoleNG;

                var s = areaPanel[curStrip];
                float xMin = s.Min(u => u.Value[idxXMin]);
                float xMax = s.Max(u => u.Value[idxXMax]);
                float yMin = s.Min(u => u.Value[idxYMin]);
                float yMax = s.Max(u => u.Value[idxYMax]);

                float ratio = CommonMethod.GetRatio(pic.Width, pic.Height, xMax, xMin, yMax, yMin);

                var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
                var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

                if (imgStrip == null || Math.Abs(pic.Width - imgStrip.Width) > 4 || Math.Abs(pic.Height - imgStrip.Height) > 4)
                {
                    GetImgStripSample(pic, curStrip);
                }
                g.DrawImage(imgStrip, 0, 0, pic.Width, pic.Height);

                var holesNGInStrip = tbHoleNG.AsEnumerable().Where(r => CommonMethod.GetStripKey(r) == curStrip);
                foreach (DataRow row in holesNGInStrip)
                {
                    var x = CommonMethod.GetXCoordinate(row[colTbHoleNG.PosX].ToInt(), xMin, xMax, ratio, offsetX);
                    var y = CommonMethod.GetYCoordinate(row[colTbHoleNG.PosY].ToInt(), yMin, yMax, ratio, offsetY);
                    CommonMethod.DrawCircle(g, x, y, radiusHoleStrip * 3, Color.Red);
                }
                //draw border unit selected
                if (s.TryGetValue(curUnit, out var curUnitArea))
                {
                    var xu = CommonMethod.GetXCoordinate(curUnitArea[idxXMin], xMin, xMax, ratio, offsetX);
                    var yu = CommonMethod.GetYCoordinate(CommonData.FlipY ? curUnitArea[idxYMin] : curUnitArea[idxYMax], yMin, yMax, ratio, offsetY);
                    var wu = (curUnitArea[idxXMax] - curUnitArea[idxXMin]) * ratio - 1;
                    var hu = (curUnitArea[idxYMax] - curUnitArea[idxYMin]) * ratio - 1;
                    Color colorDraw = CommonData.ProgSetting.SelectColor;
                    using (var pen = new Pen(colorDraw, 2.5f))
                    {
                        g.DrawRectangle(pen, xu, yu, wu + radiusHoleStrip, hu + radiusHoleStrip);
                    }
                }
                if (!pointSelected.IsEmpty)
                {
                    var x = CommonMethod.GetXCoordinate(pointSelected.X, xMin, xMax, ratio, offsetX);
                    var y = CommonMethod.GetYCoordinate(pointSelected.Y, yMin, yMax, ratio, offsetY);
                    CommonMethod.DrawCircle(g, x, y, radiusHoleStrip * 3, Color.Lime);
                }
            }
        }

        private void pbUnit_Paint(object sender, PaintEventArgs e)
        {
            var pic = (sender as PictureBox);
            var g = e.Graphics;

            if (curStrip!= null && holesPanel != null && holesPanel.TryGetValue(curStrip, out Dictionary<string, List<DataRow>> strip)
                && strip.TryGetValue(curUnit, out List<DataRow> listHoleUnit))
            {
                
                var colTbHoleCSV = CommonData.ColsNameTable.TbHoleCSV;
                var colTbHoleNG = CommonData.ColsNameTable.TbHoleNG;

                var fValues = areaPanel[curStrip][curUnit];
                float xMin = fValues[idxXMin];
                float xMax = fValues[idxXMax];
                float yMin = fValues[idxYMin];
                float yMax = fValues[idxYMax];

                float ratio = CommonMethod.GetRatio(pic.Width, pic.Height, xMax, xMin, yMax, yMin);

                var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
                var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

                if (imgUnit == null || Math.Abs(pic.Width - imgUnit.Width) > 4 || Math.Abs(pic.Height - imgUnit.Height) > 4)
                {
                    GetImgUnitSample(pic, curStrip, curUnit);
                }
                g.DrawImage(imgUnit, 0, 0, pic.Width, pic.Height);

                var holesNGInUnit = tbHoleNG.AsEnumerable().Where(r => CommonMethod.GetUnitKeyDrillFile(r) == curUnit);
                foreach (DataRow row in holesNGInUnit)
                {
                    var x = CommonMethod.GetXCoordinate(row[colTbHoleNG.PosX].ToInt(), xMin, xMax, ratio, offsetX);
                    var y = CommonMethod.GetYCoordinate(row[colTbHoleNG.PosY].ToInt(), yMin, yMax, ratio, offsetY);
                    CommonMethod.DrawCircle(g, x, y, radiusHoleUnit * 1.5f, Color.Red);
                }
                if (!pointSelected.IsEmpty)
                {
                    var x = CommonMethod.GetXCoordinate(pointSelected.X, xMin, xMax, ratio, offsetX);
                    var y = CommonMethod.GetYCoordinate(pointSelected.Y, yMin, yMax, ratio, offsetY);
                    CommonMethod.DrawCircle(g, x, y, radiusHoleUnit * 1.5f, Color.Lime);
                }

            }
        }

        private void pbHoleImage_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
