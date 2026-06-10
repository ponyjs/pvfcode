using Collections.Pooled;
using DevExpress.Mvvm;
using PvfCode.Dot;
using PvfCode.LoggerBase;
using PvfCode.Models.BatchOperation;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Models.Pvf.ImportModels;
using PvfCode.Models.Pvf.PvfFileDiffModels.Enums;
using PvfCode.Services;
using PvfCode.Services.ExtractFilesModel;
using PvfCode.Services.PvfParsingNew;
using PvfCode.Services.PvfParsingNew.EditorPrivew;
using System.Collections.Concurrent;
using System.Drawing;
using System.Text;
using System.Windows.Media;
using WinCopies.Util;

namespace PvfCode
{
    /// <summary>
    /// PVF扩展类
    /// </summary>
    public static class PvfExtensionHelper
    {
        private static Ilogger _Logger;

        private static Ilogger Logger
        {
            get
            {
                if (_Logger == null)
                {
                    _Logger = AppSetting.Instance.GetService<Ilogger>();
                }
                return _Logger;
            }
        }

        /// <summary>
        /// 获取 树列表注释信息
        /// </summary>
        /// <param name="fullPath">树节点路径</param>
        /// <returns></returns>
        public static TreelistCommentRes? GetTreeListComment(this string fullPath)
        {
            AppSetting.Instance.PvfConfig.TreelistCommentDic.TryGetValue(fullPath, out var comment);
            return comment;
        }

        /// <summary>
        /// 获取 树列表注释信息
        /// </summary>
        /// <param name="fullPath">树节点路径</param>
        /// <returns></returns>
        public static TreelistCommentRes? GetTreeListComment(this string fullPath, Dictionary<string, TreelistCommentRes> source)
        {
            if (source == null) return null;

            source.TryGetValue(fullPath, out var comment);
            return comment;
        }

        /// <summary>
        /// 获取文件文本内容 //打开文件
        /// </summary>
        /// <param name="group"></param>
        /// <param name="file"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public static string GetFileText(this PvfGroup group, PvfFile file, EncodingType? encoding = null, bool? useCompatibleDecompiler = null, bool showAniError = true, ScriptParserConfigSnapshot? configSnapshot = null)
        {
            if (encoding == null)
            {
                encoding = AppSetting.Instance.PvfConfig.DefaultEncoding;
            }
            if (AppSetting.Instance.PvfConfig.DefaultVersionType != PvfVersionType.V70_85)
            {
                
                if (file.FileEntity.Type != 1)
                {
                    encoding = EncodingType.Unicode;
                }
                else
                {
                    encoding = AppSetting.Instance.PvfConfig.DefaultEncoding;
                }
            }
            if (useCompatibleDecompiler == null)
            {
                useCompatibleDecompiler = AppSetting.Instance.PvfConfig.UseCompatibleDecompiler;
            }
            if (file.Data == null) return string.Empty;
            group.PreferActualStringOffsetsFromFile(file);
            if (file.IsScriptFile)
            {
                if (file.FileType == PvfFileType.lst)
                {
                    switch (file.FileName)
                    {
                        case "n_quest/epicquest.lst":
                        case "n_quest/trainingquest.lst":
                        case "n_quest/dailyrandomquest.lst":
                            return useCompatibleDecompiler.Value
? new ScriptFileCompilerOl(group).Decompile(file)
: new ScriptFileParserNew(file, group, configSnapshot).PraseText();

                        default:
                            return new ScriptFileCompilerOl(group).Decompile(file);

                            break;
                    }
                }
                else
                {
                    return useCompatibleDecompiler.Value
                        ? new ScriptFileCompilerOl(group).Decompile(file)
                        : new ScriptFileParserNew(file, group, configSnapshot).PraseText();
                }
            }
            if (!file.IsBinaryAniFile)
            {
                if (file.FileType == PvfFileType.str)
                {
                    return AppSetting.Instance.PvfConfig.FileTextTraditionalConvertSimplifiedAutoMethods(Encoding.GetEncoding((int)encoding).GetString(file.Data).TrimEnd(new char[1]));
                }
                else
                {
                    return Encoding.GetEncoding((int)encoding).GetString(file.Data).TrimEnd(new char[1]);
                }
            }
            var (result, text) = BinaryAniCompiler.DecompileBinaryAni(file);
            if (result) return text;
            if (showAniError)
            {
                Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError2"));
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取文件文本内容 自行确保文件是否存在
        /// </summary>
        /// <param name="group"></param>
        /// <param name="file"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public static string GetFileText(this PvfGroup group, string filePath, EncodingType? encoding = null, bool? useCompatibleDecompiler = null, bool showAniError = true)
        {
            return GetFileText(group, group.GetFile(filePath), encoding, useCompatibleDecompiler, showAniError);
        }

        /// <summary>
        /// 不要用线程启动
        /// </summary>
        /// <param name="group"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public static async Task<ResultData> ExtractFiles(this PvfGroup group, ExtractConfig config)
        {
            return await new ServiceExtractFiles(group, config).Extract();
        }

        public static async Task<ResultData> ImportFiles(this PvfGroup pvf, ImportConfig config, bool is7z, string filePath7z = null)
        {
            return await new ServiceImportFiles(pvf, config).Import(is7z, filePath7z);
        }

        /// <summary>
        /// 使用文件右侧路径匹配完整路径
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="rightFilePath">务必自行转换小写</param>
        /// <param name="fullPath">返回完整路径 若未找到则返回Null</param>
        /// <returns></returns>
        public static bool FindFilePath(this PvfGroup pvf, string rightFilePath, out string? fullPath)
        {
            if (pvf.FileList == null || pvf.FileList.Count == 0)
            {
                fullPath = null;
                return false;
            }

            string? newPath = null;
            Parallel.ForEach(pvf.FileList.Keys, (item, ParallelLoopState) =>
            {
                if (item.Contains(rightFilePath))
                {
                    newPath = item;
                    ParallelLoopState.Break();

                    //return true;
                }
            });
            fullPath = newPath;
            return fullPath != null;
        }

        public static IEnumerable<string> FindFilePath(this PvfGroup pvf, string key)
        {
            if (pvf.FileList == null || pvf.FileList.Count == 0)
            {
                key = null;
                return null;
            }
            ConcurrentBag<string> result = new ConcurrentBag<string>();

            Parallel.ForEach(pvf.FileList.Keys, (item, ParallelLoopState) =>
            {
                if (item.Contains(key))
                {
                    result.Add(key);
                    if (result.Count() == 10)
                    {
                        ParallelLoopState.Break();
                    }

                    //return true;
                }
            });

            return result;
        }

        /// <summary>
        /// 使用文件右侧路径匹配完整路径
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="rightFilePath">务必自行转换小写</param>
        /// <param name="fullPath">返回完整路径 若未找到则返回Null</param>
        /// <returns></returns>
        public static bool FindFilePath(this PvfGroup pvf, string Header, string rightFilePath, out string? fullPath)
        {
            if (pvf.FileList == null || pvf.FileList.Count == 0)
            {
                fullPath = null;
                return false;
            }

            Header = Header.ToLower();
            int headerLenght = Header.Length;
            string? newPath = null;
            Parallel.ForEach(pvf.FileList.Keys, (item, ParallelLoopState) =>
            {
                if (item.Length > headerLenght && item.Substring(0, headerLenght) == Header)
                {
                    if (item.EndsWith(rightFilePath))
                    {
                        newPath = item;
                        ParallelLoopState.Break();

                        //return true;
                    }
                }
            });
            fullPath = newPath;
            return fullPath != null;
        }

        /// <summary>
        /// 查找标签底部数值
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="file"></param>
        /// <param name="lableText"></param>
        /// <returns></returns>
        public static bool FindFileLableBottomNumber(this PvfGroup pvf, PvfFile file, string lableText, out int number)
        {
            number = 0;
            var (success, databytes) =
                               new ScriptFileCompilerOl(pvf).EncryptScriptText(lableText,
                                   true);
            if (!success || databytes == null || databytes.Length == 0) return false;

            if (file == null) return false;
            if (!file.IsScriptFile) return false;
            var len = databytes.Length;
            if (file.DataLen < len) return false;
            int byteIndex = -1;
            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < file.DataLen; i += 5)
            {
                if (file.Data[i] != databytes[0] ||
                    BitConverter.ToInt32(file.Data, i + 1) != BitConverter.ToInt32(databytes, 1))
                    continue;
                if (databytes.Length == 5)
                {
                    byteIndex = i;
                    break;
                }
                if (i + len > file.DataLen) return false;
                var temp = new byte[len];
                Buffer.BlockCopy(file.Data, i, temp, 0, len);
                if (!DataHelper.BytesEquals(temp, databytes)) continue;
                temp = null;
                byteIndex = i;
                break;
            }

            if (byteIndex + 5 <= file.Data.Length)
            {
                byteIndex = byteIndex + 5;
                var type = file.Data[byteIndex];

                if (type == 2)
                {
                    number = BitConverter.ToInt32(file.Data, byteIndex + 1);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 批处理
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public static async Task<ResultData<IEnumerable<string>>> BatchOperation(this PvfGroup pvf, BatchOperationConfig config, ICommand<(IEnumerable<string>, IEnumerable<string>)> command)
        {
            return await Task.Run(() => new ServiceBatchOperation(pvf, config, command).StartMain());
        }

        /// <summary>
        /// 批处理 多任务
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="configs"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        public static async Task<ResultData> BatchOperation(this PvfGroup pvf, List<BatchOperationConfig> configs, ICommand<(IEnumerable<string>, IEnumerable<string>)> command)
        {
            return await Task.Run(() => new ServiceBatchOperation(pvf, configs, command).StartMain());
        }

        /// <summary>
        /// 获取lst文件的代码表
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        public static Task<List<KeyValuePair<int, LstItem>>> LstFileToLstTab(this PvfGroup pvf, PvfFile file)
        {
            if (file.FileType != PvfFileType.lst)
            {
                return null;
            }
            var stringtable = pvf.Strtable;
            List<KeyValuePair<int, LstItem>> result = new List<KeyValuePair<int, LstItem>>();
            var dat = file.Data;
            var len = file.DataLen;

            var path = file.FilePathHeader;
            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < len; i += 10)
            {
                var code = BitConverter.ToInt32(dat, i + 1);

                try
                {
                    string itemPath = stringtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 1 + 5));
                    result.Add(new KeyValuePair<int, LstItem>(code, new LstItem(path, itemPath, code)));
                }
                catch (Exception)
                {
                    Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError3"));
                }
            }
            return Task.FromResult(result);
        }

        /// <summary>
        /// 获取lst文件的代码表键值对 用于比较 Code在前
        /// </summary>
        /// <returns></returns>
        public static Task<ResultData<Dictionary<int, string>>> LstFileTabCodeDic(this PvfGroup pvf, PvfFile file)
        {
            ResultData<Dictionary<int, string>> re = new ResultData<Dictionary<int, string>>();
            Dictionary<int, string> result = new();
            if (file.FileType != PvfFileType.lst)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError4"), file.FileName);
                return Task.FromResult(re);
            }
            var stringtable = pvf.Strtable;

            var dat = file.Data;
            var len = file.DataLen;
            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < len; i += 10)
            {
                var code = BitConverter.ToInt32(dat, i + 1);
                if (!result.ContainsKey(code))
                {
                    try
                    {
                        string itemPath = stringtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 1 + 5));

                        result.Add(code, itemPath);
                    }
                    catch (Exception)
                    {
                        re.Msg = AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError3");
                        return Task.FromResult(re);
                    }
                }
            }
            re.Data = result;
            return Task.FromResult(re);
        }

        /// <summary>
        /// 获取lst文件的代码表键值对 用于比较 Code在前
        /// </summary>
        /// <returns></returns>
        public static Task<ResultData<Dictionary<int, string>>> LstFileTabCodeDic(this PvfGroup pvf, string lstFilePath)
        {
            ResultData<Dictionary<int, string>> re = new ResultData<Dictionary<int, string>>();
            if (lstFilePath == null)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FilePathCannotBeEmpty");
                return Task.FromResult(re);
            }
            if (!pvf.FileList.TryGetValue(lstFilePath, out var file))
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_FileNotExist"), lstFilePath);
                return Task.FromResult(re);
            }
            return LstFileTabCodeDic(pvf, file);
        }

        /// <summary>
        /// 获取lst文件的代码表键值对 用于比较 Path在前
        /// </summary>
        /// <returns></returns>
        public static Task<ResultData<Dictionary<string, int>>> LstFileTabPathDic(this PvfGroup pvf, PvfFile file)
        {
            ResultData<Dictionary<string, int>> re = new ResultData<Dictionary<string, int>>();
            Dictionary<string, int> result = new();
            if (file.FileType != PvfFileType.lst)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError4"), file.FileName);
                return Task.FromResult(re);
            }
            var stringtable = pvf.Strtable;

            var dat = file.Data;
            var len = file.DataLen;
            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < len; i += 10)
            {
                try
                {
                    var code = BitConverter.ToInt32(dat, i + 1);
                    string itemPath = stringtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 1 + 5));
                    if (!result.ContainsKey(itemPath))
                    {
                        result.Add(itemPath, code);
                    }
                }
                catch (Exception)
                {
                    re.Msg = AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError3");
                    return Task.FromResult(re);
                }
            }

            re.Data = result;
            return Task.FromResult(re);
        }

        public static Task<ResultData<Dictionary<string, int>>> LstFileTabPathDic(this PvfGroup pvf, string lstFilePath)
        {
            ResultData<Dictionary<string, int>> re = new ResultData<Dictionary<string, int>>();
            if (lstFilePath == null)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FilePathCannotBeEmpty");
                return Task.FromResult(re);
            }
            if (!pvf.FileList.TryGetValue(lstFilePath, out var file))
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), lstFilePath);
                return Task.FromResult(re);
            }
            return LstFileTabPathDic(pvf, file);
        }

        /// <summary>
        /// 获取lst文件的 字典表
        /// </summary>
        /// <returns></returns>
        public static ResultData<Dictionary<int, LstItem>> GetLstDicTable(this PvfGroup pvf, PvfFile file)
        {
            ResultData<Dictionary<int, LstItem>> re = new ResultData<Dictionary<int, LstItem>>();

            if (file.FileType != PvfFileType.lst)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError4"), file.FileName);
                return re;
            }
            var stringtable = pvf.Strtable;
            Dictionary<int, LstItem> result = new();
            var dat = file.Data;
            var len = file.DataLen;

            var path = file.FilePathHeader;
            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < len; i += 10)
            {
                var code = BitConverter.ToInt32(dat, i + 1);
                if (!result.ContainsKey(code))
                {
                    try
                    {
                        string itemPath = stringtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 1 + 5));

                        result.Add(code, new LstItem(path, itemPath, code));
                    }
                    catch (Exception)
                    {
                        re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError5"), code, file.FileName);
                        return re;
                    }
                }
            }

            re.Data = result;
            return re;
        }

        /// <summary>
        /// 获取lst文件的 字典表
        /// </summary>
        /// <returns></returns>
        public static ResultData<Dictionary<int, LstItem>> GetLstDicTable(this PvfGroup pvf, string filePath)
        {
            ResultData<Dictionary<int, LstItem>> re = new ResultData<Dictionary<int, LstItem>>();
            if (!pvf.FileList.TryGetValue(filePath, out var file))
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath);
            }
            re = GetLstDicTable(pvf, file);
            return re;
        }

        public static Task<List<string>> GetLstFiles(this PvfGroup pvf)
        {
            ConcurrentBag<string> result = new();
            Parallel.ForEach(pvf.FileList.Values, (item, ParallelLoopState) =>
            {
                if (item.FileType == PvfFileType.lst)
                {
                    result.Add(item.FileName);
                }
            });
            return Task.FromResult(result.ToList());
        }

        /// <summary>
        /// 文件内容差异
        /// </summary>
        /// <returns>返回True则代表有差异</returns>
        public static bool FileContentDiff(this PvfGroup pvf, PvfFile file, PvfGroup pvfRight, PvfFile file2, out List<PvfFileDiffType>? diffs)
        {
            diffs = new List<PvfFileDiffType>();

            if (file.FileType == PvfFileType.nut)
            {
                string leftText = pvf.GetFileText(file);
                string rightText = pvfRight.GetFileText(file2);
                //NUT文件忽略注释比较
                //美化代码 并删除注释

                try
                {
                    leftText = new Utools.JSBeautify(leftText, new Utools.JSBeautifyOptions()).GetResult();
                    rightText = new Utools.JSBeautify(rightText, new Utools.JSBeautifyOptions()).GetResult();
                    //去除多行注释/**/
                    Utools.StrHelper.TraitFindReplceMain(leftText, StringComparison.OrdinalIgnoreCase, "/*", "*/", string.Empty, out leftText);
                    Utools.StrHelper.TraitFindReplceMain(rightText, StringComparison.OrdinalIgnoreCase, "/*", "*/", string.Empty, out rightText);
                    if (RemoveComment(leftText) != RemoveComment(rightText))
                    {
                        diffs.Add(PvfFileDiffType.FileContent);
                    }
                }
                catch (Exception ex)
                {
                    AppSetting.Instance.GetIlogger()?.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_PVFCompareError"), file.FileName, file2.FileName));
                }
            }
            else
            {
                if (file.IsScriptFile)
                {
                    if (file.ItemCode != file2.ItemCode)
                    {
                        diffs.Add(PvfFileDiffType.ItemCode);
                    }
                }

                if (!CompareFile(pvf, file, file2, pvfRight))
                {
                    diffs.Add(PvfFileDiffType.FileContent);
                }
            }

            return diffs.Count > 0;
        }

        private static string RemoveComment(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            var arr = text.Split("\r\n", options: StringSplitOptions.RemoveEmptyEntries);
            StringBuilder bui = new StringBuilder();
            foreach (var item in arr)
            {
                var lineArr = item.Replace(" ", string.Empty).Replace("\t", string.Empty);
                if (lineArr.Length >= 2 && lineArr.Substring(0, 2) == "//")
                {
                    //注释忽略
                    continue;
                }
                bui.AppendLine(item);
            }
            return bui.ToString();
        }

        /// <summary>
        /// 比较文件
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="file"></param>
        /// <param name="anotherfile"></param>
        /// <param name="anotherPvf"></param>
        /// <returns></returns>
        private static bool CompareFile(this PvfGroup pvf, PvfFile file, PvfFile anotherfile, PvfGroup anotherPvf)
        {
            if (file.IsScriptFile != anotherfile?.IsScriptFile) return false;

            if (!file.IsScriptFile && !anotherfile.IsScriptFile)
                return DataHelper.BytesEquals(anotherfile.Data, file.Data);

            if (anotherfile.DataLen != file.DataLen) return false;

            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < file.DataLen - 4; i += 5)
            {
                var x = file.Data[i];
                if (x == AppSetting.Instance.PvfConfig.G_ScriptTypeSection || x == AppSetting.Instance.PvfConfig.G_ScriptTypeCommand || x == AppSetting.Instance.PvfConfig.G_ScriptTypeString || x == AppSetting.Instance.PvfConfig.G_ScriptTypeCommandSeparator || x == 10)
                    if (pvf.Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 1))
                        != anotherPvf.Strtable.GetStringItem(BitConverter.ToInt32(anotherfile.Data, i + 1)))
                        return false;

                if (x == AppSetting.Instance.PvfConfig.G_ScriptTypeStringLinkIndex || x == AppSetting.Instance.PvfConfig.G_ScriptTypeFloat || x == AppSetting.Instance.PvfConfig.G_ScriptTypeInt)
                    if (BitConverter.ToInt32(file.Data, i + 1) != BitConverter.ToInt32(anotherfile.Data, i + 1))
                        return false;
            }

            return true;
        }

        /// <summary>
        /// 获取ICON
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        public static ResultData<ImageSource> GetScriptIconSource(this PvfGroup pvf, PvfFile file)
        {
            if (ImagePack2Service.Instance.GetIcon(pvf, file, out var source))
            {
                return new ResultData<ImageSource>()
                {
                    Data = source
                };
            }
            return new ResultData<ImageSource>();
        }

        public static ResultData<ImageSource> GetScriptIconSource(this PvfGroup pvf, string filePath)
        {
            var file = pvf.GetFile(filePath);
            if (file == null)
            {
                return new ResultData<ImageSource>
                {
                    Msg = string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_FileNotExist"), filePath)
                };
            }
            return GetScriptIconSource(pvf, file);
        }

        /// <summary>
        /// 注册lst
        /// </summary>
        /// <returns></returns>
        public static ResultData RegLst(this PvfGroup pvf, string filePath)
        {
            ResultData re = new ResultData();
            try
            {
                PvfFile file = pvf.GetFile(filePath);

                //生成lst
                var lstName = file.GetLstPathHeader();
                if (string.IsNullOrEmpty(lstName))
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError6"), lstName);
                    return re;
                }
                if (!pvf.ListFileTable.LstFilePaths.TryGetValue(lstName, out string? lstFilePath))
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError7"), lstName);
                    return re;
                }

                var text = pvf.GetFileText(pvf.GetFile(lstFilePath));
                var index = pvf.ListFileTable.GetLstNumMax(lstFilePath) + 1;

                var lIndex = filePath.IndexOf("/");
                string rightPath = filePath.Substring(lIndex + 1, filePath.Length - lIndex - 1);
                text += $"\r\n{index}\t`{rightPath}`";
                if (!pvf.SaveFileText(lstFilePath, text))
                {
                    re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_BinaryAniReadError8");
                }
            }
            catch (Exception ex)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FailedToRegisterTheLst"), ex.Message);
            }

            return re;
        }

        public static ResultData<PooledList<PrivewAniData>> GetPrivewAniData(this PvfFile file)
        {
            var re = BinaryAniCompiler.GetAniPrivewData(file);
            if (re.success)
            {
                return new ResultData<PooledList<PrivewAniData>>
                {
                    Data = re.Item2
                };
            }
            else
            {
                return new ResultData<PooledList<PrivewAniData>>
                {
                    Msg = AppSetting.Instance.GetIlogger().GetStr("mess_BinaryAniReadError9")
                };
            }
        }
    }
}
