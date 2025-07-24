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
        public string Defect { get; set; }
        public string Defect1 { get; set; }
        public string DefectProb1 { get; set; }
        public string Defect2 { get; set; }
        public string DefectProb2 { get; set; }
        public string Defect3 { get; set; }
        public string DefectProb3 { get; set; }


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
            var fontDrawHoleID = new Font("Courier New", 7);
            var text = $"ID:{HoleID}";
            var sizeText = e.Graphics.MeasureString(text, fontDrawHoleID);
            //var locationTextY = pictureBox1.Height - sizeText.Height - 1;
            var locationTextY = 0.0f;
            e.Graphics.FillRectangle(Brushes.Black, 0, locationTextY, sizeText.Width, sizeText.Height);
            e.Graphics.DrawString(text, fontDrawHoleID, Brushes.White, 0, locationTextY);

        
            text = $"{Defect3+ " : " +DefectProb3}%";
            var sizeText2 = e.Graphics.MeasureString(text, fontDrawHoleID);
            var locationTextY2 = pictureBox1.Height - sizeText2.Height - 1;
            e.Graphics.FillRectangle(Brushes.Black, 0, locationTextY2, sizeText2.Width, sizeText2.Height);
            e.Graphics.DrawString(text, fontDrawHoleID, Brushes.White, 0, locationTextY2);
            

            text = $"{Defect2 + " : " + DefectProb2}% ";
            var sizeText3 = e.Graphics.MeasureString(text, fontDrawHoleID);
            var locationTextY3 = pictureBox1.Height - sizeText2.Height - 1 - sizeText3.Height;
            e.Graphics.FillRectangle(Brushes.Black, 0, locationTextY3, sizeText3.Width, sizeText3.Height);
            e.Graphics.DrawString(text, fontDrawHoleID, Brushes.White, 0, locationTextY3);

            text = $"{Defect1 + " : " + DefectProb1}% ";
            var sizeText4 = e.Graphics.MeasureString(text, fontDrawHoleID);
            var locationTextY4 = pictureBox1.Height - sizeText2.Height - 1 - sizeText3.Height - sizeText4.Height;
            e.Graphics.FillRectangle(Brushes.Black, 0, locationTextY4, sizeText4.Width, sizeText4.Height);
            e.Graphics.DrawString(text, fontDrawHoleID, Brushes.White, 0, locationTextY4);

        }
    }
}

