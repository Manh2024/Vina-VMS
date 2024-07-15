using System.Windows.Forms;

namespace AKC.VMS.FormMainTabWindows
{
    partial class FormUnitManualKill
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlInformation = new System.Windows.Forms.Panel();
            this.dgvClassView = new System.Windows.Forms.DataGridView();
            this.dgvClassNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvClassName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvClassUse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblClassificationCode = new System.Windows.Forms.Label();
            this.tblpWorkInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lbBottomLayer = new System.Windows.Forms.Label();
            this.lbTopLayer = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lbLotId = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbRecipeId = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbJobId = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbTool = new System.Windows.Forms.Label();
            this.lbPanelNo = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.pnlInfoTitle = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlPanelMapParent = new System.Windows.Forms.Panel();
            this.pnlPanelMapArea = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.formHeader = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.ClearButton = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.pnlInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassView)).BeginInit();
            this.tblpWorkInfo.SuspendLayout();
            this.pnlInfoTitle.SuspendLayout();
            this.pnlPanelMapParent.SuspendLayout();
            this.formHeader.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(57)))));
            this.panel1.Controls.Add(this.pnlInformation);
            this.panel1.Controls.Add(this.pnlPanelMapParent);
            this.panel1.Controls.Add(this.formHeader);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1700, 1050);
            this.panel1.TabIndex = 56;
            // 
            // pnlInformation
            // 
            this.pnlInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(60)))), ((int)(((byte)(68)))));
            this.pnlInformation.Controls.Add(this.dgvClassView);
            this.pnlInformation.Controls.Add(this.lblClassificationCode);
            this.pnlInformation.Controls.Add(this.tblpWorkInfo);
            this.pnlInformation.Controls.Add(this.pnlInfoTitle);
            this.pnlInformation.Location = new System.Drawing.Point(10, 60);
            this.pnlInformation.Margin = new System.Windows.Forms.Padding(0);
            this.pnlInformation.Name = "pnlInformation";
            this.pnlInformation.Size = new System.Drawing.Size(360, 940);
            this.pnlInformation.TabIndex = 59;
            // 
            // dgvClassView
            // 
            this.dgvClassView.AllowUserToAddRows = false;
            this.dgvClassView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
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
            this.dgvClassUse});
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
            this.dgvClassView.Location = new System.Drawing.Point(5, 404);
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
            this.dgvClassView.Size = new System.Drawing.Size(350, 528);
            this.dgvClassView.TabIndex = 2;
            // 
            // dgvClassNo
            // 
            this.dgvClassNo.FillWeight = 35F;
            this.dgvClassNo.Frozen = true;
            this.dgvClassNo.HeaderText = "No";
            this.dgvClassNo.Name = "dgvClassNo";
            this.dgvClassNo.ReadOnly = true;
            this.dgvClassNo.Width = 80;
            // 
            // dgvClassName
            // 
            this.dgvClassName.FillWeight = 120F;
            this.dgvClassName.Frozen = true;
            this.dgvClassName.HeaderText = "Defect Name";
            this.dgvClassName.Name = "dgvClassName";
            this.dgvClassName.ReadOnly = true;
            this.dgvClassName.Width = 265;
            // 
            // dgvClassUse
            // 
            this.dgvClassUse.HeaderText = "ClassUse";
            this.dgvClassUse.Name = "dgvClassUse";
            this.dgvClassUse.ReadOnly = true;
            this.dgvClassUse.Visible = false;
            // 
            // lblClassificationCode
            // 
            this.lblClassificationCode.BackColor = System.Drawing.Color.Transparent;
            this.lblClassificationCode.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F);
            this.lblClassificationCode.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblClassificationCode.Location = new System.Drawing.Point(4, 362);
            this.lblClassificationCode.Margin = new System.Windows.Forms.Padding(0);
            this.lblClassificationCode.Name = "lblClassificationCode";
            this.lblClassificationCode.Size = new System.Drawing.Size(346, 30);
            this.lblClassificationCode.TabIndex = 0;
            this.lblClassificationCode.Text = "CLASSIFICATION TABLE";
            this.lblClassificationCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tblpWorkInfo
            // 
            this.tblpWorkInfo.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tblpWorkInfo.ColumnCount = 2;
            this.tblpWorkInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.38028F));
            this.tblpWorkInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61.61972F));
            this.tblpWorkInfo.Controls.Add(this.lbBottomLayer, 1, 5);
            this.tblpWorkInfo.Controls.Add(this.lbTopLayer, 1, 4);
            this.tblpWorkInfo.Controls.Add(this.label17, 0, 5);
            this.tblpWorkInfo.Controls.Add(this.lbLotId, 1, 3);
            this.tblpWorkInfo.Controls.Add(this.label11, 0, 3);
            this.tblpWorkInfo.Controls.Add(this.lbRecipeId, 1, 2);
            this.tblpWorkInfo.Controls.Add(this.label2, 0, 2);
            this.tblpWorkInfo.Controls.Add(this.lbJobId, 1, 1);
            this.tblpWorkInfo.Controls.Add(this.label7, 0, 1);
            this.tblpWorkInfo.Controls.Add(this.label5, 0, 0);
            this.tblpWorkInfo.Controls.Add(this.lbTool, 1, 0);
            this.tblpWorkInfo.Controls.Add(this.lbPanelNo, 1, 6);
            this.tblpWorkInfo.Controls.Add(this.label13, 0, 6);
            this.tblpWorkInfo.Controls.Add(this.label16, 0, 4);
            this.tblpWorkInfo.Location = new System.Drawing.Point(5, 36);
            this.tblpWorkInfo.Name = "tblpWorkInfo";
            this.tblpWorkInfo.RowCount = 7;
            this.tblpWorkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblpWorkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblpWorkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblpWorkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblpWorkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblpWorkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblpWorkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblpWorkInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblpWorkInfo.Size = new System.Drawing.Size(350, 308);
            this.tblpWorkInfo.TabIndex = 1;
            // 
            // lbBottomLayer
            // 
            this.lbBottomLayer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbBottomLayer.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lbBottomLayer.ForeColor = System.Drawing.Color.White;
            this.lbBottomLayer.Location = new System.Drawing.Point(138, 216);
            this.lbBottomLayer.Name = "lbBottomLayer";
            this.lbBottomLayer.Size = new System.Drawing.Size(208, 42);
            this.lbBottomLayer.TabIndex = 14;
            this.lbBottomLayer.Tag = "BottomLayer";
            this.lbBottomLayer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbTopLayer
            // 
            this.lbTopLayer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbTopLayer.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lbTopLayer.ForeColor = System.Drawing.Color.White;
            this.lbTopLayer.Location = new System.Drawing.Point(138, 173);
            this.lbTopLayer.Name = "lbTopLayer";
            this.lbTopLayer.Size = new System.Drawing.Size(208, 42);
            this.lbTopLayer.TabIndex = 13;
            this.lbTopLayer.Tag = "TopLayer";
            this.lbTopLayer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label17
            // 
            this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label17.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.Silver;
            this.label17.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label17.Location = new System.Drawing.Point(4, 216);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(127, 42);
            this.label17.TabIndex = 12;
            this.label17.Text = "Bottom Layer";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbLotId
            // 
            this.lbLotId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbLotId.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lbLotId.ForeColor = System.Drawing.Color.White;
            this.lbLotId.Location = new System.Drawing.Point(138, 130);
            this.lbLotId.Name = "lbLotId";
            this.lbLotId.Size = new System.Drawing.Size(208, 42);
            this.lbLotId.TabIndex = 7;
            this.lbLotId.Tag = "LotNo";
            this.lbLotId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Silver;
            this.label11.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label11.Location = new System.Drawing.Point(4, 130);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(127, 42);
            this.label11.TabIndex = 6;
            this.label11.Text = "LOT ID";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbRecipeId
            // 
            this.lbRecipeId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbRecipeId.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lbRecipeId.ForeColor = System.Drawing.Color.White;
            this.lbRecipeId.Location = new System.Drawing.Point(138, 87);
            this.lbRecipeId.Name = "lbRecipeId";
            this.lbRecipeId.Size = new System.Drawing.Size(208, 42);
            this.lbRecipeId.TabIndex = 5;
            this.lbRecipeId.Tag = "RecipeId";
            this.lbRecipeId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Silver;
            this.label2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Location = new System.Drawing.Point(4, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 42);
            this.label2.TabIndex = 4;
            this.label2.Text = "Recipe ID";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbJobId
            // 
            this.lbJobId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbJobId.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lbJobId.ForeColor = System.Drawing.Color.White;
            this.lbJobId.Location = new System.Drawing.Point(138, 44);
            this.lbJobId.Name = "lbJobId";
            this.lbJobId.Size = new System.Drawing.Size(208, 42);
            this.lbJobId.TabIndex = 3;
            this.lbJobId.Tag = "JobId";
            this.lbJobId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Silver;
            this.label7.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label7.Location = new System.Drawing.Point(4, 44);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 42);
            this.label7.TabIndex = 2;
            this.label7.Text = "Recipe No";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Silver;
            this.label5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label5.Location = new System.Drawing.Point(4, 1);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 42);
            this.label5.TabIndex = 0;
            this.label5.Text = "Tool(Model)";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbTool
            // 
            this.lbTool.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbTool.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lbTool.ForeColor = System.Drawing.Color.White;
            this.lbTool.Location = new System.Drawing.Point(138, 1);
            this.lbTool.Name = "lbTool";
            this.lbTool.Size = new System.Drawing.Size(208, 42);
            this.lbTool.TabIndex = 1;
            this.lbTool.Tag = "Tool";
            this.lbTool.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbPanelNo
            // 
            this.lbPanelNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbPanelNo.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lbPanelNo.ForeColor = System.Drawing.Color.White;
            this.lbPanelNo.Location = new System.Drawing.Point(138, 259);
            this.lbPanelNo.Name = "lbPanelNo";
            this.lbPanelNo.Size = new System.Drawing.Size(208, 48);
            this.lbPanelNo.TabIndex = 9;
            this.lbPanelNo.Tag = "PanelNo";
            this.lbPanelNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.Silver;
            this.label13.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label13.Location = new System.Drawing.Point(4, 259);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(127, 48);
            this.label13.TabIndex = 8;
            this.label13.Text = "Panel No";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.Silver;
            this.label16.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label16.Location = new System.Drawing.Point(4, 173);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(127, 42);
            this.label16.TabIndex = 11;
            this.label16.Text = "TOP Layer";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlInfoTitle
            // 
            this.pnlInfoTitle.Controls.Add(this.label3);
            this.pnlInfoTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlInfoTitle.Name = "pnlInfoTitle";
            this.pnlInfoTitle.Size = new System.Drawing.Size(285, 30);
            this.pnlInfoTitle.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Bahnschrift Condensed", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Gainsboro;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(285, 30);
            this.label3.TabIndex = 0;
            this.label3.Text = "WORK INFORMATION";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPanelMapParent
            // 
            this.pnlPanelMapParent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(60)))), ((int)(((byte)(68)))));
            this.pnlPanelMapParent.Controls.Add(this.pnlPanelMapArea);
            this.pnlPanelMapParent.Controls.Add(this.label1);
            this.pnlPanelMapParent.Location = new System.Drawing.Point(380, 60);
            this.pnlPanelMapParent.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPanelMapParent.Name = "pnlPanelMapParent";
            this.pnlPanelMapParent.Size = new System.Drawing.Size(1310, 940);
            this.pnlPanelMapParent.TabIndex = 57;
            // 
            // pnlPanelMapArea
            // 
            this.pnlPanelMapArea.BackColor = System.Drawing.Color.Black;
            this.pnlPanelMapArea.Location = new System.Drawing.Point(15, 45);
            this.pnlPanelMapArea.Name = "pnlPanelMapArea";
            this.pnlPanelMapArea.Size = new System.Drawing.Size(1280, 880);
            this.pnlPanelMapArea.TabIndex = 1;
            this.pnlPanelMapArea.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlPanelMapArea_Paint);
            this.pnlPanelMapArea.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlPanelMapArea_MouseDown);
            this.pnlPanelMapArea.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlPanelMapArea_MouseMove);
            this.pnlPanelMapArea.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlPanelMapArea_MouseUp);
            //SetDoubleBuffering(pnlPanelMapArea, true);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Bahnschrift Condensed", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gainsboro;
            this.label1.Location = new System.Drawing.Point(14, 7);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "PANEL MAP";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // formHeader
            // 
            this.formHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            this.formHeader.Controls.Add(this.label9);
            this.formHeader.Location = new System.Drawing.Point(0, 0);
            this.formHeader.Name = "formHeader";
            this.formHeader.Size = new System.Drawing.Size(1700, 50);
            this.formHeader.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.Font = new System.Drawing.Font("Bahnschrift Condensed", 24F);
            this.label9.ForeColor = System.Drawing.Color.Gainsboro;
            this.label9.Location = new System.Drawing.Point(14, 4);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(202, 39);
            this.label9.TabIndex = 43;
            this.label9.Text = "UNIT MANUAL KILL";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(53)))));
            this.panel4.Controls.Add(this.ClearButton);
            this.panel4.Controls.Add(this.btnSave);
            this.panel4.Controls.Add(this.btnCancel);
            this.panel4.Location = new System.Drawing.Point(0, 1010);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1700, 40);
            this.panel4.TabIndex = 9;
            // 
            // ClearButton
            // 
            this.ClearButton.BackColor = System.Drawing.Color.Transparent;
            this.ClearButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClearButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.ClearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClearButton.Font = new System.Drawing.Font("Bahnschrift SemiBold", 11.25F, System.Drawing.FontStyle.Bold);
            this.ClearButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.ClearButton.Location = new System.Drawing.Point(1000, 8);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(75, 28);
            this.ClearButton.TabIndex = 9;
            this.ClearButton.Text = "Clear";
            this.ClearButton.UseVisualStyleBackColor = false;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Bahnschrift SemiBold", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.btnSave.Location = new System.Drawing.Point(1531, 6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 28);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Bahnschrift SemiBold", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(192)))), ((int)(((byte)(214)))));
            this.btnCancel.Location = new System.Drawing.Point(1616, 6);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 28);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormUnitManualKill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1700, 1050);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormUnitManualKill";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormUnitManualKill";
            this.TopMost = true;
            this.TransparencyKey = System.Drawing.Color.Red;
            this.panel1.ResumeLayout(false);
            this.pnlInformation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassView)).EndInit();
            this.tblpWorkInfo.ResumeLayout(false);
            this.pnlInfoTitle.ResumeLayout(false);
            this.pnlPanelMapParent.ResumeLayout(false);
            this.formHeader.ResumeLayout(false);
            this.formHeader.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel formHeader;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlPanelMapParent;
        private System.Windows.Forms.Panel pnlPanelMapArea;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlInformation;
        private System.Windows.Forms.TableLayoutPanel tblpWorkInfo;
        private System.Windows.Forms.Label lbBottomLayer;
        private System.Windows.Forms.Label lbTopLayer;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lbLotId;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbRecipeId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbJobId;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbTool;
        private System.Windows.Forms.Label lbPanelNo;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Panel pnlInfoTitle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblClassificationCode;
        private System.Windows.Forms.DataGridView dgvClassView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvClassUse;
        private Button ClearButton;
    }
}