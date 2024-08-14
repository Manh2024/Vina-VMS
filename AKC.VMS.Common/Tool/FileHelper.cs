using AKC.VMS.Common.DataBase;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace AKC.VMS.Common.Tool
{
    public static class FileHelper
    {
        public static StreamReader Read(string path)
        {
            return new StreamReader(path);
        }
        public static string[] ReadAllLines(string path, bool isCompressed = false)
        {
            if (isCompressed)
            {
                return Decompress(File.ReadAllText(path));
            }
            return File.ReadAllLines(path);
        }
        public static StreamWriter Write(string path)
        {
            return new StreamWriter(path);
        }
        public static void WriteResultClassification(DataTable dataTable, string fileName)
        {
            try
            {
                
                using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
                {
                    // Ghi tiêu đề các cột vào file CSV
                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {
                        sw.Write(dataTable.Columns[i]);
                        if (i < dataTable.Columns.Count - 1)
                        {
                            sw.Write(";");
                        }
                    }
                    sw.Write(sw.NewLine);

                    // Ghi dữ liệu từng hàng vào file CSV
                    foreach (DataRow row in dataTable.Rows)
                    {
                        for (int i = 0; i < dataTable.Columns.Count; i++)
                        {
                            sw.Write(row[i].ToString());
                            if (i < dataTable.Columns.Count - 1)
                            {
                                sw.Write(";");
                            }
                        }
                        sw.Write(sw.NewLine);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Write file err: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }
        public static void WriteClassificationFile(DataTable dataTable, DataTable defectcode, string fileName)//lưu số lượng hole theo mã lỗi
        {
            var groupedData = dataTable.AsEnumerable()
                .GroupBy(row => row.ItemArray[3])
                .OrderBy(grp => grp.Count())
                .ToDictionary(
                             grp => $"{grp.Key.ToString()}.{grp.Count()}", 
                             grp => grp.First().ItemArray[3].ToString()
                );           
            try
            {
                using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
                {
                    for (int i = 0; i < defectcode.Rows.Count; i++)
                    {
                        foreach (var dic in groupedData)
                        {
                            var sub_dic=dic.Key.Split('.');
                            if (defectcode.Rows[i].ItemArray[0].ToString() == dic.Value)
                            {
                                sw.Write(defectcode.Rows[i].ItemArray[1].ToString()+","+ defectcode.Rows[i].ItemArray[2].ToString() + "," + sub_dic[1]);
                                sw.Write(sw.NewLine);
                            }                            
                        }
                        if (i == defectcode.Rows.Count - 1) sw.Write("Total,," + dataTable.Rows.Count.ToString());
                    }
                  
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Write file err: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }
        public static int Tcntunit;
        public static int Tcntstrip;
        public static void WriteITSFile (ParamsValue curparam,DataTable dataTable, DataTable defectcode, string fileName,List<string> stripNumber,string state)
        {
            //chỉ lấy số lượng hole là defect trong bảng phân loại
            DataTable dataDefect = dataTable.Clone();           

            for (int k = 0; k < dataTable.Rows.Count; k++)
            {
                for (int h = 0; h < defectcode.Rows.Count; h++)
                {
                    if ((dataTable.Rows[k].ItemArray[3].ToString() == defectcode.Rows[h].ItemArray[0].ToString()) && (defectcode.Rows[h].ItemArray[5].ToString() =="10"))
                    {
                        dataDefect.Rows.Add(dataTable.Rows[k].ItemArray);
                    }
                }
            }
            var groupedData = dataDefect.AsEnumerable()
                .GroupBy(row =>  new { column13=row.ItemArray[13].ToString(),column14= row.ItemArray[14].ToString() })
                .OrderBy(grp =>grp.First().ItemArray[13].ToString()) // Sắp xếp theo giá trị của cột 13
                .ThenBy(grp => grp.First().ItemArray[14].ToString())
                .ToDictionary(
                             grp => $"{grp.Key.column13}.{grp.Key.column14}",
                             grp => grp.ToList()
                );            
            try
            {
                using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
                {
                    sw.Write(dataDefect.Rows.Count.ToString() + "," + curparam.LotID + "," + curparam.PanelNo);
                    sw.Write(sw.NewLine);
                    for (int i = 0; i < stripNumber.Count; i++)
                    {
                        string count = "0";
                        foreach (var dic in groupedData)
                        {
                            if (dic.Key.ToString() == stripNumber[i].ToString()) count=dic.Value.Count.ToString();
                        }
                        sw.Write(count + "," + curparam.LotID + "," + curparam.PanelNo + "," + state + "," + (char)(i + 65));
                        sw.Write(sw.NewLine);

                        foreach (var dic in groupedData) 
                        {                           
                            if (dic.Key.ToString() == stripNumber[i].ToString())
                            {
                                for(int j = 0; j < dic.Value.Count; j++)
                                {
                                    var defectName = DbMethod.GetDefectName(dic.Value[j].ItemArray[3].ToString());
                                    sw.Write(curparam.LotID + "," + curparam.PanelNo + "," + state + "," + (char)(i + 65) + "," + dic.Value[j].ItemArray[15] + "," + dic.Value[j].ItemArray[16] + "," + defectName.Rows[0].ItemArray[1] + "," + (float.Parse(dic.Value[j].ItemArray[0].ToString()) / 1000).ToString() + "," + (float.Parse(dic.Value[j].ItemArray[1].ToString()) / 1000).ToString());
                                    sw.Write(sw.NewLine);
                                }
                            }
                        }                        
                        sw.Write( curparam.LotID + "," + curparam.PanelNo + "," + state + "," + (char)(i + 65)+","+ "EOS");
                        sw.Write(sw.NewLine);
                    }                   
                    sw.Write(curparam.LotID + "," + curparam.PanelNo + "," + state + "," + "EOP");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Write file err: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }
        public static void WriteResultClass(ParamsValue curparam, DataTable dataDefect, DataTable defectcode, string fileName, List<string> stripNumber,List<string> unitNumber, string state)
        {
            

            var groupedDataStrip = dataDefect.AsEnumerable()
               .GroupBy(row => new { column13 = row.ItemArray[13].ToString(), column14 = row.ItemArray[14].ToString() })
               .OrderBy(grp => grp.First().ItemArray[13].ToString()) // Sắp xếp theo giá trị của cột 13
               .ThenBy(grp => grp.First().ItemArray[14].ToString())
               .ToDictionary(
                            grp => $"{grp.Key.column13}.{grp.Key.column14}",
                            grp => grp.ToList()

               );
            Tcntstrip=groupedDataStrip.Count;
            Tcntunit = 0;
            foreach (var sub in groupedDataStrip)
            {
                var groupedDataUnit = sub.Value.AsEnumerable()
               .GroupBy(row => new { column15 = row.ItemArray[15].ToString(), column16 = row.ItemArray[16].ToString() })
               .OrderBy(grp => grp.First().ItemArray[15].ToString()) // Sắp xếp theo giá trị của cột 13
               .ThenBy(grp => grp.First().ItemArray[16].ToString())
               .ToDictionary(
                            grp => $"{grp.Key.column15}.{grp.Key.column16}",
                            grp => grp.ToList()
               );
                Tcntunit = Tcntunit + groupedDataUnit.Count();
            }
            
            try
            {
                using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
                {
                    double Unit_percentage = (double)(Tcntunit * 100) / (unitNumber.Count * stripNumber.Count);
                    double Unit_result = 100 - Unit_percentage;
                    double Unit_roundedResult = Math.Round(Unit_result, 2);

                    double Strip_percentage = (double)(groupedDataStrip.Count * 100) / (stripNumber.Count * stripNumber.Count);
                    double Strip_result = 100 - Strip_percentage;
                    double Strip_roundedResult = Math.Round(Strip_result, 2); 

                    sw.Write(curparam.PanelNo);
                    sw.Write(sw.NewLine);
                    sw.Write((unitNumber.Count*stripNumber.Count).ToString());
                    sw.Write(sw.NewLine);
                    sw.Write(Tcntunit.ToString());
                    sw.Write(sw.NewLine);
                    
                    sw.Write(Unit_roundedResult.ToString() + "%");
                    sw.Write(sw.NewLine);
                    sw.Write(stripNumber.Count.ToString());
                    sw.Write(sw.NewLine);
                    sw.Write(groupedDataStrip.Count.ToString());
                    sw.Write(sw.NewLine);
                    sw.Write(Strip_roundedResult.ToString() + "%");
                    sw.Write(sw.NewLine);                   
                    sw.Write("0");
                    sw.Write(sw.NewLine);
                    sw.Write(curparam.LotID);
                    sw.Write(sw.NewLine);
                    sw.Write(curparam.Tool);
                    sw.Write(sw.NewLine);
                    sw.Write(curparam.JobID);
                    sw.Write(sw.NewLine);
                    sw.Write(curparam.RecipeID);
                    sw.Write(sw.NewLine);
                    sw.Write(curparam.TopLayer);
                    sw.Write(sw.NewLine);
                    sw.Write(curparam.BottomLayer);
                    sw.Write(sw.NewLine);
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Write file err: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }
        public static void WriteReportFile(ParamsValue curparam,DataTable Defected,DataTable dataClassificated, DataTable defectcode, string fileName, List<string> stripNumber, List<string> unitNumber,string unitmaxX,string unitmaxY,bool Istop)
        {
            var Output_1 = new Dictionary<string, Dictionary<string, List<DataRow>>>();
            var Output = new Dictionary<string, Dictionary<string, Dictionary<string, List<DataRow>>>>();
            int cntunit = 0;
            int cntStrip = 0;
            var groupedData = dataClassificated.AsEnumerable()
                .GroupBy(row => row.ItemArray[3])
                .OrderBy(grp => grp.Count())
                .ToDictionary(
                             grp => $"{ grp.Count()}.{grp.First().ItemArray[3].ToString()}",
                             grp => grp.ToList()
                );
               foreach(var sub in groupedData)
               {
                        var gx = sub.Value.AsEnumerable()
                       .GroupBy(row => new { column13 = row.ItemArray[13].ToString(), column14 = row.ItemArray[14].ToString() })
                       .OrderBy(grp => grp.First().ItemArray[13].ToString()) 
                       .ThenBy(grp => grp.First().ItemArray[14].ToString())
                       .ToDictionary(
                                    grp => $"{grp.Key.column13}.{grp.Key.column14}",
                                    grp => grp.ToList()
                       );
                 Output_1.Add(sub.Key, gx);
               }
                foreach(var sub in Output_1)
                {
                var temp = new Dictionary<string, Dictionary<string, List<DataRow>>>();
                foreach (var element in sub.Value)// theo unit
                {
                        var groupDefect = element.Value.AsEnumerable()
                         .GroupBy(row => new { column15 = row.ItemArray[15].ToString(), column16 = row.ItemArray[16].ToString() })
                         .OrderBy(grp => grp.First().ItemArray[15].ToString())
                         .ThenBy(grp => grp.First().ItemArray[16].ToString())
                         .ToDictionary(
                                      grp => $"{grp.Key.column15}.{grp.Key.column16}",
                                      grp => grp.ToList()
                         );
                        
                        temp.Add(element.Key, groupDefect);                                           
                }
                          Output.Add(sub.Key, temp);
            }
            
            try
            {
                using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
                {
                    sw.Write(curparam.Tool);
                    sw.Write(sw.NewLine);
                    sw.Write(curparam.LotID);
                    sw.Write(sw.NewLine);
                    sw.Write(curparam.PanelNo);
                    sw.Write(sw.NewLine);
                    sw.Write("Total PCS, "+ dataClassificated.Rows.Count.ToString());
                    sw.Write(sw.NewLine);
                    sw.Write("Scrapped Unit,"+Tcntunit.ToString() );                   
                    sw.Write(sw.NewLine);
                    sw.Write("Scrapped Strip,"+Tcntstrip.ToString());
                    sw.Write(sw.NewLine);
                    sw.Write("Scrapped Panel,0");                    
                    sw.Write(sw.NewLine);
                    sw.Write("No,Defect,E Code," + curparam.TopLayer + ",,," + curparam.BottomLayer + ",,,Total");
                    sw.Write(sw.NewLine);
                    sw.Write(",,,PCS,STRIP,PNL,PCS,STRIP,PNL,");
                    sw.Write(sw.NewLine);
                    for(int i=0; i < Output.Count; i++)
                    {
                        cntunit = 0;
                        cntStrip = 0;
                        var defect = Output.ElementAt(i).Key.Split('.');
                        var getdefect = DbMethod.GetDefectName(defect[1]);
                        
                      foreach(var sub1 in Output.ElementAt(i).Value)
                      {
                       cntunit = cntunit + sub1.Value.Count;                               
                      }                                          
                        if (Istop)
                        {
                            sw.Write(i.ToString() + "," + getdefect.Rows[0].ItemArray[1].ToString() + "," + getdefect.Rows[0].ItemArray[2].ToString() + "," + cntunit.ToString() + "," + Output.ElementAt(i).Value.Count.ToString() + ",0,0,0,0," + defect[0].ToString());
                            sw.Write(sw.NewLine);
                        }
                        else
                        {
                            sw.Write(i.ToString() + "," + getdefect.Rows[0].ItemArray[1].ToString() + "," + getdefect.Rows[0].ItemArray[2].ToString() + ",0,0,0," + cntunit.ToString() + "," + Output.ElementAt(i).Value.Count.ToString() + ",0," + defect[0].ToString());
                            sw.Write(sw.NewLine);
                        }                                             
                    }
                }
            }
            catch (Exception ex)
            {
               MessageBox.Show("Write file err: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }
        public static DataTable ReadResultClassification(string path)
        {
            var colsName = CommonData.ColsNameTable.TbHoleList;
            DataTable dt = CommonMethod.GetTableFromColumnNameClass(colsName);
            try
            {
                string line;
                using (var sr = Read(path))
                {
                    string[] headers = sr.ReadLine().Split(';');
                    if (headers.Length != dt.Columns.Count)
                    {
                        MessageBox.Show("Check columns count result file: " + path, "Error!");
                        return dt;
                    }
                    while ((line = sr.ReadLine()) != null)
                    {
                        var splLine = line.Split(';');
                        var r = dt.Rows.Add(splLine);
                        r[colsName.Selected] = "false";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Open file Error: " + ex.Message, "Error!");
            }
            return dt;
        }

        public static DataTable ReadInspFileToTable(string[] pathInsp, string pathResult)
        {
            var colsName = CommonData.ColsNameTable.TbHoleList;
            DataTable dt = CommonMethod.GetTableFromColumnNameClass(colsName);
            dt.Columns[colsName.StripArray_X].DataType = typeof(int);
            dt.Columns[colsName.StripArray_Y].DataType = typeof(int);
            dt.Columns[colsName.UnitArray_X].DataType = typeof(int);
            dt.Columns[colsName.UnitArray_Y].DataType = typeof(int);

            DataTable[] dts = new DataTable[pathInsp.Length];
            //index of column in file insp
            byte ID = 0;
            byte DX = 4;
            byte DY = 5;
            byte TopSize = 12;
            byte Ratio = 13;
            byte BottomSize = 14;
            byte Area = 15;
            byte TopSizeR = 16;
            byte RatioR = 17;
            byte BottomSizeR = 18;
            byte AreaR = 19;
            byte Result = 20;
            byte StripX = 21;
            byte StripY = 22;
            byte UnitX = 23;
            byte UnitY = 24;


            Parallel.For(0, pathInsp.Length, (i) =>
            {
                string pathFile = pathInsp[i];
                dts[i] = dt.Clone();
                if (File.Exists(pathFile))
                {
                    try
                    {
                        bool isLockFile = IsFileLocked(pathFile);
                        if (isLockFile)
                        {
                            var pathTemp = Path.GetTempFileName();
                            File.Copy(pathFile, pathTemp, true);
                            pathFile = pathTemp;
                        }

                        var lines = ReadAllLines(pathFile, true);
                        for (int j = 1; j < lines.Length; j++)
                        {
                            var line = lines[j];
                            var splLine = line.Split(',');
                            //if (splLine.Length > UnitY 
                            //    && (splLine[BottomSizeR] == "NG"
                            //        || splLine[RatioR] == "NG"
                            //        || splLine[TopSizeR] == "NG"
                            //        || splLine[AreaR] == "NG"))
                            if (splLine.Length > UnitY
                                && splLine[Result] == "NG")
                            {
                                var r = dts[i].Rows.Add();
                                r[colsName.HoleID] = splLine[ID];
                                r[colsName.PosX] = splLine[DX];
                                r[colsName.PosY] = splLine[DY];
                                r[colsName.TopSize] = splLine[TopSize];
                                r[colsName.RatioCircle] = splLine[Ratio];
                                r[colsName.BottomSize] = splLine[BottomSize];
                                r[colsName.AreaHole] = splLine[Area];
                                r[colsName.TopSizeResult] = splLine[TopSizeR];
                                r[colsName.RatioResult] = splLine[RatioR];
                                r[colsName.BottomSizeResult] = splLine[BottomSizeR];
                                r[colsName.AreaResult] = splLine[AreaR];
                                r[colsName.StripArray_X] = splLine[StripX].ToInt();
                                r[colsName.StripArray_Y] = splLine[StripY].ToInt();
                                r[colsName.UnitArray_X] = splLine[UnitX].ToInt();
                                r[colsName.UnitArray_Y] = splLine[UnitY].ToInt();
                            }
                        }
                        if (isLockFile)
                        {
                            File.Delete(pathFile);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message + "\r\n" + ex.StackTrace, "Read file insp err!");
                    }
                }
            });
            foreach (var d in dts)
            {
                dt.Merge(d);
                d.Clear();
                d.Dispose();
            }
            DataView dv = dt.DefaultView;
            dv.Sort = $"{colsName.StripArray_X},{colsName.StripArray_Y},{colsName.UnitArray_X},{colsName.UnitArray_Y},{colsName.HoleID}";
            dt = dv.ToTable();

            WriteResultClassification(dt, pathResult);
            return dt;
        }
        public static Dictionary<string, Bitmap> GetHoleImages(string[] pathFiles)
        {
            //Stopwatch aa = Stopwatch.StartNew();
            var dicHoleImages = new Dictionary<string, Bitmap>();
            if (pathFiles.Length == 0) return dicHoleImages;

            Parallel.For(0, pathFiles.Length, (i) =>
            {
                string pathFile = pathFiles[i];
                try
                {
                    bool isCompressed = false;
                    if (File.Exists(pathFile + ".image"))
                    {
                        pathFile += ".image";
                    }
                    else if (File.Exists(pathFile + ".cimage"))
                    {
                        pathFile += ".cimage";
                        isCompressed = true;
                    }
                    if (File.Exists(pathFile))
                    {
                        bool isLockFile = IsFileLocked(pathFile);
                        if (isLockFile)
                        {
                            var pathTemp = Path.GetTempFileName();
                            File.Copy(pathFile, pathTemp, true);
                            pathFile = pathTemp;
                        }
                        using (FileStream fs = new FileStream(pathFile, FileMode.OpenOrCreate))
                        {
                            MemoryStream ms = new MemoryStream();

                            fs.CopyTo(ms);
                            ms.Seek(0, SeekOrigin.Begin);

                            if (isCompressed)
                            {
                                byte[] pDeCompressData = Decompress(ms.ToArray());
                                ms = new MemoryStream(pDeCompressData);
                            }

                            while (ms.Position < ms.Length)
                            {
                                //ReadImageSize
                                byte[] ImgSize = new byte[4];
                                ms.Read(ImgSize, 0, 4);
                                Array.Reverse(ImgSize);
                                int nImgSize = BitConverter.ToInt32(ImgSize, 0);

                                //ReadHoleIndex
                                byte[] HoleIndex = new byte[4];
                                ms.Read(HoleIndex, 0, 4);
                                Array.Reverse(HoleIndex);
                                int nHoleIndex = BitConverter.ToInt32(HoleIndex, 0);

                                //ReadImage
                                byte[] Img = new byte[nImgSize];
                                ms.Read(Img, 0, nImgSize);
                                MemoryStream msImg = new MemoryStream(Img);
                                Bitmap BM = new Bitmap(msImg);
                                dicHoleImages[nHoleIndex.ToString()] = BM;
                            }

                            ms.Close();
                        }
                        if (isLockFile)
                        {
                            File.Delete(pathFile);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\r\n" + ex.StackTrace, "Get hole images err!");
                }
            });
            //Console.WriteLine(aa.Elapsed.ToString());
            return dicHoleImages;
        }

        public static async Task<DataTable> ConvertCsvToDataTable(string pathFile, CancellationToken token)
        {
            DataTable dataTable = new DataTable();
            if (!File.Exists(pathFile))
                return dataTable;
            await Task.Run(() =>
            {
                bool isLockFile = IsFileLocked(pathFile);
                if (isLockFile)
                {
                    var pathTemp = Path.GetTempFileName();
                    File.Copy(pathFile, pathTemp, true);
                    pathFile = pathTemp;
                }

                try
                {
                    using (StreamReader sr = new StreamReader(pathFile))
                    {
                        string[] headers = sr.ReadLine().Split(',');

                        // Tạo các cột trong DataTable từ header
                        foreach (string header in headers)
                        {
                            dataTable.Columns.Add(header);
                        }

                        // Đọc từng dòng của file CSV và thêm vào DataTable
                        while (!sr.EndOfStream)
                        {
                            if (token.IsCancellationRequested)
                            {
                                dataTable.Clear();
                                dataTable.Dispose();
                                break;
                            }
                            string[] rows = sr.ReadLine().Split(',');

                            //DataRow dr = dataTable.NewRow();
                            //for (int i = 0; i < headers.Length; i++)
                            //{
                            //    dr[i] = rows[i];
                            //}
                            dataTable.Rows.Add(rows);

                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\r\n" + ex.StackTrace, "Read CSV drill data err!");
                }
                if (isLockFile)
                {
                    File.Delete(pathFile);
                }
            }, token);

            return dataTable;
        }
        public static string[] Decompress(string compressedString)
        {
            byte[] decompressedBytes;
            using (var compressedStream = new MemoryStream(Convert.FromBase64String(compressedString)))
            using (var decompressorStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
            {
                using (var decompressedStream = new MemoryStream())
                {
                    decompressorStream.CopyTo(decompressedStream);
                    decompressedBytes = decompressedStream.ToArray();
                }
            }
            return Encoding.UTF8.GetString(decompressedBytes).Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        }
        private static byte[] Decompress(byte[] compressedBytes)
        {
            byte[] decompressedBytes;
            using (var compressedStream = new MemoryStream(compressedBytes))
            using (var decompressorStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
            {
                using (var decompressedStream = new MemoryStream())
                {
                    decompressorStream.CopyTo(decompressedStream);
                    decompressedBytes = decompressedStream.ToArray();
                }
            }
            return decompressedBytes;
        }
        private static bool IsFileLocked(string path)
        {
            try
            {
                using (FileStream stream = File.OpenRead(path))
                {
                    stream.Close();
                }
            }
            catch (IOException)
            {
                return true;
            }
            return false;
        }
        public static void DeleteFiles(string directoryPath, string searchPattern)
        {
            try
            {                
                string[] files = Directory.GetFiles(directoryPath, searchPattern, SearchOption.TopDirectoryOnly);
                foreach (string file in files)
                {
                    File.Delete(file);
                    Console.WriteLine($"Deleted file: {file}");
                }               
                string[] directories = Directory.GetDirectories(directoryPath);
                foreach (string directory in directories)
                {
                    DeleteFiles(directory, searchPattern);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}
