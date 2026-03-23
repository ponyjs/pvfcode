using Collections.Pooled;
using DevExpress.Mvvm.POCO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using PvfCode.LoggerBase;
using PvfCode.Models.Pvf.Enums;
using SqlSugar;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Shapes;
using Utools;

namespace PvfCode.Models.Pvf
{
    public class Stringtable
    {
        private Ilogger _Logger;

        private Ilogger Logger
        {
            get
            {
                if (_Logger == null)
                {
                    _Logger = AppSetting.Instance.GetIlogger();
                }
                return _Logger;
            }
        }
       
        private readonly PvfPack _pack;
        public Stringtable(PvfPack pack)
        {
            _pack = pack;
        }

        private const string COMMENT = "此StringTable由 pvfUtility 2022 或更高版本生成.";
        private EncodingType _encodingType;
        private Dictionary<string, StringItem> _stringTable;

        private List<StringItem?> _stringTableList;

        /// <summary>
        /// 根据文件类型给FileNameTable分类
        /// </summary>
        private Dictionary<PvfFileType, int> FileTypeNameTabIndex { get; set; }

        public int NameLabel { get; private set; }

        public bool IsStringTableUpdated { get; private set; }
        public Dictionary<string, uint> all_string_info = new Dictionary<string, uint>();
        public void SetNameLable(int off)
        {
            NameLabel = off;
        }
        public void Clear()
        {
            IsStringTableUpdated = false;
            all_string_info?.Clear();
            if (_stringTable != null)
            {
                _stringTable.Clear();
            }
            _stringTable = null;

            _stringTableList = null;
            if (_stringTableList != null)
            {
                _stringTableList.Clear();
            }
            _stringTable = new();
            _stringTableList = new();
        }

        /// <summary>
        /// 套装文件的 [set name]
        /// </summary>
        public int SetNameIndex { get; set; }

        /// <summary>
        /// 包含 [name] 以及套装文件的 [set name]
        /// </summary>
        public HashSet<int> NameLableOrSetNameLable { get; set; }

        public void Loadstringtable(byte[] stBytes, EncodingType encoding, PvfPack pvf)
        {
            NameLableOrSetNameLable = new();
            _encodingType = encoding;
            _stringTableList = new();
            _stringTable = new();
           
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
            {
                if (stBytes == null)
                {
                    AppSetting.Instance.GetIlogger()?.Error($"stringtable.bin文件 是Null");
                    return;
                }
                var num = BitConverter.ToInt32(stBytes, 0);
                var bytesLen = stBytes.Length;
                for (var i = 0; i < num; i++)
                {
                    var num1 = BitConverter.ToInt32(stBytes, i * 4 + 4);
                    var num2 = BitConverter.ToInt32(stBytes, i * 4 + 8);
                    var len = num2 - num1;
                    var item = new StringItem
                    {
                        Index = i,
                        StringData = new byte[len]
                    };
                    if (len > bytesLen)
                    {
                        Logger.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringTableBinError"), true);
                        return;
                    }

                    Buffer.BlockCopy(stBytes, num1 + 4, item.StringData, 0, len);
                    item.StringContent = AppSetting.Instance.PvfConfig.StrTableAndStrViewConvertStrContent(Encoding.GetEncoding((int)_encodingType).GetString(item.StringData)
                         .TrimEnd(new char[1]));
                    lock (this)
                    {
                        _stringTableList.Add(item);
                    }
                    if (!_stringTable.ContainsKey(item.StringContent))
                        _stringTable.TryAdd(item.StringContent, item);
                }
            }
            else
            {
                foreach (var kv in all_string_info.Select((pair, index) => new { pair, index }))
                {
                    string key = kv.pair.Key;
                    uint value = kv.pair.Value;
                    int len = Encoding.GetEncoding((int)_encodingType).GetByteCount(key);
                    var item = new StringItem
                    {
                        Index = (int)kv.pair.Value,
                        StringData = new byte[len]
                    };
                    //if (len > all_string_info.Count)
                    //{
                    //    Logger.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringTableBinError"), true);
                    //    return;
                    //}
                    Encoding.GetEncoding((int)_encodingType).GetBytes(key, 0, key.Length, item.StringData, 0);
                    item.StringContent = AppSetting.Instance.PvfConfig.StrTableAndStrViewConvertStrContent(key);
                    lock (this)
                    {
                        _stringTableList.Add(item);
                    }
                    if (!_stringTable.ContainsKey(item.StringContent))
                        _stringTable.TryAdd(item.StringContent, item);
                }
            }
            IsStringTableUpdated = false;
            LoadNameId();

            Logger?.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringTableLoadSuccess"), _encodingType));
            //此处不再需要加载引用 因为文本编辑器在加载文件时也会计算
            //_ = LoadQuote(pvf);
        }

        /// <summary>
        /// 加载NameId 用于快速获取名称
        /// </summary>
        public void LoadNameId()
        {
            FileTypeNameTabIndex = new Dictionary<PvfFileType, int>();
            NameLabel = GetStringTableId("[name]");
            FileTypeNameTabIndex.Add(PvfFileType.chr, GetStringTableId("[growtype name]"));
            FileTypeNameTabIndex.Add(PvfFileType.emo, GetStringTableId("[macro]"));
            FileTypeNameTabIndex.Add(PvfFileType.aic, GetStringTableId("[minimum info]"));
            FileTypeNameTabIndex.Add(PvfFileType.evt, GetStringTableId("[title]"));
            FileTypeNameTabIndex.Add(PvfFileType.map, GetStringTableId("[map name]"));
            FileTypeNameTabIndex.Add(PvfFileType.msn, GetStringTableId("[name_text]"));

            NameLableOrSetNameLable.Add(NameLabel);
            NameLableOrSetNameLable.Add(GetStringTableId("[set name]"));
        }

        /// <summary>
        /// 没有Stringtab.bin文件 则初始化数据避免报错
        /// </summary>
        public void InitDefault()
        {
            _stringTable = new();
            _stringTableList = new();
        }

        public int GetNameLable(PvfFileType fileType)
        {
            if (this.FileTypeNameTabIndex.TryGetValue(fileType, out int val))
            {
                return val;
            }
            return this.NameLabel;
        }

        /// <summary>
        /// 确认该表是否可用
        /// </summary>
        /// <returns></returns>
        public bool IsAny()
        {
            return !(FileTypeNameTabIndex == null || _stringTable == null || _stringTableList == null);
        }
        private  StringItem? FindStringItemByIndex(int index)
        {
            if (_stringTableList == null)
                return null;

            foreach (var item in _stringTableList)
            {
                if (item != null && item.Index == index)
                    return item;
            }

            return null;
        }
        /// <summary>
        /// 使用strTableId 获取字符串
        /// </summary>
        /// <param name="tableId"></param>
        /// <param name="autoConvertStr">是否自动转换中国台湾字符为中国大陆简体</param>
        /// <returns></returns>
        public string GetStringItem(int tableId, bool autoConvertStr = false)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
            {
                if (tableId < 0 || tableId >= _stringTableList.Count)
                    return string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_StringError"), tableId);

                return _stringTableList[tableId] == null ? string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LocalStringTableDeleted"), tableId) : autoConvertStr ? AppSetting.Instance.PvfConfig.FileTextTraditionalConvertSimplifiedAutoMethods(_stringTableList[tableId].StringContent) : _stringTableList[tableId].StringContent;

            }
            else
            {
                //var item = FindStringItemByIndex(tableId);

                //if (item == null)
                //{
                //    return string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LocalStringTableDeleted"), tableId);
                //}

                //return autoConvertStr
                //    ? AppSetting.Instance.PvfConfig.FileTextTraditionalConvertSimplifiedAutoMethods(item.StringContent)
                //    : item.StringContent;
                return _pack.GetStringByOffset(tableId);
            }
        }

        public int GetStringTableId(string str)
        {
            //return _stringTable.TryGetValue(AppSetting.Instance.PvfConfig.StrTableAndStrViewConvertStrContent(str), out var item) ? item.Index : -1;
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
            {
                return _stringTable.TryGetValue(AppSetting.Instance.PvfConfig.StrTableAndStrViewConvertStrContent(str), out var item) ? item.Index : -1;
            }
            else
            {
                return all_string_info.TryGetValue(str, out uint value) ? (int)value : -1;
            }
        }

        /// <summary>
        /// 全局搜索框 查找关键字
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> SearchPanelGetKeywords(string keyword)
        {
            if (_stringTableList == null || _stringTableList.Count == 0)
            {
                return null;
            }
            return _stringTable.Keys.Where(x => Regex.IsMatch(x, Regex.Escape(keyword), RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace)).Take(AppSetting.Instance.PublicSearchServiceOptions.TakeNumber);
        }

        public int AddStringItem(string str)
        {
            var newStr = AppSetting.Instance.PvfConfig.StrTableAndStrViewConvertStrContent(str);
            var item = new StringItem
            {
                Index = _stringTableList.Count,
                StringContent = newStr,
                StringData = Encoding.GetEncoding((int)_encodingType).GetBytes(newStr)
            };
            lock (this)
            {
                _stringTableList.Add(item);
                if (_stringTable.ContainsKey(item.StringContent))
                {
                    _stringTable.Remove(item.StringContent);
                }
                _stringTable.TryAdd(item.StringContent, item);
                IsStringTableUpdated = true;
            }
            if (AppSetting.Instance.PvfConfig.DefaultVersionType != PvfVersionType.V70_85)
            {
                int off = (int)_pack.AddStringToPackString(str);
                if (!_pack.Strtable.all_string_info.ContainsKey(str))
                    _pack.Strtable.all_string_info.Add(str, (uint)off);
                return _pack.Strtable.GetStringTableId(str);
            }
            return item.Index;
        }

        public void FindStringItem(HashSet<int> list, string keyword, bool startMatch, bool useLike, Regex regex)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
            {
                var tmp = new List<int>();
                if (regex != null)
                    tmp.AddRange(from item in _stringTableList where regex.IsMatch(item.StringContent) select item.Index);
                else if (useLike)
                    tmp.AddRange(from item in _stringTableList
                                 where LikeOperator.LikeString(item?.StringContent, keyword, CompareMethod.Binary)
                                 select item.Index);
                else if (startMatch)
                    tmp.AddRange(from item in _stringTableList
                                 where item?.StringContent.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) == 0
                                 select item.Index);
                else
                    tmp.AddRange(from item in _stringTableList
                                 where item?.StringContent.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                                 select item.Index);

                foreach (var item in tmp)
                    list.Add(item);
            }
            else {
                var keyWord2 = ChineseHelper.ToTraditional(keyword);
                var tmp = new List<int>();
                //if (regex != null)
                //    tmp.AddRange(from item in all_string_info where regex.IsMatch(item.Key) select (int)item.Value);
                //else if (useLike)
                //    tmp.AddRange(from item in all_string_info
                //                 where LikeOperator.LikeString(item.Key, keyword, CompareMethod.Binary) ||
                //              LikeOperator.LikeString(item.Key, keyWord2, CompareMethod.Binary)
                //                 select (int)item.Value);
                //else if (startMatch)
                //    tmp.AddRange(from item in all_string_info
                //                 where item.Key.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) == 0 ||
                //              item.Key.IndexOf(keyWord2, StringComparison.OrdinalIgnoreCase) == 0
                //                 select (int)item.Value);
                //else
                //    tmp.AddRange(from item in all_string_info
                //                 where item.Key.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                //              item.Key.IndexOf(keyWord2, StringComparison.OrdinalIgnoreCase) >= 0
                //                 select (int)item.Value);
                foreach (var item in all_string_info)
                {
                    var key = item.Key ?? "";  // 统一做 Null 安全处理

                    // ① 正则
                    if (regex != null)
                    {
                        if (regex.IsMatch(key))
                            tmp.Add((int)item.Value);
                        continue;
                    }

                    // ② Like 模糊匹配
                    if (useLike)
                    {
                        if (LikeOperator.LikeString(key, keyword, CompareMethod.Binary) ||
                            LikeOperator.LikeString(key, keyWord2, CompareMethod.Binary))
                        {
                            tmp.Add((int)item.Value);
                        }
                        continue;
                    }

                    // ③ 开头匹配
                    if (startMatch)
                    {
                        if (key.StartsWith(keyword, StringComparison.OrdinalIgnoreCase) ||
                            key.StartsWith(keyWord2, StringComparison.OrdinalIgnoreCase))
                        {
                            tmp.Add((int)item.Value);
                        }
                        continue;
                    }

                    // ④ 默认包含匹配（最强兼容，不被隐藏字符影响）
                    if (key.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        key.IndexOf(keyWord2, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        tmp.Add((int)item.Value);
                    }
                }
                foreach (var item in tmp)
                    list.Add(item);
                //foreach (var kv in all_string_info)
                //{
                    
                //    if (kv.Key.Contains("无色"))
                //    {
                //        Logger?.Success("Contains 无色 (完整匹配)");

                //        string key = kv.Key;

                //        Logger?.Success($"原始 Key：[{key}]");
                //        Logger?.Success($"长度：{key.Length}");

                //        // 打印 Unicode 码点
                //        var unicodeDump = string.Join(" ",
                //            key.Select(ch => $"U+{((int)ch):X4}"));
                //        Logger?.Success($"Unicode：{unicodeDump}");

                //        // 打印 UTF-8 Hex
                //        var utf8Bytes = Encoding.UTF8.GetBytes(key);
                //        Logger?.Success($"UTF8 HEX：{BitConverter.ToString(utf8Bytes)}");

                //        // 打印 UTF-16 (C# 内部编码)
                //        var utf16Bytes = Encoding.Unicode.GetBytes(key);
                //        Logger?.Success($"UTF16 HEX：{BitConverter.ToString(utf16Bytes)}");
                //    }

                //}
            }
        }

        public void Encode_Stringtable(byte[] buff, int bufflength, uint key)
        {
            uint num = key;
            for (int i = 0; i < bufflength; i += 4)
            {
                uint num2 = num ^ BitConverter.ToUInt32(buff, i);
                num = num2;
                Array.Copy(BitConverter.GetBytes(num2), 0, buff, i, 4);
            }
        }

        public byte[] CreateStringTable(bool encode = false)
        {
            if (GetStringTableId(COMMENT) < 0) AddStringItem(COMMENT);
            var length = 0;
            var count = _stringTableList.Count * 4 + 4; //计算偏移字典大小
            var stringtableStream = new MemoryStream();

            stringtableStream.Write(BitConverter.GetBytes((uint)_stringTableList.Count), 0, 4);

            //写入各个字符串的偏移
            for (var i = 0; i < _stringTableList.Count; i++)
            {
                stringtableStream.Write(BitConverter.GetBytes((uint)(count + length)), 0, 4);
                if (_stringTableList[i] == null)
                {
                }
                else
                {
                    length = length + _stringTableList[i].StringData.Length;
                }
            }

            //最后写入一个偏移，用于最后一个字符串的读取
            stringtableStream.Write(BitConverter.GetBytes((uint)(count + length)), 0, 4);
            //写入字符串内容
            for (var i = 0; i < _stringTableList.Count; i++)
            {
                if (_stringTableList[i] == null)
                {
                    stringtableStream.Write(new byte[0], 0, 0);
                }
                else
                {
                    stringtableStream.Write(_stringTableList[i].StringData, 0, _stringTableList[i].StringData.Length);
                }
            }
            if (encode)
            {
                return EncodingStringTableMain(stringtableStream.ToArray(), length + count + 4);
            }

            //MessageBox.Show((length + count + 4).ToString());
            return stringtableStream.ToArray();
        }

        private byte[] EncodingStringTableMain(byte[] bytes, int len)
        {
            Encode_Stringtable(bytes, len, 2478138381u);//初次加密
            return bytes;
            //bytes = ByteHelper.Compress(bytes, enLength);//压缩
            ////MessageBox.Show("压缩后长度" + array.Length.ToString());//压缩后长度
            //Encode_Stringtable(bytes, bytes.Length, 3251111685u);//二次加密
            //return bytes;
        }

        public Task<string> GetDocumentText()
        {
            if (this._stringTableList == null) return Task.FromResult(string.Empty);
            StringBuilder bui = new StringBuilder(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileHeader"));
            foreach (var item in _stringTableList)
            {
                if (item != null)
                {
                    bui.AppendLine($"[{item.Index}]\t`{item.StringContent.Replace("\r\n", "\\n")}`");
                }
            }

            return Task.FromResult(bui.ToString());
        }

        /// <summary>
        /// 加载引用
        /// </summary>
        public Task LoadQuote(PvfPack pvf)
        {
            if (pvf.FileList == null) return Task.CompletedTask;
            if (_stringTableList != null)
            {
                Parallel.ForEach(_stringTableList, item =>
                {
                    item.Quote = 0;
                });
                //foreach (var item in this._stringTableList)
                //{
                //}
            }
            ConcurrentBag<int> lists = new();

            Parallel.ForEach(pvf.FileList.Where(it => it.Value.IsScriptFile), file =>
            {
                file.Value.GetStringDatas(lists);
            });

            //foreach (var item in pvf.FileList.Where(it => it.Value.IsScriptFile))
            //{
            //    var list = item.Value.GetStringDatas();
            //    if (list.Count > 0)
            //    {
            //        lists.AddRange(list);
            //    }
            //    list.Dispose();
            //}

            foreach (var index in lists)
            {
                if (index >= 0 && index < _stringTableList.Count)
                {
                    if (_stringTableList[index] == null)
                    {
                        continue;
                    }
                    var item = _stringTableList[index];
                    item.Quote++;
                }
            }
            //this.Logger?.Success("引用加载完毕");
            return Task.CompletedTask;
        }

        /// <summary>
        /// 获取被引用数量
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public int GetQuoteCount(int index)
        {
            if (index < 0 || index >= _stringTableList.Count)
                return 0;
            if (_stringTableList[index] == null)
            {
                return 0;
            }
            return _stringTableList[index].Quote;
        }

        public async Task DocumentSave(IDictionary<int, string> table, PvfPack pvf)
        {
            List<StringItem?> list = new();
            Dictionary<string, StringItem> dic = new();
            int currentIndex = 0;
            foreach (var row in table.OrderBy(it => it.Key))
            {
                while (row.Key > currentIndex)
                {
                    list.Add(null);
                    currentIndex++;
                }
                var item = new StringItem
                {
                    Index = list.Count,
                    StringContent = row.Value,
                    StringData = Encoding.GetEncoding((int)_encodingType).GetBytes(row.Value)
                };
                list.Add(item);
                if (!dic.ContainsKey(row.Value))
                {
                    dic.Add(row.Value, item);
                }
                currentIndex++;
            }

            this._stringTable = dic;
            this._stringTableList = list;
            this.IsStringTableUpdated = true;
            await LoadQuote(pvf);
        }

        /// <summary>
        /// webApi获取字符串表
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> WebApiGetStringTab()
        {
            if (_stringTableList == null)
            {
                return new List<string>();
            }
            return _stringTableList.Select(it => it.StringContent);
        }

        /// <summary>
        /// 裁剪没有被引用的字符串
        /// </summary>
        public async Task DeletingInvalidReferences(PvfPack pvf)
        {
            if (this._stringTableList == null || !_stringTableList.Any())
            {
                return;
            }
            //先加载一次引用
            await LoadQuote(pvf);
            //如果没有需要裁剪的则不继续 因为消耗性能
            if (!this._stringTableList.Any(it => it.Quote == 0))
            {
                return;
            }
            //重建索引
            bool update = false;
            List<StringItem> items = new List<StringItem>();
            Dictionary<int, int> dic = new Dictionary<int, int>();
            int indexNum = 0;

            foreach (var item in _stringTableList)
            {
                if (item != null && item.Quote > 0)
                {
                    if (item.Index != indexNum)
                    {
                        dic.Add(item.Index, indexNum);
                        item.Index = indexNum;
                    }

                    items.Add(item);
                    indexNum++;
                }
                else if (!update)
                {
                    update = true;
                }
            }

            if (dic.Count > 0)
            {
                foreach (var file in pvf.FileList.Where(it => it.Value.IsScriptFile).Select(it => it.Value))
                {
                    if (file == null) continue;

                    file.ReconstructNameReferenceData(dic);
                }
                this.Logger?.Success($"stringtable.bin文件共裁剪{_stringTableList.Count - dic.Count}条 未被引用的字符串");
            }
            Dictionary<string, StringItem> dicItems = new Dictionary<string, StringItem>();
            if (update || dic.Count > 0)
            {
                //this._stringTableList = items;
                foreach (var item in items)
                {
                    if (!dicItems.ContainsKey(item.StringContent))
                    {
                        dicItems.Add(item.StringContent, item);
                    }
                }
                this._stringTable = dicItems;
                this._stringTableList = items;
                this.IsStringTableUpdated = true;
                LoadNameId();
            }
        }

        internal class StringItem
        {
            public int Index;
            public byte[] StringData;

            public string StringContent
            {
                get; set;
            }

            public int Quote { get; set; }
        }

        internal class ReconstructReferenceData
        {
            public PvfFile File { get; set; }
            public int Index { get; set; }
        }
    }
}
