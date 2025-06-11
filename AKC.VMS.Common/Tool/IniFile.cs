using System;
using System.Collections;
using System.IO;

namespace AKC.VMS.Common.Tool
{
    public class IniFile
    {
        private readonly string Path;
        /// <summary>
        /// Section data.
        /// </summary>
        public Hashtable Sections { get; }
        /// <summary>
        /// Các keys không thuộc section nào.
        /// </summary>
        public Hashtable Keys { get; }

        public IniFile(string path)
        {
            this.Path = new FileInfo(path).FullName;
            Sections = new System.Collections.Hashtable();
            Keys = new System.Collections.Hashtable();
            if (File.Exists(this.Path))
                Parse();
            else
                File.Create(this.Path).Close();
        }
        /// <summary>
        /// Đọc giá trị của file ini với section và key
        /// </summary>
        /// <param name="section">nếu không có section thì set section: null</param>
        /// <param name="key">key</param>
        /// /// <returns>value, nếu không tồn tại thì value = ""</returns>
        public string GetValue(string key, string section = null)
        {
            string value = "";
            if (section == null)
            {
                if (Keys.ContainsKey(key))
                {
                    value = (string)Keys[key];
                }
            }
            else
            {
                var keyTable = (System.Collections.Hashtable)Sections[section];
                if (keyTable != null && keyTable.ContainsKey(key))
                {
                    value = (string)keyTable[key];
                }
            }
            return value;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="section"></param>
        /// <returns>section data type Hashtable, nếu không tồn tại section thì trả về </returns>
        public Hashtable GetSectionData(string section = null)
        {
            if (section == null)
            {
                return Keys;
            }
            else
            {
                return (Hashtable)Sections[section] ?? new Hashtable();
            }
        }
        public void DeleteKey(string key, string section = null)
        {
            if (section == null)
            {
                Keys.Remove(key);
            }
            else
            {
                var keyTable = (Hashtable)Sections[section];
                if (keyTable != null)
                    keyTable.Remove(key);
            }
            this.Save();
        }
        public void DeleteSection(string section = null)
        {
            if (section == null)
            {
                Sections.Clear();
            }
            else
            {
                Sections.Remove(section);
            }
            this.Save();
        }
        public bool ContainsKey(string key, string section = null)
        {
            if (section == null)
            {
                return Keys.ContainsKey(key);
            }
            else
            {
                return ((Hashtable)Sections[section] ?? new Hashtable()).ContainsKey(key);
            }
        }

        /// <summary>
        /// Ghi giá trị vào file ini
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="value">value</param>
        /// <param name="section">Nếu khống có section thì set section: null</param>
        public void Write(string key, string value, string section = null)
        {
            if (section == null)
            {
                Keys[key] = value;
            }
            else
            {
                System.Collections.Hashtable KeyTable;
                if (Sections.ContainsKey(section))
                {
                    KeyTable = (System.Collections.Hashtable)Sections[section];
                }
                else
                {
                    KeyTable = new System.Collections.Hashtable();
                    Sections[section] = KeyTable;
                }
                KeyTable[key] = value;
            }
            this.Save();
        }

        private void Save()
        {
            using (StreamWriter sw = new StreamWriter(this.Path))
            {
                System.Collections.IDictionaryEnumerator Enumerator = Keys.GetEnumerator();
                
                //sw.WriteLine("; Common");
                while (Enumerator.MoveNext())
                {
                    sw.WriteLine("{0} = {1}", Enumerator.Key, Enumerator.Value);
                }
                //sw.WriteLine("; Section");
                Enumerator = Sections.GetEnumerator();
                while (Enumerator.MoveNext())
                {
                    System.Collections.IDictionaryEnumerator Enumerator2nd = ((System.Collections.Hashtable)Enumerator.Value).GetEnumerator();
                    sw.WriteLine("[{0}]", Enumerator.Key);
                    while (Enumerator2nd.MoveNext())
                    {
                        sw.WriteLine("{0} = {1}", Enumerator2nd.Key, Enumerator2nd.Value);
                    }
                }
            }
        }
        private void Parse()
        {
            using (StreamReader sr = new StreamReader(this.Path))
            {
                System.Collections.Hashtable currentSection = null;
                string line, key, value;
                while (null != (line = sr.ReadLine()))
                {
                    int j, i = 0;
                    while (line.Length > i && Char.IsWhiteSpace(line, i)) i++;
                    if (line.Length <= i)
                        continue;
                    if (line[i] == ';')
                        continue;
                    if (line[i] == '[')
                    {
                        string section;
                        j = line.IndexOf(']', i);
                        section = line.Substring(i + 1, j - i - 1).Trim();

                        if (!Sections.ContainsKey(section))
                        {
                            Sections[section] = new System.Collections.Hashtable();
                        }
                        currentSection = (System.Collections.Hashtable)Sections[section];
                        continue;
                    }

                    j = line.IndexOf('=', i);
                    key = line.Substring(i, j - i).Trim();
                    if ((i = line.IndexOf(';', j + 1)) != -1)
                        value = line.Substring(j + 1, i - (j + 1)).Trim();
                    else
                        value = line.Substring(j + 1).Trim();
                    if (currentSection != null)
                    {
                        currentSection[key] = value;
                    }
                    else
                    {
                        Keys[key] = value;
                    }
                }
            }
        }
    }
}
