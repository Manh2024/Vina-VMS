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
                var path = Path.Combine(CommonData.ProgSetting.PathImage, y, m, d, param.Tool, param.LotID, param.PanelNo, layer);
                return path;
            }
            catch
            {
                return null;
            }
        }
        public static string GetPathImagesFolder(this ParamsValue param)
        {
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
            string pathInspecLayer = GetPathInspecLayer(param);
            if (pathInspecLayer == null) return null;
            return Path.Combine(pathInspecLayer, "CSV");
        }
        public static string[] GetPathInspFiles(this ParamsValue param)
        {
            string[] pathFiles = new string[3];
            string pathFolder = GetPathInspFolder(param);
            for (int i = 1; i <=3; i++)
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
        public static string GetStripKey(DataRow rowTbHoleNG)
        {
            return $"{rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.StripArray_X]}.{rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.StripArray_Y]}";
        }
        public static string GetUnitKey(DataRow rowTbHoleNG)
        {
            return $"{GetStripKey(rowTbHoleNG)}.{rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.UnitArray_X]}.{rowTbHoleNG[CommonData.ColsNameTable.TbHoleNG.UnitArray_Y]}";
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
        #endregion
    }
}
