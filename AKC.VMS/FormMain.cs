using AKC.VMS.UICustom;
using AKC.VMS.FormView;
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AKC.VMS.Common;
using AKC.VMS.FormDialog;
using System.IO;

namespace AKC.VMS
{
    public partial class FormMain : FormBase
    {
        private ButtonCustom currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;
        private bool isShowTextBtn = false;
        bool isLogin = true;
        private frmLogin fLogin;
        private frmDefectView fDefectView;
        private frmExportITSData fExport;
        private frmSetting fSetting;
        public FormMain()
        {
            InitializeComponent();
            this.Load += FormMain_Load;
            AllowMoveFormByControl(new Control[] { panelHeader, lbTime, pbLogo }, FormBorderStyle.Sizable);
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            leftBorderBtn = new Panel();
            panelMenu.Controls.Add(leftBorderBtn);
            
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, btnUserSetting.Width, btnUserSetting.Height);
                gp.Flatten();
                btnUserSetting.Region = new Region(gp);
            }

            if (!CommonData.LoadCommonData(out string err))
            {
                MessageBox.Show(err);
                Environment.Exit(0);
            }
            LogInOutChange();//logout
            GetVersion();
        }
        private void GetVersion()
        {
            string path = "version.txt";
            if (File.Exists(path))
            {
                string version = File.ReadAllLines(path)[0];
                lbVersion.Text = $"Version: {version}";
            }
        }
        private void VisibilityTextBtn()
        {
            if (!isShowTextBtn)
            {
                panelMenu.Width = 50;
                btnShowTextBtn.IconChar = IconChar.AngleDoubleRight;
                VisibleTextAllBtnMenu(true);
            }
            else
            {
                panelMenu.Width = 250;
                btnShowTextBtn.IconChar = IconChar.AngleDoubleLeft;
                VisibleTextAllBtnMenu(false);
            }
        }
        private void VisibleTextAllBtnMenu(bool visible)
        {
            btnMain.HideText = visible;
            btnExportITS.HideText = visible;
            btnSetting.HideText = visible;
        }
        private void ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                //Button
                currentBtn = (ButtonCustom)senderBtn;
                currentBtn.BackColor = Color.FromArgb(45, 40, 60);
                currentBtn.ForeColor = color;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                currentBtn.IconColor = color;
                currentBtn.TextImageRelation = TextImageRelation.Overlay;
                //currentBtn.ImageAlign = ContentAlignment.MiddleRight;
                //Left border button
                leftBorderBtn.Size = new Size(5, currentBtn.Height);
                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();
            }
        }
        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = panelMenu.BackColor;
                currentBtn.ForeColor = Color.Gainsboro;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = Color.Gainsboro;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }
        private void OpenChildForm(Form childForm)
        {
            //open only form
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }
            currentChildForm = childForm;
            //End
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void LogInOutChange()
        {
            if (!isLogin)
            {
                //login success
                VisibilityTextBtn();
                isLogin = !isLogin;

                lbUserID.Text = CommonData.CurUser.UserName;
                lbRole.Text = CommonData.CurUser.UserLevel.ToString();
                if (CommonData.CurUser.ProfileImage != null)
                {
                    btnUserSetting.Image = new Bitmap(CommonData.CurUser.ProfileImage, btnUserSetting.Size);
                }
                else
                {
                    btnUserSetting.Image = Properties.Resources.User_24;
                }

                tbPanelUserInfo.Visible = true;
                panelMenu.Visible = true;
                //btnLogOut.Visible = true;

                WindowState = FormWindowState.Maximized;
                btnMain.PerformClick();
            }
            else
            {
                //log out
                isLogin = !isLogin;
                //tbPanelUserInfo.Visible = false;
                //btnLogInOut.Location = new Point(btnLogInOut.Location.X + tbPanelUserInfo.Width, btnLogInOut.Location.Y);
                //btnLogInOut.Text = "Login";
                //btnLogInOut.IconChar = IconChar.UserPlus;

                tbPanelUserInfo.Visible = false;
                panelMenu.Visible = false;
                //btnLogOut.Visible = false;

                //btnLogInOut.Visible = false;
                //panelMenu.Visible = false;

                WindowState = FormWindowState.Normal;

                if (fSetting != null)
                {
                    fSetting.Dispose();
                    fSetting = null;
                }

                fLogin = new frmLogin();
                fLogin.FormClosed += FrmLogin_FormClosed;
                fLogin.Shown += FrmLogin_Shown;
                OpenChildForm(fLogin);
            }
        }

        private void FrmLogin_Shown(object sender, EventArgs e)
        {
            fLogin.FocusTextbox();
        }
        private void FrmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (fLogin.DialogResult == DialogResult.OK)
            {
                currentChildForm = null;
                this.TranslateAllControls();
                LogInOutChange();
            }
        }
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show("LOGOUT_CONFIRM".Translate(), "WARNING".Translate(), MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
                LogInOutChange();
        }

        private void panelHeader_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            btnMaximumSizeForm_Click(null, null);
        }
        private void btnMenu_Click(object sender, EventArgs e)
        {

            if (sender.Equals(btnMain))
            {
                if (currentChildForm != null && currentChildForm.Equals(fDefectView))
                {
                    return;
                }
                fDefectView = new frmDefectView();
                OpenChildForm(fDefectView);
            }
            else if (sender.Equals(btnExportITS))
            {
                if (currentChildForm != null)
                {
                    if (currentChildForm.Equals(fExport))
                        return;
                    if (currentChildForm.Equals(fDefectView))
                    {
                        if (!fDefectView.CheckAndSaveChangePanelData())
                            return;
                    }
                }
                fExport = new frmExportITSData();
                OpenChildForm(fExport);
            }
            ActivateButton(sender, Color.Turquoise);
        }

        private void btnShowTextBtn_Click(object sender, EventArgs e)
        {
            isShowTextBtn = !isShowTextBtn;
            VisibilityTextBtn();
        }

        private void btnMinimizeForm_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnMaximumSizeForm_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
            }
        }
        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
            //this.Dispose();
            //Environment.Exit(0);
            //Application.Exit();
        }

        private void FormMain_SizeChanged(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                btnMaximumSizeForm.IconChar = IconChar.WindowMaximize;
            }
            else
            {
                btnMaximumSizeForm.IconChar = IconChar.WindowRestore;
            }
        }

        private void timerDisplayMenu_Tick(object sender, EventArgs e)
        {
            lbTime.Text = DateTime.Now.ToString("yyyy.MM.dd") + "   " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            if (fSetting == null || fSetting.IsDisposed) fSetting = new frmSetting();
            if (fSetting.ShowDialog() == DialogResult.OK)
            {
                if (currentChildForm is frmDefectView fd)
                {
                    fd.UpdateSettingChange();
                    fd.Reload_AI_Models();
                    fd.Focus();
                }
                else if(currentChildForm is frmExportITSData fe)
                {
                    fe.UpdateSettingChange();
                }
            }
        }



        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (currentChildForm is frmDefectView fd)
            {
                if (!fd.CheckAndSaveChangePanelData())
                {
                    e.Cancel = true;
                }
            }
        }

        private void btnUserSetting_Click(object sender, EventArgs e)
        {
            var c = sender as Control;
            foreach(var item in contextMenuUser.Items)
            {
                if (item is ToolStripMenuItem tsmi)
                {
                    tsmi.Text = tsmi.Name.Translate();
                }
            }
            contextMenuUser.Show(c, c.Width - contextMenuUser.Width, c.Height);
        }

        private void tsmiUserManager_Click(object sender, EventArgs e)
        {
            frmUserManager frm = new frmUserManager();
            frm.ShowDialog();
            if (frm.IsChangeImage)
            {
                if (CommonData.CurUser.ProfileImage != null)
                {
                    btnUserSetting.Image = new Bitmap(CommonData.CurUser.ProfileImage, btnUserSetting.Size);
                }
                else
                {
                    btnUserSetting.Image = Properties.Resources.User_24;
                }
            }
        }

        private void tsmiLogout_Click(object sender, EventArgs e)
        {
            var r = MessageBox.Show("LOGOUT_CONFIRM".Translate(), "WARNING".Translate(), MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
                LogInOutChange();
        }


    }
}
