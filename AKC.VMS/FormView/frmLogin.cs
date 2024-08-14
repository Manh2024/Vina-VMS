using AKC.VMS.Common;
using AKC.VMS.Common.DataBase;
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
    public partial class frmLogin : FormBase
    {
        public frmLogin()
        {
            InitializeComponent();
            lbMsg.Text = string.Empty;
            //AllowMoveFormByControl(panelGradient1, FormBorderStyle.FixedSingle);
            pictureBox1.Visible = false;
            btnClose.Visible = false;

            rbEng.Tag = Language.English;
            rbKor.Tag = Language.Korean;
            rbVie.Tag = Language.Vietnamese;
            var curLang = CommonData.ProgSetting.Language;
            switch (curLang)
            {
                case Language.English:
                    rbEng.Checked = true; break;
                case Language.Korean:
                    rbKor.Checked = true; break;
                case Language.Vietnamese:
                    rbVie.Checked = true; break;
            }
            txtUserID.Focus();
        }
        public void FocusTextbox(bool focusUser = true)
        {
            if (focusUser)
            {
                txtUserID.Focus();
            }
            else
            {
                txtPassword.Focus();
            }
        }
        private bool isLoginInfoEmpty()
        {
            if (string.IsNullOrEmpty(txtUserID.Text) || string.IsNullOrEmpty(txtPassword.Text))
                return true;
            return false;

        }
        private void Login()
        {
            if (isLoginInfoEmpty())
            {
                lbMsg.Text = "MSG_WARNING_001".Translate();//text k đc để trống
                if (string.IsNullOrEmpty(txtUserID.Text))
                    FocusTextbox();
                else FocusTextbox(false);
            }
            else
            {
                if (!DbMethod.IsUserExist(txtUserID.Text, txtPassword.Text))
                {
                    lbMsg.Text = "MSG_WARNING_002".Translate(); //tên hoặc pass k đúng.
                    FocusTextbox();
                    txtUserID.SelectAll();
                }
                else
                {
                    var tbUser = DbMethod.LoadUserByUserID(txtUserID.Text);
                    var row = tbUser.Rows[0];
                    CommonData.CurUser.UserName = row[0].NullString();
                    CommonData.CurUser.UserID = row[1].NullString();
                    CommonData.CurUser.UserPW = row[2].NullString();
                    CommonData.CurUser.UserLevel = (UserLevel)row[3].ToInt();
                    CommonData.CurUser.ProfileImage = row[4].NullString().B64ToImage();
                    DialogResult = DialogResult.OK;
                    this.Close();
                    this.Dispose();
                }
            }
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {

        }

        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                FocusTextbox(false);
                txtPassword.SelectAll();
            }

        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Login();
            }
        }

        private void rbLang_CheckedChanged(object sender, EventArgs e)
        {
            var rb = sender as RadioButton;
            if (rb.Checked)
            {
                Language lang = (Language)rb.Tag;
                if (lang != CommonData.ProgSetting.Language)
                {
                    if (DbMethod.UpdateProgSetting(CommonData.ColsNameTable.TbSettingParam.Language, lang.ToString()))
                    {
                        //save sucess
                        CommonData.ProgSetting.Language = lang;
                        this.TranslateAllControls();
                    }
                    else
                    {
                        //xảy ra lỗi khi update language lên db
                        MessageBox.Show("MSG_WARNING_003".Translate());
                        return;
                    }
                }
            }
        }
    }
}
