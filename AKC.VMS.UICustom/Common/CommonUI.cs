using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.UICustom
{
    public class CommonUI
    {
        public static Theme CurrentTheme { get; set; }
    }
    public enum Theme
    {
        Dark = 0,
        Light = 1,
    }
}
