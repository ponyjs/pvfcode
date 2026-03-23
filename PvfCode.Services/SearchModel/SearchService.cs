using DevExpress.Mvvm.POCO;
using GMTool.Dot;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using PvfCode.Dot;
using PvfCode.LoggerBase;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.GMTool.Models;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;
using Utools;

namespace PvfCode.Services.SearchModel
{
    public class SearchService
    {
        private Ilogger _Logger;

        public Ilogger Logger
        {
            get
            {
                if (_Logger == null) _Logger = AppSetting.Instance.GetService<Ilogger>();
                return _Logger;
            }
        }

        private readonly PvfGroup Group;

        /// <summary>
        /// 搜索配置
        /// </summary>
        private readonly SearchConfig Config;

        /// <summary>
        /// 搜索结果
        /// </summary>
        private ConcurrentHashSet<string> Result { get; set; }

        private string LeftKeyword { get; set; }
        private string RightKeyword { get; set; }
        private readonly bool AllowLog;

        public SearchService(SearchConfig config, PvfGroup group, bool allowLog = true)
        {
            this.Config = config;
            Result = new();
            this.Group = group;

            if (AppSetting.Instance.PvfConfig.DefaultEncoding == EncodingType.TW)
            {
                //简体转换繁体
                this.LeftKeyword = Utools.ChineseHelper.ToTraditional(this.LeftKeyword);
                this.RightKeyword = Utools.ChineseHelper.ToTraditional(this.RightKeyword);
            }
            AllowLog = allowLog;
        }

        public async Task<ResultData<HashSet<string>>> Search()
        {
            ResultData<HashSet<string>> re = new ResultData<HashSet<string>>();
            try
            {
                await Task.Delay(1);
                var checkError = CheckError();
                if (checkError.IsError)
                {
                    return new ResultData<HashSet<string>>() { Msg = checkError.Msg };
                    //return Task.FromResult(new ResultData<HashSet<string>>() { Msg = checkError.Msg });
                }

                Regex reg = null;
                if (Config.UseRegularExpression && Config.Type == SearchType.ScriptContent && Config.ScriptContentSearchMode == Enums.ScriptContentSearchMode.基于文本 && !Config.Trait)
                {
                    try
                    {
                        Config.Regex = new Regex(Config.ScriptContent);
                    }
                    catch (Exception ex)
                    {
                        re.Msg = string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_StringLinkRegexError"), ex.Message);
                    }
                }
                byte[] bytes = null;
                var keyNum = 0;
                var nums = new HashSet<int>();

                var listBag = new ConcurrentBag<string>();
                Action<PvfFile> act = null;

                switch (this.Config.Type)
                {
                    case SearchType.Num:
                        act = SearchNum(keyNum, listBag);
                        break;

                    case SearchType.Strings:
                        act = SearchStrings(nums, keyNum, listBag);
                        break;

                    case SearchType.FileName:
                        act = SearchFileName(listBag);
                        break;

                    case SearchType.ScriptContent:
                        act = SearchScriptContent(listBag);
                        break;

                    case SearchType.Name:
                        act = SearchName(listBag);
                        break;
                }
                if (act == null)
                {
                    re.Msg = "ActionIsNull";
                    return re;
                }
                List<PvfFile> sourceFiles = new List<PvfFile>();
                var removeOrKeep = Config.FileTypesString != null && Config.FileTypesString.Count > 0;
                //保留或排除文件
                if (Config.SourceType != SearchSourceType.AllFiles)
                {
                    if (removeOrKeep)
                    {
                        foreach (var item in Config.SearchResult)
                        {
                            if (MachRemoveOrKeep(item))
                            {
                                if (Group.FileList.TryGetValue(item, out var file) && file != null)
                                {
                                    sourceFiles.Add(file);
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (var item in Config.SearchResult)
                        {
                            if (Group.FileList.TryGetValue(item, out var file) && file != null)
                                sourceFiles.Add(file);
                        }
                    }
                }
                else
                {
                    if (removeOrKeep)
                    {
                        sourceFiles = Group.FileList.Where(it => MachRemoveOrKeep(it.Key) && it.Value != null).Select(it => it.Value).ToList();
                    }
                    else
                    {
                        sourceFiles = Group.FileList.Values.ToList();
                    }
                }

                if (Config.SourceType != SearchSourceType.AllFiles)
                {
                    if (Config.SourceType == SearchSourceType.InSearchResultRemove)
                    {
                        this.Result = new(sourceFiles.Select(it => it.FileName));
                    }

                    Parallel.ForEach(sourceFiles, (item, parallelLoopState) =>
                    {
                        if (!ShouldSkipFileContentSearch(item) &&
                            CheckPath(Config.IsUseLikeSearchPath, item.FileName, Config.SearchFolder))
                            act(item);
                    });
                }
                else
                {
                    //Parallel.ForEach(sourceFiles, (item, parallelLoopState) =>
                    //{
                    //    if (CheckPath(Config.IsUseLikeSearchPath, item.FileName, Config.SearchFolder))
                    //        act(item);
                    //});
                    Parallel.ForEach(sourceFiles, (item, state) =>
                    {
                        try
                        {
                            if (!ShouldSkipFileContentSearch(item) &&
                                CheckPath(Config.IsUseLikeSearchPath, item.FileName, Config.SearchFolder))
                                act(item);
                        }
                        catch (Exception ex)
                        {
                            Logger.Error($"[Parallel Error] item={item?.FileName}");
                            Logger.Error(ex.ToString());
                            throw; // 让 Parallel 聚合抛出
                        }
                    });
                    foreach (var item in listBag)
                        AddSearchResult(item);
                    listBag = null;
                }

                nums = null;
                if (AllowLog)
                {
                    string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkSearchResult"), this.Result.Count);
                    Logger?.Success(msg);
                }
                return new ResultData<HashSet<string>> { Data = this.Result.ToHashSet() };
            }
            catch (Exception ex)
            {
                if (AllowLog)
                {
                    Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkSearchError"), Config.Type, ex.Message, ex.Source, ex.StackTrace));
                }
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 保留或排除要查找的后缀名
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns>返回False表示不搜索该文件</returns>
        public bool MachRemoveOrKeep(string filePath)
        {
            //FileTypesString的格式为 string[] {".ani",".equ"} 这样子的
            if (Config.RemoveOrKeep == RemoveOrKeepFileType.保留)
            {
                return Config.FileTypesString.Contains(System.IO.Path.GetExtension(filePath));
            }
            else
            {
                //排除
                return !Config.FileTypesString.Contains(System.IO.Path.GetExtension(filePath));
            }
        }
        
        private ResultData CheckError()
        {
            ResultData re = new ResultData();
            if (this.Config.Type == SearchType.Num)
            {
                if (this.Config.Keyword.IndexOf('.') > 0)
                {
                    if (!float.TryParse(Config.Keyword, out _))
                    {
                        re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FloatError");
                    }
                }
                else if (!int.TryParse(Config.Keyword, out _))
                {
                    re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_IntError");
                }
            }
            return re;
        }

        private bool ShouldSkipFileContentSearch(PvfFile? file)
        {
            if (file == null || Group.VersionType == PvfVersionType.V70_85 || !Config.UseSkipContentPreloadExtensions)
            {
                return false;
            }

            return Config.Type != SearchType.FileName
                && AppSetting.Instance.PvfConfig.ShouldSkipContentPreload(file.FileName);
        }

        /// <summary>
        /// 搜索 整数 浮点数
        /// </summary>
        /// <param name="keyNum"></param>
        /// <param name="listBag"></param>
        /// <returns></returns>
        private Action<PvfFile> SearchNum(int keyNum, ConcurrentBag<string> listBag)
        {
            Action<PvfFile> act;

            if (this.Config.Keyword.IndexOf('.') > 0)
            {
                var single = float.Parse(Config.Keyword);
                keyNum = BitConverter.ToInt32(BitConverter.GetBytes(single), 0);
            }
            else
            {
                keyNum = int.Parse(Config.Keyword);
            }

            if (Config.SourceType != SearchSourceType.AllFiles)

            {
                act = file =>
                {
                    try
                    {
                        if (file.SearchNum(keyNum))
                        {
                            AddSearchResult(file.FileName);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkSearchError"), Config.Type, ex.Message, ex.Source, ex.StackTrace));
                    }
                };
            }
            else
            {
                act = file =>
                {
                    try
                    {
                        if (file.SearchNum(keyNum))
                        {
                            listBag.Add(file.FileName);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLinkSearchError"), Config.Type, ex.Message, ex.Source, ex.StackTrace));
                    }
                };
            }
            return act;
        }

        /// <summary>
        /// 搜索 字符串 字符串链接
        /// </summary>
        /// <returns></returns>
        private Action<PvfFile> SearchStrings(HashSet<int> nums, int keyNum, ConcurrentBag<string> listBag)
        {
            Action<PvfFile> act;
            string keyword = Config.Keyword;
            if (AppSetting.Instance.PvfConfig.DefaultEncoding == EncodingType.TW)
            {
                keyword = Utools.ChineseHelper.ToTraditional(Config.Keyword);
            }
            //正则表达式
            if (Config.UseRegularExpression)
            {
                Group.Strtable.FindStringItem(nums, keyword,
                  Config.IsStartMatch, false,
                  Config.Regex);
                Group.Strview.SearchstrInFiles(nums, Group.Strtable,
                    keyword,
                    Config.IsStartMatch, false, Config.Regex);
            }
            else if (Config.WholeWordMatch)
            {
                //全词匹配
                Group.Strtable.FindStringItem(nums, keyword,
                Config.IsStartMatch, true, null);
                Group.Strview.SearchstrInFiles(nums, Group.Strtable,
                  keyword,
                    Config.IsStartMatch, true, null);
            }
            else
            {
                Group.Strtable.FindStringItem(nums, keyword,
                   Config.IsStartMatch, false, null);
                Group.Strview.SearchstrInFiles(nums, Group.Strtable,
                 keyword,
                    Config.IsStartMatch, false, null);
            }

            if (Config.SourceType != SearchSourceType.AllFiles)
                act = file =>
                {
                    if (file.SearchString(nums))
                        AddSearchResult(file.FileName);
                };
            else
                act = file =>
                {
                    if (file.SearchString(nums))
                        listBag.Add(file.FileName);
                };

            return act;
        }

        /// <summary>
        /// 搜索文件名
        /// </summary>
        /// <param name="keyNum"></param>
        /// <param name="listBag"></param>
        /// <returns></returns>
        private Action<PvfFile> SearchFileName(ConcurrentBag<string> listBag)
        {
            Action<PvfFile> act;

            act = file =>
            {
                if (Config.UseRegularExpression)//正则表达式
                {
                    if (Config.Regex != null && Config.Regex.IsMatch(file.FileName))
                    {
                        AddSearchResult(file, listBag, Config.SourceType != SearchSourceType.AllFiles);
                        //AddSearchResult(file.FileName);
                    }
                }
                else if (Config.WholeWordMatch)//全词匹配
                {
                    if (LikeOperator.LikeString(file.FileName, Config.Keyword, CompareMethod.Binary))
                    {
                        AddSearchResult(file, listBag, Config.SourceType != SearchSourceType.AllFiles);
                    }
                }
                else
                {
                    if (Config.IsStartMatch && file.FileName.IndexOf(Config.Keyword, StringComparison.OrdinalIgnoreCase) == 0)
                    {
                        AddSearchResult(file, listBag, Config.SourceType != SearchSourceType.AllFiles);
                    }
                    if (!Config.IsStartMatch && file.FileName.IndexOf(Config.Keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        AddSearchResult(file, listBag, Config.SourceType != SearchSourceType.AllFiles);
                    }
                }
            };
            return act;
        }

        /// <summary>
        /// 搜索脚本文件内容
        /// </summary>
        /// <returns></returns>
        private Action<PvfFile> SearchScriptContent(ConcurrentBag<string> listBag)
        {
            Action<PvfFile> act;

            if (Config.Trait)
            {
                return SearchScriptContentTrait(listBag);
            }
            else
            {
                if (Config.ScriptContentSearchMode == Enums.ScriptContentSearchMode.二进制)
                {
                    var (success, bytes) =
                        new ScriptFileCompilerOl(Group).EncryptScriptText(Config.ScriptContent,
                            true);
                    if (success)
                    {
                        if (Config.SourceType != SearchSourceType.AllFiles)
                            act = file =>
                            {
                                if (file.IsScriptFile && file.SearchDataText(bytes))
                                {
                                    AddSearchResult(file.FileName);
                                }
                            };
                        else
                            act = file =>
                            {
                                if (file.IsScriptFile && file.SearchDataText(bytes))
                                {
                                    listBag.Add(file.FileName);
                                }
                            };
                    }
                    else
                    {
                        Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_SearchBinaryError"));
                        return null;
                    }
                }
                else
                {
                    if (Config.SourceType != SearchSourceType.AllFiles)
                        act = file =>
                        {
                            if (file.FileName != "stringtable.bin")
                            {
                                var text = Group.GetFileText(file, AppSetting.Instance.PvfConfig.GetEncoding(file));
                                if (text != null)
                                {
                                    bool find = false;
                                    if (Config.UseRegularExpression)
                                    {
                                        find = Config.Regex.IsMatch(text);
                                    }
                                    else
                                    {
                                        find = text.Length != 0 && text.IndexOf(this.Config.ScriptContent, StringComparison.OrdinalIgnoreCase) != -1;
                                    }
                                    if (find)
                                    {
                                        AddSearchResult(file.FileName);
                                    }
                                }
                            }
                        };
                    else
                        act = file =>
                        {
                            if (file.FileName != "stringtable.bin")
                            {
                                var text = Group.GetFileText(file, AppSetting.Instance.PvfConfig.GetEncoding(file));
                                if (text != null)
                                {
                                    bool find = false;
                                    if (Config.UseRegularExpression)
                                    {
                                        find = Config.Regex.IsMatch(text);
                                    }
                                    else
                                    {
                                        find = text.Length != 0 && text.IndexOf(this.Config.ScriptContent, StringComparison.OrdinalIgnoreCase) != -1;
                                    }
                                    if (find)
                                    {
                                        AddSearchResult(file.FileName);
                                    }
                                }
                            }
                        };
                }

                return act;
            }
        }

        /// <summary>
        /// 搜索脚本文件 特征搜索
        /// </summary>
        /// <returns></returns>
        private Action<PvfFile> SearchScriptContentTrait(ConcurrentBag<string> listBag)
        {
            Action<PvfFile> act;

            if (Config.SourceType != SearchSourceType.AllFiles)
                act = file =>
                {
                    var text = Group.GetFileText(file, AppSetting.Instance.PvfConfig.GetEncoding(file));
                    if (text != null && text.Length != 0)
                    {
                        int startIndex = text.IndexOf(this.Config.ScriptContentStart, StringComparison.Ordinal);
                        if (startIndex != -1 && text.IndexOf(this.Config.ScriptContentStop, startIndex, StringComparison.Ordinal) != -1)
                        {
                            AddSearchResult(file.FileName);
                        }
                    }
                };
            else
                act = file =>
                {
                    var text = Group.GetFileText(file, AppSetting.Instance.PvfConfig.GetEncoding(file));
                    if (text != null && text.Length != 0)
                    {
                        int startIndex = text.IndexOf(this.Config.ScriptContentStart, StringComparison.Ordinal);
                        if (startIndex != -1 && text.IndexOf(this.Config.ScriptContentStop, startIndex, StringComparison.Ordinal) != -1)
                        {
                            listBag.Add(file.FileName);
                        }
                    }
                };
            return act;
        }

        private Action<PvfFile> SearchName(ConcurrentBag<string> listBag)
        {
            Action<PvfFile> act;
            string keyword = Config.Keyword;
            if (AppSetting.Instance.PvfConfig.DefaultEncoding == EncodingType.TW)
            {
                if (AppSetting.Instance.PvfConfig.FileTextTraditionalConvertSimplified)
                {
                    keyword = Utools.ChineseHelper.ToSimplified(Config.Keyword);
                }
                else
                {
                    keyword = Utools.ChineseHelper.ToTraditional(Config.Keyword);
                }
            }
            act = file =>
            {
                if (Config.UseRegularExpression)
                {
                    if (file.SearchName(Group, Config.IsStartMatch, keyword,
                                false, Config.Regex))

                        AddSearchResult(file, listBag, Config.SourceType != SearchSourceType.AllFiles);
                }
                else if (Config.WholeWordMatch)
                {
                    if (file.SearchName(this.Group, false, keyword, false,
                             null))
                        AddSearchResult(file, listBag, Config.SourceType != SearchSourceType.AllFiles);
                }
                else
                {
                    if (file.SearchName(this.Group, Config.IsStartMatch, keyword,
                              true, null))
                        AddSearchResult(file, listBag, Config.SourceType != SearchSourceType.AllFiles);
                }
            };

            return act;
        }
        //public static EncodingType GetSearchEncoding(PvfFile File)
        //{
        //    if (AppSetting.Instance.PvfConfig.DefaultVersionType != PvfVersionType.V70_85)
        //    {
        //        if (File.FileEntity.Type != 1)
        //        {
        //            return EncodingType.Unicode;
        //        }
        //        else
        //        {
        //            return AppSetting.Instance.PvfConfig.DefaultEncoding;
        //        }
        //    }

        //    return AppSetting.Instance.PvfConfig.DefaultEncoding;
        //}
        /// <summary>
        /// 添加搜索结果
        /// </summary>
        private void AddSearchResult(string filePath)
        {
            if (this.Config.SourceType == SearchSourceType.InSearchResultRemove)
                this.Result.Remove(filePath);
            else
                this.Result.Add(filePath);
        }

        /// <summary>
        ///添加搜索结果
        /// </summary>
        /// <param name="file"></param>
        /// <param name="listBag"></param>
        /// <param name="isAddInResult">是否为添加到结果</param>
        private void AddSearchResult(PvfFile file, ConcurrentBag<string> listBag, bool isAddInResult)
        {
            if (isAddInResult)
            {
                AddSearchResult(file.FileName);
            }
            else
            {
                listBag.Add(file.FileName);
            }
        }

        private static bool CheckPath(bool isUseLikeSearchPath, string fileName, string path)
        {
            //if (isUseLikeSearchPath)
            //{
            //    return Utools.PathsHelper.IsPathMatchEx(fileName, path);
            //}
            //else
            //{
            //    return true;
            //}
            return isUseLikeSearchPath && Utools.PathsHelper.IsPathMatchEx(fileName, path) ||
                   !isUseLikeSearchPath && Utools.PathsHelper.IsPathMatch(fileName, path);
        }

        public Task<ResultData<IEnumerable<ItemCodePostalData>>> SearchItemCode(string keyword, bool wholeWordMatch, bool isStartMatch)
        {
            ResultData<IEnumerable<ItemCodePostalData>> re = new();
            if (AppSetting.Instance.PvfConfig.DefaultEncoding == EncodingType.TW)
            {
                if (AppSetting.Instance.PvfConfig.FileTextTraditionalConvertSimplified)
                {
                    keyword = Utools.ChineseHelper.ToSimplified(keyword);
                }
                else
                {
                    keyword = Utools.ChineseHelper.ToTraditional(keyword);
                }
            }
            ConcurrentBag<ItemCodePostalData> result = new ConcurrentBag<ItemCodePostalData>();
            Action<KeyValuePair<string, PvfFile>> act = row =>
            {
                if (ShouldSkipFileContentSearch(row.Value))
                {
                    return;
                }

                if (row.Value.SearchName(this.Group, isStartMatch, keyword,
                             !wholeWordMatch, null))
                {
                    result.Add(new ItemCodePostalData(row.Value, this.Group));
                }
            };
            Parallel.ForEach(this.Group.FileList
                .Where(it => it.Value.FilePathHeader == "equipment" || it.Value.FilePathHeader == "stackable")
                .Where(it => it.Value.ItemCode != null), (item, parallelLoopState) =>
            {
                act(item);
            });
            re.Data = result;
            return Task.FromResult(re);
        }
    }
}
