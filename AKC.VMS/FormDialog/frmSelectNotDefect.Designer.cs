namespace AKC.VMS.FormDialog
{
    partial class frmSelectNotDefect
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSelectNotDefect));
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvNotDefectList = new AKC.VMS.UICustom.DataGridViewCustom();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnNotDefectAndSave = new AKC.VMS.UICustom.ButtonCustom();
            this.btnCancel = new AKC.VMS.UICustom.ButtonCustom();
            this.btnSaveCurWork = new AKC.VMS.UICustom.ButtonCustom();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnCloseForm = new AKC.VMS.UICustom.ButtonCustom();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotDefectList)).BeginInit();
            this.panel2.SuspendLayout();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.panel1.Controls.Add(this.dgvNotDefectList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(505, 507);
            this.panel1.TabIndex = 5;
            // 
            // dgvNotDefectList
            // 
            this.dgvNotDefectList.AllowUserToAddRows = false;
            this.dgvNotDefectList.AllowUserToDeleteRows = false;
            this.dgvNotDefectList.AllowUserToResizeRows = false;
            this.dgvNotDefectList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvNotDefectList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNotDefectList.ColumnAutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.NotSet;
            this.dgvNotDefectList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNotDefectList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvNotDefectList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotDefectList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNotDefectList.EnableHeadersVisualStyles = false;
            this.dgvNotDefectList.Location = new System.Drawing.Point(0, 0);
            this.dgvNotDefectList.MultiSelect = false;
            this.dgvNotDefectList.Name = "dgvNotDefectList";
            this.dgvNotDefectList.ReadOnly = true;
            this.dgvNotDefectList.RowHeadersVisible = false;
            this.dgvNotDefectList.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvNotDefectList.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvNotDefectList.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Gainsboro;
            this.dgvNotDefectList.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgvNotDefectList.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Gainsboro;
            this.dgvNotDefectList.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNotDefectList.RowTemplate.Height = 30;
            this.dgvNotDefectList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotDefectList.Size = new System.Drawing.Size(505, 507);
            this.dgvNotDefectList.TabIndex = 0;
            this.dgvNotDefectList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotDefectList_CellDoubleClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.panel2.Controls.Add(this.btnNotDefectAndSave);
            this.panel2.Controls.Add(this.btnCancel);
            this.panel2.Controls.Add(this.btnSaveCurWork);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 547);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(505, 42);
            this.panel2.TabIndex = 4;
            // 
            // btnNotDefectAndSave
            // 
            this.btnNotDefectAndSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNotDefectAndSave.AutoIconColor = false;
            this.btnNotDefectAndSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnNotDefectAndSave.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnNotDefectAndSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnNotDefectAndSave.BorderRadius = 5;
            this.btnNotDefectAndSave.BorderSize = 1;
            this.btnNotDefectAndSave.Checked = false;
            this.btnNotDefectAndSave.FlatAppearance.BorderSize = 0;
            this.btnNotDefectAndSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnNotDefectAndSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnNotDefectAndSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotDefectAndSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNotDefectAndSave.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnNotDefectAndSave.HideText = false;
            this.btnNotDefectAndSave.IconChar = FontAwesome.Sharp.IconChar.FloppyDiskPen;
            this.btnNotDefectAndSave.IconColor = System.Drawing.Color.Turquoise;
            this.btnNotDefectAndSave.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnNotDefectAndSave.IconSize = 25;
            this.btnNotDefectAndSave.IsUseThemeColor = false;
            this.btnNotDefectAndSave.Location = new System.Drawing.Point(183, 2);
            this.btnNotDefectAndSave.Name = "btnNotDefectAndSave";
            this.btnNotDefectAndSave.Size = new System.Drawing.Size(189, 39);
            this.btnNotDefectAndSave.TabIndex = 6;
            this.btnNotDefectAndSave.Text = "Not Defect All And Save";
            this.btnNotDefectAndSave.TextColor = System.Drawing.Color.Gainsboro;
            this.btnNotDefectAndSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNotDefectAndSave.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnNotDefectAndSave.UseVisualStyleBackColor = false;
            this.btnNotDefectAndSave.Click += new System.EventHandler(this.btnNotDefectAndSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.AutoIconColor = false;
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnCancel.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnCancel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnCancel.BorderRadius = 5;
            this.btnCancel.BorderSize = 1;
            this.btnCancel.Checked = false;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnCancel.HideText = false;
            this.btnCancel.IconChar = FontAwesome.Sharp.IconChar.Close;
            this.btnCancel.IconColor = System.Drawing.Color.Red;
            this.btnCancel.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnCancel.IconSize = 25;
            this.btnCancel.IsUseThemeColor = false;
            this.btnCancel.Location = new System.Drawing.Point(392, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 39);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.TextColor = System.Drawing.Color.Gainsboro;
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSaveCurWork
            // 
            this.btnSaveCurWork.AutoIconColor = false;
            this.btnSaveCurWork.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnSaveCurWork.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnSaveCurWork.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnSaveCurWork.BorderRadius = 5;
            this.btnSaveCurWork.BorderSize = 1;
            this.btnSaveCurWork.Checked = false;
            this.btnSaveCurWork.FlatAppearance.BorderSize = 0;
            this.btnSaveCurWork.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnSaveCurWork.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnSaveCurWork.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveCurWork.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveCurWork.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnSaveCurWork.HideText = false;
            this.btnSaveCurWork.IconChar = FontAwesome.Sharp.IconChar.FloppyDisks;
            this.btnSaveCurWork.IconColor = System.Drawing.Color.Turquoise;
            this.btnSaveCurWork.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnSaveCurWork.IconSize = 25;
            this.btnSaveCurWork.IsUseThemeColor = false;
            this.btnSaveCurWork.Location = new System.Drawing.Point(1, 2);
            this.btnSaveCurWork.Name = "btnSaveCurWork";
            this.btnSaveCurWork.Size = new System.Drawing.Size(162, 39);
            this.btnSaveCurWork.TabIndex = 5;
            this.btnSaveCurWork.Text = "Current Work Save";
            this.btnSaveCurWork.TextColor = System.Drawing.Color.Gainsboro;
            this.btnSaveCurWork.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSaveCurWork.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnSaveCurWork.UseVisualStyleBackColor = false;
            this.btnSaveCurWork.Click += new System.EventHandler(this.btnSave_Click);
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
            this.panelHeader.Size = new System.Drawing.Size(505, 40);
            this.panelHeader.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.label1.Location = new System.Drawing.Point(38, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Select Not Defect Code";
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
            this.btnCloseForm.Location = new System.Drawing.Point(468, 0);
            this.btnCloseForm.Name = "btnCloseForm";
            this.btnCloseForm.Size = new System.Drawing.Size(37, 40);
            this.btnCloseForm.TabIndex = 2;
            this.btnCloseForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnCloseForm.UseVisualStyleBackColor = true;
            this.btnCloseForm.Click += new System.EventHandler(this.btnCloseForm_Click);
            // 
            // frmSelectNotDefect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(505, 589);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmSelectNotDefect";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmSelectNotDefect_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotDefectList)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private AKC.VMS.UICustom.ButtonCustom btnCloseForm;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private UICustom.DataGridViewCustom dgvNotDefectList;
        private UICustom.ButtonCustom btnSaveCurWork;
        private UICustom.ButtonCustom btnCancel;
        private UICustom.ButtonCustom btnNotDefectAndSave;
    }
}

