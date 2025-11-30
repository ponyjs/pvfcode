using PvfCode.LoggerBase;
using PvfCode.Models.Pvf;
using System.Text;
using System.Text.RegularExpressions;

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
            if (bytes != null && len >= 7)
                for (var index = 2; index < len - 4; index += 5)
                {
                    var type = bytes[index];
                    var data = BitConverter.ToInt32(bytes, index + 1);
                    switch (type)
                    {
                        case 5:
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
                        case 7:
                            main.Append($"`{_pack.Strtable.GetStringItem(data, true)}`\r\n");
                            continue;
                        case 6:
                        case 8:
                            main.Append(string.Concat("{", type.ToString(), "=`", _pack.Strtable.GetStringItem(data, true),
                                "`}\r\n"));
                            continue;
                        case 3:
                            main.Append(string.Concat("{", type.ToString(), "=", data, "}\t"));
                            continue;
                        case 4:
                            main.Append(string.Concat(DataHelper.FormatFloat(BitConverter.ToSingle(bytes, index + 1)), "\t"));
                            continue;
                        case 2:
                            main.Append(string.Concat(data.ToString(), "\t"));
                            continue;
                        case 9:

                            continue;

                        default:
                            //Logger.Error($"{type.ToString()}----{fileName}----{data}");
                            continue;
                    }
                }

            main.Append("\r\n");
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

            if (bytes != null && len >= 7)
                for (var index = 2; index < len - 4; index += 5)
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
                            //MainPresenter.Instance.View.DockErrorList.AddError(fileName, $"未能识别的类型值：{type}", "");
                            //TODO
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
            //Logger.Error(bui.ToString());
            return result;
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
            stream.WriteByte(176);
            stream.WriteByte(208); //Script File Header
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

        /// <summary>
        ///     尝试编译并返回错误数据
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
            var strArr = scriptText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)

              .ToArray();
            var count = strArr.Length;
            var errorList = new List<ErrorItem>();
            var temp = "";
            for (var i = 0; i < count; i++)
            {
                var header = strArr[i].ToLower();

                if (header == "#pvf_file" || header == "#pvf_file_add" || strArr[i] == "")
                    continue;
                var lstStrings = strArr[i].Split(new[] { "\t" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var item in lstStrings)
                {
                    temp += item;

                    //if (temp.IndexOf("[") != -1)
                    //{
                    //    temp = temp.Trim();
                    //}
                    var (type, data) = readOnly ? CompileItemReadOnly(temp) : compileChinaScriptFile ? CompileItemTargetIsChina(temp) : CompileItem(temp);
                    switch (type)
                    {
                        case 0:
                            continue;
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
            switch (itemData[0])
            {
                case '[' when itemData[itemData.Length - 1] == ']':
                    {
                        type = 5;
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
                        type = 7;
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
                            type = 2;
                            var sParse = int.TryParse(itemData, out var tmp); //处理整数
                            data = BitConverter.GetBytes(tmp);
                            if (!sParse) type = 255;
                        }
                        else
                        {
                            type = 4;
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
                        type = 5;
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
                        type = 7;
                        data = BitConverter.GetBytes((uint)num2);
                        break;
                    }
                //处理特殊项目
                case '{' when itemData[itemData.Length - 1] == '}':
                    {
                        var str1 = DataHelper.GetDataFromFormat(itemData, "{", "=");
                        var str2 = DataHelper.GetDataFromFormat(itemData, "=", "}");
                        byte.TryParse(str1, out type);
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
                            type = 2;
                            int.TryParse(itemData, out var tmp);
                            data = BitConverter.GetBytes(tmp);
                        }
                        else
                        {
                            type = 4;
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

        /// <summary>
        /// 编译国服字符串
        /// </summary>
        /// <param name="item"></param>
        /// <param name="stream"></param>
        /// <param name="isReadonly"></param>
        private void CompileType10ChinaItem(string item, Stream stream, bool isReadonly)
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
                        type = 5;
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
                            type = 7;

                            var num2 = _pack.Strtable.GetStringTableId(itemData);
                            data = BitConverter.GetBytes((uint)(num2 != -1 ? num2 : _pack.Strtable.AddStringItem(itemData)));
                            //data = BitConverter.GetBytes(0);
                        }
                        else
                        {
                            type = 7;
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
                            type = 2;
                            var sParse = int.TryParse(itemData, out var tmp); //处理整数
                            data = BitConverter.GetBytes(tmp);
                            if (!sParse) type = 255;
                        }
                        else
                        {
                            type = 4;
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