using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors.Helpers;
using Exceptionless;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nito.AsyncEx;

using PvfCode.LoggerBase;
using PvfCode.Models.Images;
using PvfCode.Services.TimeServices;
using PvfCode.SplashScreen;
using PvfCode.Views;
using ServiceLocator;
using System;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ThemedDemo;

//日志服务器搭建教程：https://www.cnblogs.com/wucy/p/14401650.html
//https://blog.csdn.net/Dragon_9527/article/details/109464062
//docker pull exceptionless/exceptionless:7.2.1
//docker run -d -p 5000:80 exceptionless/exceptionless:7.2.1
namespace PvfCode
{
    //http://www.ayjs.net/post/902.html 代码错误提示
    //https://blog.csdn.net/kelebukele/article/details/107025430 手动清理内存
    //https://social.msdn.microsoft.com/Forums/vstudio/en-US/c7c9fde5-3c4c-456c-9085-4cde5d4979c0/memory-leak-on-wpfmvvmprism-memory-increased-when-window-close-and-open-again?forum=wpf 内存泄露说明
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        static App()
        {
            try
            {
                var deleteFile = System.IO.Path.Combine(AppContext.BaseDirectory, "7z64.dll");
                if (!System.IO.File.Exists(deleteFile))
                {
                    //如果7Z.DLL不存在 则写出
                    System.IO.File.WriteAllBytes(deleteFile, SevenZip.Resource1._7z64);
                }

                deleteFile = System.IO.Path.Combine(AppContext.BaseDirectory, "e_sqlite3.dll");
                if (System.IO.File.Exists(deleteFile))
                {
                    System.IO.File.Delete(deleteFile);
                }
                deleteFile = System.IO.Path.Combine(AppContext.BaseDirectory, "WebView2Loader.dll");
                if (System.IO.File.Exists(deleteFile))
                {
                    System.IO.File.Delete(deleteFile);
                }
            }
            catch (Exception)
            {
            }

            SplashScreenManager.Create(() => new PvfCodeSplashScreenWindow()).ShowOnStartup();

            ServiceInjector.InjectServices();

            //解决.NetCore缺失编码的问题
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            AppCore.Logger = new ViewModels.LoggerViewModel();

            ServiceContainer.Instance.AddService<Ilogger>(AppCore.Logger);
            ServiceContainer.Instance.AddService<IRes>(Res.Instance);
        }

        private async void Application_Startup(object sender, StartupEventArgs e)
        {
            //ExceptionlessClient.Default.Register(false);
            ExceptionlessClient.Default.Configuration.ServerUrl = CloudOptionsService.Options.LogServerUrl;
            ExceptionlessClient.Default.Configuration.SetVersion(AppCore.Version);
            ExceptionlessClient.Default.Startup(CloudOptionsService.Options.Log_API_KEY_HERE);

            RegisterEvents();

            try
            {
                ThemeSwitcher.Instance.SwitchTheme(AppSetting.Instance.NowThemeType);
                await LangHelper.SwitchLang(AppSetting.Instance.CurrentLang);
                var win = new MainWindow();

                App.Current.MainWindow = win;
                this.MainWindow = win;
                win.Show();
                //new Window1().Show();

                LoadTimeService();
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg(ex.Message);
            }
        }

        public static void OnExit()
        {
            Environment.Exit(0);
        }

        private static async void ShowMessage(string msg)
        {
            try
            {
                if (msg.Contains("OpenClipboard 失败 (0x800401D0 (CLIPBRD_E_CANT_OPEN))"))
                {
                    return;
                }
                await App.Current.Dispatcher.BeginInvoke(() =>
                {
                    new Views.WinErrorPanel(msg)
                    {
                        WindowStartupLocation = WindowStartupLocation.CenterScreen,
                        Topmost = true
                    }.ShowDialog();
                });
            }
            catch (Exception ex)
            {
                try
                {
                    await Task.Run(() =>
                    ServiceCloud.Instance.DesktopErrorMessage(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ShowMessageError"), GetErrorMess(ex)), Application.ResourceAssembly.GetName().Version.ToString()));
                }
                catch (Exception)
                {
                }
            }
        }

        #region 全局错误捕捉

        /// <summary>
        /// 注册事件
        /// </summary>
        private void RegisterEvents()
        {
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

            //UI线程未捕获异常处理事件（UI主线程）
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;

            //非UI线程未捕获异常处理事件(例如自己创建的一个子线程)
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        /// <summary>
        /// Task错误
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            try
            {
                var exception = e.Exception as Exception;
                if (exception != null)
                {
                    HandleException(exception);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            finally
            {
                e.SetObserved();
            }
        }

        //非UI线程未捕获异常处理事件(例如自己创建的一个子线程)
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                var exception = e.ExceptionObject as Exception;
                if (exception != null)
                {
                    HandleException(exception);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            finally
            {
                //ignore
            }
        }

        //UI线程未捕获异常处理事件（UI主线程）

        private static void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                HandleException(e.Exception);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            finally
            {
                //处理完后，我们需要将Handler=true表示已此异常已处理过
                e.Handled = true;
            }
        }

        private static readonly AsyncLock _mutex2 = new AsyncLock();

        private static async void HandleException(Exception e)
        {
            using (await _mutex2.LockAsync())
            {
                var err = await GetErrorMess(e);
                ShowMessage(err);
            }
        }

        private static readonly AsyncLock _mutex = new AsyncLock();

        public static async void ShowAppError(Exception e, string caption)
        {
            using (await _mutex.LockAsync())
            {
                var err = await GetErrorMess(e, caption);
                ShowMessage(err);
            }
        }

        private static async Task<string> GetErrorMess(Exception e, string? caption = null)
        {
            string mess;
            if (caption != null)
            {
                mess = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_Exception"), "QQ：812143836", caption, e.ToStringDemystified());
            }
            else
            {
                mess = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_Exception_2"), "QQ：812143836", e.ToStringDemystified());
            }
            await Task.Run(() =>
            {
                e.ToExceptionless()
                  .SetReferenceId(Guid.NewGuid().ToString("N"))
                    .SetUserIdentity(ServiceCloud.Instance.User?.UserId.ToString(), ServiceCloud.Instance.User?.UserName)
                    .AddTags(caption)
                    .Submit();
            });

            //    SubmitLog(mess);//提交日志
            return mess;
        }

        #endregion 全局错误捕捉

        #region 启动定时任务

        private CancellationToken CleanMemoryTimeServiceCancellationToken { get; set; }

        private CleanMemoryTimeService cleanMemoryTimeService;
        private RefTokenTimeService refTokenTimeService;
        private TimeServices.AutoTheBackupPvfTimeService autoTheBackupPvfTimeService;
        private GameProcessTimeService gameProcessTimeService;
        private bool ServiceIsLoaded = false;

        /// <summary>
        /// 加载自动备份
        /// </summary>
        private async void LoadTimeService()
        {
            if (!ServiceIsLoaded)
            {
                ServiceIsLoaded = true;
                CleanMemoryTimeServiceCancellationToken = new CancellationToken();

                cleanMemoryTimeService = new CleanMemoryTimeService();
                await cleanMemoryTimeService.StartAsync(CleanMemoryTimeServiceCancellationToken);

                refTokenTimeService = new RefTokenTimeService();
                await refTokenTimeService.StartAsync(CleanMemoryTimeServiceCancellationToken);
                autoTheBackupPvfTimeService = new TimeServices.AutoTheBackupPvfTimeService();
                await autoTheBackupPvfTimeService.StartAsync(CleanMemoryTimeServiceCancellationToken);

                gameProcessTimeService = new GameProcessTimeService();
                await gameProcessTimeService.StartAsync(CleanMemoryTimeServiceCancellationToken);
            }
        }

        #endregion 启动定时任务
    }
}