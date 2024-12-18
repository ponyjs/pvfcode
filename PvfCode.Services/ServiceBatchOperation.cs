using DevExpress.Mvvm;
using PvfCode.Dot;
using PvfCode.Models.BatchOperation;
using System.Collections.Concurrent;
using System.Text;
using System.Text.RegularExpressions;
using WinCopies.Collections;

namespace PvfCode.Services
{
    public class ServiceBatchOperation
    {
        private readonly List<BatchOperationConfig> Configs;

        private BatchOperationConfig Config;
        private List<PvfFile> Files { get; set; }

        private readonly PvfGroup Pvf;

        private readonly List<string> FileList;
        private ICommand<(IEnumerable<string>, IEnumerable<string>)> Command;

        public ServiceBatchOperation(PvfGroup pvf, BatchOperationConfig config, ICommand<(IEnumerable<string>, IEnumerable<string>)> command)
        {
            this.Command = command;
            this.Pvf = pvf;
            this.Configs = new List<BatchOperationConfig>();
            Configs.Add(config);
            SucessFileList = new ConcurrentBag<string>();
            ErrorFileList = new ConcurrentBag<string>();
        }

        public ServiceBatchOperation(PvfGroup pvf, List<BatchOperationConfig> configs, ICommand<(IEnumerable<string>, IEnumerable<string>)> command)
        {
            this.Command = command;
            this.Pvf = pvf;
            this.Configs = configs;
            SucessFileList = new ConcurrentBag<string>();
            ErrorFileList = new ConcurrentBag<string>();
        }

        private ConcurrentBag<string> SucessFileList { get; set; }

        private ConcurrentBag<string> ErrorFileList { get; set; }

        /// <summary>
        /// 开始批处理入口 返回 成功后的文件集合
        /// </summary>
        public async Task<ResultData<IEnumerable<string>>> StartMain()
        {
            ResultData re = new();
            foreach (var item in this.Configs)
            {
                this.Config = item;

                re = await this.Run();
                if (re.IsError)
                {
                    return new ResultData<IEnumerable<string>>
                    {
                        Msg = re.Msg,
                        Data = this.SucessFileList
                    };
                }
            }
            var logger = AppSetting.Instance.GetIlogger();
            string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BatchProcessComplete"), this.SucessFileList.Count, ErrorFileList.Count);
            logger?.Success(msg);
            var cmd = new DelegateCommand<BatchOperationLog>(it => OnShowLog(new BatchOperationLog() { ErrorFileList = this.ErrorFileList, SuccessFileList = this.SucessFileList }));
            await logger.ShowNotification(new LoggerBase.NotificationViewModel<BatchOperationLog>(AppSetting.Instance.AppName, msg, AppSetting.Instance.GetRes().VisualStudioBlendLogo2015Pre_16x, AppSetting.Instance.GetIlogger()?.GetStr("mess_ViewDetails"), cmd));
            return new ResultData<IEnumerable<string>>
            {
                Data = this.SucessFileList
            };
        }

        private async Task<ResultData> Run()
        {
            //检查是否需要过滤
            ResultData re = new ResultData();
            if (Config.FileTypes != null && Config.FileTypes.Count > 0)
            {
                List<string> newImportItems = new();
                if (Config.RemoveOrKeepFileType == Models.Pvf.Enums.RemoveOrKeepFileType.保留)
                {
                    foreach (var item in Config.SourceFiles)
                    {
                        if (Config.FileTypes.Contains(System.IO.Path.GetExtension(item)))
                        {
                            newImportItems.Add(item);
                        }
                    }
                }
                else
                {
                    //排除
                    foreach (var item in Config.SourceFiles)
                    {
                        if (!Config.FileTypes.Contains(System.IO.Path.GetExtension(item)))
                        {
                            newImportItems.Add(item);
                        }
                    }
                }
                Config.SourceFiles = newImportItems.ToHashSet();
                if (Config.SourceFiles.Count == 0)
                {
                    re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_BatchProcessNoFile");
                    return re;
                }
            }

            this.Files = Pvf.GetFiles(this.Config.SourceFiles);

            switch (Config.BatchOperationType)
            {
                case Models.BatchOperation.Enums.BatchOperationType.DefaultFindReplace:
                    re = await DefaultFindReplace();

                    break;

                case Models.BatchOperation.Enums.BatchOperationType.TraitFindReplce:
                    re = await TraitFindReplce();
                    break;

                case Models.BatchOperation.Enums.BatchOperationType.AddContent:
                    re = await AddContent();
                    break;

                case Models.BatchOperation.Enums.BatchOperationType.DeleteSection:
                    re = await DeleteSectionTask();
                    break;

                default:
                    break;
            }

            this.Config.SourceFiles = null;
            if (re.IsError)
            {
                return re;
            }
            return re;
        }

        private void OnShowLog(BatchOperationLog log)
        {
            this.Command.Execute((log.SuccessFileList, log.ErrorFileList));
        }

        /// <summary>
        /// 特征替换
        /// </summary>
        /// <returns></returns>
        private Task<ResultData> TraitFindReplce()
        {
            ResultData re = new ResultData();
            try
            {
                var act = TraitFindReplceTask();
                foreach (var item in Files)
                {
                    act(item);
                }
                //Parallel.ForEach(this.Files, item =>
                //{
                //    act(item);
                //});
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }

            return Task.FromResult(re);
        }

        private Action<PvfFile> TraitFindReplceTask()
        {
            string findKeyword = Config.FindStartKeyword;
            string findEndKeyword = Config.FindEndKeyword;
            string replace = Config.TraitReplaceKeyword;

            StringComparison stringComparison = StringComparison.OrdinalIgnoreCase;
            if (Config.CaseSensitive)
            {
                stringComparison = StringComparison.Ordinal;
            }
            Action<PvfFile> act = file =>
            {
                var text = Pvf.GetFileText(file, AppSetting.Instance.PvfConfig.DefaultEncoding);

                if (text != null)
                {
                    if (Utools.StrHelper.TraitFindReplceMain(text, stringComparison, findKeyword, findEndKeyword, replace, out text))
                    {
                        if (Pvf.SaveFileText(file, text, AppSetting.Instance.PvfConfig.DefaultEncoding))
                        {
                            this.SucessFileList.Add(file.FileName);
                        }
                        else
                        {
                            ErrorFileList.Add(file.FileName);
                        }
                    }
                    else
                    {
                        ErrorFileList.Add(file.FileName);
                    }
                }
                else
                {
                    ErrorFileList.Add(file.FileName);
                }
            };
            return act;
        }

        /// <summary>
        /// 普通查找替换
        /// </summary>

        private Task<ResultData> DefaultFindReplace()
        {
            ResultData re = new ResultData();
            try
            {
                var act = DefaultFindReplaceDefault();
                foreach (var item in Files)
                {
                    act(item);
                }
                //Parallel.ForEach(this.Files, item =>
                //{
                //    act(item);
                //});
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }

            return Task.FromResult(re);
        }

        /// <summary>
        /// 普通 查找替换
        /// </summary>
        /// <returns></returns>
        private Action<PvfFile> DefaultFindReplaceDefault()
        {
            Regex pattern = null;
            string replaceString = null;
            try
            {
                RegexOptions options = RegexOptions.Compiled | RegexOptions.Multiline;
                if (!Config.CaseSensitive)
                {
                    options |= RegexOptions.IgnoreCase;
                }
                string searchKeyword = Config.FindKeyword;
                if (!Config.RegularExpression)
                {
                    searchKeyword = Regex.Escape(Config.FindKeyword);
                }

                pattern = new Regex(searchKeyword, options);

                replaceString = Utools.StrHelper.Transform(Config.ReplaceKeyword);

                if (Config.WholeWordMatch)
                {
                    replaceString = string.Format(@"\b{0}\b", replaceString);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BatchProcessRegexError"), ex.Message));
            }

            Action<PvfFile> act = file =>
            {
                string text = Pvf.GetFileText(file, AppSetting.Instance.PvfConfig.DefaultEncoding);
                if (text != null && pattern.IsMatch(text))
                {
                    text = pattern.Replace(text, replaceString);
                    if (Pvf.SaveFileText(file, text, AppSetting.Instance.PvfConfig.DefaultEncoding))
                    {
                        SucessFileList.Add(file.FileName);
                    }
                }
                else
                {
                    ErrorFileList.Add(file.FileName);
                }
            };
            return act;
        }

        /// <summary>
        /// 删除指定标签
        /// </summary>
        /// <returns></returns>
        private Action<PvfFile> DeleteSection()
        {
            string keyword = this.Config.DeleteSectionKeyword;
            StringComparison stringComparison = StringComparison.OrdinalIgnoreCase;
            Action<PvfFile> action = null;
            string endSectionName = Config.GetEndSectionName();
            if (Config.HasEndSection)
            {
                action = file =>
                {
                    string text = Pvf.GetFileText(file, AppSetting.Instance.PvfConfig.DefaultEncoding);
                    if (!string.IsNullOrEmpty(text))
                    {
                        //开始到结束 使用特征替换就完了。。。
                        if (Utools.StrHelper.TraitFindReplceMain(text, stringComparison, Config.DeleteSectionKeyword, endSectionName, string.Empty, out text))
                        {
                            if (this.Pvf.SaveFileText(file, text))
                            {
                                SucessFileList.Add(file.FileName);
                            }
                            else
                            {
                                ErrorFileList.Add(file.FileName);
                            }
                        }
                        else
                        {
                            ErrorFileList.Add(file.FileName);
                        }
                    }
                    else
                    {
                        ErrorFileList.Add(file.FileName);
                    }
                };
            }
            else
            {
                action = file =>
                {
                    string text = Pvf.GetFileText(file, AppSetting.Instance.PvfConfig.DefaultEncoding);

                    if (!string.IsNullOrEmpty(text))
                    {
                        if (text.Contains(text))
                        {
                            var arr = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                            if (arr != null && arr.Any())
                            {
                                StringBuilder bui = new StringBuilder();

                                var list = arr.ToList();
                                int index = list.Select(it => it.Replace("\t", string.Empty)).ToList().IndexOf(keyword);
                                bool success = false;
                                while (index != -1)
                                {
                                    if (Config.KeepDeleteSection)
                                    {
                                        if (index + Config.DeleteSectionLineNumber < list.Count)
                                        {
                                            list.RemoveRange(index + 1, Config.DeleteSectionLineNumber);
                                            success = true;
                                        }
                                    }
                                    else
                                    {
                                        if (index + Config.DeleteSectionLineNumber <= list.Count)
                                        {
                                            list.RemoveRange(index, Config.DeleteSectionLineNumber + 1);
                                            success = true;
                                        }
                                    }
                                    if (index + 1 >= list.Count - 1)
                                    {
                                        index = -1;
                                    }
                                    else
                                    {
                                        index = list.Select(it => it.Replace("\t", string.Empty)).ToList().IndexOf(keyword, index + 1);
                                    }
                                }
                                if (success)
                                {
                                    if (Pvf.SaveFileText(file, string.Join("\r\n", list)))
                                    {
                                        SucessFileList.Add(file.FileName);
                                    }
                                    else
                                    {
                                        ErrorFileList.Add(file.FileName);
                                    }
                                }
                                else
                                {
                                    ErrorFileList.Add(file.FileName);
                                }
                            }
                        }
                    }
                };
            }
            return action;
        }

        private void ThreadBuilderAppedLine(StringBuilder bui, string newText)
        {
            lock (this)
            {
                bui.AppendLine(newText);
            }
        }

        /// <summary>
        ///  删除指定标签
        /// </summary>
        /// <returns></returns>
        private Task<ResultData> DeleteSectionTask()
        {
            ResultData re = new ResultData();
            try
            {
                var act = DeleteSection();
                foreach (var item in Files)
                {
                    act(item);
                }
                //Parallel.ForEach(this.Files, item =>
                //{
                //    act(item);
                //});
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }

            return Task.FromResult(re);
        }

        public Task<ResultData> AddContent()
        {
            ResultData re = new ResultData();
            try
            {
                Action<PvfFile> act = file =>
                {
                    string text = Pvf.GetFileText(file, AppSetting.Instance.PvfConfig.DefaultEncoding);
                    Pvf.SaveFileText(file, text + "\r\n" + Config.AddContent);
                };

                foreach (var item in Files)
                {
                    act(item);
                    SucessFileList.Add(item.FileName);
                }
                //Parallel.ForEach(this.Files, item =>
                //{
                //    act(item);
                //    SucessFileList.Add(item.FileName);
                //});
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }

            return Task.FromResult(re);
        }
    }
}