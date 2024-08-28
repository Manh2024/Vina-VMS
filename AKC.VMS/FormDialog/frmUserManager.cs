using System;
using System.Windows.Forms;
using AKC.VMS.Common;
using System.Linq;
using System.Drawing.Drawing2D;
using System.Drawing;
using AKC.VMS.UICustom;
using AKC.VMS.Common.DataBase;
using System.Collections.Generic;

namespace AKC.VMS.FormDialog
{
    public partial class frmUserManager : FormBase
    {
        UserInfo curUser;
        public frmUserManager()
        {

            InitializeComponent();

            AllowMoveFormByControl(new Control[] { panelHeader, userManager }, FormBorderStyle.FixedSingle);

            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, pbImage.Width, pbImage.Height);
                gp.Flatten();
                pbImage.Region = new Region(gp);
            }
            curUser = CommonData.CurUser;

            panelChangePass.Dock = DockStyle.Fill;
            panelRegist.Dock = DockStyle.Fill;
            btnShow_Click(btnShowChangePass, null);

            if (curUser.ProfileImage != null)
            {
                pbImage.Image = curUser.ProfileImage;
            }

            if ((int)curUser.UserLevel < (int)UserLevel.Engineer)
            {
                btnShowRegist.Visible = false;
            }
            else
            {
                btnRegist.Visible = true;
                var levelAllowRegist = Enum.GetNames(typeof(UserLevel)).Where(u => u.ToEnum<UserLevel>() < curUser.UserLevel).ToArray();
                cbRole.Items.AddRange(levelAllowRegist);
                cbRole.SelectedIndex = 0;
            }

            toolTip1.SetToolTip(pbImage, "IMG_CHANGE".Translate());
            toolTip1.SetToolTip(btnDeleteImage, "IMG_DELETE".Translate());
        }

        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            var btnClick = (sender as ButtonCustom);
            ButtonCustom btnUnClick;
            var isChangePass = btnClick.Equals(btnShowChangePass);
            if (isChangePass)
                btnUnClick = btnShowRegist;
            else
                btnUnClick = btnShowChangePass;

            btnClick.BackColor = panelChangePass.BackColor;
            btnClick.ForeColor = Color.Violet;
            btnClick.IconColor = Color.Plum;
            btnClick.BorderSize = 0;
            btnClick.Checked = true;

            btnUnClick.BackColor = Color.Transparent;
            btnUnClick.ForeColor = Color.Gainsboro;
            btnUnClick.IconColor = Color.Gainsboro;
            btnUnClick.BorderSize = 1;
            btnUnClick.Checked = false;

            panelChangePass.Visible = isChangePass;
            panelRegist.Visible = !isChangePass;
        }

        private void pbImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Open Image",
                CheckFileExists = true,
                CheckPathExists = true,
                RestoreDirectory = true,
                Filter = "Image file |*.png;*.jpg;*.jpge;*.bmp;*.gif;*.ico",
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                Bitmap bm = new Bitmap(openFileDialog.FileName);
                bool bWH = (bm.Width - bm.Height) < 0;
                var rectCenterBm = new Rectangle()
                {
                    X = bWH? 0 : (bm.Width - bm.Height) / 2,
                    Y = bWH? (bm.Height - bm.Width) / 2 : 0,
                    Width = bWH? bm.Width : bm.Height,
                    Height = bWH? bm.Width : bm.Height,
                };
                Bitmap cropImg = bm.Clone(rectCenterBm, bm.PixelFormat);
                Bitmap img = new Bitmap(cropImg, pbImage.Size);
                bm.Dispose();
                cropImg.Dispose();
                
                pbImage.Image = img;
                curUser.ProfileImage = pbImage.Image;
                DbMethod.UpdateUserInfo(curUser);

                IsChangeImage = true;
            }
        }
        private void btnDeleteImage_Click(object sender, EventArgs e)
        {
            curUser.ProfileImage = null;
            pbImage.Image = Properties.Resources.User_256;
            DbMethod.UpdateUserInfo(curUser);

            IsChangeImage = true;
        }
        public bool IsChangeImage = false;
        private void btnUpdatePass_Click(object sender, EventArgs e)
        {
            string curPass = txtCurPass.Text;
            string newPass = txtNewPass.Text;
            string newPassConfirm = txtConfirmNewPass.Text;
            if (curPass != curUser.UserPW)
            {
                MessageBox.Show("MSG_WARNING_004".Translate());//Current password is incorrect!
                txtCurPass.Focus();
                return;
            }
            if (newPass.Length == 0)
            {
                MessageBox.Show("MSG_WARNING_005".Translate());//Password must be at least 1 character!
                txtNewPass.Focus();
                return;

            }
            if (newPass != newPassConfirm)
            {
                MessageBox.Show("MSG_WARNING_006".Translate());//New password and confirm password do not match!
                txtNewPass.Focus();
                return;
            }
            curUser.UserPW = newPass;
            if (DbMethod.UpdateUserInfo(curUser))
            {
                MessageBox.Show("MSG_INFO_003".Translate());//Password changed successfully!
                txtCurPass.Text = "";
                txtNewPass.Text = "";
                txtConfirmNewPass.Text = "";
            }
        }

        private void btnRegist_Click(object sender, EventArgs e)
        {
            string userID = txtUserID.Text;
            string userName = txtUserName.Text;
            string userPass = txtPassRegist.Text;
            UserLevel userLevel = cbRole.Text.ToEnum<UserLevel>().Value;
            if (string.IsNullOrWhiteSpace(userID) || string.IsNullOrEmpty(userPass) || string.IsNullOrWhiteSpace(userName))
            {
                MessageBox.Show("MSG_WARNING_001".Translate());//User ID and password cannot be left blank!
                txtUserID.Focus();
                return;
            }
            if (!DbMethod.IsUserExist(txtUserID.Text))
            {
                var user = new UserInfo()
                {
                    UserID = userID,
                    UserName = userName,
                    UserPW = userPass,
                    UserLevel = userLevel
                };
                if (DbMethod.InsertUser(user))
                {
                    MessageBox.Show("MSG_INFO_004".Translate()); //User registration successful!
                    txtUserID.Text = "";
                    txtUserName.Text = "";
                    txtPassRegist.Text = "";
                }
            }
            else
            {
                MessageBox.Show("MSG_WARNING_007".Translate());//User ID already exists!
                txtUserID.Focus();
                return;
            }
        }

    }
}
