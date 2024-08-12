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
    static WaitForm wait;
    static Thread loadthread;

    public static void Show()
    {
        loadthread = new Thread(new ThreadStart(LoadingProcess));
        loadthread.Start();
    }
    public static void Close()
    {
        if (wait != null)
        {
            if (wait.InvokeRequired) wait.Invoke((MethodInvoker)delegate { wait.Close(); });
            else wait.Close();
        }
    }
    private static void LoadingProcess()
    {
        if (wait is null) 
            wait = new WaitForm();
        if (!wait.Visible)
            wait.ShowDialog();
    }
}
