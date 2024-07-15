using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.common.control
{
    public partial class ComPagingLayout : UserControl
    {
        private int currentPageNo = 0;
        private int itemTotalCount = 0;

        private int pageViewCount = 5;
        private int pageItemCount = 20;

        public delegate void PageChangeEvent(int pageNo);
        public event PageChangeEvent pageChangeEvent;

        public ComPagingLayout()
        {
            init();
        }

        public ComPagingLayout(Control parents)
        {
            init();
            this.Location = new Point((int)((parents.Size.Width * 0.5) - (this.Size.Width * 0.5))
                                                , (int)((parents.Size.Height * 0.5) - (this.Size.Height * 0.5)));

        }

        private void init()
        {
            InitializeComponent();
            ListPagingRenderer pagingStyle = new ListPagingRenderer();

            pagingStyle.DefaultBackColor = panel1.BackColor;
            pagingStyle.DefaultFontColor = Color.White;

            pagingStyle.SelectedBackColor = Color.Black;
            pagingStyle.SelectedFontColor = Color.White;


            tsPaging.Renderer = pagingStyle;
        }

        public void createPaging(int paramPageNo ,double paramItemTotalCount,double paramPageItemCount)
        {

            if (paramItemTotalCount <= 0)
            {
                return;
            }

            if(paramPageItemCount <= 0)
            {
                return;
            }

            double pages = paramItemTotalCount / paramPageItemCount;
            int pageTotalCount = (int)Math.Ceiling(pages);

            double pageViewIdx = (double)paramPageNo / (double)pageViewCount;
            int pageIdx = (int)Math.Ceiling(pageViewIdx);

            double currentPageViewIdx = (double)currentPageNo / (double)pageViewCount;
            int currentIdx = (int)Math.Ceiling(currentPageViewIdx);

            if(pageIdx != currentIdx)
            {
                tsPaging.Items.Clear();
                tsPaging.Width = 0;

                int drawStartNo = ((pageIdx - 1) * pageViewCount) + 1;

                for (int i = drawStartNo; i < drawStartNo + pageViewCount; i++)
                {
                    if (i > pageTotalCount)
                    {
                        break;
                    }
                    else
                    {
                        ToolStripButton pagingItem = new ToolStripButton();
                        pagingItem.AutoSize = false;
                        pagingItem.Width = 35;
                        pagingItem.Height = 32;
                        pagingItem.Text = i.ToString();
                        pagingItem.ForeColor = Color.White;

                        pagingItem.Click += ToolStripButtonClick;

                        if (i == paramPageNo)
                        {
                            pagingItem.Checked = true;
                        }

                        tsPaging.Items.Add(pagingItem);
                        tsPaging.Width = tsPaging.Width + pagingItem.Width;
                    }
                }
                double location_width = (tsPagingArea.Width * 0.5) - (tsPaging.Width * 0.5);
                tsPaging.Location = new Point((int)location_width, tsPaging.Location.Y);
            }
            else
            {
                foreach (var items in tsPaging.Items)
                {

                    if (items.GetType() == typeof(ToolStripButton))
                    {
                        ToolStripButton tsbtn = items as ToolStripButton;

                        if (int.Parse(tsbtn.Text) == paramPageNo)
                        {
                            tsbtn.Checked = true;
                        }
                        else
                        {
                            tsbtn.Checked = false;
                        }
                    }
                }
            }

            itemTotalCount = (int)paramItemTotalCount;
            pageItemCount = (int)paramPageItemCount;
            currentPageNo = paramPageNo;
        }

        public int getPageNo()
        {
            return currentPageNo;
        }

        public int getPageViewCount()
        {
            return pageViewCount;
        }

        public int getPageTotalCount()
        {
            if (itemTotalCount <= 0)
            {
                return -1;
            }

            if (pageItemCount <= 0)
            {
                return -1;
            }

            double pages = (double)itemTotalCount / (double)pageItemCount;
            int pageTotalCount = (int)Math.Ceiling(pages);

            return pageTotalCount;
        }

        private void ToolStripButtonClick(object sender, EventArgs e)
        {
            ToolStripButton toolStripButton = (sender as ToolStripButton);

            if (toolStripButton.Checked)
            {
                return;
            }

            pageChangeEvent(int.Parse(toolStripButton.Text));
            
            foreach (var items in tsPaging.Items)
            {

                if (items.GetType() == typeof(ToolStripButton))
                {
                    ToolStripButton tsbtn = items as ToolStripButton;

                    if (int.Parse(tsbtn.Text) == currentPageNo)
                    {
                        tsbtn.Checked = true;
                    }
                    else
                    {
                        tsbtn.Checked = false;
                    }
                }
            }
        }


        private class ListPagingRenderer : ToolStripProfessionalRenderer
        {
            private Brush brsDefaultBackColor;
            private Brush brsSelectedBackColor;

            private Color _defaultBackColor = Color.White;
            private Color _defaultFontColor = Color.Black;

            private Color _selectedBackColor = Color.Black;
            private Color _selectedFontColor = Color.White;


            public Color DefaultBackColor
            {
                get { return _defaultBackColor; }
                set { _defaultBackColor = value; }
            }

            public Color DefaultFontColor
            {
                get { return _defaultFontColor; }
                set { _defaultFontColor = value; }
            }

            public Color SelectedBackColor
            {
                get { return _selectedBackColor; }
                set { _selectedBackColor = value; }
            }


            public Color SelectedFontColor
            {
                get { return _selectedFontColor; }
                set { _selectedFontColor = value; }
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                if (e.ToolStrip.GetType() == typeof(ToolStrip))
                {
                    // skip render border
                    e.Graphics.DrawLine(new Pen(_defaultBackColor, 4), new Point(e.ToolStrip.Width, 0), new Point(e.ToolStrip.Width, e.ToolStrip.Height));
                }
                else
                {
                    // do render border
                    base.OnRenderToolStripBorder(e);
                }
            }

            protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
            {
                var btn = e.Item as ToolStripButton;

                brsDefaultBackColor = new SolidBrush(_defaultBackColor);

                brsSelectedBackColor = new SolidBrush(_selectedBackColor);

                if (e.Item.Selected == true || (e.Item as ToolStripButton).Checked)
                {
                    Rectangle bounds = new Rectangle(Point.Empty, e.Item.Size);
                    e.Graphics.FillRectangle(brsSelectedBackColor, bounds);
                }
                else if (!(e.Item as ToolStripButton).Checked)
                {
                    Rectangle bounds = new Rectangle(Point.Empty, e.Item.Size);
                    e.Graphics.FillRectangle(brsDefaultBackColor, bounds);
                }

                else base.OnRenderButtonBackground(e);
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                // Here set e.TextFont, e.TextColor and so on, For example:
                if (e.Item.Selected || (e.Item as ToolStripButton).Checked)
                {
                    e.TextColor = _selectedFontColor;
                }
                else
                {
                    e.TextColor = _defaultFontColor;
                }
                base.OnRenderItemText(e);
            }


        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            int nextPageNo = currentPageNo + 1;

            int pageTotalCount = getPageTotalCount();

            if (nextPageNo > pageTotalCount)
            {
                return;
            }

            double currentPageIdx = (double)currentPageNo / (double)pageViewCount;
            int currentIdx = (int)Math.Ceiling(currentPageIdx);

            double nextPageIdx = (double)nextPageNo / (double)pageViewCount;
            int nextIdx = (int)Math.Ceiling(nextPageIdx);

            if (currentIdx != nextIdx)
            {
                createPaging(nextPageNo, itemTotalCount , pageItemCount);
                pageChangeEvent(nextPageNo);
            }
            else
            {
                pageSelect(nextPageNo);
            }

        }

        private void btnPrev_Click(object sender, EventArgs e)
        {

            int prePageNo = currentPageNo-1;

            if (prePageNo < 1)
            {
                return;
            }

            double currentPageIdx = (double)currentPageNo / (double)pageViewCount;
            int currentIdx = (int)Math.Ceiling(currentPageIdx);

            double prevPageIdx = (double)prePageNo / (double)pageViewCount;
            int prevIdx = (int)Math.Ceiling(prevPageIdx);

            if (currentIdx != prevIdx)
            {
                createPaging(prePageNo, itemTotalCount, pageItemCount);

                pageChangeEvent(prePageNo);
            }
            else
            {
                pageSelect(prePageNo);
            }
        }

        public void PagePrev()
        {
            btnPrev.PerformClick();
        }

        public void PageNext()
        {
            btnNext.PerformClick();
        }

        private void pageSelect(int pageNo)
        {
            ToolStripButton result = null;
            foreach (var pageItems in tsPaging.Items)
            {
                if (pageItems.GetType() == typeof(ToolStripButton))
                {
                    ToolStripButton tsbtn = pageItems as ToolStripButton;

                    if (int.Parse(tsbtn.Text) == pageNo)
                    {
                        result = tsbtn;
                        break;
                    }
                }
            }
            if (result == null)
            {
                return;
            }

            ToolStripButtonClick(result, null);
        }

        public void Clear()
        {
            currentPageNo = 0;
            itemTotalCount = 0;

            pageViewCount = 5;
            pageItemCount = 20;

            tsPaging.Items.Clear();
            tsPaging.Width = 0;
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            int nextPageNo = 1;

            int pageTotalCount = getPageTotalCount();

            if (nextPageNo > pageTotalCount)
            {
                return;
            }

            double currentPageIdx = (double)currentPageNo / (double)pageViewCount;
            int currentIdx = (int)Math.Ceiling(currentPageIdx);

            double nextPageIdx = (double)nextPageNo / (double)pageViewCount;
            int nextIdx = (int)Math.Ceiling(nextPageIdx);

            if (currentIdx != nextIdx)
            {
                createPaging(nextPageNo, itemTotalCount, pageItemCount);
                pageChangeEvent(nextPageNo);
            }
            else
            {
                pageSelect(nextPageNo);
            }
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            int nextPageNo = getPageTotalCount();

            int pageTotalCount = getPageTotalCount();

            if (nextPageNo > pageTotalCount)
            {
                return;
            }

            double currentPageIdx = (double)currentPageNo / (double)pageViewCount;
            int currentIdx = (int)Math.Ceiling(currentPageIdx);

            double nextPageIdx = (double)nextPageNo / (double)pageViewCount;
            int nextIdx = (int)Math.Ceiling(nextPageIdx);

            if (currentIdx != nextIdx)
            {
                createPaging(nextPageNo, itemTotalCount, pageItemCount);
                pageChangeEvent(nextPageNo);
            }
            else
            {
                pageSelect(nextPageNo);
            }
        }
    }
}
