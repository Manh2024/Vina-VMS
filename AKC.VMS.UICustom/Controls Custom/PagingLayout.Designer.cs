using AKC.VMS.UICustom.Controls_Custom;
using System.Drawing;
using System.Windows.Forms;

namespace AKC.VMS.UICustom
{
    partial class PagingLayout
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.tsPagingArea = new AKC.VMS.UICustom.Controls_Custom.PanelGradient();
            this.tsPaging = new AKC.VMS.UICustom.ToolStripCustom();
            this.btnFirst = new AKC.VMS.UICustom.ButtonCustom();
            this.btnPrev = new AKC.VMS.UICustom.ButtonCustom();
            this.btnEnd = new AKC.VMS.UICustom.ButtonCustom();
            this.btnNext = new AKC.VMS.UICustom.ButtonCustom();
            this.txtCurPage = new System.Windows.Forms.TextBox();
            this.lbTotalPage = new System.Windows.Forms.Label();
            this.panel1 = new AKC.VMS.UICustom.Controls_Custom.PanelGradient();
            this.tsPagingArea.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tsPagingArea
            // 
            this.tsPagingArea.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tsPagingArea.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.tsPagingArea.Controls.Add(this.tsPaging);
            this.tsPagingArea.DrawBorderColor = true;
            this.tsPagingArea.GradientAngle = 90F;
            this.tsPagingArea.GradientColor1 = System.Drawing.Color.Empty;
            this.tsPagingArea.GradientColor2 = System.Drawing.Color.Empty;
            this.tsPagingArea.Location = new System.Drawing.Point(72, 4);
            this.tsPagingArea.Name = "tsPagingArea";
            this.tsPagingArea.Size = new System.Drawing.Size(149, 30);
            this.tsPagingArea.TabIndex = 8;
            // 
            // tsPaging
            // 
            this.tsPaging.AllowMerge = false;
            this.tsPaging.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tsPaging.AutoIconColor = false;
            this.tsPaging.AutoSize = false;
            this.tsPaging.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.tsPaging.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tsPaging.CanOverflow = false;
            this.tsPaging.Dock = System.Windows.Forms.DockStyle.None;
            this.tsPaging.Font = new System.Drawing.Font("Malgun Gothic", 11F);
            this.tsPaging.GripMargin = new System.Windows.Forms.Padding(0);
            this.tsPaging.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsPaging.IconColor = System.Drawing.Color.Empty;
            this.tsPaging.IconSize = 0;
            this.tsPaging.ImageScalingSize = new System.Drawing.Size(0, 0);
            this.tsPaging.IsUseThemeColor = true;
            this.tsPaging.Location = new System.Drawing.Point(-10, 1);
            this.tsPaging.Name = "tsPaging";
            this.tsPaging.Padding = new System.Windows.Forms.Padding(0);
            this.tsPaging.ShowItemToolTips = false;
            this.tsPaging.Size = new System.Drawing.Size(30, 28);
            this.tsPaging.TabIndex = 57;
            this.tsPaging.Text = "toolStrip1";
            this.tsPaging.Theme = AKC.VMS.UICustom.Theme.Dark;
            // 
            // btnFirst
            // 
            this.btnFirst.AutoIconColor = false;
            this.btnFirst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnFirst.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnFirst.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnFirst.BorderRadius = 0;
            this.btnFirst.BorderSize = 1;
            this.btnFirst.Checked = false;
            this.btnFirst.FlatAppearance.BorderSize = 0;
            this.btnFirst.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFirst.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnFirst.HideText = false;
            this.btnFirst.IconChar = FontAwesome.Sharp.IconChar.AnglesLeft;
            this.btnFirst.IconColor = System.Drawing.Color.Gainsboro;
            this.btnFirst.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnFirst.IconSize = 25;
            this.btnFirst.IsUseThemeColor = false;
            this.btnFirst.Location = new System.Drawing.Point(2, 4);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.btnFirst.Size = new System.Drawing.Size(32, 30);
            this.btnFirst.TabIndex = 1;
            this.btnFirst.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnFirst.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnFirst.UseVisualStyleBackColor = false;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            this.btnFirst.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_KeyDown);
            this.btnFirst.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.btnFirst_PreviewKeyDown);
            // 
            // btnPrev
            // 
            this.btnPrev.AutoIconColor = false;
            this.btnPrev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnPrev.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnPrev.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnPrev.BorderRadius = 0;
            this.btnPrev.BorderSize = 1;
            this.btnPrev.Checked = false;
            this.btnPrev.FlatAppearance.BorderSize = 0;
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnPrev.HideText = false;
            this.btnPrev.IconChar = FontAwesome.Sharp.IconChar.AngleLeft;
            this.btnPrev.IconColor = System.Drawing.Color.Gainsboro;
            this.btnPrev.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnPrev.IconSize = 25;
            this.btnPrev.IsUseThemeColor = false;
            this.btnPrev.Location = new System.Drawing.Point(37, 4);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.btnPrev.Size = new System.Drawing.Size(32, 30);
            this.btnPrev.TabIndex = 9;
            this.btnPrev.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnPrev.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnPrev.UseVisualStyleBackColor = false;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            this.btnPrev.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_KeyDown);
            this.btnPrev.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.btnFirst_PreviewKeyDown);
            // 
            // btnEnd
            // 
            this.btnEnd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnd.AutoIconColor = false;
            this.btnEnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnEnd.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnEnd.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnEnd.BorderRadius = 0;
            this.btnEnd.BorderSize = 1;
            this.btnEnd.Checked = false;
            this.btnEnd.FlatAppearance.BorderSize = 0;
            this.btnEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnd.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnEnd.HideText = false;
            this.btnEnd.IconChar = FontAwesome.Sharp.IconChar.AngleDoubleRight;
            this.btnEnd.IconColor = System.Drawing.Color.Turquoise;
            this.btnEnd.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnEnd.IconSize = 25;
            this.btnEnd.IsUseThemeColor = false;
            this.btnEnd.Location = new System.Drawing.Point(259, 4);
            this.btnEnd.Name = "btnEnd";
            this.btnEnd.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.btnEnd.Size = new System.Drawing.Size(32, 30);
            this.btnEnd.TabIndex = 11;
            this.btnEnd.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnEnd.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnEnd.UseVisualStyleBackColor = false;
            this.btnEnd.Click += new System.EventHandler(this.btnEnd_Click);
            this.btnEnd.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_KeyDown);
            this.btnEnd.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.btnFirst_PreviewKeyDown);
            // 
            // btnNext
            // 
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNext.AutoIconColor = false;
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnNext.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.btnNext.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnNext.BorderRadius = 0;
            this.btnNext.BorderSize = 1;
            this.btnNext.Checked = false;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnNext.HideText = false;
            this.btnNext.IconChar = FontAwesome.Sharp.IconChar.AngleRight;
            this.btnNext.IconColor = System.Drawing.Color.Turquoise;
            this.btnNext.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnNext.IconSize = 25;
            this.btnNext.IsUseThemeColor = false;
            this.btnNext.Location = new System.Drawing.Point(224, 4);
            this.btnNext.Name = "btnNext";
            this.btnNext.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.btnNext.Size = new System.Drawing.Size(32, 30);
            this.btnNext.TabIndex = 10;
            this.btnNext.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnNext.Theme = AKC.VMS.UICustom.Theme.Dark;
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.btnNext.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_KeyDown);
            this.btnNext.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.btnFirst_PreviewKeyDown);
            // 
            // txtCurPage
            // 
            this.txtCurPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.txtCurPage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCurPage.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtCurPage.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.txtCurPage.Location = new System.Drawing.Point(5, 6);
            this.txtCurPage.Margin = new System.Windows.Forms.Padding(4);
            this.txtCurPage.Name = "txtCurPage";
            this.txtCurPage.Size = new System.Drawing.Size(28, 18);
            this.txtCurPage.TabIndex = 12;
            this.txtCurPage.TabStop = false;
            this.txtCurPage.Text = "1000";
            this.txtCurPage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCurPage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCurPage_KeyDown);
            this.txtCurPage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCurPage_KeyPress);
            // 
            // lbTotalPage
            // 
            this.lbTotalPage.AutoSize = true;
            this.lbTotalPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.lbTotalPage.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbTotalPage.Location = new System.Drawing.Point(34, 6);
            this.lbTotalPage.Name = "lbTotalPage";
            this.lbTotalPage.Size = new System.Drawing.Size(36, 17);
            this.lbTotalPage.TabIndex = 13;
            this.lbTotalPage.Text = "/ 100";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.AutoSize = true;
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(60)))));
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.panel1.Controls.Add(this.lbTotalPage);
            this.panel1.Controls.Add(this.txtCurPage);
            this.panel1.DrawBorderColor = true;
            this.panel1.GradientAngle = 90F;
            this.panel1.GradientColor1 = System.Drawing.Color.Empty;
            this.panel1.GradientColor2 = System.Drawing.Color.Empty;
            this.panel1.Location = new System.Drawing.Point(293, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(80, 30);
            this.panel1.TabIndex = 15;
            // 
            // PagingLayout
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnEnd);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.btnFirst);
            this.Controls.Add(this.tsPagingArea);
            this.ForeColor = System.Drawing.Color.Gainsboro;
            this.Name = "PagingLayout";
            this.Size = new System.Drawing.Size(375, 39);
            this.tsPagingArea.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private PanelGradient tsPagingArea;
        private ToolStripCustom tsPaging;
        private ButtonCustom btnFirst;
        private ButtonCustom btnPrev;
        private ButtonCustom btnEnd;
        private ButtonCustom btnNext;
        private TextBox txtCurPage;
        private Label lbTotalPage;
        private PanelGradient panel1;
    }
}
