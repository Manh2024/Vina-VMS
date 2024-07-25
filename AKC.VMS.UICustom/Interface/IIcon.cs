using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.UICustom
{
    public interface IIcon
    {
        Color IconColor { get; set; }
        int IconSize { get; set; }
        bool AutoIconColor {get; set;}
    }
}
