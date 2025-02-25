namespace AKC.VMS.FormDialog
{
    partial class frmStripView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStripView));
            this.pbView = new System.Windows.Forms.PictureBox();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnMinimizeForm = new AKC.VMS.UICustom.ButtonCustom();
            this.btnMaximumSizeForm = new AKC.VMS.UICustom.ButtonCustom();
            this.btnCloseForm = new AKC.VMS.UICustom.ButtonCustom();
            this.lbStripNo = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbView)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pbView
            // 
            this.pbView.BackColor = System.Drawing.Color.Black;
            this.pbView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbView.Location = new System.Drawing.Point(0, 40);
            this.pbView.Name = "pbView";
            this.pbView.Size = new System.Drawing.Size(1184, 771);
            this.pbView.TabIndex = 0;
            this.pbView.TabStop = false;
            this.pbView.Paint += new System.Windows.Forms.PaintEventHandler(this.pbView_Paint);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.panelHeader.Controls.Add(this.btnMinimizeForm);
            this.panelHeader.Controls.Add(this.btnMaximumSizeForm);
            this.panelHeader.Controls.Add(this.btnCloseForm);
            this.panelHeader.Controls.Add(this.lbStripNo);
            this.panelHeader.Controls.Add(this.pictureBox1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.ForeColor = System.Drawing.Color.White;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1184, 40);
            this.panelHeader.TabIndex = 0;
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
            this.btnMinimizeForm.Location = new System.Drawing.Point(1088, 7);
            this.btnMinimizeForm.Name = "btnMinimizeForm";
            this.btnMinimizeForm.Size = new System.Drawing.Size(30, 26);
            this.btnMinimizeForm.TabIndex = 8;
            this.btnMinimizeForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnMinimizeForm.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnMinimizeForm.UseVisualStyleBackColor = true;
            this.btnMinimizeForm.Visible = false;
            this.btnMinimizeForm.Click += new System.EventHandler(this.btnMinimizeForm_Click);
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
            this.btnMaximumSizeForm.Location = new System.Drawing.Point(1120, 7);
            this.btnMaximumSizeForm.Name = "btnMaximumSizeForm";
            this.btnMaximumSizeForm.Size = new System.Drawing.Size(30, 26);
            this.btnMaximumSizeForm.TabIndex = 7;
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
            this.btnCloseForm.Location = new System.Drawing.Point(1152, 7);
            this.btnCloseForm.Name = "btnCloseForm";
            this.btnCloseForm.Size = new System.Drawing.Size(30, 26);
            this.btnCloseForm.TabIndex = 6;
            this.btnCloseForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnCloseForm.UseVisualStyleBackColor = true;
            this.btnCloseForm.Click += new System.EventHandler(this.btnCloseForm_Click_1);
            // 
            // lbStripNo
            // 
            this.lbStripNo.AutoSize = true;
            this.lbStripNo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lbStripNo.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lbStripNo.Location = new System.Drawing.Point(38, 13);
            this.lbStripNo.Name = "lbStripNo";
            this.lbStripNo.Size = new System.Drawing.Size(84, 21);
            this.lbStripNo.TabIndex = 4;
            this.lbStripNo.Text = "Strip View";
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
            // frmStripView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1184, 811);
            this.Controls.Add(this.pbView);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmStripView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pbView)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbStripNo;
        private System.Windows.Forms.PictureBox pbView;
        private UICustom.ButtonCustom btnMaximumSizeForm;
        private UICustom.ButtonCustom btnCloseForm;
        private UICustom.ButtonCustom btnMinimizeForm;
    }
}

