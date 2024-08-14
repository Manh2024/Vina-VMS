namespace AKC.VMS.FormDialog
{
    partial class frmUserManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUserManager));
            this.panelChangePass = new System.Windows.Forms.Panel();
            this.btnUpdatePass = new AKC.VMS.UICustom.ButtonCustom();
            this.txtConfirmNewPass = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNewPass = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCurPass = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnShowRegist = new AKC.VMS.UICustom.ButtonCustom();
            this.btnShowChangePass = new AKC.VMS.UICustom.ButtonCustom();
            this.panelGradient1 = new AKC.VMS.UICustom.Controls_Custom.PanelGradient();
            this.btnDeleteImage = new AKC.VMS.UICustom.ButtonCustom();
            this.pbImage = new System.Windows.Forms.PictureBox();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnCloseForm = new AKC.VMS.UICustom.ButtonCustom();
            this.panelRegist = new System.Windows.Forms.Panel();
            this.cbRole = new AKC.VMS.UICustom.ComboBoxCustom();
            this.label8 = new System.Windows.Forms.Label();
            this.btnRegist = new AKC.VMS.UICustom.ButtonCustom();
            this.txtPassRegist = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtUserID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelChangePass.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelGradient1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelRegist.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelChangePass
            // 
            this.panelChangePass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.panelChangePass.Controls.Add(this.btnUpdatePass);
            this.panelChangePass.Controls.Add(this.txtConfirmNewPass);
            this.panelChangePass.Controls.Add(this.label4);
            this.panelChangePass.Controls.Add(this.txtNewPass);
            this.panelChangePass.Controls.Add(this.label3);
            this.panelChangePass.Controls.Add(this.txtCurPass);
            this.panelChangePass.Controls.Add(this.label2);
            this.panelChangePass.Location = new System.Drawing.Point(3, 246);
            this.panelChangePass.Name = "panelChangePass";
            this.panelChangePass.Size = new System.Drawing.Size(311, 110);
            this.panelChangePass.TabIndex = 7;
            // 
            // btnUpdatePass
            // 
            this.btnUpdatePass.AutoIconColor = false;
            this.btnUpdatePass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.btnUpdatePass.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.btnUpdatePass.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnUpdatePass.BorderRadius = 10;
            this.btnUpdatePass.BorderSize = 1;
            this.btnUpdatePass.Checked = false;
            this.btnUpdatePass.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateBlue;
            this.btnUpdatePass.FlatAppearance.BorderSize = 0;
            this.btnUpdatePass.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnUpdatePass.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnUpdatePass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePass.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnUpdatePass.HideText = false;
            this.btnUpdatePass.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnUpdatePass.IconColor = System.Drawing.Color.Black;
            this.btnUpdatePass.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnUpdatePass.IconSize = 25;
            this.btnUpdatePass.IsUseThemeColor = false;
            this.btnUpdatePass.Location = new System.Drawing.Point(23, 233);
            this.btnUpdatePass.Name = "btnUpdatePass";
            this.btnUpdatePass.Size = new System.Drawing.Size(138, 40);
            this.btnUpdatePass.TabIndex = 2;
            this.btnUpdatePass.Text = "Update password";
            this.btnUpdatePass.TextColor = System.Drawing.Color.Gainsboro;
            this.btnUpdatePass.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnUpdatePass.UseVisualStyleBackColor = false;
            this.btnUpdatePass.Click += new System.EventHandler(this.btnUpdatePass_Click);
            // 
            // txtConfirmNewPass
            // 
            this.txtConfirmNewPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtConfirmNewPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmNewPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmNewPass.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtConfirmNewPass.Location = new System.Drawing.Point(168, 125);
            this.txtConfirmNewPass.Margin = new System.Windows.Forms.Padding(4);
            this.txtConfirmNewPass.Name = "txtConfirmNewPass";
            this.txtConfirmNewPass.PasswordChar = '*';
            this.txtConfirmNewPass.Size = new System.Drawing.Size(237, 25);
            this.txtConfirmNewPass.TabIndex = 16;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(158, 21);
            this.label4.TabIndex = 15;
            this.label4.Text = "Confirm new password:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNewPass
            // 
            this.txtNewPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtNewPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewPass.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtNewPass.Location = new System.Drawing.Point(168, 79);
            this.txtNewPass.Margin = new System.Windows.Forms.Padding(4);
            this.txtNewPass.Name = "txtNewPass";
            this.txtNewPass.PasswordChar = '*';
            this.txtNewPass.Size = new System.Drawing.Size(237, 25);
            this.txtNewPass.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 21);
            this.label3.TabIndex = 13;
            this.label3.Text = "New password:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCurPass
            // 
            this.txtCurPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtCurPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCurPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurPass.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtCurPass.Location = new System.Drawing.Point(168, 33);
            this.txtCurPass.Margin = new System.Windows.Forms.Padding(4);
            this.txtCurPass.Name = "txtCurPass";
            this.txtCurPass.PasswordChar = '*';
            this.txtCurPass.Size = new System.Drawing.Size(237, 25);
            this.txtCurPass.TabIndex = 12;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(158, 21);
            this.label2.TabIndex = 11;
            this.label2.Text = "Current password:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.panel2.Controls.Add(this.btnShowRegist);
            this.panel2.Controls.Add(this.btnShowChangePass);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 208);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(414, 35);
            this.panel2.TabIndex = 5;
            // 
            // btnShowRegist
            // 
            this.btnShowRegist.AutoIconColor = false;
            this.btnShowRegist.BackColor = System.Drawing.Color.Transparent;
            this.btnShowRegist.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnShowRegist.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnShowRegist.BorderRadius = 0;
            this.btnShowRegist.BorderSize = 1;
            this.btnShowRegist.Checked = false;
            this.btnShowRegist.FlatAppearance.BorderSize = 0;
            this.btnShowRegist.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnShowRegist.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnShowRegist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowRegist.ForeColor = System.Drawing.Color.Violet;
            this.btnShowRegist.HideText = false;
            this.btnShowRegist.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.btnShowRegist.IconColor = System.Drawing.Color.Plum;
            this.btnShowRegist.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnShowRegist.IconSize = 25;
            this.btnShowRegist.IsUseThemeColor = false;
            this.btnShowRegist.Location = new System.Drawing.Point(168, 3);
            this.btnShowRegist.Margin = new System.Windows.Forms.Padding(0);
            this.btnShowRegist.Name = "btnShowRegist";
            this.btnShowRegist.Size = new System.Drawing.Size(165, 32);
            this.btnShowRegist.TabIndex = 1;
            this.btnShowRegist.Text = "Regist";
            this.btnShowRegist.TextColor = System.Drawing.Color.Violet;
            this.btnShowRegist.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnShowRegist.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnShowRegist.UseVisualStyleBackColor = false;
            this.btnShowRegist.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // btnShowChangePass
            // 
            this.btnShowChangePass.AutoIconColor = false;
            this.btnShowChangePass.BackColor = System.Drawing.Color.Transparent;
            this.btnShowChangePass.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnShowChangePass.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnShowChangePass.BorderRadius = 0;
            this.btnShowChangePass.BorderSize = 1;
            this.btnShowChangePass.Checked = false;
            this.btnShowChangePass.FlatAppearance.BorderSize = 0;
            this.btnShowChangePass.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnShowChangePass.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnShowChangePass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowChangePass.ForeColor = System.Drawing.Color.Violet;
            this.btnShowChangePass.HideText = false;
            this.btnShowChangePass.IconChar = FontAwesome.Sharp.IconChar.Key;
            this.btnShowChangePass.IconColor = System.Drawing.Color.Plum;
            this.btnShowChangePass.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnShowChangePass.IconSize = 25;
            this.btnShowChangePass.IsUseThemeColor = false;
            this.btnShowChangePass.Location = new System.Drawing.Point(3, 3);
            this.btnShowChangePass.Margin = new System.Windows.Forms.Padding(0);
            this.btnShowChangePass.Name = "btnShowChangePass";
            this.btnShowChangePass.Size = new System.Drawing.Size(165, 32);
            this.btnShowChangePass.TabIndex = 0;
            this.btnShowChangePass.Text = "Change password";
            this.btnShowChangePass.TextColor = System.Drawing.Color.Violet;
            this.btnShowChangePass.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnShowChangePass.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnShowChangePass.UseVisualStyleBackColor = false;
            this.btnShowChangePass.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // panelGradient1
            // 
            this.panelGradient1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.panelGradient1.Controls.Add(this.btnDeleteImage);
            this.panelGradient1.Controls.Add(this.pbImage);
            this.panelGradient1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGradient1.DrawBorderColor = false;
            this.panelGradient1.GradientAngle = 90F;
            this.panelGradient1.GradientColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.panelGradient1.GradientColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.panelGradient1.Location = new System.Drawing.Point(0, 40);
            this.panelGradient1.Name = "panelGradient1";
            this.panelGradient1.Size = new System.Drawing.Size(414, 168);
            this.panelGradient1.TabIndex = 6;
            // 
            // btnDeleteImage
            // 
            this.btnDeleteImage.AutoIconColor = false;
            this.btnDeleteImage.BackColor = System.Drawing.Color.Transparent;
            this.btnDeleteImage.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnDeleteImage.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnDeleteImage.BorderRadius = 0;
            this.btnDeleteImage.BorderSize = 0;
            this.btnDeleteImage.Checked = false;
            this.btnDeleteImage.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateBlue;
            this.btnDeleteImage.FlatAppearance.BorderSize = 0;
            this.btnDeleteImage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnDeleteImage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnDeleteImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteImage.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnDeleteImage.HideText = false;
            this.btnDeleteImage.IconChar = FontAwesome.Sharp.IconChar.TrashCanXmark;
            this.btnDeleteImage.IconColor = System.Drawing.Color.IndianRed;
            this.btnDeleteImage.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnDeleteImage.IconSize = 25;
            this.btnDeleteImage.IsUseThemeColor = false;
            this.btnDeleteImage.Location = new System.Drawing.Point(252, 125);
            this.btnDeleteImage.Name = "btnDeleteImage";
            this.btnDeleteImage.Size = new System.Drawing.Size(30, 30);
            this.btnDeleteImage.TabIndex = 1;
            this.btnDeleteImage.TextColor = System.Drawing.Color.Gainsboro;
            this.btnDeleteImage.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.toolTip1.SetToolTip(this.btnDeleteImage, "Delete Image");
            this.btnDeleteImage.UseVisualStyleBackColor = false;
            this.btnDeleteImage.Click += new System.EventHandler(this.btnDeleteImage_Click);
            // 
            // pbImage
            // 
            this.pbImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pbImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbImage.Image = global::AKC.VMS.Properties.Resources.User_256;
            this.pbImage.Location = new System.Drawing.Point(139, 19);
            this.pbImage.Name = "pbImage";
            this.pbImage.Size = new System.Drawing.Size(130, 130);
            this.pbImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbImage.TabIndex = 0;
            this.pbImage.TabStop = false;
            this.pbImage.Click += new System.EventHandler(this.pbImage_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.pictureBox1);
            this.panelHeader.Controls.Add(this.btnCloseForm);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.ForeColor = System.Drawing.Color.White;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(414, 40);
            this.panelHeader.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.label1.Location = new System.Drawing.Point(38, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "User Manager";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(35, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // btnCloseForm
            // 
            this.btnCloseForm.AutoIconColor = false;
            this.btnCloseForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnCloseForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnCloseForm.BorderColor = System.Drawing.Color.Turquoise;
            this.btnCloseForm.BorderRadius = 0;
            this.btnCloseForm.BorderSize = 0;
            this.btnCloseForm.Checked = false;
            this.btnCloseForm.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCloseForm.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnCloseForm.FlatAppearance.BorderSize = 0;
            this.btnCloseForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseForm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.HideText = false;
            this.btnCloseForm.IconChar = FontAwesome.Sharp.IconChar.Close;
            this.btnCloseForm.IconColor = System.Drawing.Color.White;
            this.btnCloseForm.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnCloseForm.IconSize = 27;
            this.btnCloseForm.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnCloseForm.IsUseThemeColor = false;
            this.btnCloseForm.Location = new System.Drawing.Point(377, 0);
            this.btnCloseForm.Name = "btnCloseForm";
            this.btnCloseForm.Size = new System.Drawing.Size(37, 40);
            this.btnCloseForm.TabIndex = 2;
            this.btnCloseForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnCloseForm.UseVisualStyleBackColor = true;
            this.btnCloseForm.Click += new System.EventHandler(this.btnCloseForm_Click);
            // 
            // panelRegist
            // 
            this.panelRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.panelRegist.Controls.Add(this.cbRole);
            this.panelRegist.Controls.Add(this.label8);
            this.panelRegist.Controls.Add(this.btnRegist);
            this.panelRegist.Controls.Add(this.txtPassRegist);
            this.panelRegist.Controls.Add(this.label5);
            this.panelRegist.Controls.Add(this.txtUserName);
            this.panelRegist.Controls.Add(this.label6);
            this.panelRegist.Controls.Add(this.txtUserID);
            this.panelRegist.Controls.Add(this.label7);
            this.panelRegist.Location = new System.Drawing.Point(51, 362);
            this.panelRegist.Name = "panelRegist";
            this.panelRegist.Size = new System.Drawing.Size(337, 157);
            this.panelRegist.TabIndex = 8;
            // 
            // cbRole
            // 
            this.cbRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.cbRole.BorderColor = System.Drawing.Color.DimGray;
            this.cbRole.BorderSize = 1;
            this.cbRole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRole.ForeColor = System.Drawing.Color.Gainsboro;
            this.cbRole.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(176)))), ((int)(((byte)(231)))));
            this.cbRole.IsColorTextbox = false;
            this.cbRole.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.cbRole.ListTextColor = System.Drawing.Color.Gainsboro;
            this.cbRole.Location = new System.Drawing.Point(167, 171);
            this.cbRole.MinimumSize = new System.Drawing.Size(50, 27);
            this.cbRole.Name = "cbRole";
            this.cbRole.Padding = new System.Windows.Forms.Padding(1);
            this.cbRole.Size = new System.Drawing.Size(238, 27);
            this.cbRole.TabIndex = 18;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 174);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(158, 21);
            this.label8.TabIndex = 17;
            this.label8.Text = "Role:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnRegist
            // 
            this.btnRegist.AutoIconColor = false;
            this.btnRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.btnRegist.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.btnRegist.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnRegist.BorderRadius = 10;
            this.btnRegist.BorderSize = 1;
            this.btnRegist.Checked = false;
            this.btnRegist.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateBlue;
            this.btnRegist.FlatAppearance.BorderSize = 0;
            this.btnRegist.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnRegist.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnRegist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegist.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegist.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnRegist.HideText = false;
            this.btnRegist.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnRegist.IconColor = System.Drawing.Color.Black;
            this.btnRegist.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRegist.IconSize = 25;
            this.btnRegist.IsUseThemeColor = false;
            this.btnRegist.Location = new System.Drawing.Point(23, 233);
            this.btnRegist.Name = "btnRegist";
            this.btnRegist.Size = new System.Drawing.Size(138, 40);
            this.btnRegist.TabIndex = 2;
            this.btnRegist.Text = "Regist";
            this.btnRegist.TextColor = System.Drawing.Color.Gainsboro;
            this.btnRegist.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnRegist.UseVisualStyleBackColor = false;
            this.btnRegist.Click += new System.EventHandler(this.btnRegist_Click);
            // 
            // txtPassRegist
            // 
            this.txtPassRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtPassRegist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassRegist.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassRegist.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtPassRegist.Location = new System.Drawing.Point(168, 125);
            this.txtPassRegist.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassRegist.Name = "txtPassRegist";
            this.txtPassRegist.PasswordChar = '*';
            this.txtPassRegist.Size = new System.Drawing.Size(237, 25);
            this.txtPassRegist.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 127);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(158, 21);
            this.label5.TabIndex = 15;
            this.label5.Text = "Password:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtUserName
            // 
            this.txtUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtUserName.Location = new System.Drawing.Point(168, 79);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(4);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(237, 25);
            this.txtUserName.TabIndex = 14;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 81);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(158, 21);
            this.label6.TabIndex = 13;
            this.label6.Text = "User Name:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtUserID
            // 
            this.txtUserID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtUserID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserID.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtUserID.Location = new System.Drawing.Point(168, 33);
            this.txtUserID.Margin = new System.Windows.Forms.Padding(4);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(237, 25);
            this.txtUserID.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 35);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(158, 21);
            this.label7.TabIndex = 11;
            this.label7.Text = "User ID:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmUserManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(414, 528);
            this.Controls.Add(this.panelRegist);
            this.Controls.Add(this.panelChangePass);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panelGradient1);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Gainsboro;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmUserManager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.panelChangePass.ResumeLayout(false);
            this.panelChangePass.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panelGradient1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelRegist.ResumeLayout(false);
            this.panelRegist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private AKC.VMS.UICustom.ButtonCustom btnCloseForm;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private UICustom.ButtonCustom btnUpdatePass;
        private System.Windows.Forms.Panel panel2;
        private UICustom.ButtonCustom btnShowRegist;
        private UICustom.ButtonCustom btnShowChangePass;
        private UICustom.Controls_Custom.PanelGradient panelGradient1;
        private System.Windows.Forms.Panel panelChangePass;
        private System.Windows.Forms.TextBox txtCurPass;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtConfirmNewPass;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNewPass;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pbImage;
        private System.Windows.Forms.Panel panelRegist;
        private UICustom.ComboBoxCustom cbRole;
        private System.Windows.Forms.Label label8;
        private UICustom.ButtonCustom btnRegist;
        private System.Windows.Forms.TextBox txtPassRegist;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtUserID;
        private System.Windows.Forms.Label label7;
        private UICustom.ButtonCustom btnDeleteImage;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

