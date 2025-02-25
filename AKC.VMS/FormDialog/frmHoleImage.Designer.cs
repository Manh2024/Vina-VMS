namespace AKC.VMS.FormDialog
{
    partial class frmHoleImage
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnDownloadImg = new AKC.VMS.UICustom.ButtonCustom();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnCloseForm = new AKC.VMS.UICustom.ButtonCustom();
            this.pbHoleImage = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHoleImage)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.panelHeader.Controls.Add(this.btnDownloadImg);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.pictureBox1);
            this.panelHeader.Controls.Add(this.btnCloseForm);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.ForeColor = System.Drawing.Color.White;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(495, 37);
            this.panelHeader.TabIndex = 0;
            // 
            // btnDownloadImg
            // 
            this.btnDownloadImg.AutoIconColor = false;
            this.btnDownloadImg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnDownloadImg.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnDownloadImg.BorderColor = System.Drawing.Color.Turquoise;
            this.btnDownloadImg.BorderRadius = 0;
            this.btnDownloadImg.BorderSize = 0;
            this.btnDownloadImg.Checked = false;
            this.btnDownloadImg.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnDownloadImg.FlatAppearance.BorderSize = 0;
            this.btnDownloadImg.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnDownloadImg.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnDownloadImg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownloadImg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDownloadImg.HideText = false;
            this.btnDownloadImg.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnDownloadImg.IconColor = System.Drawing.Color.White;
            this.btnDownloadImg.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnDownloadImg.IconSize = 25;
            this.btnDownloadImg.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnDownloadImg.IsUseThemeColor = false;
            this.btnDownloadImg.Location = new System.Drawing.Point(421, 0);
            this.btnDownloadImg.Name = "btnDownloadImg";
            this.btnDownloadImg.Size = new System.Drawing.Size(37, 37);
            this.btnDownloadImg.TabIndex = 5;
            this.btnDownloadImg.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnDownloadImg.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnDownloadImg.UseVisualStyleBackColor = true;
            this.btnDownloadImg.Click += new System.EventHandler(this.btnDownloadImg_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.label1.Location = new System.Drawing.Point(38, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 18);
            this.label1.TabIndex = 4;
            this.label1.Text = "Hole Image";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = global::AKC.VMS.Properties.Resources.AKC_VINA_LOGO_2;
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
            this.btnCloseForm.Location = new System.Drawing.Point(458, 0);
            this.btnCloseForm.Name = "btnCloseForm";
            this.btnCloseForm.Size = new System.Drawing.Size(37, 37);
            this.btnCloseForm.TabIndex = 2;
            this.btnCloseForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnCloseForm.UseVisualStyleBackColor = true;
            this.btnCloseForm.Click += new System.EventHandler(this.btnCloseForm_Click);
            // 
            // pbHoleImage
            // 
            this.pbHoleImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbHoleImage.Location = new System.Drawing.Point(0, 0);
            this.pbHoleImage.Name = "pbHoleImage";
            this.pbHoleImage.Size = new System.Drawing.Size(495, 495);
            this.pbHoleImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbHoleImage.TabIndex = 1;
            this.pbHoleImage.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pbHoleImage);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(495, 495);
            this.panel1.TabIndex = 2;
            // 
            // frmHoleImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.ClientSize = new System.Drawing.Size(495, 532);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmHoleImage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_HoleImage_Keydown);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbHoleImage)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private AKC.VMS.UICustom.ButtonCustom btnCloseForm;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pbHoleImage;
        private System.Windows.Forms.Panel panel1;
        private UICustom.ButtonCustom btnDownloadImg;
    }
}