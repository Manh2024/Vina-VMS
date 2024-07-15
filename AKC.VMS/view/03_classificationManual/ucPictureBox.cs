using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using AKC.CommonTools;
using AKC.VMS.CommonData;
using AKC.VMS.DrillData;

namespace AKC.VMS
{
    public partial class ucPictureBox : UserControl
    {
        private HoleImageHistory holeImageHistory = null;

        public delegate void ImageSelectEventHandler(int imageNo);

        public event ImageSelectEventHandler imageSelectEvent;

        private bool flagImgActivated = default(bool);

        //이미지 순서
        private int _imageNo;
        public int imageNo
        {
            get { return _imageNo; }
            set { _imageNo = value; }
        }

        public ucPictureBox()
        {
            InitializeComponent();
        }

        /// <summary> PictureBox 초기화 </summary>
        public void PictureBoxClear()
        {
            lblNGState.Text = "";
            lblDefectCode.Text = "";
            pbHoleImage.Image = null;
        }

        /// <summary> PictureBox 이미지 불러오기 </summary>
        public bool GetPictureBox()
        {
            if (!File.Exists(holeImageHistory.imagePath))
            {
                MessageBox.Show(holeImageHistory.imagePath + "경로에 이미지가 존재하지 않습니다.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
            pbHoleImage.Image = new Bitmap(holeImageHistory.imagePath);
            pbHoleImage.Tag = imageNo;

            return true;
        }

        public void setHoleImageHistory(HoleImageHistory param,Color color)
        {
            holeImageHistory = param;
            lblDefectCode.Text = param.defectName;
            lblDefectCode.BackColor = color;

            if (holeImageHistory.topSizeResult == "NG") { lblNGState.Text = "TopNG:" + holeImageHistory.topSize + "μm"; }
            else if (holeImageHistory.bottomSizeResult == "NG") { lblNGState.Text = "BtmNG:" + holeImageHistory.bottomSize + "μm"; }
            else if (holeImageHistory.areaResult == "NG") { lblNGState.Text = "AreaNG:" + holeImageHistory.areaHole + "%"; }
            else if (holeImageHistory.ratioResult == "NG") { lblNGState.Text = "RatioNG:" + holeImageHistory.ratioCircle; }
        }

        public HoleImageHistory getHoleImageHistory()
        {
            return holeImageHistory;
        }

        #region ucPictureBox Click EVENT
        private void pbHoleImage_Click(object sender, EventArgs e)
        {
            if (flagImgActivated) { return; }
            this.Select();
        }

        private void lblDefectCode_Click(object sender, EventArgs e)
        {
            if (flagImgActivated) { return; }
            this.Select();
        }

        private void lblNGState_Click(object sender, EventArgs e)
        {
            if (flagImgActivated) { return; }
            this.Select();
        }

        private void ucPictureBox_Click(object sender, EventArgs e)
        {
            if (flagImgActivated) { return; }
            this.Select();
        }
        #endregion

        private void ucPictureBox_Enter(object sender, EventArgs e)
        {
            if (flagImgActivated) 
            { 
                return; 
            }

            //Global.currentImageNo = imageNo;
            BackColor = Color.FromArgb(61, 139, 239);

            try
            {
                imageSelectEvent(imageNo);
            }
            catch(Exception ex)
            {

            }
        }

        private void ucPictureBox_Leave(object sender, EventArgs e)
        {
            BackColor = Color.FromArgb(58, 60, 68);
        }

        private void pbHoleImage_DoubleClick(object sender, EventArgs e)
        {
            if(Application.OpenForms["FormHoleImage"] == null )
            {
                ucPictureBox uc = new ucPictureBox();
                uc.pbHoleImage.Image = this.pbHoleImage.Image;
                uc.lblDefectCode.Text = this.lblDefectCode.Text;
                uc.lblNGState.Text = this.lblNGState.Text;
                uc.Size = new Size(300, 300);

                using (var form = new FormHoleImage(uc.pbHoleImage))
                {
                    flagImgActivated = true;
                    form.ShowDialog();
                    if(form.DialogResult == DialogResult.OK || form.DialogResult == DialogResult.Cancel)
                    {
                        flagImgActivated = false;
                    }
                }
            }
        }
    }
}