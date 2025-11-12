using AKC.VMS.Common.DataBase;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        public static void WriteReportToFile(DataTable tbHoleNG, ParamsValue param, string[] stripKeys, int totalStripCount, int totalUnitCount)
        {
            try
            {
                var colsName = CommonData.ColsNameTable.TbHoleNG;

                string folderSave = CommonMethod.GetPathInspFolder(param);
                Directory.CreateDirectory(folderSave);

                string panelNo = param.IsRemoveMinusPanelNo? param.PanelNo.Replace("-", "") : param.PanelNo;
                string tool = param.Tool;
                string lotID = param.LotID;
                string recipeID = param.RecipeID;
                string jobID = param.JobID;
                string topLayer = param.TopLayer;
                string botLayer = param.BottomLayer;
                string layerName = CommonData.IsTopLayer ? topLayer : botLayer;

                string state;
                state = CommonData.IsTopLayer ? "T" : "B";
                //path file để lưu dữ liệu           
                string classification_pathfile = Path.Combine(folderSave, state + $"Classificate_{param.Time}.11");
                string Result_pathfile = Path.Combine(folderSave, state + $"Result_{param.Time}.11");
                string ITS_pathfile = Path.Combine(folderSave, state + $"ITS_{param.Time}.11");
                string Report_pathfile = Path.Combine(folderSave, state + $"Report_{param.Time}.11");

                #region Write Classification File
                var groupedByDefectCode = from r in tbHoleNG.AsEnumerable()
                                          group r by new { Code = r[CommonData.ColsNameTable.TbHoleNG.DefectCode].NullString() } into g
                                          orderby g.Count()
                                          select new
                                          {
                                              Defect = CommonMethod.GetDefectCodeFromCode(g.Key.Code),
                                              Count = g.Count(),
                                              ListRow = g.ToList(),
                                          };
                using (StreamWriter sw = new StreamWriter(classification_pathfile, false, Encoding.UTF8))
                {
                    sw.WriteLine($"Defect Name,Defect ID,Quantity");
                    foreach (var row in groupedByDefectCode)
                    {
                        sw.WriteLine($"{row.Defect.DefectName},{row.Defect.ClassificationID},{row.Count} ");
                    }
                    sw.WriteLine($"Total,,{tbHoleNG.Rows.Count}");
                }
                #endregion

                #region Write ITS File
                var holesDefectOnly = tbHoleNG.AsEnumerable()
                                       .Where(r => CommonMethod.GetDefectType(r) == DefectType.Defect);
                var groupedByStripDefect = holesDefectOnly.GroupBy(r => CommonMethod.GetStripKey(r));
                var groupedByUnitDefect = holesDefectOnly.GroupBy(r => CommonMethod.GetUnitKey(r));

                string side = "";
                string panelBarcode = "";
                string userText = "";
                bool isAll = false;
                string smsFolder = "";
                string imagePath = "";

                var tbMcsPanelInfo = DbMethod.GetMcsPanelInfo(param);
                if (!tbMcsPanelInfo.IsNullOrEmpty())
                {
                    var rowMcsPanelInfo = tbMcsPanelInfo.Rows[0];
                    side = rowMcsPanelInfo["Side"].ToString();
                    panelBarcode = rowMcsPanelInfo["PanelBarcode"].ToString();
                    userText = rowMcsPanelInfo["UserText"].ToString();
                    isAll = (bool)rowMcsPanelInfo["IsAll"];
                    string tmpImagePath = rowMcsPanelInfo["ImagePath"].ToString();
                    imagePath = $"/home/mes30eqp{tmpImagePath.Replace("\\", "/").Replace("//", "/")}";
                }

                float Panel_X = 515000;
                float Panel_Y = 510000;

                // Get Offset Point for SMS Data
                float Offset_X = 0;
                float Offset_Y = 0;
                string section = "Config";
                string offsetPointSMS = "OffsetPointSMS";
                IniFile iniFile = new IniFile(@"Config\Config.ini");

                var strOffsetPointSMS = iniFile.GetValue(offsetPointSMS, section).ToString();
                try
                {
                    strOffsetPointSMS = strOffsetPointSMS.Trim('(', ')', ' ');
                    string[] parts = strOffsetPointSMS.Split(',');
                    if (parts.Length != 2) { throw new FormatException("OffsetPointSMS is incorrect format (x, y)"); }
                    Offset_X = float.Parse(parts[0], CultureInfo.InvariantCulture);
                    Offset_Y = float.Parse(parts[1], CultureInfo.InvariantCulture);
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }

                var tbPanelWorkingSize = DbMethod.GetPanelWorkingSize(param);
                if (!tbPanelWorkingSize.IsNullOrEmpty())
                {
                    var rowPanelWorkingSize = tbPanelWorkingSize.Rows[0];
                    Panel_X = rowPanelWorkingSize["WorkingSizeX"].ToFloat();
                    Panel_Y = rowPanelWorkingSize["WorkingSizeY"].ToFloat();
                }

                DateTime worktime = DateTime.Now;
                using (StreamWriter sw = new StreamWriter(ITS_pathfile, false, Encoding.UTF8))
                {
                    var colName = CommonData.ColsNameTable.TbHoleNG;
                    sw.WriteLine($"UserID," +
                                 $"WorkTime," +
                                 $"HoleId," +
                                 $"Line," +
                                 $"HRows," +
                                 $"PosX," +
                                 $"PosY," +
                                 $"PosRX," +
                                 $"PosRY," +
                                 $"BottomHoleSize," +
                                 $"BottomSizeR," +
                                 $"AreaR," +
                                 $"Result," +
                                 $"StripNumX," +
                                 $"StripNumY," +
                                 $"UnitNumX," +
                                 $"UnitNumY," +
                                 $"UnitArray_X_ID," +
                                 $"UnitArray_Y_ID," +
                                 $"DefectClassifitionID," +
                                 $"PathImage," +
                                 $"ImageName");
                    foreach (DataRow row in holesDefectOnly)
                    {
                        string Result = "NG";

                        // Flip(Y) (for Top and Bottom)
                        var PosY_Reverse = Panel_Y - row[colName.PosY].ToFloat();
                        var PosRY_Reverse = Panel_Y - row[colName.PosRY].ToFloat();

                        // Offset(Y) (for Top and Bottom)
                        var PosY_Reverse_Offset = PosY_Reverse + Offset_Y;
                        var PosRY_Reverse_Offset = PosRY_Reverse + Offset_Y;

                        var PosY_SMS = PosY_Reverse_Offset;
                        var PosRY_SMS = PosRY_Reverse_Offset;

                        //----------------------------------------//
                        var PosX_Keep = row[colName.PosX].ToFloat();
                        var PosRX_Keep = row[colName.PosRX].ToFloat();

                        // Flip(X) (for Bottom only)
                        var PosX_Reverse = Panel_X - PosX_Keep;
                        var PosRX_Reverse = Panel_X - PosRX_Keep;

                        // Offset(X) (for Top and Bottom)
                        var PosX_SMS = (CommonData.IsTopLayer) ? PosX_Keep + Offset_X : PosX_Reverse + Offset_X;
                        var PosRX_SMS = (CommonData.IsTopLayer) ? PosRX_Keep + Offset_X : PosRX_Reverse + Offset_X;

                        if (row[colName.AreaResult].NullString().ToUpper() == "OK" &&
                            row[colName.BottomSizeResult].NullString().ToUpper() == "OK")
                                Result = "OK";

                        sw.WriteLine($"{CommonData.CurUser.UserID}," +
                                     $"{worktime:yyyyMMddHHmmss}," +
                                     $"{row[colName.HoleID].NullString()}," +
                                     $"{row[colName.Line].NullString()}," +
                                     $"{row[colName.HRows].NullString()}," +
                                     $"{PosX_SMS}," +
                                     $"{PosY_SMS}," +
                                     $"{PosRX_SMS}," +
                                     $"{PosRY_SMS}," +
                                     $"{row[colName.BottomSize].NullString()}," +
                                     $"{row[colName.BottomSizeResult].NullString()}," +
                                     $"{row[colName.AreaResult].NullString()}," +
                                     $"{Result}," +
                                     $"{row[colName.StripArray_X].NullString()}," +
                                     $"{row[colName.StripArray_Y].NullString()}," +
                                     $"{row[colName.UnitArray_X].NullString()}," +
                                     $"{row[colName.UnitArray_Y].NullString()}," +
                                     $"{row[colName.UnitArray_X_ID].NullString()}," +
                                     $"{row[colName.UnitArray_Y_ID].NullString()}," +
                                     $"{CommonMethod.GetDefectID(row)}," +
                                     $"{imagePath}," +
                                     $"{row[colName.ImagePath].NullString()}");
                    }
                }
                if (isAll)
                {
                    smsFolder = Path.Combine(CommonData.ProgSetting.PathItsDownload + "(ALL)", tool, panelNo, layerName);
                }
                else
                {
                    smsFolder = Path.Combine(CommonData.ProgSetting.PathItsDownload, tool, panelNo, layerName);
                }
                string nameFileSave = side + "_" + recipeID + "_" + layerName + "_" + panelBarcode + "_" + userText + ".csv";
                var smsFilePath = Path.Combine(smsFolder, nameFileSave);
                try
                {
                    if (!Directory.Exists(Path.GetDirectoryName(smsFilePath)))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(smsFilePath));
                    }
                    File.Copy(ITS_pathfile, smsFilePath, true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("SMS Data Save Error: \r\n" + ex.StackTrace, "Error!");
                }
                #endregion

                #region modify ITS
                //modify ITS as Samsung request 2024.Dec.04
                /*
                var dicStripsDefect = groupedByStripDefect.ToDictionary(g => g.Key, g => g.ToList());

                using (StreamWriter sw = new StreamWriter(ITS_pathfile, false, Encoding.UTF8))
                {
                    sw.WriteLine($"Total Hole Defected,Lot ID,Panel No");
                    sw.WriteLine($"{holesDefectOnly.Count()},{param.LotID},{param.PanelNo}");                   
                    sw.WriteLine($",Lot ID,Panel No,Layer Top/Bottom,Strip,Unit_X,Unit_Y,Defect No,Defect ID, Pos_X, Pos_Y");
                    char stripChar = 'A';
                    foreach (string stripKey in stripKeys)
                    {
                        int countDefectInStrip = 0;
                        if (dicStripsDefect.ContainsKey(stripKey))
                        {
                            countDefectInStrip = dicStripsDefect[stripKey].Count();
                        }                        
                        sw.WriteLine($"{countDefectInStrip},{param.LotID},{param.PanelNo},{state},{stripChar}");

                        if (dicStripsDefect.ContainsKey(stripKey))
                        {
                            foreach (DataRow rowHole in dicStripsDefect[stripKey])
                            {
                                sw.WriteLine($",{param.LotID}," +
                                             $"{param.PanelNo}," +
                                             $"{state}," +
                                             $"{stripChar}," +
                                             $"{rowHole[colsName.UnitArray_Y]}," +
                                             $"{rowHole[colsName.UnitArray_X]}," +
                                             $"{rowHole[colsName.DefectCode]}," +
                                              $"{CommonMethod.GetDefectID(rowHole)}," +
                                             $"{rowHole[colsName.PosX].ToFloat() / 1000}," +
                                             $"{rowHole[colsName.PosY].ToFloat() / 1000}"
                                            );
                            }
                        }
                        sw.WriteLine($",{param.LotID},{param.PanelNo},{state},{stripChar},EOS");
                        stripChar++;
                    }
                    sw.WriteLine($"{param.LotID},{param.PanelNo},{state},EOP");
                }
                */
                #endregion

                #region Write Result File
                int stripDefectCount = groupedByStripDefect.Count();
                int unitDefectCount = groupedByUnitDefect.Count();

                using (StreamWriter sw = new StreamWriter(Result_pathfile, false, Encoding.UTF8))
                {
                    sw.WriteLine($"Panel No,{panelNo}");
                    sw.WriteLine($"Total Unit Count,{totalUnitCount}");
                    sw.WriteLine($"Count Unit Defect,{groupedByUnitDefect.Count()}");
                    sw.WriteLine($"Yeild Unit,{Math.Round(100d - (unitDefectCount * 100d / totalUnitCount), 2)}" + "%");
                    sw.WriteLine($"Total Strip,{totalStripCount}");
                    sw.WriteLine($"Count Strip Defect,{stripDefectCount}");
                    sw.WriteLine($"Yeild Strip,{Math.Round(100d - (stripDefectCount * 100d / totalStripCount), 2)}" + "%");
                    sw.WriteLine("Panel Defect,0");
                    sw.WriteLine($"Lot ID,{lotID}");
                    sw.WriteLine($"Tool,{tool}");
                    sw.WriteLine($"Job ID,{jobID}");
                    sw.WriteLine($"Recipe ID,{recipeID}");
                    sw.WriteLine($"Top Layer,{topLayer}");
                    sw.WriteLine($"Bottom Layer,{botLayer}");

                }
                #endregion

                #region Write Report File
                using (StreamWriter sw = new StreamWriter(Report_pathfile, false, Encoding.UTF8))
                {
                    sw.WriteLine(tool);
                    sw.WriteLine(lotID);
                    sw.WriteLine(panelNo);
                    sw.WriteLine("Total PCS, " + tbHoleNG.Rows.Count);
                    sw.WriteLine("Scrapped Unit," + unitDefectCount);
                    sw.WriteLine("Scrapped Strip," + stripDefectCount);
                    sw.WriteLine("Scrapped Panel,0");
                    sw.WriteLine("No,Defect,E Code," + topLayer + ",,," + botLayer + ",,,Total");
                    sw.WriteLine(",,,PCS,STRIP,PNL,PCS,STRIP,PNL,");

                    int stt = 0;
                    foreach (var gByCode in groupedByDefectCode)
                    {
                        string defectName = gByCode.Defect.DefectName.NullString();
                        string classID = gByCode.Defect.ClassificationID.NullString();
                        int unitCountTop = 0;
                        int unitCountBottom = 0;
                        int stripCountTop = 0;
                        int stripCountBottom = 0;

                        if (CommonData.IsTopLayer)
                        {
                            unitCountTop = gByCode.ListRow.AsEnumerable().GroupBy(r => CommonMethod.GetUnitKey(r)).Count();
                            stripCountTop = gByCode.ListRow.AsEnumerable().GroupBy(r => CommonMethod.GetStripKey(r)).Count();
                        }
                        else
                        {
                            unitCountBottom = gByCode.ListRow.AsEnumerable().GroupBy(r => CommonMethod.GetUnitKey(r)).Count();
                            stripCountBottom = gByCode.ListRow.AsEnumerable().GroupBy(r => CommonMethod.GetStripKey(r)).Count();
                        }

                        sw.WriteLine($"{stt},{defectName},{classID},{unitCountTop},{stripCountTop},0,{unitCountBottom},{stripCountBottom},0,{gByCode.Count}");

                        stt++;
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Write report file err: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }
        public static bool WriteDataTableToFile(DataTable dataTable, string fileName, string split_character = ";", bool append = false)
        {
            bool saveSucess = false;
            try
            {
                bool isWriteHeader = !append || !File.Exists(fileName);
                using (StreamWriter sw = new StreamWriter(fileName, append, Encoding.UTF8))
                {
                    // Ghi tiêu đề các cột vào file CSV
                    if (isWriteHeader)
                    {
                        for (int i = 0; i < dataTable.Columns.Count; i++)
                        {
                            sw.Write(dataTable.Columns[i]);
                            if (i < dataTable.Columns.Count - 1)
                            {
                                sw.Write(split_character);
                            }
                        }
                        sw.Write(sw.NewLine);
                    }

                    // Ghi dữ liệu từng hàng vào file CSV
                    foreach (DataRow row in dataTable.Rows)
                    {
                        for (int i = 0; i < dataTable.Columns.Count; i++)
                        {
                            sw.Write(row[i].ToString());
                            if (i < dataTable.Columns.Count - 1)
                            {
                                sw.Write(split_character);
                            }
                        }
                        sw.Write(sw.NewLine);
                    }
                }
                saveSucess = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Write file err: " + ex.Message + "\r\n" + ex.StackTrace);
            }
            return saveSucess;
        }
        public static DataTable ReadResultClassification(ParamsValue param)
        {
            var pathResult = CommonMethod.GetPathClassificationFile(param);
            var colsName = CommonData.ColsNameTable.TbHoleNG;
            DataTable dt = CommonMethod.GetTableFromColumnNameClass(colsName);
            if (File.Exists(pathResult))
            {
                try
                {
                    string line;
                    bool endRead = false;
                    using (var sr = Read(pathResult))
                    {
                        string[] headers = sr.ReadLine().Split(';');
                        if (headers.Length != dt.Columns.Count)
                        {
                            endRead = true;
                            //MessageBox.Show("Check columns count result file: " + path, "Error!");
                            //return dt;
                        }
                        if (!endRead)
                        {
                            for (int i = 0; i < headers.Length; i++)
                            {

                            }
                            dt.BeginLoadData();
                            while ((line = sr.ReadLine()) != null)
                            {
                                var splLine = line.Split(';');
                                var r = dt.LoadDataRow(splLine, false);
                                r[colsName.Selected] = "false";
                            }
                            dt.EndLoadData();
                        }
                    }
                    if (endRead)
                    {
                        File.Delete(pathResult);
                        dt = ReadInspFileToTable(param, pathResult);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Read file Error: " + ex.Message, "Error!");
                }
            }
            else
            {
                dt = ReadInspFileToTable(param, pathResult);
            }
            return dt;
        }
        public static List<HoleInspection> ReadInspFileToTable(ParamsValue param)
        {
            var pathInsp = CommonMethod.GetPathInspFiles(param);

            List<HoleInspection>[] ArrayList_HoleInsps = new List<HoleInspection>[pathInsp.Length];

            //index of column in file insp
            byte Result = 20;

            Parallel.For(0, pathInsp.Length, (i) =>
            {
                string pathFile = pathInsp[i];
                ArrayList_HoleInsps[i] = new List<HoleInspection>();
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
                            if (splLine.Length < Result) { continue; }
                            HoleInspection tmp = new HoleInspection(splLine);

                            ArrayList_HoleInsps[i].Add(tmp);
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

            List<HoleInspection> holes = new List<HoleInspection>();
            foreach (var holeinsp in ArrayList_HoleInsps)
            {
                holes.AddRange(holeinsp);
            }

            var sorted = holes.OrderBy(row => row.StripX)
                            .ThenBy(row => row.StripY)
                            .ThenBy(row => row.UnitX)
                            .ThenBy(row => row.UnitY)
                            .ThenBy(row => row.ID).ToList();
 
            return sorted;
        }
        public static DataTable ReadCSVFileToTable(string pathFile)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (StreamReader sr = new StreamReader(pathFile))
                {
                    string[] headers = sr.ReadLine().Split(',');

                    // Create Column in DataTable from Header
                    foreach (string header in headers)
                    {
                        dataTable.Columns.Add(header);
                    }

                    // Read line CSV, Add DataTable
                    while (!sr.EndOfStream)
                    {
                        string[] rows = sr.ReadLine().Split(',');
                        dataTable.Rows.Add(rows);
                    }  
                }
                return dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\r\n" + ex.StackTrace, "Read CSV drill data err!");
                return null;
            }
        }
        private static DataTable ReadInspFileToTable(ParamsValue param, string pathResult)
        {
            var pathInsp = CommonMethod.GetPathInspFiles(param);
            var colsName = CommonData.ColsNameTable.TbHoleNG;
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

            WriteDataTableToFile(dt, pathResult);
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
