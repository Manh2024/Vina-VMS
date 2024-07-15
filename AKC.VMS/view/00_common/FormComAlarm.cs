using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS
{
    public partial class FormComAlarm : Form
    {
        public FormComAlarm()
        {
            InitializeComponent();
        }

        public void SetAlarmMessage(string strTitle, string strDescription)
        {
            LB_ALARM_TITLE.Text = strTitle;
            LB_ALARM_DESCRIPTION.Text = strDescription;
        }

        private void BT_ALARM_OK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
