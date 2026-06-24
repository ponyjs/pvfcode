using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.LoggerBase;
using PvfCode.ViewModels.Bars;
using PvfCode.ViewModels.DocumentFolder;
using PvfCode.ViewModels.Game;
using PvfCode.ViewModels.Login;
using PvfCode.ViewModels.TreeFolder;
using PvfCode.Views.UserViews;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using Utools;
using PvfCode.MVVMServices;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using PvfCode.NPK.Utils;
using PvfCode.Services.GMTool;
using SqlSugar;
using PvfCode.NPK.Utils.Models.Enums;
using System.Text;
using SqlSugar.Extensions;
using DevExpress.Office.Utils;

namespace PvfCode.ViewModels
{
    public class MainWindowViewModel : ViewModelBase, IDisposable
    {
        public string AppName { get; set; } = "PvfUtility";

        public IDockLayoutManagerService DockLayoutManagerService
        { get { return this.GetService<IDockLayoutManagerService>(); } }

        public IDocumentGroupService DocumentGroupService
        {
            get { return GetService<IDocumentGroupService>(); }
        }

        #region 消息弹窗

        [ServiceProperty(Key = "NotificationService")]
        protected virtual INotificationService AppNotificationService

        {
            get { return GetService<INotificationService>(ServiceSearchMode.PreferParents); ; }
        }

        public async Task ShowNotification(NotificationViewModel vm)
        {
            await App.Current.Dispatcher.BeginInvoke(async () =>
             {
                 INotification notification = AppNotificationService.CreateCustomNotification(vm);
                 await notification.ShowAsync();
             });
        }

        public async Task ShowNotification<T>(NotificationViewModel<T> vm)
        {
            await App.Current.Dispatcher.BeginInvoke(async () =>
            {
                INotification notification = AppNotificationService.CreateCustomNotification(vm);
                await notification.ShowAsync();
            });
        }

        /// <summary>
        /// 消息弹窗服务
        /// </summary>
        protected virtual IMessageBoxService MessageBoxService
        { get { return GetService<IMessageBoxService>(ServiceSearchMode.PreferParents); } }

        public void ShowMsg(string msg, bool isError, string? caption = null)
        {
            caption = caption ?? AppName;
            App.Current.Dispatcher.Invoke(() =>
            {
                MessageBoxService.ShowMessage(msg, caption, MessageButton.OK, isError ? MessageIcon.Error : MessageIcon.Asterisk);
            });
        }

        public MessageResult ShowDialogResult(string msg, string? caption = null)
        {
            caption = caption ?? AppName;
            MessageResult re = MessageResult.None;
            App.Current.Dispatcher.Invoke(() =>
            {
                re = MessageBoxService.ShowMessage(msg, caption, MessageButton.YesNo, MessageIcon.Question);
            });
            return re;
        }

        public MessageResult ShowDialogResult(IMessageBoxService service, string msg, string? caption = null)
        {
            caption = caption ?? AppName;
            MessageResult re = MessageResult.None;
            App.Current.Dispatcher.Invoke(() =>
            {
                re = service.ShowMessage(msg, caption, MessageButton.YesNo, MessageIcon.Question);
            });
            return re;
        }

        #endregion 消息弹窗

        #region 全局进度条

        private System.Windows.Shell.TaskbarItemProgressState _TaskbarItemProgressState;

        /// <summary>
        /// 任务栏进度 状态
        /// </summary>
        public System.Windows.Shell.TaskbarItemProgressState TaskbarItemProgressState
        {
            get { return _TaskbarItemProgressState; }

            set { _TaskbarItemProgressState = value; this.RaisePropertyChanged(nameof(TaskbarItemProgressState)); }
        }

        private double progress;

        public double Progress
        {
            get
            {
                return progress;
            }
            set
            {
                value = NormalizeProgressValue(value);
                progress = value;
                this.RaisePropertyChanged(nameof(Progress));

                //AppCore.Logger.Error(value.ToString());
                //RaisePropertyChanged(() => Progress);
                if (value >= 1)
                {
                    if (TaskbarItemProgressState != System.Windows.Shell.TaskbarItemProgressState.None)
                    {
                        TaskbarItemProgressState = System.Windows.Shell.TaskbarItemProgressState.None;
                    }
                }
                else
                {
                    if (TaskbarItemProgressState != System.Windows.Shell.TaskbarItemProgressState.Normal)
                    {
                        TaskbarItemProgressState = System.Windows.Shell.TaskbarItemProgressState.Normal;
                    }
                }
            }
        }

        public Progress<double> MainProgress { get; }

        public void ProgressBarShow(int nValue, int nMaxValue)
        {
            var num = nMaxValue <= 0 ? 1 : nValue / (double)nMaxValue;
            if (Math.Abs(num - Progress) > 0.000001d)
            {
                App.Current.Dispatcher.Invoke(new Action(() =>
                {
                    Progress = num;
                }));
            }
        }

        private void SetProgress(double value)
        {
            value = NormalizeProgressValue(value);
            if (Math.Abs(value - this.progress) > 0.000001d)
            {
                this.Progress = value;
                //AppCore.Logger.Error(progress.ToString());
            }
        }

        private static double NormalizeProgressValue(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return 1;
            }
            if (value > 1)
            {
                value = value <= 100 ? value / 100 : 1;
            }
            if (value < 0)
            {
                return 0;
            }
            return value > 1 ? 1 : value;
        }

        #endregion 全局进度条

        /// <summary>
        /// 顶部菜单
        /// </summary>
        public BarViewModel BarsVm { get; set; }

        public PvfGroup PVF
        {
            get
            {
                return GetProperty(() => PVF);
            }
            set
            {
                SetProperty(() => PVF, value);
            }
        }

        public PvfTreeViewModel PvfFileTreeViewModel { get; set; }
        public DocumentRoot RootDocument { get; set; }
        public SearchResultTreeViewModel SearchResultViewModel { get; set; }

        public LoginViewModel LoginViewModel { get; set; }

        public ImagePacks2ViewModel ImagePacks2ViewModel { get; set; }

        public GameLoginViewModel GameLoginViewModel { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public MainWindowViewModel()
        {
            try
            {
                AppCore.ViewModelBase = this;

                AppSetting.Instance.MacroGroup.Init();//初始化宏类型

                #region 初始化进度条

                MainProgress = new Progress<double>(SetProgress);
                //MainProgress = new Progress<int>();
                //MainProgress.ProgressChanged += (sender, i) => ProgressBarShow(i, 100);
                //注入进度条

                ServiceLocator.ServiceContainer.Instance.AddService<IProgress<double>>(MainProgress);

                #endregion 初始化进度条

                PVF = new PvfGroup();

                Progress = 100;

                BarsVm = new BarViewModel();

                SearchResultViewModel = new SearchResultTreeViewModel();

                PvfFileTreeViewModel = new PvfTreeViewModel(TreeFolder.TreeViewType.FileList);

                RootDocument = new DocumentRoot();

                LoginViewModel = new LoginViewModel();

                ImagePacks2ViewModel = new ImagePacks2ViewModel();

                GameLoginViewModel = new GameLoginViewModel();
            }
            catch (Exception ex)
            {
                App.ShowAppError(ex, "mainView");
            }
        }

        public async Task Clear()
        {
            var loading = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_ClosingPvfAndClearGarbage"), App.Current.MainWindow);
            loading.Show();
            try
            {
                try
                {
                    foreach (Window item in Application.Current.Windows)
                    {
                        if (item != App.Current.MainWindow)
                        {
                            item.Close();
                        }
                    }
                }
                catch (Exception)
                {
                }
                await Task.Run(Clear2);
                this.RootDocument.AddControl(DocumentFolder.Enums.PvfFileDocumentType.起始页);
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ClosePvfError"), ex.Message));
            }
            loading.Close();
        }

        private async Task Clear2()
        {
            await App.Current.Dispatcher.InvokeAsync(async () =>
            {
                try
                {
                    this.RootDocument.Clear();
                    this.SearchResultViewModel.Clear();
                    this.PvfFileTreeViewModel.Clear();
                    TreeFileCopyHelper.Instance.Clear();
                    AppCore.EditorReplaceKeywordLog.Clear();
                    AppCore.EditorSearchKeywordLog.Clear();
                    this.PVF.Clear();
                    this.PVF = null;
                    this.PVF = new PvfGroup();
                    AppCore.Logger.ClearErrorList();
                    AppCore.Logger.ClearMessage();
                    ImagePack2Service.Instance.Clear();
                    await Task.Run(() => Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess()));
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                }
                catch (Exception ex)
                {
                    try
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        GC.Collect();
                        Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess());
                    }
                    catch (Exception)
                    {
                    }
                    AppCore.Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ClosePvfError2"), ex.Message, ex.Source, ex.StackTrace));
                    this.PVF.Clear();
                }
                //Windows.ClearMemorySilent();
            });
        }

        private bool IsLoaded = false;

        /// <summary>
        ///
        /// </summary>
        public async void Load(object sender)
        {
            if (!IsLoaded)
            {
                try
                {
                    LoadPvfCmd();

                    await Task.Run(() =>
                    {
                        _ = Task.Run(WebApiServer.Instance.Start);

                        Services.PvfParsingNew.PraserInfoProviderConfiger.Init();

                        AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.XmlToModel();

                        AppSetting.Instance.InitMac();

                        if (AppSetting.Instance.LoginUser != null)
                        {
                            ServiceCloud.Instance.Login(AppSetting.Instance.LoginUser);
                        }
                        var re = ServiceCloud.Instance.GetPvfCodeCloudPublicData();

                        //WebApiServer.Instance.Start();
                        RegPvfRegistered();
                        Task.Run(LangHelper.UpdateLang);
                    });

                    if (!Utools.WindowsEx.CheckIsInsertMicrosoftEdgeRuntime())
                    {
                        AppCore.Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInstallEdgeRuntime"), "https://go.microsoft.com/fwlink/p/?LinkId=2124703"));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("MainViewModelErr:" + ex.Message);
                }
            }
        }

        private void LoadPvfCmd()
        {
            try
            {
                string[] args = Environment.GetCommandLineArgs();

                if (args != null)
                {
                    foreach (var filePath in args)
                    {
                        var ex = System.IO.Path.GetExtension(filePath);
                        if (!string.IsNullOrEmpty(ex) && ex.ToLower() == ".pvf" && System.IO.File.Exists(filePath))
                        {
                            this.BarsVm.OnOpenPvfFile(filePath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error("LoadPvfCmdError：" + ex.Message);
            }
        }

        /// <summary>
        /// 注册PVF文件关联
        /// </summary>
        [Command]
        public void RegPvfRegistered(bool showMess = false)
        {
            try
            {
                var exePath = System.IO.Path.Combine(AppContext.BaseDirectory, "pvfUtility.exe");
                FileTypeRegInfo fileTypeRegInfo = new FileTypeRegInfo(".pvf");
                fileTypeRegInfo.Description = AppSetting.Instance.GetIlogger().GetStr("mess_PvfPack");
                fileTypeRegInfo.ExePath = exePath;
                fileTypeRegInfo.ExtendName = ".pvf";
                fileTypeRegInfo.IconPath = exePath;
                FileTypeRegister.RegisterFileType(fileTypeRegInfo);

                FileTypeRegister.SHChangeNotify(0x08000000, 0x2000, IntPtr.Zero, IntPtr.Zero);
                if (showMess)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_RemoveSuccessRestartOrLogout"));
                }
            }
            catch (Exception)
            {
                if (showMess)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_Associate_pvfPack_Error"));
                }
            }
        }

        /// <summary>
        /// 菜单命令 打开搜索视图
        /// </summary>
        /// <param name="resultKey">搜索结果Key</param>
        [Command]
        public void OnSearchPvf(string resultKey)
        {
            OpenSearchPvfWindow(resultKey);
        }

        /// <summary>
        /// 打开搜索视图
        /// </summary>
        private void OpenSearchPvfWindow(string resultKey)
        {
            var win = new Views.SearchPvf.VeiwSearchPvf
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            win.Show();
            this.SearchResultViewModel.TheSpecifiedFind(resultKey);
        }

        [Command]
        public void OnLogin()
        {
            var win = new WindowLogin()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            this.LoginViewModel.ViewType = LoginViewType.Login;
            win.Show();
        }

        [Command]
        public void OnWindowEditUserInfo()
        {
            var win = new WindowEditUserInfo()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        /// <summary>
        /// 更改WebApi端口
        /// </summary>
        [Command]
        public async void OnChangedWebApiPort()
        {
            try
            {
                var status = await Task.Run(WebApiServer.Instance.Start);
                if (status.IsError)
                {
                    AppCore.ShowMsg(status.Msg);
                }
                else
                {
                    await AppSetting.Instance.SaveSetting();
                }
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_HttpServiceStartFailed"), ex.Message), true);
            }
        }

        public void Dispose()
        {
        }

        //释放内存
        [Command]
        public async void ClearMemory()
        {
            await Task.Run(() => Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess()));
            await Task.Run(GC.Collect);
            //_ = Task.Run(() =>
            //{
            //    GC.Collect();
            //    GC.WaitForPendingFinalizers();
            //    GC.Collect();
            //});
            //
        }

        [Command]
        public async void Test()
        {

        var fileText =     "C:\\Users\\Administrator\\Desktop\\新建文件夹 (2)\\新建文本文档.txt";
          var text=   System.IO.File.ReadAllText(fileText);
            var arr = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            StringBuilder bui = new StringBuilder();
            foreach (var item in arr)
            {
              var path=   this.PVF.ListFileTable.ItemCodeConvertFilePath(item.ObjToInt());
                if (path!= null && path.Length > 0)
                {

               var itemName =  this.PVF.GetItemName(path);
                bui.AppendLine(itemName);
                }
            }

            AppCore.Logger.Warning(bui.ToString());



        }
    }
}
