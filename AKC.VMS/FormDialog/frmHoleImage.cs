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
        Image HoleImage { get; set; }
        public Image Image
        {
            get => Image;
            set
            {
                HoleImage = value;
                imageRect = new RectangleF(Point.Empty, pbHoleImage.Size);
                pbHoleImage.Invalidate();
            }
        }
        public new string Text
        {
            get => label1.Text; 
            set => label1.Text = value;
        }
        public frmHoleImage()
        {
            InitializeComponent();
            AllowMoveFormByControl(new Control[] { panelHeader, label1, pictureBox1 }, FormBorderStyle.FixedSingle);
            pbHoleImage.SizeMode = PictureBoxSizeMode.Zoom;

            pbHoleImage.Paint += pbHoleImage_Paint;
            pbHoleImage.MouseWheel += pbHoleImage_MouseWheel;
            pbHoleImage.MouseMove += pbHoleImage_MouseMove;
            pbHoleImage.MouseDown += pbHoleImage_MouseDown;
            pbHoleImage.MouseUp += pbHoleImage_MouseUp;
        }

        #region Drawing Methods
        readonly float zoomFactorMin = 1f;
        readonly float zoomFactorMax = 50.0f;
        private float zoomFactor = 1.0f;
        private float zoomStep = 0.3f;
        private RectangleF imageRect = RectangleF.Empty;
        private PointF imageLocation = PointF.Empty;
        private PointF mouseLocation = PointF.Empty;

        private void pbHoleImage_Paint(object sender, PaintEventArgs e)
        {
            var drawingRect = GetDrawingImageRect(imageRect);
            if (drawingRect.X > 0) drawingRect.X = 0;
            if (drawingRect.Y > 0) drawingRect.Y = 0;
            if (drawingRect.X < imageRect.Width - drawingRect.Width)
                drawingRect.X = imageRect.Width - drawingRect.Width;
            if (drawingRect.Y < imageRect.Width - drawingRect.Width)
                drawingRect.Y = imageRect.Width - drawingRect.Width;
            e.Graphics.DrawImage(HoleImage, drawingRect);
        }
        private void pbHoleImage_MouseWheel(object sender, MouseEventArgs e)
        {
            mouseLocation = e.Location;
            float zoomCurrent = zoomFactor;
            zoomFactor += e.Delta > 0 ? zoomStep : -zoomStep;
            if (zoomFactor < zoomFactorMin) zoomFactor = zoomFactorMin;
            if (zoomFactor > zoomFactorMax) zoomFactor = zoomFactorMax;
            imageRect = OffsetScaledRectangleOnMousePosition(imageRect, zoomCurrent, e.Location);
            if (zoomFactor == zoomFactorMin)
            {
                imageRect.X = 0;
                imageRect.Y = 0;
            }
            pbHoleImage.Invalidate();
        }

        private void pbHoleImage_MouseUp(object sender, MouseEventArgs e)
        {
            pbHoleImage.Cursor = Cursors.Default;
        }

        private void pbHoleImage_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            mouseLocation = e.Location;
            imageLocation = imageRect.Location;
            pbHoleImage.Cursor = Cursors.NoMove2D;
        }

        private void pbHoleImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            imageRect.Location =
                new PointF(imageLocation.X + (e.Location.X - mouseLocation.X),
                           imageLocation.Y + (e.Location.Y - mouseLocation.Y));
            pbHoleImage.Invalidate();
        }

        public RectangleF GetScaledRect(RectangleF rect, float scaleFactor) =>
            new RectangleF(rect.Location,
            new SizeF(rect.Width * scaleFactor, rect.Height * scaleFactor));

        public RectangleF GetDrawingImageRect(RectangleF rect) =>
            GetScaledRect(rect, zoomFactor);

        public RectangleF OffsetScaledRectangleOnMousePosition(RectangleF rect, float currentZoom, PointF mousePosition)
        {
            var currentRect = GetScaledRect(imageRect, currentZoom);
            if (!currentRect.Contains(mousePosition)) return rect;

            float scaleRatio = currentRect.Width / GetScaledRect(rect, zoomFactor).Width;

            PointF mouseOffset = new PointF(mousePosition.X - rect.X, mousePosition.Y - rect.Y);
            PointF scaledOffset = new PointF(mouseOffset.X / scaleRatio, mouseOffset.Y / scaleRatio);
            PointF position = new PointF(rect.X - (scaledOffset.X - mouseOffset.X), 
                                         rect.Y - (scaledOffset.Y - mouseOffset.Y));
            rect.Location = position;
            return rect;
        }
        #endregion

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

        private void btnDownloadImg_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.FileName = Text.Replace(':', '_');
            saveFileDialog.Title = "Save Hole Image";
            saveFileDialog.Filter = 
                                    "BMP (*.bmp)|*.bmp|" +
                                    "PNG (*.png)|*.png|" +
                                    "JPG (*.jpg)|*.jpg|" +
                                    "All files (*.*)|*.*";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                HoleImage.Save(saveFileDialog.FileName);
                MessageBox.Show("Save Image Success");
            }
        }
    }
}
