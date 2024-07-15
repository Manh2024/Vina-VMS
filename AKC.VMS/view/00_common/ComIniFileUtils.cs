using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace AKC.CommonTools
{
    public static class ComIniFileUtils
    {
        /// <summary>
        /// ini파일을 불러오는 정적 메소드
        /// </summary>
        /// <param name="fileName">읽어들일 ini파일 명</param>
        /// <param name="ini">가져온 ini데이터를 저장한다</param>
        public static void LoadFile(string fileName, ref IniData ini)
        {
            var lines = File.ReadLines(fileName);

            var nowSectionName = string.Empty; // 불러오는 섹션 이름

            // 1즐씩 가져오기
            foreach (var line in lines)
            {
                // 가져온 행이 섹션이라면
                if (Parser.IsSection(line))
                {
                    nowSectionName = Parser.GetSection(line);
                }

                // 가져온 행이 레코드라면
                else if (Parser.IsRecord(line))
                {
                    // 현재 섹션이 비어 있으면 구문 오류
                    if (nowSectionName == string.Empty)
                    {
                        continue;
                    }

                    // 레코드 취득
                    var recordPair = Parser.GetRecord(line);

                    // 키맵에 추가
                    ini.SetParam(nowSectionName, recordPair.Key, recordPair.Value);
                }
            }
        }

        /// <summary>
        /// ini파일을 불러오는 정적 메소드
        /// </summary>
        /// <param name="fileName">읽어들일 ini 파일명</param>
        /// <returns>가져온 ini 데이터</returns>
        public static IniData LoadFile(string fileName)
        {
            var ini = new IniData();
            ComIniFileUtils.LoadFile(fileName, ref ini);

            return ini;
        }

        /// <summary>
        /// ini파일을 불러오는 정적 메소드
        /// </summary>
        /// <param name="fileName">読込むiniファイル名</param>
        /// <param name="filemode">ファイルモード</param>
        /// <param name="fileaccess">ファイルアクセス</param>
        /// <param name="fileshare">ファイル共有</param>
        /// <param name="ini">読込んだiniデータを格納する</param>
        public static void LoadFile(string fileName, FileMode filemode, FileAccess fileaccess, FileShare fileshare, ref IniData ini)
        {
            // 読取り専用でファイル読込み
            string[] lines;
            using (FileStream fs = new FileStream(fileName, filemode, fileaccess, fileshare))
            using (StreamReader sr = new StreamReader(fs))
            {
                // 改行毎に配列に格納
                string texts = sr.ReadToEnd();
                lines = texts.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
            }

            var nowSectionName = string.Empty; // 読み込み中のセクション名

            // 1行ずつ取得
            foreach (var line in lines)
            {
                // 読み込んだ行がセクションなら
                if (Parser.IsSection(line))
                {
                    nowSectionName = Parser.GetSection(line);
                }

                // 読み込んだ行がレコードなら
                else if (Parser.IsRecord(line))
                {
                    // 現在のセクションが空であれば、構文エラー
                    if (nowSectionName == string.Empty)
                    {
                        continue;
                    }

                    // レコード取得
                    var recordPair = Parser.GetRecord(line);

                    // キーマップに追加
                    ini.SetParam(nowSectionName, recordPair.Key, recordPair.Value);
                }
            }
        }

        /// <summary>
        /// ini파일을 읽는 정적 메소드
        /// </summary>
        /// <param name="fileName">読込むiniファイル名</param>
        /// <param name="filemode">ファイルモード</param>
        /// <param name="fileaccess">ファイルアクセス</param>
        /// <param name="fileshare">ファイル共有</param>
        /// <returns>読込んだiniデータ</returns>
        public static IniData LoadFile(string fileName, FileMode filemode, FileAccess fileaccess, FileShare fileshare)
        {
            var ini = new IniData();
            ComIniFileUtils.LoadFile(fileName, filemode, fileaccess, fileshare, ref ini);

            return ini;
        }

        /// <summary>
        /// ini파일을 쓰는 정적 메소드
        /// </summary>
        /// <param name="fileName">書込むiniファイル名</param>
        /// <param name="ini">書込むiniデータ</param>
        public static void SaveFile(string fileName, IniData ini)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// ini파일 해석 클래스
        /// </summary>
        private static class Parser
        {
            /// <summary>섹션명의 정규 표현 패턴</summary>
            private const string SectionPattern = @"^\[\s*(.+?)\s*\]";

            /// <summary>키 명의 정규 표현 패턴</summary>
            private const string RecordPattern = @"^(.+?)\s*=\s*(.+)$";

            /// <summary>
            /// 대상 행이 섹션인지 판정하는 메소드
            /// </summary>
            /// <param name="line">判定する行(文字列)</param>
            /// <returns>true=セクション, false=セクション以外</returns>
            public static bool IsSection(string line)
            {
                // 正規表現チェック
                return Regex.IsMatch(line, Parser.SectionPattern);
            }

            /// <summary>
            /// 대상 행이 키인지 판정하는 메소드
            /// </summary>
            /// <param name="line">判定する行(文字列)</param>
            /// <returns>true=キー, false=キー以外</returns>
            public static bool IsRecord(string line)
            {
                // 正規表現チェック
                return Regex.IsMatch(line, Parser.RecordPattern);
            }

            /// <summary>
            /// 指定の文字列からセクション名を取得するメソッド
            /// </summary>
            /// <param name="line">セクション名を取得する行</param>
            /// <returns>セクション名</returns>
            public static string GetSection(string line)
            {
                // 正規表現チェック
                var match = Regex.Match(line, Parser.SectionPattern);

                return match.Groups[1].Value;
            }

            /// <summary>
            /// 지정된 문자열에서 레코드(키와 값)를 가져오는 메소드
            /// </summary>
            /// <param name="line">レコード(キーと値)を取得する行</param>
            /// <returns>レコード(キーと値)</returns>
            public static KeyValuePair<string, string> GetRecord(string line)
            {
                // 正規表現チェック
                var match = Regex.Match(line, Parser.RecordPattern);

                string ommitTabKey = string.Empty;
                if (match.Groups[1].Value.Substring(0, 1) == "\t")
                {
                    ommitTabKey = match.Groups[1].Value.Substring(1);
                }
                else
                {
                    ommitTabKey = match.Groups[1].Value;
                }

                return new KeyValuePair<string, string>(ommitTabKey, match.Groups[2].Value);
            }
        }
    }

    /// <summary>
    /// ini파일 데이터 조작 클래스
    /// </summary>
    public class IniData
    {
        /// <summary>
        /// ini파일에 지정한 섹션 이름이 존재하지 않을 때 발생하는 예외
        /// </summary>
        public class NotFoundSectionException : Exception
        {
            /// <summary> Constructor </summary>
            /// <param name="sectionName">存在しなかったセクション名</param>
            public NotFoundSectionException(string sectionName)
            {
                this.SectionName = sectionName;
            }

            /// <summary> 存在しなかったセクション名を取得するプロパティ </summary>
            public string SectionName
            {
                get;
                private set;
            }

            /// <summary> 現在の例外の文字列形式を作成して返します。</summary>
            /// <returns>現在の例外の文字列形式。</returns>
            public override string ToString()
            {
                return string.Format("Not found ini-file section.(section:{0})", this.SectionName);
            }
        }

        /// <summary>
        /// ini파일에 지정한 키 이름이 존재하지 않을 때 발생하는 예외
        /// </summary>
        public class NotFoundKeyException : Exception
        {
            /// <summary> コンストラクタ </summary>
            /// <param name="sectionName">セクション名</param>
            /// <param name="keyName">存在しなかったキー名</param>
            public NotFoundKeyException(string sectionName, string keyName)
            {
                this.SectionName = sectionName;
                this.KeyName = keyName;
            }

            /// <summary>
            /// セクション名を取得するプロパティ
            /// </summary>
            public string SectionName
            {
                get;
                private set;
            }

            /// <summary>
            /// 存在しなかったキー名を取得するプロパティ
            /// </summary>
            public string KeyName
            {
                get;
                private set;
            }

            /// <summary>
            /// 現在の例外の文字列形式を作成して返します。
            /// </summary>
            /// <returns>現在の例外の文字列形式。</returns>
            public override string ToString()
            {
                return string.Format("Not found ini-file key.(section:{0}, key:{1})", this.SectionName, this.KeyName);
            }
        }

        /// <summary>iniファイルのセクションとキーの辞書</summary>
        private Dictionary<string, Dictionary<string, string>> dataMap = new Dictionary<string, Dictionary<string, string>>();

        /// <summary>
        /// 保持しているセクションとキーの列挙を取得するメソッド
        /// </summary>
        /// <returns>保持しているセクションとキーの列挙</returns>
        public IEnumerable<KeyValuePair<string, IEnumerable<KeyValuePair<string, string>>>> GetEnumerable()
        {
            foreach (var section in dataMap)
            {
                yield return new KeyValuePair<string, IEnumerable<KeyValuePair<string, string>>>(section.Key, section.Value);
            }
        }

        /// <summary>
        /// セクション名の存在チェックを行うメソッド
        /// </summary>
        /// <param name="section">セクション名</param>
        /// <returns>true=存在する, false=存在しない</returns>
        public bool ContainsSection(string section)
        {
            // INIファイルのセクション名存在チェック
            if (this.dataMap.ContainsKey(section) == false)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 키 이름의 존재 체크를 하는 메소드
        /// </summary>
        /// <param name="section">섹션명</param>
        /// <param name="key">키 명</param>
        /// <returns>true=존재, false=미존재</returns>
        public bool ContainsKey(string section, string key)
        {
            // ini파일의 키 이름 존재 체크
            if (this.dataMap[section].ContainsKey(key) == false)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// ini파일이 지정한 섹션 & 키 값을 가져오는 메소드
        /// </summary>
        /// <param name="section"> 변환 대상 섹션명 </param>
        /// <param name="key"> 변환 대상 키명</param>
        /// <returns> ini 파일의 대상 섹션 & 키에서 얻은 문자열 </returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException"> ini파일에 지정한 섹션 이름이 존재하지 않을 때 발생하는 예외 </exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException"> ini파일에 지정한 키 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        public string GetParamString(string section, string key)
        {
            // 섹션명의 존재 체크
            if (this.ContainsSection(section) == false)
            {
                throw new NotFoundSectionException(section);
            }

            // 키 이름의 존재 체크
            if (this.ContainsKey(section, key) == false)
            {
                throw new NotFoundKeyException(section, key);
            }

            return this.dataMap[section][key];
        }

        /// <summary> ini파일이 지정한 섹션 & 키 값을 가져오는 메소드 </summary>
        /// <param name="section"> 변환 대상 섹션명 </param>
        /// <param name="key"> 변환 대상 키명 </param>
        /// <returns> ini파일의 대상 섹션 & 키에서 변환한 값 </returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException"> ini파일에 지정한 섹션 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException"> ini파일에 지정한 키 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="System.FormatException"> 문자열에서 값으로 변환할 수 없는 경우 발생하는 예외 </exception>
        /// <exception cref="System.OverflowException"> 문자열에서 값으로의 변환이 유효 범위 외의 경우가 발생하는 예외 </exception>
        public short GetParamInt16(string section, string key)
        {
            return Convert.ToInt16(this.GetParamString(section, key));
        }

        /// <summary> ini파일이 지정한 섹션 & 키 값을 가져오는 메소드 </summary>
        /// <param name="section"> 변환 대상 섹션명 </param>
        /// <param name="key"> 변환 대상 키명 </param>
        /// <returns> ini파일의 대상 섹션 & 키에서 변환한 값 </returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException"> ini파일에 지정한 섹션 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException"> ini파일에 지정한 키 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="System.FormatException"> 문자열에서 값으로 변환할 수 없는 경우 발생하는 예외 </exception>
        /// <exception cref="System.OverflowException"> 문자열에서 값으로의 변환이 유효 범위 외의 경우가 발생하는 예외 </exception>
        public int GetParamInt32(string section, string key)
        {
            return Convert.ToInt32(this.GetParamString(section, key));
        }

        /// <summary> ini파일이 지정한 섹션 & 키 값을 가져오는 메소드 </summary>
        /// <param name="section"> 변환 대상 섹션명 </param>
        /// <param name="key"> 변환 대상 키명 </param>
        /// <returns> ini파일의 대상 섹션 & 키에서 변환한 값 </returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException"> ini파일에 지정한 섹션 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException"> ini파일에 지정한 키 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="System.FormatException"> 문자열에서 값으로 변환할 수 없는 경우 발생하는 예외 </exception>
        /// <exception cref="System.OverflowException"> 문자열에서 값으로의 변환이 유효 범위 외의 경우가 발생하는 예외 </exception>
        public long GetParamInt64(string section, string key)
        {
            return Convert.ToInt64(this.GetParamString(section, key));
        }

        /// <summary> ini파일이 지정한 섹션 & 키 값을 가져오는 메소드 </summary>
        /// <param name="section"> 변환 대상 섹션명 </param>
        /// <param name="key"> 변환 대상 키명 </param>
        /// <returns> ini파일의 대상 섹션 & 키에서 변환한 값 </returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException"> ini파일에 지정한 섹션 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException"> ini파일에 지정한 키 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="System.FormatException"> 문자열에서 값으로 변환할 수 없는 경우 발생하는 예외 </exception>
        /// <exception cref="System.OverflowException"> 문자열에서 값으로의 변환이 유효 범위 외의 경우가 발생하는 예외 </exception>
        public ushort GetParamUInt16(string section, string key)
        {
            return Convert.ToUInt16(this.GetParamString(section, key));
        }

        /// <summary> ini파일이 지정한 섹션 & 키 값을 가져오는 메소드 </summary>
        /// <param name="section"> 변환 대상 섹션명 </param>
        /// <param name="key"> 변환 대상 키명 </param>
        /// <returns> ini파일의 대상 섹션 & 키에서 변환한 값 </returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException"> ini파일에 지정한 섹션 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException"> ini파일에 지정한 키 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="System.FormatException"> 문자열에서 값으로 변환할 수 없는 경우 발생하는 예외 </exception>
        /// <exception cref="System.OverflowException"> 문자열에서 값으로의 변환이 유효 범위 외의 경우가 발생하는 예외 </exception>
        public uint GetParamUInt32(string section, string key)
        {
            return Convert.ToUInt32(this.GetParamString(section, key));
        }

        /// <summary> ini파일이 지정한 섹션 & 키 값을 가져오는 메소드 </summary>
        /// <param name="section"> 변환 대상 섹션명 </param>
        /// <param name="key"> 변환 대상 키명 </param>
        /// <returns> ini파일의 대상 섹션 & 키에서 변환한 값 </returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException"> ini파일에 지정한 섹션 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException"> ini파일에 지정한 키 이름이 존재하지 않는 경우 발생하는 예외 </exception>
        /// <exception cref="System.FormatException"> 문자열에서 값으로 변환할 수 없는 경우 발생하는 예외 </exception>
        /// <exception cref="System.OverflowException"> 문자열에서 값으로의 변환이 유효 범위 외의 경우가 발생하는 예외 </exception>
        public ulong GetParamUInt64(string section, string key)
        {
            return Convert.ToUInt64(this.GetParamString(section, key));
        }

        /// <summary> iniファイルの指定したセクション＆キーの値を取得するメソッド </summary>
        /// <param name="section">変換対象のセクション名</param>
        /// <param name="key">変換対象のキー名</param>
        /// <returns>iniファイルの対象セクション＆キーから変換した値</returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException">iniファイルに指定したセクション名が存在しない場合に発生する例外</exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException">iniファイルに指定したキー名が存在しない場合に発生する例外</exception>
        /// <exception cref="System.FormatException">文字列から値への変換ができない場合に発生する例外</exception>
        /// <exception cref="System.OverflowException">文字列から値への変換が有効範囲外の場合に発生する例外</exception>
        public float GetParamSingle(string section, string key)
        {
            return Convert.ToSingle(this.GetParamString(section, key));
        }

        /// <summary> iniファイルの指定したセクション＆キーの値を取得するメソッド </summary>
        /// <param name="section">変換対象のセクション名</param>
        /// <param name="key">変換対象のキー名</param>
        /// <returns>iniファイルの対象セクション＆キーから変換した値</returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException">iniファイルに指定したセクション名が存在しない場合に発生する例外</exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException">iniファイルに指定したキー名が存在しない場合に発生する例外</exception>
        /// <exception cref="System.FormatException">文字列から値への変換ができない場合に発生する例外</exception>
        /// <exception cref="System.OverflowException">文字列から値への変換が有効範囲外の場合に発生する例外</exception>
        public double GetParamDouble(string section, string key)
        {
            return Convert.ToDouble(this.GetParamString(section, key));
        }

        /// <summary> iniファイルの指定したセクション＆キーの値を取得するメソッド </summary>
        /// <param name="section">変換対象のセクション名</param>
        /// <param name="key">変換対象のキー名</param>
        /// <returns>iniファイルの対象セクション＆キーから変換した値</returns>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundSectionException">iniファイルに指定したセクション名が存在しない場合に発生する例外</exception>
        /// <exception cref="AdtecEng.CommonUtils.IniData.NotFoundKeyException">iniファイルに指定したキー名が存在しない場合に発生する例外</exception>
        /// <exception cref="System.FormatException">文字列から値への変換ができない場合に発生する例外</exception>
        /// <exception cref="System.OverflowException">文字列から値への変換が有効範囲外の場合に発生する例外</exception>
        public decimal GetParamDecimal(string section, string key)
        {
            return Convert.ToDecimal(this.GetParamString(section, key));
        }

        /// <summary> iniファイルの指定したセクション＆キーに対応する値を設定するメソッド </summary>
        /// <param name="section">設定対象のセクション名</param>
        /// <param name="key">設定対象のキー名</param>
        /// <param name="data">設定内容</param>
        public void SetParam(string section, string key, object data)
        {
            // 指定したセクションがない場合は新規に登録する
            if (this.ContainsSection(section) == false)
            {
                this.dataMap.Add(section, new Dictionary<string, string>());
            }

            // 指定したキーに値を登録する
            this.dataMap[section][key] = data.ToString();
        }
    }
}
