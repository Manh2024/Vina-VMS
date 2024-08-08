namespace AKC.VMS.UserControls
{
    partial class ucSettingDefectCode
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDefectName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.chkUse = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.gbAddDefectCode = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDefectID = new System.Windows.Forms.TextBox();
            this.btnAddDefect = new AKC.VMS.UICustom.ButtonCustom();
            this.cbHotKey = new AKC.VMS.UICustom.ComboBoxCustom();
            this.cbDefectType = new AKC.VMS.UICustom.ComboBoxCustom();
            this.dgvDefectCodeList = new AKC.VMS.UICustom.DataGridViewCustom();
            this.ColCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDefectID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDefectName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDefectType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColHotKey = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColUse = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColSaveFlag = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.gbAddDefectCode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDefectCodeList)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(282, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 21);
            this.label1.TabIndex = 13;
            this.label1.Text = "Defect Type:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDefectName
            // 
            this.txtDefectName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtDefectName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDefectName.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtDefectName.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.txtDefectName.Location = new System.Drawing.Point(110, 60);
            this.txtDefectName.Margin = new System.Windows.Forms.Padding(4);
            this.txtDefectName.Name = "txtDefectName";
            this.txtDefectName.Size = new System.Drawing.Size(145, 25);
            this.txtDefectName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 21);
            this.label2.TabIndex = 11;
            this.label2.Text = "Defect Name:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkUse
            // 
            this.chkUse.AutoSize = true;
            this.chkUse.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkUse.Checked = true;
            this.chkUse.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUse.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkUse.Location = new System.Drawing.Point(616, 46);
            this.chkUse.Name = "chkUse";
            this.chkUse.Size = new System.Drawing.Size(49, 21);
            this.chkUse.TabIndex = 5;
            this.chkUse.Text = "Use";
            this.chkUse.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(282, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 21);
            this.label3.TabIndex = 16;
            this.label3.Text = "Hot Key:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // gbAddDefectCode
            // 
            this.gbAddDefectCode.Controls.Add(this.label4);
            this.gbAddDefectCode.Controls.Add(this.txtDefectID);
            this.gbAddDefectCode.Controls.Add(this.btnAddDefect);
            this.gbAddDefectCode.Controls.Add(this.chkUse);
            this.gbAddDefectCode.Controls.Add(this.cbHotKey);
            this.gbAddDefectCode.Controls.Add(this.label2);
            this.gbAddDefectCode.Controls.Add(this.label3);
            this.gbAddDefectCode.Controls.Add(this.txtDefectName);
            this.gbAddDefectCode.Controls.Add(this.cbDefectType);
            this.gbAddDefectCode.Controls.Add(this.label1);
            this.gbAddDefectCode.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbAddDefectCode.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAddDefectCode.ForeColor = System.Drawing.Color.Gainsboro;
            this.gbAddDefectCode.Location = new System.Drawing.Point(0, 0);
            this.gbAddDefectCode.Name = "gbAddDefectCode";
            this.gbAddDefectCode.Size = new System.Drawing.Size(953, 103);
            this.gbAddDefectCode.TabIndex = 2;
            this.gbAddDefectCode.TabStop = false;
            this.gbAddDefectCode.Text = "Add Defect Code";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 21);
            this.label4.TabIndex = 19;
            this.label4.Text = "Classification ID:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDefectID
            // 
            this.txtDefectID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtDefectID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDefectID.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtDefectID.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.txtDefectID.Location = new System.Drawing.Point(110, 24);
            this.txtDefectID.Margin = new System.Windows.Forms.Padding(4);
            this.txtDefectID.Name = "txtDefectID";
            this.txtDefectID.Size = new System.Drawing.Size(145, 25);
            this.txtDefectID.TabIndex = 1;
            // 
            // btnAddDefect
            // 
            this.btnAddDefect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddDefect.AutoIconColor = false;
            this.btnAddDefect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.btnAddDefect.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.btnAddDefect.BorderColor = System.Drawing.Color.DarkSlateBlue;
            this.btnAddDefect.BorderRadius = 0;
            this.btnAddDefect.BorderSize = 1;
            this.btnAddDefect.Checked = false;
            this.btnAddDefect.FlatAppearance.BorderSize = 0;
            this.btnAddDefect.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnAddDefect.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnAddDefect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDefect.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnAddDefect.HideText = false;
            this.btnAddDefect.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnAddDefect.IconColor = System.Drawing.Color.Black;
            this.btnAddDefect.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAddDefect.IconSize = 25;
            this.btnAddDefect.IsUseThemeColor = false;
            this.btnAddDefect.Location = new System.Drawing.Point(854, 13);
            this.btnAddDefect.Name = "btnAddDefect";
            this.btnAddDefect.Size = new System.Drawing.Size(93, 84);
            this.btnAddDefect.TabIndex = 18;
            this.btnAddDefect.Text = "Add";
            this.btnAddDefect.TextColor = System.Drawing.Color.Gainsboro;
            this.btnAddDefect.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnAddDefect.UseVisualStyleBackColor = false;
            this.btnAddDefect.Click += new System.EventHandler(this.btnAddDefect_Click);
            // 
            // cbHotKey
            // 
            this.cbHotKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.cbHotKey.BorderColor = System.Drawing.Color.DimGray;
            this.cbHotKey.BorderSize = 1;
            this.cbHotKey.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbHotKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHotKey.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cbHotKey.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.cbHotKey.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(176)))), ((int)(((byte)(231)))));
            this.cbHotKey.IsColorTextbox = false;
            this.cbHotKey.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.cbHotKey.ListTextColor = System.Drawing.Color.Gainsboro;
            this.cbHotKey.Location = new System.Drawing.Point(389, 60);
            this.cbHotKey.MinimumSize = new System.Drawing.Size(50, 27);
            this.cbHotKey.Name = "cbHotKey";
            this.cbHotKey.Padding = new System.Windows.Forms.Padding(1);
            this.cbHotKey.Size = new System.Drawing.Size(130, 27);
            this.cbHotKey.TabIndex = 4;
            // 
            // cbDefectType
            // 
            this.cbDefectType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.cbDefectType.BorderColor = System.Drawing.Color.DimGray;
            this.cbDefectType.BorderSize = 1;
            this.cbDefectType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbDefectType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDefectType.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cbDefectType.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.cbDefectType.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(176)))), ((int)(((byte)(231)))));
            this.cbDefectType.IsColorTextbox = false;
            this.cbDefectType.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.cbDefectType.ListTextColor = System.Drawing.Color.Gainsboro;
            this.cbDefectType.Location = new System.Drawing.Point(389, 24);
            this.cbDefectType.MinimumSize = new System.Drawing.Size(50, 27);
            this.cbDefectType.Name = "cbDefectType";
            this.cbDefectType.Padding = new System.Windows.Forms.Padding(1);
            this.cbDefectType.Size = new System.Drawing.Size(130, 27);
            this.cbDefectType.TabIndex = 3;
            // 
            // dgvDefectCodeList
            // 
            this.dgvDefectCodeList.AllowUserToAddRows = false;
            this.dgvDefectCodeList.AllowUserToDeleteRows = false;
            this.dgvDefectCodeList.AllowUserToResizeRows = false;
            this.dgvDefectCodeList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvDefectCodeList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDefectCodeList.ColumnAutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvDefectCodeList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDefectCodeList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDefectCodeList.ColumnHeadersHeight = 40;
            this.dgvDefectCodeList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDefectCodeList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColCode,
            this.ColDefectID,
            this.ColDefectName,
            this.ColDefectType,
            this.ColHotKey,
            this.ColUse,
            this.ColSaveFlag});
            this.dgvDefectCodeList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDefectCodeList.EnableHeadersVisualStyles = false;
            this.dgvDefectCodeList.Location = new System.Drawing.Point(0, 103);
            this.dgvDefectCodeList.MultiSelect = false;
            this.dgvDefectCodeList.Name = "dgvDefectCodeList";
            this.dgvDefectCodeList.RowHeadersVisible = false;
            this.dgvDefectCodeList.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvDefectCodeList.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDefectCodeList.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Gainsboro;
            this.dgvDefectCodeList.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgvDefectCodeList.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Gainsboro;
            this.dgvDefectCodeList.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDefectCodeList.RowTemplate.Height = 30;
            this.dgvDefectCodeList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDefectCodeList.Size = new System.Drawing.Size(953, 474);
            this.dgvDefectCodeList.TabIndex = 3;
            this.dgvDefectCodeList.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvDefectCodeList_CellMouseUp);
            // 
            // ColCode
            // 
            this.ColCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColCode.HeaderText = "Code";
            this.ColCode.MinimumWidth = 100;
            this.ColCode.Name = "ColCode";
            this.ColCode.ReadOnly = true;
            // 
            // ColDefectID
            // 
            this.ColDefectID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColDefectID.HeaderText = "Classfication ID";
            this.ColDefectID.MinimumWidth = 100;
            this.ColDefectID.Name = "ColDefectID";
            this.ColDefectID.ReadOnly = true;
            this.ColDefectID.Width = 200;
            // 
            // ColDefectName
            // 
            this.ColDefectName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColDefectName.HeaderText = "Defect Name";
            this.ColDefectName.MinimumWidth = 200;
            this.ColDefectName.Name = "ColDefectName";
            this.ColDefectName.ReadOnly = true;
            // 
            // ColDefectType
            // 
            this.ColDefectType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColDefectType.HeaderText = "Defect Type";
            this.ColDefectType.MinimumWidth = 150;
            this.ColDefectType.Name = "ColDefectType";
            this.ColDefectType.ReadOnly = true;
            this.ColDefectType.Width = 150;
            // 
            // ColHotKey
            // 
            this.ColHotKey.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ColHotKey.DefaultCellStyle = dataGridViewCellStyle2;
            this.ColHotKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ColHotKey.HeaderText = "Hot Key";
            this.ColHotKey.Items.AddRange(new object[] {
            "",
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "Q",
            "W",
            "E",
            "R",
            "A",
            "S",
            "D",
            "F",
            "Z",
            "X",
            "C",
            "V"});
            this.ColHotKey.MinimumWidth = 100;
            this.ColHotKey.Name = "ColHotKey";
            // 
            // ColUse
            // 
            this.ColUse.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColUse.HeaderText = "Use";
            this.ColUse.MinimumWidth = 100;
            this.ColUse.Name = "ColUse";
            // 
            // ColSaveFlag
            // 
            this.ColSaveFlag.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColSaveFlag.HeaderText = "SaveFlag";
            this.ColSaveFlag.Name = "ColSaveFlag";
            this.ColSaveFlag.Visible = false;
            // 
            // ucSettingDefectCode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.Controls.Add(this.dgvDefectCodeList);
            this.Controls.Add(this.gbAddDefectCode);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Gainsboro;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ucSettingDefectCode";
            this.Size = new System.Drawing.Size(953, 577);
            this.Load += new System.EventHandler(this.ucSettingDefectCode_Load);
            this.gbAddDefectCode.ResumeLayout(false);
            this.gbAddDefectCode.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDefectCodeList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox txtDefectName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private UICustom.ComboBoxCustom cbDefectType;
        private System.Windows.Forms.CheckBox chkUse;
        private UICustom.ComboBoxCustom cbHotKey;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbAddDefectCode;
        private UICustom.ButtonCustom btnAddDefect;
        private UICustom.DataGridViewCustom dgvDefectCodeList;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDefectID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDefectID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDefectName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDefectType;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColHotKey;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColUse;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColSaveFlag;
    }
}
