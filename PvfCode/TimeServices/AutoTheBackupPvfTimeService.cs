using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PvfCode.TimeServices
{
    /// <summary>
    /// 自动备份PVF定时任务
    /// </summary>
    internal class AutoTheBackupPvfTimeService : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.SleepTimeMinutes * (1000 * 60));
                if (AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.AutoTheBackupPvfIsOpen)
                {
                    try
                    {
                        var pvf = AppCore.ViewModelBase.PVF;

                        if (pvf.PvfIsOpen)
                        {
                            var scriptPath = AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.CreateFilePath(pvf);
                            var saveStatus = await Task.Run(() => pvf.SavePvfPack(scriptPath, true, null));

                            if (!saveStatus.IsError)
                            {
                                if (AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.BackupSuccessLog)
                                {
                                    AppCore.Logger.Success($"{AppSetting.Instance.GetIlogger()?.GetStr("AutoTheBackupPvfTimeService_BackupSuccess")}{scriptPath}");
                                }
                                string backPath = AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.GetBackUpPath(pvf);
                                //移除其他备份 仅保留配置指定文件
                                var files = System.IO.Directory.GetFiles(backPath, "*.pvf");
                                if (files != null && files.Count() > 1)
                                {
                                    List<System.IO.FileInfo> infos = new List<System.IO.FileInfo>();
                                    foreach (var item in files)
                                    {
                                        infos.Add(new System.IO.FileInfo(item));
                                    }
                                    var keep = infos.OrderByDescending(it => it.CreationTime).Take(AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.BackupPvfMaxCount);
                                    if (keep != null || keep.Count() > 0)
                                    {
                                        foreach (var item in files)
                                        {
                                            if (!keep.Any(it => it.FullName == item))
                                            {
                                                try
                                                {
                                                    System.IO.File.Delete(item);
                                                }
                                                catch (Exception)
                                                {
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                AppCore.Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("AutoTheBackupPvfTimeService_BackupPvfError")
                                + saveStatus.Msg);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Console.WriteLine(AppSetting.Instance.GetIlogger()?.GetStr("AutoTheBackupPvfTimeService_BackupPvfError")
                        + ex.Message);
                    }
                }
            }
        }
    }
}