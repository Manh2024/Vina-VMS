using FontAwesome.Sharp;
using System.ComponentModel;
using System.Drawing;

namespace AKC.VMS.UICustom
{
    [ToolboxItem(true)]
    [DesignTimeVisible(true)]
    public class ToolStripButtonCustom : IconToolStripButton, IIcon
    {
        private bool autoIconColor = true;
        public ToolStripButtonCustom() : base() 
        {
            this.IconColor = Color.Turquoise;
        }
        public bool AutoIconColor { get => autoIconColor; set => autoIconColor = value; }
    }
}
