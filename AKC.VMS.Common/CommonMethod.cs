using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace AKC.VMS.Common
{
    public static class CommonMethod
    {
        #region Extension Methods
        public static Image B64ToImage(this string base64String)
        {
            if (string.IsNullOrEmpty(base64String)) { return null; }
            byte[] imageBytes = Convert.FromBase64String(base64String);
            using (var ms = new MemoryStream(imageBytes))
            {
                Image image = Image.FromStream(ms);
                return image;
            }
        }
        public static string ImageToB64(this Image image)
        {
            if (image == null) { return ""; }
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, ImageFormat.Jpeg);
                byte[] imageBytes = ms.ToArray();

                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
        }
        public static double ToDouble(this object value)
        {
            if (value == null) return 0;
            double.TryParse(value.ToString(), out double result);
            return result;
        }
        public static int ToInt(this object value)
        {
            if (value == null) return 0;
            int.TryParse(value.ToString(), out int result);
            return result;
        }
        public static float ToFloat(this object value)
        {
            if (value == null) return 0;
            float.TryParse(value.ToString(), out float result);
            return result;
        }
        public static string NullString(this object value)
        {
            if (value == null) return string.Empty;
            return value.ToString();
        }
        public static string KeyToString(this Keys key)
        {
            string str = null;
            if (key >= Keys.A && key <= Keys.Z || key >= Keys.D0 && key <= Keys.D9)
            {
                str = ((char)key).ToString();
            }
            else if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
            {
                str = ((char)('0' + (key - Keys.NumPad0))).ToString();
            }
            return str;
        }
        public static Color ToColorFromName(this object value)
        {
            var result = Color.FromName(value.ToString());
            return result;
        }
        public static EnumName? ToEnum<EnumName>(this object value) where EnumName : struct
        {
            if (value == null) { return null; }
            if (Enum.TryParse(value.ToString().Replace(" ", ""), out EnumName tenum))
                return tenum;
            return null;
        }
        public static string ToNameDisplay(this DefectType? type)
        {
            if (type == null) return string.Empty;
            return type.Value.ToNameDisplay();
        }
        public static string ToNameDisplay(this DefectType type)
        {
            return Regex.Replace(type.ToString(), "([a-z])([A-Z])", "$1 $2");
        }
        public static bool IsNullOrEmpty(this DataTable dataTable)
        {
            return dataTable == null || dataTable.Rows.Count == 0;
        }
        public static string Translate(this string text)
        {
            return TranslateHelper.Translate(text);
        }
        public static void TranslateAllControls(this Control root)
        {
            TranslateHelper.TranslateAllControls(root);
        }
        public static IEnumerable<Control> GetAllChildControls(this Control root)
        {
            var queue = new Queue<Control>();

            queue.Enqueue(root);
            do
            {
                var control = queue.Dequeue();

                yield return control;

                foreach (var child in control.Controls.OfType<Control>())
                    queue.Enqueue(child);

            } while (queue.Count > 0);
        }


        private static string GetPathInspecLayer(this ParamsValue param)
        {
            try
            {
                var layer = CommonData.IsTopLayer ? param.TopLayer : param.BottomLayer;
                string y = param.Date.Substring(0, 4);
                string m = param.Date.Substring(4, 2);
                string d = param.Date.Substring(6, 2);
                string tool = param.Tool;
                string lotID = param.LotID;
                string panelNo = param.IsRemoveMinusPanelNo ? param.PanelNo.Replace("-", "") : param.PanelNo;

                string subLayer = string.Empty;
                if (CommonData.ProgSetting.Version == VmsVersion.TGV)
                    subLayer = param.SubLayer.ToString();

                //them 2 ky tu cuoi cua recipe vao lotid
                string addStrLotno = string.Empty;
                if (CommonData.ProgSetting.Version == VmsVersion.VMS && CommonData.ProgSetting.LotIDModify)
                {
                    string recipeName = param.RecipeID;
                    if (recipeName.Length > 1)
                    {
                        addStrLotno = recipeName.Substring(recipeName.Length - 2);
                    }
                }
                var path = Path.Combine(CommonData.ProgSetting.PathImage, y, m, d, tool, lotID + addStrLotno, panelNo, layer, subLayer);
                return path;
            }
            catch
            {
                return null;
            }
        }
        public static string GetPathImagesFolder(this ParamsValue param)
        {
            if (param.ImagePath.NullString() != String.Empty) return param.ImagePath;
            string pathInspecLayer = GetPathInspecLayer(param);
            if (pathInspecLayer == null) return null;
            return Path.Combine(pathInspecLayer, "Image", param.Time);
        }
        public static string[] GetPathImageFilesWithoutExt(this ParamsValue param)
        {
            string[] pathFiles = new string[3];
            string pathFolder = GetPathImagesFolder(param);
            for (int i = 1; i <= 3; i++)
            {
                pathFiles[i - 1] = Path.Combine(pathFolder, param.Time + "_" + i);
            }
            return pathFiles;
        }
        public static string GetPathInspFolder(this ParamsValue param)
        {
            if (param.CSVPath.NullString() != String.Empty) return param.CSVPath;
            string pathInspecLayer = GetPathInspecLayer(param);
            if (pathInspecLayer == null) return null;
            return Path.Combine(pathInspecLayer, "CSV");
        }
        public static string[] GetPathInspFiles(this ParamsValue param)
        {
            string[] pathFiles = new string[3];
            string pathFolder = GetPathInspFolder(param);
            for (int i = 1; i <= 3; i++)
            {
                pathFiles[i - 1] = Path.Combine(pathFolder, param.Time + "_" + i + ".insp");
            }
            return pathFiles;
        }
        public static string GetPathClassificationFile(this ParamsValue param)
        {
            string pathFolder = GetPathInspFolder(param);
            return Path.Combine(pathFolder, param.Time + "_Classification.result");
        }
        public static string GetPathClassificationTGVFile(this ParamsValue param,
                                                            string stripX, string stripY,
                                                            string unitX, string unitY)
        {
            string pathFolder = GetPathInspFolder(param);
            return Path.Combine(pathFolder, param.Time + "_" + stripX + "_" + stripY + "_" + unitX + "_" + unitY + ".csv");
        }
        public static string GetPathMergeTGVDataFolder(this ParamsValue param)
        {
            string pathInspecLayer = GetPathInspecLayer(param);
            string pathPanel = Directory.GetParent(pathInspecLayer).Parent.FullName;
            return pathPanel;
        }
        public static string GetPathMergeTGVChartImage(this ParamsValue param)
        {
            string pathPanel = param.GetPathMergeTGVDataFolder();
            return Path.Combine(pathPanel, "Chart.png");
        }
        public static string GetPathTGVUnitImage(this ParamsValue param, string number)
        {
            string pathPanel = param.GetPathMergeTGVDataFolder();
            return Path.Combine(pathPanel, number + ".png");
        }
        public static string GetPathMergeTGVFile(this ParamsValue param)
        {
            string pathPanel = param.GetPathMergeTGVDataFolder();
            return Path.Combine(pathPanel, param.LotID + param.PanelNo + "_Datas" + ".xlsx");
        }
        public static string GetPathCSVDrillDataFile(this ParamsValue param)
        {
            var layer = CommonData.IsTopLayer ? param.TopLayer : param.BottomLayer;
            var path = Path.Combine(CommonData.ProgSetting.PathDrillData, param.Tool + "_" + layer, "0.csv");
            return path;
        }
        #endregion
        #region Methods
        public static DataTable GetTableFromColumnNameClass(object obj)
        {
            DataTable dt = new DataTable();
            Type type = obj.GetType();

            PropertyInfo[] properties = type.GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (property.PropertyType == typeof(string) && property.CanRead)
                {
                    string value = (string)property.GetValue(obj);
                    dt.Columns.Add(value);
                }
            }
            return dt;
        }
        public static float GetRatio(float width, float height, float xMax, float xMin, float yMax, float yMin, float margin = 1.05f)
        {
            return Math.Min(width / ((xMax - xMin) * margin), height / ((yMax - yMin) * margin));
        }
        public static float GetRatioMarginByPixel(float width, float height, float xMax, float xMin, float yMax, float yMin, float marginPixel = 50f)
        {
            return Math.Min(width / ((xMax - xMin) + marginPixel), height / ((yMax - yMin) + marginPixel));
        }
        public static float GetOffset(float size, float maxValue, float minValue, float ratio)
        {
            return (size - (maxValue - minValue) * ratio) / 2;
        }
        public static float GetXCoordinate(float x, float xMin, float xMax, float ratio, float offsetX)
        {
            return (x - xMin) * ratio + offsetX;
        }
        public static float GetYCoordinate(float y, float yMin, float yMax, float ratio, float offsetY)
        {
            if (CommonData.FlipY)
            {
                return (y - yMin) * ratio + offsetY;
            }
            else
            {
                return (yMax - y) * ratio + offsetY;
            }
        }

        public static DefectType? GetDefectType(string code)
        {
            DefectCode dc = GetDefectCodeFromCode(code);
            return dc.DefectType;
        }
        public static DefectType? GetDefectType(DataRow rowTbHoleNG)
        {
            return GetDefectType(rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.DefectCode].NullString());
        }
        public static string GetDefectName(string code)
        {
            DefectCode dc = GetDefectCodeFromCode(code);
            return dc.DefectName;
        }
        public static string GetDefectID(string code)
        {
            DefectCode dc = GetDefectCodeFromCode(code);
            return dc.ClassificationID;
        }
        public static string GetDefectName(DataRow rowTbHoleNG)
        {
            return GetDefectName(rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.DefectCode].NullString());
        }
        public static string GetDefectID(DataRow rowTbHoleNG)
        {
            return GetDefectID(rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.DefectCode].NullString());
        }
        public static DefectCode GetDefectCodeFromCode(string code)
        {
            return CommonData.DefectCodes.FirstOrDefault(d => d.Code == code) ?? dcNew;
        }
        private static DefectCode dcNew = new DefectCode();
        public static string GetStripUnitKey(object x, object y)
        {
            //if (y.ToInt() == 0)
            //{
            //    return $"{x}.{y}";
            //}
            //return $"{y}.{x}";
            return $"{x.ToInt()}.{y.ToInt()}";
        }
        public static void GetUnitStripArrayXY(string unitKey, out string stripX, out string stripY, out string unitX, out string unitY)
        {
            var splitKey = unitKey.Split('.');
            if (splitKey.Length == 4)
            {
                //stripX = splitKey[1].ToInt() == 0 ? splitKey[0] : splitKey[1];
                //stripY = splitKey[1].ToInt() == 0 ? splitKey[1] : splitKey[0];
                //unitX = splitKey[3].ToInt() == 0 ? splitKey[2] : splitKey[3];
                //unitY = splitKey[3].ToInt() == 0 ? splitKey[3] : splitKey[2];
                stripX = splitKey[0];
                stripY = splitKey[1];
                unitX = splitKey[2];
                unitY = splitKey[3];
            }
            else
            {
                stripX = "0";
                stripY = "0";
                unitX = "0";
                unitY = "0";
            }
        }
        public static string GetStripKey(DataRow rowTbHoleNG)
        {
            var x = rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.StripArray_X];
            var y = rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.StripArray_Y];
            return GetStripUnitKey(x, y);
        }
        public static string GetUnitKey(DataRow rowTbHoleNG)
        {
            var stripKey = GetStripKey(rowTbHoleNG);
            var x = rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.UnitArray_X];
            var y = rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.UnitArray_Y];
            var unitKey = GetStripUnitKey(x, y);

            return GetUnitKey(stripKey, unitKey);
        }
        public static string GetUnitKeyDrillFile(DataRow rowTbHoleNG)
        {
            var stripKey = GetStripKey(rowTbHoleNG);
            var x = rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.UnitArray_X_ID];
            var y = rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.UnitArray_Y_ID];
            var unitKey = GetStripUnitKey(x, y);

            return GetUnitKey(stripKey, unitKey);
        }
        private static string GetUnitKey(string stripKey, string unitKey)
        {
            return $"{stripKey}.{unitKey}";
        }
        public static string GetUnitKey(object stripX, object stripY, object unitX, object unitY)
        {
            var stripKey = GetStripUnitKey(stripX, stripY);
            var unitKey = GetStripUnitKey(unitX, unitY);
            return GetUnitKey(stripKey, unitKey);
        }
        public static string GetDefectNo(string classID)
        {
            DefectCode dc = GetDefectCodeFromID(classID);
            return dc.Code;
        }
        public static DefectCode GetDefectCodeFromID(string classID)
        {
            return CommonData.DefectCodes.FirstOrDefault(d => d.ClassificationID == classID) ?? dcNew;
        }
        public static DefectCode GetDefectNameFromID(string classID)
        {
            return CommonData.DefectCodes.FirstOrDefault(d => d.ClassificationID == classID) ?? dcNew;
        }
        public static string GetDefectNameFromDefectID(string classID)
        {
            DefectCode dc = GetDefectNameFromID(classID);
            return dc.DefectName;
        }
        public static void DrawCircle(Graphics g, float x, float y, float radius, Color color, bool bFill = true, float width = 1f)
        {
            var rect = new RectangleF(x - radius, y - radius, radius * 2, radius * 2);
            if (bFill)
            {
                using (var brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush, rect);
                }
            }
            else
            {
                using (var pen = new Pen(color, width))
                {
                    g.DrawEllipse(pen, rect);
                }
            }
        }
        public static string GetNgState(DataRow rowTbHoleNG)
        {
            var colTbHoles = CommonData.ColsNameTable.TbHoleNG;
            string ngState;
            if (rowTbHoleNG[colTbHoles.AreaResult].NullString() == "NG")
            {
                ngState = "AreaNG: " + rowTbHoleNG[colTbHoles.AreaHole].NullString() + "%";
            }
            else if (rowTbHoleNG[colTbHoles.TopSizeResult].NullString() == "NG")
            {
                ngState = "TopNG: " + rowTbHoleNG[colTbHoles.TopSize].NullString() + "µm";
            }
            else if (rowTbHoleNG[colTbHoles.WaistSizeResult].NullString() == "NG")
            {
                ngState = "WaistNG: " + rowTbHoleNG[colTbHoles.WaistSize].NullString() + "µm";
            }
            else if (rowTbHoleNG[colTbHoles.BottomSizeResult].NullString() == "NG")
            {
                ngState = "BtmNG: " + rowTbHoleNG[colTbHoles.BottomSize].NullString() + "µm";
            }
            else if (rowTbHoleNG[colTbHoles.RatioResult].NullString() == "NG")
            {
                ngState = "RatioNG: " + rowTbHoleNG[colTbHoles.RatioCircle].NullString();
            }
            else
            {
                ngState = "ShiftNG";
            }
            return ngState;
        }
        public static string GetNgType(DataRow rowTbHoleNG)
        {
            var colTbHoles = CommonData.ColsNameTable.TbHoleNG;
            string ngType = "SizeNG";
            if (rowTbHoleNG[colTbHoles.TopSizeResult].NullString() == "NG")
            {
            }
            else if (rowTbHoleNG[colTbHoles.WaistSizeResult].NullString() == "NG")
            {
            }
            else if (rowTbHoleNG[colTbHoles.BottomSizeResult].NullString() == "NG")
            {
            }
            else if (rowTbHoleNG[colTbHoles.AreaResult].NullString() == "NG")
            {
                ngType = "AreaNG";
            }
            else if (rowTbHoleNG[colTbHoles.RatioResult].NullString() == "NG")
            {
                ngType = "RatioNG";
            }
            else
            {
                ngType = "ShiftNG";
            }
            return ngType;
        }
        public static string GetImageFileName(DataRow rowTbHoleNG)
        {
            string ngType = GetNgType(rowTbHoleNG);
            var colTbHoles = CommonData.ColsNameTable.TbHoleNG;
            string imagePath = rowTbHoleNG[colTbHoles.ImagePath].NullString();
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                imagePath = $"Q({rowTbHoleNG[colTbHoles.StripArray_X]},{rowTbHoleNG[colTbHoles.StripArray_Y]})_U({rowTbHoleNG[colTbHoles.UnitArray_X]},{rowTbHoleNG[colTbHoles.UnitArray_Y]})_{rowTbHoleNG[colTbHoles.HoleID]}_{ngType}.bmp";
            }
            return imagePath;
        }
        public static string GetImageFullPath(DataRow rowTbHoleNG, ParamsValue param)
        {
            var imgFileName = GetImageFileName(rowTbHoleNG);
            var pathFolderImgs = CommonMethod.GetPathImagesFolder(param);
            return Path.Combine(pathFolderImgs, imgFileName);
        }
        public static string AddUniqueCharToString(string input, char c)
        {
            if (!input.Contains(c))
            {
                input += c;
            }
            return input;
        }
        public static string RemoveCharFromString(string input, char c)
        {
            return input.Replace(c.ToString(), "");
        }

        /// <summary>
        // Combine each csv file into one file
        public static void CombineCSV(List<string> fileCSVs, string csv_output_file)
        {
            var outputBuilder = new StringBuilder();
            foreach (var file in fileCSVs)
            {
                var lines = File.ReadAllLines(file);
                if (lines.Length == 0) continue;
                for (int i = 0; i < lines.Length; i++)
                {
                    outputBuilder.Append(lines[i] + "\n");
                }
            }
            // Ghi ra file kết quả output_csv_file
            File.WriteAllText(csv_output_file, outputBuilder.ToString());
            outputBuilder.Clear();
        }
        /// </summary>
        #endregion
    }
}
