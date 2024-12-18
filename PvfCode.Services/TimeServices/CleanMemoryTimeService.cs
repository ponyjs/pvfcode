using Microsoft.Extensions.Hosting;
using System.Runtime.InteropServices;

namespace PvfCode.Services.TimeServices
{
    /// <summary>
    /// 清理内存 定时任务
    /// </summary>
    public class CleanMemoryTimeService : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay((1000 * 60) * 10); /*10分钟一次*/
                //await Task.Delay(5000);
                //await Task.Delay((1000 * 60) * 3);
                try
                {
                    //只有这里使用
                    await Task.Run(GC.Collect);
                }
                catch (Exception ex)
                {
                    //System.Console.WriteLine("刷新Token错误：" + ex.Message);
                }
            }
        }

        #region 内存回收

        [DllImport("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize")]
        public static extern int SetProcessWorkingSetSize(IntPtr process, int minSize, int maxSize);

        /// <summary>
        /// 释放内存
        /// </summary>
        public static void ClearMemory()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
            }
            SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle, -1, -1);
            AppSetting.Instance.GetIlogger().Error("clear");
        }

        #endregion 内存回收
    }
}