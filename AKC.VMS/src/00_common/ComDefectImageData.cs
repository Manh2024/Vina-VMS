using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using AKC.VMS.CommonData;

namespace AKC.VMS
{
    public class ComDefectImageData
    {
        private int _imageNo;
        public int imageNo
        {
            get { return _imageNo; }
            set { _imageNo = value; }
        }

        public HoleImageHistory m_RawData = new HoleImageHistory();
        Mat m_ImgDefect = new Mat();
        Color m_ColorDefect = Color.Gray;
        int m_nHoleIndex = -1;

        public bool GetImage()
        {
            if (!File.Exists(m_RawData.imagePath))
            {
                MessageBox.Show(m_RawData.imagePath + "경로에 이미지가 존재하지 않습니다.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            m_ImgDefect = new Mat(m_RawData.imagePath);

            return true;
        }

        public void SetImage(Mat Img)
        {
            m_ImgDefect = Img.Clone();
        }

        public void setHoleImageHistory(HoleImageHistory param, Color color)
        {
            m_RawData = param;
            m_ColorDefect = color;
        }

        public HoleImageHistory getHoleImageHistory()
        {
            return m_RawData;
        }

        public Mat GetDefectImage()
        {
            return m_ImgDefect;
        }

        public Color GetDefectColor()
        {
            return m_ColorDefect;
        }
    }
}
