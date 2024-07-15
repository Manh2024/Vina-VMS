using System.Windows.Forms;
using AKC.VMS.CommonData;

namespace AKC.VMS
{
    public partial class FormHoleImage : Form
    {
        public FormHoleImage(PictureBox pb)
        {
            InitializeComponent();

            this.Controls.Add(pb);
            pb.Dock = DockStyle.Fill;
        }
    }
}
