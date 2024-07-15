namespace AKC.VMS
{
    partial class FormClassificationTable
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TLP_TABLE_MAIN = new System.Windows.Forms.TableLayoutPanel();
            this.TLP_TABLE_HEAD = new System.Windows.Forms.TableLayoutPanel();
            this.lblClassificationCode = new System.Windows.Forms.Label();
            this.dgvClassView = new System.Windows.Forms.DataGridView();
            this.dgvClassNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvClassName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvClassKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvClassCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TLP_TABLE_MAIN.SuspendLayout();
            this.TLP_TABLE_HEAD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassView)).BeginInit();
            this.SuspendLayout();
            // 
            // TLP_TABLE_MAIN
            // 
            this.TLP_TABLE_MAIN.ColumnCount = 1;
            this.TLP_TABLE_MAIN.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLP_TABLE_MAIN.Controls.Add(this.TLP_TABLE_HEAD, 0, 0);
            this.TLP_TABLE_MAIN.Controls.Add(this.dgvClassView, 0, 1);
            this.TLP_TABLE_MAIN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLP_TABLE_MAIN.Location = new System.Drawing.Point(0, 0);
            this.TLP_TABLE_MAIN.Name = "TLP_TABLE_MAIN";
            this.TLP_TABLE_MAIN.RowCount = 2;
            this.TLP_TABLE_MAIN.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.TLP_TABLE_MAIN.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90F));
            this.TLP_TABLE_MAIN.Size = new System.Drawing.Size(350, 900);
            this.TLP_TABLE_MAIN.TabIndex = 0;
            // 
            // TLP_TABLE_HEAD
            // 
            this.TLP_TABLE_HEAD.ColumnCount = 3;
            this.TLP_TABLE_HEAD.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.TLP_TABLE_HEAD.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.TLP_TABLE_HEAD.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.TLP_TABLE_HEAD.Controls.Add(this.lblClassificationCode, 0, 0);
            this.TLP_TABLE_HEAD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TLP_TABLE_HEAD.Location = new System.Drawing.Point(0, 0);
            this.TLP_TABLE_HEAD.Margin = new System.Windows.Forms.Padding(0);
            this.TLP_TABLE_HEAD.Name = "TLP_TABLE_HEAD";
            this.TLP_TABLE_HEAD.RowCount = 1;
            this.TLP_TABLE_HEAD.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TLP_TABLE_HEAD.Size = new System.Drawing.Size(350, 90);
            this.TLP_TABLE_HEAD.TabIndex = 3;
            // 
            // lblClassificationCode
            // 
            this.lblClassificationCode.BackColor = System.Drawing.Color.Transparent;
            this.lblClassificationCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClassificationCode.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F);
            this.lblClassificationCode.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblClassificationCode.Location = new System.Drawing.Point(0, 0);
            this.lblClassificationCode.Margin = new System.Windows.Forms.Padding(0);
            this.lblClassificationCode.Name = "lblClassificationCode";
            this.lblClassificationCode.Size = new System.Drawing.Size(245, 90);
            this.lblClassificationCode.TabIndex = 1;
            this.lblClassificationCode.Text = "CLASSIFICATION TABLE";
            this.lblClassificationCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvClassView
            // 
            this.dgvClassView.AllowUserToAddRows = false;
            this.dgvClassView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(60)))), ((int)(((byte)(68)))));
            this.dgvClassView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.dgvClassView.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(57)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvClassView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvClassView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvClassView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvClassNo,
            this.dgvClassName,
            this.dgvClassKey,
            this.dgvClassCount});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(60)))), ((int)(((byte)(68)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvClassView.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvClassView.GridColor = System.Drawing.Color.WhiteSmoke;
            this.dgvClassView.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dgvClassView.Location = new System.Drawing.Point(0, 90);
            this.dgvClassView.Margin = new System.Windows.Forms.Padding(0);
            this.dgvClassView.Name = "dgvClassView";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(60)))), ((int)(((byte)(68)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvClassView.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvClassView.RowHeadersVisible = false;
            this.dgvClassView.RowTemplate.Height = 23;
            this.dgvClassView.Size = new System.Drawing.Size(350, 810);
            this.dgvClassView.TabIndex = 2;
            // 
            // dgvClassNo
            // 
            this.dgvClassNo.FillWeight = 35F;
            this.dgvClassNo.Frozen = true;
            this.dgvClassNo.HeaderText = "No";
            this.dgvClassNo.Name = "dgvClassNo";
            this.dgvClassNo.ReadOnly = true;
            this.dgvClassNo.Width = 35;
            // 
            // dgvClassName
            // 
            this.dgvClassName.FillWeight = 120F;
            this.dgvClassName.Frozen = true;
            this.dgvClassName.HeaderText = "Defect Name";
            this.dgvClassName.Name = "dgvClassName";
            this.dgvClassName.ReadOnly = true;
            this.dgvClassName.Width = 135;
            // 
            // dgvClassKey
            // 
            this.dgvClassKey.FillWeight = 40F;
            this.dgvClassKey.Frozen = true;
            this.dgvClassKey.HeaderText = "Key";
            this.dgvClassKey.Name = "dgvClassKey";
            this.dgvClassKey.ReadOnly = true;
            this.dgvClassKey.Width = 40;
            // 
            // dgvClassCount
            // 
            this.dgvClassCount.FillWeight = 53F;
            this.dgvClassCount.Frozen = true;
            this.dgvClassCount.HeaderText = "Count";
            this.dgvClassCount.Name = "dgvClassCount";
            this.dgvClassCount.ReadOnly = true;
            this.dgvClassCount.Width = 53;
            // 
            // FormClassificationTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(60)))), ((int)(((byte)(68)))));
            this.ClientSize = new System.Drawing.Size(350, 900);
            this.ControlBox = false;
            this.Controls.Add(this.TLP_TABLE_MAIN);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormClassificationTable";
            this.ShowIcon = false;
            this.Text = "FormClassificationTable";
            this.TLP_TABLE_MAIN.ResumeLayout(false);
            this.TLP_TABLE_HEAD.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel TLP_TABLE_MAIN;
        private System.Windows.Forms.Label lblClassificationCode;
        private System.Windows.Forms.DataGridView dgvClassView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassCount;
        private System.Windows.Forms.TableLayoutPanel TLP_TABLE_HEAD;
    }
}