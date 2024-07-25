using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace AKC.VMS.UICustom
{
    public class MenuColorTable : ProfessionalColorTable
    {
        //Fields
        private Color backColorDropDown;
        private Color leftColumnColor;
        private Color borderColor;
        private Color menuItemSelectedColor;

        //Constructor
        public MenuColorTable(Theme theme)
        {
            backColorDropDown = BaseColor.BackGroundDropDownColor(theme);
            leftColumnColor = backColorDropDown;
            borderColor = BaseColor.BorderColor(theme);
            menuItemSelectedColor = BaseColor.BackGroundSelectedItemColor(theme);
        }

        //Overrides
        public override Color ToolStripDropDownBackground => backColorDropDown;
        public override Color MenuBorder => borderColor;
        public override Color MenuItemBorder => borderColor;
        public override Color MenuItemSelected => menuItemSelectedColor;
        public override Color MenuItemSelectedGradientBegin => backColorDropDown;
        public override Color MenuItemSelectedGradientEnd => backColorDropDown;
        public override Color MenuItemPressedGradientBegin => backColorDropDown;
        public override Color MenuItemPressedGradientEnd => backColorDropDown;

        public override Color CheckSelectedBackground => menuItemSelectedColor;
        public override Color CheckBackground => backColorDropDown;
        public override Color CheckPressedBackground => menuItemSelectedColor;

        public override Color ImageMarginGradientBegin => leftColumnColor;
        public override Color ImageMarginGradientMiddle => leftColumnColor;
        public override Color ImageMarginGradientEnd => leftColumnColor;


        public override Color ButtonSelectedGradientBegin => backColorDropDown;
        public override Color ButtonSelectedGradientEnd => backColorDropDown;
        public override Color ButtonSelectedBorder => borderColor;
        public override Color ButtonCheckedGradientBegin => menuItemSelectedColor;
        public override Color ButtonCheckedGradientEnd => menuItemSelectedColor;
        public override Color ButtonPressedGradientBegin => borderColor;
        public override Color ButtonPressedGradientEnd => menuItemSelectedColor;

    }
}
