using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AKC.VMS.UICustom
{
    [ToolboxItem(true)]
    [DesignTimeVisible(true)]
    public class MenuStripCustom : MenuStrip, ITheme
    {
        private Theme theme = Theme.Dark;
        private int itemHeight = 30;
        private Color iconColor;
        private int iconSize;
        private bool autoIconColor = true;
        private bool isUseThemeColor = false;
        public MenuStripCustom() : base()
        {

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
                    this.Renderer = new MenuRenderer(value);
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
        public int ItemHeight
        {
            get => itemHeight;
            set
            {
                itemHeight = value;
                LoadItemHeight(this.Items);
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
                    //foreach (ToolStripItem item in this.Items)
                    //{
                    //    if (item is IIcon icon)
                    //    {
                    //        icon.IconColor = iconColor;
                    //    }
                    //}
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
                    //foreach (ToolStripItem item in this.Items)
                    //{
                    //    if (item is IIcon icon)
                    //    {
                    //        icon.IconSize = iconSize;
                    //    }
                    //}
                }
            }
        }
        [Category("Custom")]
        public bool AutoIconColor { get => autoIconColor; set => autoIconColor = value; }

        private void LoadItemHeight(ToolStripItemCollection items)
        {
            this.AutoSize = false;
            this.Height = itemHeight;
            foreach (ToolStripItem item in items)
            {
                if (item is ToolStripMenuItem)
                {
                    item.AutoSize = false;
                    item.Height = itemHeight;

                    ((ToolStripMenuItem)item).DropDown.ItemAdded += DropDown_ItemAdded;
                    ((ToolStripMenuItem)item).TextChanged += ToolStripMenuItem_TextChanged;

                    if (((ToolStripMenuItem)item).DropDownItems.Count > 0)
                    {
                        LoadItemHeight(((ToolStripMenuItem)item).DropDownItems);
                    }
                }
            }
        }

        private void ToolStripMenuItem_TextChanged(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item)
            {
                item.AutoSize = true;
                item.AutoSize = false;
                item.Height = itemHeight;
            }
        }

        private void DropDown_ItemAdded(object sender, ToolStripItemEventArgs e)
        {
            var item = e.Item;
            item.AutoSize = false;
            item.Height = itemHeight;
            if (item.Width < 50) { item.Width = 200; }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            LoadItemHeight(this.Items);
            if (isUseThemeColor) this.Renderer = new MenuRenderer(theme);
        }

    }
}
