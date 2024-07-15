namespace AKC.VMS
{
    partial class ucPictureBox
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
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblNGState = new System.Windows.Forms.Label();
            this.pbHoleImage = new System.Windows.Forms.PictureBox();
            this.lblDefectCode = new System.Windows.Forms.Label();
            this.tlpHoleImage = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pbHoleImage)).BeginInit();
            this.tlpHoleImage.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNGState
            // 
            this.lblNGState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNGState.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNGState.ForeColor = System.Drawing.Color.White;
            this.lblNGState.Location = new System.Drawing.Point(0, 0);
            this.lblNGState.Margin = new System.Windows.Forms.Padding(0);
            this.lblNGState.Name = "lblNGState";
            this.lblNGState.Padding = new System.Windows.Forms.Padding(5, 0, 0, 2);
            this.lblNGState.Size = new System.Drawing.Size(100, 20);
            this.lblNGState.TabIndex = 0;
            this.lblNGState.Text = "NG";
            this.lblNGState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNGState.Click += new System.EventHandler(this.lblNGState_Click);
            // 
            // pbHoleImage
            // 
            this.pbHoleImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(60)))), ((int)(((byte)(68)))));
            this.pbHoleImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pbHoleImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbHoleImage.Location = new System.Drawing.Point(0, 20);
            this.pbHoleImage.Margin = new System.Windows.Forms.Padding(0);
            this.pbHoleImage.Name = "pbHoleImage";
            this.pbHoleImage.Size = new System.Drawing.Size(100, 100);
            this.pbHoleImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbHoleImage.TabIndex = 0;
            this.pbHoleImage.TabStop = false;
            this.pbHoleImage.Click += new System.EventHandler(this.pbHoleImage_Click);
            this.pbHoleImage.DoubleClick += new System.EventHandler(this.pbHoleImage_DoubleClick);
            // 
            // lblDefectCode
            // 
            this.lblDefectCode.BackColor = System.Drawing.Color.LightGray;
            this.lblDefectCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDefectCode.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDefectCode.ForeColor = System.Drawing.Color.White;
            this.lblDefectCode.Location = new System.Drawing.Point(1, 121);
            this.lblDefectCode.Margin = new System.Windows.Forms.Padding(1);
            this.lblDefectCode.Name = "lblDefectCode";
            this.lblDefectCode.Size = new System.Drawing.Size(98, 18);
            this.lblDefectCode.TabIndex = 0;
            this.lblDefectCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDefectCode.Click += new System.EventHandler(this.lblDefectCode_Click);
            // 
            // tlpHoleImage
            // 
            this.tlpHoleImage.ColumnCount = 1;
            this.tlpHoleImage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHoleImage.Controls.Add(this.pbHoleImage, 0, 1);
            this.tlpHoleImage.Controls.Add(this.lblDefectCode, 0, 2);
            this.tlpHoleImage.Controls.Add(this.lblNGState, 0, 0);
            this.tlpHoleImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHoleImage.Location = new System.Drawing.Point(1, 1);
            this.tlpHoleImage.Name = "tlpHoleImage";
            this.tlpHoleImage.RowCount = 3;
            this.tlpHoleImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpHoleImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHoleImage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpHoleImage.Size = new System.Drawing.Size(100, 140);
            this.tlpHoleImage.TabIndex = 2;
            // 
            // ucPictureBox
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(60)))), ((int)(((byte)(68)))));
            this.Controls.Add(this.tlpHoleImage);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ucPictureBox";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Size = new System.Drawing.Size(102, 142);
            this.Click += new System.EventHandler(this.ucPictureBox_Click);
            this.Enter += new System.EventHandler(this.ucPictureBox_Enter);
            this.Leave += new System.EventHandler(this.ucPictureBox_Leave);
            ((System.ComponentModel.ISupportInitialize)(this.pbHoleImage)).EndInit();
            this.tlpHoleImage.ResumeLayout(false);
            this.ResumeLayout(false);

    }

        #endregion
        private System.Windows.Forms.Label lblNGState;
        private System.Windows.Forms.PictureBox pbHoleImage;
        private System.Windows.Forms.Label lblDefectCode;
        private System.Windows.Forms.TableLayoutPanel tlpHoleImage;
    }
}
