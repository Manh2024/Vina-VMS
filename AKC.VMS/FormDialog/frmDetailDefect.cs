using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.FormDialog
{
    public partial class frmDetailDefect : FormBase
    {
        public frmDetailDefect()
        {            
            InitializeComponent();
            AllowMoveFormByControl(panelHeader, FormBorderStyle.Sizable);          
        }
        public void LoadData(DataTable data)
        {
           dgvDetailDefect.DataSource = data;
        }
        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
