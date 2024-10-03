namespace AKC.VMS.UserControls
{
    partial class ucAiModels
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.chkbUseAiSR = new System.Windows.Forms.CheckBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.chkbUseAiClassif = new System.Windows.Forms.CheckBox();
            this.panel11 = new AKC.VMS.UICustom.PanelDoubleBuffered();
            this.dgvMapDefectCodeList = new AKC.VMS.UICustom.DataGridViewCustom();
            this.ColDefectClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDefectCode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColDefectName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDefectType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMapDefectCodeList)).BeginInit();
            this.SuspendLayout();
            // 
            // chkbUseAiSR
            // 
            this.chkbUseAiSR.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.chkbUseAiSR.AutoSize = true;
            this.chkbUseAiSR.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkbUseAiSR.Location = new System.Drawing.Point(252, 87);
            this.chkbUseAiSR.Name = "chkbUseAiSR";
            this.chkbUseAiSR.Size = new System.Drawing.Size(64, 21);
            this.chkbUseAiSR.TabIndex = 0;
            this.chkbUseAiSR.Text = "Active:";
            this.chkbUseAiSR.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(247, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 30);
            this.label1.TabIndex = 14;
            this.label1.Text = "Super Resolution Model:";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label3.Location = new System.Drawing.Point(247, 158);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(208, 30);
            this.label3.TabIndex = 16;
            this.label3.Text = "Classification Model:";
            // 
            // chkbUseAiClassif
            // 
            this.chkbUseAiClassif.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.chkbUseAiClassif.AutoSize = true;
            this.chkbUseAiClassif.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkbUseAiClassif.Location = new System.Drawing.Point(254, 204);
            this.chkbUseAiClassif.Name = "chkbUseAiClassif";
            this.chkbUseAiClassif.Size = new System.Drawing.Size(64, 21);
            this.chkbUseAiClassif.TabIndex = 31;
            this.chkbUseAiClassif.Text = "Active:";
            this.chkbUseAiClassif.UseVisualStyleBackColor = true;
            this.chkbUseAiClassif.CheckedChanged += new System.EventHandler(this.chkbUseAiClassif_CheckedChanged);
            // 
            // panel11
            // 
            this.panel11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel11.Controls.Add(this.dgvMapDefectCodeList);
            this.panel11.Location = new System.Drawing.Point(252, 245);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(533, 329);
            this.panel11.TabIndex = 33;
            // 
            // dgvMapDefectCodeList
            // 
            this.dgvMapDefectCodeList.AllowUserToAddRows = false;
            this.dgvMapDefectCodeList.AllowUserToDeleteRows = false;
            this.dgvMapDefectCodeList.AllowUserToResizeRows = false;
            this.dgvMapDefectCodeList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvMapDefectCodeList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMapDefectCodeList.ColumnAutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvMapDefectCodeList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMapDefectCodeList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMapDefectCodeList.ColumnHeadersHeight = 40;
            this.dgvMapDefectCodeList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMapDefectCodeList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColDefectClass,
            this.ColDefectCode,
            this.ColDefectName,
            this.ColDefectType});
            this.dgvMapDefectCodeList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMapDefectCodeList.EnableHeadersVisualStyles = false;
            this.dgvMapDefectCodeList.Location = new System.Drawing.Point(0, 0);
            this.dgvMapDefectCodeList.MultiSelect = false;
            this.dgvMapDefectCodeList.Name = "dgvMapDefectCodeList";
            this.dgvMapDefectCodeList.RowHeadersVisible = false;
            this.dgvMapDefectCodeList.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvMapDefectCodeList.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMapDefectCodeList.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Gainsboro;
            this.dgvMapDefectCodeList.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgvMapDefectCodeList.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Gainsboro;
            this.dgvMapDefectCodeList.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMapDefectCodeList.RowTemplate.Height = 30;
            this.dgvMapDefectCodeList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMapDefectCodeList.Size = new System.Drawing.Size(533, 329);
            this.dgvMapDefectCodeList.TabIndex = 32;
            this.dgvMapDefectCodeList.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvMapDefectCodeList_CurrentCellDirtyStateChanged);
            this.dgvMapDefectCodeList.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvMapDefectCodeList_EditingControlShowing);
            this.dgvMapDefectCodeList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvMapDefectCodeList_KeyDown);
            // 
            // ColDefectClass
            // 
            this.ColDefectClass.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColDefectClass.HeaderText = "Defect Class";
            this.ColDefectClass.MinimumWidth = 150;
            this.ColDefectClass.Name = "ColDefectClass";
            this.ColDefectClass.ReadOnly = true;
            this.ColDefectClass.Width = 173;
            // 
            // ColDefectCode
            // 
            this.ColDefectCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ColDefectCode.DefaultCellStyle = dataGridViewCellStyle2;
            this.ColDefectCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ColDefectCode.HeaderText = "Defect Code";
            this.ColDefectCode.MinimumWidth = 100;
            this.ColDefectCode.Name = "ColDefectCode";
            // 
            // ColDefectName
            // 
            this.ColDefectName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColDefectName.HeaderText = "Defect Name";
            this.ColDefectName.MinimumWidth = 120;
            this.ColDefectName.Name = "ColDefectName";
            this.ColDefectName.ReadOnly = true;
            // 
            // ColDefectType
            // 
            this.ColDefectType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColDefectType.HeaderText = "Defect Type";
            this.ColDefectType.MinimumWidth = 100;
            this.ColDefectType.Name = "ColDefectType";
            this.ColDefectType.ReadOnly = true;
            // 
            // ucAiModels
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.Controls.Add(this.panel11);
            this.Controls.Add(this.chkbUseAiClassif);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkbUseAiSR);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.Gainsboro;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ucAiModels";
            this.Size = new System.Drawing.Size(953, 577);
            this.Load += new System.EventHandler(this.uc_AiModels_Load);
            this.panel11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMapDefectCodeList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkbUseAiSR;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkbUseAiClassif;
        private UICustom.DataGridViewCustom dgvMapDefectCodeList;
        private UICustom.PanelDoubleBuffered panel11;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDefectClass;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColDefectCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDefectName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDefectType;
    }
}
