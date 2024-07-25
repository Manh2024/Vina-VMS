namespace AKC.VMS.FormView
{
    partial class frmLogin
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
            this.panelGradient1 = new AKC.VMS.UICustom.Controls_Custom.PanelGradient();
            this.rbVie = new System.Windows.Forms.RadioButton();
            this.rbKor = new System.Windows.Forms.RadioButton();
            this.rbEng = new System.Windows.Forms.RadioButton();
            this.lbMsg = new System.Windows.Forms.Label();
            this.btnRegister = new AKC.VMS.UICustom.ButtonCustom();
            this.btnLogin = new AKC.VMS.UICustom.ButtonCustom();
            this.btnClose = new AKC.VMS.UICustom.ButtonCustom();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.PASSW = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.USER_ID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelGradient1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelGradient1
            // 
            this.panelGradient1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.panelGradient1.Controls.Add(this.rbVie);
            this.panelGradient1.Controls.Add(this.rbKor);
            this.panelGradient1.Controls.Add(this.rbEng);
            this.panelGradient1.Controls.Add(this.lbMsg);
            this.panelGradient1.Controls.Add(this.btnRegister);
            this.panelGradient1.Controls.Add(this.btnLogin);
            this.panelGradient1.Controls.Add(this.btnClose);
            this.panelGradient1.Controls.Add(this.label4);
            this.panelGradient1.Controls.Add(this.txtPassword);
            this.panelGradient1.Controls.Add(this.PASSW);
            this.panelGradient1.Controls.Add(this.txtUserName);
            this.panelGradient1.Controls.Add(this.USER_ID);
            this.panelGradient1.Controls.Add(this.label1);
            this.panelGradient1.Controls.Add(this.pictureBox1);
            this.panelGradient1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGradient1.DrawBorderColor = false;
            this.panelGradient1.GradientAngle = 90F;
            this.panelGradient1.GradientColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.panelGradient1.GradientColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.panelGradient1.Location = new System.Drawing.Point(0, 0);
            this.panelGradient1.Margin = new System.Windows.Forms.Padding(4);
            this.panelGradient1.Name = "panelGradient1";
            this.panelGradient1.Size = new System.Drawing.Size(340, 515);
            this.panelGradient1.TabIndex = 0;
            // 
            // rbVie
            // 
            this.rbVie.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbVie.AutoSize = true;
            this.rbVie.BackColor = System.Drawing.Color.Transparent;
            this.rbVie.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbVie.Location = new System.Drawing.Point(214, 191);
            this.rbVie.Name = "rbVie";
            this.rbVie.Size = new System.Drawing.Size(84, 21);
            this.rbVie.TabIndex = 13;
            this.rbVie.TabStop = true;
            this.rbVie.Text = "Tiếng Việt";
            this.rbVie.UseVisualStyleBackColor = false;
            this.rbVie.CheckedChanged += new System.EventHandler(this.rbLang_CheckedChanged);
            // 
            // rbKor
            // 
            this.rbKor.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbKor.AutoSize = true;
            this.rbKor.BackColor = System.Drawing.Color.Transparent;
            this.rbKor.Location = new System.Drawing.Point(131, 191);
            this.rbKor.Name = "rbKor";
            this.rbKor.Size = new System.Drawing.Size(65, 21);
            this.rbKor.TabIndex = 12;
            this.rbKor.TabStop = true;
            this.rbKor.Text = "한국어";
            this.rbKor.UseVisualStyleBackColor = false;
            this.rbKor.CheckedChanged += new System.EventHandler(this.rbLang_CheckedChanged);
            // 
            // rbEng
            // 
            this.rbEng.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbEng.AutoSize = true;
            this.rbEng.BackColor = System.Drawing.Color.Transparent;
            this.rbEng.Location = new System.Drawing.Point(44, 191);
            this.rbEng.Name = "rbEng";
            this.rbEng.Size = new System.Drawing.Size(67, 21);
            this.rbEng.TabIndex = 11;
            this.rbEng.TabStop = true;
            this.rbEng.Text = "English";
            this.rbEng.UseVisualStyleBackColor = false;
            this.rbEng.CheckedChanged += new System.EventHandler(this.rbLang_CheckedChanged);
            // 
            // lbMsg
            // 
            this.lbMsg.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbMsg.AutoSize = true;
            this.lbMsg.BackColor = System.Drawing.Color.Transparent;
            this.lbMsg.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMsg.ForeColor = System.Drawing.Color.Red;
            this.lbMsg.Location = new System.Drawing.Point(42, 346);
            this.lbMsg.Name = "lbMsg";
            this.lbMsg.Size = new System.Drawing.Size(60, 17);
            this.lbMsg.TabIndex = 9;
            this.lbMsg.Text = "message";
            // 
            // btnRegister
            // 
            this.btnRegister.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRegister.AutoIconColor = false;
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnRegister.BorderColor = System.Drawing.Color.DimGray;
            this.btnRegister.BorderRadius = 8;
            this.btnRegister.BorderSize = 1;
            this.btnRegister.Checked = false;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnRegister.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnRegister.HideText = false;
            this.btnRegister.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnRegister.IconColor = System.Drawing.Color.Black;
            this.btnRegister.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRegister.IconSize = 25;
            this.btnRegister.IsUseThemeColor = false;
            this.btnRegister.Location = new System.Drawing.Point(202, 438);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(96, 40);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Text = "Register";
            this.btnRegister.TextColor = System.Drawing.SystemColors.Highlight;
            this.btnRegister.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogin.AutoIconColor = false;
            this.btnLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnLogin.BorderColor = System.Drawing.Color.DimGray;
            this.btnLogin.BorderRadius = 8;
            this.btnLogin.BorderSize = 1;
            this.btnLogin.Checked = false;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnLogin.HideText = false;
            this.btnLogin.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnLogin.IconColor = System.Drawing.Color.Black;
            this.btnLogin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnLogin.IconSize = 25;
            this.btnLogin.IsUseThemeColor = false;
            this.btnLogin.Location = new System.Drawing.Point(44, 438);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(96, 40);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text = "Login";
            this.btnLogin.TextColor = System.Drawing.SystemColors.Highlight;
            this.btnLogin.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.AutoIconColor = false;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnClose.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnClose.BorderColor = System.Drawing.Color.Gray;
            this.btnClose.BorderRadius = 0;
            this.btnClose.BorderSize = 1;
            this.btnClose.Checked = false;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnClose.HideText = false;
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.X;
            this.btnClose.IconColor = System.Drawing.Color.Red;
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnClose.IconSize = 18;
            this.btnClose.IsUseThemeColor = false;
            this.btnClose.Location = new System.Drawing.Point(312, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(25, 25);
            this.btnClose.TabIndex = 6;
            this.btnClose.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnClose.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI Emoji", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label4.Location = new System.Drawing.Point(116, 139);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 43);
            this.label4.TabIndex = 5;
            this.label4.Text = "Login";
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtPassword.Location = new System.Drawing.Point(44, 312);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(254, 25);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);
            // 
            // PASSW
            // 
            this.PASSW.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.PASSW.AutoSize = true;
            this.PASSW.BackColor = System.Drawing.Color.Transparent;
            this.PASSW.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PASSW.ForeColor = System.Drawing.Color.Silver;
            this.PASSW.Location = new System.Drawing.Point(42, 291);
            this.PASSW.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.PASSW.Name = "PASSW";
            this.PASSW.Size = new System.Drawing.Size(67, 17);
            this.PASSW.TabIndex = 4;
            this.PASSW.Text = "Password:";
            // 
            // txtUserName
            // 
            this.txtUserName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtUserName.Location = new System.Drawing.Point(44, 253);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(4);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(254, 25);
            this.txtUserName.TabIndex = 1;
            this.txtUserName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUserName_KeyDown);
            // 
            // USER_ID
            // 
            this.USER_ID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.USER_ID.AutoSize = true;
            this.USER_ID.BackColor = System.Drawing.Color.Transparent;
            this.USER_ID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.USER_ID.ForeColor = System.Drawing.Color.Silver;
            this.USER_ID.Location = new System.Drawing.Point(42, 228);
            this.USER_ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.USER_ID.Name = "USER_ID";
            this.USER_ID.Size = new System.Drawing.Size(54, 17);
            this.USER_ID.TabIndex = 4;
            this.USER_ID.Text = "User ID:";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Segoe UI Emoji", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(63, 68);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 43);
            this.label1.TabIndex = 3;
            this.label1.Text = "VSM SYSTEM";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::AKC.VMS.Properties.Resources.img_logo;
            this.pictureBox1.Location = new System.Drawing.Point(102, 5);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(134, 58);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(340, 515);
            this.Controls.Add(this.panelGradient1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Silver;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Login";
            this.panelGradient1.ResumeLayout(false);
            this.panelGradient1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private UICustom.Controls_Custom.PanelGradient panelGradient1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label USER_ID;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label PASSW;
        private System.Windows.Forms.Label label4;
        private UICustom.ButtonCustom btnClose;
        private UICustom.ButtonCustom btnLogin;
        private UICustom.ButtonCustom btnRegister;
        private System.Windows.Forms.Label lbMsg;
        private System.Windows.Forms.RadioButton rbEng;
        private System.Windows.Forms.RadioButton rbVie;
        private System.Windows.Forms.RadioButton rbKor;
    }
}