using System;
using System.ComponentModel;
using System.Drawing;
using FontAwesome.Sharp;

namespace AKC.VMS.UICustom
{
    [ToolboxItem(true)]
    [DesignTimeVisible(true)]
    public class ToolStripMenuItemCustom : IconMenuItem, IIcon
    {
        private bool autoIconColor = false;
        public ToolStripMenuItemCustom() : base()
        {
            this.AutoIconColor = false;
            this.IconSize = 100;
            this.Height = 30;
        }

        public bool AutoIconColor
        {
            get => autoIconColor;
            set
            {
                autoIconColor = value;
                if (autoIconColor)
                {
                    this.IconColor = CommonUI.CurrentTheme == Theme.Dark ? DarkMode.IconColor : LightMode.IconColor;
                }
                else
                {
                    this.IconColor = Color.FromArgb(118, 176, 231);
                }

            }
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            IconChar iconChecked = IconChar.CheckCircle;
            if ((this.IconChar == IconChar.None && this.Checked) || (this.IconChar == iconChecked && !this.Checked))
            {
                this.IconChar = this.Checked ? iconChecked : IconChar.None;
                this.IconFont = IconFont.Regular;
            }
        }
    }
}
