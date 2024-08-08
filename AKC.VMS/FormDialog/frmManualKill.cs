using System;
using System.Windows.Forms;
using AKC.VMS.Common;
using System.Linq;

namespace AKC.VMS.FormDialog
{
    public partial class frmManualKill : FormBase
    {
        public string NotDefectCodeSelected { get; private set; } = "";
        public frmManualKill()
        {
            InitializeComponent();

            AllowMoveFormByControl(panelHeader, FormBorderStyle.Sizable);
        }

        private void frmSelectNotDefect_Load(object sender, EventArgs e)
        {
            
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnCloseForm_Click(object sender, EventArgs e)
        {

        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {

        }
    }
}
