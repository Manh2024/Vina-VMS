using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.UICustom
{
    public partial class PagingLayout : UserControl
    {
        private int currentPageNo = 0;
        private int itemTotalCount = 0;

        private int pageViewCount = 5;
        private int pageItemCount = 20;

        public int CurrentPageNo { get => currentPageNo; set => currentPageNo = value; }

        public delegate void PageChangedEvent(int pageNo);
        public event PageChangedEvent pageChangedEvent;

        public PagingLayout()
        {
            init();
            pageChangedEvent += onChangedPage;
        }
        private void onChangedPage(int pageNo)
        {

        }

        private void init()
        {
            InitializeComponent();
        }

        public bool isFocusText
        {
            get => txtCurPage.Focused;
            set
            {
                try
                {
                    if (value)
                    {
                        txtCurPage.Focus();
                    }
                    else
                    {
                        this.Parent.Focus();
                    }
                }
                catch { }
            }
        }
        public void createPaging(int startPageNo, double itemTotalCount, double itemCountIn1Page)
        {
            int itemW = 30;
            int itemH = 28;
            pageViewCount = tsPagingArea.Width / itemW;
            this.itemTotalCount = (int)itemTotalCount;
            pageItemCount = (int)itemCountIn1Page;
            currentPageNo = startPageNo;
            tsPaging.Items.Clear();

            if (itemTotalCount > 0 && itemCountIn1Page > 0)
            {
                double pages = itemTotalCount / itemCountIn1Page;
                int pageTotalCount = (int)Math.Ceiling(pages);

                if (currentPageNo > pageTotalCount)
                {
                    currentPageNo = pageTotalCount;
                }

                double pageViewIdx = (double)startPageNo / (double)pageViewCount;
                int pageIdx = (int)Math.Ceiling(pageViewIdx);

                {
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
                            pagingItem.Width = itemW;
                            pagingItem.Height = itemH;
                            pagingItem.Text = i.ToString();
                            pagingItem.ForeColor = Color.White;

                            pagingItem.Click += ToolStripButtonClick;

                            if (i == startPageNo)
                            {
                                pagingItem.Checked = true;
                            }

                            tsPaging.Items.Add(pagingItem);
                            tsPaging.Width += pagingItem.Width;
                        }
                    }
                    double location_width = (tsPagingArea.Width * 0.5) - (tsPaging.Width * 0.5);
                    tsPaging.Location = new Point((int)location_width, tsPaging.Location.Y);
                }
                pageChangedEvent(currentPageNo);
            }
            else
            {
                currentPageNo = 0;
            }
            lbTotalPage.Text = "/ " + getPageTotalCount().ToString();
            txtCurPage.Text = currentPageNo.ToString();
        }
        public int getPageTotalCount()
        {
            if (itemTotalCount <= 0 || pageItemCount <= 0)
            {
                return 0;
            }

            double pages = (double)itemTotalCount / (double)pageItemCount;
            int pageTotalCount = (int)Math.Ceiling(pages);

            return pageTotalCount;
        }

        private void ToolStripButtonClick(object sender, EventArgs e)
        {
            ToolStripButton toolStripButton = (sender as ToolStripButton);

            currentPageNo = int.Parse(toolStripButton.Text);
            txtCurPage.Text = currentPageNo.ToString();
            if (toolStripButton.Checked)
            {
                return;
            }
            pageChangedEvent(currentPageNo);

            foreach (var items in tsPaging.Items)
            {

                if (items.GetType() == typeof(ToolStripButton))
                {
                    ToolStripButton tsbtn = items as ToolStripButton;

                    if (toolStripButton == tsbtn)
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
        /// <summary>
        /// chuyển page hiện tại sang page của item
        /// </summary>
        /// <param name="index"></param>
        /// <returns>page chứa item</returns>
        public int SelectItem(int index)
        {
            if (itemTotalCount < 1) { return 1; }
            var pageNo = index / this.pageItemCount + 1;
            if (pageNo != currentPageNo)
                pageSelect(pageNo);
            return pageNo;
        }
        private void pageSelect(int pageNo)
        {
            int pageTotalCount = getPageTotalCount();

            if (pageNo > pageTotalCount || pageNo < 1)
            {
                return;
            }

            double currentPageIdx = (double)currentPageNo / (double)pageViewCount;
            int currentIdx = (int)Math.Ceiling(currentPageIdx);

            double nextPageIdx = (double)pageNo / (double)pageViewCount;
            int nextIdx = (int)Math.Ceiling(nextPageIdx);

            if (currentIdx != nextIdx)
            {
                createPaging(pageNo, itemTotalCount, pageItemCount);
            }
            else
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
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            int nextPageNo = currentPageNo + 1;
            pageSelect(nextPageNo);
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            int prePageNo = currentPageNo - 1;
            pageSelect(prePageNo);
        }


        private void btnFirst_Click(object sender, EventArgs e)
        {
            int pageNo = 1;
            pageSelect(pageNo);
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            int pageNo = getPageTotalCount();
            pageSelect(pageNo);
        }

        private void txtCurPage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TextBox textBox = sender as TextBox;
                if (!int.TryParse(textBox.Text, out int pageNo) || pageNo < 1)
                {
                    pageNo = 1;
                }
                int pageTotalCount = getPageTotalCount();

                if (pageNo > pageTotalCount)
                {
                    pageNo = pageTotalCount;
                }

                double currentPageIdx = (double)currentPageNo / (double)pageViewCount;
                int currentIdx = (int)Math.Ceiling(currentPageIdx);

                double nextPageIdx = (double)pageNo / (double)pageViewCount;
                int nextIdx = (int)Math.Ceiling(nextPageIdx);

                if (currentIdx != nextIdx)
                {
                    createPaging(pageNo, itemTotalCount, pageItemCount);
                }
                else
                {
                    pageSelect(pageNo);
                }
                isFocusText = false;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                txtCurPage.Text = currentPageNo.ToString();
                isFocusText = false;
            }
        }
        private bool IsNumber(string curentText, char charPress, bool integerOnly, bool allowMinus, int selectionStart, int selectionLength)
        {
            if (selectionLength > 0)
            {
                curentText = curentText.Remove(selectionStart, selectionLength);
            }
            if ((!char.IsControl(charPress) && !char.IsDigit(charPress) && charPress != '.' && charPress != '-')
                || (!allowMinus && charPress == '-')
                || (integerOnly && charPress == '.')
                || (charPress == '-' && (selectionStart != 0 || curentText.IndexOf('-') > -1))
                || (charPress == '.' && curentText.IndexOf('.') > -1)
               )
            {
                return false;
            }
            return true;
        }

        private void txtCurPage_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            e.Handled = !IsNumber(textBox.Text, e.KeyChar, true, false, textBox.SelectionStart, textBox.SelectionLength);
        }

        private void btn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
            }
        }

        private void btnFirst_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.IsInputKey = true;
            }
        }
    }
}
