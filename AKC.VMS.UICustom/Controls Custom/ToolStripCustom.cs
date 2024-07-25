using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AKC.VMS.UICustom
{
    [ToolboxItem(true)]
    [DesignTimeVisible(true)]
    public class ToolStripCustom : ToolStrip, ITheme
    {
        private Theme theme = Theme.Dark;
        private Color iconColor;
        private int iconSize;
        private bool autoIconColor = true;
        private bool isUseThemeColor = false;
        public ToolStripCustom() : base()
        {
            this.GripStyle = ToolStripGripStyle.Hidden;
            this.Padding = new Padding(10, 2, 2, 2);
            this.ImageScalingSize = new Size(25, 25);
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
                    this.BackColor = BaseColor.BackGroundMainColor(theme);
                    this.Renderer = new MenuRenderer(theme, false, false);
                }
            }
        }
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
        [Category("Custom")]
        public Color IconColor
        {
            get => iconColor;
            set
            {
                if (iconColor != value)
                {
                    iconColor = value;
                    foreach (var item in this.Items)
                    {
                        if (item is IIcon icon)
                        {
                            icon.IconColor = iconColor;
                        }
                    }
                }
            }
        }
        [Category("Custom")]
        public int IconSize
        {
            get => iconSize;
            set
            {
                if (iconSize != value)
                {
                    iconSize = value;
                    foreach (var item in this.Items)
                    {
                        if (item is IIcon icon)
                        {
                            icon.IconSize = iconSize;
                        }
                    }
                }
            }
        }
        [Category("Custom")]
        public bool AutoIconColor { get => autoIconColor; set => autoIconColor = value; }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (isUseThemeColor) this.Renderer = new MenuRenderer(theme, false, false);
        }
    }
}
