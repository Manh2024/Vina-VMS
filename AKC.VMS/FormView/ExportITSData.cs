using AKC.VMS.Common.DataBase;
using AKC.VMS.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.FormView
{
    public partial class frmExportITSData : FormBase
    {
        public frmExportITSData()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewCustom5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSearchClassificated_Click(object sender, EventArgs e)
        {
            //search thông tin dữ liệu mà đã được Phân loại
            using (var tb = DbMethod.LoadTableClassificatedSearch(new ParamsValue(txtLotID.Text, txtTool.Text, txtRecipeID.Text, txtJobID.Text, txtTopLayer.Text, txtBottomLayer.Text, dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"))))
            {
                dgvClassificatedSearchInfo.DataSource = tb;                
            }

        }

        private void dataGridViewCustom6_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvClassificatedSearchInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //khi click chọn dữ liệu
            if (e.RowIndex < 0) return;
            var dgvclassificated = sender as DataGridView;
            var row = dgvclassificated.Rows[e.RowIndex];
            var colsNameClassificated = CommonData.ColsNameTable.TbClassificatedWorkInfo;
            ParamsValue curWorkInfo= new ParamsValue();           
            curWorkInfo.LotID = row.Cells[colsNameClassificated.LotID].Value.NullString();
            curWorkInfo.Tool = row.Cells[colsNameClassificated.Tool].Value.NullString();
            curWorkInfo.JobID = row.Cells[colsNameClassificated.JobID].Value.NullString();
            //curWorkInfo.RecipeID = row.Cells[colsNameClassificated.RecipeID].Value.NullString();
            //curWorkInfo.TopLayer = row.Cells[colsNameClassificated.TopLayer].Value.NullString();
            //curWorkInfo.BottomLayer = row.Cells[colsNameClassificated.BottomLayer].Value.NullString();
            //curWorkInfo.OkOnly = chkbOkOnly.Checked;
            //curWorkInfo.Distinct = chkbDistinct.Checked;

            SetWorkInfo(curWorkInfo);
            SetWorkPanelInfoList(curWorkInfo);
            

        }
        private void SetWorkInfo(ParamsValue param)
        {
            ParamsValue paramsValue;
            paramsValue = param ?? new ParamsValue();
            txtModel.Text = paramsValue.Tool;
            txt_JobID.Text = paramsValue.JobID;
            txt_RecipeID.Text = paramsValue.RecipeID;
            txt_LotID.Text = paramsValue.LotID;
            txt_TopLayer.Text = paramsValue.TopLayer;
            txt_bottomLayer.Text = paramsValue.BottomLayer;
        }
        private void SetWorkPanelInfoList(ParamsValue param)//lấy dữ liệu cho vào list
        {
         
        }
    }
}
