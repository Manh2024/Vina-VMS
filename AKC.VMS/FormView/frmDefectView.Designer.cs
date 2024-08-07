using AKC.VMS.UICustom;

namespace AKC.VMS.FormView
{
    partial class frmDefectView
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panelCenterView = new System.Windows.Forms.Panel();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.dgvWorkSearchList = new AKC.VMS.UICustom.DataGridViewCustom();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtBottomLayer = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTopLayer = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtRecipeID = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtJobID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTool = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.txtLotID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSearch = new AKC.VMS.UICustom.ButtonCustom();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.panelDefectView = new AKC.VMS.UICustom.Panel1();
            this.flPanelDefectView = new AKC.VMS.UICustom.FlowLayoutPanelCustom();
            this.pagingLayout1 = new AKC.VMS.UICustom.PagingLayout();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnPassDefectCancel = new AKC.VMS.UICustom.ButtonCustom();
            this.btnImgDownload = new AKC.VMS.UICustom.ButtonCustom();
            this.btnSave = new AKC.VMS.UICustom.ButtonCustom();
            this.btnClearAll = new AKC.VMS.UICustom.ButtonCustom();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnShowSearchWork = new AKC.VMS.UICustom.ButtonCustom();
            this.btnShowDefectView = new AKC.VMS.UICustom.ButtonCustom();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.dgvWorkInfoListPanel = new AKC.VMS.UICustom.DataGridViewCustom();
            this.panel7 = new System.Windows.Forms.Panel();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.chkbDistinct = new System.Windows.Forms.CheckBox();
            this.chkbOkOnly = new System.Windows.Forms.CheckBox();
            this.panel6 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnShowWorkInfoBottom = new AKC.VMS.UICustom.ButtonCustom();
            this.btnShowWorkInfoTop = new AKC.VMS.UICustom.ButtonCustom();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtInfoBottomLayer = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtInfoTopLayer = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtInfoLotID = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtInfoRecipeID = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtInfoJobID = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtInfoTool = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.pbUnit = new System.Windows.Forms.PictureBox();
            this.pbPanel = new System.Windows.Forms.PictureBox();
            this.pbStrip = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panelCenterView.SuspendLayout();
            this.panelSearch.SuspendLayout();
            this.panel4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkSearchList)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panelDefectView.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkInfoListPanel)).BeginInit();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPanel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStrip)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.13353F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.18578F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.60813F));
            this.tableLayoutPanel1.Controls.Add(this.panelCenterView, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panelLeft, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 587F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1721, 588);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panelCenterView
            // 
            this.panelCenterView.Controls.Add(this.panelSearch);
            this.panelCenterView.Controls.Add(this.panelDefectView);
            this.panelCenterView.Controls.Add(this.panel1);
            this.panelCenterView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCenterView.Location = new System.Drawing.Point(385, 4);
            this.panelCenterView.Name = "panelCenterView";
            this.panelCenterView.Size = new System.Drawing.Size(821, 580);
            this.panelCenterView.TabIndex = 3;
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.panel4);
            this.panelSearch.Controls.Add(this.panel3);
            this.panelSearch.Controls.Add(this.groupBox1);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(0, 35);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(821, 318);
            this.panelSearch.TabIndex = 3;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.groupBox2);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 218);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(821, 100);
            this.panel4.TabIndex = 3;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel5);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Gainsboro;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(821, 100);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "List Work Infomation";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.dgvWorkSearchList);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel5.Location = new System.Drawing.Point(3, 31);
            this.panel5.Name = "panel5";
            this.panel5.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.panel5.Size = new System.Drawing.Size(815, 66);
            this.panel5.TabIndex = 0;
            // 
            // dgvWorkSearchList
            // 
            this.dgvWorkSearchList.AllowUserToAddRows = false;
            this.dgvWorkSearchList.AllowUserToDeleteRows = false;
            this.dgvWorkSearchList.AllowUserToResizeRows = false;
            this.dgvWorkSearchList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvWorkSearchList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvWorkSearchList.ColumnAutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.NotSet;
            this.dgvWorkSearchList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvWorkSearchList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvWorkSearchList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWorkSearchList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWorkSearchList.EnableHeadersVisualStyles = false;
            this.dgvWorkSearchList.Location = new System.Drawing.Point(0, 15);
            this.dgvWorkSearchList.MultiSelect = false;
            this.dgvWorkSearchList.Name = "dgvWorkSearchList";
            this.dgvWorkSearchList.ReadOnly = true;
            this.dgvWorkSearchList.RowHeadersVisible = false;
            this.dgvWorkSearchList.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvWorkSearchList.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvWorkSearchList.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvWorkSearchList.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Gainsboro;
            this.dgvWorkSearchList.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgvWorkSearchList.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Gainsboro;
            this.dgvWorkSearchList.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvWorkSearchList.RowTemplate.Height = 30;
            this.dgvWorkSearchList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWorkSearchList.Size = new System.Drawing.Size(815, 51);
            this.dgvWorkSearchList.TabIndex = 0;
            this.dgvWorkSearchList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvWorkSearchList_CellDoubleClick);
            // 
            // panel3
            // 
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 203);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(821, 15);
            this.panel3.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtBottomLayer);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtTopLayer);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtRecipeID);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtJobID);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtTool);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.dtpEnd);
            this.groupBox1.Controls.Add(this.txtLotID);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dtpStart);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Gainsboro;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(821, 203);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search parameter";
            // 
            // txtBottomLayer
            // 
            this.txtBottomLayer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBottomLayer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtBottomLayer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBottomLayer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBottomLayer.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtBottomLayer.Location = new System.Drawing.Point(696, 161);
            this.txtBottomLayer.Margin = new System.Windows.Forms.Padding(4);
            this.txtBottomLayer.Name = "txtBottomLayer";
            this.txtBottomLayer.Size = new System.Drawing.Size(118, 25);
            this.txtBottomLayer.TabIndex = 21;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(589, 163);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 21);
            this.label7.TabIndex = 20;
            this.label7.Text = "Bottom Layer:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTopLayer
            // 
            this.txtTopLayer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTopLayer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtTopLayer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTopLayer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTopLayer.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtTopLayer.Location = new System.Drawing.Point(696, 121);
            this.txtTopLayer.Margin = new System.Windows.Forms.Padding(4);
            this.txtTopLayer.Name = "txtTopLayer";
            this.txtTopLayer.Size = new System.Drawing.Size(118, 25);
            this.txtTopLayer.TabIndex = 19;
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(589, 123);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 21);
            this.label8.TabIndex = 18;
            this.label8.Text = "Top Layer:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRecipeID
            // 
            this.txtRecipeID.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txtRecipeID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtRecipeID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRecipeID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRecipeID.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtRecipeID.Location = new System.Drawing.Point(400, 161);
            this.txtRecipeID.Margin = new System.Windows.Forms.Padding(4);
            this.txtRecipeID.Name = "txtRecipeID";
            this.txtRecipeID.Size = new System.Drawing.Size(118, 25);
            this.txtRecipeID.TabIndex = 17;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(293, 163);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 21);
            this.label6.TabIndex = 16;
            this.label6.Text = "Recipe ID:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtJobID
            // 
            this.txtJobID.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txtJobID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtJobID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJobID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtJobID.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtJobID.Location = new System.Drawing.Point(400, 121);
            this.txtJobID.Margin = new System.Windows.Forms.Padding(4);
            this.txtJobID.Name = "txtJobID";
            this.txtJobID.Size = new System.Drawing.Size(118, 25);
            this.txtJobID.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(293, 123);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(106, 21);
            this.label5.TabIndex = 14;
            this.label5.Text = "Job ID:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTool
            // 
            this.txtTool.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTool.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtTool.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTool.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTool.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtTool.Location = new System.Drawing.Point(110, 161);
            this.txtTool.Margin = new System.Windows.Forms.Padding(4);
            this.txtTool.Name = "txtTool";
            this.txtTool.Size = new System.Drawing.Size(118, 25);
            this.txtTool.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 163);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 21);
            this.label4.TabIndex = 12;
            this.label4.Text = "Tool (Model):";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpEnd
            // 
            this.dtpEnd.CalendarForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(110, 83);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(118, 25);
            this.dtpEnd.TabIndex = 11;
            // 
            // txtLotID
            // 
            this.txtLotID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLotID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(45)))), ((int)(((byte)(70)))));
            this.txtLotID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLotID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLotID.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtLotID.Location = new System.Drawing.Point(110, 121);
            this.txtLotID.Margin = new System.Windows.Forms.Padding(4);
            this.txtLotID.Name = "txtLotID";
            this.txtLotID.Size = new System.Drawing.Size(118, 25);
            this.txtLotID.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 21);
            this.label2.TabIndex = 8;
            this.label2.Text = "Lot ID:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSearch
            // 
            this.btnSearch.AutoIconColor = false;
            this.btnSearch.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnSearch.BackgroundColor = System.Drawing.Color.DarkSlateBlue;
            this.btnSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnSearch.BorderRadius = 10;
            this.btnSearch.BorderSize = 1;
            this.btnSearch.Checked = false;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnSearch.HideText = false;
            this.btnSearch.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnSearch.IconColor = System.Drawing.Color.Turquoise;
            this.btnSearch.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnSearch.IconSize = 30;
            this.btnSearch.IsUseThemeColor = false;
            this.btnSearch.Location = new System.Drawing.Point(266, 43);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(109, 64);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Search";
            this.btnSearch.TextColor = System.Drawing.Color.Gainsboro;
            this.btnSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSearch.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 21);
            this.label3.TabIndex = 5;
            this.label3.Text = "End date:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "Start date:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpStart
            // 
            this.dtpStart.CalendarForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(110, 44);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(118, 25);
            this.dtpStart.TabIndex = 0;
            // 
            // panelDefectView
            // 
            this.panelDefectView.Controls.Add(this.flPanelDefectView);
            this.panelDefectView.Controls.Add(this.pagingLayout1);
            this.panelDefectView.Controls.Add(this.panel2);
            this.panelDefectView.Location = new System.Drawing.Point(6, 375);
            this.panelDefectView.Name = "panelDefectView";
            this.panelDefectView.Size = new System.Drawing.Size(815, 197);
            this.panelDefectView.TabIndex = 5;
            // 
            // flPanelDefectView
            // 
            this.flPanelDefectView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flPanelDefectView.Location = new System.Drawing.Point(0, 0);
            this.flPanelDefectView.Name = "flPanelDefectView";
            this.flPanelDefectView.Size = new System.Drawing.Size(815, 113);
            this.flPanelDefectView.TabIndex = 3;
            this.flPanelDefectView.Resize += new System.EventHandler(this.flPanelDefectView_Resize);
            // 
            // pagingLayout1
            // 
            this.pagingLayout1.AutoSize = true;
            this.pagingLayout1.BackColor = System.Drawing.Color.Transparent;
            this.pagingLayout1.CurrentPageNo = 0;
            this.pagingLayout1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pagingLayout1.ForeColor = System.Drawing.Color.Gainsboro;
            this.pagingLayout1.isFocusText = false;
            this.pagingLayout1.Location = new System.Drawing.Point(0, 113);
            this.pagingLayout1.Name = "pagingLayout1";
            this.pagingLayout1.Size = new System.Drawing.Size(815, 37);
            this.pagingLayout1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.panel2.Controls.Add(this.btnPassDefectCancel);
            this.panel2.Controls.Add(this.btnImgDownload);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.btnClearAll);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 150);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(815, 47);
            this.panel2.TabIndex = 2;
            // 
            // btnPassDefectCancel
            // 
            this.btnPassDefectCancel.AutoIconColor = false;
            this.btnPassDefectCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnPassDefectCancel.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnPassDefectCancel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnPassDefectCancel.BorderRadius = 5;
            this.btnPassDefectCancel.BorderSize = 1;
            this.btnPassDefectCancel.Checked = false;
            this.btnPassDefectCancel.FlatAppearance.BorderSize = 0;
            this.btnPassDefectCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnPassDefectCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnPassDefectCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPassDefectCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPassDefectCancel.ForeColor = System.Drawing.Color.HotPink;
            this.btnPassDefectCancel.HideText = false;
            this.btnPassDefectCancel.IconChar = FontAwesome.Sharp.IconChar.BroomWide;
            this.btnPassDefectCancel.IconColor = System.Drawing.Color.HotPink;
            this.btnPassDefectCancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPassDefectCancel.IconSize = 25;
            this.btnPassDefectCancel.IsUseThemeColor = false;
            this.btnPassDefectCancel.Location = new System.Drawing.Point(126, 4);
            this.btnPassDefectCancel.Name = "btnPassDefectCancel";
            this.btnPassDefectCancel.Size = new System.Drawing.Size(184, 39);
            this.btnPassDefectCancel.TabIndex = 6;
            this.btnPassDefectCancel.Text = "Pass Defect Cancel";
            this.btnPassDefectCancel.TextColor = System.Drawing.Color.HotPink;
            this.btnPassDefectCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPassDefectCancel.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnPassDefectCancel.UseVisualStyleBackColor = false;
            this.btnPassDefectCancel.Click += new System.EventHandler(this.btnPassDefectCancel_Click);
            // 
            // btnImgDownload
            // 
            this.btnImgDownload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImgDownload.AutoIconColor = false;
            this.btnImgDownload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnImgDownload.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnImgDownload.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnImgDownload.BorderRadius = 5;
            this.btnImgDownload.BorderSize = 1;
            this.btnImgDownload.Checked = false;
            this.btnImgDownload.FlatAppearance.BorderSize = 0;
            this.btnImgDownload.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnImgDownload.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnImgDownload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImgDownload.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImgDownload.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnImgDownload.HideText = false;
            this.btnImgDownload.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnImgDownload.IconColor = System.Drawing.Color.Turquoise;
            this.btnImgDownload.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnImgDownload.IconSize = 25;
            this.btnImgDownload.IsUseThemeColor = false;
            this.btnImgDownload.Location = new System.Drawing.Point(648, 3);
            this.btnImgDownload.Name = "btnImgDownload";
            this.btnImgDownload.Size = new System.Drawing.Size(164, 39);
            this.btnImgDownload.TabIndex = 5;
            this.btnImgDownload.Text = "Images Download";
            this.btnImgDownload.TextColor = System.Drawing.Color.GhostWhite;
            this.btnImgDownload.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnImgDownload.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnImgDownload.UseVisualStyleBackColor = false;
            this.btnImgDownload.Click += new System.EventHandler(this.btnImgDownload_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.AutoIconColor = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnSave.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnSave.BorderRadius = 5;
            this.btnSave.BorderSize = 1;
            this.btnSave.Checked = false;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.GhostWhite;
            this.btnSave.HideText = false;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.FloppyDisks;
            this.btnSave.IconColor = System.Drawing.Color.Turquoise;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 25;
            this.btnSave.IsUseThemeColor = false;
            this.btnSave.Location = new System.Drawing.Point(524, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 39);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.TextColor = System.Drawing.Color.GhostWhite;
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.AutoIconColor = false;
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnClearAll.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnClearAll.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnClearAll.BorderRadius = 5;
            this.btnClearAll.BorderSize = 1;
            this.btnClearAll.Checked = false;
            this.btnClearAll.FlatAppearance.BorderSize = 0;
            this.btnClearAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnClearAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAll.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAll.ForeColor = System.Drawing.Color.HotPink;
            this.btnClearAll.HideText = false;
            this.btnClearAll.IconChar = FontAwesome.Sharp.IconChar.BroomWide;
            this.btnClearAll.IconColor = System.Drawing.Color.HotPink;
            this.btnClearAll.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClearAll.IconSize = 25;
            this.btnClearAll.IsUseThemeColor = false;
            this.btnClearAll.Location = new System.Drawing.Point(2, 4);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(120, 39);
            this.btnClearAll.TabIndex = 2;
            this.btnClearAll.Text = "Clear All";
            this.btnClearAll.TextColor = System.Drawing.Color.HotPink;
            this.btnClearAll.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClearAll.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.panel1.Controls.Add(this.btnShowSearchWork);
            this.panel1.Controls.Add(this.btnShowDefectView);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(821, 35);
            this.panel1.TabIndex = 4;
            // 
            // btnShowSearchWork
            // 
            this.btnShowSearchWork.AutoIconColor = false;
            this.btnShowSearchWork.BackColor = System.Drawing.Color.Transparent;
            this.btnShowSearchWork.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnShowSearchWork.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnShowSearchWork.BorderRadius = 0;
            this.btnShowSearchWork.BorderSize = 1;
            this.btnShowSearchWork.Checked = false;
            this.btnShowSearchWork.FlatAppearance.BorderSize = 0;
            this.btnShowSearchWork.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnShowSearchWork.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnShowSearchWork.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowSearchWork.ForeColor = System.Drawing.Color.Violet;
            this.btnShowSearchWork.HideText = false;
            this.btnShowSearchWork.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnShowSearchWork.IconColor = System.Drawing.Color.Plum;
            this.btnShowSearchWork.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnShowSearchWork.IconSize = 25;
            this.btnShowSearchWork.IsUseThemeColor = false;
            this.btnShowSearchWork.Location = new System.Drawing.Point(168, 3);
            this.btnShowSearchWork.Margin = new System.Windows.Forms.Padding(0);
            this.btnShowSearchWork.Name = "btnShowSearchWork";
            this.btnShowSearchWork.Size = new System.Drawing.Size(165, 32);
            this.btnShowSearchWork.TabIndex = 1;
            this.btnShowSearchWork.Text = "Search Work";
            this.btnShowSearchWork.TextColor = System.Drawing.Color.Violet;
            this.btnShowSearchWork.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnShowSearchWork.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnShowSearchWork.UseVisualStyleBackColor = false;
            this.btnShowSearchWork.Click += new System.EventHandler(this.btnShowSearchWork_Click);
            // 
            // btnShowDefectView
            // 
            this.btnShowDefectView.AutoIconColor = false;
            this.btnShowDefectView.BackColor = System.Drawing.Color.Transparent;
            this.btnShowDefectView.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnShowDefectView.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnShowDefectView.BorderRadius = 0;
            this.btnShowDefectView.BorderSize = 1;
            this.btnShowDefectView.Checked = false;
            this.btnShowDefectView.FlatAppearance.BorderSize = 0;
            this.btnShowDefectView.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnShowDefectView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnShowDefectView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowDefectView.ForeColor = System.Drawing.Color.Violet;
            this.btnShowDefectView.HideText = false;
            this.btnShowDefectView.IconChar = FontAwesome.Sharp.IconChar.Grid3;
            this.btnShowDefectView.IconColor = System.Drawing.Color.Plum;
            this.btnShowDefectView.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnShowDefectView.IconSize = 25;
            this.btnShowDefectView.IsUseThemeColor = false;
            this.btnShowDefectView.Location = new System.Drawing.Point(3, 3);
            this.btnShowDefectView.Margin = new System.Windows.Forms.Padding(0);
            this.btnShowDefectView.Name = "btnShowDefectView";
            this.btnShowDefectView.Size = new System.Drawing.Size(165, 32);
            this.btnShowDefectView.TabIndex = 0;
            this.btnShowDefectView.Text = "Defect View";
            this.btnShowDefectView.TextColor = System.Drawing.Color.Violet;
            this.btnShowDefectView.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnShowDefectView.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnShowDefectView.UseVisualStyleBackColor = false;
            this.btnShowDefectView.Click += new System.EventHandler(this.btnShowDefectView_Click);
            // 
            // panelLeft
            // 
            this.panelLeft.Controls.Add(this.dgvWorkInfoListPanel);
            this.panelLeft.Controls.Add(this.panel7);
            this.panelLeft.Controls.Add(this.panel6);
            this.panelLeft.Controls.Add(this.groupBox3);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.panelLeft.Location = new System.Drawing.Point(4, 4);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(374, 580);
            this.panelLeft.TabIndex = 4;
            // 
            // dgvWorkInfoListPanel
            // 
            this.dgvWorkInfoListPanel.AllowUserToAddRows = false;
            this.dgvWorkInfoListPanel.AllowUserToDeleteRows = false;
            this.dgvWorkInfoListPanel.AllowUserToResizeRows = false;
            this.dgvWorkInfoListPanel.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvWorkInfoListPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvWorkInfoListPanel.ColumnAutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.NotSet;
            this.dgvWorkInfoListPanel.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvWorkInfoListPanel.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvWorkInfoListPanel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWorkInfoListPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWorkInfoListPanel.EnableHeadersVisualStyles = false;
            this.dgvWorkInfoListPanel.Location = new System.Drawing.Point(0, 305);
            this.dgvWorkInfoListPanel.MultiSelect = false;
            this.dgvWorkInfoListPanel.Name = "dgvWorkInfoListPanel";
            this.dgvWorkInfoListPanel.ReadOnly = true;
            this.dgvWorkInfoListPanel.RowHeadersVisible = false;
            this.dgvWorkInfoListPanel.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvWorkInfoListPanel.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.dgvWorkInfoListPanel.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvWorkInfoListPanel.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Gainsboro;
            this.dgvWorkInfoListPanel.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkSlateBlue;
            this.dgvWorkInfoListPanel.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Gainsboro;
            this.dgvWorkInfoListPanel.RowTemplate.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvWorkInfoListPanel.RowTemplate.Height = 30;
            this.dgvWorkInfoListPanel.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWorkInfoListPanel.Size = new System.Drawing.Size(374, 275);
            this.dgvWorkInfoListPanel.TabIndex = 9;
            this.dgvWorkInfoListPanel.TabStop = false;
            this.dgvWorkInfoListPanel.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvWorkInfoListPanel_CellDoubleClick);
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.checkBox2);
            this.panel7.Controls.Add(this.checkBox1);
            this.panel7.Controls.Add(this.chkbDistinct);
            this.panel7.Controls.Add(this.chkbOkOnly);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel7.Location = new System.Drawing.Point(0, 275);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(374, 30);
            this.panel7.TabIndex = 8;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Checked = true;
            this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox2.Location = new System.Drawing.Point(272, 7);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(100, 21);
            this.checkBox2.TabIndex = 3;
            this.checkBox2.Text = "usePathImg";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Checked = true;
            this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox1.Location = new System.Drawing.Point(201, 7);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(66, 21);
            this.checkBox1.TabIndex = 2;
            this.checkBox1.Text = "UseDB";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // chkbDistinct
            // 
            this.chkbDistinct.AutoSize = true;
            this.chkbDistinct.Checked = true;
            this.chkbDistinct.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkbDistinct.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkbDistinct.Location = new System.Drawing.Point(125, 4);
            this.chkbDistinct.Name = "chkbDistinct";
            this.chkbDistinct.Size = new System.Drawing.Size(69, 21);
            this.chkbDistinct.TabIndex = 1;
            this.chkbDistinct.Text = "Distinct";
            this.chkbDistinct.UseVisualStyleBackColor = true;
            this.chkbDistinct.CheckedChanged += new System.EventHandler(this.OptionWorkListDisp_CheckedChanged);
            // 
            // chkbOkOnly
            // 
            this.chkbOkOnly.AutoSize = true;
            this.chkbOkOnly.Checked = true;
            this.chkbOkOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkbOkOnly.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkbOkOnly.Location = new System.Drawing.Point(0, 4);
            this.chkbOkOnly.Name = "chkbOkOnly";
            this.chkbOkOnly.Size = new System.Drawing.Size(75, 21);
            this.chkbOkOnly.TabIndex = 0;
            this.chkbOkOnly.Text = "OK Only";
            this.chkbOkOnly.UseVisualStyleBackColor = true;
            this.chkbOkOnly.CheckedChanged += new System.EventHandler(this.OptionWorkListDisp_CheckedChanged);
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.panel6.Controls.Add(this.button1);
            this.panel6.Controls.Add(this.btnShowWorkInfoBottom);
            this.panel6.Controls.Add(this.btnShowWorkInfoTop);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel6.Location = new System.Drawing.Point(0, 238);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(374, 37);
            this.panel6.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(279, 8);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "open";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnShowWorkInfoBottom
            // 
            this.btnShowWorkInfoBottom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnShowWorkInfoBottom.AutoIconColor = false;
            this.btnShowWorkInfoBottom.BackColor = System.Drawing.Color.Transparent;
            this.btnShowWorkInfoBottom.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnShowWorkInfoBottom.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnShowWorkInfoBottom.BorderRadius = 0;
            this.btnShowWorkInfoBottom.BorderSize = 1;
            this.btnShowWorkInfoBottom.Checked = false;
            this.btnShowWorkInfoBottom.FlatAppearance.BorderSize = 0;
            this.btnShowWorkInfoBottom.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnShowWorkInfoBottom.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnShowWorkInfoBottom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowWorkInfoBottom.ForeColor = System.Drawing.Color.Violet;
            this.btnShowWorkInfoBottom.HideText = false;
            this.btnShowWorkInfoBottom.IconChar = FontAwesome.Sharp.IconChar.UpToLine;
            this.btnShowWorkInfoBottom.IconColor = System.Drawing.Color.Plum;
            this.btnShowWorkInfoBottom.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnShowWorkInfoBottom.IconSize = 25;
            this.btnShowWorkInfoBottom.IsUseThemeColor = false;
            this.btnShowWorkInfoBottom.Location = new System.Drawing.Point(125, 5);
            this.btnShowWorkInfoBottom.Margin = new System.Windows.Forms.Padding(0);
            this.btnShowWorkInfoBottom.Name = "btnShowWorkInfoBottom";
            this.btnShowWorkInfoBottom.Size = new System.Drawing.Size(125, 32);
            this.btnShowWorkInfoBottom.TabIndex = 1;
            this.btnShowWorkInfoBottom.Tag = "B";
            this.btnShowWorkInfoBottom.Text = "Bottom";
            this.btnShowWorkInfoBottom.TextColor = System.Drawing.Color.Violet;
            this.btnShowWorkInfoBottom.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnShowWorkInfoBottom.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnShowWorkInfoBottom.UseVisualStyleBackColor = false;
            this.btnShowWorkInfoBottom.CheckedChanged += new AKC.VMS.UICustom.ButtonCustom.CheckedChangeEvent(this.OptionWorkListDisp_CheckedChanged);
            this.btnShowWorkInfoBottom.Click += new System.EventHandler(this.btnShowWorkInfo_Click);
            // 
            // btnShowWorkInfoTop
            // 
            this.btnShowWorkInfoTop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnShowWorkInfoTop.AutoIconColor = false;
            this.btnShowWorkInfoTop.BackColor = System.Drawing.Color.Transparent;
            this.btnShowWorkInfoTop.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnShowWorkInfoTop.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnShowWorkInfoTop.BorderRadius = 0;
            this.btnShowWorkInfoTop.BorderSize = 1;
            this.btnShowWorkInfoTop.Checked = false;
            this.btnShowWorkInfoTop.FlatAppearance.BorderSize = 0;
            this.btnShowWorkInfoTop.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnShowWorkInfoTop.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue;
            this.btnShowWorkInfoTop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowWorkInfoTop.ForeColor = System.Drawing.Color.Violet;
            this.btnShowWorkInfoTop.HideText = false;
            this.btnShowWorkInfoTop.IconChar = FontAwesome.Sharp.IconChar.DownToLine;
            this.btnShowWorkInfoTop.IconColor = System.Drawing.Color.Plum;
            this.btnShowWorkInfoTop.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnShowWorkInfoTop.IconSize = 25;
            this.btnShowWorkInfoTop.IsUseThemeColor = false;
            this.btnShowWorkInfoTop.Location = new System.Drawing.Point(0, 5);
            this.btnShowWorkInfoTop.Margin = new System.Windows.Forms.Padding(0);
            this.btnShowWorkInfoTop.Name = "btnShowWorkInfoTop";
            this.btnShowWorkInfoTop.Size = new System.Drawing.Size(125, 32);
            this.btnShowWorkInfoTop.TabIndex = 0;
            this.btnShowWorkInfoTop.Tag = "T";
            this.btnShowWorkInfoTop.Text = "Top";
            this.btnShowWorkInfoTop.TextColor = System.Drawing.Color.Violet;
            this.btnShowWorkInfoTop.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnShowWorkInfoTop.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnShowWorkInfoTop.UseVisualStyleBackColor = false;
            this.btnShowWorkInfoTop.CheckedChanged += new AKC.VMS.UICustom.ButtonCustom.CheckedChangeEvent(this.OptionWorkListDisp_CheckedChanged);
            this.btnShowWorkInfoTop.Click += new System.EventHandler(this.btnShowWorkInfo_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtInfoBottomLayer);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.txtInfoTopLayer);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.txtInfoLotID);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.txtInfoRecipeID);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.txtInfoJobID);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.txtInfoTool);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.groupBox3.ForeColor = System.Drawing.Color.Gainsboro;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(374, 238);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Work Infomation";
            // 
            // txtInfoBottomLayer
            // 
            this.txtInfoBottomLayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInfoBottomLayer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtInfoBottomLayer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInfoBottomLayer.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInfoBottomLayer.ForeColor = System.Drawing.Color.SkyBlue;
            this.txtInfoBottomLayer.Location = new System.Drawing.Point(125, 199);
            this.txtInfoBottomLayer.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoBottomLayer.Name = "txtInfoBottomLayer";
            this.txtInfoBottomLayer.ReadOnly = true;
            this.txtInfoBottomLayer.Size = new System.Drawing.Size(242, 20);
            this.txtInfoBottomLayer.TabIndex = 25;
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(19, 199);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(106, 21);
            this.label14.TabIndex = 24;
            this.label14.Text = "Bottom Layer:";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtInfoTopLayer
            // 
            this.txtInfoTopLayer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInfoTopLayer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtInfoTopLayer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInfoTopLayer.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInfoTopLayer.ForeColor = System.Drawing.Color.SkyBlue;
            this.txtInfoTopLayer.Location = new System.Drawing.Point(125, 166);
            this.txtInfoTopLayer.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTopLayer.Name = "txtInfoTopLayer";
            this.txtInfoTopLayer.ReadOnly = true;
            this.txtInfoTopLayer.Size = new System.Drawing.Size(242, 20);
            this.txtInfoTopLayer.TabIndex = 23;
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(19, 166);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(106, 21);
            this.label13.TabIndex = 22;
            this.label13.Text = "Top Layer:";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtInfoLotID
            // 
            this.txtInfoLotID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInfoLotID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtInfoLotID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInfoLotID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInfoLotID.ForeColor = System.Drawing.Color.SkyBlue;
            this.txtInfoLotID.Location = new System.Drawing.Point(125, 135);
            this.txtInfoLotID.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoLotID.Name = "txtInfoLotID";
            this.txtInfoLotID.ReadOnly = true;
            this.txtInfoLotID.Size = new System.Drawing.Size(242, 20);
            this.txtInfoLotID.TabIndex = 21;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(19, 135);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(106, 21);
            this.label12.TabIndex = 20;
            this.label12.Text = "Lot ID:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtInfoRecipeID
            // 
            this.txtInfoRecipeID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInfoRecipeID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtInfoRecipeID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInfoRecipeID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInfoRecipeID.ForeColor = System.Drawing.Color.SkyBlue;
            this.txtInfoRecipeID.Location = new System.Drawing.Point(125, 104);
            this.txtInfoRecipeID.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoRecipeID.Name = "txtInfoRecipeID";
            this.txtInfoRecipeID.ReadOnly = true;
            this.txtInfoRecipeID.Size = new System.Drawing.Size(242, 20);
            this.txtInfoRecipeID.TabIndex = 19;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(19, 104);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(106, 21);
            this.label11.TabIndex = 18;
            this.label11.Text = "Recipe ID:";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtInfoJobID
            // 
            this.txtInfoJobID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInfoJobID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtInfoJobID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInfoJobID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInfoJobID.ForeColor = System.Drawing.Color.SkyBlue;
            this.txtInfoJobID.Location = new System.Drawing.Point(125, 71);
            this.txtInfoJobID.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoJobID.Name = "txtInfoJobID";
            this.txtInfoJobID.ReadOnly = true;
            this.txtInfoJobID.Size = new System.Drawing.Size(242, 20);
            this.txtInfoJobID.TabIndex = 17;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(19, 71);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(106, 21);
            this.label10.TabIndex = 16;
            this.label10.Text = "Job ID:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtInfoTool
            // 
            this.txtInfoTool.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInfoTool.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtInfoTool.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInfoTool.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInfoTool.ForeColor = System.Drawing.Color.SkyBlue;
            this.txtInfoTool.Location = new System.Drawing.Point(125, 39);
            this.txtInfoTool.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTool.Name = "txtInfoTool";
            this.txtInfoTool.ReadOnly = true;
            this.txtInfoTool.Size = new System.Drawing.Size(242, 20);
            this.txtInfoTool.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(3, 39);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(122, 21);
            this.label9.TabIndex = 14;
            this.label9.Text = "Tool (Model):";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.pbUnit, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.pbPanel, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.pbStrip, 1, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(1210, 1);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(510, 586);
            this.tableLayoutPanel2.TabIndex = 5;
            // 
            // pbUnit
            // 
            this.pbUnit.BackColor = System.Drawing.Color.Black;
            this.pbUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel2.SetColumnSpan(this.pbUnit, 2);
            this.pbUnit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbUnit.Location = new System.Drawing.Point(0, 275);
            this.pbUnit.Margin = new System.Windows.Forms.Padding(0);
            this.pbUnit.Name = "pbUnit";
            this.pbUnit.Size = new System.Drawing.Size(510, 311);
            this.pbUnit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbUnit.TabIndex = 0;
            this.pbUnit.TabStop = false;
            this.pbUnit.Paint += new System.Windows.Forms.PaintEventHandler(this.pbUnit_Paint);
            // 
            // pbPanel
            // 
            this.pbPanel.BackColor = System.Drawing.Color.Black;
            this.pbPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbPanel.Location = new System.Drawing.Point(0, 34);
            this.pbPanel.Margin = new System.Windows.Forms.Padding(0);
            this.pbPanel.Name = "pbPanel";
            this.pbPanel.Size = new System.Drawing.Size(255, 207);
            this.pbPanel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPanel.TabIndex = 1;
            this.pbPanel.TabStop = false;
            this.pbPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.pbPanel_Paint);
            // 
            // pbStrip
            // 
            this.pbStrip.BackColor = System.Drawing.Color.Black;
            this.pbStrip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbStrip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbStrip.Location = new System.Drawing.Point(255, 34);
            this.pbStrip.Margin = new System.Windows.Forms.Padding(0);
            this.pbStrip.Name = "pbStrip";
            this.pbStrip.Size = new System.Drawing.Size(255, 207);
            this.pbStrip.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbStrip.TabIndex = 2;
            this.pbStrip.TabStop = false;
            this.pbStrip.Paint += new System.Windows.Forms.PaintEventHandler(this.pbStrip_Paint);
            // 
            // frmDefectView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.ClientSize = new System.Drawing.Size(1721, 588);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.Gainsboro;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmDefectView";
            this.Text = "DefectView";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmDefectView_FormClosing);
            this.Resize += new System.EventHandler(this.frmDefectView_Resize);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panelCenterView.ResumeLayout(false);
            this.panelSearch.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkSearchList)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panelDefectView.ResumeLayout(false);
            this.panelDefectView.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkInfoListPanel)).EndInit();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPanel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStrip)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private UICustom.PagingLayout pagingLayout1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelCenterView;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Panel panel1;
        private UICustom.ButtonCustom btnShowDefectView;
        private UICustom.ButtonCustom btnShowSearchWork;
        private UICustom.ButtonCustom btnClearAll;
        private FlowLayoutPanelCustom flPanelDefectView;
        private UICustom.ButtonCustom btnSearch;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLotID;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.TextBox txtBottomLayer;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtTopLayer;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtRecipeID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtJobID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTool;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
        private DataGridViewCustom dgvWorkSearchList;
        private UICustom.ButtonCustom btnShowWorkInfoBottom;
        private UICustom.ButtonCustom btnShowWorkInfoTop;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.CheckBox chkbDistinct;
        private System.Windows.Forms.CheckBox chkbOkOnly;
        private DataGridViewCustom dgvWorkInfoListPanel;
        private System.Windows.Forms.TextBox txtInfoJobID;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtInfoTool;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtInfoBottomLayer;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtInfoTopLayer;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtInfoLotID;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtInfoRecipeID;
        private System.Windows.Forms.Label label11;
        private Panel1 panelDefectView;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.PictureBox pbUnit;
        private System.Windows.Forms.PictureBox pbPanel;
        private System.Windows.Forms.PictureBox pbStrip;
        private ButtonCustom btnImgDownload;
        private ButtonCustom btnSave;
        private ButtonCustom btnPassDefectCancel;
    }
}