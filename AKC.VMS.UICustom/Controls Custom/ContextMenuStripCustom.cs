using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AKC.VMS.UICustom
{
    [ToolboxItem(true)]
    [DesignTimeVisible(true)]
    public class ContextMenuStripCustom : ContextMenuStrip, ITheme
    {
        private Theme theme;
        private int itemHeight = 30;
        private Color iconColor;
        private int iconSize;
        private bool autoIconColor = true;
        private bool isUseThemeColor = false;
        public ContextMenuStripCustom() : base()
        {
            
        }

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
        public int ItemHeight
        {
            get => itemHeight;
            set
            {
                itemHeight = value;
                LoadItemsHeight(this.Items);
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
                }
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

        private void LoadItemsHeight(ToolStripItemCollection items)
        {
            //this.AutoSize = false;
            //this.Height = itemHeight;
            foreach (ToolStripItem item in items)
            {
                if (item is ToolStripMenuItem)
                {
                    LoadItemHeight((ToolStripMenuItem)item);
                }
            }
        }
        private void LoadItemHeight(ToolStripMenuItem item)
        {
            item.AutoSize = false;
            item.Height = itemHeight;

            item.DropDown.ItemAdded += DropDown_ItemAdded;
            item.TextChanged += MenuStripCustom_TextChanged;

            if (item.DropDownItems.Count > 0)
            {
                LoadItemsHeight(item.DropDownItems);
            }
        }
        private void MenuStripCustom_TextChanged(object sender, EventArgs e)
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
            if (e.Item is ToolStripMenuItem item)
            {
                LoadItemHeight(item);
                if (item.Width < 50) { item.Width = 200; }
            }
        }
        protected override void OnItemAdded(ToolStripItemEventArgs e)
        {
            base.OnItemAdded(e);
            //if (e.Item is ToolStripMenuItem item)
            //    LoadItemHeight(item);
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            LoadItemsHeight(this.Items);
            if (isUseThemeColor) this.Renderer = new MenuRenderer(theme);
        }

    }
}
