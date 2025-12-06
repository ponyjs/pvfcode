using Collections.Pooled;
using DevExpress.Mvvm.Native;

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

using Nito.AsyncEx;
using PvfCode.LoggerBase;
using PvfCode.Models.Pvf.Enums;
using Settings.UserProfile;
using Swordfish.NET.Collections.Auxiliary;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Utools;
using WinCopies.Collections.DotNetFix.Generic;

namespace PvfCode.Models.Pvf
{
    public class StringView
    {
        private Ilogger Logger
        {
            get
            {
                return AppSetting.Instance.GetService<Ilogger>();
            }
        }

        public StrListFile[] Get_pvfstrlist()
        {
            return _pvfstrlist;
        }

        private StrListFile[] _pvfstrlist;

        public void Clear()
        {
            _pvfstrlist = null;
        }

        /// <summary>
        /// 没有n_string.lst文件 也要初始化一下 避免报错
        /// </summary>
        public void InitDefault()
        {
            this._pvfstrlist = new StrListFile[0];
        }

        public void InitStringData(PvfFile file, PvfPack pvf, EncodingType type)
        {
            if (!file.IsScriptFile)
                return;

            var length = file.DataLen;
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                _pvfstrlist = new StrListFile[(length - 2) / 10];
            }
            else {
                _pvfstrlist = new StrListFile[(length) / 5];
            }


               PooledDictionary<string, int> korFileList = new();
            var id = 0;
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                //获取kor.str文件列表
                for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < length; i += 10)
                {
                    var strFileName = pvf.Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 1 + 5));
                    if (korFileList.ContainsKey(strFileName))
                    {
                        AppSetting.Instance.GetIlogger()?.Error(AppSetting.Instance.PvfConfig.StringLstFileName + " 文件中存在重复的kor.str文件名:" + strFileName);
                    }
                    else
                    {
                        korFileList.Add(strFileName, id);
                    }
                    id++;
                }
            }
            else {
                for (var i = 0; i < length; i += 5)
                {
                    if (file.Data[i] == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeFloat
                        || file.Data[i] == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeCommand
                        || file.Data[i] == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeString
                        || file.Data[i] == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeCommandSeparator
                        || file.Data[i] == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeStringLinkIndex)
                    {
                        var strFileName = pvf.GetStringByOffset(BitConverter.ToInt32(file.Data, i + 1));
                        var index = pvf.GetFile(strFileName);
                        if (index != null) {
                            if (korFileList.ContainsKey(strFileName))
                            {
                                AppSetting.Instance.GetIlogger()?.Error(AppSetting.Instance.PvfConfig.StringLstFileName + " 文件中存在重复的kor.str文件名:" + strFileName);
                            }
                            else
                            {
                                korFileList.Add(strFileName, id);
                            }
                        }
                            
                        //LoadstrFile(Encoding.GetEncoding((int)type).GetString(index.Data).TrimEnd(new char[1]), id,
                        //    strFileName);
                        id++;
                    }

                }
            }

                //加载kor.str数据

            foreach (var filePath in korFileList)
            {
                string str = string.Empty;
                if (pvf.FileList.TryGetValue(filePath.Key.ToLower(), out var korFile))
                {
                    if (korFile.Data != null)
                    {
                        if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
                        {
                            str = Encoding.GetEncoding((int)type).GetString(korFile.Data).TrimEnd(new char[1]);
                        }
                        else {
                            str = Encoding.GetEncoding((int)EncodingType.Unicode).GetString(korFile.Data).TrimEnd(new char[1]);
                        }
                       
                    }
                }
                else
                {
                    Logger.Warning(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotFound"), filePath));
                }

                LoadstrFile(str, filePath.Value, filePath.Key, pvf);
            }

            Logger?.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkLoadSuccess"), (length - 2) / 10));
            Stopwatch sw = new Stopwatch();
            sw.Start();
            //加载引用

            //此处不再需要加载引用 因为文本编辑器在加载KOR文件时也会加载
            //InitStringViewQuote(pvf, false);

            korFileList.Dispose();
            //Logger.Success("文件引用计算完毕");
            sw.Stop();
            TimeSpan timespan = sw.Elapsed;
            //Logger.Error($"程序耗时:'{timespan}'秒");
        }

        private void LoadstrFile(string data, int codeIndex, string fileName, PvfPack pvf)
        {
            try
            {
                //AppSetting.Instance.GetIlogger().Success(fileName + "|" + codeIndex.ToString());
                _pvfstrlist[codeIndex] = new StrListFile(fileName);
                var chArray = new[] { '\r', '\n' };
                var list2 = new Dictionary<string, StrListFileData>();
                foreach (var stritem in data.Split(chArray, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (stritem.IndexOf('>') <= 0 ||
                        stritem.Length > 2 && stritem[0] == '/' && stritem[1] == '/') continue;
                    var str2 = DataHelper.GetDataFromFormat(stritem, "", ">");
                    var str3 = DataHelper.GetDataFromFormat(stritem, ">", "");
                    if (str2.Length > 0)
                    {
                        list2.Add(str2, new StrListFileData(AppSetting.Instance.PvfConfig.StrTableAndStrViewConvertStrContent(str3)));
                    }
                }
                _pvfstrlist[codeIndex].StringLst = list2;
            }
            catch (Exception e)
            {
                Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkLoadError"), fileName, e.Message, codeIndex));
            }
        }

        public void ReloadstrFile(string fileName, string fileData, PvfPack pvf)
        {
            //重载不对吧 如果是新导入的文件呢？
            foreach (var t in _pvfstrlist)
            {
                if (t == null) continue;
                if (t.StrFileName.Replace('\\', '/').ToLower() != fileName) continue;
                t.StringLst.Clear();
                try
                {
                    var chArray = new[] { '\r', '\n' };
                    var lst = new Dictionary<string, StrListFileData>();
                    foreach (var stritem in fileData.Split(chArray, StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (stritem.IndexOf('>') <= 0 || stritem.Length > 2 && stritem[0] == '/' && stritem[1] == '/')
                            continue;
                        var str2 = DataHelper.GetDataFromFormat(stritem, "", ">");
                        var str3 = DataHelper.GetDataFromFormat(stritem, ">", "");
                        if (str2.Length <= 0) continue;
                        if (!lst.ContainsKey(str2))
                            lst.Add(str2, new StrListFileData(AppSetting.Instance.PvfConfig.StrTableAndStrViewConvertStrContent(str3)));
                        else
                            Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkLoadError2"), fileName, str2));
                    }
                    t.StringLst = lst;
                    //这里需要优化效率 仅获取这个表的引用
                    InitStringViewQuote(pvf, lst, false, Array.IndexOf(_pvfstrlist, t));
                }
                catch (Exception e)
                {
                    Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkLoadError3"), fileName, e.Message));
                }

                Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkReloadSuccess"), fileName));
                return;
            }
        }

        /// <summary>
        /// 获取字符串
        /// </summary>
        /// <param name="strid"></param>
        /// <param name="strname"></param>
        /// <param name="autoConvertStr">是否自动转换中国台湾字符为中国大陆简体</param>
        /// <returns></returns>
        public string GetStrText(int strid, string strname, bool autoConvertStr = false)
        {
            try
            {
                if (strid < 0 || strid >= _pvfstrlist.Length)
                    return string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_StrIndexError"), strid);
                //这里 _pvfstrlist可能有NULL
                var dic = _pvfstrlist[strid];
                if (dic == null)
                {
                    return string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_StringLinkFileNotExist"), strid, strname);
                }
                if (dic.StringLst.TryGetValue(strname, out var str))
                {
                    return autoConvertStr ? AppSetting.Instance.PvfConfig.FileTextTraditionalConvertSimplifiedAutoMethods(str.Data) : str.Data;
                }
                else
                {
                    return string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_CouldnotFindStr"), strname);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkReadError"), strid, strname, ex.Message));
                return "";
            }
        }

        /// <summary>
        /// 获取引用数量
        /// </summary>
        /// <param name="strId"></param>
        /// <param name="strName"></param>
        /// <returns></returns>

        public int GetQuoteCount(int strId, string strName)
        {
            if (strId < _pvfstrlist.Length)
            {
                int Quote = 0;
                if (_pvfstrlist[strId].StringLst.TryGetValue(strName, out var val))
                {
                    Quote = val.Quote;
                }
                return Quote;
            }
            return 0;
        }

        public void SearchstrInFiles(HashSet<int> nums, Stringtable stringtable,
            string keyWord, bool startMatch, bool useLike, Regex regex)
        {
            //var keyWord2 = Utools.ChineseHelper.ToTraditional(keyWord);
            for (var i = 0; i < _pvfstrlist.Length; i++)
            {
                //try
                {
                    var stringList = new List<string>();
                    if (_pvfstrlist[i] == null) continue;
                    if (regex != null)
                        stringList.AddRange(from item in _pvfstrlist[i].StringLst
                                            where regex.IsMatch(keyWord)
                                            select item.Key);
                    else if (useLike)
                        stringList.AddRange(from item in _pvfstrlist[i].StringLst
                                            where LikeOperator.LikeString(item.Value.Data, keyWord, CompareMethod.Binary)
                                            select item.Key);
                    else if (startMatch)
                        stringList.AddRange(from item in _pvfstrlist[i].StringLst
                                            where item.Value.Data.IndexOf(keyWord, StringComparison.OrdinalIgnoreCase) == 0

                                            select item.Key);
                    else
                        stringList.AddRange(from item in _pvfstrlist[i].StringLst
                                            where item.Value.Data.IndexOf(keyWord, StringComparison.OrdinalIgnoreCase) >= 0

                                            select item.Key);

                    foreach (var num in stringList.Select(stringtable.GetStringTableId).Where(num => num != -1))
                        nums.Add(num + i * 16777216);
                }
                //catch
                {
                    // ignored
                }
            }
        }

        public class StrListFile
        {
            public readonly string StrFileName;

            public Dictionary<string, StrListFileData> StringLst { get; set; }

            public StrListFile(string strFileName)
            {
                StrFileName = strFileName;
                StringLst = new();
            }

            public string ToText()
            {
                if (StringLst == null) return string.Empty;
                StringBuilder bui = new StringBuilder();
                foreach (var item in StringLst)
                {
                    bui.AppendLine($"{item.Key}>{item.Value.Data}");
                }
                return bui.ToString();
            }
        }

        public class StrListFileData
        {
            public StrListFileData(string data)
            {
                Data = data;
            }

            public string Data { get; set; }

            /// <summary>
            /// 引用数
            /// </summary>
            public int Quote { get; set; }
        }

        /// <summary>
        /// 加载引用
        /// </summary>
        public void InitStringViewQuote(PvfPack pvf, bool clearQuote)
        {
            if (_pvfstrlist == null || !_pvfstrlist.Any())
            {
                return;
            }
            if (clearQuote)
            {
                foreach (var item in _pvfstrlist)
                {
                    if (item != null && item.StringLst != null)
                    {
                        ClearQuote(item.StringLst);
                    }
                }
            }
            var lists = LoadQuoteDatas(pvf);
        }

        public void InitStringViewQuote(PvfPack pvf, Dictionary<string, StrListFileData> dic, bool clearQuote, int viewId)
        {
            if (dic == null || dic.Count == 0)
            {
                return;
            }
            if (clearQuote)
            {
                ClearQuote(dic);
            }
            var lists = LoadQuoteDatas(pvf);
            Dictionary<int, StrListFileData> strTabidDic = new Dictionary<int, StrListFileData>();
            foreach (var item in dic)
            {
                var tableId = pvf.Strtable.GetStringTableId(item.Key);
                if (tableId != -1 && !strTabidDic.ContainsKey(tableId))
                {
                    strTabidDic.Add(tableId, item.Value);
                }
            }
            foreach (var item in lists)
            {
                if (item.Key < 0 || item.Key >= _pvfstrlist.Length || item.Key != viewId)
                {
                    continue;
                }
                if (strTabidDic.TryGetValue(item.Value, out var val))
                {
                    val.Quote++;
                }
            }
        }
        //public Task InitStringViewQuote(PvfPack pvf, string strFilePath)
        //{
        //    if (_pvfstrlist == null || _pvfstrlist.Length == 0)
        //        return Task.CompletedTask;

        //    // 安全过滤掉 null 项
        //    var item = _pvfstrlist.FirstOrDefault(x =>
        //        x != null &&
        //        x.StrFileName != null &&
        //        x.StrFileName.Equals(strFilePath, StringComparison.OrdinalIgnoreCase)
        //    );

        //    if (item == null)
        //    {
        //        Logger?.Error($"InitStringViewQuote 找不到匹配项: {strFilePath}");
        //        return Task.CompletedTask;
        //    }

        //    int index = Array.IndexOf(_pvfstrlist, item);
        //    if (index < 0)
        //    {
        //        Logger?.Error($"InitStringViewQuote 无法在数组中找到项: {strFilePath}");
        //        return Task.CompletedTask;
        //    }

        //    InitStringViewQuote(pvf, item.StringLst, true, index);

        //    return Task.CompletedTask;
        //}



        public Task InitStringViewQuote(PvfPack pvf, string strFilePath)
        {
            if (_pvfstrlist == null || !_pvfstrlist.Any())
            {
                return Task.CompletedTask;
            }
            var item = _pvfstrlist.FirstOrDefault(it => it.StrFileName.ToLower() == strFilePath);

            InitStringViewQuote(pvf, item?.StringLst, true, Array.IndexOf(_pvfstrlist, item));
            return Task.CompletedTask;
        }

        private void ClearQuote(Dictionary<string, StrListFileData> dic)
        {
            foreach (var item in dic)
            {
                item.Value.Quote = 0;
            }
        }

        /// <summary>
        /// 加载引用数据
        /// </summary>
        /// <returns></returns>
        private ConcurrentBag<KeyValuePair<int, int>> LoadQuoteDatas(PvfPack pvf)
        {
            ConcurrentBag<KeyValuePair<int, int>> lists = new();

            Parallel.ForEach(pvf.FileList.Where(it => it.Value.IsScriptFile), file =>
            {
                file.Value.GetStringViewQuote(lists, pvf.Strtable);
            });
            return lists;
        }

        /// <summary>
        /// 裁剪kor.str文件
        /// </summary>
        /// <returns></returns>
        public Task TrimmableStringView(PvfPack pvf)
        {
            //先计算一次引用
            InitStringViewQuote(pvf, true);
            if (this._pvfstrlist == null || !_pvfstrlist.Any()) return Task.CompletedTask;
            var logger = AppSetting.Instance.GetIlogger();
            foreach (var item in _pvfstrlist)
            {
                if (item == null) continue;

                if (item.StringLst != null && item.StringLst.Any(it => it.Value.Quote == 0))
                {
                    var olCount = item.StringLst.Count;
                    foreach (var data in item.StringLst.Where(it => it.Value.Quote == 0).ToArray())
                    {
                        //item.StringLst.Remove(data.Key);
                        item.StringLst[data.Key].Data = string.Empty;
                    }

                    pvf.SaveFileText(item.StrFileName.ToLower(), item.ToText());
                    logger?.Success($"文件：file://{item.StrFileName} 裁剪未使用的字符串共：{olCount - item.StringLst.Count}条数据");
                }
            }
            return Task.CompletedTask;
        }
    }
}