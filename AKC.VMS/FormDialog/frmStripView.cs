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

namespace AKC.VMS.FormDialog
{
    public partial class frmStripView : FormBase
    {
        const int idxXMin = 0;
        const int idxXMax = 1;
        const int idxYMin = 2;
        const int idxYMax = 3;
        string unitName;
        string stripName;
        Dictionary<string, Dictionary<string, float[]>> areaPanel;
        Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel;
        DataTable tbHoleNG;
        DataRow rowSelected;
        public frmStripView(Dictionary<string, Dictionary<string, float[]>> areaPanel, Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel, string stripName, string unitName, DataTable tbHoleNG, DataRow rowSelected)
        {
            InitializeComponent();

            AllowMoveFormByControl(panelHeader, FormBorderStyle.Sizable);

            this.areaPanel = areaPanel;
            this.holesPanel = holesPanel;
            this.unitName = unitName;
            this.stripName = stripName;
            this.tbHoleNG = tbHoleNG;
            this.rowSelected = rowSelected;

            this.Resize += frm_SizeChanged;

            lbStripNo.Text = "Strip No: " + stripName;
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
            pbView.Invalidate();
        }
        private void btnCloseForm_Click_1(object sender, EventArgs e)
        {
            this.Close();
            DialogResult = DialogResult.Cancel;
        }
        private void pbView_Paint(object sender, PaintEventArgs e)
        {
            var pic = (sender as PictureBox);
            var g = e.Graphics;

            if (holesPanel != null && holesPanel.TryGetValue(stripName, out Dictionary<string, List<DataRow>> strip))
            {
                var radiusHoleStrip = 1f;
                var colTbHoleCSV = CommonData.ColsNameTable.TbHoleCSV;
                var colTbHoleNG = CommonData.ColsNameTable.TbHoleNG;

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
                        var x = CommonMethod.GetXCoordinate(row[colTbHoleCSV.X].ToInt(), xMin, xMax, ratio, offsetX);
                        var y = CommonMethod.GetYCoordinate(row[colTbHoleCSV.Y].ToInt(), yMin, yMax, ratio, offsetY);
                        CommonMethod.DrawCircle(g, x, y, radiusHoleStrip, Color.Gainsboro);
                    }
                var holesNGInStrip = tbHoleNG.AsEnumerable().Where(r => CommonMethod.GetStripKey(r) == stripName);
                foreach (DataRow row in holesNGInStrip)
                {
                    var x = CommonMethod.GetXCoordinate(row[colTbHoleNG.PosX].ToInt(), xMin, xMax, ratio, offsetX);
                    var y = CommonMethod.GetYCoordinate(row[colTbHoleNG.PosY].ToInt(), yMin, yMax, ratio, offsetY);
                    CommonMethod.DrawCircle(g, x, y, radiusHoleStrip * 3, Color.Red);
                }
                //draw border unit selected
                if (s.TryGetValue(unitName, out var curUnitArea))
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
                if (rowSelected != null)
                {
                    var x = CommonMethod.GetXCoordinate(rowSelected[colTbHoleNG.PosX].ToFloat(), xMin, xMax, ratio, offsetX);
                    var y = CommonMethod.GetYCoordinate(rowSelected[colTbHoleNG.PosY].ToFloat(), yMin, yMax, ratio, offsetY);
                    CommonMethod.DrawCircle(g, x, y, radiusHoleStrip * 3, Color.Lime);
                }
            }
        }


    }
}
