namespace AKC.VMS
{
    partial class FormComAlarm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.LB_ALARM_TITLE = new System.Windows.Forms.Label();
            this.LB_ALARM_DESCRIPTION = new System.Windows.Forms.Label();
            this.BT_ALARM_OK = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkRed;
            this.panel1.Controls.Add(this.BT_ALARM_OK);
            this.panel1.Controls.Add(this.LB_ALARM_DESCRIPTION);
            this.panel1.Controls.Add(this.LB_ALARM_TITLE);
            this.panel1.Location = new System.Drawing.Point(25, 31);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(664, 456);
            this.panel1.TabIndex = 0;
            // 
            // LB_ALARM_TITLE
            // 
            this.LB_ALARM_TITLE.AutoSize = true;
            this.LB_ALARM_TITLE.Font = new System.Drawing.Font("Bahnschrift SemiBold", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.LB_ALARM_TITLE.ForeColor = System.Drawing.Color.White;
            this.LB_ALARM_TITLE.Location = new System.Drawing.Point(29, 30);
            this.LB_ALARM_TITLE.Name = "LB_ALARM_TITLE";
            this.LB_ALARM_TITLE.Size = new System.Drawing.Size(173, 39);
            this.LB_ALARM_TITLE.TabIndex = 0;
            this.LB_ALARM_TITLE.Text = "Alarm Title";
            // 
            // LB_ALARM_DESCRIPTION
            // 
            this.LB_ALARM_DESCRIPTION.AutoSize = true;
            this.LB_ALARM_DESCRIPTION.Font = new System.Drawing.Font("Bahnschrift SemiBold", 20F);
            this.LB_ALARM_DESCRIPTION.ForeColor = System.Drawing.Color.White;
            this.LB_ALARM_DESCRIPTION.Location = new System.Drawing.Point(30, 141);
            this.LB_ALARM_DESCRIPTION.Name = "LB_ALARM_DESCRIPTION";
            this.LB_ALARM_DESCRIPTION.Size = new System.Drawing.Size(235, 33);
            this.LB_ALARM_DESCRIPTION.TabIndex = 1;
            this.LB_ALARM_DESCRIPTION.Text = "Alarm Description";
            // 
            // BT_ALARM_OK
            // 
            this.BT_ALARM_OK.Font = new System.Drawing.Font("Bahnschrift SemiBold", 20F);
            this.BT_ALARM_OK.Location = new System.Drawing.Point(214, 376);
            this.BT_ALARM_OK.Name = "BT_ALARM_OK";
            this.BT_ALARM_OK.Size = new System.Drawing.Size(242, 66);
            this.BT_ALARM_OK.TabIndex = 1;
            this.BT_ALARM_OK.Text = "OK";
            this.BT_ALARM_OK.UseVisualStyleBackColor = true;
            this.BT_ALARM_OK.Click += new System.EventHandler(this.BT_ALARM_OK_Click);
            // 
            // FormComAlarm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkRed;
            this.ClientSize = new System.Drawing.Size(720, 519);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormComAlarm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormComAlarm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label LB_ALARM_TITLE;
        private System.Windows.Forms.Label LB_ALARM_DESCRIPTION;
        private System.Windows.Forms.Button BT_ALARM_OK;
    }
}