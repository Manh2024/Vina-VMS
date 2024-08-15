namespace AKC.VMS
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.timerDisplayMenu = new System.Windows.Forms.Timer(this.components);
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnSetting = new AKC.VMS.UICustom.ButtonCustom();
            this.btnExportITS = new AKC.VMS.UICustom.ButtonCustom();
            this.btnMain = new AKC.VMS.UICustom.ButtonCustom();
            this.btnShowTextBtn = new AKC.VMS.UICustom.ButtonCustom();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnLogOut = new AKC.VMS.UICustom.ButtonCustom();
            this.tbPanelUserInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lbRole = new System.Windows.Forms.Label();
            this.ROLE = new System.Windows.Forms.Label();
            this.USER_ID = new System.Windows.Forms.Label();
            this.lbUserID = new System.Windows.Forms.Label();
            this.btnUserSetting = new System.Windows.Forms.Button();
            this.lbTime = new System.Windows.Forms.Label();
            this.btnMaximumSizeForm = new AKC.VMS.UICustom.ButtonCustom();
            this.btnCloseForm = new AKC.VMS.UICustom.ButtonCustom();
            this.btnMinimizeForm = new AKC.VMS.UICustom.ButtonCustom();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.contextMenuUser = new AKC.VMS.UICustom.ContextMenuStripCustom();
            this.tsmiUserManager = new AKC.VMS.UICustom.ToolStripMenuItemCustom();
            this.tsmiLogout = new AKC.VMS.UICustom.ToolStripMenuItemCustom();
            this.panelMenu.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.tbPanelUserInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.contextMenuUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerDisplayMenu
            // 
            this.timerDisplayMenu.Enabled = true;
            this.timerDisplayMenu.Interval = 500;
            this.timerDisplayMenu.Tick += new System.EventHandler(this.timerDisplayMenu_Tick);
            // 
            // panelDesktop
            // 
            this.panelDesktop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.panelDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesktop.Location = new System.Drawing.Point(200, 75);
            this.panelDesktop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(1155, 751);
            this.panelDesktop.TabIndex = 2;
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.panelMenu.Controls.Add(this.btnSetting);
            this.panelMenu.Controls.Add(this.btnExportITS);
            this.panelMenu.Controls.Add(this.btnMain);
            this.panelMenu.Controls.Add(this.btnShowTextBtn);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 75);
            this.panelMenu.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 751);
            this.panelMenu.TabIndex = 1;
            // 
            // btnSetting
            // 
            this.btnSetting.AutoIconColor = false;
            this.btnSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnSetting.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnSetting.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnSetting.BorderRadius = 0;
            this.btnSetting.BorderSize = 0;
            this.btnSetting.Checked = false;
            this.btnSetting.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSetting.FlatAppearance.BorderSize = 0;
            this.btnSetting.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnSetting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetting.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetting.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnSetting.HideText = false;
            this.btnSetting.IconChar = FontAwesome.Sharp.IconChar.Gear;
            this.btnSetting.IconColor = System.Drawing.Color.Gainsboro;
            this.btnSetting.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.btnSetting.IconSize = 30;
            this.btnSetting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSetting.IsUseThemeColor = false;
            this.btnSetting.Location = new System.Drawing.Point(0, 168);
            this.btnSetting.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Padding = new System.Windows.Forms.Padding(8, 0, 12, 0);
            this.btnSetting.Size = new System.Drawing.Size(200, 56);
            this.btnSetting.TabIndex = 3;
            this.btnSetting.Text = "Settings";
            this.btnSetting.TextColor = System.Drawing.Color.Gainsboro;
            this.btnSetting.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSetting.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnSetting.UseVisualStyleBackColor = false;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
            // 
            // btnExportITS
            // 
            this.btnExportITS.AutoIconColor = false;
            this.btnExportITS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnExportITS.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnExportITS.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnExportITS.BorderRadius = 0;
            this.btnExportITS.BorderSize = 0;
            this.btnExportITS.Checked = false;
            this.btnExportITS.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnExportITS.FlatAppearance.BorderSize = 0;
            this.btnExportITS.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnExportITS.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnExportITS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportITS.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportITS.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnExportITS.HideText = false;
            this.btnExportITS.IconChar = FontAwesome.Sharp.IconChar.FileExport;
            this.btnExportITS.IconColor = System.Drawing.Color.Gainsboro;
            this.btnExportITS.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.btnExportITS.IconSize = 30;
            this.btnExportITS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportITS.IsUseThemeColor = false;
            this.btnExportITS.Location = new System.Drawing.Point(0, 112);
            this.btnExportITS.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnExportITS.Name = "btnExportITS";
            this.btnExportITS.Padding = new System.Windows.Forms.Padding(10, 0, 12, 0);
            this.btnExportITS.Size = new System.Drawing.Size(200, 56);
            this.btnExportITS.TabIndex = 2;
            this.btnExportITS.Text = "Export";
            this.btnExportITS.TextColor = System.Drawing.Color.Gainsboro;
            this.btnExportITS.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExportITS.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnExportITS.UseVisualStyleBackColor = false;
            this.btnExportITS.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnMain
            // 
            this.btnMain.AutoIconColor = false;
            this.btnMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnMain.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnMain.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnMain.BorderRadius = 0;
            this.btnMain.BorderSize = 0;
            this.btnMain.Checked = false;
            this.btnMain.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMain.FlatAppearance.BorderSize = 0;
            this.btnMain.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnMain.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMain.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMain.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnMain.HideText = false;
            this.btnMain.IconChar = FontAwesome.Sharp.IconChar.HomeUser;
            this.btnMain.IconColor = System.Drawing.Color.Gainsboro;
            this.btnMain.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.btnMain.IconSize = 30;
            this.btnMain.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMain.IsUseThemeColor = false;
            this.btnMain.Location = new System.Drawing.Point(0, 56);
            this.btnMain.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnMain.Name = "btnMain";
            this.btnMain.Padding = new System.Windows.Forms.Padding(10, 0, 12, 0);
            this.btnMain.Size = new System.Drawing.Size(200, 56);
            this.btnMain.TabIndex = 1;
            this.btnMain.Tag = "";
            this.btnMain.Text = "Main";
            this.btnMain.TextColor = System.Drawing.Color.Gainsboro;
            this.btnMain.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMain.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnMain.UseVisualStyleBackColor = false;
            this.btnMain.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnShowTextBtn
            // 
            this.btnShowTextBtn.AutoIconColor = false;
            this.btnShowTextBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnShowTextBtn.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnShowTextBtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnShowTextBtn.BorderRadius = 0;
            this.btnShowTextBtn.BorderSize = 0;
            this.btnShowTextBtn.Checked = false;
            this.btnShowTextBtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnShowTextBtn.FlatAppearance.BorderSize = 0;
            this.btnShowTextBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnShowTextBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnShowTextBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowTextBtn.ForeColor = System.Drawing.Color.Silver;
            this.btnShowTextBtn.HideText = false;
            this.btnShowTextBtn.IconChar = FontAwesome.Sharp.IconChar.AnglesLeft;
            this.btnShowTextBtn.IconColor = System.Drawing.Color.LightSkyBlue;
            this.btnShowTextBtn.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnShowTextBtn.IconSize = 30;
            this.btnShowTextBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnShowTextBtn.IsUseThemeColor = false;
            this.btnShowTextBtn.Location = new System.Drawing.Point(0, 0);
            this.btnShowTextBtn.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnShowTextBtn.Name = "btnShowTextBtn";
            this.btnShowTextBtn.Padding = new System.Windows.Forms.Padding(10, 0, 6, 0);
            this.btnShowTextBtn.Size = new System.Drawing.Size(200, 56);
            this.btnShowTextBtn.TabIndex = 0;
            this.btnShowTextBtn.TextColor = System.Drawing.Color.Silver;
            this.btnShowTextBtn.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnShowTextBtn.UseVisualStyleBackColor = false;
            this.btnShowTextBtn.Click += new System.EventHandler(this.btnShowTextBtn_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.panelHeader.Controls.Add(this.btnLogOut);
            this.panelHeader.Controls.Add(this.tbPanelUserInfo);
            this.panelHeader.Controls.Add(this.lbTime);
            this.panelHeader.Controls.Add(this.btnMaximumSizeForm);
            this.panelHeader.Controls.Add(this.btnCloseForm);
            this.panelHeader.Controls.Add(this.btnMinimizeForm);
            this.panelHeader.Controls.Add(this.pbLogo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.ForeColor = System.Drawing.Color.White;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1355, 75);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseDoubleClick);
            // 
            // btnLogOut
            // 
            this.btnLogOut.AutoIconColor = false;
            this.btnLogOut.AutoSize = true;
            this.btnLogOut.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnLogOut.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnLogOut.BorderColor = System.Drawing.Color.MediumPurple;
            this.btnLogOut.BorderRadius = 0;
            this.btnLogOut.BorderSize = 0;
            this.btnLogOut.Checked = false;
            this.btnLogOut.FlatAppearance.BorderSize = 0;
            this.btnLogOut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogOut.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.btnLogOut.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.btnLogOut.HideText = false;
            this.btnLogOut.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            this.btnLogOut.IconColor = System.Drawing.Color.MediumVioletRed;
            this.btnLogOut.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnLogOut.IconSize = 20;
            this.btnLogOut.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.btnLogOut.IsUseThemeColor = false;
            this.btnLogOut.Location = new System.Drawing.Point(849, 15);
            this.btnLogOut.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(90, 31);
            this.btnLogOut.TabIndex = 5;
            this.btnLogOut.Text = "Logout";
            this.btnLogOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLogOut.TextColor = System.Drawing.Color.MediumVioletRed;
            this.btnLogOut.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnLogOut.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnLogOut.UseVisualStyleBackColor = true;
            this.btnLogOut.Visible = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // tbPanelUserInfo
            // 
            this.tbPanelUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tbPanelUserInfo.AutoSize = true;
            this.tbPanelUserInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tbPanelUserInfo.ColumnCount = 5;
            this.tbPanelUserInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tbPanelUserInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tbPanelUserInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tbPanelUserInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tbPanelUserInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tbPanelUserInfo.Controls.Add(this.lbRole, 3, 0);
            this.tbPanelUserInfo.Controls.Add(this.ROLE, 2, 0);
            this.tbPanelUserInfo.Controls.Add(this.USER_ID, 0, 0);
            this.tbPanelUserInfo.Controls.Add(this.lbUserID, 1, 0);
            this.tbPanelUserInfo.Controls.Add(this.btnUserSetting, 4, 0);
            this.tbPanelUserInfo.Location = new System.Drawing.Point(1020, 31);
            this.tbPanelUserInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbPanelUserInfo.Name = "tbPanelUserInfo";
            this.tbPanelUserInfo.RowCount = 1;
            this.tbPanelUserInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tbPanelUserInfo.Size = new System.Drawing.Size(332, 44);
            this.tbPanelUserInfo.TabIndex = 8;
            // 
            // lbRole
            // 
            this.lbRole.AutoSize = true;
            this.lbRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbRole.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbRole.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lbRole.Location = new System.Drawing.Point(210, 0);
            this.lbRole.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbRole.Name = "lbRole";
            this.lbRole.Size = new System.Drawing.Size(74, 44);
            this.lbRole.TabIndex = 10;
            this.lbRole.Text = "role text";
            this.lbRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ROLE
            // 
            this.ROLE.AutoSize = true;
            this.ROLE.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ROLE.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.ROLE.ForeColor = System.Drawing.Color.LightBlue;
            this.ROLE.Location = new System.Drawing.Point(160, 0);
            this.ROLE.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ROLE.Name = "ROLE";
            this.ROLE.Size = new System.Drawing.Size(42, 44);
            this.ROLE.TabIndex = 9;
            this.ROLE.Text = "Role:";
            this.ROLE.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // USER_ID
            // 
            this.USER_ID.AutoSize = true;
            this.USER_ID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.USER_ID.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.USER_ID.ForeColor = System.Drawing.Color.LightBlue;
            this.USER_ID.Location = new System.Drawing.Point(4, 0);
            this.USER_ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.USER_ID.Name = "USER_ID";
            this.USER_ID.Size = new System.Drawing.Size(63, 44);
            this.USER_ID.TabIndex = 8;
            this.USER_ID.Text = "User ID:";
            this.USER_ID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbUserID
            // 
            this.lbUserID.AutoSize = true;
            this.lbUserID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbUserID.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbUserID.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lbUserID.Location = new System.Drawing.Point(75, 0);
            this.lbUserID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbUserID.Name = "lbUserID";
            this.lbUserID.Size = new System.Drawing.Size(77, 44);
            this.lbUserID.TabIndex = 6;
            this.lbUserID.Text = "user text";
            this.lbUserID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnUserSetting
            // 
            this.btnUserSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnUserSetting.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnUserSetting.FlatAppearance.BorderSize = 0;
            this.btnUserSetting.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnUserSetting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnUserSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserSetting.Image = global::AKC.VMS.Properties.Resources.User_24;
            this.btnUserSetting.Location = new System.Drawing.Point(292, 4);
            this.btnUserSetting.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUserSetting.Name = "btnUserSetting";
            this.btnUserSetting.Size = new System.Drawing.Size(36, 36);
            this.btnUserSetting.TabIndex = 11;
            this.btnUserSetting.UseVisualStyleBackColor = false;
            this.btnUserSetting.Click += new System.EventHandler(this.btnUserSetting_Click);
            // 
            // lbTime
            // 
            this.lbTime.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTime.AutoSize = true;
            this.lbTime.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTime.ForeColor = System.Drawing.Color.Azure;
            this.lbTime.Location = new System.Drawing.Point(589, 6);
            this.lbTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTime.Name = "lbTime";
            this.lbTime.Size = new System.Drawing.Size(53, 23);
            this.lbTime.TabIndex = 4;
            this.lbTime.Text = "Time";
            this.lbTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnMaximumSizeForm
            // 
            this.btnMaximumSizeForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaximumSizeForm.AutoIconColor = false;
            this.btnMaximumSizeForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnMaximumSizeForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnMaximumSizeForm.BorderColor = System.Drawing.Color.Turquoise;
            this.btnMaximumSizeForm.BorderRadius = 0;
            this.btnMaximumSizeForm.BorderSize = 0;
            this.btnMaximumSizeForm.Checked = false;
            this.btnMaximumSizeForm.FlatAppearance.BorderSize = 0;
            this.btnMaximumSizeForm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnMaximumSizeForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnMaximumSizeForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximumSizeForm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnMaximumSizeForm.HideText = false;
            this.btnMaximumSizeForm.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize;
            this.btnMaximumSizeForm.IconColor = System.Drawing.Color.White;
            this.btnMaximumSizeForm.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnMaximumSizeForm.IconSize = 15;
            this.btnMaximumSizeForm.IsUseThemeColor = false;
            this.btnMaximumSizeForm.Location = new System.Drawing.Point(1274, 4);
            this.btnMaximumSizeForm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMaximumSizeForm.Name = "btnMaximumSizeForm";
            this.btnMaximumSizeForm.Size = new System.Drawing.Size(38, 30);
            this.btnMaximumSizeForm.TabIndex = 3;
            this.btnMaximumSizeForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnMaximumSizeForm.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnMaximumSizeForm.UseVisualStyleBackColor = true;
            this.btnMaximumSizeForm.Click += new System.EventHandler(this.btnMaximumSizeForm_Click);
            // 
            // btnCloseForm
            // 
            this.btnCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCloseForm.AutoIconColor = false;
            this.btnCloseForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnCloseForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnCloseForm.BorderColor = System.Drawing.Color.Turquoise;
            this.btnCloseForm.BorderRadius = 0;
            this.btnCloseForm.BorderSize = 0;
            this.btnCloseForm.Checked = false;
            this.btnCloseForm.FlatAppearance.BorderSize = 0;
            this.btnCloseForm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCloseForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseForm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.HideText = false;
            this.btnCloseForm.IconChar = FontAwesome.Sharp.IconChar.Close;
            this.btnCloseForm.IconColor = System.Drawing.Color.White;
            this.btnCloseForm.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnCloseForm.IconSize = 17;
            this.btnCloseForm.IsUseThemeColor = false;
            this.btnCloseForm.Location = new System.Drawing.Point(1314, 4);
            this.btnCloseForm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCloseForm.Name = "btnCloseForm";
            this.btnCloseForm.Size = new System.Drawing.Size(38, 30);
            this.btnCloseForm.TabIndex = 2;
            this.btnCloseForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnCloseForm.UseVisualStyleBackColor = true;
            this.btnCloseForm.Click += new System.EventHandler(this.btnCloseForm_Click);
            // 
            // btnMinimizeForm
            // 
            this.btnMinimizeForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimizeForm.AutoIconColor = false;
            this.btnMinimizeForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnMinimizeForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnMinimizeForm.BorderColor = System.Drawing.Color.Turquoise;
            this.btnMinimizeForm.BorderRadius = 0;
            this.btnMinimizeForm.BorderSize = 0;
            this.btnMinimizeForm.Checked = false;
            this.btnMinimizeForm.FlatAppearance.BorderSize = 0;
            this.btnMinimizeForm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnMinimizeForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnMinimizeForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimizeForm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnMinimizeForm.HideText = false;
            this.btnMinimizeForm.IconChar = FontAwesome.Sharp.IconChar.Subtract;
            this.btnMinimizeForm.IconColor = System.Drawing.Color.White;
            this.btnMinimizeForm.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnMinimizeForm.IconSize = 15;
            this.btnMinimizeForm.IsUseThemeColor = false;
            this.btnMinimizeForm.Location = new System.Drawing.Point(1234, 4);
            this.btnMinimizeForm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMinimizeForm.Name = "btnMinimizeForm";
            this.btnMinimizeForm.Size = new System.Drawing.Size(38, 30);
            this.btnMinimizeForm.TabIndex = 1;
            this.btnMinimizeForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnMinimizeForm.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnMinimizeForm.UseVisualStyleBackColor = true;
            this.btnMinimizeForm.Click += new System.EventHandler(this.btnMinimizeForm_Click);
            // 
            // pbLogo
            // 
            this.pbLogo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbLogo.Image = global::AKC.VMS.Properties.Resources.img_logo;
            this.pbLogo.Location = new System.Drawing.Point(0, 0);
            this.pbLogo.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(198, 75);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogo.TabIndex = 0;
            this.pbLogo.TabStop = false;
            // 
            // contextMenuUser
            // 
            this.contextMenuUser.AutoIconColor = true;
            this.contextMenuUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.contextMenuUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuUser.IconColor = System.Drawing.Color.Empty;
            this.contextMenuUser.IconSize = 30;
            this.contextMenuUser.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuUser.IsUseThemeColor = true;
            this.contextMenuUser.ItemHeight = 30;
            this.contextMenuUser.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiUserManager,
            this.tsmiLogout});
            this.contextMenuUser.Name = "contextMenuStripCustom1";
            this.contextMenuUser.Size = new System.Drawing.Size(192, 60);
            this.contextMenuUser.Theme = AKC.VMS.UICustom.Theme.Dark;
            // 
            // tsmiUserManager
            // 
            this.tsmiUserManager.AutoIconColor = false;
            this.tsmiUserManager.ForeColor = System.Drawing.Color.Gainsboro;
            this.tsmiUserManager.IconChar = FontAwesome.Sharp.IconChar.UserGear;
            this.tsmiUserManager.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(176)))), ((int)(((byte)(231)))));
            this.tsmiUserManager.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.tsmiUserManager.IconSize = 100;
            this.tsmiUserManager.Name = "tsmiUserManager";
            this.tsmiUserManager.Size = new System.Drawing.Size(191, 28);
            this.tsmiUserManager.Text = "User manager";
            this.tsmiUserManager.Click += new System.EventHandler(this.tsmiUserManager_Click);
            // 
            // tsmiLogout
            // 
            this.tsmiLogout.AutoIconColor = false;
            this.tsmiLogout.ForeColor = System.Drawing.Color.Gainsboro;
            this.tsmiLogout.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            this.tsmiLogout.IconColor = System.Drawing.Color.MediumVioletRed;
            this.tsmiLogout.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.tsmiLogout.IconSize = 100;
            this.tsmiLogout.Name = "tsmiLogout";
            this.tsmiLogout.Size = new System.Drawing.Size(191, 28);
            this.tsmiLogout.Text = "Logout";
            this.tsmiLogout.Click += new System.EventHandler(this.tsmiLogout_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1355, 826);
            this.Controls.Add(this.panelDesktop);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.MinimumSize = new System.Drawing.Size(1370, 863);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.SizeChanged += new System.EventHandler(this.FormMain_SizeChanged);
            this.panelMenu.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.tbPanelUserInfo.ResumeLayout(false);
            this.tbPanelUserInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.contextMenuUser.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.PictureBox pbLogo;
        private AKC.VMS.UICustom.ButtonCustom btnShowTextBtn;
        private AKC.VMS.UICustom.ButtonCustom btnSetting;
        private AKC.VMS.UICustom.ButtonCustom btnExportITS;
        private AKC.VMS.UICustom.ButtonCustom btnMain;
        private System.Windows.Forms.Panel panelDesktop;
        private AKC.VMS.UICustom.ButtonCustom btnMinimizeForm;
        private AKC.VMS.UICustom.ButtonCustom btnMaximumSizeForm;
        private AKC.VMS.UICustom.ButtonCustom btnCloseForm;
        private System.Windows.Forms.Label lbTime;
        private System.Windows.Forms.Timer timerDisplayMenu;
        private AKC.VMS.UICustom.ButtonCustom btnLogOut;
        private System.Windows.Forms.Label lbUserID;
        private System.Windows.Forms.TableLayoutPanel tbPanelUserInfo;
        private System.Windows.Forms.Label lbRole;
        private System.Windows.Forms.Label ROLE;
        private System.Windows.Forms.Label USER_ID;
        private System.Windows.Forms.Button btnUserSetting;
        private UICustom.ContextMenuStripCustom contextMenuUser;
        private UICustom.ToolStripMenuItemCustom tsmiUserManager;
        private UICustom.ToolStripMenuItemCustom tsmiLogout;
    }
}

