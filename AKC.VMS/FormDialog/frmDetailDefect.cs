using AKC.VMS.UICustom;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
            btnSavetoFile.Enabled = false;
            if (dgvDetailDefect.Rows.Count > 1) btnSavetoFile.Enabled = true;
        }
        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ExportCSV(DataGridViewCustom dgv,string FileName)
        {
            StringBuilder csvContent = new StringBuilder();
            
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                csvContent.Append(dgv.Columns[i].HeaderText);
                if (i < dgv.Columns.Count - 1)
                    csvContent.Append(",");
            }
            csvContent.AppendLine();
         
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow) // Bỏ qua hàng mới
                {
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        csvContent.Append(row.Cells[i].Value?.ToString());
                        if (i < dgv.Columns.Count - 1)
                            csvContent.Append(",");
                    }
                    csvContent.AppendLine();
                }
            }

            // Ghi vào file
            File.WriteAllText(FileName, csvContent.ToString(), Encoding.UTF8);
        }
        private void btnSavetoFile_Click(object sender, EventArgs e)
        {
            
            FolderPicker folderPicker = new FolderPicker();
            DialogResult result;
            string path;
            result = folderPicker.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = folderPicker.ResultPath;
                string nameFileSave = "Defect.csv";
                string destinationFilePath = Path.Combine(path, nameFileSave);
                try
                {
                    ExportCSV(dgvDetailDefect, destinationFilePath);
                    var res = MessageBox.Show("Export successfully!\r\nDo you want to open the folder?", "Infomation", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        Process.Start(path);
                    };
                }
                catch (IOException ex)
                {
                    MessageBox.Show($"An exception error occurred: {ex.Message}");
                }

            }
        }
    }
}
