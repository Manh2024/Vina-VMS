using System;
using System.Windows.Forms;
using AKC.VMS.Common;
using System.Linq;

namespace AKC.VMS.FormDialog
{
    public partial class frmSelectNotDefect : FormBase
    {
        public string NotDefectCodeSelected { get; private set; } = "";
        public frmSelectNotDefect()
        {
            InitializeComponent();

            AllowMoveFormByControl(panelHeader, FormBorderStyle.FixedSingle);
            this.Shown += FrmSelectNotDefect_Shown;

            this.KeyPreview = true;
            this.KeyDown += FrmSelectNotDefect_KeyDown;
        }

        private void FrmSelectNotDefect_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                btnNotDefectAndSave_Click(null, null);
            }
        }

        private void FrmSelectNotDefect_Shown(object sender, EventArgs e)
        {
            dgvNotDefectList.Focus();
        }

        private void frmSelectNotDefect_Load(object sender, EventArgs e)
        {
            var list = CommonData.DefectCodes.Where(d => d.DefectType == DefectType.NotDefect && d.DefectUse);
            dgvNotDefectList.Columns.Add("Code", "Code");
            dgvNotDefectList.Columns.Add("ClassficationID", "Classfication ID");
            dgvNotDefectList.Columns.Add("DefectName", "Defect Name");
            dgvNotDefectList.Columns.Add("DefectType", "Defect Type");
            dgvNotDefectList.Columns.Add("HotKey", "Hot Key");
            foreach (DataGridViewColumn column in dgvNotDefectList.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
                if (column.Name == "DefectName")
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                else
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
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
                NotDefectCodeSelected = dgvNotDefectList.CurrentRow.Cells["Code"].Value.ToString();
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Select a not defect code and try again!");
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
