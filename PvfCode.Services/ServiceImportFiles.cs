using Collections.Pooled;
using PvfCode.Dot;
using PvfCode.LoggerBase;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.ImportModels;
using SevenZip;
using Utools;

namespace PvfCode.Services
{
    /// <summary>
    /// 导入文件
    /// </summary>
    public class ServiceImportFiles
    {
        private readonly PvfGroup Pvf;
        private readonly ImportConfig Config;
        private LoggerBase.Ilogger _Logger;

        private LoggerBase.Ilogger? Logger
        {
            get
            {
                if (_Logger == null)
                {
                    _Logger = AppSetting.Instance.GetService<LoggerBase.Ilogger>();
                }
                return _Logger;
            }
        }

        public ServiceImportFiles(PvfGroup pvf, ImportConfig config)
        {
            this.Pvf = pvf; this.Config = config;
        }

        /// <summary>
        /// 新文件 导入后加入到树
        /// </summary>
        private ConcurrentHashSet<string> NewTreeFilePaths = new();

        /// <summary>
        /// 开始导入
        /// </summary>
        public async Task<ResultData> Import(bool is7z = false, string filePath7z = null)
        {
            var status = await Task.Run(() => ImportMain(is7z, filePath7z));
            Logger.ProgressUpdate(100);
       
            if (Config.SourceFiles.Count > 0)
            {
                //this.NewTreeFilePaths
                //这里修改为将所有导入的文件加入到文件资源管理器
                var fileList = Config.SourceFiles.Select(it => it.TreeFullPath);
                //更新文件资源管理器
                await Logger.TreeListAddFiles(new PooledList<string>(fileList));
                if (this.Config.ImportSuccessFilePathListAddToSearchPanel)
                {
                    Logger.AddFileListToSearchPanel(new PooledList<string>(fileList));
                }
                //导入成功后跳转到新导入的根节点
                Logger.GoToTreeListNode(NewTreeFilePaths.FirstOrDefault());
            }
            Config.SourceFiles = null;
            if (status.IsError)
            {
                status.Msg += string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportComplete"), status.Data);
                Logger.Error(status.Msg);
                await Logger.ShowNotification(new NotificationViewModel(AppSetting.Instance.AppName, status.Msg, AppSetting.Instance.GetRes()?.ErrorIcon));
            }
            else
            {
                string targetPath = string.IsNullOrEmpty(this.Config.TargetPath) ? AppSetting.Instance.GetIlogger().GetStr("mess_RootFolder") : this.Config.TargetPath;
                string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportComplete2"), status.Data, targetPath);

                Logger.Success(msg);
                await Logger.ShowNotification(new NotificationViewModel(AppSetting.Instance.AppName, msg, AppSetting.Instance.GetRes()?.VisualStudioBlendLogo2015Pre_16x));
            }

            return status;
        }

        private async Task<ResultData<int>> ImportMain(bool is7z, string filePath7z = null)
        {
            Logger?.TaskTokenStart();
            ResultData<int> result = new ResultData<int>();
            //检查是否需要过滤
            if (Config.FileTypes != null && Config.FileTypes.Count > 0)
            {
                List<ImportFileItem> newImportItems = new List<ImportFileItem>();
                if (Config.RemoveOrKeepFileType == Models.Pvf.Enums.RemoveOrKeepFileType.保留)
                {
                    foreach (var item in Config.SourceFiles)
                    {
                        if (Config.FileTypes.Contains(item.Extension))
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
                        if (!Config.FileTypes.Contains(item.Extension))
                        {
                            newImportItems.Add(item);
                        }
                    }
                }
                Config.SourceFiles = newImportItems.ToHashSet();
            }
            if (is7z)
            {
                result = await Task.Run(() => ImportFrom7zTask(filePath7z), Logger.TaskCancellationTokenSource.Token);
            }
            else
            {
                result = await Task.Run(ImportTaskAsync, Logger.TaskCancellationTokenSource.Token);
            }
            Logger?.TaskTokenStop();
            return result;
        }

        /// <summary>
        /// 从7Z压缩包导入文件
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData<int>> ImportFrom7zTask(string filePath7z)
        {
            await Task.Delay(1);
            Logger.Warning(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportFrom7z"));
            int successCount = 0;
            ResultData<int> re = new ResultData<int>();
            string errFile = "";
            try
            {
                string dllPath = Environment.Is64BitProcess ?
Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z64.dll")
   : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z.dll");
                SevenZipBase.SetLibraryPath(dllPath);
                var progressNum = DataHelper.GetResolve(Config.SourceFiles.Count);
                int len = Config.SourceFiles.Count;
                int i = 0;
                using (SevenZipExtractor extr = new SevenZipExtractor(filePath7z))
                {
                    foreach (var importItem in Config.SourceFiles)
                    {
                        if (ImportFrom7z(importItem, extr))
                        {
                            successCount++;
                        }
                        if (i % progressNum == 0)
                            Logger.ProgressUpdate(i / (float)len);
                        i++;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_UnzipError"), errFile));
                re.Msg = ex.Message;
            }
            re.Data = successCount;
            return re;
        }

        private bool ImportFrom7z(ImportFileItem importItem, SevenZipExtractor extr)
        {
            string treePath = importItem.TreeFullPath;
            var file = Pvf.GetFile(treePath);
            using (var stream = new MemoryStream())
            {
                if (file != null)
                {
                    switch (this.Config.Operation)
                    {
                        case Models.Pvf.Enums.FileOperation.Rename:
                            extr.ExtractFile(importItem.IndexForm7zip.Value, stream);
                            int copyNum = 0;

                            string tempPath = treePath + $"({copyNum})";
                            while (Pvf.FileAny(tempPath))
                            {
                                copyNum++;
                                tempPath = treePath + $"({copyNum})";
                            }
                            treePath = tempPath;
                            //重命名后添加为新文件
                            return AddFileFromStream(treePath, stream);

                        case Models.Pvf.Enums.FileOperation.Skip:
                            return false;

                        case Models.Pvf.Enums.FileOperation.Cancel:
                            throw new Exception(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileExists2"), treePath));
                        default:
                            extr.ExtractFile(importItem.IndexForm7zip.Value, stream);
                            break;
                    }

                    return Pvf.ImportUpdateFile(file, stream, treePath, Config.CompileScript, Config.CompileBinaryAni, Config.ConvertToTraditionalChinese, Config.CompileChinaPvfScriptFile, Config.CompileChinaAni);
                }
                else
                {
                    extr.ExtractFile(importItem.IndexForm7zip.Value, stream);
                    return AddFileFromStream(treePath, stream);
                }
            }
        }

        private Task<bool> ImportFrom7zAsync(ImportFileItem importItem, SevenZipExtractor extr)
        {
            string treePath = importItem.TreeFullPath;
            var file = Pvf.GetFile(treePath);
            using (var stream = new MemoryStream())
            {
                if (file != null)
                {
                    switch (this.Config.Operation)
                    {
                        case Models.Pvf.Enums.FileOperation.Rename:
                            extr.ExtractFile(importItem.IndexForm7zip.Value, stream);
                            int copyNum = 0;

                            string tempPath = treePath + $"({copyNum})";
                            while (Pvf.FileAny(tempPath))
                            {
                                copyNum++;
                                tempPath = treePath + $"({copyNum})";
                            }
                            treePath = tempPath;
                            //重命名后添加为新文件
                            return Task.FromResult(AddFileFromStream(treePath, stream));

                        case Models.Pvf.Enums.FileOperation.Skip:
                            return Task.FromResult(false);

                        case Models.Pvf.Enums.FileOperation.Cancel:
                            throw new Exception(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileExists2"), treePath));
                        default:
                            extr.ExtractFile(importItem.IndexForm7zip.Value, stream);
                            break;
                    }

                    return Task.FromResult(Pvf.ImportUpdateFile(file, stream, treePath, Config.CompileScript, Config.CompileBinaryAni, Config.ConvertToTraditionalChinese));
                }
                else
                {
                    extr.ExtractFile(importItem.IndexForm7zip.Value, stream);
                    return Task.FromResult(AddFileFromStream(treePath, stream));
                }
            }
        }

        private ResultData<int> ImportTaskAsync()
        {
            ResultData<int> re = new();

            int successCount = 0;
            try
            {
                int count = 0;
                var max = Config.SourceFiles.Count;
                var progressNum = DataHelper.GetResolve(max);

                foreach (var item in Config.SourceFiles.ToArray())
                {
                    if (ImportFile(item.FullPath, item.TreeFullPath))
                    {
                        successCount++;
                    }

                    if (count % progressNum == 0)
                        Logger.ProgressUpdate(count / (float)max);

                    count++;
                }
            }
            catch (Exception ex)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportError2"), ex.Message);
            }
            re.Data = successCount;
            return re;
        }

        private ResultData<int> ImportTask()
        {
            ResultData<int> re = new();

            int successCount = 0;
            try
            {
                int count = 0;
                var max = Config.SourceFiles.Count;
                var progressNum = DataHelper.GetResolve(max);

                foreach (var item in Config.SourceFiles)
                {
                    if (ImportFile(item.FullPath, item.TreeFullPath))
                    {
                        successCount++;
                    }

                    if (count % progressNum == 0)
                        Logger.ProgressUpdate(count * 100 / max);

                    count++;
                }
            }
            catch (Exception ex)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportError2"), ex.Message);
            }
            re.Data = successCount;
            return re;
        }

        private bool ImportFile(string diskFilePath, string treePath)
        {
            var file = Pvf.GetFile(treePath);

            using (var stream = File.OpenRead(diskFilePath))

                if (file != null)
                {
                    switch (this.Config.Operation)
                    {
                        case Models.Pvf.Enums.FileOperation.Rename:
                            int copyNum = 0;

                            string tempPath = treePath + $"({copyNum})";

                            while (Pvf.FileAny(tempPath))
                            {
                                copyNum++;
                                tempPath = treePath + $"({copyNum})";
                            }
                            treePath = tempPath;
                            //重命名后添加为新文件
                            return AddFileFromStream(treePath, stream);

                        case Models.Pvf.Enums.FileOperation.Skip:
                            return false;

                        case Models.Pvf.Enums.FileOperation.Cancel:
                            throw new Exception(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileExists2"), treePath));
                    }

                    return this.Pvf.ImportUpdateFile(file, stream, treePath, Config.CompileScript, Config.CompileBinaryAni, Config.ConvertToTraditionalChinese, Config.CompileChinaPvfScriptFile, Config.CompileChinaAni);
                }
                else
                {
                    return AddFileFromStream(treePath, stream);
                }
        }

        /// <summary>
        ///     导入一个新增的文件
        /// </summary>
        /// <param name="target"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        private bool AddFileFromStream(string filePath, Stream stream)
        {
            var obj = new PvfFile(filePath);
            var result = Pvf.ImportUpdateFile(obj, stream, filePath, Config.CompileScript, Config.CompileBinaryAni, Config.ConvertToTraditionalChinese, Config.CompileChinaPvfScriptFile, Config.CompileChinaAni);
            if (result)
            {
                filePath = obj.FileName;
                lock (this)
                {
                    
                    Pvf.InitFileEntity(obj);
                    Pvf.FileList.TryAdd(filePath, obj);
                    NewTreeFilePaths.Add(filePath);
                }
            }

            return result;
        }
    }
}