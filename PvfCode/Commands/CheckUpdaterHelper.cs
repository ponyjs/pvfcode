using AutoUpdaterDotNET;
using Newtonsoft.Json;
using System;
using System.Threading;

namespace PvfCode
{
    internal class CheckUpdaterHelper
    {
        internal const string AutoUpdateUrl = "http://api.pvfcode.cn/CheckAutoUpdater";

        /// <summary>
        /// 检查更新
        /// </summary>
        /// <param name="isShowErrorMsg">显示错误信息</param>
        public static void CheckUpdate(bool isShowErrorMsg)
        {
            AutoUpdater.RunUpdateAsAdmin = false;//更新时禁用管理员权限 避免无法拖拽！
            AutoUpdater.ReportErrors = isShowErrorMsg;
            AutoUpdater.ShowRemindLaterButton = false;//禁用稍后提醒
            AutoUpdater.ShowSkipButton = true;//显示跳过按钮
            AutoUpdater.Mandatory = false;//禁用忽略按钮

            //指定下载位置
            //AutoUpdater.DownloadPath = @"J:\360MoveData\Users\Administrator\Desktop\新建文件夹 (2).test.zip";
            AutoUpdater.ParseUpdateInfoEvent += AutoUpdater_ParseUpdateInfoEvent;
            //AutoUpdater.ApplicationExitEvent += AutoUpdater_ApplicationExitEvent;
            AutoUpdater.Start(AutoUpdateUrl);
        }

        /// <summary>
        /// 手动处理自动更新退出逻辑
        /// </summary>
        private static void AutoUpdater_ApplicationExitEvent()
        {
            Thread.Sleep(500);
            App.OnExit();
        }

        /// <summary>
        /// 自定义解析程序
        /// </summary>
        /// <param name="args"></param>
        /// <exception cref="NotImplementedException"></exception>
        private static void AutoUpdater_ParseUpdateInfoEvent(ParseUpdateInfoEventArgs args)
        {
            dynamic? json = JsonConvert.DeserializeObject(args.RemoteData);
            try
            {
                args.UpdateInfo = new UpdateInfoEventArgs
                {
                    CurrentVersion = json.Version,
                    ChangelogURL = json.Changelog,
                    DownloadURL = json.DownloadUrl,
                    Mandatory = new Mandatory
                    {
                        Value = json.Mandatory.value,
                        UpdateMode = json.Mandatory.mode,
                        MinimumVersion = json.Mandatory.minVersion
                    },
                    //CheckSum = new CheckSum
                    //{
                    //    Value = json.checksum.value,
                    //    HashingAlgorithm = json.checksum.hashingAlgorithm,

                    //}
                };
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error($"更新程序自定义JSON失败：{ex.Message}");
            }
        }
    }
}