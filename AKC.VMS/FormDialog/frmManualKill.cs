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
    public partial class frmManualKill : FormBase
    {
        const int idxXMin = 0;
        const int idxXMax = 1;
        const int idxYMin = 2;
        const int idxYMax = 3;
        Dictionary<string, Dictionary<string, float[]>> areaPanel;
        ParamsValue param;
        Dictionary<string, RectangleF> dicRectUnits = new Dictionary<string, RectangleF>();
        public readonly DataTable tbUnitsManualKill;
        Rectangle rectSelected;
        Point pStart;

        readonly ColumnsTableName.ColumnsNameManualKill colsName = CommonData.ColsNameTable.TbManualKill;
        public frmManualKill(Dictionary<string, Dictionary<string, float[]>> areaPanel, ParamsValue param, DataTable tbUnitManualKill)
        {
            InitializeComponent();

            AllowMoveFormByControl(panelHeader, FormBorderStyle.Sizable);

            this.areaPanel = areaPanel;
            this.param = param;

            this.Resize += frm_SizeChanged;

            this.tbUnitsManualKill = tbUnitManualKill.Copy();
            if (this.tbUnitsManualKill == null )
            {
                this.tbUnitsManualKill = CommonMethod.GetTableFromColumnNameClass(colsName);
            }

            pbPanel.MouseDown += (o, e) =>
            {
                pStart = new Point(e.X, e.Y);
                SetRectSelected(e.X, e.Y);
            };
            pbPanel.MouseMove += (o, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    SetRectSelected(e.X, e.Y);
                    pbPanel.Invalidate();
                }
            };
            pbPanel.MouseUp += (o, e) =>
            {
                SetUnitsSelected();
                rectSelected = Rectangle.Empty;
                pbPanel.Invalidate();
            };
        }
        private string GetUnitKey(DataRow row)
        {
            return CommonMethod.GetUnitKey(row);
        }
        private void SetUnitsSelected()
        {
            foreach (var rectUnit in dicRectUnits)
            {
                if (rectUnit.Value.IntersectsWith(rectSelected))
                {
                    if (isExists(rectUnit.Key))
                    {
                        remove(rectUnit.Key);
                    }
                    else
                    {
                        add(rectUnit.Key);
                    }
                }
            }
        }
        private bool isExists(string unitKey)
        {
            return tbUnitsManualKill.AsEnumerable().Count(r => GetUnitKey(r) == unitKey) > 0;
        }
        private void remove(string unitKey)
        {
            var row = tbUnitsManualKill.AsEnumerable().First(r => GetUnitKey(r) == unitKey);
            tbUnitsManualKill.Rows.Remove(row);
        }
        private void add(string unitKey)
        {
            var row = tbUnitsManualKill.Rows.Add();
            row[colsName.LotNo] = param.LotID;
            row[colsName.PanelNo] = param.PanelNo;
            row[colsName.Tool] = param.Tool;
            row[colsName.JobId] = param.JobID;

            CommonMethod.GetUnitStripArrayXY(unitKey, out string stripX, out string stripY, out string unitX, out string unitY);
            row[colsName.StripArray_X] = stripX;
            row[colsName.StripArray_Y] = stripY;
            row[colsName.UnitArray_X] = unitX;
            row[colsName.UnitArray_Y] = unitY;
        }
        private void SetRectSelected(int x, int y)
        {
            rectSelected.X = Math.Min(pStart.X, x);
            rectSelected.Y = Math.Min(pStart.Y, y);
            rectSelected.Width = Math.Abs(pStart.X - x);
            rectSelected.Height = Math.Abs(pStart.Y - y);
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
            pbPanel.Invalidate();
        }
        private void btnCloseForm_Click_1(object sender, EventArgs e)
        {
            this.Close();
            DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //var result = DbMethod.UpdateUnitsManualKill(param, tbUnitManualKill);
            //if (result)
            //    DialogResult = DialogResult.OK;
            //else
            //{
            //    MessageBox.Show("Save failed!");
            //    DialogResult = DialogResult.None;
            //}
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }


        private void btnClearAll_Click(object sender, EventArgs e)
        {
            tbUnitsManualKill.Rows.Clear();
            pbPanel.Invalidate();
        }

        private void pbPanel_Paint(object sender, PaintEventArgs e)
        {
            var pic = (sender as PictureBox);
            var g = e.Graphics;
            if (areaPanel != null && areaPanel.Count > 0)
            {
                float xMin = areaPanel.Min(s => s.Value.Min(u => u.Value[idxXMin]));
                float xMax = areaPanel.Max(s => s.Value.Max(u => u.Value[idxXMax]));
                float yMin = areaPanel.Min(s => s.Value.Min(u => u.Value[idxYMin]));
                float yMax = areaPanel.Max(s => s.Value.Max(u => u.Value[idxYMax]));

                float ratio = CommonMethod.GetRatio(pic.Width, pic.Height, xMax, xMin, yMax, yMin);

                var offsetX = CommonMethod.GetOffset(pic.Width, xMax, xMin, ratio);
                var offsetY = CommonMethod.GetOffset(pic.Height, yMax, yMin, ratio);

                foreach (var areaStrip in areaPanel)
                    foreach (var areaUnit in areaStrip.Value)
                    {
                        var fUnit = areaUnit.Value;
                        var x = CommonMethod.GetXCoordinate(fUnit[idxXMin], xMin, xMax, ratio, offsetX);
                        var y = CommonMethod.GetYCoordinate(CommonData.FlipY ? fUnit[idxYMin] : fUnit[idxYMax], yMin, yMax, ratio, offsetY);
                        var w = (fUnit[idxXMax] - fUnit[idxXMin]) * ratio - 1;
                        var h = (fUnit[idxYMax] - fUnit[idxYMin]) * ratio - 1;
                        var rect = new RectangleF(x, y, w, h);

                        dicRectUnits[areaUnit.Key] = rect;

                        if (isExists(areaUnit.Key))
                        {
                            g.FillRectangle(Brushes.Yellow, rect);
                        }
                        else
                        {
                            g.FillRectangle(Brushes.White, rect);
                        }

                        var font = new Font("Segoe UI", rect.Width / 4, FontStyle.Bold, GraphicsUnit.Point);
                        var text = Regex.Replace(areaUnit.Key, @"^[^.]+\.[^.]+\.", "");
                        var size = g.MeasureString(text, font);
                        var xText = x + (rect.Width - size.Width) / 2;
                        var yText = y + (rect.Height - size.Height) / 2;

                        g.DrawString(text, font, Brushes.Black, xText, yText);
                    }
                if (!rectSelected.IsEmpty)
                {
                    using (Pen pen = new Pen(Color.Blue, 3))
                        g.DrawRectangle(pen, rectSelected);
                }
            }
        }


    }
}
