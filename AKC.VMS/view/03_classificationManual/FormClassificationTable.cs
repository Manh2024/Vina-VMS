using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AKC.VMS.CommonData;
using AKC.VMS.src.controller;

namespace AKC.VMS
{
    public partial class FormClassificationTable : Form
    {
        Dictionary<int, ClassForClassification> g_ClassificationCodeDic = null;
        FormMainController g_formMainController = null;
        Panel g_plDlg = null;
        int nWindowWidth = Screen.PrimaryScreen.Bounds.Width;
        int nWindowHeight = Screen.PrimaryScreen.Bounds.Height;

        public FormClassificationTable()
        {
            InitializeComponent();
            this.TopLevel = false;
        }

        public void ShowDialogInit(FormMainController formMainController, Panel P)
        {
            g_formMainController = formMainController;
            g_plDlg = P;
            this.Size = new Size(g_plDlg.Width, 600);
            TLP_TABLE_MAIN.RowStyles[0].Height = 45;
            TLP_TABLE_MAIN.RowStyles[1].Height = 555;
            dgvClassView.BorderStyle = BorderStyle.None;
            this.Show();
            Invalidate();
        }

        public void ClearData()
        {
            dgvClassView.Rows.Clear();
        }

        public Dictionary<int, ClassForClassification> GetClassificationCodeDic()
        {
            return g_ClassificationCodeDic;
        }

        public bool setclassificationCodeList()
        {
            g_ClassificationCodeDic = new Dictionary<int, ClassForClassification>();
            g_ClassificationCodeDic = g_formMainController.selectClassCodeList();

            if (g_ClassificationCodeDic != null)
            {

                dgvClassView.Rows.Clear();

                foreach (var classificationCode in g_ClassificationCodeDic)
                {
                    var classificationCodeRow = classificationCode.Value;

                    if ("True".Equals(classificationCodeRow.classUse))
                    {
                        int rowID = dgvClassView.Rows.Add(); //추가하는 새 행의 인덱스 (Add : vitual int value)

                        dgvClassView.Rows[rowID].Cells[dgvClassNo.Index].Value = classificationCodeRow.classNo;
                        dgvClassView.Rows[rowID].Cells[dgvClassName.Index].Value = classificationCodeRow.className;
                        dgvClassView.Rows[rowID].Cells[dgvClassKey.Index].Value = classificationCodeRow.classKey;
                        dgvClassView.Rows[rowID].Cells[dgvClassCount.Index].Value = 0; //Class가 변경된 시점에선 Tool을 다시 불러와야하기 때문에, 'dgvClassCount' 값은 여기서 넣지 않는다.
                    }
                    //if ("False".Equals(classificationCodeRow.classUse))
                    //{
                    //    dgvClassView.Rows[rowID].DefaultCellStyle.BackColor = Color.DarkRed;
                    //    dgvClassView.Rows[rowID].DefaultCellStyle.ForeColor = Color.White;
                    //}

                }

                DataGridViewColumn dataGridColumn = dgvClassView.Columns["dgvClassKey"];
                if(dataGridColumn != null )
                    dgvClassView.Sort(dataGridColumn, ListSortDirection.Ascending);
            }
            else
            {
                MessageBox.Show("VMS Classification Code 조회에 실패했습니다.\n해당 현상이 지속될경우 업체에 문의해주세요");
                return false;
            }
            return true;
        }

        public void changeClassificationCodeCount(string nextClassNo, string beforeClassNo, Label C)
        {
            int classificationCnt = 0;
            foreach (DataGridViewRow row in dgvClassView.Rows)
            {
                var classNo = row.Cells[dgvClassNo.Index].Value.ToString();
                if (classNo == nextClassNo)
                {
                    int tmpAfter = Convert.ToInt32(row.Cells[dgvClassCount.Index].Value);
                    tmpAfter++;
                    row.Cells[dgvClassCount.Index].Value = tmpAfter;
                }
                else if (classNo == beforeClassNo) //beforeClassName이 ""인 경우 아무런 변화 X
                {
                    int tmpBefore = Convert.ToInt32(row.Cells[dgvClassCount.Index].Value);
                    if (tmpBefore > 0)
                    {
                        tmpBefore--;
                        row.Cells[dgvClassCount.Index].Value = tmpBefore;
                    }
                }
                classificationCnt += int.Parse(row.Cells[dgvClassCount.Index].Value.ToString());
            }

            C.Text = classificationCnt.ToString();
        }

        public void setClassificationCodeCount(ComDefectImageData[] DefectViewListItem, Label C)
        {
            int countDefect = 0;
            int classificationCnt = 0;

            foreach (var classificationCode in g_ClassificationCodeDic)
            {

                countDefect = default(int);

                for (int j = 0; j < DefectViewListItem.Count(); j++)
                {
                    HoleImageHistory rowData = DefectViewListItem[j].getHoleImageHistory();
                    if (rowData.defectCode == classificationCode.Value.classNo)
                    {
                        countDefect++;
                    }
                }

                foreach (DataGridViewRow row in dgvClassView.Rows)
                {
                    if (row.Cells[dgvClassNo.Index].Value.ToString() == classificationCode.Value.classNo)
                    {
                        row.Cells[dgvClassCount.Index].Value = countDefect;
                    }
                }

                classificationCnt += countDefect;
            }
            C.Text = classificationCnt.ToString();
        }

        public DataGridViewRow GetClassificationCount(string s )
        {
            foreach (DataGridViewRow row in dgvClassView.Rows)
            {
                if((int)row.Cells[3].Value != 0 && row.Cells[1].Value.ToString() == s)
                {
                    return row;
                }
                
            }
            return null;
        }
    }
}
