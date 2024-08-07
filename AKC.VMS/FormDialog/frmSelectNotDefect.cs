using AKC.VMS.UICustom;
using AKC.VMS.FormView;
using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Windows.Forms;
using AKC.VMS.Common;
using AKC.VMS.UserControls;
using AKC.VMS.Common.DataBase;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using System.Reflection.Emit;
using System.Linq;
using System.Reflection;

namespace AKC.VMS.FormDialog
{
    public partial class frmSelectNotDefect : FormBase
    {
        public string DefectCodeSelected { get; private set; } = "";
        public frmSelectNotDefect()
        {
            InitializeComponent();

            AllowMoveFormByControl(panelHeader, FormBorderStyle.FixedSingle);
            this.Shown += FrmSelectNotDefect_Shown;
        }

        private void FrmSelectNotDefect_Shown(object sender, EventArgs e)
        {
            dgvNotDefectList.Focus();
        }

        private void frmSelectNotDefect_Load(object sender, EventArgs e)
        {
            var list = CommonData.DefectCodes.Where(d => d.DefectType == DefectType.NotDefect && d.DefectUse).ToArray();
            dgvNotDefectList.Columns.Add("Code", "Code");
            dgvNotDefectList.Columns.Add("ClassficationID", "Classfication ID");
            dgvNotDefectList.Columns.Add("DefectName", "Defect Name");
            dgvNotDefectList.Columns.Add("DefectType", "Defect Type");
            dgvNotDefectList.Columns.Add("HotKey", "Hot Key");
            foreach (DataGridViewColumn column in dgvNotDefectList.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
            foreach (var item in list)
            {
                dgvNotDefectList.Rows.Add(item.Code, item.ClassificationID, item.DefectName, item.DefectType.ToNameDisplay(), item.HotKey);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btnNotDefectAndSave_Click(object sender, EventArgs e)
        {
            if (dgvNotDefectList.CurrentRow.Index >= 0)
            {
                DefectCodeSelected = dgvNotDefectList.CurrentRow.Cells["Code"].Value.ToString();
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Hãy chọn dòng rồi thử lại!");
                DialogResult = DialogResult.None;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnCloseForm_Click(object sender, EventArgs e)
        {

        }

        private void dgvNotDefectList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            btnNotDefectAndSave_Click(null, null);
        }
    }
}
