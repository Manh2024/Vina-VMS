using AKC.VMS.common.layout;
using AKC.VMS.CommonData.Info;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using AKC.VMS.CommonData;

namespace AKC.VMS.common
{
    public class ComFormUtill
    {
        public static DialogResult callModal(Form parent, Form dialog, double opacity = 0.65)
        {
            var background = new ComOverlayDialog(parent, opacity);
            background.MdiParent = parent.MdiParent;
            background.Show(parent);

            dialog.StartPosition = FormStartPosition.CenterParent;
            DialogResult result = dialog.ShowDialog();
            background.Close();
            return result;
        }

        public static void setClassParameterView<T>(Control parent, T param)
        {

            Dictionary<string, dynamic> paramMap = new Dictionary<string, dynamic>();

            foreach (var prop in param.GetType().GetProperties())
            {
                var getVal = prop.GetValue(param, null);

                paramMap.Add(prop.Name, getVal);
            }

            setControlValue(parent, paramMap);
        }

        private static void setControlValue(Control parent, Dictionary<string, dynamic> paramMap)
        {
            try
            {
                foreach (Control control in parent.Controls)
                {
                    string tag = control.Tag != null ? control.Tag.ToString() : "";

                    if (!paramMap.ContainsKey(tag)) {
                        continue;
                    }

                    switch (control.GetType().Name)
                    {
                        case "TextBox":
                            var textBox = (TextBox)control;
                            textBox.Text = paramMap[tag].ToString();
                            break;
                        case "Label":
                            var label = (Label)control;
                            label.Text = paramMap[tag].ToString();
                            break;
                        case "ComboBox":
                            var comboBox = (ComboBox)control;
                            comboBox.SelectedValue = paramMap[tag];
                            break;
                        case "CheckBox":
                            var checkBox = (CheckBox)control;
                            checkBox.Checked = (bool)paramMap[tag];
                            break;
                        case "GroupBox":
                            setControlValue(control, paramMap);
                            break;

                            // TODO: Add additional cases to support other control types
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }

        }
        /*
        public static Dictionary<string, DataGridViewColumn> createGridViewItemMap(DataGridView grid)
        {
            Dictionary<string, DataGridViewColumn> result = new Dictionary<string, DataGridViewColumn>();

            foreach(DataGridViewColumn col in grid.Columns)
            {
                if (col.Visible)
                {
                    result.Add(col.DataPropertyName, col);
                }
            }

            return result;
        }

        public static bool hidingGridViewItem(DataGridView grid , Dictionary<string, DataGridViewColumn> param)
        {
            try
            {
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (!param.ContainsKey(col.DataPropertyName))
                    {
                        col.Visible = false;
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        
        public static bool bindingAndHideGridViewItem(DataGridView grid,object data)
        {
            try
            {
                Dictionary<string, DataGridViewColumn> columns = new Dictionary<string, DataGridViewColumn>();

                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (col.Visible)
                    {
                        columns.Add(col.DataPropertyName, col);
                    }
                }

                grid.DataSource = data;
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (!columns.ContainsKey(col.DataPropertyName))
                    {
                        col.Visible = false;
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }
        */
        public static string convertGridToCsv(DataGridView grid)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                int rowCnt = grid.Rows.Count;
                if (rowCnt == 0)
                {
                    MessageBox.Show("출력할 행이 존재하지 않습니다.");
                    return null;
                }

                if (grid.AllowUserToAddRows == true)
                {
                    rowCnt = rowCnt - 1;
                }

                for (int i = 0; i < rowCnt; i++)
                {
                    List<string> csvCol = new List<string>();

                    for (int j = 0; j < grid.Columns.Count; j++)
                    {
                        if (grid[j, i].Visible)
                        {
                            string value = grid[j, i].Value == null ? "" : grid[j, i].Value.ToString();
                            csvCol.Add(value);
                        }
                    }
                    string[] csvColArr = csvCol.ToArray();

                    string csvRow = string.Join(",", csvColArr);
                    sb.AppendLine(csvRow);
                }

            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }

            return sb.ToString();
        }

        public static bool saveFile(string path, string fileName, string extenstion, string contents)
        {
            try
            {
                string file = @path + @"\" + fileName + @extenstion;
                using (StreamWriter writer = new StreamWriter(file, false, Encoding.UTF8))
                {
                    writer.Write(contents);
                    writer.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            return true;
        }

        /*
        public static T Clone<T>(this T controlToClone) where T : Control
        {
            PropertyInfo[] prop = typeof(T).GetProperties(BindingFlags.Public|BindingFlags.Instance);

            T instance = Activator.CreateInstance<T>();

            foreach(PropertyInfo propInfo in prop)
            {
                if (propInfo.CanWrite)
                {
                    if (propInfo.Name != "WindowTarget")
                    {
                        propInfo.SetValue(instance, propInfo.GetValue(controlToClone, null), null);
                    }
                }
            }

            return instance;
        }

        */

        public static string createInspectImagePath(string pathHeader, WorkInfoDtl param)
        {
            if (string.IsNullOrEmpty(pathHeader) || string.IsNullOrEmpty(param.HDate))
            {
                return "";
            }
            string y = param.HDate.Substring(0, 4);
            string m = param.HDate.Substring(4, 2);
            string d = param.HDate.Substring(6, 2);
            string inspectData = string.Concat(y, "-", m, "-", d);

            DateTime dt = DateTime.Parse(inspectData);

            string pathYear = @"\" + dt.ToString("yyyy");
            string pathMonth = @"\" + dt.ToString("MM");
            string pathDay = @"\" + dt.ToString("dd");
            string pathTool = string.IsNullOrEmpty(param.Tool) ? "" : @"\" + param.Tool;
            string pathLot = string.IsNullOrEmpty(param.LotNo) ? "" : @"\" + param.LotNo;
            string pathPnlNo = string.IsNullOrEmpty(param.PanelNo) ? "" : @"\" + param.PanelNo;
            string pathLayer = string.IsNullOrEmpty(param.Layer) ? "" : @"\" + param.Layer;
            string pathTime = string.IsNullOrEmpty(param.HTime) ? "" : @"\" + param.HTime;

            string result = pathHeader;
            result += pathYear;
            result += pathMonth;
            result += pathDay;
            result += pathTool;
            result += pathLot;
            result += pathPnlNo;
            result += pathLayer;
            result += @"\IMAGE";
            result += pathTime;

            return result;
        }

        public static string createInspectCsvPath(string pathHeader, WorkInfoDtl param)
        {
            if (string.IsNullOrEmpty(pathHeader) || string.IsNullOrEmpty(param.HDate))
            {
                return "";
            }
            string y = param.HDate.Substring(0, 4);
            string m = param.HDate.Substring(4, 2);
            string d = param.HDate.Substring(6, 2);
            string inspectData = string.Concat(y, "-", m, "-", d);

            DateTime dt = DateTime.Parse(inspectData);

            string pathYear = @"\" + dt.ToString("yyyy");
            string pathMonth = @"\" + dt.ToString("MM");
            string pathDay = @"\" + dt.ToString("dd");
            string pathTool = string.IsNullOrEmpty(param.Tool) ? "" : @"\" + param.Tool;
            string pathLot = string.IsNullOrEmpty(param.LotNo) ? "" : @"\" + param.LotNo;
            string pathPnlNo = string.IsNullOrEmpty(param.PanelNo) ? "" : @"\" + param.PanelNo;
            string pathLayer = string.IsNullOrEmpty(param.Layer) ? "" : @"\" + param.Layer;
            string pathTime = string.IsNullOrEmpty(param.HTime) ? "" : @"\" + param.HTime;

            string result = pathHeader;
            result += pathYear;
            result += pathMonth;
            result += pathDay;
            result += pathTool;
            result += pathLot;
            result += pathPnlNo;
            result += pathLayer;
            result += @"\CSV";
            result += pathTime;

            return result;
        }

        public static string createDrillDataCsvPath(string pathHeader, WorkInfoDtl param)
        {
            if (string.IsNullOrEmpty(pathHeader) || string.IsNullOrEmpty(param.HDate))
            {
                return "";
            }
            string result = pathHeader;
            string pathToolLayer = string.IsNullOrEmpty(param.Tool) ? "" : @"\" + param.Tool + "_" + param.Layer;

            result += pathToolLayer;
            result += @"\0";

            return result;
        }

        public static string createUnitNumberingKey(string strip_x, string strip_y, string unit_x, string unit_y)
        {
            return strip_x + "." + strip_y + "." + unit_x + "." + unit_y;
        }

        public static string createUnitNumberingKey(int strip_x, int strip_y, int unit_x, int unit_y)
        {
            return strip_x + "." + strip_y + "." + unit_x + "." + unit_y;
        }

        public static string createStripNumberingKey(string strip_x, string strip_y)
        {
            return strip_x + "." + strip_y;
        }

        public static string createStripNumberingKey(int strip_x, int strip_y)
        {
            return strip_x + "." + strip_y;
        }

        public static string createUnitNumberingKey(HoleImageHistory Data)
        {
            return Data.StripArray_X + "." + Data.StripArray_Y + "." + Data.UnitArray_X + "." + Data.UnitArray_Y;
        }
    }   
}
