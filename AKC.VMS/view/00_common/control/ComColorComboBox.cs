using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.common.control
{
    public partial class ComColorComboBox : ComboBox
    {
        public ComColorComboBox()
        {
            this.DrawMode = DrawMode.OwnerDrawFixed;
            this.DropDownStyle = ComboBoxStyle.DropDownList;
            init();
        }

        private void init()
        {
            Type colorType = typeof(Color);
            this.Items.Add("");
            foreach (var colorName in colorType.GetProperties(BindingFlags.Static | BindingFlags.DeclaredOnly | BindingFlags.Public))
            {
                
                if(colorName.Name.Equals("Transparent") || colorName.Name.Equals("R")
                   || colorName.Name.Equals("G") || colorName.Name.Equals("B")
                   || colorName.Name.Equals("IsEmpty") || colorName.Name.Equals("IsNamedColor")
                   || colorName.Name.Equals("IsSystemColor") || colorName.Name.Equals("Name"))
                {
                    continue;
                }
                
                this.Items.Add(colorName.Name);
            }

            this.DrawMode = DrawMode.OwnerDrawFixed;
            this.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            base.OnDrawItem(e);

            if (e.Index >= 0)
            {
                Graphics g = e.Graphics;
                string n = this.Items[e.Index].ToString();
                Font f = this.Font;
                Rectangle rect = e.Bounds;

                if (!"".Equals(this.Items[e.Index].ToString()))
                {
                    Color c = Color.FromName(n);
                    Brush b = new SolidBrush(c);

                    g.FillRectangle(new SolidBrush(Color.Black), rect.X + 130, rect.Y, 70, rect.Height - 1);
                    g.FillRectangle(b, rect.X + 131, rect.Y + 1, 68, rect.Height - 3);
                }
            g.DrawString(n, f, Brushes.Black, rect.X, (int)(rect.Top + ((rect.Bottom - rect.Top - this.Font.Size) * 0.5)));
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
