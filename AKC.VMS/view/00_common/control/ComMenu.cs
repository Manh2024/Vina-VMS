using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.common.control
{
    public partial class ComMenu : MenuStrip
    {
        public ComMenu()
        {
            Application.EnableVisualStyles();
            this.Renderer = new ToolStripProfessionalRenderer(new CustomProfessionalColorTable());
        }
    }

    class CustomProfessionalColorTable : ProfessionalColorTable
    {
        Color mainBackColor = Color.FromArgb(42, 45, 53);
        Color mainSelectBackColor = Color.FromArgb(82, 98, 119);
        Color mainBorderColor = Color.FromArgb(58, 60, 68);

        //public override Color OverflowButtonGradientBegin => mainBackColor;
        //public override Color OverflowButtonGradientMiddle => mainBackColor;
        //public override Color OverflowButtonGradientEnd => mainBackColor;

        public override Color ImageMarginGradientBegin => mainBackColor;

        public override Color ImageMarginGradientMiddle => mainBackColor;

        public override Color ImageMarginGradientEnd => mainBackColor;

        public override Color MenuStripGradientBegin => mainBackColor;

        public override Color MenuStripGradientEnd => mainBackColor;

        public override Color ToolStripGradientBegin => mainBackColor;

        public override Color ToolStripGradientMiddle => mainBackColor;

        public override Color ToolStripGradientEnd => mainBackColor;

        public override Color ToolStripDropDownBackground => mainBackColor;
        //border
        public override Color MenuItemBorder => mainBorderColor;
        public override Color MenuBorder => mainBorderColor;
        public override Color ToolStripBorder => mainBorderColor;


        //----------------------------------------------------- Select Color

        public override Color MenuItemSelectedGradientBegin => mainSelectBackColor;
        public override Color MenuItemSelectedGradientEnd => mainSelectBackColor;

        public override Color MenuItemPressedGradientBegin => mainSelectBackColor;

        public override Color MenuItemPressedGradientMiddle => mainSelectBackColor;
        public override Color MenuItemPressedGradientEnd => mainSelectBackColor;

        public override Color ButtonSelectedGradientBegin => mainSelectBackColor;
        public override Color ButtonSelectedGradientEnd => mainSelectBackColor;

        public override Color ButtonPressedGradientBegin => mainSelectBackColor;
        public override Color ButtonPressedGradientEnd => mainSelectBackColor;

        public override Color MenuItemSelected => mainSelectBackColor;

        public override Color ButtonPressedBorder => mainBorderColor;


    }
}
