using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.common.layout
{
    public partial class ComOverlayDialog : Form
    {
        public ComOverlayDialog(Form parent, double opacity)
        {
            FormBorderStyle = FormBorderStyle.None;

            // 불투명 색상
            BackColor = Color.Black;

            // 불투명 정도, 0에 가까울수록 투명
            Opacity = opacity;

            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Size = parent.ClientSize;
            Location = parent.PointToScreen(Point.Empty);
        }
    }
}
