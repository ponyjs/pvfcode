using Microsoft.Extensions.Hosting;
using System.Diagnostics;

namespace PvfCode.Services.TimeServices
{
    /// <summary>
    /// 游戏进程捕捉 用于停止按钮
    /// </summary>
    public class GameProcessTimeService : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                //await Task.Delay((1000 * 60) * 10); /*10分钟一次*/
                await Task.Delay(500);
                //await Task.Delay(1000);
                try
                {
                    bool isSet = false;
                    foreach (var item in Process.GetProcesses())
                    {
                        if (item.ProcessName.ToLower() == "dnf")
                        {
                            AppSetting.Instance.GameOptions.GameUserA.GameIsStop = false;
                            isSet = true;
                        }
                    }
                    if (!isSet)
                    {
                        AppSetting.Instance.GameOptions.GameUserA.GameIsStop = true;
                    }
                }
                catch (Exception)
                {
                }
            }
        }
    }
}