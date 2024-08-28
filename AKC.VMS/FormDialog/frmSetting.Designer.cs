namespace AKC.VMS.FormDialog
{
    partial class frmSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSetting));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnSetting = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnCloseForm = new AKC.VMS.UICustom.ButtonCustom();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnAiModels = new AKC.VMS.UICustom.ButtonCustom();
            this.btnSave = new AKC.VMS.UICustom.ButtonCustom();
            this.btnCancel = new AKC.VMS.UICustom.ButtonCustom();
            this.btnProgSettings = new AKC.VMS.UICustom.ButtonCustom();
            this.btnPathSettings = new AKC.VMS.UICustom.ButtonCustom();
            this.btnDefectCodeSetting = new AKC.VMS.UICustom.ButtonCustom();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.panelHeader.Controls.Add(this.btnSetting);
            this.panelHeader.Controls.Add(this.pictureBox1);
            this.panelHeader.Controls.Add(this.btnCloseForm);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.ForeColor = System.Drawing.Color.White;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1184, 37);
            this.panelHeader.TabIndex = 0;
            // 
            // btnSetting
            // 
            this.btnSetting.AutoSize = true;
            this.btnSetting.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetting.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.btnSetting.Location = new System.Drawing.Point(38, 10);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Size = new System.Drawing.Size(63, 18);
            this.btnSetting.TabIndex = 4;
            this.btnSetting.Text = "Settings";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(35, 37);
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
            this.btnCloseForm.IconSize = 25;
            this.btnCloseForm.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnCloseForm.IsUseThemeColor = false;
            this.btnCloseForm.Location = new System.Drawing.Point(1147, 0);
            this.btnCloseForm.Name = "btnCloseForm";
            this.btnCloseForm.Size = new System.Drawing.Size(37, 37);
            this.btnCloseForm.TabIndex = 2;
            this.btnCloseForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnCloseForm.UseVisualStyleBackColor = true;
            this.btnCloseForm.Click += new System.EventHandler(this.btnCloseForm_Click);
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.panelMenu.Controls.Add(this.btnAiModels);
            this.panelMenu.Controls.Add(this.btnSave);
            this.panelMenu.Controls.Add(this.btnCancel);
            this.panelMenu.Controls.Add(this.btnProgSettings);
            this.panelMenu.Controls.Add(this.btnPathSettings);
            this.panelMenu.Controls.Add(this.btnDefectCodeSetting);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 37);
            this.panelMenu.Margin = new System.Windows.Forms.Padding(4);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(250, 724);
            this.panelMenu.TabIndex = 1;
            // 
            // btnAiModels
            // 
            this.btnAiModels.AutoIconColor = false;
            this.btnAiModels.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnAiModels.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnAiModels.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnAiModels.BorderRadius = 0;
            this.btnAiModels.BorderSize = 0;
            this.btnAiModels.Checked = false;
            this.btnAiModels.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAiModels.FlatAppearance.BorderSize = 0;
            this.btnAiModels.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnAiModels.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAiModels.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAiModels.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnAiModels.HideText = false;
            this.btnAiModels.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnAiModels.IconColor = System.Drawing.Color.Gainsboro;
            this.btnAiModels.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.btnAiModels.IconSize = 30;
            this.btnAiModels.IsUseThemeColor = false;
            this.btnAiModels.Location = new System.Drawing.Point(0, 120);
            this.btnAiModels.Margin = new System.Windows.Forms.Padding(4);
            this.btnAiModels.Name = "btnAiModels";
            this.btnAiModels.Padding = new System.Windows.Forms.Padding(8, 0, 10, 0);
            this.btnAiModels.Size = new System.Drawing.Size(250, 40);
            this.btnAiModels.TabIndex = 5;
            this.btnAiModels.Tag = "";
            this.btnAiModels.Text = "AI Models";
            this.btnAiModels.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAiModels.TextColor = System.Drawing.Color.Gainsboro;
            this.btnAiModels.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnAiModels.UseVisualStyleBackColor = false;
            this.btnAiModels.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.AutoIconColor = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnSave.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnSave.BorderRadius = 0;
            this.btnSave.BorderSize = 1;
            this.btnSave.Checked = false;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnSave.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnSave.HideText = false;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.FloppyDiskPen;
            this.btnSave.IconColor = System.Drawing.Color.Turquoise;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnSave.IconSize = 25;
            this.btnSave.IsUseThemeColor = false;
            this.btnSave.Location = new System.Drawing.Point(3, 685);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 35);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.TextColor = System.Drawing.Color.Gainsboro;
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.AutoIconColor = false;
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnCancel.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnCancel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnCancel.BorderRadius = 0;
            this.btnCancel.BorderSize = 1;
            this.btnCancel.Checked = false;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnCancel.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnCancel.HideText = false;
            this.btnCancel.IconChar = FontAwesome.Sharp.IconChar.Close;
            this.btnCancel.IconColor = System.Drawing.Color.Red;
            this.btnCancel.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnCancel.IconSize = 25;
            this.btnCancel.IsUseThemeColor = false;
            this.btnCancel.Location = new System.Drawing.Point(134, 685);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 35);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.TextColor = System.Drawing.Color.Gainsboro;
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCloseForm_Click);
            // 
            // btnProgSettings
            // 
            this.btnProgSettings.AutoIconColor = false;
            this.btnProgSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnProgSettings.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnProgSettings.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnProgSettings.BorderRadius = 0;
            this.btnProgSettings.BorderSize = 0;
            this.btnProgSettings.Checked = false;
            this.btnProgSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProgSettings.FlatAppearance.BorderSize = 0;
            this.btnProgSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnProgSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProgSettings.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProgSettings.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnProgSettings.HideText = false;
            this.btnProgSettings.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnProgSettings.IconColor = System.Drawing.Color.Gainsboro;
            this.btnProgSettings.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.btnProgSettings.IconSize = 30;
            this.btnProgSettings.IsUseThemeColor = false;
            this.btnProgSettings.Location = new System.Drawing.Point(0, 80);
            this.btnProgSettings.Margin = new System.Windows.Forms.Padding(4);
            this.btnProgSettings.Name = "btnProgSettings";
            this.btnProgSettings.Padding = new System.Windows.Forms.Padding(8, 0, 10, 0);
            this.btnProgSettings.Size = new System.Drawing.Size(250, 40);
            this.btnProgSettings.TabIndex = 4;
            this.btnProgSettings.Tag = "";
            this.btnProgSettings.Text = "Program Settings";
            this.btnProgSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProgSettings.TextColor = System.Drawing.Color.Gainsboro;
            this.btnProgSettings.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnProgSettings.UseVisualStyleBackColor = false;
            this.btnProgSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnPathSettings
            // 
            this.btnPathSettings.AutoIconColor = false;
            this.btnPathSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnPathSettings.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnPathSettings.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnPathSettings.BorderRadius = 0;
            this.btnPathSettings.BorderSize = 0;
            this.btnPathSettings.Checked = false;
            this.btnPathSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPathSettings.FlatAppearance.BorderSize = 0;
            this.btnPathSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnPathSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPathSettings.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPathSettings.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnPathSettings.HideText = false;
            this.btnPathSettings.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnPathSettings.IconColor = System.Drawing.Color.Gainsboro;
            this.btnPathSettings.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.btnPathSettings.IconSize = 30;
            this.btnPathSettings.IsUseThemeColor = false;
            this.btnPathSettings.Location = new System.Drawing.Point(0, 40);
            this.btnPathSettings.Margin = new System.Windows.Forms.Padding(4);
            this.btnPathSettings.Name = "btnPathSettings";
            this.btnPathSettings.Padding = new System.Windows.Forms.Padding(8, 0, 10, 0);
            this.btnPathSettings.Size = new System.Drawing.Size(250, 40);
            this.btnPathSettings.TabIndex = 3;
            this.btnPathSettings.Tag = "";
            this.btnPathSettings.Text = "Path Settings";
            this.btnPathSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPathSettings.TextColor = System.Drawing.Color.Gainsboro;
            this.btnPathSettings.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnPathSettings.UseVisualStyleBackColor = false;
            this.btnPathSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnDefectCodeSetting
            // 
            this.btnDefectCodeSetting.AutoIconColor = false;
            this.btnDefectCodeSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnDefectCodeSetting.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btnDefectCodeSetting.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnDefectCodeSetting.BorderRadius = 0;
            this.btnDefectCodeSetting.BorderSize = 0;
            this.btnDefectCodeSetting.Checked = false;
            this.btnDefectCodeSetting.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDefectCodeSetting.FlatAppearance.BorderSize = 0;
            this.btnDefectCodeSetting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnDefectCodeSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDefectCodeSetting.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDefectCodeSetting.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnDefectCodeSetting.HideText = false;
            this.btnDefectCodeSetting.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnDefectCodeSetting.IconColor = System.Drawing.Color.Gainsboro;
            this.btnDefectCodeSetting.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.btnDefectCodeSetting.IconSize = 30;
            this.btnDefectCodeSetting.IsUseThemeColor = false;
            this.btnDefectCodeSetting.Location = new System.Drawing.Point(0, 0);
            this.btnDefectCodeSetting.Margin = new System.Windows.Forms.Padding(4);
            this.btnDefectCodeSetting.Name = "btnDefectCodeSetting";
            this.btnDefectCodeSetting.Padding = new System.Windows.Forms.Padding(8, 0, 10, 0);
            this.btnDefectCodeSetting.Size = new System.Drawing.Size(250, 40);
            this.btnDefectCodeSetting.TabIndex = 2;
            this.btnDefectCodeSetting.Tag = "";
            this.btnDefectCodeSetting.Text = "Defect Code Manager";
            this.btnDefectCodeSetting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDefectCodeSetting.TextColor = System.Drawing.Color.Gainsboro;
            this.btnDefectCodeSetting.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnDefectCodeSetting.UseVisualStyleBackColor = false;
            this.btnDefectCodeSetting.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(250, 37);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(934, 724);
            this.panelContent.TabIndex = 4;
            // 
            // frmSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelMenu;
        private AKC.VMS.UICustom.ButtonCustom btnCloseForm;
        private UICustom.ButtonCustom btnProgSettings;
        private UICustom.ButtonCustom btnPathSettings;
        private UICustom.ButtonCustom btnDefectCodeSetting;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label btnSetting;
        private System.Windows.Forms.Panel panelContent;
        private UICustom.ButtonCustom btnCancel;
        private UICustom.ButtonCustom btnSave;
        private UICustom.ButtonCustom btnAiModels;
    }
}

