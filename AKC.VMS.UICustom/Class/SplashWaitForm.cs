using AKC.VMS.UICustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

public static class SplashWaitForm
{
    static WaitForm wait = new WaitForm();
    static Thread loadthread = new Thread(new ThreadStart(LoadingProcess));

    public static void Show()
    {
        if (!loadthread.IsAlive)
        {
            loadthread = new Thread(new ThreadStart(LoadingProcess));
            loadthread.Start();
        }
    }
    public static void Close()
    {
        if (wait.InvokeRequired) wait.Invoke((MethodInvoker)delegate { wait.Hide(); });
        else wait.Hide();
    }
    private static void LoadingProcess()
    {
        wait.ShowDialog();
    }
}
