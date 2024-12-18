using DevExpress.Mvvm.DataAnnotations;

using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using PvfCode.Models.Enums;
using PvfCode.Views;
using PvfCode.Web;
using System;

using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Utools;

namespace PvfCode.ViewModels.DocumentFolder
{
    public class DocumentIndexViewModel : DocumentBase
    {
        /// <summary>
        /// 是否安装View2
        /// </summary>
        public bool InsertView2 { get; set; }

        public string Url
        {
            get
            {
                string? mac = "";
                try
                {
                    var macList = SystemInfo.GetDiskInfo();
                    if (macList != null && macList.Count > 0)
                    {
                        mac = macList.FirstOrDefault().SerialNumber;
                    }
                }
                catch (Exception)
                {
                }

                //return $"http://127.0.0.1:6888/DesktopIndex?defaultTheme={AppSetting.Instance.NowThemeType}&mac={mac}";

                return $"{CloudOptionsService.Options.DocumentIndexUrl}?defaultTheme={AppSetting.Instance.NowThemeType}&mac={mac}";
            }
        }

        public DocumentIndexViewModel() : base(AppSetting.Instance.GetIlogger()?.GetStr("DocumentName_StartPage"))
        {
            this.DocumentType = Enums.PvfFileDocumentType.起始页;
            InsertView2 = Utools.WindowsEx.CheckIsInsertMicrosoftEdgeRuntime();
            //AppCore.ShowMsg("检测运行库结果：" + InsertView2.ToString());
        }

        private Microsoft.Web.WebView2.Wpf.WebView2 WebView2;
        private bool IsLoaded = false;

        [Command]
        public async void LoadedView2(Grid gridRoot)
        {
            if (!IsLoaded)
            {
                int errid = 0;
                try
                {
                    WebView2 = new WebView2();

                    errid++;
                    //AppCore.ShowMsg(this.Url);
                    WebView2.Source = new Uri(this.Url);

                    errid++;
                    gridRoot.Children.Add(WebView2);
                    errid++;
                    await WebView2.EnsureCoreWebView2Async();
                    IsLoaded = true;
                    errid++;

                    WebView2.CoreWebView2InitializationCompleted += VsCodeEditor_CoreWebView2InitializationCompleted;
                    errid++;

                    ThemeSwitcher.Instance.PvfCodeThemeChangedEvent += Instance_PvfCodeThemeChangedEvent;
                    errid++;
                }
                catch (Exception ex)
                {
                    App.ShowAppError(ex, "起始页加载失败：" + errid);
                    new WindowInsertMicrosoftEdgeRuntime()
                    {
                        WindowStartupLocation = WindowStartupLocation.CenterScreen,
                        Topmost = true
                    }.ShowDialog();
                }
            }
        }

        /// <summary>
        /// 浏览器加载完毕
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void VsCodeEditor_CoreWebView2InitializationCompleted(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs e)
        {
            try
            {
                WebView2.CoreWebView2.Settings.AreDevToolsEnabled = true;//禁用开发者工具
                WebView2.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;

                WebView2.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                //Disabling Caching
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// 导航完毕 可执行JS
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            try
            {
                SetTheme(AppSetting.Instance.NowThemeType);
            }
            catch (Exception)
            {
            }
        }

        private async void SetTheme(ThemeType themeType)
        {
            try
            {
                if (WebView2 != null && WebView2.CoreWebView2 != null)
                {
                    await WebView2.CoreWebView2.ExecuteScriptAsync("SetTheme(\"" + HttpUtility.JavaScriptStringEncode(themeType.ToString()) + "\")");
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// pvfCode主题改变
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void Instance_PvfCodeThemeChangedEvent()
        {
            if (this != null)
            {
                this.SetTheme(AppSetting.Instance.NowThemeType);
            }
        }

        [Command]
        public void WebBrowser(WebBrowser webBrowser)
        {
            webBrowser.Source = new Uri(this.Url);
            SuppressScriptErrors(webBrowser, true);
            webBrowser.LoadCompleted += WebBrowser_LoadCompleted;
        }

        private bool Start;

        private void WebBrowser_LoadCompleted(object sender, NavigationEventArgs e)
        {
            try
            {
                if (!Start)
                { //这一步是没法省了
                  //webbrowser在WPF中时密封类型
                    WebbrowserOnNewWindow onNewWindow = new WebbrowserOnNewWindow((WebBrowser)sender);
                    onNewWindow.BeforeNewWidnow += OnNewWindow_BeforeNewWidnow;
                    Start = true;
                }
            }
            catch (Exception)
            {
            }
        }

        private void OnNewWindow_BeforeNewWidnow(WebBrowserUrl2 webBrowserUrl, WebBrowserEvent webBrowserEvent)
        {
            try
            {
                //webBrowser.Navigate(new Uri(webBrowserUrl.Url));
                string url = webBrowserUrl.Url;
                Process p = new Process();
                p.StartInfo.FileName = "cmd.exe";
                p.StartInfo.UseShellExecute = false;    //不使用shell启动
                p.StartInfo.RedirectStandardInput = true;//喊cmd接受标准输入
                p.StartInfo.RedirectStandardOutput = false;//不想听cmd讲话所以不要他输出
                p.StartInfo.RedirectStandardError = true;//重定向标准错误输出
                p.StartInfo.CreateNoWindow = true;//不显示窗口
                p.Start();

                //向cmd窗口发送输入信息 后面的&exit告诉cmd运行好之后就退出
                p.StandardInput.WriteLine("start " + url + "&exit");
                p.StandardInput.AutoFlush = true;
                p.WaitForExit();//等待程序执行完退出进程
                p.Close();
                webBrowserEvent.cancel = true;
            }
            catch (Exception)
            {
            }
        }

        public void SuppressScriptErrors(WebBrowser wb, bool Hide)
        {
            try
            {
                FieldInfo fiComWebBrowser = typeof(WebBrowser).GetField("_axIWebBrowser2", BindingFlags.Instance | BindingFlags.NonPublic);
                if (fiComWebBrowser == null) return;

                object objComWebBrowser = fiComWebBrowser.GetValue(wb);
                if (objComWebBrowser == null) return;

                objComWebBrowser.GetType().InvokeMember("Silent", BindingFlags.SetProperty, null, objComWebBrowser, new object[] { Hide });
            }
            catch (Exception)
            {
            }
        }

        public override void Dispose()
        {
            try
            {
                if (WebView2 != null)
                {
                    WebView2.CoreWebView2InitializationCompleted -= VsCodeEditor_CoreWebView2InitializationCompleted;
                    WebView2.CoreWebView2.NavigationCompleted -= CoreWebView2_NavigationCompleted;

                    WebView2.Dispose();
                }
                ThemeSwitcher.Instance.PvfCodeThemeChangedEvent -= Instance_PvfCodeThemeChangedEvent;
                WebView2 = null;
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg("起始页释放失败：" + ex.Message);
                new WindowInsertMicrosoftEdgeRuntime()
                {
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    Topmost = true
                }.ShowDialog();
            }
        }
    }
}