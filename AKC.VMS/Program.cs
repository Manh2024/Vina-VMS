using AKC.CommonTools;
using AKC.VMS.CommonData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace AKC.VMS
{
    static class Program
    {
        /// <summary> 해당 응용 프로그램의 주 진입점입니다. </summary>
        [STAThread]
        static void Main()
         {
            bool bNew;
            using (Mutex mutex = new Mutex(true, Application.ProductName, out bNew))
            {
                if (bNew)
                {
                    var sqlServerIni = ComIniFileUtils.LoadFile(@"SqlServer.ini");
                    string userId = sqlServerIni.GetParamString("Connect", "UserId");
                    string password = sqlServerIni.GetParamString("Connect", "Password");

                    string dataSource = sqlServerIni.GetParamString("Connect", "DataSource");
                    string initialCatalog = sqlServerIni.GetParamString("Connect", "InitialCatalog");
                    string connectionString = "Data Source=" + dataSource + @";Initial Catalog=" +initialCatalog + @";User Id=" + userId + @";Password=" + password;// + ";TRUSTED_CONNECTION = TRUE";
                    ComGlobal.connectionString = connectionString;

                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new FormClassificationManual());
                    mutex.ReleaseMutex();
                }
                else
                {
                    MessageBox.Show("System is already running.");
                    Application.Exit();
                }
            }
        }
    }
}
