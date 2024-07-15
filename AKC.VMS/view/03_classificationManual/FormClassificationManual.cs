using AKC.CommonTools;
using AKC.VMS.common;
using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.DrillData;
using AKC.VMS.FormMainTabWindows;
using AKC.VMS.FormMainTabWindows.kcc;
using AKC.VMS.src.controller;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Windows.Controls;
using AKC.VMS.src.common;
using System.Windows.Markup;
using System.Security.Cryptography;
using OpenCvSharp.Internal.Vectors;
using ZedGraph;

namespace AKC.VMS
{
    public partial class FormClassificationManual : Form
    {

        public FormMainController formMainController;
        public ComDrillDataUtill drillDataUtill;

        private List<ClassificationResultInfo> g_searchDataList;
        // 배열과 Dictionary는 주소값으로 참조되어 한쪽의 ucPictureBox 데이터가 변동이 일어나면 다른쪽도 변동된다.
        // 목록처리와 unit 그룹별 처리간 loob 효율화와 데이터 연동 고려한 의도 사항
        private ComDefectImageData[] g_DefectViewListItem = null;
        private Dictionary<string, List<ComDefectImageData>> g_DefectViewListDic = null;

        private Dictionary<int, ClassForClassification> g_ClassificationCodeDic = null;

        private InspectResultGroup g_DrillDataGroup = null;
        private InspectResultGroup g_InspectResultGroup = null;
        private InspectResultGroup g_InspectResultGroupSub = null;

        public Mat g_PanelMap = null;
        public Mat g_PanelDefectMap = null;
        public Dictionary<string, Mat> g_StripMapDic = null;
        public Dictionary<string, Mat> g_UnitMapDic = null;

        private int g_CurruntImageNo = -1;
        private int g_PreImageNo = -1;

        private int holeImageWidth = 102;
        private int holeImageWidthStandard = 102;
        private int holeImageHeight = 138;
        private int holeImageHeightStandard = 138;

        private float zoomRatio = 1.0f;

        private int cntWidth = 0;                                  //한페이지에서 ucPictureBox 가로 갯수
        private int cntHeight = 0;                                 //한페이지에서 ucPictureBox 세로 갯수

        private bool keyingFlag = true;

        private DateTime lastKeyPressedTime = DateTime.MinValue;

        private Rect[] m_rtDefectImgArea = null;
        private Rect[] m_rtDefectInforArea = null;
        private Rect[] m_rtDefectCodeArea = null;

        private bool ShowScaleBarFlag = false;
        private int DefectFilter = 0;
        private int PreDefectFilter = 0;
        private bool LoadSkipData = false;
        private bool MirrorFilter = false;
        Dictionary<string, List<System.Drawing.Point>> m_SkipData = new Dictionary<string, List<System.Drawing.Point>>();
        List<string> m_MirrorUnit = new List<string>();

        private FormClassificationTable g_ClassificationTable = new FormClassificationTable();
        private string state = "";

        public FormClassificationManual()
        {
            using (var form = new FormLogin())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    InitializeComponent();

                    formMainController = new FormMainController();
                    VmsSettingInfo settingInfo = formMainController.selectVmsSetting();

                    if (settingInfo != null)
                    {
                        ComGlobal.vmsSettingInfo = settingInfo;
                    }
                    else
                    {
                        MessageBox.Show("VMS 환경설정 초기 조회에 실패했습니다.\n해당 현상이 지속될경우 업체에 문의해주세요");
                    }

                    createMenuItem();

                    plClassificationTable.Controls.Add(g_ClassificationTable);
                    g_ClassificationTable.ShowDialogInit(formMainController, plClassificationTable);
                    g_ClassificationTable.setclassificationCodeList();
                    g_ClassificationCodeDic = g_ClassificationTable.GetClassificationCodeDic();

                    //setclassificationCodeList();

                    lbUserId.Text = ComGlobal.loggedInUser.UserName;

                    gridWorkInfoDtlTopList.AutoGenerateColumns = false;
                    gridWorkInfoDtlBottomList.AutoGenerateColumns = false;

                    chkTopOkOnly.Checked = true;
                    chkTopDistinct.Checked = true;

                    chkBottomOkOnly.Checked = true;
                    chkBottomDistinct.Checked = true;

                    cbTopSortItem.SelectedIndex = 0;
                    cbBottomSortItem.SelectedIndex = 0;
                    cbTopSortItem.Enabled = true;
                    cbBottomSortItem.Enabled = true;

                    cbDefectFilter.SelectedIndex = 0;

                    cplPaging.pageChangeEvent += drawDefectViewList;

                }
                else
                {
                    Environment.Exit(0);
                }
            }
        }


        private void createMenuItem()
        {
            try
            {
                programMenu.Items.Clear();

                List<ComMenuInfo> comMenuInfoList = formMainController.selectVmsMenu();

                Dictionary<string, ToolStripMenuItem> mainMenuMap = new Dictionary<string, ToolStripMenuItem>();

                foreach (var menuItem in comMenuInfoList)
                {
                    ToolStripMenuItem menu = new ToolStripMenuItem();
                    menu.Name = menuItem.MenuId;
                    menu.Text = menuItem.MenuNmEng;
                    menu.ForeColor = Color.Gainsboro;
                    //menu.Size = new Size(90, 55); 
                    menu.Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(129)));
                    if ("N".Equals(menuItem.UseYn) || menuItem.MenuAut > ComGlobal.loggedInUser.UserLevel)
                    {
                        menu.Enabled = false;
                    }

                    if (!string.IsNullOrEmpty(menuItem.EventMethodNm))
                    {

                        Type methodType = this.GetType();

                        MethodInfo callMethod = methodType.GetMethod(menuItem.EventMethodNm, BindingFlags.Instance | BindingFlags.NonPublic);

                        menu.Click += (s, e) =>
                        {
                            try
                            {
                                callMethod.Invoke(this, null);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message + "\n" + ex.StackTrace);
                                Application.Exit();
                                return;
                            }
                        };
                    }

                    mainMenuMap.Add(menuItem.MenuId, menu);

                    if (!menuItem.MenuId.Equals(menuItem.ParentMenuId))
                    {
                        mainMenuMap[menuItem.ParentMenuId].DropDownItems.Insert(mainMenuMap[menuItem.ParentMenuId].DropDownItems.Count, menu);
                    }
                    else
                    {
                        menu.AutoSize = false;
                        mainMenuMap[menuItem.MenuId].Width = 90;
                        mainMenuMap[menuItem.MenuId].Height = 55;
                        mainMenuMap[menuItem.MenuId].Size = new System.Drawing.Size(90, 55);
                        programMenu.Items.Add(mainMenuMap[menuItem.MenuId]);
                    }
                }
                if (ComGlobal.loggedInUser.UserLevel == 0)
                {
                    btnSearchJob.Enabled = false;
                    plDefectView.Enabled = false;
                }
                else
                {
                    btnSearchJob.Enabled = true;
                    plDefectView.Enabled = true;
                }
            }
            catch (Exception ex)
            {

            }

        }

        private void callFormClassificationResult()
        {
            using (var formClassificationResult = new FormClassificationResult())
            {
                formClassificationResult.Owner = this;
                if (ComFormUtill.callModal(this, formClassificationResult) == DialogResult.OK)
                {

                }
            }
        }

        private void callFormClassificationResultKcc()
        {
            using (var formClassificationResultKcc = new FormClassificationResultKcc())
            {
                formClassificationResultKcc.Owner = this;
                if (ComFormUtill.callModal(this, formClassificationResultKcc) == DialogResult.OK)
                {

                }
            }
        }

        private void callFormClassificationCodeMng()
        {
            if (MessageBox.Show("분류코드 등록 화면을 불러오시겠습니까?\n진행중인 작업은 취소됩니다.", "알림", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                return;
            }


            clearLotInfo();

            using (var formClassificationCodeMng = new FormClassificationCodeMng())
            {
                formClassificationCodeMng.Owner = this;
                ComFormUtill.callModal(this, formClassificationCodeMng);

            }
        }

        private void callFormClassificationCodeHotKetSetting()
        {
            if (MessageBox.Show("분류코드 HotKey 설정 화면을 불러오시겠습니까?\n진행중인 작업은 취소됩니다.", "알림", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                return;
            }

            clearLotInfo();

            using (var formClassificationCodeHotKetSetting = new FormClassificationCodeHotKetSetting())
            {
                formClassificationCodeHotKetSetting.Owner = this;
                ComFormUtill.callModal(this, formClassificationCodeHotKetSetting);
            }
        }

        private void callFormProgramSetting()
        {
            if (MessageBox.Show("환경설정 화면을 불러오시겠습니까?\n진행중인 작업은 취소됩니다.", "알림", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                return;
            }

            clearLotInfo();

            using (var formSetting = new FormSetting())
            {

                if (ComFormUtill.callModal(this, formSetting) == DialogResult.OK)
                {
                    VmsSettingInfo settingInfo = formMainController.selectVmsSetting();

                    if (settingInfo != null)
                    {
                        ComGlobal.vmsSettingInfo = settingInfo;
                    }
                    else
                    {
                        MessageBox.Show("VMS Setting 저장 후 조회에 실패했습니다.\n해당 현상이 지속될경우 업체에 문의해주세요");
                    }
                }
            }
        }

        public bool setProgramSetting()
        {
            VmsSettingInfo settingInfo = formMainController.selectVmsSetting();

            if (settingInfo != null)
            {
                ComGlobal.vmsSettingInfo = settingInfo;
            }
            else
            {
                MessageBox.Show("VMS 환경설정 조회에 실패했습니다.\n해당 현상이 지속될경우 업체에 문의해주세요");
                return false;
            }
            return true;
        }

        //public bool setclassificationCodeList()
        //{
        //    g_ClassificationCodeDic = new Dictionary<int, ClassForClassification>();

        //    g_ClassificationCodeDic = formMainController.selectClassCodeList();

        //    if (g_ClassificationCodeDic != null)
        //    {

        //        dgvClassView.Rows.Clear();

        //        foreach (var classificationCode in g_ClassificationCodeDic)
        //        {
        //            var classificationCodeRow = classificationCode.Value;

        //            int rowID = dgvClassView.Rows.Add(); //추가하는 새 행의 인덱스 (Add : vitual int value)

        //            dgvClassView.Rows[rowID].Cells[dgvClassNo.Index].Value = classificationCodeRow.classNo;
        //            dgvClassView.Rows[rowID].Cells[dgvClassName.Index].Value = classificationCodeRow.className;
        //            dgvClassView.Rows[rowID].Cells[dgvClassKey.Index].Value = classificationCodeRow.classKey;
        //            dgvClassView.Rows[rowID].Cells[dgvClassCount.Index].Value = 0; //Class가 변경된 시점에선 Tool을 다시 불러와야하기 때문에, 'dgvClassCount' 값은 여기서 넣지 않는다.

        //            if ("False".Equals(classificationCodeRow.classUse))
        //            {
        //                dgvClassView.Rows[rowID].DefaultCellStyle.BackColor = Color.DarkRed;
        //                dgvClassView.Rows[rowID].DefaultCellStyle.ForeColor = Color.White;
        //            }

        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("VMS Classification Code 조회에 실패했습니다.\n해당 현상이 지속될경우 업체에 문의해주세요");
        //        return false;
        //    }
        //    return true;
        //}

        private void btnUserChange_Click(object sender, EventArgs e)
        {
            using (var form = new FormLogin())
            {
                //재로그인 화면은 폼사이즈 변경
                var dialogResult = form.ShowDialog();
                if (dialogResult == DialogResult.OK)
                {
                    createMenuItem();
                    lbUserId.Text = ComGlobal.loggedInUser.UserName;
                }
                else if (dialogResult == DialogResult.Abort)
                {
                    Close();
                }
            }
        }

        private void btnBcrInput_Click(object sender, EventArgs e)
        {
            using (var formBcrInput = new FormBcrInput(this))
            {
                formBcrInput.Owner = this;
                if (ComFormUtill.callModal(this, formBcrInput) == DialogResult.OK)
                {
                    selectWorkInfoDtlTop();
                    selectWorkInfoDtlBottom();
                }
            }
        }

        private void btnSearchJob_Click(object sender, EventArgs e)
        {
            WorkInfoMst param = new WorkInfoMst();

            using (var formSearchJob = new FormSearchWorkInfo(param))
            {
                if (ComFormUtill.callModal(this, formSearchJob) == DialogResult.OK)
                {
                    if (param == null)
                    {
                        MessageBox.Show("LOT 기준 작업정보 설정에 실패하였습니다.");
                        return;
                    }

                    clearLotInfo();

                    lbTool.Text = param.Tool;
                    lbLotId.Text = param.LotNo;
                    lbJobId.Text = param.JobId;
                    lbRecipeId.Text = param.RecipeId;

                    lbTopLayer.Text = param.TopLayer;
                    lbBottomLayer.Text = param.BottomLayer;

                    selectWorkInfoDtlTop();
                    selectWorkInfoDtlBottom();

                    chkTopOkOnly.Enabled = true;
                    chkTopDistinct.Enabled = true;

                    chkBottomOkOnly.Enabled = true;
                    chkBottomDistinct.Enabled = true;

                    btnPnlTopReSearch.Enabled = true;
                    btnPnlBtmReSearch.Enabled = true;

                    drillDataUtill = new ComDrillDataUtill();

                    g_ClassificationTable.setclassificationCodeList();
                    g_ClassificationCodeDic = g_ClassificationTable.GetClassificationCodeDic();
                    //setclassificationCodeList();

                }
            }
        }

        private void controlActivate(bool param)
        {
            chkTopOkOnly.Enabled = param;
            chkTopDistinct.Enabled = param;

            chkBottomOkOnly.Enabled = param;
            chkBottomDistinct.Enabled = param;

            btnPnlTopReSearch.Enabled = param;
            btnPnlBtmReSearch.Enabled = param;

            cbTopSortItem.Enabled = param;
        }

        private bool selectWorkInfoDtlTop()
        {
            WorkInfoMst param = new WorkInfoMst();

            param.Tool = lbTool.Text;
            param.LotNo = lbLotId.Text;
            param.JobId = lbJobId.Text;
            param.RecipeId = lbRecipeId.Text;
            param.Layer = lbTopLayer.Text;
            param.OkOnly = chkTopOkOnly.Checked;
            param.Distinct = chkTopDistinct.Checked;
            param.SortItem = cbTopSortItem.SelectedIndex;

            try
            {
                List<WorkInfoDtl> gridWorkInfoDtlTopListDt = formMainController.selectWorkInfoDtlList(param);
                List<WorkInfoDtl> SortList = new List<WorkInfoDtl>();
                switch (param.SortItem)
                {
                    case 0:
                        SortList = gridWorkInfoDtlTopListDt.OrderBy(x => x.PanelNo).ToList();
                        break;
                    case 1:
                        SortList = gridWorkInfoDtlTopListDt.OrderByDescending(x => x.HDate).ThenByDescending(x => x.HTime).ToList();
                        break;
                }

                /////////////////////인스펙 0일때 처리

                //foreach (var d in SortList)
                //{
                //    if (d.InspectCnt == "0")
                //    {
                //        SaveZeroTempFile(d.HDate, d.LotNo, d.PanelNo, d.Tool, d.Layer, d.JobId, d.RecipeId, true);
                //    }
                //}

                gridWorkInfoDtlTopList.DataSource = SortList;
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }


        private void SaveZeroTempFile(string hdate, string lotno, string panelno, string tool, string layer, string jobid, string recipeid)
        {

            List<List<HoleImageHistory>> ITSlist = new List<List<HoleImageHistory>>();
            List<bool> DefectStrips = new List<bool>();
            string myLotNo = lotno;
            string myPanNo = panelno;

            string FolderYear = hdate.Substring(0, 4);
            string FolderMonth = hdate.Substring(4, 2);
            string FolderDay = hdate.Substring(6, 2);

            if (layer == lbTopLayer.Text)
            {
                state = "T";
            }
            else
            {
                state = "B";
            }

            //// 데이터 파일 저장 경로
            string directoryPath = ComGlobal.vmsSettingInfo.pathImage + "/" + FolderYear + "/" + FolderMonth + "/" + FolderDay + "/"
                + tool + "/" + myLotNo + "/" + myPanNo + "/" + layer + "/CSV/";
            // 폴더가 없다면 폴더 생성
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            // ================= ITS저장 ================= //
            string filePath = Path.Combine(directoryPath, state + "ITS.11");

            File.WriteAllText(filePath, ""); //파일 초기화
            File.AppendAllText(filePath, "0" + "," + myLotNo + "," + myPanNo + "\n");

            int nTotalStripNum = drillDataUtill.stripX;
            for(int i = 0; i < nTotalStripNum; i++)
            {
                File.AppendAllText(filePath, "0" + "," + myLotNo + "," + myPanNo + "," + state + "," + (char)((i + 1) + 64) + "\n");
                File.AppendAllText(filePath, myLotNo + "," + myPanNo + "," + state + "," + (char)((i + 1) + 64) + "," + "EOS\n");
            }

            File.AppendAllText(filePath, myLotNo + "," + myPanNo + "," + state + "," + "EOP\n");

            // =================== Classification 저장 ========================== //
            filePath = Path.Combine(directoryPath, state + "Classification" + ".11");

            File.WriteAllText(filePath, ""); //파일 초기화
            File.AppendAllText(filePath, "Total" + "," + "" + "," + "0" + "\n");

            // ============================ result Data ================================== //
            filePath = Path.Combine(directoryPath, state + "Result" + ".11");

            File.WriteAllText(filePath, ""); //파일 초기화
            File.AppendAllText(filePath, myPanNo + "\n");
            File.AppendAllText(filePath, "300" + "\n");
            File.AppendAllText(filePath, "0" + "\n");
            File.AppendAllText(filePath, "100%" + "\n");
            File.AppendAllText(filePath, "0" + "\n");
            File.AppendAllText(filePath, "0" + "\n");
            File.AppendAllText(filePath, "100%" + "\n");
            File.AppendAllText(filePath, "0" + "\n");
            File.AppendAllText(filePath, lotno + "\n");
            File.AppendAllText(filePath, tool + "\n");
            File.AppendAllText(filePath, jobid + "\n");
            File.AppendAllText(filePath, recipeid + "\n");
            File.AppendAllText(filePath, lbTopLayer.Text + "\n");
            File.AppendAllText(filePath, lbBottomLayer.Text + "\n");
        }


        private bool selectWorkInfoDtlBottom()
        {

            WorkInfoMst param = new WorkInfoMst();

            param.Tool = lbTool.Text;
            param.LotNo = lbLotId.Text;
            param.JobId = lbJobId.Text;
            param.RecipeId = lbRecipeId.Text;
            param.Layer = lbBottomLayer.Text;
            param.OkOnly = chkBottomOkOnly.Checked;
            param.Distinct = chkBottomDistinct.Checked;
            param.SortItem = cbBottomSortItem.SelectedIndex;

            try
            {
                List<WorkInfoDtl> gridWorkInfoDtlBottomListDt = formMainController.selectWorkInfoDtlList(param);
                List<WorkInfoDtl> SortList = new List<WorkInfoDtl>();
                switch (param.SortItem)
                {
                    case 0:
                        SortList = gridWorkInfoDtlBottomListDt.OrderBy(x => x.PanelNo).ToList();
                        break;
                    case 1:
                        SortList = gridWorkInfoDtlBottomListDt.OrderByDescending(x => x.HDate).ThenByDescending(x => x.HTime).ToList();
                        break;
                }                

                gridWorkInfoDtlBottomList.DataSource = SortList;
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!keyingFlag)
            {
                return keyingFlag;
            }

            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right)
            {
                if (g_CurruntImageNo < 0)
                {
                    return false;
                }

                if (DateTime.Now.Subtract(lastKeyPressedTime).TotalMilliseconds < ComGlobal.vmsSettingInfo.delayTime)
                {
                    return true;
                }
                else
                {
                    lastKeyPressedTime = DateTime.Now;
                }

                List<ComDefectImageData> DefectImageList = g_DefectViewListItem.ToList();

                switch (keyData)
                {
                    case Keys.Up:
                        if (g_CurruntImageNo > 9)
                        {
                            g_PreImageNo = g_CurruntImageNo;
                            g_CurruntImageNo -= 9;
                        }
                        else
                        {
                            g_PreImageNo = g_CurruntImageNo;
                            g_CurruntImageNo = 0;
                        }
                        drawDefectViewList();
                        break;
                    case Keys.Left:
                        if (g_CurruntImageNo > 0)
                        {
                            g_PreImageNo = g_CurruntImageNo;
                            g_CurruntImageNo -= 1;
                            drawDefectViewList();
                        }
                        break;
                    case Keys.Down:
                        if (DefectFilter == 1)
                            DefectImageList.RemoveAll(t => t.getHoleImageHistory().bottomSizeResult != "NG");
                        else if (DefectFilter == 2)
                            DefectImageList.RemoveAll(t => t.getHoleImageHistory().areaResult != "NG");

                        if (MirrorFilter == true)
                            DefectImageList.RemoveAll(t => m_MirrorUnit.Contains(ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory())));

                        if (g_CurruntImageNo < DefectImageList.Count - 9)
                        {
                            g_PreImageNo = g_CurruntImageNo;
                            g_CurruntImageNo += 9;
                        }
                        else
                        {
                            g_PreImageNo = g_CurruntImageNo;
                            g_CurruntImageNo = DefectImageList.Count - 1;
                        }
                        drawDefectViewList();
                        break;
                    case Keys.Right:
                        if (DefectFilter == 1)
                            DefectImageList.RemoveAll(t => t.getHoleImageHistory().bottomSizeResult != "NG");
                        else if (DefectFilter == 2)
                            DefectImageList.RemoveAll(t => t.getHoleImageHistory().areaResult != "NG");

                        if (MirrorFilter == true)
                            DefectImageList.RemoveAll(t => m_MirrorUnit.Contains(ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory())));

                        if (g_CurruntImageNo < DefectImageList.Count - 1)
                        {
                            g_PreImageNo = g_CurruntImageNo;
                            g_CurruntImageNo += 1;
                            drawDefectViewList();
                        }
                        break;
                }
            }

            else if (keyData == Keys.A || keyData == Keys.S ||
                     keyData == Keys.D || keyData == Keys.F ||
                     keyData == Keys.Z || keyData == Keys.X ||
                     keyData == Keys.C || keyData == Keys.V ||
                     keyData == Keys.Q || keyData == Keys.W ||
                     keyData == Keys.E || keyData == Keys.R)
            {
                if (g_CurruntImageNo < 0)
                {
                    return false;
                }
                KeyingDefectCode(keyData.ToString());
            }
            else if ((keyData >= Keys.D0 && keyData <= Keys.D9) ||
                       (keyData >= Keys.NumPad1 && keyData <= Keys.NumPad9))
            {
                string tmpKeyData = string.Empty;
                tmpKeyData = keyData.ToString().Substring(keyData.ToString().Length - 1, 1); //마지막 숫자 string 저장

                KeyingDefectCode(tmpKeyData);
            }
            else if (keyData == (Keys.Alt | Keys.Left))
            {
                if (cplPaging.getPageNo() < 2)
                {
                    return false;
                }
                cplPaging.PagePrev();
            }
            else if (keyData == (Keys.Alt | Keys.Right))
            {
                if (cplPaging.getPageNo() == cplPaging.getPageTotalCount())
                {
                    return false;
                }
                cplPaging.PageNext();
            }
            else if (keyData == (Keys.ControlKey | Keys.Control))
            {
                ClassficationCancel();
            }
            else if (keyData == Keys.Tab)
            {
                btnNotDefectSaveAll_Click(this, EventArgs.Empty);
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void KeyingDefectCode(string keyData)
        {
            ClassForClassification classificationCode = null;

            foreach (var classificationCodeItem in g_ClassificationCodeDic)
            {
                if (classificationCodeItem.Value.classKey == keyData)
                {
                    classificationCode = new ClassForClassification();
                    classificationCode = classificationCodeItem.Value;
                }
            }

            if (classificationCode == null)
            {
                return;
            }

            //HoleImageHistory keyingRowData = g_DefectViewListItem[g_CurruntImageNo].getHoleImageHistory();
            List<ComDefectImageData> DefectImageList = g_DefectViewListItem.ToList();

            if (DefectFilter == 1)
            {
                DefectImageList.RemoveAll(t => t.getHoleImageHistory().bottomSizeResult != "NG");
            }
            else if (DefectFilter == 2)
            {
                DefectImageList.RemoveAll(t => t.getHoleImageHistory().areaResult != "NG");
            }

            if (MirrorFilter == true)
            {
                DefectImageList.RemoveAll(t => m_MirrorUnit.Contains(ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory())));
            }

            HoleImageHistory keyingRowData = DefectImageList[g_CurruntImageNo].getHoleImageHistory();

            string beforeClassNo = keyingRowData.defectCode;

            if (beforeClassNo == classificationCode.classNo)
            {
                return;
            }

            //수동으로 죽인 유닛은 판별 불가
            if ("30".Equals(keyingRowData.defectType))
            {
                MessageBox.Show("수동으로 완불처리한 유닛의 HOLE은 분류 진행 불가능합니다.");
                return;
            }

            int nUnit1Defect1 = ComGlobal.vmsSettingInfo.Unit1defect1;
            if (nUnit1Defect1 == 1)
            {
                string unitNumbringKey = ComFormUtill.createUnitNumberingKey(keyingRowData.StripArray_X, keyingRowData.StripArray_Y, keyingRowData.UnitArray_X, keyingRowData.UnitArray_Y);
                foreach (var row in g_DefectViewListDic[unitNumbringKey])
                {
                    HoleImageHistory rowData = row.getHoleImageHistory();
                    if (!string.IsNullOrEmpty(rowData.defectCode) && rowData.defectType.Equals("10"))
                    {
                        MessageBox.Show("이미 불량 처리된 유닛입니다.");
                        return;
                    }
                }
            }

            //조건 : Mirror

            {
                string unitNumbringKey = ComFormUtill.createUnitNumberingKey(keyingRowData.StripArray_X, keyingRowData.StripArray_Y, keyingRowData.UnitArray_X, keyingRowData.UnitArray_Y);
                if (drillDataUtill.defectStateMap[unitNumbringKey] == ComGlobal.DefectType.Mirror)
                {
                    MessageBox.Show("반대면에서 불량 처리된 유닛입니다.");
                    return;
                }
            }

            HoleImageHistory param = keyingRowData;

            param.defectName = classificationCode.className;
            param.defectCode = classificationCode.classNo;
            param.defectType = classificationCode.classType;
            param.defectID = classificationCode.classID;

            if (formMainController.updateHoleImageHistoryClassCode(param))
            {
                //현 디펙 바꾸기
                g_DefectViewListItem[g_CurruntImageNo].setHoleImageHistory(param, getSettingColor(param.defectCode));
                //0522
                //g_DefectViewListItem[g_CurruntImageNo].setHoleImageHistory(param, getSettingColor(param.defectID));

                //changeClassificationCodeCount(param.defectCode, beforeClassNo);
                g_ClassificationTable.changeClassificationCodeCount(param.defectCode, beforeClassNo, lbClassificationCnt);
            }
            else
            {
                MessageBox.Show("불량 분류 데이터 저장중 문제가 발생했습니다.\n오류가 지속될경우 업체에 문의해주세요");
                return;
            }

            if (ComGlobal.vmsSettingInfo.defectUnitPass == 1 && !string.IsNullOrEmpty(param.defectType) && "10".Equals(param.defectType))
            {
                HoleImageHistory skipParam = new HoleImageHistory();

                //불량 이미지 저장

                string Path = "D:/" + param.Tool + "/" + param.defectName + "/";
                if (!Directory.Exists(Path))
                {
                    Directory.CreateDirectory(Path);
                }
                Cv2.ImWrite(Path + param.LotNo + "_" + param.holeID + ".bmp", g_DefectViewListItem[g_CurruntImageNo].GetDefectImage());

                foreach (var classificationCodeItem in g_ClassificationCodeDic)
                {
                    var classificationCodeItemValue = classificationCodeItem.Value;

                    if ("40".Equals(classificationCodeItemValue.classType) && "True".Equals(classificationCodeItemValue.classUse))
                    {
                        skipParam = new HoleImageHistory();
                        skipParam.HDate = keyingRowData.HDate;
                        skipParam.HTime = keyingRowData.HTime;
                        skipParam.LotNo = keyingRowData.LotNo;
                        skipParam.PanelNo = keyingRowData.PanelNo;
                        skipParam.Tool = keyingRowData.Tool;
                        skipParam.Layer = keyingRowData.Layer;
                        skipParam.StripArray_X = keyingRowData.StripArray_X;
                        skipParam.StripArray_Y = keyingRowData.StripArray_Y;
                        skipParam.UnitArray_X = keyingRowData.UnitArray_X;
                        skipParam.UnitArray_Y = keyingRowData.UnitArray_Y;
                        skipParam.defectCode = classificationCodeItemValue.classNo;
                        skipParam.defectType = classificationCodeItemValue.classType;
                        skipParam.defectName = classificationCodeItemValue.className;
                        skipParam.holeID = keyingRowData.holeID;
                        break;
                    }
                }

                if (skipParam == null)
                {
                    MessageBox.Show("Pass 코드가 등록되어 있지 않습니다.\n ClassType 'Pass' 에 해당하는 코드를 등록해주세요");
                    return;
                }

                if (formMainController.updateHoleImageHistoryUnitPass(skipParam))
                {
                    string unitNumbringKey = ComFormUtill.createUnitNumberingKey(skipParam.StripArray_X, skipParam.StripArray_Y, skipParam.UnitArray_X, skipParam.UnitArray_Y);

                    foreach (var row in g_DefectViewListDic[unitNumbringKey])
                    {
                        HoleImageHistory rowData = row.getHoleImageHistory();

                        if (rowData.holeID != keyingRowData.holeID && string.IsNullOrEmpty(rowData.defectCode))
                        {
                            //if (ComGlobal.vmsSettingInfo.Unit1defect1 == 1 || (ComGlobal.vmsSettingInfo.Unit1defect1 == -1 && string.IsNullOrEmpty(rowData.defectCode)))
                            //{
                            rowData.defectCode = skipParam.defectCode;
                            rowData.defectType = skipParam.defectType;
                            rowData.defectName = skipParam.defectName;
                            row.setHoleImageHistory(rowData, getSettingColor(skipParam.defectCode));
                            //}
                        }
                    }

                    g_PreImageNo = g_CurruntImageNo;
                    for (int i = g_CurruntImageNo; i < g_DefectViewListItem.Length - 1; i++)
                    {
                        HoleImageHistory CurrentData = g_DefectViewListItem[i].getHoleImageHistory();
                        HoleImageHistory NextData = g_DefectViewListItem[i + 1].getHoleImageHistory();
                        string CurrentKey = ComFormUtill.createUnitNumberingKey(CurrentData.StripArray_X, CurrentData.StripArray_Y, CurrentData.UnitArray_X, CurrentData.UnitArray_Y);
                        string NextKey = ComFormUtill.createUnitNumberingKey(NextData.StripArray_X, NextData.StripArray_Y, NextData.UnitArray_X, NextData.UnitArray_Y);
                        if (CurrentKey == NextKey && g_CurruntImageNo < g_DefectViewListItem.Length - 1)
                        {
                            g_CurruntImageNo++;
                        }
                        else
                            break;
                    }
                    if (g_CurruntImageNo < g_DefectViewListItem.Length - 1)
                        g_CurruntImageNo++;
                }
                else
                {
                    MessageBox.Show("Defect Unit Pass 처리중 문제가 발생하였습니다.");
                }

                //setClassificationCodeCount();
                g_ClassificationTable.setClassificationCodeCount(g_DefectViewListItem, lbClassificationCnt);

            }
            //20 pass
            else if (!string.IsNullOrEmpty(param.defectType) && "20".Equals(param.defectType))
            {

                string result = formMainController.selectUnitNotDefectPassCancelChk(param);

                if (result == null)
                {
                }
                else if ("Y".Equals(result))
                {
                    btnPassCancel_Click(null, null);
                    MessageBox.Show("현재 유닛에 불량판별된 Hole이 없이 Pass된 Hole이 존재하여\nPass Cancel이 실행되었습니다.");
                }

            }
            drawDefectViewList();
        }

        private Color getSettingColor(string defectCode)
        {
            Color color;

            if (string.IsNullOrEmpty(defectCode))
            {
                string colorName = ComGlobal.vmsSettingInfo.nomalColor;

                color = string.IsNullOrEmpty(colorName) ? Color.DarkGray : Color.FromName(colorName);
            }
            else
            {
                int idx = int.Parse(defectCode);
                string classType = g_ClassificationCodeDic[idx].classType;
                classType = string.IsNullOrEmpty(classType) ? "" : classType;

                if ("10".Equals(classType) || "40".Equals(classType))
                {
                    string colorName = ComGlobal.vmsSettingInfo.defectColor;

                    color = string.IsNullOrEmpty(colorName) ? Color.Red : Color.FromName(colorName);
                }
                else if ("20".Equals(classType))
                {
                    string colorName = ComGlobal.vmsSettingInfo.notDefectColor;

                    color = string.IsNullOrEmpty(colorName) ? Color.LimeGreen : Color.FromName(colorName);
                }
                else if ("30".Equals(classType))
                {
                    string colorName = ComGlobal.vmsSettingInfo.manualKillColor;

                    color = string.IsNullOrEmpty(colorName) ? Color.DarkOrange : Color.FromName(colorName);
                }
                else
                {
                    string colorName = ComGlobal.vmsSettingInfo.nomalColor;

                    color = string.IsNullOrEmpty(colorName) ? Color.DarkGray : Color.FromName(colorName);
                }
            }

            return color;
        }

        //public void changeClassificationCodeCount(string nextClassNo, string beforeClassNo)
        //{
        //    int classificationCnt = 0;
        //    foreach (DataGridViewRow row in dgvClassView.Rows)
        //    {
        //        var classNo = row.Cells[dgvClassNo.Index].Value.ToString();
        //        if (classNo == nextClassNo)
        //        {
        //            int tmpAfter = Convert.ToInt32(row.Cells[dgvClassCount.Index].Value);
        //            tmpAfter++;
        //            row.Cells[dgvClassCount.Index].Value = tmpAfter;
        //        }
        //        else if (classNo == beforeClassNo) //beforeClassName이 ""인 경우 아무런 변화 X
        //        {
        //            int tmpBefore = Convert.ToInt32(row.Cells[dgvClassCount.Index].Value);
        //            if (tmpBefore > 0)
        //            {
        //                tmpBefore--;
        //                row.Cells[dgvClassCount.Index].Value = tmpBefore;
        //            }
        //        }
        //        classificationCnt+=int.Parse(row.Cells[dgvClassCount.Index].Value.ToString());
        //    }

        //    lbClassificationCnt.Text = classificationCnt.ToString();
        //}

        //public void setClassificationCodeCount()
        //{
        //    int countDefect = 0;

        //    int classificationCnt = 0;

        //    foreach (var classificationCode in g_ClassificationCodeDic)
        //    {

        //        countDefect = default(int);

        //        for (int j = 0; j < g_DefectViewListItem.Count(); j++)
        //        {
        //            HoleImageHistory rowData = g_DefectViewListItem[j].getHoleImageHistory();
        //            if (rowData.defectCode == classificationCode.Value.classNo)
        //            {
        //                countDefect++;
        //            }
        //        }

        //        foreach (DataGridViewRow row in dgvClassView.Rows)
        //        {
        //            if (row.Cells[dgvClassNo.Index].Value.ToString() == classificationCode.Value.classNo)
        //            {
        //                row.Cells[dgvClassCount.Index].Value = countDefect;
        //            }
        //        }

        //        classificationCnt += countDefect;
        //    }
        //    lbClassificationCnt.Text = classificationCnt.ToString();
        //}

        private void btnPnlTopReSearch_Click(object sender, EventArgs e)
        {
            selectWorkInfoDtlTop();
        }

        private void btnPnlBtmReSearch_Click(object sender, EventArgs e)
        {
            selectWorkInfoDtlBottom();
        }

        private void btnImageSize_Click(object sender, EventArgs e)
        {
            if (g_DefectViewListItem == null || g_DefectViewListItem.Count() < 1)
            {
                MessageBox.Show("조회된 데이터가 없습니다.");
                return;
            }

            zoomRatio += 0.5f;

            if (zoomRatio >= 3.5f)
            {
                zoomRatio = 1.0f;
                holeImageWidth = holeImageWidthStandard;
                holeImageHeight = holeImageHeightStandard;
            }
            else if (zoomRatio == 2.5f)
            {
                zoomRatio += 0.5f;
            }

            holeImageWidth = (int)(holeImageWidthStandard * zoomRatio);
            holeImageHeight = (int)(holeImageHeightStandard * zoomRatio);

            btnImageSize.Text = zoomRatio.ToString();

            SetDefectImageViewArea();
            drawDefectViewList();

            //g_DefectViewListItem[0].Select(); //Keying으로 앞 페이지 이동 시, 마지막 PictureBox 활성화
        }

        private void btnPassCancel_Click(object sender, EventArgs e)
        {
            if (g_DefectViewListItem == null || g_DefectViewListItem.Count() < 1)
            {
                MessageBox.Show("조회된 데이터가 없습니다.");
                return;
            }

            if (g_CurruntImageNo < 0)
            {
                MessageBox.Show("선택된 데이터가 없습니다.");
                return;
            }

            HoleImageHistory currentRowData = g_DefectViewListItem[g_CurruntImageNo].getHoleImageHistory();

            HoleImageHistory skipPassParam = new HoleImageHistory();
            skipPassParam.HDate = currentRowData.HDate;
            skipPassParam.HTime = currentRowData.HTime;
            skipPassParam.StripArray_X = currentRowData.StripArray_X;
            skipPassParam.StripArray_Y = currentRowData.StripArray_Y;
            skipPassParam.UnitArray_X = currentRowData.UnitArray_X;
            skipPassParam.UnitArray_Y = currentRowData.UnitArray_Y;

            if (formMainController.updateHoleImageHistoryUnitPassCancel(skipPassParam))
            {
                int passItemCount = 0;

                string unitNumbringKey = ComFormUtill.createUnitNumberingKey(currentRowData.StripArray_X, currentRowData.StripArray_Y, currentRowData.UnitArray_X, currentRowData.UnitArray_Y);

                foreach (var row in g_DefectViewListDic[unitNumbringKey])
                {
                    HoleImageHistory rowData = row.getHoleImageHistory();

                    if ("40".Equals(rowData.defectType))
                    {
                        passItemCount++;
                        rowData.defectCode = "";
                        rowData.defectType = "";
                        rowData.defectName = "";

                        if (drillDataUtill.defectStateMap[unitNumbringKey] != ComGlobal.DefectType.Mirror)
                            row.setHoleImageHistory(rowData, getSettingColor(rowData.defectCode));
                        else
                            row.setHoleImageHistory(rowData, Color.FromName(ComGlobal.vmsSettingInfo.OtherSideColor));
                    }
                }

                //setClassificationCodeCount();
                g_ClassificationTable.setClassificationCodeCount(g_DefectViewListItem, lbClassificationCnt);

                if (passItemCount < 1)
                {
                    MessageBox.Show(currentRowData.StripArray_X + "." + currentRowData.StripArray_Y + "." + currentRowData.UnitArray_X + "." + currentRowData.UnitArray_Y + " 번호 유닛에 Pass된 Hole이 존재하지 않습니다.");
                }
                else
                {
                    MessageBox.Show(currentRowData.StripArray_X + "." + currentRowData.StripArray_Y + "." + currentRowData.UnitArray_X + "." + currentRowData.UnitArray_Y + " 번호 유닛에 " + passItemCount + "개 Pass된 Hole 취소되었습니다.");
                    drawDefectViewList();
                }
            }
            else
            {
                MessageBox.Show("해당 유닛에 Pass 처리된 항목이 없거나 Pass Cancel 처리중 문제가 발생하였습니다.");
            }

        }

        private void btnClassificationCancelAll_Click(object sender, EventArgs e)
        {
            if (g_DefectViewListItem == null || g_DefectViewListItem.Count() < 1)
            {
                MessageBox.Show("조회된 데이터가 없습니다.");
                return;
            }

            HoleImageHistory param = new HoleImageHistory();

            param.HDate = lbHDate.Text;
            param.HTime = lbHTime.Text;

            if (string.IsNullOrEmpty(param.HDate) || string.IsNullOrEmpty(param.HTime))
            {
                MessageBox.Show("분류 취소를 위한 작업정보가 존재하지 않습니다.");
                return;
            }

            if (MessageBox.Show("분류 일괄 취소를 진행하시겠습니까?", "알림", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
            {
                return;
            }

            if (formMainController.updateHoleImageHistoryClassificationCancel(param))
            {

                for (int i = 0; i < g_DefectViewListItem.Count(); i++)
                {
                    HoleImageHistory rowData = g_DefectViewListItem[i].getHoleImageHistory();
                    string unitNumbringKey = ComFormUtill.createUnitNumberingKey(rowData.StripArray_X, rowData.StripArray_Y, rowData.UnitArray_X, rowData.UnitArray_Y);
                    if ("30".Equals(rowData.defectType))
                    {
                        continue;
                    }
                    rowData.defectCode = "";
                    rowData.defectID = "";
                    rowData.defectName = "";
                    rowData.defectType = "";

                    if (drillDataUtill.defectStateMap[unitNumbringKey] != ComGlobal.DefectType.Mirror)
                        g_DefectViewListItem[i].setHoleImageHistory(rowData, getSettingColor(rowData.defectCode));
                    else
                        g_DefectViewListItem[i].setHoleImageHistory(rowData, Color.FromName(ComGlobal.vmsSettingInfo.OtherSideColor));
                }

                //setClassificationCodeCount();
                g_ClassificationTable.setClassificationCodeCount(g_DefectViewListItem, lbClassificationCnt);


                List<System.Drawing.Point> SkipData = new List<System.Drawing.Point>();
                g_PanelDefectMap = drillDataUtill.createPanelDefectMap(g_DrillDataGroup, g_InspectResultGroup, g_InspectResultGroupSub, g_PanelMap.Clone(), LoadSkipData, m_SkipData, lbPanelNo.Text);
                pbPnlDftUnitMap.Image = g_PanelDefectMap.ToBitmap();
                //pbPnlDftUnitMap.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

                if (g_CurruntImageNo > -1)
                {
                    //g_DefectViewListItem[g_CurruntImageNo].Select();
                    drawDefectViewList();
                }

                MessageBox.Show("불량 분류 일괄 취소 완료되었습니다.");

            }
            else
            {
                MessageBox.Show("불량 분류가 진행되지 않은 자료이거나\n불량 분류 일괄 취소중 문제가 발생했습니다.");
                return;
            }
        }

        private void btnNotDefectSaveAll_Click(object sender, EventArgs e)
        {
            if (g_DefectViewListItem == null || g_DefectViewListItem.Count() < 1)
            {
                MessageBox.Show("조회된 데이터가 없습니다.");
                //return;
            }

            ClassForClassification classCode = new ClassForClassification();

            using (var formSelectNotDefectCode = new FormSelectNotDefectCode(classCode))
            {
                formSelectNotDefectCode.Owner = this;
                if (ComFormUtill.callModal(this, formSelectNotDefectCode) == DialogResult.OK)
                {
                    if (string.IsNullOrEmpty(classCode.classNo))
                    {
                        MessageBox.Show("분류코드 반환에 실패하여 일괄처리 할 수 없습니다.");
                        return;
                    }

                    HoleImageHistory param = new HoleImageHistory();
                    param.HDate = lbHDate.Text;
                    param.HTime = lbHTime.Text;
                    param.defectCode = classCode.classNo;

                    SaveTemporaryFile();

                    if (formMainController.updateHoleImageHistoryNotDefectAll(param))
                    {
                        for (int i = 0; i < g_DefectViewListItem.Count(); i++)
                        {
                            HoleImageHistory rowData = g_DefectViewListItem[i].getHoleImageHistory();
                            string numbringKey = ComFormUtill.createUnitNumberingKey(rowData.StripArray_X, rowData.StripArray_Y, rowData.UnitArray_X, rowData.UnitArray_Y);
                            if (!string.IsNullOrEmpty(rowData.defectCode))
                            {
                                continue;
                            }

                            rowData.defectName = classCode.className;
                            rowData.defectCode = classCode.classNo;
                            rowData.defectType = classCode.classType;

                            if (drillDataUtill.defectStateMap[numbringKey] != ComGlobal.DefectType.Mirror)
                                g_DefectViewListItem[i].setHoleImageHistory(rowData, getSettingColor(rowData.defectCode));
                            else
                                g_DefectViewListItem[i].setHoleImageHistory(rowData, Color.FromName(ComGlobal.vmsSettingInfo.OtherSideColor));

                        }
                        //setClassificationCodeCount();
                        g_ClassificationTable.setClassificationCodeCount(g_DefectViewListItem, lbClassificationCnt);

                        List<System.Drawing.Point> SkipData = new List<System.Drawing.Point>();
                        g_PanelDefectMap = drillDataUtill.createPanelDefectMap(g_DrillDataGroup, g_InspectResultGroup, g_InspectResultGroupSub, g_PanelMap.Clone(), LoadSkipData, m_SkipData, lbPanelNo.Text);
                        pbPnlDftUnitMap.Image = g_PanelDefectMap.ToBitmap();
                        //pbPnlDftUnitMap.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

                        if (g_CurruntImageNo > -1)
                        {
                            //g_DefectViewListItem[g_CurruntImageNo].Select();
                            drawDefectViewList();
                        }
                    }

                }
            }

        }

        private void SaveTemporaryFile()
        {
            //================= ITS저장 =================//
            List<List<HoleImageHistory>> ITSlist = new List<List<HoleImageHistory>>();
            List<bool> DefectStrips = new List<bool>();
            string myLotNo = lbLotId.Text;
            string myPanNo = lbPanelNo.Text;

            // 이물 목록 리스트에 추가
            int totaldefect = 0;

            int nStripNum = drillDataUtill.stripX;
            for(int i = 0 ; i < nStripNum; i++)
                ITSlist.Add(new List<HoleImageHistory>());

            for (int i = 0; i < g_DefectViewListItem.Count(); i++)
            {
                //// 스트립어레이만큼 리스트 공간 확보
                //if (ITSlist.Count < g_DefectViewListItem[i].m_RawData.StripArray_X)
                //{
                //    //for (int j = 0; j <= (g_DefectViewListItem[i].m_RawData.StripArray_X - ITSlist.Count)+1; j++)
                //    //{
                //    //    while(g_DefectViewListItem[i].m_RawData.StripArray_X < ITSlist.Count)
                //    //        ITSlist.Add(new List<HoleImageHistory>());       
                //    //}
                //    while (g_DefectViewListItem[i].m_RawData.StripArray_X > ITSlist.Count - 1)
                //    {
                //        ITSlist.Add(new List<HoleImageHistory>());
                //    }
                //}
                // 스트립어레이 구분, 빨간색중 PASS제외 추가
                if (g_DefectViewListItem[i].GetDefectColor() == Color.Red && g_DefectViewListItem[i].m_RawData.defectName != "PassDefect")
                {
                    ITSlist[g_DefectViewListItem[i].m_RawData.StripArray_X - 1].Add(g_DefectViewListItem[i].m_RawData);
                    totaldefect++;
                }
            }

            string FolderYear = lbHDate.Text.Substring(0, 4);
            string FolderMonth = lbHDate.Text.Substring(4, 2);
            string FolderDay = lbHDate.Text.Substring(6, 2);

            //// 데이터 파일 저장 경로
            string directoryPath = ComGlobal.vmsSettingInfo.pathImage + "/" + FolderYear + "/" + FolderMonth + "/" + FolderDay + "/"
                + lbTool.Text + "/" + myLotNo + "/" + myPanNo + "/" + lbLayer.Text + "/CSV/";

            //// 데이터 파일 저장 경로 - 원본
            //string directoryPath = ComGlobal.vmsSettingInfo.pathImage + "/" + DateTime.Now.Year.ToString() + "/" + DateTime.Now.Month.ToString("00") + "/" + DateTime.Now.Day.ToString("00") + "/"
            //    + lbTool.Text + "/" + myLotNo + "/" + myPanNo + "/" + lbLayer.Text + "/CSV/";

            string filePath = Path.Combine(directoryPath, state + "ITS.11");

            // 폴더가 없다면 폴더 생성
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            File.WriteAllText(filePath, ""); //파일 초기화

            // 첫 줄
            File.AppendAllText(filePath, totaldefect.ToString() + "," + myLotNo + "," + myPanNo + "\n");
            //내용
            int count = 1;
            foreach (var data in ITSlist)
            {
                File.AppendAllText(filePath, data.Count.ToString() + "," + myLotNo + "," + myPanNo + "," + state + "," + (char)(count + 64) + "\n");
                foreach (var D in data)
                {
                    File.AppendAllText(filePath, D.LotNo + "," + D.PanelNo + "," + state + "," + (char)(count + 64) + "," + D.UnitArray_Y + "," + D.UnitArray_X + "," + D.defectID + "," + ((float)D.PosX / 1000).ToString() + "," + ((float)D.PosY / 1000).ToString() + "\n");
                }
                File.AppendAllText(filePath, myLotNo + "," + myPanNo + "," + state + "," + (char)(count + 64) + "," + "EOS\n");
                count++;
            }
            File.AppendAllText(filePath, myLotNo + "," + myPanNo + "," + state + "," + "EOP\n");

            // =================== Classification 저장 ==========================//
            filePath = Path.Combine(directoryPath, state + "Classification" + ".11");
            File.WriteAllText(filePath, ""); //파일 초기화

            foreach (var D in g_ClassificationCodeDic)
            {
                DataGridViewRow g = g_ClassificationTable.GetClassificationCount(D.Value.className);
                //count가 0이 아닌 정보만 입력
                if (g != null)
                {
                    File.AppendAllText(filePath, g.Cells[1].Value + "," + D.Value.classID + "," + g.Cells[3].Value + "\n");
                }
            }

            string TotalNum = lbClassificationCnt.Text;

            File.AppendAllText(filePath, "Total" + "," + "" + "," + TotalNum + "\n");
            // ============================ result Data ================================== //
            filePath = Path.Combine(directoryPath, state + "Result" + ".11");
            File.WriteAllText(filePath, ""); //파일 초기화

            File.AppendAllText(filePath, myPanNo + "\n");
            File.AppendAllText(filePath, g_UnitMapDic.Count.ToString() + "\n");
            File.AppendAllText(filePath, totaldefect.ToString() + "\n");
            File.AppendAllText(filePath, ((int)(100 - (float)totaldefect / (float)g_UnitMapDic.Count * 100)).ToString() + "%\n");
            File.AppendAllText(filePath, g_StripMapDic.Count.ToString() + "\n");
            File.AppendAllText(filePath, "0" + "\n");   /////////////////////////////////////////////////////////////스트립디펙
            File.AppendAllText(filePath, "100%" + "\n");
            File.AppendAllText(filePath, "0" + "\n"); // 디펙패널 ?
            File.AppendAllText(filePath, lbLotId.Text + "\n");
            File.AppendAllText(filePath, lbTool.Text + "\n");
            File.AppendAllText(filePath, lbJobId.Text + "\n");
            File.AppendAllText(filePath, lbRecipeId.Text + "\n");
            File.AppendAllText(filePath, lbTopLayer.Text + "\n");
            File.AppendAllText(filePath, lbBottomLayer.Text + "\n");
        }

        private void btnImageDownload_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(ComGlobal.vmsSettingInfo.pathImage))
            {
                MessageBox.Show("환경설정 내 검사 이미지 경로가 설정되지 않았습니다.");
                return;
            }

            string imageDownloadPath = ComGlobal.vmsSettingInfo.pathImageDownload;

            if (string.IsNullOrEmpty(imageDownloadPath))
            {
                MessageBox.Show("환경설정 내 이미지 다운로드 경로가 설정되지 않았습니다.");
                return;
            }

            if (string.IsNullOrEmpty(lbHDate.Text))
            {
                MessageBox.Show("데이터를 조회 후 Image Download 를 진행해주세요");
                return;
            }

            if (g_DefectViewListItem.Count() == 0)
            {
                MessageBox.Show("데이터를 조회 후 Image Download 를 진행해주세요");
                return;
            }

            try
            {

                WorkInfoDtl param = new WorkInfoDtl();
                param.Tool = lbTool.Text;
                param.LotNo = lbLotId.Text;
                param.PanelNo = lbPanelNo.Text;
                param.Layer = lbLayer.Text;
                param.HDate = lbHDate.Text;
                param.HTime = lbHTime.Text;

                string imagePath = ComFormUtill.createInspectImagePath(ComGlobal.vmsSettingInfo.pathImage, param);

                imageDownloadPath += @"\";
                imageDownloadPath += param.Tool;
                imageDownloadPath += "_";
                imageDownloadPath += param.LotNo;
                imageDownloadPath += "_";
                imageDownloadPath += param.PanelNo;
                imageDownloadPath += "_";
                imageDownloadPath += param.Layer;
                imageDownloadPath += "_";
                imageDownloadPath += param.HDate;
                imageDownloadPath += "_";
                imageDownloadPath += param.HTime;
                imageDownloadPath += "_";
                imageDownloadPath += DateTime.Now.ToString("yyyyMMdd") + DateTime.Now.ToString("hhmmss");
                DirectoryInfo downloadDi = new DirectoryInfo(imageDownloadPath);

                if (!downloadDi.Exists)
                {
                    downloadDi.Create();
                }

                for (int i = 0; i < g_DefectViewListItem.Count(); i++)
                {
                    HoleImageHistory rowData = g_DefectViewListItem[i].getHoleImageHistory();
                    string pathFileName = @"\" + rowData.imagePath;
                    string orgImagePath = imagePath + pathFileName;

                    string imageClassPath = @"\" + (string.IsNullOrEmpty(rowData.defectName) ? "NON_CLASSIFICATION" : rowData.defectName);

                    DirectoryInfo imageClassPathDi = new DirectoryInfo(imageDownloadPath + imageClassPath);

                    if (!imageClassPathDi.Exists)
                    {
                        imageClassPathDi.Create();
                    }

                    string downloadImagePath = imageDownloadPath + imageClassPath + pathFileName;

                    if (File.Exists(orgImagePath))
                    {
                        File.Copy(orgImagePath, downloadImagePath);
                    }
                    else
                    {
                        throw new Exception(orgImagePath + "경로에 검사 이미지 파일이 존재하지 않습니다.");
                    }

                }

                ZipFile.CreateFromDirectory(imageDownloadPath, imageDownloadPath + ".zip");

                MessageBox.Show("Image Download Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Image Download Failed\n" + ex.Message);
            }
            finally
            {
                DirectoryInfo tempImageDi = new DirectoryInfo(imageDownloadPath);
                if (tempImageDi.Exists)
                {
                    Directory.Delete(tempImageDi.FullName, true);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void gridWorkInfoDtlTopList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            state = "T";
            if (e.RowIndex < 0)
            {
                return;
            }

            if (gridWorkInfoDtlTopList.CurrentRow.Cells["TopInspectResult"].Value.ToString() == "NG")
            {
                FormComAlarm Dlg = new FormComAlarm();
                Dlg.SetAlarmMessage("NG Data Open", "InspectData Not Exist!\nCheck IPU Inspect Result");
                Dlg.ShowDialog();
            }
            else
            {
                ComWaitUtill comWaitUtill = new ComWaitUtill();
                comWaitUtill.Show(this);

                WorkInfoDtl param = new WorkInfoDtl();
                param.Tool = lbTool.Text;
                param.LotNo = lbLotId.Text;
                param.JobId = lbJobId.Text;
                param.RecipeId = lbRecipeId.Text;
                param.Layer = gridWorkInfoDtlTopList.CurrentRow.Cells["TopLayer"].Value == null ? "" : gridWorkInfoDtlTopList.CurrentRow.Cells["TopLayer"].Value.ToString();
                param.PanelNo = gridWorkInfoDtlTopList.CurrentRow.Cells["TopPanelNo"].Value == null ? "" : gridWorkInfoDtlTopList.CurrentRow.Cells["TopPanelNo"].Value.ToString();
                param.HDate = gridWorkInfoDtlTopList.CurrentRow.Cells["TopHDate"].Value == null ? "" : gridWorkInfoDtlTopList.CurrentRow.Cells["TopHDate"].Value.ToString();
                param.HTime = gridWorkInfoDtlTopList.CurrentRow.Cells["TopHTime"].Value == null ? "" : gridWorkInfoDtlTopList.CurrentRow.Cells["TopHTime"].Value.ToString();

                DataGridViewRow SubGridRow = new DataGridViewRow();
                foreach (DataGridViewRow D in gridWorkInfoDtlBottomList.Rows)
                {
                    if (D.Cells["BtmPanelNo"].Value.ToString() == param.PanelNo)
                    {
                        SubGridRow = D;
                        break;
                    }
                }

                WorkInfoDtl paramSub = null;
                if (SubGridRow.Cells.Count > 0)
                {
                    paramSub = new WorkInfoDtl();
                    paramSub.Tool = lbTool.Text;
                    paramSub.LotNo = lbLotId.Text;
                    paramSub.JobId = lbJobId.Text;
                    paramSub.RecipeId = lbRecipeId.Text;
                    paramSub.Layer = SubGridRow.Cells["BtmLayer"].Value == null ? "" : SubGridRow.Cells["BtmLayer"].Value.ToString();
                    paramSub.PanelNo = SubGridRow.Cells["BtmPanelNo"].Value == null ? "" : SubGridRow.Cells["BtmPanelNo"].Value.ToString();
                    paramSub.HDate = SubGridRow.Cells["BtmHDate"].Value == null ? "" : SubGridRow.Cells["BtmHDate"].Value.ToString();
                    paramSub.HTime = SubGridRow.Cells["BtmHTime"].Value == null ? "" : SubGridRow.Cells["BtmHTime"].Value.ToString();
                }
                selectInspectHoleList(param, paramSub);

                comWaitUtill.Close();
            }
        }

        private void gridWorkInfoDtlBottomList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            state = "B";
            if (e.RowIndex < 0)
            {
                return;
            }

            if (gridWorkInfoDtlBottomList.CurrentRow.Cells["btmResult"].Value.ToString() == "NG")
            {
                FormComAlarm Dlg = new FormComAlarm();
                Dlg.SetAlarmMessage("NG Data Open", "InspectData Not Exist!\nCheck IPU Inspect Result");
                Dlg.ShowDialog();
            }
            else
            {
                ComWaitUtill comWaitUtill = new ComWaitUtill();
                comWaitUtill.Show(this);

                WorkInfoDtl param = new WorkInfoDtl();
                param.Tool = lbTool.Text;
                param.LotNo = lbLotId.Text;
                param.JobId = lbJobId.Text;
                param.RecipeId = lbRecipeId.Text;
                param.Layer = gridWorkInfoDtlBottomList.CurrentRow.Cells["BtmLayer"].Value == null ? "" : gridWorkInfoDtlBottomList.CurrentRow.Cells["BtmLayer"].Value.ToString();
                param.PanelNo = gridWorkInfoDtlBottomList.CurrentRow.Cells["BtmPanelNo"].Value == null ? "" : gridWorkInfoDtlBottomList.CurrentRow.Cells["BtmPanelNo"].Value.ToString();
                param.HDate = gridWorkInfoDtlBottomList.CurrentRow.Cells["BtmHDate"].Value == null ? "" : gridWorkInfoDtlBottomList.CurrentRow.Cells["BtmHDate"].Value.ToString();
                param.HTime = gridWorkInfoDtlBottomList.CurrentRow.Cells["BtmHTime"].Value == null ? "" : gridWorkInfoDtlBottomList.CurrentRow.Cells["BtmHTime"].Value.ToString();

                DataGridViewRow SubGridRow = new DataGridViewRow();
                foreach (DataGridViewRow D in gridWorkInfoDtlTopList.Rows)
                {
                    if (D.Cells["TopPanelNo"].Value.ToString() == param.PanelNo)
                    {
                        SubGridRow = D;
                        break;
                    }
                }

                WorkInfoDtl paramSub = null;
                if (SubGridRow.Cells.Count > 0)
                {
                    paramSub = new WorkInfoDtl();
                    paramSub.Tool = lbTool.Text;
                    paramSub.LotNo = lbLotId.Text;
                    paramSub.JobId = lbJobId.Text;
                    paramSub.RecipeId = lbRecipeId.Text;
                    paramSub.Layer = SubGridRow.Cells["TopLayer"].Value == null ? "" : SubGridRow.Cells["TopLayer"].Value.ToString();
                    paramSub.PanelNo = SubGridRow.Cells["TopPanelNo"].Value == null ? "" : SubGridRow.Cells["TopPanelNo"].Value.ToString();
                    paramSub.HDate = SubGridRow.Cells["TopHDate"].Value == null ? "" : SubGridRow.Cells["TopHDate"].Value.ToString();
                    paramSub.HTime = SubGridRow.Cells["TopHTime"].Value == null ? "" : SubGridRow.Cells["TopHTime"].Value.ToString();
                }
                selectInspectHoleList(param, paramSub);

                comWaitUtill.Close();
            }
        }

        private void selectInspectHoleList(WorkInfoDtl param, WorkInfoDtl paramSub)
        {
            try
            {
                clearPanelInfo();

                g_DrillDataGroup = new InspectResultGroup();
                Dictionary<string, object> result = formMainController.selectWorkInfoDtl(param);
                Dictionary<string, object> resultSub = paramSub != null ? formMainController.selectWorkInfoDtl(paramSub) : null;
                if (result != null)
                {
                    WorkInfoDtl workInfoDtl = (WorkInfoDtl)result["workInfoDtl"];
                    List<HoleImageHistory> holeImageHistoryList = (List<HoleImageHistory>)result["HoleImageHistoryList"];
                    List<HoleImageHistory> holeImageHistoryListSub = resultSub != null ? (List<HoleImageHistory>)resultSub["HoleImageHistoryList"] : null;

                    if (workInfoDtl == null)
                    {
                        MessageBox.Show("Panel/Layer 기준 작업정보 조회에 실패하였습니다.");
                        return;
                    }

                    if (holeImageHistoryList == null)
                    {
                        MessageBox.Show("검출 Hole 조회에 실패하였습니다.");
                        return;
                    }

                    lbPanelNo.Text = workInfoDtl.PanelNo;
                    lbHDate.Text = workInfoDtl.HDate;
                    lbHTime.Text = workInfoDtl.HTime;
                    lbLayer.Text = workInfoDtl.Layer;
                    lbInspectCnt.Text = workInfoDtl.InspectCnt;
                    lbClassificationCnt.Text = workInfoDtl.ClassificationCnt;

                    SetDefectImageViewArea();

                    string imagePath = ComFormUtill.createInspectImagePath(ComGlobal.vmsSettingInfo.pathImage, workInfoDtl);
                    //ComDefectImageData[] defectViewListItem = new ComDefectImageData[holeImageHistoryList.Count()];
                    ComDefectImageData[] defectViewListItem = null;

                    defectViewListItem = GetDefectImageFromBinaryFile(holeImageHistoryList, imagePath, workInfoDtl);

                    if (defectViewListItem == null)
                    {
                        defectViewListItem = new ComDefectImageData[holeImageHistoryList.Count()];
                        for (int i = 0; i < holeImageHistoryList.Count(); i++)
                        {
                            HoleImageHistory rowData = holeImageHistoryList[i];
                            string numbringKey = ComFormUtill.createUnitNumberingKey(rowData.StripArray_X, rowData.StripArray_Y, rowData.UnitArray_X, rowData.UnitArray_Y);

                            string pathFileName = @"\" + holeImageHistoryList[i].imagePath;
                            holeImageHistoryList[i].imagePath = imagePath + pathFileName;

                            ComDefectImageData TmpDefectImageData = new ComDefectImageData();

                            TmpDefectImageData.imageNo = i;
                            TmpDefectImageData.setHoleImageHistory(holeImageHistoryList[i], Color.FromName(holeImageHistoryList[i].defectCode));


                            if (!TmpDefectImageData.GetImage()) //ucPictureBox content 표시
                            {
                                return;
                            }
                            defectViewListItem[i] = TmpDefectImageData;
                        }
                    }
                    //for (int i = 0; i < holeImageHistoryList.Count(); i++)
                    //{
                    //    HoleImageHistory rowData = holeImageHistoryList[i];
                    //    string numbringKey = ComFormUtill.createUnitNumberingKey(rowData.StripArray_X, rowData.StripArray_Y, rowData.UnitArray_X, rowData.UnitArray_Y);

                    //    string pathFileName = @"\" + holeImageHistoryList[i].imagePath;
                    //    holeImageHistoryList[i].imagePath = imagePath + pathFileName;

                    //    ComDefectImageData TmpDefectImageData = new ComDefectImageData();

                    //    TmpDefectImageData.imageNo = i;
                    //    TmpDefectImageData.setHoleImageHistory(holeImageHistoryList[i], getSettingColor(holeImageHistoryList[i].defectCode));

                    //    if (!TmpDefectImageData.GetImage()) //ucPictureBox content 표시
                    //    {
                    //        return;
                    //    }
                    //    defectViewListItem[i] = TmpDefectImageData;
                    //}

                    var defectViewListGroup = defectViewListItem.GroupBy(t => ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory().StripArray_X
                                                                                                                 , t.getHoleImageHistory().StripArray_Y
                                                                                                                 , t.getHoleImageHistory().UnitArray_X
                                                                                                                 , t.getHoleImageHistory().UnitArray_Y));

                    g_DefectViewListDic = defectViewListGroup.ToDictionary(group => group.Key, group => group.ToList());

                    int nListIndex = 0;
                    foreach (var Data in g_DefectViewListDic)
                    {
                        for (int i = 0; i < Data.Value.Count; i++)
                        {
                            defectViewListItem[nListIndex] = Data.Value[i];
                            nListIndex++;
                        }
                    }

                    g_DrillDataGroup = new InspectResultGroup();

                    Task drillDataTask = new Task(() => g_DrillDataGroup = drillDataUtill.readInspectDrillDataCsv(workInfoDtl));
                    drillDataTask.Start();
                    drillDataTask.Wait();
                    drillDataTask.Dispose();

                    //
                    if(defectViewListItem.Length == 0)
                        SaveZeroTempFile(param.HDate, param.LotNo, param.PanelNo, param.Tool, param.Layer, param.JobId, param.RecipeId);

                    if (g_DrillDataGroup == null)
                    {
                        return;
                    }

                    if (LoadSkipData == true)
                    {
                        DirectoryInfo DI = new DirectoryInfo(ComGlobal.vmsSettingInfo.pathSkipData);
                        //string strSkipData = ComGlobal.vmsSettingInfo.pathSkipData + param.Tool + "_" + param.LotNo + ".ski";

                        FileInfo FI = Array.Find(DI.GetFiles(), element => element.Name.Contains(param.LotNo));
                        int nMaxStripNum = 0;
                        if (drillDataUtill.stripY == 0)
                            nMaxStripNum = drillDataUtill.stripX;
                        else
                            nMaxStripNum = drillDataUtill.stripX * drillDataUtill.stripY;
                        if (string.IsNullOrEmpty(param.LotNo) == false && FI != null && FI.Name.Contains(param.LotNo) == true)
                            ReadSkipData(FI.FullName, nMaxStripNum);
                        else
                            MessageBox.Show("SkipData가 존재하지 않습니다.");
                    }

                    g_InspectResultGroup = new InspectResultGroup();
                    g_InspectResultGroupSub = new InspectResultGroup();
                    g_InspectResultGroup = drillDataUtill.createInspectResultGroup(g_InspectResultGroup, holeImageHistoryList);
                    g_InspectResultGroupSub = drillDataUtill.createInspectResultGroup(g_InspectResultGroupSub, holeImageHistoryListSub);

                    if (g_InspectResultGroup == null)
                    {
                        return;
                    }

                    Task pnlDefectUnitMapTask = new Task(() =>
                    {
                        List<System.Drawing.Point> SkipData = new List<System.Drawing.Point>();
                        g_PanelMap = drillDataUtill.createPanelMap(g_DrillDataGroup, pbPnlDftUnitMap); // 레시피/회차 관리 변경 후 랏 조회시 1회만 진행 하도록 변경 필요
                        g_PanelDefectMap = drillDataUtill.createPanelDefectMap(g_DrillDataGroup, g_InspectResultGroup, g_InspectResultGroupSub, g_PanelMap.Clone(), LoadSkipData, m_SkipData, lbPanelNo.Text);
                    });

                    Task stripDefectUnitMapTask = new Task(() => g_StripMapDic = drillDataUtill.createStripMap(g_DrillDataGroup, g_InspectResultGroup, pbPnlDftUnitMap));

                    Task unitDefectUnitMapTask = new Task(() => g_UnitMapDic = drillDataUtill.createUnitMap(g_DrillDataGroup, g_InspectResultGroup, pbDrillDisplay));

                    pnlDefectUnitMapTask.Start();
                    stripDefectUnitMapTask.Start();
                    unitDefectUnitMapTask.Start();

                    pnlDefectUnitMapTask.Wait();
                    stripDefectUnitMapTask.Wait();
                    unitDefectUnitMapTask.Wait();

                    g_DefectViewListItem = defectViewListItem;

                    foreach (KeyValuePair<string, ComGlobal.DefectType> U in drillDataUtill.defectStateMap)
                    {
                        if (U.Value == ComGlobal.DefectType.Mirror && m_MirrorUnit.Contains(U.Key) == false)
                        {
                            m_MirrorUnit.Add(U.Key);
                        }
                    }

                    for (int i = 0; i < g_DefectViewListItem.Count(); i++)
                    {
                        HoleImageHistory rowData = g_DefectViewListItem[i].getHoleImageHistory();
                        string numbringKey = ComFormUtill.createUnitNumberingKey(rowData.StripArray_X, rowData.StripArray_Y, rowData.UnitArray_X, rowData.UnitArray_Y);

                        if (m_MirrorUnit.Contains(numbringKey))
                        {
                            ComDefectImageData TmpDefectImageData = defectViewListItem[i];
                            TmpDefectImageData.setHoleImageHistory(holeImageHistoryList[i], Color.FromName(ComGlobal.vmsSettingInfo.OtherSideColor));
                            defectViewListItem[i] = TmpDefectImageData;
                        }
                    }

                    g_CurruntImageNo = 0;
                    g_PreImageNo = 0;
                    drawDefectViewList();

                    pbPnlDftUnitMap.Image = g_PanelDefectMap.ToBitmap();
                    //pbPnlDftUnitMap.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

                    //setClassificationCodeCount();
                    g_ClassificationTable.setClassificationCodeCount(g_DefectViewListItem, lbClassificationCnt);

                    drillDataTask.Dispose();
                    pnlDefectUnitMapTask.Dispose();
                    stripDefectUnitMapTask.Dispose();
                    unitDefectUnitMapTask.Dispose();

                    btnManualKill.Enabled = true;

                    btnImageSize.Text = zoomRatio.ToString();

                    pbDefectView.Focus();
                }
                else
                {
                    MessageBox.Show("검사결과 조회에 실패하였습니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("검사결과 조회에 실패하였습니다.\n" + ex.Message + "\n" + ex.StackTrace);
            }
        }

        private void drawDefectViewList(int nCurrentPage)
        {
            try
            {
                keyingFlag = false;

                Mat ImgDefectView = new Mat(pbDefectView.Height, pbDefectView.Width, MatType.CV_8UC3);
                ImgDefectView.SetTo(new Scalar(68, 60, 58));

                cntWidth = (int)Math.Floor((double)pbDefectView.Width / holeImageWidth);     //가로로 차지하는 ucPictureBox 갯수
                cntHeight = (int)Math.Floor((double)pbDefectView.Height / holeImageHeight);  //세로로 차지하는 ucPictureBox 갯수

                List<ComDefectImageData> DefectImageList = g_DefectViewListItem.ToList();
                if (DefectFilter == 1)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().bottomSizeResult != "NG");
                else if (DefectFilter == 2)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().areaResult != "NG");

                if (MirrorFilter == true)
                    DefectImageList.RemoveAll(t => m_MirrorUnit.Contains(ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory())));

                int nPageperImage = cntWidth * cntHeight;
                int nTotalCount = DefectImageList.Count;
                g_PreImageNo = g_CurruntImageNo;
                g_CurruntImageNo = (nCurrentPage - 1) * nPageperImage;
                int nCurrentImage = g_CurruntImageNo % nPageperImage;
                int nMaxPage = nTotalCount / nPageperImage;
                if (nTotalCount % nPageperImage != 0)
                    nMaxPage += 1;

                for (int i = (nCurrentPage - 1) * nPageperImage; i < nCurrentPage * nPageperImage; i++)
                {
                    if (i >= nTotalCount)
                        break;
                    HoleImageHistory rowData = DefectImageList[i].getHoleImageHistory();
                    int NewIndex = i - (nCurrentPage - 1) * nPageperImage;
                    int nNewWidth = m_rtDefectImgArea[NewIndex].Width;
                    int nNewHeight = m_rtDefectImgArea[NewIndex].Height;
                    Mat ImgDefectImage = DefectImageList[i].GetDefectImage().Clone();
                    Mat ImgResize = new Mat();

                    if (ShowScaleBarFlag)
                    {
                        ImgDefectImage.Line(new OpenCvSharp.Point(5, 5), new OpenCvSharp.Point(ImgDefectImage.Width - 5, 5), new Scalar(255, 255, 255), 1);
                        ImgDefectImage.Line(new OpenCvSharp.Point(ImgDefectImage.Width - 5, 5), new OpenCvSharp.Point(ImgDefectImage.Width - 5, ImgDefectImage.Height - 5), new Scalar(255, 255, 255), 1);
                        int nCount = 1;
                        ImgDefectImage.Line(new OpenCvSharp.Point(5, 5), new OpenCvSharp.Point(5, 8), new Scalar(255, 255, 255), 1);
                        for (int p = 13; p < ImgDefectImage.Width - 5; p += 8)
                        {
                            switch (nCount % 2)
                            {
                                case 0:
                                    ImgDefectImage.Line(new OpenCvSharp.Point(p, 5), new OpenCvSharp.Point(p, 11), new Scalar(0, 0, 255), 1);
                                    break;
                                case 1:
                                    ImgDefectImage.Line(new OpenCvSharp.Point(p, 5), new OpenCvSharp.Point(p, 8), new Scalar(255, 255, 255), 1);
                                    break;
                            }
                            nCount++;
                        }
                        nCount = 1;
                        ImgDefectImage.Line(new OpenCvSharp.Point(ImgDefectImage.Width - 8, 5), new OpenCvSharp.Point(ImgDefectImage.Width - 5, 5), new Scalar(255, 255, 255), 1);
                        for (int p = 13; p < ImgDefectImage.Height - 5; p += 8)
                        {
                            switch (nCount % 2)
                            {
                                case 0:
                                    ImgDefectImage.Line(new OpenCvSharp.Point(ImgDefectImage.Width - 11, p), new OpenCvSharp.Point(ImgDefectImage.Width - 5, p), new Scalar(0, 0, 255), 1);
                                    break;
                                case 1:
                                    ImgDefectImage.Line(new OpenCvSharp.Point(ImgDefectImage.Width - 8, p), new OpenCvSharp.Point(ImgDefectImage.Width - 5, p), new Scalar(255, 255, 255), 1);
                                    break;
                            }
                            nCount++;
                        }

                        ImgDefectImage.Line(new OpenCvSharp.Point(5, ImgDefectImage.Height - 5), new OpenCvSharp.Point(13, ImgDefectImage.Height - 5), new Scalar(255, 255, 255), 1);
                        ImgDefectImage.Line(new OpenCvSharp.Point(5, ImgDefectImage.Height - 8), new OpenCvSharp.Point(5, ImgDefectImage.Height - 5), new Scalar(255, 255, 255), 1);
                        ImgDefectImage.Line(new OpenCvSharp.Point(13, ImgDefectImage.Height - 8), new OpenCvSharp.Point(13, ImgDefectImage.Height - 5), new Scalar(255, 255, 255), 1);
                        ImgDefectImage.PutText("12um", new OpenCvSharp.Point(14, ImgDefectImage.Height - 5), HersheyFonts.HersheySimplex, 0.25, new Scalar(255, 255, 255));
                    }

                    ImgResize = ImgDefectImage.Resize(new OpenCvSharp.Size(nNewWidth, nNewHeight));

                    unsafe
                    {
                        byte* pPB = ImgDefectView.DataPointer;
                        byte* pSrc = ImgResize.DataPointer;

                        for (int p = 0; p < nNewHeight; p++)
                        {
                            for (int q = 0; q < nNewWidth; q++)
                            {
                                *(pPB + (p + m_rtDefectImgArea[NewIndex].Top) * ImgDefectView.Width * ImgDefectView.Channels() + ((m_rtDefectImgArea[NewIndex].Left + q) * ImgDefectView.Channels())) =
                                        *(pSrc + (p * ImgResize.Width * ImgResize.Channels()) + q * ImgResize.Channels());
                                *(pPB + (p + m_rtDefectImgArea[NewIndex].Top) * ImgDefectView.Width * ImgDefectView.Channels() + ((m_rtDefectImgArea[NewIndex].Left + q) * ImgDefectView.Channels()) + 1) =
                                        *(pSrc + (p * ImgResize.Width * ImgResize.Channels()) + q * ImgResize.Channels() + 1);
                                *(pPB + (p + m_rtDefectImgArea[NewIndex].Top) * ImgDefectView.Width * ImgDefectView.Channels() + ((m_rtDefectImgArea[NewIndex].Left + q) * ImgDefectView.Channels()) + 2) =
                                        *(pSrc + (p * ImgResize.Width * ImgResize.Channels()) + q * ImgResize.Channels() + 2);
                            }
                        }
                    }
                }

                if (pbDefectView.InvokeRequired == true)
                {
                    pbDefectView.Invoke((MethodInvoker)delegate
                    {
                        pbDefectView.Image = BitmapConverter.ToBitmap(ImgDefectView);
                        Focus();
                    });
                }
                else
                    pbDefectView.Image = BitmapConverter.ToBitmap(ImgDefectView);
                cplPaging.createPaging(nCurrentPage, nTotalCount, nPageperImage);
                imageSelectEvent(g_CurruntImageNo);
                //keyingFlag = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void drawDefectViewList()
        {
            try
            {
                keyingFlag = false;

                Mat ImgDefectView = new Mat(pbDefectView.Height, pbDefectView.Width, MatType.CV_8UC3);
                ImgDefectView.SetTo(new Scalar(68, 60, 58));

                cntWidth = (int)Math.Floor((double)pbDefectView.Width / holeImageWidth);     //가로로 차지하는 ucPictureBox 갯수
                cntHeight = (int)Math.Floor((double)pbDefectView.Height / holeImageHeight);  //세로로 차지하는 ucPictureBox 갯수

                Graphics g = pbDefectView.CreateGraphics();

                List<ComDefectImageData> DefectImageList = g_DefectViewListItem.ToList();
                if (DefectFilter == 1)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().bottomSizeResult != "NG");
                else if (DefectFilter == 2)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().areaResult != "NG");

                if (MirrorFilter == true)
                    DefectImageList.RemoveAll(t => m_MirrorUnit.Contains(ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory())));

                int nPageperImage = cntWidth * cntHeight;
                int nTotalCount = DefectImageList.Count;
                int nCurrentPage = g_CurruntImageNo / nPageperImage;
                int nCurrentImage = g_CurruntImageNo % nPageperImage;
                int nMaxPage = nTotalCount / nPageperImage;
                if (nTotalCount % nPageperImage != 0)
                    nMaxPage += 1;

                for (int i = nCurrentPage * nPageperImage; i < (nCurrentPage + 1) * nPageperImage; i++)
                {
                    if (i >= nTotalCount)
                        break;
                    //HoleImageHistory rowData = g_DefectViewListItem[i].getHoleImageHistory();
                    HoleImageHistory rowData = DefectImageList[i].getHoleImageHistory();
                    int NewIndex = i - nCurrentPage * nPageperImage;
                    int nNewWidth = m_rtDefectImgArea[NewIndex].Width;
                    int nNewHeight = m_rtDefectImgArea[NewIndex].Height;
                    //Mat ImgDefectImage = g_DefectViewListItem[i].GetDefectImage().Clone();
                    Mat ImgDefectImage = DefectImageList[i].GetDefectImage().Clone();
                    Mat ImgResize = new Mat();

                    if (ShowScaleBarFlag)
                    {
                        ImgDefectImage.Line(new OpenCvSharp.Point(5, 5), new OpenCvSharp.Point(ImgDefectImage.Width - 5, 5), new Scalar(255, 255, 255), 1);
                        ImgDefectImage.Line(new OpenCvSharp.Point(ImgDefectImage.Width - 5, 5), new OpenCvSharp.Point(ImgDefectImage.Width - 5, ImgDefectImage.Height - 5), new Scalar(255, 255, 255), 1);
                        int nCount = 1;
                        ImgDefectImage.Line(new OpenCvSharp.Point(5, 5), new OpenCvSharp.Point(5, 8), new Scalar(255, 255, 255), 1);
                        for (int p = 13; p < ImgDefectImage.Width - 5; p += 8)
                        {
                            switch (nCount % 2)
                            {
                                case 0:
                                    ImgDefectImage.Line(new OpenCvSharp.Point(p, 5), new OpenCvSharp.Point(p, 11), new Scalar(0, 0, 255), 1);
                                    break;
                                case 1:
                                    ImgDefectImage.Line(new OpenCvSharp.Point(p, 5), new OpenCvSharp.Point(p, 8), new Scalar(255, 255, 255), 1);
                                    break;
                            }
                            nCount++;
                        }
                        nCount = 1;
                        ImgDefectImage.Line(new OpenCvSharp.Point(ImgDefectImage.Width - 8, 5), new OpenCvSharp.Point(ImgDefectImage.Width - 5, 5), new Scalar(255, 255, 255), 1);
                        for (int p = 13; p < ImgDefectImage.Height - 5; p += 8)
                        {
                            switch (nCount % 2)
                            {
                                case 0:
                                    ImgDefectImage.Line(new OpenCvSharp.Point(ImgDefectImage.Width - 11, p), new OpenCvSharp.Point(ImgDefectImage.Width - 5, p), new Scalar(0, 0, 255), 1);
                                    break;
                                case 1:
                                    ImgDefectImage.Line(new OpenCvSharp.Point(ImgDefectImage.Width - 8, p), new OpenCvSharp.Point(ImgDefectImage.Width - 5, p), new Scalar(255, 255, 255), 1);
                                    break;
                            }
                            nCount++;
                        }

                        ImgDefectImage.Line(new OpenCvSharp.Point(5, ImgDefectImage.Height - 5), new OpenCvSharp.Point(13, ImgDefectImage.Height - 5), new Scalar(255, 255, 255), 1);
                        ImgDefectImage.Line(new OpenCvSharp.Point(5, ImgDefectImage.Height - 8), new OpenCvSharp.Point(5, ImgDefectImage.Height - 5), new Scalar(255, 255, 255), 1);
                        ImgDefectImage.Line(new OpenCvSharp.Point(13, ImgDefectImage.Height - 8), new OpenCvSharp.Point(13, ImgDefectImage.Height - 5), new Scalar(255, 255, 255), 1);
                        ImgDefectImage.PutText("12um", new OpenCvSharp.Point(14, ImgDefectImage.Height - 5), HersheyFonts.HersheySimplex, 0.25, new Scalar(255, 255, 255));
                    }

                    ImgResize = ImgDefectImage.Resize(new OpenCvSharp.Size(nNewWidth, nNewHeight));
                    unsafe
                    {
                        byte* pPB = ImgDefectView.DataPointer;
                        byte* pSrc = ImgResize.DataPointer;

                        for (int p = 0; p < nNewHeight; p++)
                        {
                            for (int q = 0; q < nNewWidth; q++)
                            {
                                *(pPB + (p + m_rtDefectImgArea[NewIndex].Top) * ImgDefectView.Width * ImgDefectView.Channels() + ((m_rtDefectImgArea[NewIndex].Left + q) * ImgDefectView.Channels())) =
                                        *(pSrc + (p * ImgResize.Width * ImgResize.Channels()) + q * ImgResize.Channels());
                                *(pPB + (p + m_rtDefectImgArea[NewIndex].Top) * ImgDefectView.Width * ImgDefectView.Channels() + ((m_rtDefectImgArea[NewIndex].Left + q) * ImgDefectView.Channels()) + 1) =
                                        *(pSrc + (p * ImgResize.Width * ImgResize.Channels()) + q * ImgResize.Channels() + 1);
                                *(pPB + (p + m_rtDefectImgArea[NewIndex].Top) * ImgDefectView.Width * ImgDefectView.Channels() + ((m_rtDefectImgArea[NewIndex].Left + q) * ImgDefectView.Channels()) + 2) =
                                        *(pSrc + (p * ImgResize.Width * ImgResize.Channels()) + q * ImgResize.Channels() + 2);
                            }
                        }
                    }
                }
                if (pbDefectView.InvokeRequired == true)
                {
                    pbDefectView.Invoke((MethodInvoker)delegate
                    {
                        pbDefectView.Image = BitmapConverter.ToBitmap(ImgDefectView);
                        Focus();
                    });
                }
                else
                    pbDefectView.Image = BitmapConverter.ToBitmap(ImgDefectView);
                cplPaging.createPaging(nCurrentPage + 1, nTotalCount, nPageperImage);

                if (DefectImageList.Count > 0)
                {
                    imageSelectEvent(g_CurruntImageNo);
                    //keyingFlag = true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void imageSelectEvent(int imageNo)
        {
            try
            {
                //keyingFlag = false;
                if (g_DefectViewListItem.Length <= 0)
                    return;

                List<ComDefectImageData> DefectImageList = g_DefectViewListItem.ToList();
                HoleImageHistory preHole = null;

                if (DefectFilter == 1)
                {
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().bottomSizeResult != "NG");
                }
                else if (DefectFilter == 2)
                {
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().areaResult != "NG");
                }

                if (MirrorFilter == true)
                {
                    DefectImageList.RemoveAll(t => m_MirrorUnit.Contains(ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory())));
                }

                if(DefectImageList.Count > 0)
                {
                    HoleImageHistory nextHole = DefectImageList[g_CurruntImageNo].getHoleImageHistory();

                    if (g_CurruntImageNo > -1 && g_PreImageNo > -1)
                    {
                        if (DefectImageList.Count > g_PreImageNo)
                            preHole = DefectImageList[g_PreImageNo].getHoleImageHistory();
                        else
                        {
                            preHole = g_DefectViewListItem[g_PreImageNo].getHoleImageHistory();
                        }

                        if (!ComFormUtill.createUnitNumberingKey(preHole.StripArray_X, preHole.StripArray_Y, preHole.UnitArray_X, preHole.UnitArray_Y).Equals(
                             ComFormUtill.createUnitNumberingKey(nextHole.StripArray_X, nextHole.StripArray_Y, nextHole.UnitArray_X, nextHole.UnitArray_Y)
                        ))
                        {
                            g_PanelDefectMap = drillDataUtill.getPanelSelectPointImage(g_InspectResultGroup, g_InspectResultGroupSub, preHole, g_PanelDefectMap, false, LoadSkipData, m_SkipData, lbPanelNo.Text);
                            pbPnlDftUnitMap.Image = g_PanelDefectMap.ToBitmap();
                            //pbPnlDftUnitMap.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);
                        }
                    }

                    g_PanelDefectMap = drillDataUtill.getPanelSelectPointImage(g_InspectResultGroup, g_InspectResultGroupSub, nextHole, g_PanelDefectMap, true, LoadSkipData, m_SkipData, lbPanelNo.Text);
                    pbPnlDftUnitMap.Image = g_PanelDefectMap.ToBitmap();
                    //pbPnlDftUnitMap.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

                    string stripNumberingKey = ComFormUtill.createStripNumberingKey(nextHole.StripArray_X, nextHole.StripArray_Y);
                    Mat stripImage = g_StripMapDic[stripNumberingKey].Clone();
                    pbStripHoleData.Image = drillDataUtill.getSelectPointImage(g_DrillDataGroup.NumbringChild[stripNumberingKey], nextHole, stripImage);
                    //pbStripHoleData.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

                    string unitNumberingKey = ComFormUtill.createUnitNumberingKey(nextHole.StripArray_X, nextHole.StripArray_Y, nextHole.UnitArray_X, nextHole.UnitArray_Y);
                    Mat unitImage = g_UnitMapDic[unitNumberingKey].Clone();
                    pbDrillDisplay.Image = drillDataUtill.getSelectPointImage(g_DrillDataGroup.NumbringChild[stripNumberingKey].NumbringChild[unitNumberingKey], nextHole, unitImage);
                    //pbDrillDisplay.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

                    g_CurruntImageNo = imageNo;

                    lbStripNo.Text = nextHole.StripArray_X + "." + nextHole.StripArray_Y;
                    lbUnitNo.Text = nextHole.UnitArray_X + "." + nextHole.UnitArray_Y;
                }
                else
                {

                }

                //keyingFlag = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void clearLotInfo()
        {
            drillDataUtill = null;

            g_ClassificationCodeDic = null;

            lbLotId.Text = "";
            lbTool.Text = "";
            lbJobId.Text = "";
            lbRecipeId.Text = "";
            lbTopLayer.Text = "";
            lbBottomLayer.Text = "";

            gridWorkInfoDtlTopList.DataSource = new List<WorkInfoDtl>();
            gridWorkInfoDtlBottomList.DataSource = new List<WorkInfoDtl>();
            //dgvClassView.Rows.Clear();
            g_ClassificationTable.ClearData();

            chkTopOkOnly.Enabled = false;
            chkTopDistinct.Enabled = false;

            chkBottomOkOnly.Enabled = false;
            chkBottomDistinct.Enabled = false;

            btnPnlTopReSearch.Enabled = false;
            btnPnlBtmReSearch.Enabled = false;

            m_SkipData.Clear();
            pbDefectView.Image = null;
            clearPanelInfo();

        }

        private void clearPanelInfo()
        {

            g_DefectViewListItem = null;
            g_DefectViewListDic = null;

            g_DrillDataGroup = null;
            g_InspectResultGroup = null;

            g_PanelMap = null;
            g_PanelDefectMap = null;
            g_StripMapDic = null;
            g_UnitMapDic = null;

            g_CurruntImageNo = -1;

            lbPanelNo.Text = "";
            lbLayer.Text = "";
            lbHDate.Text = "";
            lbHTime.Text = "";
            lbInspectCnt.Text = "";
            lbClassificationCnt.Text = "";

            pbPnlDftUnitMap.Image = null;
            pbStripHoleData.Image = null;
            pbDrillDisplay.Image = null;

            lbStripNo.Text = "0.0";
            lbUnitNo.Text = "0.0";

            //flpDefectView.Controls.Clear();

            btnManualKill.Enabled = false;

            cplPaging.Clear();
            g_ClassificationTable.setclassificationCodeList();
            g_ClassificationCodeDic = g_ClassificationTable.GetClassificationCodeDic();

            m_MirrorUnit.Clear();

            //setclassificationCodeList();
        }

        private void btnManualKill_Click(object sender, EventArgs e)
        {
            WorkInfoDtl param = new WorkInfoDtl();
            param.Tool = lbTool.Text;
            param.JobId = lbJobId.Text;
            param.RecipeId = lbRecipeId.Text;
            param.LotNo = lbLotId.Text;
            param.TopLayer = lbTopLayer.Text;
            param.BottomLayer = lbBottomLayer.Text;
            param.PanelNo = lbPanelNo.Text;
            param.HDate = lbHDate.Text;
            param.HTime = lbHTime.Text;
            param.Layer = lbLayer.Text;

            DataGridViewRow SubGridRow = new DataGridViewRow();
            foreach (DataGridViewRow D in gridWorkInfoDtlBottomList.Rows)
            {
                if (D.Cells["BtmPanelNo"].Value.ToString() == param.PanelNo)
                {
                    SubGridRow = D;
                    break;
                }
            }
            WorkInfoDtl paramSub = null;
            if (SubGridRow.Cells.Count > 0)
            {
                paramSub = new WorkInfoDtl();
                paramSub.Tool = lbTool.Text;
                paramSub.JobId = lbJobId.Text;
                paramSub.RecipeId = lbRecipeId.Text;
                paramSub.LotNo = lbLotId.Text;
                paramSub.TopLayer = lbTopLayer.Text;
                paramSub.BottomLayer = lbBottomLayer.Text;
                paramSub.PanelNo = lbPanelNo.Text;
                paramSub.HDate = lbHDate.Text;
                paramSub.HTime = lbHTime.Text;
                if (lbLayer.Text == lbTopLayer.Text)
                    paramSub.Layer = lbBottomLayer.Text;
                else
                    paramSub.Layer = lbTopLayer.Text;
            }

            using (var formUnitManualKill = new FormUnitManualKill(param, g_DrillDataGroup, g_ClassificationCodeDic))
            {
                formUnitManualKill.Owner = this;
                if (ComFormUtill.callModal(this, formUnitManualKill) == DialogResult.OK)
                {
                    ComWaitUtill comWaitUtill = new ComWaitUtill();
                    comWaitUtill.Show(this);

                    selectInspectHoleList(param, paramSub);

                    comWaitUtill.Close();
                }
            }
        }

        private void SetDefectImageViewArea()
        {
            cntWidth = (int)Math.Floor((double)pbDefectView.Width / holeImageWidth);     //가로로 차지하는 ucPictureBox 갯수
            cntHeight = (int)Math.Floor((double)pbDefectView.Height / holeImageHeight);  //세로로 차지하는 ucPictureBox 갯수

            m_rtDefectImgArea = new Rect[cntHeight * cntWidth];
            m_rtDefectInforArea = new Rect[cntHeight * cntWidth];
            m_rtDefectCodeArea = new Rect[cntHeight * cntWidth];


            for (int i = 0; i < cntHeight; i++)
            {
                for (int j = 0; j < cntWidth; j++)
                {
                    m_rtDefectImgArea[i * cntWidth + j] = new Rect(j * holeImageWidth, i * holeImageHeight + Convert.ToInt32(holeImageHeight * 0.15), holeImageWidth, Convert.ToInt32(holeImageHeight * 0.7));
                    m_rtDefectInforArea[i * cntWidth + j] = new Rect(j * holeImageWidth, i * holeImageHeight, holeImageWidth, Convert.ToInt32(holeImageHeight * 0.15));
                    m_rtDefectCodeArea[i * cntWidth + j] = new Rect(j * holeImageWidth, i * holeImageHeight + Convert.ToInt32(holeImageHeight * 0.85), holeImageWidth, Convert.ToInt32(holeImageHeight * 0.15));
                }
            }
        }

        private ComDefectImageData[] GetDefectImageFromBinaryFile(List<HoleImageHistory> Data, string imagePath, WorkInfoDtl param)
        {
            const int MAX_HOLE_NUM = 5000000;
            ComDefectImageData[] image = new ComDefectImageData[Data.Count];
            Mat[] DefectImage = new Mat[MAX_HOLE_NUM];
            for (int i = 1; i <= 3; i++)
            {
                string strOldFileName = imagePath + "\\" + param.HTime + "_" + i.ToString() + ".image";
                string strCopyOldFileName = @"C:\AKC.VMS\Temp\" + param.HTime + "_" + i.ToString() + ".image";

                string strNewFileName = imagePath + "\\" + param.HTime + "_" + i.ToString() + ".cimage";
                string strCopyNewFileName = @"C:\AKC.VMS\Temp\" + param.HTime + "_" + i.ToString() + ".cimage";

                if (File.Exists(strOldFileName))
                {
                    FileInfo FI = new FileInfo(strCopyOldFileName);
                    if (FI.Exists)
                        FI.Delete();
                    File.Copy(strOldFileName, strCopyOldFileName);
                    FileStream fs = new FileStream(strCopyOldFileName, FileMode.OpenOrCreate);
                    MemoryStream ms = new MemoryStream();
                    fs.CopyTo(ms);
                    ms.Seek(0, SeekOrigin.Begin);

                    while (ms.Position < ms.Length)
                    {
                        //ReadImageSize
                        byte[] ImgSize = new byte[4];
                        ms.Read(ImgSize, 0, 4);
                        Array.Reverse(ImgSize);
                        int nImgSize = BitConverter.ToInt32(ImgSize, 0);

                        //ReadHoleIndex
                        byte[] HoleIndex = new byte[4];
                        ms.Read(HoleIndex, 0, 4);
                        Array.Reverse(HoleIndex);
                        int nHoleIndex = BitConverter.ToInt32(HoleIndex, 0);

                        //ReadImage
                        byte[] Img = new byte[nImgSize];
                        ms.Read(Img, 0, nImgSize);
                        MemoryStream msImg = new MemoryStream(Img);
                        Bitmap BM = new Bitmap(msImg);
                        DefectImage[nHoleIndex] = BitmapConverter.ToMat(BM);
                    }

                    ms.Close();
                    fs.Close();

                    File.Delete(strCopyOldFileName);
                }
                else if (File.Exists(strNewFileName))
                {
                    FileInfo FI = new FileInfo(strCopyNewFileName);
                    if (FI.Exists)
                        FI.Delete();
                    File.Copy(strNewFileName, strCopyNewFileName);
                    FileStream fs = new FileStream(strCopyNewFileName, FileMode.OpenOrCreate);
                    MemoryStream ms = new MemoryStream();
                    fs.CopyTo(ms);
                    ms.Seek(0, SeekOrigin.Begin);

                    byte[] pDeCompressData = src.common.GeneralFunction.Decompress(ms.ToArray());
                    MemoryStream msNew = new MemoryStream(pDeCompressData);

                    while (msNew.Position < msNew.Length)
                    {
                        //ReadImageSize
                        byte[] ImgSize = new byte[4];
                        msNew.Read(ImgSize, 0, 4);
                        Array.Reverse(ImgSize);
                        int nImgSize = BitConverter.ToInt32(ImgSize, 0);

                        //ReadHoleIndex
                        byte[] HoleIndex = new byte[4];
                        msNew.Read(HoleIndex, 0, 4);
                        Array.Reverse(HoleIndex);
                        int nHoleIndex = BitConverter.ToInt32(HoleIndex, 0);

                        //ReadImage
                        byte[] Img = new byte[nImgSize];
                        msNew.Read(Img, 0, nImgSize);
                        MemoryStream msImg = new MemoryStream(Img);
                        Bitmap BM = new Bitmap(msImg);
                        DefectImage[nHoleIndex] = BitmapConverter.ToMat(BM);
                    }

                    msNew.Close();
                    ms.Close();
                    fs.Close();

                    File.Delete(strCopyNewFileName);
                }
                else
                    return null;
            }

            for (int i = 0; i < Data.Count; i++)
            {
                HoleImageHistory rowData = Data[i];
                string numbringKey = ComFormUtill.createUnitNumberingKey(rowData.StripArray_X, rowData.StripArray_Y, rowData.UnitArray_X, rowData.UnitArray_Y);

                string pathFileName = @"\" + Data[i].imagePath;
                Data[i].imagePath = imagePath + pathFileName;

                ComDefectImageData TmpDefectImageData = new ComDefectImageData();

                TmpDefectImageData.imageNo = i;
                TmpDefectImageData.setHoleImageHistory(Data[i], getSettingColor(Data[i].defectCode));

                TmpDefectImageData.SetImage(DefectImage[Data[i].holeID]);
                DefectImage[Data[i].holeID].Dispose();

                image[i] = TmpDefectImageData;
            }

            return image;
        }

        public void ReadSkipData(string strFileName, int nMaxStripNum)
        {
            string[] stringArray = File.ReadAllLines(strFileName);
            int nDataCount = Convert.ToInt32(stringArray[3].Split(':')[1]);

            for (int i = 5; i < nDataCount + 5; i++)
            {
                string[] strTemp = stringArray[i].Split(',');
                string strPanel = strTemp[0].Split(' ')[1].Remove(2, 2);
                string strStrip = strTemp[0].Split(' ')[1].Remove(0, 2);
                strStrip = GeneralFunction.GetSkipDataStripID(strStrip, nMaxStripNum);
                string strKey = strPanel + strStrip;
                int nRow = Convert.ToInt32(strTemp[2]);
                int nCol = Convert.ToInt32(strTemp[1]);
                if (!m_SkipData.ContainsKey(strKey))
                    m_SkipData.Add(strKey, new List<System.Drawing.Point>());
                m_SkipData[strKey].Add(new System.Drawing.Point(nRow, nCol));
            }
        }

        private void pbDefectView_Paint(object sender, PaintEventArgs e)
        {
            if (g_DefectViewListItem != null)
            {
                int nPageperImage = cntWidth * cntHeight;
                int nTotalCount = g_DefectViewListItem.Length;
                int nCurrentPage = g_CurruntImageNo / nPageperImage;
                int nCurrentImage = g_CurruntImageNo % nPageperImage;
                int nMaxPage = nTotalCount / nPageperImage;
                string strCurrentNGInfor = "";
                if (nTotalCount % nPageperImage != 0)
                    nMaxPage += 1;

                Color ColorInfor = Color.FromArgb(58, 60, 68);

                List<ComDefectImageData> DefectImageList = g_DefectViewListItem.ToList();
                if (DefectFilter == 1)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().bottomSizeResult != "NG");
                else if (DefectFilter == 2)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().areaResult != "NG");

                if (MirrorFilter == true)
                    DefectImageList.RemoveAll(t => m_MirrorUnit.Contains(ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory())));

                if(DefectImageList.Count > 0)
                {
                    nTotalCount = DefectImageList.Count;

                    for (int i = nCurrentPage * nPageperImage; i < (nCurrentPage + 1) * nPageperImage; i++)
                    {
                        if (i >= nTotalCount)
                            break;
                        //HoleImageHistory rowData = g_DefectViewListItem[i].getHoleImageHistory();
                        HoleImageHistory rowData = DefectImageList[i].getHoleImageHistory();
                        int NewIndex = i - nCurrentPage * nPageperImage;
                        //Color color = g_DefectViewListItem[i].GetDefectColor();
                        Color color = DefectImageList[i].GetDefectColor();
                        string strNGInfor = "";
                        string strDefectName = " ";

                        e.Graphics.FillRectangle(new SolidBrush(ColorInfor), new Rectangle(m_rtDefectInforArea[NewIndex].Left, m_rtDefectInforArea[NewIndex].Top, m_rtDefectInforArea[NewIndex].Width, m_rtDefectInforArea[NewIndex].Height));
                        e.Graphics.FillRectangle(new SolidBrush(color), new Rectangle(m_rtDefectCodeArea[NewIndex].Left, m_rtDefectCodeArea[NewIndex].Top, m_rtDefectCodeArea[NewIndex].Width, m_rtDefectCodeArea[NewIndex].Height));

                        if (rowData.topSizeResult == "NG") { strNGInfor = "TopNG:" + rowData.topSize + "um"; }
                        else if (rowData.bottomSizeResult == "NG") { strNGInfor = "BtmNG:" + rowData.bottomSize + "um"; }
                        else if (rowData.areaResult == "NG") { strNGInfor = "AreaNG:" + rowData.areaHole + "%"; }
                        else if (rowData.ratioResult == "NG") { strNGInfor = "RatioNG:" + rowData.ratioCircle; }

                        if (NewIndex == nCurrentImage)
                            strCurrentNGInfor = strNGInfor;

                        if (rowData.defectName != null)
                            strDefectName = rowData.defectName;

                        e.Graphics.DrawString(strNGInfor, new Font("Consolas", (m_rtDefectInforArea[NewIndex].Height / 2) - 2), new SolidBrush(Color.White), m_rtDefectInforArea[NewIndex].Left, m_rtDefectInforArea[NewIndex].Top + (m_rtDefectInforArea[NewIndex].Height / 4));
                        e.Graphics.DrawString(strDefectName, new Font("Consolas", (m_rtDefectCodeArea[NewIndex].Height / 2) - 2), new SolidBrush(Color.White), m_rtDefectCodeArea[NewIndex].Left, m_rtDefectCodeArea[NewIndex].Top + (m_rtDefectCodeArea[NewIndex].Height / 4));
                    }

                    e.Graphics.DrawRectangle(new Pen(Color.DeepSkyBlue), new Rectangle(m_rtDefectImgArea[nCurrentImage].Left, m_rtDefectImgArea[nCurrentImage].Top, m_rtDefectImgArea[nCurrentImage].Width, m_rtDefectImgArea[nCurrentImage].Height));
                    e.Graphics.DrawRectangle(new Pen(Color.DeepSkyBlue), new Rectangle(m_rtDefectCodeArea[nCurrentImage].Left, m_rtDefectCodeArea[nCurrentImage].Top, m_rtDefectCodeArea[nCurrentImage].Width, m_rtDefectCodeArea[nCurrentImage].Height));
                    e.Graphics.FillRectangle(new SolidBrush(Color.DeepSkyBlue), new Rectangle(m_rtDefectInforArea[nCurrentImage].Left, m_rtDefectInforArea[nCurrentImage].Top, m_rtDefectInforArea[nCurrentImage].Width, m_rtDefectInforArea[nCurrentImage].Height));
                    e.Graphics.DrawString(strCurrentNGInfor, new Font("Consolas", (m_rtDefectInforArea[nCurrentImage].Height / 2) - 2), new SolidBrush(Color.White), m_rtDefectInforArea[nCurrentImage].Left, m_rtDefectInforArea[nCurrentImage].Top + (m_rtDefectInforArea[nCurrentImage].Height / 4));
                }
                
            }
            keyingFlag = true;
        }

        private void pbDefectView_MouseClick(object sender, MouseEventArgs e)
        {
            if (g_DefectViewListItem != null && g_DefectViewListItem.Length > 0)
            {
                List<ComDefectImageData> DefectImageList = g_DefectViewListItem.ToList();
                if (DefectFilter == 1)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().bottomSizeResult != "NG");
                else if (DefectFilter == 2)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().areaResult != "NG");

                if (MirrorFilter == true)
                    DefectImageList.RemoveAll(t => m_MirrorUnit.Contains(ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory())));
                if (DefectImageList.Count > 0)
                {
                    for (int i = 0; i < m_rtDefectCodeArea.Length; i++)
                    {
                        Rect rtUnion1 = Rect.Union(m_rtDefectCodeArea[i], m_rtDefectImgArea[i]);
                        Rect rtUnion2 = Rect.Union(rtUnion1, m_rtDefectInforArea[i]);
                        if (rtUnion2.Contains(new OpenCvSharp.Point(e.X, e.Y)))
                        {
                            int nPageperImage = cntWidth * cntHeight;
                            int nCurrentPage = g_CurruntImageNo / nPageperImage;

                            if ((nCurrentPage * nPageperImage) + i < DefectImageList.Count - 1)
                            {
                                g_PreImageNo = g_CurruntImageNo;
                                g_CurruntImageNo = (nCurrentPage * nPageperImage) + i;
                            }
                            else
                            {
                                g_PreImageNo = g_CurruntImageNo;
                                g_CurruntImageNo = DefectImageList.Count - 1;
                            }
                            drawDefectViewList();
                            break;
                        }
                    }
                }
            }
        }

        private void pbDefectView_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (g_DefectViewListItem != null && g_DefectViewListItem.Length > 0)
            {
                List<ComDefectImageData> DefectImageList = g_DefectViewListItem.ToList();
                if (DefectFilter == 1)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().bottomSizeResult != "NG");
                else if (DefectFilter == 2)
                    DefectImageList.RemoveAll(t => t.getHoleImageHistory().areaResult != "NG");

                if (MirrorFilter == true)
                    DefectImageList.RemoveAll(t => m_MirrorUnit.Contains(ComFormUtill.createUnitNumberingKey(t.getHoleImageHistory())));

                for (int i = 0; i < m_rtDefectImgArea.Length; i++)
                {
                    Rect rtUnion1 = Rect.Union(m_rtDefectCodeArea[i], m_rtDefectImgArea[i]);
                    Rect rtUnion2 = Rect.Union(rtUnion1, m_rtDefectInforArea[i]);
                    if (rtUnion2.Contains(new OpenCvSharp.Point(e.X, e.Y)))
                    {
                        int nPageperImage = cntWidth * cntHeight;
                        int nCurrentPage = g_CurruntImageNo / nPageperImage;
                        int nCurrentImage = (nCurrentPage * nPageperImage) + i;
                        if (nCurrentImage < DefectImageList.Count)
                        {
                            PictureBox pbImage = new PictureBox();
                            pbImage.SizeMode = PictureBoxSizeMode.StretchImage;
                            pbImage.Image = DefectImageList[nCurrentImage].GetDefectImage().ToBitmap();
                            FormHoleImage Dlg = new FormHoleImage(pbImage);
                            Dlg.ShowDialog();
                        }
                        break;
                    }
                }
            }
        }

        private void pbDefectView_MouseWheel(object sender, MouseEventArgs e)
        {
            if (g_DefectViewListItem != null && g_DefectViewListItem.Length > 0)
            {
                int lines = e.Delta * SystemInformation.MouseWheelScrollLines / 120;

                if (lines > 0)
                {
                    zoomRatio += 0.5f;
                    if (zoomRatio > 3.0f)
                        zoomRatio = 3.0f;
                }
                else if (lines < 0)
                {
                    zoomRatio -= 0.5f;
                    if (zoomRatio < 1.0f)
                        zoomRatio = 1.0f;
                }

                holeImageWidth = (int)(holeImageWidthStandard * zoomRatio);
                holeImageHeight = (int)(holeImageHeightStandard * zoomRatio);

                btnImageSize.Text = zoomRatio.ToString();

                SetDefectImageViewArea();
                drawDefectViewList();
            }
        }

        private void chkDefectImageScaleBar_CheckedChanged(object sender, EventArgs e)
        {
            ShowScaleBarFlag = chkDefectImageScaleBar.Checked;
            drawDefectViewList();
        }

        private void cbDefectFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (g_DefectViewListItem != null)
            {
                PreDefectFilter = DefectFilter;
                DefectFilter = cbDefectFilter.SelectedIndex;
                g_PreImageNo = g_CurruntImageNo;
                g_CurruntImageNo = 0;
                cplPaging.Clear();
                drawDefectViewList();
                pbDefectView.Focus();
            }
        }

        private void chkLoadSkipData_CheckedChanged(object sender, EventArgs e)
        {
            //LoadSkipData = chkLoadSkipData.Checked;
        }

        public List<System.Drawing.Point> GetCurrentPanelSkipData()
        {
            List<System.Drawing.Point> ListResult = new List<System.Drawing.Point>();

            return ListResult;
        }

        public void ClassficationCancel()
        {
            if (g_DefectViewListItem == null || g_DefectViewListItem.Count() < 1)
            {
                MessageBox.Show("조회된 데이터가 없습니다.");
                return;
            }

            HoleImageHistory param = new HoleImageHistory();

            param.HDate = lbHDate.Text;
            param.HTime = lbHTime.Text;

            if (string.IsNullOrEmpty(param.HDate) || string.IsNullOrEmpty(param.HTime))
            {
                MessageBox.Show("분류 취소를 위한 작업정보가 존재하지 않습니다.");
                return;
            }

            HoleImageHistory keyingRowData = g_DefectViewListItem[g_CurruntImageNo].getHoleImageHistory();
            string unitNumbringKey = ComFormUtill.createUnitNumberingKey(keyingRowData.StripArray_X, keyingRowData.StripArray_Y, keyingRowData.UnitArray_X, keyingRowData.UnitArray_Y);

            for (int i = 0; i < g_DefectViewListItem.Count(); i++)
            {
                HoleImageHistory rowData = g_DefectViewListItem[i].getHoleImageHistory();

                if ((rowData.StripArray_X == keyingRowData.StripArray_X) && (rowData.StripArray_Y == keyingRowData.StripArray_Y) &&
                    (rowData.UnitArray_X == keyingRowData.UnitArray_X) && (rowData.UnitArray_Y == keyingRowData.UnitArray_Y))
                {
                    rowData.defectCode = "";
                    rowData.defectID = "";
                    rowData.defectName = "";
                    rowData.defectType = "";

                    HoleImageHistory Updateparam = rowData;

                    if (drillDataUtill.defectStateMap[unitNumbringKey] != ComGlobal.DefectType.Mirror)
                        g_DefectViewListItem[i].setHoleImageHistory(rowData, getSettingColor(rowData.defectCode));
                    else
                        g_DefectViewListItem[i].setHoleImageHistory(rowData, Color.FromName(ComGlobal.vmsSettingInfo.OtherSideColor));

                    formMainController.updateHoleImageHistoryClassCode(Updateparam);
                }
            }

            //setClassificationCodeCount();
            g_ClassificationTable.setClassificationCodeCount(g_DefectViewListItem, lbClassificationCnt);

            List<System.Drawing.Point> SkipData = new List<System.Drawing.Point>();
            g_PanelDefectMap = drillDataUtill.createPanelDefectMap(g_DrillDataGroup, g_InspectResultGroup, g_InspectResultGroupSub, g_PanelMap.Clone(), LoadSkipData, m_SkipData, lbPanelNo.Text);
            pbPnlDftUnitMap.Image = g_PanelDefectMap.ToBitmap();
            //pbPnlDftUnitMap.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

            if (g_CurruntImageNo > -1)
            {
                //g_DefectViewListItem[g_CurruntImageNo].Select();
                drawDefectViewList();
            }
        }

        private void chkMirrorFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (g_DefectViewListItem != null)
            {
                MirrorFilter = chkMirrorFilter.Checked;
                g_PreImageNo = g_CurruntImageNo;
                g_CurruntImageNo = 0;
                cplPaging.Clear();
                drawDefectViewList();
                pbDefectView.Focus();
            }
        }

        private void pbPnlDftUnitMap_Click(object sender, EventArgs e)
        {
        }

        private void CBLoadSkipData_CheckedChanged(object sender, EventArgs e)
        {
            LoadSkipData = CBLoadSkipData.Checked;
        }

        private void plClassificationTable_Paint(object sender, PaintEventArgs e)
        {
        }

        private void gridWorkInfoDtlTopList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void comMenu1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void programMenu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
