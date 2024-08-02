using AKC.VMS.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS
{
    public partial class FormBase : Form
    {
        public FormBase()
        {
            //InitializeComponent();
            this.Load += FormBase_Load; ;
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
        }

        private void FormBase_Load(object sender, EventArgs e)
        {
            //try
            {
                this.TranslateAllControls();
            }
            //catch { }
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        /// <summary>
        /// Ẩn control box của form và cho phép di chuyển form khi giữ chuột trái vào control truyền vào
        /// </summary>
        /// <param name="control"></param>
        /// <param name="formBorderStyle">cho phép resize hoặc fix size</param>
        protected void AllowMoveFormByControl(Control control, FormBorderStyle formBorderStyle)
        {
            control.MouseDown += Control_MouseDown;
            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.FormBorderStyle = formBorderStyle;
        }
        protected void AllowMoveFormByControl(Control[] controls, FormBorderStyle formBorderStyle)
        {
            foreach (Control control in controls)
            {
                control.MouseDown += Control_MouseDown;
            }
            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.FormBorderStyle = formBorderStyle;
        }
        private void Control_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
    }
}
