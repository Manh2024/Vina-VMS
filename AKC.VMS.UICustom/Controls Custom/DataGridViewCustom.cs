using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.UICustom
{
    public class DataGridViewCustom : DataGridView
    {
        private DataGridViewAutoSizeColumnMode columnAutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;

        public DataGridViewAutoSizeColumnMode ColumnAutoSizeMode 
        { 
            get => columnAutoSizeMode; 
            set
            {
                columnAutoSizeMode = value;
                foreach (DataGridViewColumn col in this.Columns)
                {
                    col.AutoSizeMode = value;
                }
            }
        }
        protected override void OnDataSourceChanged(EventArgs e)
        {
            base.OnDataSourceChanged(e);
            foreach (DataGridViewColumn col in this.Columns)
            {
                col.AutoSizeMode = columnAutoSizeMode;
            }
        }
        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            base.OnCellPainting(e);
            if (this.ReadOnly || e.RowIndex < 0) return;
            var cell = this.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (cell.ReadOnly)
            {
                cell.Style = this.RowTemplate.DefaultCellStyle;
            } 
            else
                cell.Style = styleAllowEdit;

        }
        DataGridViewCellStyle styleAllowEdit;
        public DataGridViewCustom()
        {
            //if (this.Visible)
            {
                SetStyle(ControlStyles.UserPaint, true);
                SetStyle(ControlStyles.AllPaintingInWmPaint, true);
                DoubleBuffered = true;

                this.AllowUserToAddRows = false;
                this.AllowUserToDeleteRows = false;
                this.AllowUserToResizeRows = false;

                this.BackgroundColor = DarkMode.BackGroundDesktop;
                this.BorderStyle = BorderStyle.None;

                this.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                this.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                this.EnableHeadersVisualStyles = false;
                //this.MultiSelect = false;
                //this.ReadOnly = true;

                this.RowHeadersVisible = false;
                this.RowTemplate.Height = 30;
                //this.RowTemplate.MinimumHeight = 30;
                this.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                DataGridViewCellStyle colHeaderStyle = new DataGridViewCellStyle
                {
                    //Alignment = DataGridViewContentAlignment.MiddleLeft,
                    BackColor = Color.FromArgb(20, 40, 53),
                    Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0))),
                    ForeColor = Color.Gainsboro,
                    SelectionBackColor = Color.FromArgb(20, 40, 53),
                    SelectionForeColor = Color.Gainsboro,
                    WrapMode = DataGridViewTriState.True,
                };
                this.ColumnHeadersDefaultCellStyle = colHeaderStyle;

                DataGridViewCellStyle rowCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.NotSet,
                    BackColor = DarkMode.BackGroundDesktop,
                    Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0))),
                    ForeColor = Color.Gainsboro,
                    SelectionBackColor = Color.DarkSlateBlue,
                    SelectionForeColor = Color.Gainsboro,
                    WrapMode = DataGridViewTriState.False
                };
                //this.RowsDefaultCellStyle = rowCellStyle;
                this.RowTemplate.DefaultCellStyle = rowCellStyle;

                styleAllowEdit = new DataGridViewCellStyle(rowCellStyle)
                {
                    Alignment = DataGridViewContentAlignment.NotSet,
                    //BackColor = Color.FromArgb(91, 60, 110),
                    BackColor = Color.FromArgb(73, 50, 90),
                    SelectionBackColor = Color.FromArgb(107, 78, 135)
                };
            }
        }
    }
}
