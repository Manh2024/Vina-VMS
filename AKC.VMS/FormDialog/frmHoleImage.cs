using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.FormDialog
{
    public partial class frmHoleImage : FormBase
    {
        public Image Image
        {
            get => pbHoleImage.Image;
            set => pbHoleImage.Image = value;
        }
        public new string Text
        {
            get => label1.Text; 
            set => label1.Text = value;
        }
        //public frmHoleImage(Bitmap HoleBmp) : this()
        //{
        //    Image = HoleBmp;
        //}
        public frmHoleImage()
        {
            InitializeComponent();
            AllowMoveFormByControl(panelHeader, FormBorderStyle.None);
            pbHoleImage.SizeMode = PictureBoxSizeMode.Zoom;
            
        }
        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_HoleImage_Keydown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
