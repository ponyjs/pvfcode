using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;

using HL.Interfaces;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.LoggerBase;
using PvfCode.Views.Dialogs;
using PvfCode.Views.NpcShopEditor;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace PvfCode.ViewModels
{
    public class LoggerViewModel : ViewModelBase, Ilogger
    {
        private CancellationTokenSource _TaskCancellationTokenSource;

        /// <summary>
        /// 任务取消令牌
        /// </summary>
        public CancellationTokenSource TaskCancellationTokenSource
        {
            get
            {
                if (_TaskCancellationTokenSource == null)
                {
                    _TaskCancellationTokenSource = new CancellationTokenSource();
                }

                return _TaskCancellationTokenSource;
            }
            set
            {
                _TaskCancellationTokenSource = value;
            }
        }

        /// <summary>
        /// 线程是否正在工作
        /// </summary>
        public bool TaskIsWork { get; set; }

        public void TaskTokenStart()
        {
            TaskIsWork = true;
            TaskCancellationTokenSource = new CancellationTokenSource();
        }

        public void TaskTokenStop()
        {
            TaskCancellationTokenSource.Cancel();
            TaskIsWork = false;
        }

        public DelegateCommand ClearOutPutCommand { get; set; }

        private TextDocument _Document;

        public TextDocument Document
        {
            get { return _Document; }
            set { _Document = value; this.RaisePropertyChanged(nameof(_Document)); }
        }

        private IHighlightingDefinition _Highlighting;

        public IHighlightingDefinition Highlighting
        {
            get { return _Highlighting; }
            set { _Highlighting = value; this.RaisePropertyChanged(nameof(Highlighting)); }
        }

        public LoggerViewModel()
        {
            ErrorItems = new ConcurrentObservableCollection<ErrorItem>();
            Document = new();
            Document.Text = "PvfUtility：\r\n";
            this.ClearOutPutCommand = new DelegateCommand(ClearMessage);
            ThemeSwitcher.Instance.PvfCodeThemeChangedEvent += Instance_PvfCodeThemeChangedEvent;
        }

        public void Loaded(object obj)
        {
            InitHig();
        }

        private void Instance_PvfCodeThemeChangedEvent()
        {
            InitHig();
        }

        private void InitHig()
        {
            var hi = AppSetting.Instance.GetService<IThemedHighlightingManager>();
            Highlighting = hi.GetDefinition("LOG");
            //var s = Highlighting;
        }

        private ConcurrentObservableCollection<ErrorItem> _ErrorItems;

        public ConcurrentObservableCollection<ErrorItem> ErrorItems
        {
            get
            {
                return _ErrorItems;
            }
            set
            {
                _ErrorItems = value;
                this.RaisePropertyChanged(nameof(ErrorItems));
            }
        }

        public void Error(List<ErrorItem> errs)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                ErrorItems.AddRange(errs);
            });
        }

        public void Error(string msg)
        {
            AppedText("Error：" + msg);
            System.Diagnostics.Trace.WriteLine(msg);
        }

        [Command]
        public void ClearErrorList()
        {
            this.ErrorItems?.Clear();
            ErrorItems = null;
            ErrorItems = new ConcurrentObservableCollection<ErrorItem>();
        }

        [Command]
        public void OnCopyErrorSelectedString(ErrorItem errorItem)
        {
            if (errorItem != null)
            {
                AppCore.CopyString(errorItem.ToString());
            }
        }

        public DevExpress.Mvvm.MessageResult ShowDialog(string msg, string? caption = null)
        {
            return AppCore.ViewModelBase.ShowDialogResult(msg, caption);
        }

        public MessageResult ShowDialogResult(IMessageBoxService service, string msg, string? caption = null)
        {
            return AppCore.ViewModelBase.ShowDialogResult(service, msg, caption);
        }

        public void ShowMsg(string msg, bool isError = false, string? caption = null, bool loggerError = false)
        {
            AppCore.ViewModelBase.ShowMsg(msg, isError, caption);
            if (loggerError)
            {
                this.Error(msg);
            }
        }

        public void Debug(string msg)
        {
            AppedText(msg);
            //this.Document.WriteTextTo( System.IO.TextWriter.)
        }

        public void Debug(object obj)
        {
            Debug(obj?.ToString());
        }

        private void AppedText(string msg)
        {
            try
            {
                System.Diagnostics.Trace.WriteLine(msg);
                App.Current.Dispatcher.BeginInvoke(() =>
                {
                    this.Document.Insert(Document.TextLength, DateTime.Now.ToString("HH:mm:ss") + " " + msg + "\r\n");
                });
            }
            catch (Exception)
            {
            }
        }

        public void ClearMessage()
        {
            this.Document.Text = "";
            AppedText(AppCore.ViewModelBase.AppName + ":");
        }

        public void Warning(string msg)
        {
            AppedText("Warning：" + msg);
        }

        public void Success(string msg)
        {
            AppedText("Success：" + msg);
        }

        public async Task ShowNotification(LoggerBase.NotificationViewModel vm)
        {
            await AppCore.ViewModelBase.ShowNotification(vm);
        }

        public async Task ShowNotification<TIcommandParm>(LoggerBase.NotificationViewModel<TIcommandParm> vm)
        {
            await AppCore.ViewModelBase.ShowNotification(vm);
        }

        private int olValue = 0;

        /// <summary>
        /// 全局进度条更新
        /// </summary>
        /// <param name="value"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void ProgressUpdate(double value)
        {
            if (value != AppCore.ViewModelBase.Progress)
            {
                AppCore.ViewModelBase.Progress = value;
                //if (App.Current.Dispatcher.CheckAccess())
                //{
                //    App.Current.Dispatcher.Invoke(() =>
                //    {
                //        AppCore.ViewModelBase.Progress = value;
                //    });
                //}
                //else
                //{
                //    AppCore.ViewModelBase.Progress = value;
                //}
            }
        }

        /// <summary>
        /// 文件资源管理器 添加节点
        /// </summary>
        /// <param name="fileList"></param>
        public async Task TreeListAddFiles(PooledList<string> fileList)
        {
            //添加节点后更新代码表
            _ = Task.Run(() => Services.ServiceItemCodeTable.Init(AppCore.ViewModelBase.PVF));
            await AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.CreateTrees(fileList);
        }

        public Window CreateLoadingWindow(string title, Window? owner = null)
        {
            if (owner == null)
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    owner = App.Current.MainWindow;
                });
            }
            return AppCore.CreateLoading(title, owner);
        }

        public void ShowLoadingWindow(Window win)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                win.Show();
            });
        }

        public void CloseLoadingWindow(Window win)
        {
            if (win == null)
            {
                return;
            }
            App.Current.Dispatcher.Invoke(() =>
            {
                win.Close();
            });
        }

        //显示问题并上传
        public void ErrorUploadDialog(Exception e, string caption)
        {
            App.ShowAppError(e, caption);
        }

        /// <summary>
        /// 显示封装PVF 选项窗口
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void ShowSavePvfPackOptionsDialog()
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                new DialogPvfPackSaveOptions()
                {
                    Owner = App.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                }.ShowDialog();
            });
        }

        /// <summary>
        /// 添加文件到查找视图
        /// </summary>
        /// <param name="filleList"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void AddFileListToSearchPanel(IEnumerable<string> fileList)
        {
            AppCore.ViewModelBase.SearchResultViewModel.AddSearchResult(new PooledList<string>(fileList), "导入结果");
        }

        public void GoToTreeListNode(string filePath)
        {
            AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(filePath);
        }

        public string GetStr(string key)
        {
            return ((string)App.Current.TryFindResource(key)).Replace("\\r\\n", "\r\n").Replace("\\t", "\t");
        }

        public string GetStrNoReplace(string key)
        {
            return App.Current.TryFindResource(key).ToString();
        }

        public void OpenPvfFileDocument(string filePath, bool goToNode = false)
        {
            AppCore.ViewModelBase.RootDocument.AddDocument(filePath, goToNode);
        }

        public void SetDocumentFocused(string filePath, bool goToNode = false)
        {
            App.Current.Dispatcher.BeginInvoke(() =>
            {
                AppCore.ViewModelBase.RootDocument.AddDocument(filePath, goToNode);
            });
        }

        public async Task AddFileListToCurrentSearchPanel(IEnumerable<string> filleList, bool expandAllNodes = true)
        {
            await AppCore.ViewModelBase.SearchResultViewModel.AddSearchToCurrent(new PooledList<string>(filleList));
            if (expandAllNodes)
            {
                AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.Service.ExpandAllNodes();
            }
        }

        public void AddFileListToNewSearchPanel(IEnumerable<string> filleList, string title)
        {
            AppCore.ViewModelBase.SearchResultViewModel.AddSearchResult(new PooledList<string>(filleList), title);
        }

        public Dispatcher GetAppDispatcher()
        {
            return App.Current.Dispatcher;
        }

        public void OpenNpcShopEditor(string filePath)
        {
            if (AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                var file = AppCore.ViewModelBase.PVF.GetFile(filePath);
                if (file != null)
                {
                    new WinNpcShopEditor(filePath)
                    {
                        Owner = App.Current.MainWindow,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner
                    }.Show();
                }
            }
        }
    }
}