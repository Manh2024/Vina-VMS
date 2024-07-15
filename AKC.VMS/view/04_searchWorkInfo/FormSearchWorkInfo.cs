using AKC.VMS.common;
using AKC.VMS.common.layout;
using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.controller;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static AKC.VMS.common.ComFormUtill;
using static AKC.VMS.FormClassificationManual;

namespace AKC.VMS.FormMainTabWindows
{
    public partial class FormSearchWorkInfo : ComMainForm
    {
        WorkInfoMst g_result;
        FormSearchWorkInfoController formSearchController = new FormSearchWorkInfoController();
        List<string> g_ListResultDate;
       // private Dictionary<string, DataGridViewColumn> gridWorkListColumn;

        public FormSearchWorkInfo(WorkInfoMst result)
        {
            InitializeComponent();

            gridWorkInfoList.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridWorkInfoList.AutoGenerateColumns = false;

            dateTimePicker1.CustomFormat = "yyyy-MM-dd";
            dateTimePicker2.CustomFormat = "yyyy-MM-dd";
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.Format = DateTimePickerFormat.Custom;

            this.g_result = result;
        }
   
        private void FormSearchJob_Load(object sender, EventArgs e)
        {
            foreach (DataGridViewColumn column in gridWorkInfoList.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            WorkInfoMst param = new WorkInfoMst();

            param.StartDate = string.IsNullOrEmpty(dateTimePicker1.Text) ? "" : dateTimePicker1.Text.Replace("-", "").Trim();
            param.EndDate = string.IsNullOrEmpty(dateTimePicker2.Text) ? "" : dateTimePicker2.Text.Replace("-", "").Trim();
            param.LotNo = string.IsNullOrEmpty(tbLotId.Text) ? "" : tbLotId.Text.Trim();
            param.Tool = string.IsNullOrEmpty(tbTool.Text) ? "" : tbTool.Text.Trim();
            param.JobId = string.IsNullOrEmpty(tbJobId.Text) ? "" : tbJobId.Text.Trim();
            param.RecipeId = string.IsNullOrEmpty(tbRecipeId.Text) ? "" : tbRecipeId.Text.Trim();
            param.TopLayer = string.IsNullOrEmpty(tbTopLayer.Text) ? "" : tbTopLayer.Text.Trim();
            param.BottomLayer = string.IsNullOrEmpty(tbBottomLayer.Text) ? "" : tbBottomLayer.Text.Trim();            

            var gridWorkInfoListDt = formSearchController.selectWorkInfoList(param);
            if (gridWorkInfoListDt == null)
            {
                MessageBox.Show("검사결과 작업 조회에 실패했습니다.\n동일한 현상이 지속될경우 업체에 문의해주세요");
                return;
            }

            if (gridWorkInfoListDt.Count == 0)
            {
                MessageBox.Show("조회된 결과가 없습니다.\n검색조건을 확인해주세요");
            }
            this.gridWorkInfoList.DataSource = gridWorkInfoListDt;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {

            DataGridViewRow row = gridWorkInfoList.CurrentRow;

            if (gridWorkInfoList.RowCount == 0)
            {
                return;
            }

            if (row == null)
            {
                MessageBox.Show("선택된 행이 없습니다.");
                gridWorkInfoList.Focus();
                return;
            }

            if (selectInspectionInfoMst())
            {
                this.DialogResult = DialogResult.OK;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool selectInspectionInfoMst()
        {
            DataGridViewRow row = gridWorkInfoList.CurrentRow;
            
            try
            {
                string LotNo = row.Cells["LotNo"].Value == null ? "" : row.Cells["LotNo"].Value.ToString();
                string Tool = row.Cells["Tool"].Value == null ? "" : row.Cells["Tool"].Value.ToString();
                string JobId = row.Cells["JobId"].Value == null ? "" : row.Cells["JobId"].Value.ToString();
                string RecipeId = row.Cells["RecipeId"].Value == null ? "" : row.Cells["RecipeId"].Value.ToString();
                string TopLayer = row.Cells["TopLayer"].Value == null ? "" : row.Cells["TopLayer"].Value.ToString();
                string BottomLayer = row.Cells["BottomLayer"].Value == null ? "" : row.Cells["BottomLayer"].Value.ToString();
                int UnitOKCount = row.Cells["UnitOKCount"].Value == null ? -1 : int.Parse(row.Cells["UnitOKCount"].Value.ToString());
                int StripOKCount = row.Cells["StripOKCount"].Value == null ? -1 : int.Parse(row.Cells["StripOKCount"].Value.ToString());
                int PanelOKCount = row.Cells["PanelOKCount"].Value == null ? -1 : int.Parse(row.Cells["PanelOKCount"].Value.ToString());
                var mst = gridWorkInfoList.DataSource as List<WorkInfoMst>;                

                if (string.IsNullOrEmpty(RecipeId))
                {
                    MessageBox.Show("해당 작업에 레시피 아이디가 존재하지 않습니다.\nMCS레시피가 삭제된 작업은 VMS 기능 사용 불가능합니다.");
                    return false;
                }

                g_ListResultDate = formSearchController.selectWorkInfoListDateAll(mst[gridWorkInfoList.CurrentRow.Index]);//2024.06.30 SHIN.JW Lot 작업 결과 리스트에서 날짜만 추출, 오름차순 정렬

                g_result.Date = mst[gridWorkInfoList.CurrentRow.Index].Date;
                g_result.LotNo = LotNo;
                g_result.Tool = Tool;
                g_result.JobId = JobId;
                g_result.RecipeId = RecipeId;
                g_result.TopLayer = TopLayer;
                g_result.BottomLayer = BottomLayer;
                g_result.UnitOKCount = UnitOKCount;
                g_result.StripOKCount = StripOKCount;
                g_result.PanelOKCount = PanelOKCount;

            }
            catch(Exception ex)
            {
                return false;
            }

            return true;
        }

        private void gridWorkInfoList_CellMouseDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            btnSelect_Click(null, null);

        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {

        }

        private void CBloadskipdata_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void gridWorkInfoList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public List<string> GetResultDate()//2024.06.30 SHIN.JW Lot 작업 결과 리스트에서 날짜만 추출, 오름차순 정렬
        {
            return g_ListResultDate;
        }
    }
}
