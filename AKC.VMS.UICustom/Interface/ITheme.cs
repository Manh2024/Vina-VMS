using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.UICustom
{
    public interface ITheme : IIcon
    {
        Theme Theme { get; set; }
        bool IsUseThemeColor { get; set; }
    }
}
