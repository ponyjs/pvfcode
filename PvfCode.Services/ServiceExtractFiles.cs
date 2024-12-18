using DevExpress.Mvvm.Native;
using PvfCode.Dot;
using PvfCode.LoggerBase;
using PvfCode.Models.Pvf;
using PvfCode.Services.ExtractFilesModel;
using SevenZip;
using System.Collections.Concurrent;
using System.Drawing;
using System.Text;
using Utools;

namespace PvfCode.Services
{
    /// <summary>
    /// 提取文件
    /// </summary>
    public class ServiceExtractFiles
    {
        private readonly ExtractConfig Config;
        private readonly PvfGroup Pvf;
        private Ilogger _Logger;

        private Ilogger Logger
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

        public ServiceExtractFiles(PvfGroup pvf, ExtractConfig config)
        {
            this.Pvf = pvf;
            this.Config = config;
        }

        /// <summary>
        /// 提取成功数量
        /// </summary>
        private int SuccessCount = 0;

        private int WorkNum = 0;

        /// <summary>
        /// 开始提取
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData> Extract()
        {
            ResultData status;

            var files = Pvf.GetFiles(Config.SourceFiles);
            var ires = AppSetting.Instance.GetService<Models.Images.IRes>();
            NotificationViewModel notificationViewModel = null;
            Logger.TaskTokenStart();

            if (Config.ExtractTo7zip)
            {
                status = await Task.Run(() => ExtractTo7z(files), Logger.TaskCancellationTokenSource.Token);
                if (!status.IsError)
                {
                    string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_Extract7zComplete"), files.Count);
                    notificationViewModel = new NotificationViewModel(AppSetting.Instance.AppName, msg, ires.VisualStudioBlendLogo2015Pre_16x, AppSetting.Instance.GetIlogger()?.GetStr("mess_OpenFolder"), OpenFolderMethods);
                }
            }
            else
            {
                //status = await ConcurrentExtractToDisk(files);
                status = await Task.Run(() => ExtractToDisk(files), Logger.TaskCancellationTokenSource.Token);
                if (!status.IsError)
                {
                    notificationViewModel = new NotificationViewModel(AppSetting.Instance.AppName, string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExtractLocalComplete"), SuccessCount), ires.VisualStudioBlendLogo2015Pre_16x, AppSetting.Instance.GetIlogger()?.GetStr("mess_OpenFolder"), OpenFolderMethods);
                }
            }
            Config.SourceFiles = null;
            if (!status.IsError)
            {
                if (Config.ExtractSuccessOpenFolder)
                {
                    OpenFolderMethods();
                }
                if (notificationViewModel != null)
                {
                    await Logger.ShowNotification(notificationViewModel);
                }
            }
            Logger.TaskTokenStop();

            return status;
        }

        private async Task<ResultData> ExtractTo7z(List<PvfFile> files)
        {
            ResultData re = new ResultData();
            try
            {
                var cmp = new SevenZipCompressor
                {
                    ArchiveFormat = OutArchiveFormat.SevenZip,
                    CompressionMethod = CompressionMethod.BZip2,
                    VolumeSize = 0,
                    CompressionLevel = CompressionLevel.Fast
                };
                string dllPath = Environment.Is64BitProcess ?
              Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z64.dll")
                  : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z.dll");
                SevenZipBase.SetLibraryPath(dllPath);

                var directory = new ConcurrentDictionary<string, Stream>();

                Dictionary<string, string> lstDic = new Dictionary<string, string>();
                Parallel.ForEach(files, file =>
                {
                    var stream = new MemoryStream();
                    if (!Pvf.ExtractFile(stream, file, Config.DecompileBinaryAni, Config.DecompileScript,
                          Config.ConvertConvertSimplifiedChinese, false, Config.UseCompatibleDecompiler))
                        Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_Extract7zError"), file.FileName));
                    else
                    {
                        directory.TryAdd(file.FileName, stream);
                    }
                });

                if (Config.ExtractCorrespondenceFileLst)
                {
                    var streams = GetadditionalFiles(files);
                    if (streams.Count > 0)
                    {
                        directory.AddRange(streams.ToArray());
                    }
                }

                var progress = AppSetting.Instance.GetService<IProgress<double>>();
                float progressNum = 0;

                cmp.Compressing += CmpCompressing;
                cmp.CompressionFinished += CmpCompressionFinished;
                await Task.Run(() => cmp.CompressStreamDictionary(directory, Config.TargetPath));

                void CmpCompressing(object? sender, ProgressEventArgs e)
                {
                    progressNum += e.PercentDelta;
                    Logger.ProgressUpdate(progressNum / 100);
                }

                void CmpCompressionFinished(object? sender, EventArgs e)
                {
                    Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_Extract7zComplete2"), Config.TargetPath));
                    Logger.ProgressUpdate(100);
                    GC.Collect();
                }
            }
            catch (Exception ex)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_Extract7zError2"), ex.Message);
                Logger.Error(re.Msg);
            }
            return re;
        }

        /// <summary>
        /// 获取额外的包文件
        /// </summary>
        /// <returns></returns>
        private List<KeyValuePair<string, Stream>> GetadditionalFiles(IEnumerable<PvfFile> files)
        {
            List<KeyValuePair<string, Stream>> result = new();
            //提取对应文件的lst
            if (Config.ExtractCorrespondenceFileLst)
            {
                var lstDic = Pvf.FilesToLstDic(files);
                if (lstDic.Count > 0)
                {
                    StringBuilder bui = new StringBuilder();
                    foreach (var item in lstDic)
                    {
                        bui.AppendLine(string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_PasteTo"), item.Key));
                        var dicValue = item.Value.OrderBy(c => c.Key).ToDictionary(pair => pair.Key, pair => pair.Value);

                        foreach (var row in dicValue)
                        {
                            bui.AppendLine($"{row.Key}\t`{row.Value}`");
                        }
                        bui.AppendLine();
                    }
                    result.Add(new KeyValuePair<string, Stream>(AppSetting.Instance.GetIlogger().GetStr("mess_ExtraFile"), Utools.BytesHelper.StringToStream(bui.ToString())));
                    result.Add(new KeyValuePair<string, Stream>(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExtraFileJson"), Utools.BytesHelper.StringToStream(Utools.ObjectConversion.ToJson(lstDic))));
                }
            }
            return result;
        }

        private CancellationTokenSource TaskCancellationTokenSource;

        /// <summary>
        /// 更新进度条任务
        /// </summary>
        /// <returns></returns>
        private async Task UpdateProgressTask(int len)
        {
            while (!TaskCancellationTokenSource.IsCancellationRequested)
            {
                await Task.Delay(500);
                Logger.ProgressUpdate(WorkNum / (float)len);
            }
        }

        private delegate bool ExtractFileDelegate(PvfFile file);

        /// <summary>
        /// 多线程提取
        /// </summary>
        private async Task<ResultData> ConcurrentExtractToDisk(List<PvfFile> files)
        {
            await Task.Delay(1);
            ResultData status = new ResultData();
            var progressNum = DataHelper.GetResolve(files.Count);
            int len = files.Count;
            SuccessCount = 0;
            var progress = AppSetting.Instance.GetService<IProgress<double>>();
            int successCount = 0;
            try
            {
                TaskCancellationTokenSource = new CancellationTokenSource();

                _ = Task.Run(() => UpdateProgressTask(len), TaskCancellationTokenSource.Token);
                ExtractFileDelegate task = this.ExtractFileObj;
                var taskCount = len >= 10 ? 100 : 1;
                Task[] taskList = new Task[taskCount];
                for (int i = 0; i < taskCount; i++)
                {
                    int index = i;
                    taskList[i] = Task.Run(delegate ()
                    {
                        int num = index;
                        var source = files.GetEnumerator();

                        int nValue = 0;
                        while (source.MoveNext())
                        {
                            if (nValue++ == num)
                            {
                                num += taskCount;

                                var nowFile = source.Current;
                                task.Invoke(nowFile);
                                lock (this)
                                {
                                    successCount++;
                                    this.WorkNum++;
                                }
                            }
                        }
                    });
                }
                Task.WaitAll(taskList);
                Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExtractComplete"), successCount, Config.TargetPath));
            }
            catch (Exception ex)
            {
                progress.Report(100);
                status.Msg = ex.Message;
                Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExtractError"), ex.Message));
            }
            TaskCancellationTokenSource.Cancel();
            progress.Report(100);

            Config.SourceFiles = null;
            GC.Collect();
            return status;
        }

        private async Task<ResultData> ExtractToDisk(List<PvfFile> files)
        {
            await Task.Delay(0);
            ResultData status = new ResultData();
            var progressNum = DataHelper.GetResolve(files.Count);
            int len = files.Count;
            SuccessCount = 0;
            var progress = AppSetting.Instance.GetService<IProgress<double>>();

            TaskCancellationTokenSource = new CancellationTokenSource();

            _ = Task.Run(() => UpdateProgressTask(len), TaskCancellationTokenSource.Token);
            try
            {
                var streams = GetadditionalFiles(files);
                if (streams != null && streams.Count > 0)
                {
                    foreach (var item in streams.ToArray())
                    {
                        string path = System.IO.Path.Combine(Config.TargetPath, item.Key);
                        this.CheckNewFileDir(path);
                        await System.IO.File.WriteAllBytesAsync(path, Utools.BytesHelper.StreamToBytes(item.Value));
                        item.Value.Dispose();
                    }
                }
                var lockTarget = new object();

                Parallel.ForEach(files, new ParallelOptions
                {
                    MaxDegreeOfParallelism = len >= 10 ? 10 : 1,
                    CancellationToken = Logger.TaskCancellationTokenSource.Token
                }, item =>
                {
                    if (CancellationToken.None.IsCancellationRequested)
                    {
                    }
                    lock (this)
                    {
                        ExtractFileObj(item);
                        SuccessCount++;
                        WorkNum++;
                    }

                    //if (SuccessCount % progressNum == 0)
                    //    Logger.ProgressUpdate(SuccessCount * 100 / len);
                    //progress.Report(SuccessCount * 100 / len);
                });

                Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExtractComplete2"), SuccessCount, Config.TargetPath));
            }
            catch (Exception ex)
            {
                progress.Report(100);
                status.Msg = ex.Message;
                Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExtractError"), ex.Message));
            }
            TaskCancellationTokenSource.Cancel();

            Config.SourceFiles = null;
            GC.Collect();
            progress.Report(100);
            return status;
        }

        private bool ExtractFileObj(PvfFile file)
        {
            //合成待写出的完整路径
            string fullPath = System.IO.Path.Combine(Config.TargetPath, file.FileName);
            //检查新文件目录是否存在若不存在则创建目录
            CheckNewFileDir(fullPath);
            if (System.IO.File.Exists(fullPath))
            {
                //文件冲突处理
                switch (this.Config.Operation)
                {
                    case Models.Pvf.Enums.FileOperation.Rename:
                        int copyNum = 0;

                        string tempPath = fullPath + $"({copyNum})";

                        while (File.Exists(tempPath))
                        {
                            copyNum++;
                            tempPath = fullPath + $"({copyNum})";
                        }
                        fullPath = tempPath;
                        break;

                    case Models.Pvf.Enums.FileOperation.Skip:
                        return false;

                    case Models.Pvf.Enums.FileOperation.Cancel:
                        throw new Exception(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileExists"), fullPath));
                }
            }

            try
            {
                using (var streamFile = File.Create(fullPath))
                {
                    Pvf.ExtractFile(streamFile, file, Config.DecompileBinaryAni, Config.DecompileScript,
                        Config.ConvertConvertSimplifiedChinese, false, Config.UseCompatibleDecompiler);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExportError"), file.FileName, ex.Message));
            }

            return true;
        }

        /// <summary>
        /// 检查新文件的目录
        /// </summary>
        private void CheckNewFileDir(string filePath)
        {
            var dir = System.IO.Path.GetDirectoryName(filePath);
            if (dir != null && !System.IO.Directory.Exists(dir))
            {
                System.IO.Directory.CreateDirectory(dir);
            }
        }

        private void OpenFolderMethods()
        {
            try
            {
                if (this.Config.ExtractTo7zip)
                {
                    Utools.FileHelper.OpenFolderAndSelectFile(Config.TargetPath);
                }
                else
                {
                    Utools.FileHelper.OpenFolderAndSelectFile(Config.TargetPath);
                }
            }
            catch (Exception ex)
            {
                Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_OpenFolderError"), ex.Message), true, null, true); ;
            }
        }
    }
}