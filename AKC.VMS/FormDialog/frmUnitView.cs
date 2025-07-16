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
    public partial class frmUnitView : FormBase
    {
        const int idxXMin = 0;
        const int idxXMax = 1;
        const int idxYMin = 2;
        const int idxYMax = 3;
        string stripName;
        string unitName;
        Dictionary<string, Dictionary<string, float[]>> areaPanel;
        Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel;
        DataTable tbHoleNG;
        DataRow rowSelected;
        public frmUnitView(Dictionary<string, Dictionary<string, float[]>> areaPanel, Dictionary<string, Dictionary<string, List<DataRow>>> holesPanel, string stripName, string unitName, DataTable tbHoleNG, DataRow rowSelected)
        {
            InitializeComponent();

            AllowMoveFormByControl(panelHeader, FormBorderStyle.Sizable);

            this.areaPanel = areaPanel;
            this.holesPanel = holesPanel;
            this.stripName = stripName;
            this.unitName = unitName;
            this.tbHoleNG = tbHoleNG;
            this.rowSelected = rowSelected;

            this.Resize += frm_SizeChanged;

            lbUnitNo.Text = "Unit No: " + unitName;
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

            if (holesPanel != null && holesPanel.TryGetValue(stripName, out Dictionary<string, List<DataRow>> strip)
                && strip.TryGetValue(unitName, out List<DataRow> listHoleUnit))
            {
                var radiusHoleUnit = 3f;
                var colTbHoleCSV = CommonData.ColsNameTable.TbHoleCSV;
                var colTbHoleNG = CommonData.ColsNameTable.TbHoleNG;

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
                    var x = CommonMethod.GetXCoordinate(row[colTbHoleCSV.X].ToInt(), xMin, xMax, ratio, offsetX);
                    var y = CommonMethod.GetYCoordinate(row[colTbHoleCSV.Y].ToInt(), yMin, yMax, ratio, offsetY);
                    CommonMethod.DrawCircle(g, x, y, radiusHoleUnit, Color.Gainsboro);
                }

                var holesNGInUnit = tbHoleNG.AsEnumerable().Where(r => CommonMethod.GetUnitKeyDrillFile(r) == unitName);
                foreach (DataRow row in holesNGInUnit)
                {
                    var x = CommonMethod.GetXCoordinate(row[colTbHoleNG.PosX].ToInt(), xMin, xMax, ratio, offsetX);
                    var y = CommonMethod.GetYCoordinate(row[colTbHoleNG.PosY].ToInt(), yMin, yMax, ratio, offsetY);
                    CommonMethod.DrawCircle(g, x, y, radiusHoleUnit * 1.5f, Color.Red);
                }
                if (rowSelected != null)
                {
                    var x = CommonMethod.GetXCoordinate(rowSelected[colTbHoleNG.PosX].ToFloat(), xMin, xMax, ratio, offsetX);
                    var y = CommonMethod.GetYCoordinate(rowSelected[colTbHoleNG.PosY].ToFloat(), yMin, yMax, ratio, offsetY);
                    CommonMethod.DrawCircle(g, x, y, radiusHoleUnit * 1.5f, Color.Lime);
                }

            }

        }


    }
}
