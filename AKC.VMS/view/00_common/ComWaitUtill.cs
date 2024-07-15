using AKC.VMS.common.layout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.common
{
    public class ComWaitUtill
    {
        ComWaitForm wait;
        Thread loadThread;

        public void Show(Form parent)
        {
            loadThread = new Thread(new ParameterizedThreadStart(LoadingProc));
            loadThread.Start(parent);
        }

        public void Close()
        {
            if (wait != null)
            {
                wait.BeginInvoke(new System.Threading.ThreadStart(wait.CloseWaitForm));
                wait = null;
                loadThread = null;
            }
        }

        private void LoadingProc(object parentObj)
        {
            Form parent = parentObj as Form;
            wait = new ComWaitForm(parent);
            wait.ShowDialog();
        }

    }
}
