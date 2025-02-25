using AKC.VMS.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;  
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.UserControls
{
    public partial class ucPicDefect : UserControl
    {
        bool isSelected = false;
        string ngState = "";
        string defectName = "";
        Color backColorSelected = Color.FromArgb(0, 191, 255);
        Color foreColorSelected = Color.FromArgb(39, 43, 28);
        Color backColorDefectName;
        public ucPicDefect()
        {
            InitializeComponent();
            RegistEvent(this.Controls);
        }
        private void RegistEvent(ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                c.Click += C_Click;
                c.DoubleClick += C_DoubleClick;
                if (c.HasChildren)
                {
                    RegistEvent(c.Controls);
                }
            }
        }

        private void C_DoubleClick(object sender, EventArgs e)
        {
            this.OnDoubleClick(e);
        }
        private void C_Click(object sender, EventArgs e)
        {
            this.OnClick(e);
        }


        public Image Image { get => pictureBox1.Image; set => pictureBox1.Image = value; }
        public string ImagePath { get => pictureBox1.ImageLocation; set => pictureBox1.ImageLocation = value; }
        public Color BackColorSelected { get => backColorSelected; set => backColorSelected = value; }
        public Color ForeColorSelected { get => foreColorSelected; set => foreColorSelected = value; }
        public int Index { get; set; }
        public string HoleID { get; set; }
        
        public bool IsSelected
        {
            get => isSelected;
            set
            {
                isSelected = value;
                if (isSelected)
                {
                    lbStateNG.BackColor = backColorSelected;
                    lbStateNG.ForeColor = foreColorSelected;
                    this.BorderStyle = BorderStyle.None;
                }
                else
                {
                    this.BorderStyle = BorderStyle.FixedSingle;
                    lbStateNG.BackColor = Color.Transparent;
                    lbStateNG.ForeColor = Color.Gainsboro;
                }
            }
        }
        public string NgState
        {
            get => ngState;
            set
            {
                ngState = value;
                lbStateNG.Text = value;
            }
        }
        public string DefectName
        {
            get => defectName;
            set
            {
                defectName = value;
                lbDefectName.Text = value;
            }
        }

        public Color BackColorDefectName 
        { 
            get => backColorDefectName; 
            set
            {
                backColorDefectName = value;
                lbDefectName.BackColor = value;
                lbDefectName.ForeColor = Color.FromArgb(255 - value.R, 255 - value.G, 255 - value.B);
                iconAI.BackColor = value;
                iconAI.IconColor = Color.FromArgb(255 - value.R, 255 - value.G, 255 - value.B);
            }
        }

        public void ActiveLabelAI()
        {
            iconAI.IconChar = FontAwesome.Sharp.IconChar.MicrochipAi;
        }
        public void DeactiveLabelAI()
        {
            iconAI.IconChar = FontAwesome.Sharp.IconChar.None;
        }
        
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            var fontDrawHoleID = new Font("Courier New", this.Font.Size);
            var text = $"ID:{HoleID}";
            var sizeText = e.Graphics.MeasureString(text, fontDrawHoleID);
            var locationTextY = pictureBox1.Height - sizeText.Height - 1;
            e.Graphics.FillRectangle(Brushes.Black, 0, locationTextY, sizeText.Width, sizeText.Height);
            e.Graphics.DrawString(text, fontDrawHoleID, Brushes.White, 0, locationTextY);
        }
    }
}
