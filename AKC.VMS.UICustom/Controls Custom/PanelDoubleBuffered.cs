using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.UICustom
{ 
    public class PanelDoubleBuffered: Panel
    {
        public PanelDoubleBuffered() 
        {
            DoubleBuffered = true;
        }
    }
}
