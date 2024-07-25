using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AKC.VMS.UICustom
{
    public class MenuRenderer : ToolStripProfessionalRenderer
    {
        //Fields
        private Color textColor;
        private Color textSelectedColor;
        private int arrowThickness = 2;
        private Theme theme;
        private bool isArrowRight;
        private bool isDrawBorder;
        //Constructor
        public MenuRenderer(Theme theme, bool isArrowRight = true, bool isDrawBorder = true)
            : base(new MenuColorTable(theme))
        {
            this.theme = theme;
            this.textColor = BaseColor.TextColor(theme);
            this.textSelectedColor = BaseColor.TextSelectedColor(theme);
            this.isArrowRight = isArrowRight;
            this.isDrawBorder = isDrawBorder;
        }

        //Overrides
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            base.OnRenderItemText(e);

            e.Item.ForeColor = e.Item.Selected ? textSelectedColor : textColor;
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            var graph = e.Graphics;
            Size arrowSize;
            if (isArrowRight)
            {
                arrowSize = new Size(5, 12);
            }
            else
            {
                arrowSize = new Size(7, 5);
            }
            Color arrowColor;
            if (e.Item.Selected)
            {
                arrowColor = BaseColor.ArrowSelectedColor(theme);
            }
            else
            {
                arrowColor = BaseColor.ArrowColor(theme);
            }
            var rect = new Rectangle(e.ArrowRectangle.Location.X, (e.ArrowRectangle.Height - arrowSize.Height) / 2,
                arrowSize.Width, arrowSize.Height);
            using (GraphicsPath path = new GraphicsPath())
            using (Pen pen = new Pen(arrowColor, arrowThickness))
            {
                graph.SmoothingMode = SmoothingMode.AntiAlias;
                if (isArrowRight)
                {
                    path.AddLine(rect.Left, rect.Top, rect.Right, rect.Top + rect.Height / 2);
                    path.AddLine(rect.Right, rect.Top + rect.Height / 2, rect.Left, rect.Top + rect.Height);
                }
                else
                {
                    path.AddLine(rect.Left, rect.Top, rect.Left + rect.Width / 2, rect.Bottom);
                    path.AddLine(rect.Left + rect.Width / 2, rect.Bottom, rect.Right, rect.Top);
                }
                graph.DrawPath(pen, path);
            }
        }
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (isDrawBorder)
            {
                base.OnRenderToolStripBorder(e);
            }
        }
    }
}
