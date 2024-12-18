using Microsoft.Extensions.Hosting;

namespace PvfCode.Services.TimeServices
{
    /// <summary>
    /// 刷新TOKEN 定时任务
    /// </summary>
    public class RefTokenTimeService : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay((1000 * 60) * 60); //一个小时刷新一次
                //await Task.Delay(10000);
                try
                {
                    await ServiceCloud.Instance.RefreshToken();
                    //AppSetting.Instance.GetIlogger()?.Error("REFTOKEN");
                }
                catch (Exception ex)
                {
                    AppSetting.Instance.GetIlogger()?.Error("TOKEN错误请务必复制发送给作者QQ812143836 ：" + ex.Message);
                    //System.Console.WriteLine();
                }
            }
        }
    }
}