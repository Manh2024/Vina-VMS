using AKC.VMS.common;
using AKC.VMS.CommonData.Info;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using AKC.VMS.CommonData;
using AKC.VMS.src.controller;
using System.Web.UI.WebControls;
using System.Windows.Markup;

namespace AKC.VMS.FormMainTabWindows
{
    //internal class DoubleBufferedPanel : System.Windows.Forms.Panel
    //{
    //    internal DoubleBufferedPanel()
    //    {
    //        DoubleBuffered = true;
    //    }
    //}



    public partial class FormUnitManualKill : Form
    {
        

        private FormMainController formMainController = new FormMainController();

        private WorkInfoDtl g_workInfoDtl;
        private InspectResultGroup g_DrillDataGroup;

        private Color g_DefaultBackColor;
        private Color g_DefaultForeColor = Color.White;

        private Color g_SelectBackColor = Color.Yellow;
        private Color g_SelectForeColor = Color.Black;

        private Point selectStart;
        private Rectangle selectArea;
        List<MyRect> rectList = new List<MyRect>();
  
        public class MyRect
        {
            public Rectangle m_Rect;
            public string m_Color;
            public string tag;
            public int m_x;
            public int m_y;
            
        }

        public static void SetDoubleBuffering(System.Windows.Forms.Control control, bool value)
        {
            System.Reflection.PropertyInfo controlProperty = typeof(System.Windows.Forms.Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            controlProperty.SetValue(control, value, null);
        }


        public FormUnitManualKill(WorkInfoDtl workInfoDtl , InspectResultGroup _drillDataGroup , Dictionary<int, ClassForClassification> _classificationCodeDic)
        {
  
            InitializeComponent();

            SetDoubleBuffering(pnlPanelMapArea, true);
            g_workInfoDtl = workInfoDtl;
            g_DrillDataGroup = _drillDataGroup;
            g_DefaultBackColor = pnlPanelMapArea.BackColor;

            ComWaitUtill comWaitUtill = new ComWaitUtill();
            comWaitUtill.Show(this);

            ComFormUtill.setClassParameterView(tblpWorkInfo, g_workInfoDtl);

            setManualKillClassCode(_classificationCodeDic);

            createPanelMap(g_workInfoDtl,g_DrillDataGroup);

            comWaitUtill.Close();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // Turn on WS_EX_COMPOSITED
                return cp;
            }
        }


        public void createPanelMap(WorkInfoDtl param , InspectResultGroup drillDataGroup)
        {
            pnlPanelMapArea.Controls.Clear();
            rectList.Clear();

            if (drillDataGroup == null)
            {
                return;
            }

            List<HoleImageHistory> manualKillList = formMainController.selectPanelManualKillList(param);
            Dictionary<string, HoleImageHistory> manualKillDic = manualKillList.ToDictionary(t => ComFormUtill.createUnitNumberingKey(t.StripArray_X
                                                                                                                                 , t.StripArray_Y
                                                                                                                                 , t.UnitArray_X
                                                                                                                                 , t.UnitArray_Y));

            //List<TextBox> result = new List<TextBox>(); //FormDrillData에서 Drill Data뿌릴 PictureBox - Image 크기 지정 

            var range_x_min = drillDataGroup.Pos_x.Min();
            var range_x_max = drillDataGroup.Pos_x.Max();
            var range_y_min = drillDataGroup.Pos_y.Min();
            var range_y_max = drillDataGroup.Pos_y.Max();

            int range_X = range_x_max - range_x_min;
            int range_Y = range_y_max - range_y_min;

            double pixelPerInch_X = (double)pnlPanelMapArea.Width / (double)range_X;
            double pixelPerInch_Y = (double)pnlPanelMapArea.Height / (double)range_Y;

            double pixelPerInch = pixelPerInch_X < pixelPerInch_Y ? pixelPerInch_X : pixelPerInch_Y;

            double size_X = (range_X) * pixelPerInch;
            double size_Y = (range_Y) * pixelPerInch;

            double imageOffset_X = ((double)pnlPanelMapArea.Width - size_X) * 0.5;
            double imageOffset_Y = ((double)pnlPanelMapArea.Height - size_Y) * 0.5;


            //Bgr colorWhite = new Bgr(255, 255, 255);
            Font font = new Font("맑은 고딕", 7, FontStyle.Bold);

            //List<TextBox> unitList = new List<TextBox>();
            

            foreach (var drillDataGroupStrip in drillDataGroup.NumbringChild)
            {
                foreach (var drillDataGroupUnit in drillDataGroupStrip.Value.NumbringChild)
                {
                    var drillDataGroupUnitValue = drillDataGroupUnit.Value;
                    if ((drillDataGroupUnitValue.Strip_x != 0 || drillDataGroupUnitValue.Strip_y != 0) && (drillDataGroupUnitValue.Unit_x != 0 || drillDataGroupUnitValue.Unit_y != 0))
                    {

                        var unit_x_min = drillDataGroupUnitValue.Pos_x.Min();
                        var unit_x_max = drillDataGroupUnitValue.Pos_x.Max()-1000;

                        var unit_y_min = drillDataGroupUnitValue.Pos_y.Min();
                        var unit_y_max = drillDataGroupUnitValue.Pos_y.Max()-1000;


                        var unit_x_draw_start = (int)((unit_x_min - range_x_min) * pixelPerInch + imageOffset_X);
                        var unit_x_draw_end = (int)((unit_x_max - range_x_min) * pixelPerInch + imageOffset_X);

                        var unit_y_draw_start = pnlPanelMapArea.Height-((int)((unit_y_min - range_y_min) * pixelPerInch + imageOffset_Y));
                        var unit_y_draw_end = pnlPanelMapArea.Height-((int)((unit_y_max - range_y_min) * pixelPerInch + imageOffset_Y));
                    
                        int Width = unit_x_draw_end - unit_x_draw_start;
                        int Height = unit_y_draw_start - unit_y_draw_end; // 상단에서 상하 반전을 위한 Height - 연산을 쳤기에 width와 다름

                        MyRect mr = new MyRect();

                        mr.m_Rect = new Rectangle(unit_x_draw_start, unit_y_draw_end, Width,Height);
                        mr.m_Color = !manualKillDic.ContainsKey(drillDataGroupUnit.Key) ? "White" : "Yellow";
                        mr.tag = drillDataGroupUnit.Key;
                        mr.m_x = drillDataGroupUnit.Value.Unit_x;
                        mr.m_y = drillDataGroupUnit.Value.Unit_y;

                        rectList.Add(mr);

                        
                    }
                }
            }
  
        }

        private void setManualKillClassCode(Dictionary<int, ClassForClassification> param)
        {
            if (param != null)
            {                
                dgvClassView.Rows.Clear();

                foreach (var classificationCode in param)
                {
                    if (classificationCode.Value.classType != "30")
                    {
                        continue;
                    }
                    var classificationCodeRow = classificationCode.Value;
                    if ("True".Equals(classificationCodeRow.classUse))
                    {
                        int rowID = dgvClassView.Rows.Add(); //추가하는 새 행의 인덱스 (Add : vitual int value)

                        dgvClassView.Rows[rowID].Cells[dgvClassNo.Index].Value = classificationCodeRow.classNo;
                        dgvClassView.Rows[rowID].Cells[dgvClassName.Index].Value = classificationCodeRow.className;
                        dgvClassView.Rows[rowID].Cells[dgvClassUse.Index].Value = classificationCodeRow.classUse;
                    }
                    //if ("False".Equals(classificationCodeRow.classUse))
                    //{
                    //    dgvClassView.Rows[rowID].DefaultCellStyle.BackColor = Color.DarkRed;
                    //    dgvClassView.Rows[rowID].DefaultCellStyle.ForeColor = Color.White;
                    //}

                }

                DataGridViewColumn dataGridColumn = dgvClassView.Columns["dgvClassKey"];
                if(dataGridColumn != null)
                    dgvClassView.Sort(dataGridColumn, ListSortDirection.Ascending);
            }
            else
            {
                MessageBox.Show("VMS Manual Kill Classification Code 세팅에 실패하였습니다.");
                return;
            }
        }

        private void unitClickEvent(object sender, EventArgs e)
        {         
        }

        private void unitEnter(object sender , EventArgs e)
        {
            pnlPanelMapArea.Focus();
        }

        private void getDragSelectUnit()
        {

            foreach (var data in rectList.ToList())
            {
                if (selectArea.IntersectsWith(data.m_Rect))
                {                
                    data.m_Color = data.m_Color == "White" ? "Yellow" : "White";
                }
            }
            pnlPanelMapArea.Invalidate();

        }

        private void pnlPanelMapArea_MouseDown(object sender, MouseEventArgs e)
        {
            selectArea = new Rectangle(e.X, e.Y, 0, 0);
            selectStart = new Point(e.X, e.Y);
            
        }

        private void pnlPanelMapArea_MouseUp(object sender, MouseEventArgs e)
        {
            getDragSelectUnit();
            selectArea = new Rectangle(e.X, e.Y, 0, 0);
            pnlPanelMapArea.Invalidate();
        }

        private void pnlPanelMapArea_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {

                int start_x = e.X > selectStart.X ? selectStart.X : e.X;
                int start_y = e.Y > selectStart.Y ? selectStart.Y : e.Y;

                int width = e.X > selectStart.X ? e.X - selectStart.X : selectStart.X - e.X;
                int height = e.Y > selectStart.Y ? e.Y - selectStart.Y : selectStart.Y - e.Y;
             
                selectArea = new Rectangle(start_x, start_y, width, height);

                pnlPanelMapArea.Invalidate();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ComWaitUtill comWaitUtill = new ComWaitUtill();
            comWaitUtill.Show(this);

            int useManualKillCnt = 0;
            foreach (DataGridViewRow row in dgvClassView.Rows)
            {
                string manualKillUse = row.Cells[dgvClassUse.Index].Value == null ? "" : row.Cells[dgvClassUse.Index].Value.ToString();

                if ("True".Equals(manualKillUse))
                {
                    useManualKillCnt++;
                }

            }

            if (useManualKillCnt < 1)
            {
                comWaitUtill.Close();
                MessageBox.Show("ClassType Manual Kill Code가 등록되지 않았습니다.");
                return;
            }

            List<HoleImageHistory> param = new List<HoleImageHistory>();
            
            foreach(var data in rectList)
            {
                if(data.m_Color == "Yellow")
                {
                    HoleImageHistory rows = new HoleImageHistory();
                    rows.Tool = g_workInfoDtl.Tool;
                    rows.LotNo = g_workInfoDtl.LotNo;
                    rows.PanelNo = g_workInfoDtl.PanelNo;
                    rows.JobId = g_workInfoDtl.JobId;

                    string[] numbring = data.tag.Split('.');

                    if (numbring.Length != 4)
                    {
                        comWaitUtill.Close();
                        MessageBox.Show("PANEL MAP 항목에 세팅된 Unit Numbering Key Format에 문제가 있습니다.\n업체에 문의해주세요");
                        return;
                    }

                    rows.StripArray_X = int.Parse(numbring[0]);
                    rows.StripArray_Y = int.Parse(numbring[1]);
                    rows.UnitArray_X = int.Parse(numbring[2]);
                    rows.UnitArray_Y = int.Parse(numbring[3]);
                    rows.UserID = ComGlobal.loggedInUser.UserID;
                    rows.UserName = ComGlobal.loggedInUser.UserName;

                    param.Add(rows);
                }
            }
            

            if (formMainController.savePanelManualKillList(g_workInfoDtl, param))
            {
                MessageBox.Show("저장되었습니다.");
                createPanelMap(g_workInfoDtl, g_DrillDataGroup);
            }
            else
            {
                MessageBox.Show("저장에 실패하였습니다.");
            }

            comWaitUtill.Close();
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlPanelMapArea_Paint(object sender, PaintEventArgs e)
        {
            
            Pen bluepen = new Pen(Color.Blue, 3);
            Font font = new Font("맑은 고딕", rectList[0].m_Rect.Width/6, FontStyle.Bold);
            Brush BlackBrush = new SolidBrush(Color.Black);

            foreach ( var data in rectList)
            {            
                Brush b = data.m_Color == "White" ? new SolidBrush(Color.White) : new SolidBrush(Color.Yellow);

                e.Graphics.FillRectangle(b, data.m_Rect);
                e.Graphics.DrawString("X:" + data.m_x.ToString(), font, BlackBrush, data.m_Rect.Left, data.m_Rect.Top);
                e.Graphics.DrawString("Y:" + data.m_y.ToString(), font, BlackBrush, data.m_Rect.Left+data.m_Rect.Width/2, data.m_Rect.Top);
            }
            
            e.Graphics.DrawRectangle(bluepen, selectArea);
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            foreach (var data in rectList)
            {
                data.m_Color = "White";              
            }
            pnlPanelMapArea.Invalidate();
        }
    }
}
