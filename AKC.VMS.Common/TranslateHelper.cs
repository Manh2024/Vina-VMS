using AKC.VMS.Common.DataBase;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.Common
{
    public static class TranslateHelper
    {
        static DataTable tbLanguageData;

        public static bool GetLangData()
        {
            tbLanguageData = DbMethod.LoadTableLangData();
            if (tbLanguageData != null) { return true; }
            return false;
        }
        private static DataRow FindRowByCode(string code)
        {
            if (tbLanguageData.IsNullOrEmpty()) return null;

            var rows = tbLanguageData.Select($"Code = '{code}'");
            if (rows.Length > 0) 
            { 
                return rows[0]; 
            }
            else 
            { 
                return null; 
            }
        }
        private static bool IsExistsCode(string code, out string strTranslated)
        {
            bool isExists = false;
            strTranslated = null;
            var language = CommonData.ProgSetting.Language;
            var rowByCode = FindRowByCode(code);
            if (rowByCode != null)
            {
                isExists = true;
                if ((rowByCode[(int)language] is System.DBNull))
                {
                    //nếu null default là english
                    strTranslated = rowByCode[(int)Language.English].ToString();
                }
                else
                {
                    strTranslated = rowByCode[(int)language].ToString();
                }    
            }

            return isExists;
        }
        public static string Translate(string code)
        {
            if (!IsExistsCode(code, out string strTranslated))
            {
                strTranslated = code;
            }
            return strTranslated;
        }
        public static void TranslateAllControls(Control root)
        {
            foreach (Control control in root.GetAllChildControls())
            {
                string code = control.Name;
                if (IsExistsCode(code, out string strTranslated))
                {
                    control.Text = strTranslated;
                }
            }
        }
    }
}
