namespace AKC.VMS.common.control
{
    partial class ComPagingLayout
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.tsPagingArea = new System.Windows.Forms.Panel();
            this.tsPaging = new System.Windows.Forms.ToolStrip();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnEnd = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnFirst = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.tsPagingArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(60)))), ((int)(((byte)(68)))));
            this.panel1.Controls.Add(this.tsPagingArea);
            this.panel1.Controls.Add(this.btnNext);
            this.panel1.Controls.Add(this.btnEnd);
            this.panel1.Controls.Add(this.btnPrev);
            this.panel1.Controls.Add(this.btnFirst);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(360, 32);
            this.panel1.TabIndex = 0;
            // 
            // tsPagingArea
            // 
            this.tsPagingArea.Controls.Add(this.tsPaging);
            this.tsPagingArea.Location = new System.Drawing.Point(93, 0);
            this.tsPagingArea.Name = "tsPagingArea";
            this.tsPagingArea.Size = new System.Drawing.Size(175, 32);
            this.tsPagingArea.TabIndex = 8;
            // 
            // tsPaging
            // 
            this.tsPaging.AllowMerge = false;
            this.tsPaging.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tsPaging.AutoSize = false;
            this.tsPaging.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tsPaging.CanOverflow = false;
            this.tsPaging.Dock = System.Windows.Forms.DockStyle.None;
            this.tsPaging.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.tsPaging.GripMargin = new System.Windows.Forms.Padding(0);
            this.tsPaging.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsPaging.ImageScalingSize = new System.Drawing.Size(0, 0);
            this.tsPaging.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.tsPaging.Location = new System.Drawing.Point(0, 0);
            this.tsPaging.Name = "tsPaging";
            this.tsPaging.Padding = new System.Windows.Forms.Padding(0);
            this.tsPaging.ShowItemToolTips = false;
            this.tsPaging.Size = new System.Drawing.Size(0, 32);
            this.tsPaging.TabIndex = 57;
            this.tsPaging.Text = "toolStrip1";
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(139)))), ((int)(((byte)(239)))));
            this.btnNext.BackgroundImage = global::AKC.VMS.Properties.Resources.ic_next;
            this.btnNext.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnNext.Location = new System.Drawing.Point(289, -2);
            this.btnNext.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(32, 32);
            this.btnNext.TabIndex = 6;
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnEnd
            // 
            this.btnEnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(139)))), ((int)(((byte)(239)))));
            this.btnEnd.BackgroundImage = global::AKC.VMS.Properties.Resources.ic_end;
            this.btnEnd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnEnd.FlatAppearance.BorderSize = 0;
            this.btnEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnd.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnEnd.Location = new System.Drawing.Point(328, -2);
            this.btnEnd.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnEnd.Name = "btnEnd";
            this.btnEnd.Size = new System.Drawing.Size(32, 32);
            this.btnEnd.TabIndex = 7;
            this.btnEnd.UseVisualStyleBackColor = false;
            this.btnEnd.Click += new System.EventHandler(this.btnEnd_Click);
            // 
            // btnPrev
            // 
            this.btnPrev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(98)))), ((int)(((byte)(119)))));
            this.btnPrev.BackgroundImage = global::AKC.VMS.Properties.Resources.ic_prev;
            this.btnPrev.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnPrev.FlatAppearance.BorderSize = 0;
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnPrev.Location = new System.Drawing.Point(39, 0);
            this.btnPrev.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(32, 32);
            this.btnPrev.TabIndex = 5;
            this.btnPrev.UseVisualStyleBackColor = false;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(98)))), ((int)(((byte)(119)))));
            this.btnFirst.BackgroundImage = global::AKC.VMS.Properties.Resources.ic_first;
            this.btnFirst.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnFirst.FlatAppearance.BorderSize = 0;
            this.btnFirst.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFirst.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnFirst.Location = new System.Drawing.Point(0, 0);
            this.btnFirst.Margin = new System.Windows.Forms.Padding(0);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(32, 32);
            this.btnFirst.TabIndex = 4;
            this.btnFirst.UseVisualStyleBackColor = false;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // ComPagingLayout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "ComPagingLayout";
            this.Size = new System.Drawing.Size(360, 32);
            this.panel1.ResumeLayout(false);
            this.tsPagingArea.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnEnd;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Panel tsPagingArea;
        private System.Windows.Forms.ToolStrip tsPaging;
    }
}
