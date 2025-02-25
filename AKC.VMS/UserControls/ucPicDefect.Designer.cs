namespace AKC.VMS.UserControls
{
    partial class ucPicDefect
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lbDefectName = new System.Windows.Forms.Label();
            this.lbStateNG = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.iconAI = new FontAwesome.Sharp.IconPictureBox();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconAI)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 83F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tableLayoutPanel1.Controls.Add(this.lbDefectName, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbStateNG, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pictureBox1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.iconAI, 1, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 74F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(148, 200);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // lbDefectName
            // 
            this.lbDefectName.AutoSize = true;
            this.lbDefectName.BackColor = System.Drawing.Color.DarkCyan;
            this.lbDefectName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbDefectName.Location = new System.Drawing.Point(0, 174);
            this.lbDefectName.Margin = new System.Windows.Forms.Padding(0);
            this.lbDefectName.Name = "lbDefectName";
            this.lbDefectName.Size = new System.Drawing.Size(122, 26);
            this.lbDefectName.TabIndex = 1;
            this.lbDefectName.Text = "label2";
            this.lbDefectName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbStateNG
            // 
            this.lbStateNG.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.SetColumnSpan(this.lbStateNG, 2);
            this.lbStateNG.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbStateNG.Location = new System.Drawing.Point(0, 0);
            this.lbStateNG.Margin = new System.Windows.Forms.Padding(0);
            this.lbStateNG.Name = "lbStateNG";
            this.lbStateNG.Size = new System.Drawing.Size(148, 26);
            this.lbStateNG.TabIndex = 0;
            this.lbStateNG.Text = "label1";
            this.lbStateNG.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.pictureBox1, 2);
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(0, 26);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(148, 148);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            // 
            // iconAI
            // 
            this.iconAI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(38)))), ((int)(((byte)(52)))));
            this.iconAI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.iconAI.ForeColor = System.Drawing.Color.Gainsboro;
            this.iconAI.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconAI.IconColor = System.Drawing.Color.Gainsboro;
            this.iconAI.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconAI.IconSize = 26;
            this.iconAI.Location = new System.Drawing.Point(122, 174);
            this.iconAI.Margin = new System.Windows.Forms.Padding(0);
            this.iconAI.Name = "iconAI";
            this.iconAI.Size = new System.Drawing.Size(26, 26);
            this.iconAI.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.iconAI.TabIndex = 3;
            this.iconAI.TabStop = false;
            // 
            // ucPicDefect
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(38)))), ((int)(((byte)(52)))));
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Gainsboro;
            this.Name = "ucPicDefect";
            this.Size = new System.Drawing.Size(148, 200);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconAI)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lbStateNG;
        private System.Windows.Forms.PictureBox pictureBox1;
        private FontAwesome.Sharp.IconPictureBox iconAI;
        private System.Windows.Forms.Label lbDefectName;
    }
}
