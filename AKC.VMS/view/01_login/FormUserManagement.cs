using AKC.VMS.CommonData;
using AKC.VMS.src.controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.FormSubWindows
{
    public partial class FormUserManagement : Form
    {
        private FormLoginController formLoginController = new FormLoginController();

        private UserInfo g_CurrentUser;

        public FormUserManagement(UserInfo _currentUser)
        {
            InitializeComponent();
            gridUserInfoList.AutoGenerateColumns = false;

            g_CurrentUser = _currentUser;

            lbUserID.Text = _currentUser.UserID;

            Dictionary<string, int> items = new Dictionary<string, int>();

            //comboBox1.DataSource = new BindingSource(cBox, null);

            foreach (var level in Enum.GetValues(typeof(UserLevel)))
            {
                int userLevel = (int)level;

                if(_currentUser.UserLevel> userLevel)
                {
                    object rows = new { codeNm = level.ToString(), code = userLevel };

                    items.Add(level.ToString(), userLevel);
                }
            }
            cbUserLevel.DataSource = new BindingSource(items, null);
            cbUserLevel.BindMembers("Key", "Value");

            setUserInfoList(g_CurrentUser);

        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            UserInfo param = new UserInfo();
            param.UserID = lbUserID.Text;
            param.UserPW = tbCurrentUserPW.Text.Trim();
            param.newUserPW = tbNewUserPW.Text.Trim();

            if (!chkPasswordFormat(param.newUserPW))
            {
                return;
            }

            if (formLoginController.updatePassword(param))
            {
                tbCurrentUserPW.Text = "";
                tbNewUserPW.Text = "";
                MessageBox.Show("비밀번호 변경 완료되었습니다.");
            }
            else
            {
                MessageBox.Show("비밀번호 변경 실패하였습니다.");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            UserInfo param = new UserInfo();

            param.UserID = tbUserID.Text.Trim();

            if (string.IsNullOrEmpty(param.UserID))
            {
                MessageBox.Show("등록할 유저의 ID를 입력해주세요");
                return;
            }

            param.UserPW = tbUserPW.Text.Trim();

            if (string.IsNullOrEmpty(param.UserPW))
            {
                MessageBox.Show("등록할 유저의 Password를 입력해주세요");
                return;
            }

            param.UserName = tbUserName.Text.Trim();

            if (string.IsNullOrEmpty(param.UserName))
            {
                MessageBox.Show("등록할 유저의 이름을 입력해주세요");
                return;
            }

            object level = cbUserLevel.SelectedValue;

            if (level == null)
            {
                MessageBox.Show("등록할 유저의 권한을 입력해주세요");
                return;
            }

            string userLevel = level.ToString().Trim();

            if (string.IsNullOrEmpty(userLevel))
            {
                MessageBox.Show("등록할 유저의 권한을 입력해주세요");
                return;
            }

            param.UserLevel = int.Parse(userLevel);

            if (!chkPasswordFormat(param.UserPW))
            {
                return;
            }

            if (formLoginController.createUser(param))
            {
                tbUserID.Text = "";
                tbUserPW.Text = "";
                tbUserName.Text = "";
                setUserInfoList(g_CurrentUser);
                MessageBox.Show("신규 유저 등록 완료되었습니다.");

            }
            else
            {
                MessageBox.Show("신규 유저 등록에 실패하였습니다.");
            }

        }

        private void setUserInfoList(UserInfo param)
        {
            List<UserInfo> userInfoList = formLoginController.selectUserInfoList(param);

            gridUserInfoList.DataSource = userInfoList;
        }

        private bool chkPasswordFormat(string password)
        {
            if(password == null)
            {
                MessageBox.Show("Password가 Null입니다.");
                return false;
            }

            if(password.Length > 10)
            {
                MessageBox.Show("Password는 최대 10자리 입니다.");
                return false;
            }

            Regex regex = new Regex(@"^[A-Za-z0-9가-힣]{4,10}$");

            if (!regex.IsMatch(password))
            {
                MessageBox.Show("비밀번호는 4~10자리 한글,숫자,영어만 가능합니다.");
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int rowIdx = gridUserInfoList.CurrentRow.Index;

            if (rowIdx < 0)
            {
                MessageBox.Show("삭제하실 유저의 행을 선택해주세요");
                return;
            }

            var objUserId = gridUserInfoList.CurrentRow.Cells["UserID"].Value;

            if(objUserId == null)
            {
                MessageBox.Show("선택한 행의 USER ID가 없습니다.");
                return;
            }

            UserInfo param = new UserInfo();
            param.UserID = objUserId.ToString().Trim();

            if (formLoginController.deleteUser(param))
            {
                setUserInfoList(g_CurrentUser);
                MessageBox.Show("유저 삭제 완료 되었습니다.");

            }
            else
            {
                MessageBox.Show("유저 삭제에 실패하였습니다.");
            }

        }
    }
}
