using AKC.VMS.UICustom;
using AKC.VMS.FormView;
using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Windows.Forms;
using AKC.VMS.Common;
using AKC.VMS.UserControls;
using AKC.VMS.Common.DataBase;
using System.Threading.Tasks;

namespace AKC.VMS.FormDialog
{
    public partial class frmSetting : FormBase
    {
        private ButtonCustom currentBtn;
        private Panel leftBorderBtn;
        private UserControl currentChild;
        private ucSettingDefectCode ucDefectCode;
        private ucSettingPath ucPath;
        private ucSettingProgram ucProgram;
        private ucAiModels ucAiModel;
        public frmSetting()
        {
            InitializeComponent();

            AllowMoveFormByControl(panelHeader, FormBorderStyle.FixedSingle);

            leftBorderBtn = new Panel();
            panelMenu.Controls.Add(leftBorderBtn);
            btnSettings_Click(btnDefectCodeSetting, null);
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
            }
        }
        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void OpenChild(UserControl child)
        {

            if (currentChild != null)
            {
                if (currentChild.Equals(child)) return;
                currentChild.Visible = false;
            }
            currentChild = child;
            child.Visible = true;
            child.Dock = DockStyle.Fill;
            panelContent.Controls.Add(child);
            panelContent.Tag = child;
            child.BringToFront();
        }
        private void btnSettings_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, Color.Turquoise);
            if (sender.Equals(btnDefectCodeSetting))
            {
                if (ucDefectCode == null) ucDefectCode = new ucSettingDefectCode();
                OpenChild(ucDefectCode);
            }
            else if (sender.Equals(btnPathSettings))
            {
                if (ucPath == null) ucPath = new ucSettingPath();
                OpenChild(ucPath);
            }
            else if (sender.Equals(btnProgSettings))
            {
                if (ucProgram == null) ucProgram = new ucSettingProgram();
                OpenChild(ucProgram);
            }
            else if (sender.Equals(btnAiModels))
            {
                if (ucAiModel == null) ucAiModel = new ucAiModels();
                OpenChild(ucAiModel);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ucDefectCode != null)
            {
                if (!ucDefectCode.Save())
                {
                    MessageBox.Show("Save defect code settings error!");
                    this.DialogResult = DialogResult.None;
                    return;
                }
            }
            if (ucPath != null)
            {
                if (!ucPath.Save())
                {
                    MessageBox.Show("Save paths settings error!");
                    this.DialogResult = DialogResult.None;
                    return;
                }
            }
            if (ucProgram != null)
            {
                if (!ucProgram.Save())
                {
                    MessageBox.Show("Save program settings error!");
                    this.DialogResult = DialogResult.None;
                    return;
                }
            }
            if(ucAiModel != null)
            {
                if (!ucAiModel.Save())
                {
                    MessageBox.Show("Save AI Models settings error!");
                    this.DialogResult = DialogResult.None;
                    return;
                }
            }
            this.DialogResult = DialogResult.OK;
        }
    }
}
