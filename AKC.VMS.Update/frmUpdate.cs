using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.Update
{
    public partial class frmUpdate : Form
    {
        string repositoryOwner = "akc-vina";
        string repositorySlug = "vms_update";
        string branch = "main";
        string zipName;
        string updateFileName = "version.txt";
        string progUpdateName = "AKC.VMS";
        public frmUpdate()
        {
            zipName = branch + ".zip";

            if (!CheckUpdate()) Environment.Exit(0);
            InitializeComponent();
        }
        private bool CheckUpdate()
        {
            bool updateAvaiable = true;
            string curVersion = "";
            if (File.Exists(updateFileName))
            {
                curVersion = File.ReadAllText(updateFileName).Trim();
            }
            try
            {
                string url = $"https://api.bitbucket.org/2.0/repositories/{repositoryOwner}/{repositorySlug}/src/{branch}/{updateFileName}";
                using (WebClient wClient = new WebClient())
                {
                    using (Stream stream = new MemoryStream(wClient.DownloadData(url)))
                    {
                        using (StreamReader reader = new StreamReader(stream))
                        {
                            string version = reader.ReadToEnd().Trim();
                            if (version == curVersion)
                            {
                                updateAvaiable = false;
                            }
                        }
                    }

                }
            }
            catch
            {
                updateAvaiable = false;
            }
            return updateAvaiable;
        }
        private void CopyAll(string srcFolder, string destFolder, bool overwrite)
        {
            Directory.CreateDirectory(destFolder);
            var files = Directory.GetFiles(srcFolder);
            int count = 0;
            foreach (var file in files)
            {
                string fileName = Path.GetFileName(file);
                try
                {
                    File.Copy(file, Path.Combine(destFolder, fileName), overwrite);
                    count++;
                    //progressBar1.Invoke(new Action(() => { progressBar1.Value = count * 100 / files.Length; }));

                    progressBar1.Value = count * 100 / files.Length;
                }
                catch
                { }
            }
            var subDirs = Directory.GetDirectories(srcFolder);
            foreach (var subDir in subDirs)
            {
                string dirName = Path.GetFileNameWithoutExtension(subDir);
                CopyAll(subDir, Path.Combine(destFolder, dirName), overwrite);
            }
        }
        private void WebClient_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            this.progressBar1.Value = e.ProgressPercentage;
            lbInfo.Text = $"Downloading ({e.BytesReceived / 1024}KB / {e.TotalBytesToReceive / 1024}KB)";
        }
        private void WClient_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
        {
            lbInfo.Text = "Installing...";
            try
            {
                foreach (var process in Process.GetProcessesByName(progUpdateName))
                {
                    process.Kill();
                }
                //Install Update
                string extractPath = Directory.GetCurrentDirectory() + "\\temp";
                if (Directory.Exists(extractPath))
                    Directory.Delete(extractPath, true);

                ZipFile.ExtractToDirectory(zipName, extractPath);
                File.Delete(zipName);

                var dir = Directory.GetDirectories(extractPath)[0];
                CopyAll(dir, Directory.GetCurrentDirectory(), true);
                lbInfo.Text = "Completed!";
                if (Directory.Exists(extractPath))
                    Directory.Delete(extractPath, true);

                MessageBox.Show("Update successful!", "Update Information");
                Process.Start(progUpdateName + ".exe");
            } 
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace, "Update fail!");
            }
            this.Close();
        }
        private void btnDownloadAndInstall_Click(object sender, EventArgs e)
        {
            btnDownloadAndInstall.Enabled = false;
            btnCancel.Enabled = false;
            lbInfo.Text = "Downloading...";
            //Download update
            try
            {
                string downloadUrl = $"https://bitbucket.org/{repositoryOwner}/{repositorySlug}/get/{zipName}";

                using (WebClient wClient = new WebClient())
                {
                    wClient.DownloadProgressChanged += WebClient_DownloadProgressChanged;
                    wClient.DownloadFileCompleted += WClient_DownloadFileCompleted;
                    wClient.DownloadFileAsync(new Uri(downloadUrl), zipName);
                }
            }
            catch
            {
            }
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
