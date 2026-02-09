using PvfCode.LoggerBase;
using PvfCode.Models.Pvf;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Shapes;

namespace PvfCode.Services
{
    /// <summary>
    /// 脚本文件编译器
    /// </summary>
    public class ScriptFileCompilerOl
    {
        private Ilogger _Logger;

        private Ilogger Logger
        {
            get
            {
                if (_Logger == null) _Logger = AppSetting.Instance.GetService<Ilogger>();
                return _Logger;
            }
        }

        private readonly PvfGroup _pack;

        public ScriptFileCompilerOl(PvfGroup pack)
        {
            _pack = pack;
        }

        #region 反编译脚本文件

        /// <summary>
        ///     反编译脚本文件
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public string Decompile(PvfFile file)
        {
            try
            {
                var main = new StringBuilder("#PVF_File\r\n");
                Decompile(file.Data, file.DataLen, file.FileName, main);
                return main.ToString();
            }
            catch (Exception ex)
            {
                return AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_ReadScriptException") + "\r\n" + ex.Message;
            }
        }

        /// <summary>
        ///     反编译部分脚本文件内容
        /// </summary>
        /// <param name="scriptdata"></param>
        /// <returns></returns>
        public string Decompile(byte[] scriptdata)
        {
            try
            {
                var stringBuilder = new StringBuilder();
                Decompile(scriptdata, scriptdata.Length, "", stringBuilder);
                return stringBuilder.ToString();
            }
            catch (Exception ex)
            {
                return AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_ReadScriptException") + "\r\n" + ex.Message;
            }
        }

        private void Decompile(byte[] bytes, int len, string fileName, StringBuilder main)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                if (bytes != null && len >= 7)
                    for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < len - 4; index += 5)
                    {
                        var type = bytes[index];
                        var data = BitConverter.ToInt32(bytes, index + 1);
                        switch (type)
                        {
                            case 5://[标签] "\r\n" + %s "\r\n"
                                {
                                    //Logger.Error(_pack.Strtable.GetStringItem(data));
                                    main.Append($"\r\n{_pack.Strtable.GetStringItem(data)}\r\n");
                                    continue;
                                }
                            case 10:
                                {
                                    var strlistnum = BitConverter.ToInt32(bytes, index - 4);
                                    var strname = _pack.Strtable.GetStringItem(data);
                                    if (AppSetting.Instance.PvfConfig.AutoConvertStringLink)
                                        main.Append(string.Concat("`",
                                            _pack.Strview.GetStrText(strlistnum, strname, true).Replace("\\n", "\r\n"), "`\r\n"));
                                    else
                                        main.Append(string.Concat("<", strlistnum.ToString(), "::", strname, "`",
                                            _pack.Strview.GetStrText(strlistnum, strname, true), "`>\r\n"));
                                    continue;
                                }
                            case 7: //`字符串`
                                main.Append($"`{_pack.Strtable.GetStringItem(data, true)}`\r\n");
                                continue;
                            case 6: //按键
                            case 8://按键操作符
                                main.Append(string.Concat("{", type.ToString(), "=`", _pack.Strtable.GetStringItem(data, true),
                                    "`}\r\n"));
                                continue;
                            case 3: //没见过的情况 我尝试单字符 "'%d' "
                                main.Append(string.Concat("{", type.ToString(), "=", data, "}\t"));
                                continue;
                            case 4://浮点数
                                main.Append(string.Concat(DataHelper.FormatFloat(BitConverter.ToSingle(bytes, index + 1)), "\t"));
                                continue;
                            case 2: //整数	"%d "
                                main.Append(string.Concat(data.ToString(), "\t"));
                                continue;
                            case 9://国际字符串 "<%d::%s>\r\n"

                                continue;
                            //case 0x0b: //<include> 2020040
                            default:
                                //Logger.Error($"{type.ToString()}----{fileName}----{data}");
                                continue;
                        }
                    }

                main.Append("\r\n");
            }
            else {
                if (bytes != null && len >= 5)
                {
                    using (var ms = new MemoryStream(bytes))
                    using (var reader = new BinaryReader(ms))
                    {
                        while (ms.Position < ms.Length)
                        {
                            byte type = reader.ReadByte();
                            switch (type)
                            {
                                case 0://整数
                                case 1://整数十六进制
                                    //int num = reader.ReadInt32();
                                    //main.AppendFormat("{0}\n", num);
                                    main.Append(string.Concat(reader.ReadInt32(), "\t"));
                                    break;
                                //case 1:
                                //    int num1 = reader.ReadInt32();
                                //    main.AppendFormat("{0}\n", num1.ToString("x"));
                                //    break;
                                case 2://浮点数
                                    float fnum = reader.ReadSingle();
                                    main.AppendFormat("{0}\n", fnum);
                                    break;
                                case 3: //[标签]
                                    main.Append("\r\n");
                                    int stroff1 = reader.ReadInt32();
                                    string str1 = _pack.GetStringByOffset(stroff1);
                                    main.AppendFormat("{0}\r\n", str1);
                                    break;
                                case 5://上挑走这里
                                    int stroff2 = reader.ReadInt32();
                                    string str2 = _pack.GetStringByOffset(stroff2);
                                    //if (str2[0] == '\\' && str2[1] == '\\') break;
                                    main.AppendFormat("{0} ", str2);
                                    break;
                                case 6://`字符串`
                                    int stroff3 = reader.ReadInt32();
                                    //string str3 = _pack.GetStringByOffset(stroff3);
                                    ////if (str3 == " ") break;
                                    //main.AppendFormat("`{0}`\r\n", str3);
                                    main.Append($"`{_pack.Strtable.GetStringItem(stroff3, true)}`\r\n");
                                    break;
                                case 7://逗号 技能按键的& 这种不带``的字符串
                                    uint uintNum = reader.ReadUInt32();
                                    main.AppendFormat("{0} ", uintNum);
                                    break;
                                case 8: //国际化字符串
                                    int stroff4 = reader.ReadInt32();
                                    string str4 = _pack.GetStringByOffset(stroff4);
                                    main.AppendFormat("\n{0}\n", str4);
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }
            }
            
        }

        public Dictionary<string, string> DecompileDic(PvfFile file)
        {
            return DecompileDic(file.Data, file.DataLen);
        }

        private Dictionary<string, string> DecompileDic(byte[] bytes, int len)
        {
            Dictionary<string, StringBuilder> dic = new Dictionary<string, StringBuilder>();
            bool isAdd = false;
            string sectionName = null;

            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                if (bytes != null && len >= 7)
                    for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < len - 4; index += 5)
                    {
                        var type = bytes[index];
                        var data = BitConverter.ToInt32(bytes, index + 1);
                        switch (type)
                        {
                            case 5:
                                {
                                    var sectionVal = _pack.Strtable.GetStringItem(data);
                                    if (sectionVal.Length > 2)
                                    {
                                        if (sectionVal[0] == '[' && sectionVal[1] == '/')
                                        {
                                            //结束
                                            isAdd = false;
                                            sectionName = null;
                                        }
                                        else if (sectionVal[0] == '[')
                                        {
                                            //开始
                                            isAdd = true;
                                            if (!dic.ContainsKey(sectionVal))
                                            {
                                                dic.Add(sectionVal, new StringBuilder());
                                            }
                                            sectionName = sectionVal;
                                        }
                                        else
                                        {
                                            sectionName = null;
                                            isAdd = false;
                                        }
                                    }
                                    else
                                    {
                                        sectionName = null;
                                        isAdd = false;
                                    }

                                    continue;
                                }
                            case 10:
                                {
                                    var strlistnum = BitConverter.ToInt32(bytes, index - 4);
                                    var strname = _pack.Strtable.GetStringItem(data);
                                    if (isAdd)
                                    {
                                        if (AppSetting.Instance.PvfConfig.AutoConvertStringLink)
                                        {
                                            DecompileDicAdd(dic, sectionName, string.Concat("`",
                                               _pack.Strview.GetStrText(strlistnum, strname, true).Replace("\\n", "\r\n"), "`"));
                                        }
                                        else
                                        {
                                            DecompileDicAdd(dic, sectionName, string.Concat("<", strlistnum.ToString(), "::", strname, "`",
                                                _pack.Strview.GetStrText(strlistnum, strname, true), "`>"));
                                        }
                                    }

                                    continue;
                                }
                            case 7:
                                if (isAdd)
                                {
                                    DecompileDicAdd(dic, sectionName, $"`{_pack.Strtable.GetStringItem(data, true)}`");
                                }
                                continue;
                            case 6:
                            case 8:
                                if (isAdd)
                                {
                                    DecompileDicAdd(dic, sectionName, string.Concat("{", type.ToString(), "=`", _pack.Strtable.GetStringItem(data, true),
                                        "`}\r\n"));
                                }
                                continue;
                            case 3:
                                DecompileDicAdd(dic, sectionName, string.Concat("{", type.ToString(), "=", data, "}\t"));
                                continue;
                            case 4:
                                DecompileDicAdd(dic, sectionName, string.Concat(DataHelper.FormatFloat(BitConverter.ToSingle(bytes, index + 1)), "\t"));
                                continue;
                            case 2:
                                DecompileDicAdd(dic, sectionName, string.Concat(data.ToString(), "\t"));
                                continue;
                            case 9:
                                continue;
                            default:
                                continue;
                        }
                    }

                Dictionary<string, string> result = new Dictionary<string, string>();
                StringBuilder bui = new StringBuilder();
                foreach (var item in dic)
                {
                    result.Add(item.Key, item.Value.ToString());
                    bui.AppendLine(item.Key + "\r\n" + item.Value + "\r\n");
                }
                return result;
            }
            else
            {
                // =========================
                // 新版本格式（BinaryReader）
                // =========================
                if (bytes != null && len >= 5)
                {
                    using (var ms = new MemoryStream(bytes))
                    using (var reader = new BinaryReader(ms))
                    {
                        while (ms.Position < ms.Length)
                        {
                            byte type = reader.ReadByte();
                            switch (type)
                            {
                                case 0:
                                case 1:
                                    {
                                        int num = reader.ReadInt32();
                                        if (isAdd)
                                        {
                                            DecompileDicAdd(dic, sectionName, num.ToString() + "\n");
                                        }
                                        break;
                                    }
                                case 2:
                                    {
                                        float fnum = reader.ReadSingle();
                                        if (isAdd)
                                        {
                                            // 和上面 float 处理保持风格一致，必要可以改成 DataHelper.FormatFloat
                                            DecompileDicAdd(dic, sectionName, fnum.ToString() + "\n");
                                        }
                                        break;
                                    }
                                case 3:
                                    {
                                        // 换行 + 字符串（可能是段落标签）
                                        // main.Append("\r\n");
                                        int stroff1 = reader.ReadInt32();
                                        string str1 = _pack.GetStringByOffset(stroff1);

                                        if (!string.IsNullOrEmpty(str1) && str1.Length > 2 && str1[0] == '[')
                                        {
                                            // 段落结束：[/xxx]
                                            if (str1.Length > 2 && str1[0] == '[' && str1[1] == '/')
                                            {
                                                isAdd = false;
                                                sectionName = null;
                                            }
                                            // 段落开始：[xxx]
                                            else
                                            {
                                                isAdd = true;
                                                sectionName = str1;
                                                if (!dic.ContainsKey(sectionName))
                                                {
                                                    dic.Add(sectionName, new StringBuilder());
                                                }
                                            }
                                        }
                                        else
                                        {
                                            // 普通字符串，若当前在段落内则附加
                                            if (isAdd)
                                            {
                                                DecompileDicAdd(dic, sectionName, str1 + "\r\n");
                                            }
                                        }
                                        break;
                                    }
                                case 5:
                                    {
                                        int stroff2 = reader.ReadInt32();
                                        string str2 = _pack.GetStringByOffset(stroff2);
                                        if (isAdd)
                                        {
                                            DecompileDicAdd(dic, sectionName, str2 + " ");
                                        }
                                        break;
                                    }
                                case 6:
                                    {
                                        int stroff3 = reader.ReadInt32();
                                        string str3 = _pack.GetStringByOffset(stroff3);
                                        if (isAdd)
                                        {
                                            DecompileDicAdd(dic, sectionName, $"`{str3}`\r\n");
                                        }
                                        break;
                                    }
                                case 7:
                                    {
                                        uint uintNum = reader.ReadUInt32();
                                        if (isAdd)
                                        {
                                            DecompileDicAdd(dic, sectionName, uintNum.ToString() + " ");
                                        }
                                        break;
                                    }
                                case 8:
                                    {
                                        int stroff4 = reader.ReadInt32();
                                        string str4 = _pack.GetStringByOffset(stroff4);

                                        if (!string.IsNullOrEmpty(str4) && str4.Length > 2 && str4[0] == '[')
                                        {
                                            // 同样按照 [xxx] / [/xxx] 作为段落开始/结束
                                            if (str4.Length > 2 && str4[0] == '[' && str4[1] == '/')
                                            {
                                                isAdd = false;
                                                sectionName = null;
                                            }
                                            else
                                            {
                                                isAdd = true;
                                                sectionName = str4;
                                                if (!dic.ContainsKey(sectionName))
                                                {
                                                    dic.Add(sectionName, new StringBuilder());
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (isAdd)
                                            {
                                                DecompileDicAdd(dic, sectionName, "\n" + str4 + "\n");
                                            }
                                        }
                                        break;
                                    }
                                default:
                                    // 其他 type 暂时忽略
                                    break;
                            }
                        }
                    }
                }

                // 汇总为 Dictionary<string, string>
                Dictionary<string, string> result = new Dictionary<string, string>();
                foreach (var item in dic)
                {
                    result.Add(item.Key, item.Value.ToString());
                }
                return result;
            }
        }

        

        private void DecompileDicAdd(Dictionary<string, StringBuilder> dic, string key, string val)
        {
            if (key == null)
            {
                return;
            }
            if (dic.TryGetValue(key, out var bui))
            {
                bui.Append(val);
            }
        }

        #endregion 反编译脚本文件

        #region 编译脚本文件

        /// <summary>
        ///     编译脚本文件(出现错误返回null)
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="scriptText"></param>
        /// <returns></returns>
        public byte[] Compile(PvfFile obj, string scriptText, bool compileChinaScriptFile = false)
        {
            var stream = new MemoryStream();
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85) {
                stream.WriteByte(176);
                stream.WriteByte(208); //Script File Header
            }
            
            var result = Compile(obj.FileName, scriptText, false, stream, compileChinaScriptFile);
            var errorList = new List<ErrorItem>();

            foreach (var errorItem in result)
            {
                errorItem.Description = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_UnknownData"), errorItem.Input);
            }

            if (errorList.Count == 0)
                return stream.ToArray();
            Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_ScriptCompilerError"), result.Count));

            Logger.Error(result);
            return null;
        }

        /// <summary>
        ///     编译脚本内容
        /// </summary>
        /// <param name="scriptText"></param>
        /// <param name="readOnly"></param>
        /// <returns></returns>
        public (bool success, byte[] data) EncryptScriptText(string scriptText, bool readOnly, bool notShowError = false)
        {
            var stream = new MemoryStream();
            var result = Compile("", scriptText, readOnly, stream, false);
            if (result.Count > 0)
            {
                if (!notShowError)
                {
                    Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_ScriptCompilerError2"), result.Count));
                    Logger.Error(result);
                }
            }

            return (result.Count == 0, stream.ToArray());
        }

        /// <summary>
        /// 空洞提交
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private static string HnadScriptContent(string content)
        {
            if (content == null) return string.Empty;

            try
            {
                // ========== 阶段1：规则处理 ==========
                //content = content.Replace("<include>", "[equipment ani script]\r\n");
                content = Regex.Replace(content, @"//[^\r\n]*", "\r\n");
                content = Regex.Replace(content, @"(\[name\])<", "$1\r\n<");
                content = Regex.Replace(content, @"\]\s", "]\t\r\n");
                //content = content.Replace(">", "``>\t");

                // ========== 阶段2：空格 -> 制表符（排除 [] 与 `...` 内），且折叠多余制表符 ==========
                bool inTag = false;
                bool inBacktick = false;
                bool lastWasTabOutside = false;
                var sb = new StringBuilder(content.Length);

                foreach (char c in content)
                {
                    if (c == '[')
                    {
                        inTag = true;
                        lastWasTabOutside = false;
                        sb.Append(c);
                        continue;
                    }
                    if (c == ']')
                    {
                        inTag = false;
                        lastWasTabOutside = false;
                        sb.Append(c);
                        continue;
                    }
                    if (c == '`')
                    {
                        inBacktick = !inBacktick;
                        lastWasTabOutside = false;
                        sb.Append(c);
                        continue;
                    }

                    if (!inTag && !inBacktick)
                    {
                        if (c == ' ')
                        {
                            if (!lastWasTabOutside)
                            {
                                sb.Append('\t');
                                lastWasTabOutside = true;
                            }
                            continue;
                        }
                        else if (c == '\t')
                        {
                            if (!lastWasTabOutside)
                            {
                                sb.Append('\t');
                                lastWasTabOutside = true;
                            }
                            continue;
                        }
                        else
                        {
                            sb.Append(c);
                            lastWasTabOutside = false;
                            continue;
                        }
                    }
                    else
                    {
                        sb.Append(c);
                        if (c == '\n' || c == '\r') lastWasTabOutside = false;
                    }
                }

                string processed = sb.ToString();

                // ========== 阶段3：删除空行 ==========
                var lines = processed.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
                var sbFinal = new StringBuilder();
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue; // 跳过空行
                    sbFinal.AppendLine(line);
                }
                return sbFinal.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception("空洞HnadScriptContent error:" + ex.Message, ex);
            }
        }
        public static byte ConvertOldTypeToNew(byte oldType)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                return oldType;
            }
            else { 
                return oldType switch
                {
                    2 => 0,
                    3 => 1,
                    4 => 2,
                    5 => 3,
                    6 => 5,
                    7 => 6,
                    8 => 7,
                    9 => 8,
                    _ => oldType // 未知类型保持不变
                };
            }
                
        }
        // 处理空格
        private static string ReplaceSpaceWithTab(string data)
        {
            if (string.IsNullOrEmpty(data))
                return data;

            StringBuilder newData = new StringBuilder();
            bool inTag = false;
            bool inBacktick = false;
            StringBuilder tagName = new StringBuilder();

            foreach (char c in data)
            {
                if (c == '[')
                {
                    inTag = true;
                    newData.Append(c);
                    tagName.Clear();
                }
                else if (c == ']')
                {
                    inTag = false;
                    newData.Append(c);
                    tagName.Clear();
                }
                else if (c == '`')
                {
                    inBacktick = !inBacktick;  // 进入 / 离开 `
                    newData.Append(c);
                }
                else if (inTag)
                {
                    tagName.Append(c);
                    newData.Append(c);
                }
                else if (inBacktick)
                {
                    // backtick 内原样保留
                    newData.Append(c);
                }
                else
                {
                    if (c == ' ')
                        newData.Append('\t'); // 空格 → Tab
                    else
                        newData.Append(c);
                }
            }

            return newData.ToString();
        }
        //private static List<string> SafeSplitLines(string text)
        //{
        //    List<string> result = new List<string>();
        //    StringBuilder current = new StringBuilder();

        //    bool inTag = false;        // [xxx] 内
        //    bool inBacktick = false;   // `xxx` 内

        //    for (int i = 0; i < text.Length; i++)
        //    {
        //        char c = text[i];

        //        // ----------- 检测进入/离开 tag ----------
        //        if (c == '[')
        //        {
        //            inTag = true;
        //            current.Append(c);
        //            continue;
        //        }
        //        if (c == ']')
        //        {
        //            inTag = false;
        //            current.Append(c);
        //            continue;
        //        }

        //        // ----------- 检测进入/离开 backtick ----------
        //        if (c == '`')
        //        {
        //            inBacktick = !inBacktick;
        //            current.Append(c);
        //            continue;
        //        }

        //        // ----------- 处理换行 ----------
        //        if ((c == '\n' || c == '\r') && !inTag && !inBacktick)
        //        {
        //            // 标准换行 ↓
        //            if (current.Length > 0)
        //                result.Add(current.ToString());

        //            current.Clear();

        //            // 跳过 \r\n 中的 \n
        //            if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
        //                i++;

        //            continue;
        //        }

        //        // 普通字符
        //        current.Append(c);
        //    }

        //    // 最后一行
        //    if (current.Length > 0)
        //        result.Add(current.ToString());

        //    return result;
        //}
        private static List<string> SafeSplitLines(string text)
        {
            List<string> firstPass = new List<string>();
            StringBuilder current = new StringBuilder();

            bool inTag = false;        // [xxx]
            bool inBacktick = false;   // `xxx`

            // ---------- 第一阶段：按规则分割 ----------
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (c == '[')
                {
                    inTag = true;
                    current.Append(c);
                    continue;
                }
                if (c == ']')
                {
                    inTag = false;
                    current.Append(c);
                    continue;
                }
                if (c == '`')
                {
                    inBacktick = !inBacktick;
                    current.Append(c);
                    continue;
                }

                if ((c == '\n' || c == '\r') && !inTag && !inBacktick)
                {
                    if (current.Length > 0)
                        firstPass.Add(current.ToString());

                    current.Clear();

                    if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                        i++;

                    continue;
                }

                current.Append(c);
            }

            if (current.Length > 0)
                firstPass.Add(current.ToString());

            // ---------- 第二阶段：对每行进行 Title/NobleSky.ani 样式再次分割 ----------
            List<string> finalList = new List<string>();
            foreach (var line in firstPass)
                ApplySecondarySplit(line, finalList);

            return finalList;
        }


        private static void ApplySecondarySplit(string line, List<string> output)
        {
            if (string.IsNullOrEmpty(line))
            {
                output.Add(line);
                return;
            }

            int tagEnd = line.IndexOf(']');
            bool insideBacktick = false;

            // ---------- 判断 ] 是否在反引号 ` 内 ----------
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '`')
                    insideBacktick = !insideBacktick;

                if (i == tagEnd)
                    break;
            }

            // ---------- 如果存在 [] 并且不在 ` 内 → 切行 ----------
            if (tagEnd >= 0 && !insideBacktick)
            {
                string before = line.Substring(0, tagEnd + 1); // [xxx]
                string after = line.Substring(tagEnd + 1);     // 剩余部分

                output.Add(before);

                if (!string.IsNullOrWhiteSpace(after))
                    after = AddTabAfterBacktickSet(after);

                if (!string.IsNullOrWhiteSpace(after))
                    output.Add(after);

                return;
            }

            // ---------- 没有 [] 或在反引号内 → 直接处理反引号部分 ----------
            string processed = AddTabAfterBacktickSet(line);
            output.Add(processed);
        }


        /// <summary>
        /// 在成对反引号 ``xxx`` 的结束 ` 后自动加 \t
        /// </summary>
        private static string AddTabAfterBacktickSet(string line)
        {
            if (string.IsNullOrEmpty(line))
                return line;

            int first = line.IndexOf('`');
            if (first < 0)
                return line;

            int second = line.IndexOf('`', first + 1);
            if (second < 0)
                return line;

            int next = second + 1;

            // 如果后面已经是 \t / \r / \n / } 就不插入
            if (next < line.Length)
            {
                char ch = line[next];
                if (ch == '\t' || ch == '\r' || ch == '\n' || ch == '}' || ch == '>')
                    return line;
            }

            // 否则插入 \t
            return line.Insert(next, "\t");
        }

        private static List<string> SplitTabsIgnoreBacktick(string line)
        {
            List<string> list = new List<string>();
            StringBuilder current = new StringBuilder();
            bool inBacktick = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '`')
                {
                    inBacktick = !inBacktick; // 切换状态
                    current.Append(c);
                    continue;
                }

                if (c == '\t' && !inBacktick)
                {
                    // 在反引号外 → 切割
                    list.Add(current.ToString());
                    current.Clear();
                    continue;
                }

                current.Append(c);
            }

            // 最后一段
            if (current.Length > 0)
                list.Add(current.ToString());

            return list;
        }


        /// <summary>
        ///     尝试编译并返回错误数据 //保存文件
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="scriptText"></param>
        /// <param name="readOnly"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        private List<ErrorItem> Compile(string fileName, string scriptText, bool readOnly, Stream stream, bool compileChinaScriptFile)
        {
            
            //scriptText = new Regex(@"<(.*)::(.*)`.*`>").Replace(scriptText, "\t<$1::$2``>\t");
            scriptText = new Regex(@"<(\d+::.+?)`.+?`>").Replace(scriptText, @"<$1``>");
            //scriptText = HnadScriptContent(scriptText);
            var strArr = SafeSplitLines(scriptText).ToArray();
            //var strArr = scriptText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).ToArray();
            var count = strArr.Length;
            var errorList = new List<ErrorItem>();
            var temp = "";
            for (var i = 0; i < count; i++)
            {
                var header = strArr[i].ToLower();

                if (header == "#pvf_file" || header == "#pvf_file_add" || strArr[i] == "")
                    continue;
                //if (!string.IsNullOrEmpty(strArr[i]))
                //{
                //    int index = strArr[i].IndexOf("//");
                //    if (index >= 0)
                //    {
                //        strArr[i] = strArr[i].Substring(0, index);
                //    }
                //}
                if (!string.IsNullOrEmpty(strArr[i]))
                {
                    int index = strArr[i].IndexOf("//");
                    if (index >= 0)
                    {
                        int backtickCount = 0;
                        for (int j = 0; j < index; j++)
                        {
                            if (strArr[i][j] == '`')
                                backtickCount++;
                        }

                        // 不在 `` 内（反引号数量为偶数）才替换
                        if ((backtickCount & 1) == 0)
                        {
                            strArr[i] = strArr[i].Substring(0, index);
                        }
                    }
                }

                var processedLine = ReplaceSpaceWithTab(strArr[i]);// 处理空格
                var lstStrings = SplitTabsIgnoreBacktick(processedLine)
                     .Where(s => !string.IsNullOrWhiteSpace(s))
                     .ToList();


                //var lstStrings = strArr[i].Split(new[] { "\t" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var str in lstStrings)
                {
                    string item = str; // 新变量，可以改

                    

                    temp += item;
                    if(temp == "")
                        continue;
                    //if (temp.IndexOf("[") != -1)
                    //{
                    //    temp = temp.Trim();
                    //}
                    var (type, data) = readOnly ? CompileItemReadOnly(temp) : compileChinaScriptFile ? CompileItemTargetIsChina(temp) : CompileItem(temp);
                    switch (type)
                    {
                        case 0:
                            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
                            {
                                continue;
                            }
                            else {
                                break;
                            }
                        case 10:
                            if (compileChinaScriptFile)
                            {
                                CompileType10ChinaItem(temp, stream, readOnly);
                            }
                            else
                            {
                                CompileType10Item(temp, stream, readOnly);
                            }
                            //compileChinaScriptFile? CompileType10ChinaItem(temp, stream, readOnly): CompileType10Item(temp, stream, readOnly)
                            //CompileType10Item(compileChinaScriptFile ? temp.Substring(1, temp.Length - 2) : temp, stream, readOnly);
                            temp = "";
                            continue;
                        case 81:
                            temp += "\r\n";
                            continue;
                        case 255:
                            errorList.Add(new ErrorItem(temp, i + 1, fileName));
                            temp = "";
                            continue;
                    }

                    stream.WriteByte(type);
                    stream.Write(data, 0, 4);
                    temp = "";
                }
            }

            return errorList;
           
        }

        #endregion 编译脚本文件

        #region 编译单个项目

        /// <summary>
        ///     编译单个项目
        /// </summary>
        /// <param name="itemData"></param>
        /// <returns></returns>
        private (byte type, byte[] data) CompileItem(string itemData)
        {
            byte[] data;
            byte type;
            //if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            //{
                switch (itemData[0])
                {
                    case '[' when itemData[itemData.Length - 1] == ']':
                        {
                            type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection;
                            var numIndex = _pack.Strtable.GetStringTableId(itemData);
                            data = BitConverter.GetBytes(
                                (uint)(numIndex == -1 ? _pack.Strtable.AddStringItem(itemData) : numIndex));
                            break;
                        }
                    case '<' when itemData[itemData.Length - 1] == '>':
                        type = 10;
                        data = BitConverter.GetBytes(0);
                        break;

                    case '`' when itemData[itemData.Length - 1] == '`':
                        {
                            type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeString;
                            var str = DataHelper.GetDataFromFormat(itemData, "`", "`");
                            var num2 = _pack.Strtable.GetStringTableId(str);
                            data = BitConverter.GetBytes((uint)(num2 != -1 ? num2 : _pack.Strtable.AddStringItem(str)));

                            break;
                        }
                    //处理特殊项目
                    case '{' when itemData[itemData.Length - 1] == '}':
                        {
                            var str1 = DataHelper.GetDataFromFormat(itemData, "{", "=");
                            var str2 = DataHelper.GetDataFromFormat(itemData, "=", "}");
                            byte.TryParse(str1, out type);
                            data = BitConverter.GetBytes(0);
                            if (AppSetting.Instance.PvfConfig.DefaultVersionType != Models.Pvf.Enums.PvfVersionType.V70_85)
                            {
                                if (type == 6)
                                    type = 5;
                                if (type == 8)
                                    type = 7;
                            }
                            if (type == 0)
                                return (type, data);
                            if (str2[0] != '`' || str2[str2.Length - 1] != '`')
                            {
                                var sParse = int.TryParse(str2, out var tmp);
                                data = BitConverter.GetBytes(tmp);
                                if (!sParse) type = 255;
                            }
                            else
                            {
                                var str3 = DataHelper.GetDataFromFormat(str2, "`", "`");
                                if (string.IsNullOrEmpty(str3))
                                {
                                    str3 = " ";
                                }
                                var num3 = _pack.Strtable.GetStringTableId(str3);
                                data = BitConverter.GetBytes((uint)(num3 != -1 ? num3 : _pack.Strtable.AddStringItem(str3)));
                            }
                            break;
                        }
                    case '`':
                        type = 81;
                        data = BitConverter.GetBytes(0);
                        break;

                    default:
                        {
                            if (itemData.IndexOf('.') < 0)
                            {
                                type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeInt;
                                var sParse = int.TryParse(itemData, out var tmp); //处理整数
                                data = BitConverter.GetBytes(tmp);
                                if (!sParse) type = 255;
                            }
                            else
                            {
                                type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeFloat;
                                var sParse = float.TryParse(itemData, out var f);
                                data = BitConverter.GetBytes(f);
                                if (!sParse)
                                    type = 255;
                            }
                            break;
                        }
                }

                return (type, data);
            //}
            //else {
            //    string line = itemData;
            //    if (int.TryParse(line, out _))
            //    {
            //        type = 0;
            //        int info = int.Parse(line);
            //        data = BitConverter.GetBytes(info);
            //        return (type, data);

            //    }
            //    else if (uint.TryParse(line, out _))
            //    {
            //        type = 1;
            //        int info = int.Parse(line);
            //        data = BitConverter.GetBytes(info);
            //        return (type, data);

            //    }
            //    else if (float.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            //    {
            //        type = 2;
            //        float info = float.Parse(line);
            //        data = BitConverter.GetBytes(info);
            //        return (type, data);
            //    }
            //    else if (line == "," && AppSetting.Instance.pvfPackKey.version == "90")
            //    {
            //        type = 7;
            //        uint info = _pack.Strtable.all_string_info[line];
            //        data = BitConverter.GetBytes(info);
            //        return (type, data);
            //    }
            //    else
            //    {
            //        if (_pack.Strtable.all_string_info.ContainsKey(line.Replace("`", "")))
            //        {
            //            if (line[0] == '[')
            //            {
            //                type = 3;
            //                uint info = _pack.Strtable.all_string_info[line];
            //                data = BitConverter.GetBytes(info);
            //                return (type, data);

            //            }
            //            else if (_pack.IsAscii(line))
            //            {
            //                if (line[0] == '`')
            //                {
            //                    type = 6;
            //                    uint info = _pack.Strtable.all_string_info[line.Replace("`", "")];
            //                    data = BitConverter.GetBytes(info);
            //                    //memoryStream.Write(byteArray, 0, byteArray.Length);
            //                    return (type, data);
            //                }
            //                else
            //                {
            //                    type = 5;
            //                    if (line[0] == ',')
            //                    {
            //                        type = 7;
            //                    }
            //                    var str1 = DataHelper.GetDataFromFormat(itemData, "{", "=");
            //                    var str2 = DataHelper.GetDataFromFormat(itemData, "=", "}");
            //                    byte.TryParse(str1, out type);
            //                    data = BitConverter.GetBytes(0);
            //                    if (type == 6)
            //                        type = 5;
            //                    if (type == 8)
            //                        type = 7;
            //                    if (type == 0)
            //                        return (type, data);
            //                    if (str2[0] != '`' || str2[str2.Length - 1] != '`')
            //                    {
            //                        var sParse = int.TryParse(str2, out var tmp);
            //                        data = BitConverter.GetBytes(tmp);
            //                        if (!sParse) type = 255;
            //                    }
            //                    else
            //                    {
            //                        var str3 = DataHelper.GetDataFromFormat(str2, "`", "`");
            //                        if (string.IsNullOrEmpty(str3))
            //                        {
            //                            str3 = " ";
            //                        }
            //                        uint info = _pack.Strtable.all_string_info[str3];
            //                        //var num3 = _pack.Strtable.GetStringTableId(str3);
            //                        data = BitConverter.GetBytes(info);
            //                    }
            //                    //memoryStream.WriteByte(5);
            //                    //uint info = _pack.Strtable.all_string_info[line];
            //                    //data = BitConverter.GetBytes(info);
            //                    //var num2 = _pack.Strtable.GetStringTableId(str);
            //                    //data = BitConverter.GetBytes((uint)(info));
            //                    //memoryStream.Write(byteArray, 0, byteArray.Length);
            //                    return (type, data);
            //                }
            //            }
            //            else
            //            {
            //                if (line[0] == '`')
            //                {
            //                    type = 6;
            //                    //memoryStream.WriteByte(6);
            //                    uint info = _pack.Strtable.all_string_info[line.Replace("`", "")];
            //                    data = BitConverter.GetBytes(info);
            //                    //memoryStream.Write(byteArray, 0, byteArray.Length);
            //                    return (type, data);
            //                }
            //                else
            //                {
            //                    type = 6;
            //                    //memoryStream.WriteByte(5);
            //                    uint info = _pack.Strtable.all_string_info[line];
            //                    data = BitConverter.GetBytes(info);
            //                    //memoryStream.Write(byteArray, 0, byteArray.Length);
            //                    return (type, data);
            //                }
            //            }
            //        }
            //        else
            //        {
            //            if (line[0] == '[')
            //            {
            //                type = 3;
            //                int off = (int)_pack.AddStringToPackString(line);

            //                //memoryStream.WriteByte(3);
            //                data = BitConverter.GetBytes(off);
            //                if (!_pack.Strtable.all_string_info.ContainsKey(line))
            //                    _pack.Strtable.all_string_info.Add(line, (uint)off);
            //                //memoryStream.Write(byteArray, 0, byteArray.Length);
            //                return (type, data);
            //            }
            //            else if (_pack.IsAscii(line))
            //            {
            //                if (line[0] == '`')
            //                {
            //                    type = 6;
            //                    string temp_line = line.Replace("`", "");
            //                    //memoryStream.WriteByte(6);
            //                    int off = (int)_pack.AddStringToPackString(temp_line);
            //                    data = BitConverter.GetBytes(off);
            //                    if (!_pack.Strtable.all_string_info.ContainsKey(line.Replace("`", "")))
            //                        _pack.Strtable.all_string_info.Add(line.Replace("`", ""), (uint)off);
            //                    //memoryStream.Write(byteArray, 0, byteArray.Length);
            //                    return (type, data);
            //                }
            //                else
            //                {
            //                    //type = 5;
            //                    //int off = (int)_pack.AddStringToPackString(line);
            //                    //data = BitConverter.GetBytes(off);
            //                    //memoryStream.WriteByte(5);
            //                    //memoryStream.Write(byteArray, 0, byteArray.Length);
            //                    type = 5;
            //                    if (line[0] == ',')
            //                    {
            //                        type = 7;
            //                    }
            //                    var str1 = DataHelper.GetDataFromFormat(itemData, "{", "=");
            //                    var str2 = DataHelper.GetDataFromFormat(itemData, "=", "}");
            //                    byte.TryParse(str1, out type);
            //                    if(type == 6)
            //                        type = 5;
            //                    if (type == 8)
            //                        type = 7;
            //                    data = BitConverter.GetBytes(0);
            //                    if (type == 0)
            //                        return (type, data);
            //                    if (str2[0] != '`' || str2[str2.Length - 1] != '`')
            //                    {
            //                        var sParse = int.TryParse(str2, out var tmp);
            //                        data = BitConverter.GetBytes(tmp);
            //                        if (!sParse) type = 255;
            //                    }
            //                    else
            //                    {
            //                        var str3 = DataHelper.GetDataFromFormat(str2, "`", "`");
            //                        if (string.IsNullOrEmpty(str3))
            //                        {
            //                            str3 = " ";
            //                        }
            //                        uint info = _pack.Strtable.all_string_info[str3];
            //                        //var num3 = _pack.Strtable.GetStringTableId(str3);
            //                        data = BitConverter.GetBytes((uint)(info != -1 ? info : _pack.AddStringToPackString(str3)));
            //                    }
            //                    return (type, data);
            //                }
            //            }
            //            else
            //            {
            //                if (line[0] == '`')
            //                {
            //                    type = 6;
            //                    string temp_line = line.Replace("`", "");
            //                    int off = (int)_pack.AddStringToPackString(temp_line);
            //                    //memoryStream.WriteByte(6);
            //                    data = BitConverter.GetBytes(off);
            //                    if (!_pack.Strtable.all_string_info.ContainsKey(line.Replace("`", "")))
            //                        _pack.Strtable.all_string_info.Add(line.Replace("`", ""), (uint)off);
            //                    //memoryStream.Write(byteArray, 0, byteArray.Length);
            //                    return (type, data);
            //                }
            //                else
            //                {
            //                    type = 0;
            //                    string temp_line = line + "\0";
            //                    int off = (int)_pack.AddStringToPackString(line);
            //                    //memoryStream.WriteByte(5);
            //                    data = BitConverter.GetBytes(off);

            //                    if (!_pack.Strtable.all_string_info.ContainsKey(line))
            //                        _pack.Strtable.all_string_info.Add(line, (uint)off);
            //                    //memoryStream.Write(byteArray, 0, byteArray.Length);
            //                    return (type, data);
            //                }
            //            }
            //        }
            //    }
            //    return (type, data);
            //}
        
        }

        /// <summary>
        ///     编译单个项目（只读）
        /// </summary>
        /// <param name="itemData"></param>
        /// <returns></returns>
        private (byte type, byte[] data) CompileItemReadOnly(string itemData)
        {
            byte type = 255;
            var data = BitConverter.GetBytes(0);
            if (string.IsNullOrEmpty(itemData))
                return (type, data);
            switch (itemData[0])
            {
                case '[' when itemData[itemData.Length - 1] == ']':
                    {
                        var num1 = _pack.Strtable.GetStringTableId(itemData);
                        if (num1 == -1)
                            return (type, data);
                        type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection;
                        data = BitConverter.GetBytes((uint)num1);
                        break;
                    }
                case '<' when itemData[itemData.Length - 1] == '>':
                    type = 10;
                    data = BitConverter.GetBytes(0);
                    break;

                case '`' when itemData[itemData.Length - 1] == '`':
                    {
                        var str = DataHelper.GetDataFromFormat(itemData, "`", "`");
                        var num2 = _pack.Strtable.GetStringTableId(str);
                        if (num2 == -1)
                            return (type, data);
                        type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeString;
                        data = BitConverter.GetBytes((uint)num2);
                        break;
                    }
                //处理特殊项目
                case '{' when itemData[itemData.Length - 1] == '}':
                    {
                        var str1 = DataHelper.GetDataFromFormat(itemData, "{", "=");
                        var str2 = DataHelper.GetDataFromFormat(itemData, "=", "}");
                        byte.TryParse(str1, out type);
                        if (AppSetting.Instance.PvfConfig.DefaultVersionType != Models.Pvf.Enums.PvfVersionType.V70_85)
                        {
                            if (type == 6)
                                type = 5;
                            if (type == 8)
                                type = 7;
                        }
                        if (type == 0)
                            return (type, data);
                        if (str2[0] != '`' || str2[str2.Length - 1] != '`')
                        {
                            int.TryParse(str2, out var tmp);
                            data = BitConverter.GetBytes(tmp);
                        }
                        else
                        {
                            var str3 = DataHelper.GetDataFromFormat(str2, "`", "`");
                            var num3 = _pack.Strtable.GetStringTableId(str3);
                            if (num3 != -1) data = BitConverter.GetBytes((uint)num3);
                        }

                        break;
                    }
                default:
                    {
                        if (itemData.IndexOf('.') < 0) //处理整数
                        {
                            type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeInt;
                            int.TryParse(itemData, out var tmp);
                            data = BitConverter.GetBytes(tmp);
                        }
                        else
                        {
                            type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeFloat;
                            var sParse = float.TryParse(itemData, out var f);
                            data = BitConverter.GetBytes(f);
                            if (!sParse)
                                type = 255;
                        }

                        break;
                    }
            }

            return (type, data);
        }

        /// <summary>
        ///     编译Type10
        /// </summary>
        /// <param name="item"></param>
        /// <param name="stream"></param>
        /// <param name="isReadonly"></param>
        private void CompileType10Item(string item, Stream stream, bool isReadonly)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                var strid = DataHelper.GetDataFromFormat(item, "<", "::"); //取得id
                uint.TryParse(strid, out var num);
                var strname = DataHelper.GetDataFromFormat(item, "::", "`"); //取得名称
                stream.WriteByte(9);
                stream.Write(BitConverter.GetBytes(num), 0, 4);
                stream.WriteByte(10);
                var strcode = _pack.Strtable.GetStringTableId(strname); //获取StringTable项目
                if (strcode != -1)
                    stream.Write(BitConverter.GetBytes((uint)strcode), 0, 4);
                else if (!isReadonly)
                    stream.Write(BitConverter.GetBytes((uint)_pack.Strtable.AddStringItem(strname)), 0, 4); //添加项目
                else
                    stream.Write(BitConverter.GetBytes(0u), 0, 4);
            }
            else {
                //var strid = DataHelper.GetDataFromFormat(item, "<", "::"); //取得id
                //uint.TryParse(strid, out var num);
                //var strname = DataHelper.GetDataFromFormat(item, "::", "`"); //取得名称
                stream.WriteByte(8);
                if (item.EndsWith("``>"))
                {
                    item = item.Substring(0, item.Length - 3) + ">";
                    // -3 删除“``>”，再补一个 “>”
                }
                //stream.Write(BitConverter.GetBytes(num), 0, 4);
                //stream.WriteByte(10);
                var strcode = _pack.Strtable.GetStringTableId(item); //获取StringTable项目
                if (strcode != -1)
                    stream.Write(BitConverter.GetBytes((uint)strcode), 0, 4);
                else if (!isReadonly)
                    stream.Write(BitConverter.GetBytes((uint)_pack.Strtable.AddStringItem(item)), 0, 4); //添加项目
                else
                    stream.Write(BitConverter.GetBytes(0u), 0, 4);
            }

            
        }

        /// <summary>
        /// 编译国服字符串
        /// </summary>
        /// <param name="item"></param>
        /// <param name="stream"></param>
        /// <param name="isReadonly"></param>
        private void CompileType10ChinaItem(string item, Stream stream, bool isReadonly)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                var strid = DataHelper.GetDataFromFormat(item, "<", "::"); //取得id
                uint.TryParse(strid, out var num);
                var strname = DataHelper.GetDataFromFormat(item, "::", ">"); //取得名称
                stream.WriteByte(9);
                stream.Write(BitConverter.GetBytes(num), 0, 4);
                stream.WriteByte(10);
                var strcode = _pack.Strtable.GetStringTableId(strname); //获取StringTable项目
                if (strcode != -1)
                    stream.Write(BitConverter.GetBytes((uint)strcode), 0, 4);
                else if (!isReadonly)
                    stream.Write(BitConverter.GetBytes((uint)_pack.Strtable.AddStringItem(strname)), 0, 4); //添加项目
                else
                    stream.Write(BitConverter.GetBytes(0u), 0, 4);
            }
            else {
                stream.WriteByte(8);
                if (item.EndsWith("``>"))
                {
                    item = item.Substring(0, item.Length - 3) + ">";
                    // -3 删除“``>”，再补一个 “>”
                }
                var strcode = _pack.Strtable.GetStringTableId(item); //获取StringTable项目
                if (strcode != -1)
                    stream.Write(BitConverter.GetBytes((uint)strcode), 0, 4);
                else if (!isReadonly)
                    stream.Write(BitConverter.GetBytes((uint)_pack.Strtable.AddStringItem(item)), 0, 4); //添加项目
                else
                    stream.Write(BitConverter.GetBytes(0u), 0, 4);
            }
            

        }

        #endregion 编译单个项目

        #region 编译国服单个项目

        private (byte type, byte[] data) CompileItemTargetIsChina(string itemData)
        {
            byte[] data;
            byte type;
            switch (itemData[0])
            {
                case '[' when itemData[itemData.Length - 1] == ']':
                    {
                        type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection;
                        var numIndex = _pack.Strtable.GetStringTableId(itemData);
                        data = BitConverter.GetBytes(
                            (uint)(numIndex == -1 ? _pack.Strtable.AddStringItem(itemData) : numIndex));
                        break;
                    }
                case '<' when itemData[itemData.Length - 1] == '>':
                    type = 10;
                    data = BitConverter.GetBytes(0);
                    break;

                case '`' when itemData[itemData.Length - 1] == '`':
                    {
                        //如果要编译国服 这里要处理
                        if (itemData.Length > 4 && itemData[1] == '<' && itemData[itemData.Length - 2] == '>')
                        {
                            itemData = itemData.Remove(itemData.Length - 2, 2).Remove(0, 2);
                            type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeString;

                            var num2 = _pack.Strtable.GetStringTableId(itemData);
                            data = BitConverter.GetBytes((uint)(num2 != -1 ? num2 : _pack.Strtable.AddStringItem(itemData)));
                            //data = BitConverter.GetBytes(0);
                        }
                        else
                        {
                            type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeString;
                            var str = DataHelper.GetDataFromFormat(itemData, "`", "`");
                            var num2 = _pack.Strtable.GetStringTableId(str);
                            data = BitConverter.GetBytes((uint)(num2 != -1 ? num2 : _pack.Strtable.AddStringItem(str)));
                        }

                        break;
                    }
                //处理特殊项目
                case '{' when itemData[itemData.Length - 1] == '}':
                    {
                        var str1 = DataHelper.GetDataFromFormat(itemData, "{", "=");
                        var str2 = DataHelper.GetDataFromFormat(itemData, "=", "}");
                        byte.TryParse(str1, out type);
                        data = BitConverter.GetBytes(0);
                        if (AppSetting.Instance.PvfConfig.DefaultVersionType != Models.Pvf.Enums.PvfVersionType.V70_85)
                        {
                            if (type == 6)
                                type = 5;
                            if (type == 8)
                                type = 7;
                        }
                        if (type == 0)
                            return (type, data);
                        if (str2[0] != '`' || str2[str2.Length - 1] != '`')
                        {
                            var sParse = int.TryParse(str2, out var tmp);
                            data = BitConverter.GetBytes(tmp);
                            if (!sParse) type = 255;
                        }
                        else
                        {
                            var str3 = DataHelper.GetDataFromFormat(str2, "`", "`");
                            if (string.IsNullOrEmpty(str3))
                            {
                                str3 = " ";
                            }
                            var num3 = _pack.Strtable.GetStringTableId(str3);
                            data = BitConverter.GetBytes((uint)(num3 != -1 ? num3 : _pack.Strtable.AddStringItem(str3)));
                        }

                        break;
                    }
                case '`':
                    type = 81;
                    data = BitConverter.GetBytes(0);
                    break;

                default:
                    {
                        if (itemData.IndexOf('.') < 0)
                        {
                            type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeInt;
                            var sParse = int.TryParse(itemData, out var tmp); //处理整数
                            data = BitConverter.GetBytes(tmp);
                            if (!sParse) type = 255;
                        }
                        else
                        {
                            type = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeIntEx;
                            var sParse = float.TryParse(itemData, out var f);
                            data = BitConverter.GetBytes(f);
                            if (!sParse)
                                type = 255;
                        }

                        break;
                    }
            }

            return (type, data);
        }

        #endregion 编译国服单个项目
    }
}