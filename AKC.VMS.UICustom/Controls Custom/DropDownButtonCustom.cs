using FontAwesome.Sharp;
using System.ComponentModel;
using System.Drawing;

namespace AKC.VMS.UICustom
{
    [ToolboxItem(true)]
    [DesignTimeVisible(true)]
    public class DropDownButtonCustom : IconDropDownButton, IIcon
    {
        private bool autoIconColor = true;
        public DropDownButtonCustom() :base()
        {
            this.IconColor = Color.Turquoise;
        }

        public bool AutoIconColor { get => autoIconColor; set => autoIconColor = value; }
    }
}
