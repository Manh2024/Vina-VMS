using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.view.common.control
{
    class ComNonUpdateCombo : System.Windows.Forms.ComboBox
    {
        public ComNonUpdateCombo()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawFixed;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            base.OnDrawItem(e);
            Color textColor = e.ForeColor;

            if ((e.State & DrawItemState.Focus) != DrawItemState.Focus)
                e.DrawBackground();
            else
                textColor = Color.Black;

            e.DrawFocusRectangle();

            var index = e.Index;
            if (index < 0 || index >= Items.Count) return;
            var item = Items[index];
            var itemType = item.GetType();
            if (itemType == typeof(System.Data.DataRowView))
            {
                item = ((DataRowView)item)[DisplayMember].ToString();
            }
            else if (itemType.Name.IndexOf("<>f__AnonymousType") >= 0)
            {
                item = item.GetType().GetProperty(DisplayMember).GetValue(item, null).ToString();
            }
            string text = (item == null) ? "" : item.ToString();
            using (var brush = new SolidBrush(textColor))
            {
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                e.Graphics.DrawString(text, e.Font, brush, e.Bounds);
            }
        }

        public void BindMembers(string displayMember, string valueMember)
        {

            DisplayMember = displayMember; // 보이는 값
            ValueMember = valueMember; // 안보이는 값
        }

        public void BindDataTable(DataTable dataSource, string displayMember, string valueMember)
        {
            BindMembers(displayMember, valueMember);
            DataSource = dataSource;
        }

        public void BindObject(Object dataSource, string displayMember, string valueMember)
        {
            BindMembers(displayMember, valueMember);
            DataSource = dataSource;
        }
    }
}
