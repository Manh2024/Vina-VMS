using System;

using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.ComponentModel;
using FontAwesome.Sharp;

namespace AKC.VMS.UICustom
{
    [ToolboxItem(true)]
    [DesignTimeVisible(true)]
    public class ButtonCustom : IconButton, ITheme
    {
        //Fields
        private int borderSize = 1;
        private int borderRadius = 10;
        private Color borderColor;
        private bool autoIconColor = false;
        private bool isUseThemeColor = false;
        private Theme theme = Theme.Dark;
        private bool hideText = false;
        private bool checkedd = false;

        public delegate void CheckedChangeEvent(object sender, EventArgs e);
        public event CheckedChangeEvent CheckedChanged;

        protected virtual void OncheckedChange(object sender, EventArgs e)
        {

        }
        //Properties
        [Browsable(true)]
        [Category("Custom")]
        public int BorderSize
        {
            get { return borderSize; }
            set
            {
                borderSize = value;
                this.Invalidate();
            }
        }

        [Category("Custom")]
        public int BorderRadius
        {
            get { return borderRadius; }
            set
            {
                borderRadius = value;
                this.Invalidate();
            }
        }
        public new string Text
        {
            get => textSave;
            set
            {
                base.Text = value;
                if (!hideText)
                    textSave = value;
            }
        }
        [Category("Custom")]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }

        [Category("Custom")]
        public Color BackgroundColor
        {
            get { return this.BackColor; }
            set { this.BackColor = value; }
        }

        [Category("Custom")]
        public Color TextColor
        {
            get { return this.ForeColor; }
            set { this.ForeColor = value; }
        }
        [Category("Custom")]
        public Theme Theme
        {
            get => theme;
            set
            {
                theme = value;
                if (isUseThemeColor)
                {
                    this.ForeColor = BaseColor.TextColor(value);
                    this.BackColor = BaseColor.BackGroundButtonColor(value);
                    this.BorderColor = BaseColor.BorderColor(value);
                }
                if (autoIconColor) this.IconColor = BaseColor.IconColor(value);
            }
        }
        [Category("Custom")]
        public bool AutoIconColor { get => autoIconColor; set => autoIconColor = value; }
        [Category("Custom")]
        public bool IsUseThemeColor 
        { 
            get => isUseThemeColor; 
            set 
            {
                isUseThemeColor = value;
                if (value)
                {
                    Theme = theme;
                }
            } 
        }
        private string textSave;
        [Browsable(false)]
        //[EditorBrowsable(EditorBrowsableState.Never)]
        //[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HideText 
        { 
            get => hideText; 
            set 
            { 
                hideText = value;
                this.Text = value ? "" : textSave;
            } 
        }

        public bool Checked 
        { 
            get => checkedd; 
            set 
            {
                if (checkedd != value)
                {
                    checkedd = value;
                    CheckedChanged.Invoke(this, EventArgs.Empty);
                }
            } 
        }

        //Constructor
        public ButtonCustom()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.FlatAppearance.BorderColor = Color.DarkSlateBlue;
            this.FlatAppearance.MouseOverBackColor = Color.DarkSlateBlue;
            this.FlatAppearance.MouseDownBackColor = Color.SlateBlue;
            this.BackColor = Color.FromArgb(50, 45, 70);
            this.ForeColor = Color.Gainsboro;
            this.BorderColor = Color.FromArgb(83, 61, 158);
            this.Theme = Theme.Dark;
            this.Size = new Size(110, 40);

            //this.ImageAlign = ContentAlignment.MiddleLeft;
            //this.TextAlign = ContentAlignment.MiddleCenter;
            //this.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.IconSize = 25;

            //this.Font = new Font("Segoe UI", 10);

            this.Resize += new EventHandler(Button_Resize);
            this.CheckedChanged += OncheckedChange;
        }

        //Methods
        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }
        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
           

            Rectangle rectSurface = this.ClientRectangle;
            Rectangle rectBorder = Rectangle.Inflate(rectSurface, -borderSize, -borderSize);
            int smoothSize = 2;
            if (borderSize > 0)
                smoothSize = borderSize;

            if (borderRadius > 2) //Rounded button
            {
                using (GraphicsPath pathSurface = GetFigurePath(rectSurface, borderRadius))
                using (GraphicsPath pathBorder = GetFigurePath(rectBorder, borderRadius - borderSize))
                using (Pen penSurface = new Pen(this.Parent.BackColor, smoothSize))
                using (Pen penBorder = new Pen(borderColor, borderSize))
                {
                    pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    //Button surface
                    this.Region = new Region(pathSurface);
                    //Draw surface border for HD result
                    pevent.Graphics.DrawPath(penSurface, pathSurface);

                    //Button border                    
                    if (borderSize >= 1)
                        //Draw control border
                        pevent.Graphics.DrawPath(penBorder, pathBorder);
                }
            }
            else //Normal button
            {
                pevent.Graphics.SmoothingMode = SmoothingMode.None;
                //Button surface
                this.Region = new Region(rectSurface);
                //Button border
                if (borderSize >= 1)
                {
                    using (Pen penBorder = new Pen(borderColor, borderSize))
                    {
                        penBorder.Alignment = PenAlignment.Inset;
                        pevent.Graphics.DrawRectangle(penBorder, 0, 0, this.Width - 1, this.Height - 1);
                    }
                }
            }
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            //this.Parent.BackColorChanged += new EventHandler(Container_BackColorChanged);
        }

        private void Container_BackColorChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }
        private void Button_Resize(object sender, EventArgs e)
        {
            if (borderRadius > this.Height)
                borderRadius = this.Height;
        }
    }
}
