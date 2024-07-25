using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.UICustom.Controls_Custom
{
    public class PanelGradient : Panel
    {
        private Color gradientColor1 = Color.FromArgb(23, 21, 32);
        private Color gradientColor2 = Color.FromArgb(45, 40, 60);
        private float gradientAngle = 90;
        private Color borderColor = Color.FromArgb(83, 61, 158);
        private bool drawBorderColor = false;
        public Color GradientColor1 { get => gradientColor1; set { if (value != gradientColor1) gradientColor1 = value; Invalidate(); } }
        public Color GradientColor2 { get => gradientColor2; set { if (value != gradientColor2) gradientColor2 = value; Invalidate(); } }
        public float GradientAngle { get => gradientAngle; set { if (value != gradientAngle) gradientAngle = value; Invalidate(); } }

        public Color BorderColor { get => borderColor; set => borderColor = value; }
        public bool DrawBorderColor { get => drawBorderColor; set => drawBorderColor = value; }

        public PanelGradient()
        {
            // Đặt màu gradient mặc định
            //GradientColor1 = Color.Blue;
            //GradientColor2 = Color.LightBlue;
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Tạo một LinearGradientBrush để vẽ gradient
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, GradientColor1, GradientColor2, GradientAngle))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
            if (drawBorderColor)
            {
                using (Pen pen = new Pen(borderColor))
                    e.Graphics.DrawRectangle(pen, new Rectangle(0,0,ClientSize.Width - 1, ClientSize.Height - 1));
            }
        }
    }
}
