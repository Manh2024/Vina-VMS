using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AKC.CommonTools;
using AKC.VMS.common;
using AKC.VMS.CommonData;
using AKC.VMS.FormSubWindows;
using AKC.VMS.src.controller;

namespace AKC.VMS
{
    public partial class FormLogin : Form
    {
        private FormLoginController formLoginController = new FormLoginController();

        const string SUPER_ID = "akc";
        const string SUPER_PWD = "5099";
        const string SUPER_NAME = "AKC";

        public FormLogin()
        {
            InitializeComponent();

            chkDefaultUserInfo();
        }

        private void Login_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(null, null);
            }
        }

        private void chkDefaultUserInfo()
        {
            UserInfo param = new UserInfo();
            param.UserID = SUPER_ID;
            param.UserPW = SUPER_PWD;
            param.UserName = SUPER_NAME;
            param.UserLevel = (int)UserLevel.MAKER;

            if (!formLoginController.chkAndCreateAdminUser(param))
            {
                MessageBox.Show("관리자 계정 존재여부 체크중 문제가 발생했습니다.");
                Application.Exit();
            }

        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            UserInfo userInfo = chkAndSelectUserInfo();

            if (userInfo == null)
            {
                return;
            }

            using (var formUserManagement = new FormUserManagement(userInfo))
            {
                ComFormUtill.callModal(this, formUserManagement);
            }
        }

        private UserInfo chkAndSelectUserInfo()
        {
            UserInfo result = null;

            string UserID = tbUserID.Text.Trim();
            string UserPW = tbUserPW.Text.Trim();

            if (string.IsNullOrEmpty(UserID))
            {
                MessageBox.Show("ID를 입력해주세요");
                return result;
            }

            if (string.IsNullOrEmpty(UserPW))
            {
                MessageBox.Show("Password를 입력해주세요");
                return result;
            }

            UserInfo param = new UserInfo();
            param.UserID = tbUserID.Text;
            param.UserPW = tbUserPW.Text;

            result = formLoginController.chkAndSelectUserInfo(param);

            if (result == null)
            {
                return result;
            }

            return result;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            UserInfo userInfo = chkAndSelectUserInfo();

            if (userInfo == null)
            {
                return;
            }

            ComGlobal.loggedInUser = userInfo;

            this.DialogResult = DialogResult.OK;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
