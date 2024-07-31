using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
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
        public static string NullString(this object value)
        {
            string result = string.Empty;
            if (value != null)
            {
                result = value.ToString();
            }
            return result;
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
            if (Enum.TryParse(value.NullString().Replace(" ", ""), out EnumName tenum))
                return tenum;
            return null;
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
        #endregion
        #region Methods
        private static string GetPathInspecLayer(ParamsValue param)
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
        public static string GetPathImagesFolder(ParamsValue param)
        {
            string pathInspecLayer = GetPathInspecLayer(param);
            if (pathInspecLayer == null) return null;
            return Path.Combine(pathInspecLayer, "Image", param.Time);
        }
        public static string[] GetPathImageFiles(ParamsValue param, string extention)
        {
            string[] pathFiles = new string[3];
            string pathFolder = GetPathImagesFolder(param);
            for (int i = 1; i <= 3; i++)
            {
                pathFiles[i] = Path.Combine(pathFolder, param.Time + "_" + i + extention);
            }
            return pathFiles;
        }
        public static string GetPathInspFolder(ParamsValue param)
        {
            string pathInspecLayer = GetPathInspecLayer(param);
            if (pathInspecLayer == null) return null;
            return Path.Combine(pathInspecLayer, "CSV");
        }
        public static string[] GetPathInspFiles(ParamsValue param)
        {
            string[] pathFiles = new string[3];
            string pathFolder = GetPathInspFolder(param);
            for (int i = 1; i <=3; i++)
            {
                pathFiles[i] = Path.Combine(pathFolder, param.Time + "_" + i + ".insp");
            }
            return pathFiles;
        }
        public static string GetPathCSVDrillDataFile(ParamsValue param)
        {
            var layer = CommonData.IsTopLayer ? param.TopLayer : param.BottomLayer;
            var path = Path.Combine(CommonData.ProgSetting.PathDrillData, param.Tool + "_" + layer, "0.csv");
            return path;
        }
        #endregion
    }
}
