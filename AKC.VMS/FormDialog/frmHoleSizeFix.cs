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
using System.IO;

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
        Bitmap imgHole;
        ParamsValue curParam;
        Dictionary<string, Dictionary<string, float[]>> areaPanel;
        Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel;
        DataTable tbHoleNG;
        PointF pointSelected;
        DataTable tbSave;
        public frmHoleSizeFix(Dictionary<string, Dictionary<string, float[]>> areaPanel, Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel, DataTable tbHoleNG, ParamsValue curParam)
        {
            InitializeComponent();

            AllowMoveFormByControl(panelHeader, FormBorderStyle.Sizable);

            this.areaPanel = areaPanel;
            this.holesPanel = holesPanel;
            this.tbSave = tbHoleNG;
            this.tbHoleNG = tbHoleNG.Copy();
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

            string col = colTbHoles.TopSize;
            if (curParam.SubLayer == SubLayer.W)
            {
                col = colTbHoles.WaistSize;
            }
            else if (curParam.SubLayer == SubLayer.B)
            {
                col = colTbHoles.BottomSize;
            }
            lbDefectSize.Text = rowIndex[col].NullString();

            lbIndexInfo.Text = $"{index + 1} / {tbHoleNG.Rows.Count}";

            pointsDrawCircleOrigin.Clear();
            var imgFullPath = CommonMethod.GetImageFullPath(rowIndex, curParam);
            if (File.Exists(imgFullPath))
            {
                imgHole = new Bitmap(imgFullPath);
            }
            else
            {
                imgHole = null;
            }
            pbHoleImage.ImageLocation = imgFullPath;

            pbUnit.Invalidate();
            pbStrip.Invalidate();
            pbPanel.Invalidate();
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            curSelectedIndex++;
            if (curSelectedIndex >= tbHoleNG.Rows.Count)
            {
                //curSelectedIndex = 0;
                curSelectedIndex = tbHoleNG.Rows.Count - 1;
                return;
            }
            SelectHole(curSelectedIndex);
        }
        private void btnPrev_Click(object sender, EventArgs e)
        {
            curSelectedIndex--;
            if (curSelectedIndex < 0)
            {
                //curSelectedIndex = tbHoleNG.Rows.Count - 1;
                curSelectedIndex = 0;
                return;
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

            if (curStrip != null && holesPanel != null && holesPanel.TryGetValue(curStrip, out Dictionary<string, List<DataRow>> strip)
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
        private (float xc, float yc, float r)? FindCircleFrom3Points(PointF p1, PointF p2, PointF p3)
        {
            float x1 = p1.X, y1 = p1.Y;
            float x2 = p2.X, y2 = p2.Y;
            float x3 = p3.X, y3 = p3.Y;

            double a = x1 * (y2 - y3) - y1 * (x2 - x3) + x2 * y3 - x3 * y2;
            if (Math.Abs(a) < 1e-10)
                return null; // 3 điểm thẳng hàng

            float x1Sq = x1 * x1 + y1 * y1;
            float x2Sq = x2 * x2 + y2 * y2;
            float x3Sq = x3 * x3 + y3 * y3;

            float D = 2 * (x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2));

            float xc = (x1Sq * (y2 - y3) + x2Sq * (y3 - y1) + x3Sq * (y1 - y2)) / D;
            float yc = (x1Sq * (x3 - x2) + x2Sq * (x1 - x3) + x3Sq * (x2 - x1)) / D;

            float r = (float)Math.Sqrt((xc - x1) * (xc - x1) + (yc - y1) * (yc - y1));

            return (xc, yc, r);
        }
        private PointF C2W(float dispW, float dispH, float orgW, float orgH, PointF pC)
        {
            float ratio = CommonMethod.GetRatio(dispW, dispH, orgW, 0, orgH, 0, 1f);
            var offsetX = CommonMethod.GetOffset(dispW, orgW, 0, ratio);
            var offsetY = CommonMethod.GetOffset(dispH, orgH, 0, ratio);

            var x = (pC.X - offsetX) / ratio;
            var y = (pC.Y - offsetY) / ratio;
            return new PointF(x, y);
        }
        private PointF W2C(float dispW, float dispH, float orgW, float orgH, PointF pW)
        {
            float ratio = CommonMethod.GetRatio(dispW, dispH, orgW, 0, orgH, 0, 1f);
            var offsetX = CommonMethod.GetOffset(dispW, orgW, 0, ratio);
            var offsetY = CommonMethod.GetOffset(dispH, orgH, 0, ratio);

            var x = pW.X * ratio + offsetX;
            var y = pW.Y * ratio + offsetY;
            return new PointF(x, y);
        }
        List<PointF> pointsDrawCircleOrigin = new List<PointF>();
        private void pbHoleImage_MouseDown(object sender, MouseEventArgs e)
        {
            if (imgHole == null) return;
            if (pointsDrawCircleOrigin.Count >= 3)
            {
                pointsDrawCircleOrigin.Clear();
                pbHoleImage.Invalidate();
                return;
            }

            var pic = (sender as PictureBox);

            var pWSelected = C2W(pic.Width, pic.Height, imgHole.Width, imgHole.Height, new PointF(e.X, e.Y));
            pointsDrawCircleOrigin.Add(pWSelected);
            pbHoleImage.Invalidate();
        }
        float ratioPixel2Micro = 5f;
        float fixedRadius = 0f;


        private void pbHoleImage_Paint(object sender, PaintEventArgs e)
        {
            fixedRadius = 0f;
            if (imgHole == null || pointsDrawCircleOrigin.Count == 0) return;

            var pic = (sender as PictureBox);
            var g = e.Graphics;
            using (Pen pen = new Pen(Color.Yellow, 2f))
            {
                var pointsDrawCircleDisp = new List<PointF>();
                foreach (var point in pointsDrawCircleOrigin)
                {
                    var pointDisp = W2C(pic.Width, pic.Height, imgHole.Width, imgHole.Height, point);
                    pointsDrawCircleDisp.Add(pointDisp);
                    g.DrawEllipse(pen, pointDisp.X - 2f, pointDisp.Y - 2f, 4f, 4f);
                }
                if (pointsDrawCircleOrigin.Count == 3)
                {
                    var circleOrg = FindCircleFrom3Points(pointsDrawCircleOrigin[0], pointsDrawCircleOrigin[1], pointsDrawCircleOrigin[2]);
                    var circleDisp = FindCircleFrom3Points(pointsDrawCircleDisp[0], pointsDrawCircleDisp[1], pointsDrawCircleDisp[2]);
                    if (circleOrg != null && circleDisp != null)
                    {
                        g.DrawEllipse(pen, circleDisp.Value.xc - circleDisp.Value.r, circleDisp.Value.yc - circleDisp.Value.r, circleDisp.Value.r * 2, circleDisp.Value.r * 2);
                        g.DrawLine(pen, circleDisp.Value.xc - 5f, circleDisp.Value.yc, circleDisp.Value.xc + 5f, circleDisp.Value.yc);
                        g.DrawLine(pen, circleDisp.Value.xc, circleDisp.Value.yc - 5f, circleDisp.Value.xc, circleDisp.Value.yc + 5f);

                        fixedRadius = circleOrg.Value.r * ratioPixel2Micro;
                        g.DrawString($"Radius: {fixedRadius.ToString("F3")}", new Font("Segoe UI Semibold", 12, FontStyle.Bold), Brushes.Red, circleDisp.Value.xc - circleDisp.Value.r / 2f, circleDisp.Value.yc - circleDisp.Value.r / 2f);
                    }
                }
            }
        }



        private void btnFixHoleSize_Click(object sender, EventArgs e)
        {
            if (fixedRadius == 0f)
            {
                MessageBox.Show("Please select 3 points to fix hole size!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lbDefectSize.Text = fixedRadius.ToString("F3");
            var colTbHoles = CommonData.ColsNameTable.TbHoleNG;
            var rowIndex = tbHoleNG.Rows[curSelectedIndex];
            string col = colTbHoles.TopSize;
            if (curParam.SubLayer == SubLayer.W)
            {
                col = colTbHoles.WaistSize;
            }
            else if (curParam.SubLayer == SubLayer.B)
            {
                col = colTbHoles.BottomSize;
            }
            rowIndex[col] = fixedRadius.ToString("F3");
        }
        private void btnSaveAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to save?", "Warning", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                for (int i = 0; i < tbHoleNG.Rows.Count; i++)
                {
                    for (int j = 0; j < tbHoleNG.Columns.Count; j++)
                    {
                        tbSave.Rows[i][j] = tbHoleNG.Rows[i][j];
                    }
                }
                tbHoleNG.Clear();

                this.DialogResult = DialogResult.OK;
            }
        }
    }
}
