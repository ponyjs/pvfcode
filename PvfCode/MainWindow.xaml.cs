using AutoUpdaterDotNET;
using DevExpress.Mvvm;
using DevExpress.Mvvm.Native;
using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Docking;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Printing.Parameters;
using Exceptionless;
using Newtonsoft.Json;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.interfaces;

using PvfCode.ViewModels;
using PvfCode.ViewModels.DocumentFolder;
using PvfCode.Views;
using PvfCode.Views.ImportViews;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using UnitComboLib.ViewModels;
using Views;
using WinCopies.Util;

namespace PvfCode
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : ThemedWindow
    {
        //private KeyGesture s = new KeyGesture(Key.D1)
        private bool IsLoadede = false;

        public MainWindow()
        {
            var vm = new MainWindowViewModel();
            AppCore.ViewModelBase = vm;
            this.DataContext = vm;

            InitializeComponent();
            //return;
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.Height = h * 0.8;
            this.Width = w * 0.8;

            //this.ContentRendered += MainWindow_ContentRendered;//不能使用这个方法来初始化 因为会导致 ToolTip 部分UI 初始延迟的设定实效
            this.Loaded += MainWindow_Loaded;
            subFile.Popup += SubFile_Popup;//文件菜单打开时
            subBookmark.Popup += SubBookmark_Popup;
            (AppSetting.Instance.EditConfig.SizeUnitLabel as UnitViewModel).EventScreenPointsChanged += MainWindow_EventScreenPointsChanged;
        }

        private async void MainWindow_ContentRendered(object? sender, EventArgs e)
        {
            #region ToolTip 初始延迟时间

            EventManager.RegisterClassHandler(typeof(LightweightBarItemLinkControl), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));

            EventManager.RegisterClassHandler(typeof(BarItem), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));

            EventManager.RegisterClassHandler(typeof(Label), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));
            EventManager.RegisterClassHandler(typeof(PopupColorEdit), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));
            EventManager.RegisterClassHandler(typeof(HyperlinkEdit), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));

            #endregion ToolTip 初始延迟时间

            List<Task> tasks = new List<Task>();

            _ = Task.Run(() => CheckUpdaterHelper.CheckUpdate(false));
            //首次使用弹出选择主题对话框
            if (AppSetting.Instance.FirstTime == null)
            {
                AppSetting.Instance.FirstTime = false;
                new WindowSelectDefaultTheme()
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                }.Show();

                await AppSetting.Instance.SaveSetting();
            }

            //启动定时 检查更新 60分钟一次
            //暂时去除自动更新 等待使用服务器恢复
            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(60) };
            timer.Tick += delegate
            {
                AutoUpdater.ReportErrors = false;
                AutoUpdater.Start(CheckUpdaterHelper.AutoUpdateUrl);
            };
            timer.Start();
            if (await Task.Run(CloudOptionsService.Instance.Init))
            {
                ExceptionlessClient.Default.Unregister();
                ExceptionlessClient.Default.Configuration.ServerUrl = CloudOptionsService.Options.LogServerUrl;
                ExceptionlessClient.Default.Configuration.SetVersion(AppCore.Version);
                ExceptionlessClient.Default.Startup(CloudOptionsService.Options.Log_API_KEY_HERE);
            }
            AppSetting.Instance.TreeSetting.EventTreeShowNpkIconChanged += TreeSetting_EventTreeShowNpkIconChanged;
            AppCore.ViewModelBase.RootDocument.AddControl(ViewModels.DocumentFolder.Enums.PvfFileDocumentType.起始页);
        }

        /// <summary>
        /// 全局选项中 文件资源管理器是否使用NPK内的贴图应用到文件资源管理器图标 选项被改变事件
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private async void TreeSetting_EventTreeShowNpkIconChanged()
        {
            //如果没有NPK则无视
            if (ImagePack2Service.Instance.Count == 0)
            {
                return;
            }
            AppCore.ViewModelBase.ImagePacks2ViewModel.IsLoading = true;
            try
            {
                if (AppSetting.Instance.TreeSetting.TreeShowNpkIcon && !ImagePack2Service.Instance.IsLoadedTreeIcon() && !ImagePack2Service.Instance.IsWork)
                {
                    if (!string.IsNullOrEmpty(AppSetting.Instance.ImagePacks2Options.ImagePacks2Path))
                    {
                        if (AppCore.ViewModelBase.PVF.PvfIsOpen)
                        {
                            await Task.Run(() => ImagePack2Service.Instance.LoadTreeIcons(AppCore.ViewModelBase.PVF));
                            await AppCore.ClearMemory();
                        }
                    }
                }
                else if (!AppSetting.Instance.TreeSetting.TreeShowNpkIcon)
                {
                    ImagePack2Service.Instance.ClearTreeIcon();
                    await AppCore.ClearMemory();
                    AppCore.Logger.Success(AppCore.Logger.GetStrNoReplace("Mess_NpkIconsApplyToFileExplorer_Prohibited"));
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TreeSetting_EventTreeShowNpkIconChanged");
            }
            AppCore.ViewModelBase.ImagePacks2ViewModel.IsLoading = false;
        }

        /// <summary>
        /// 保存编辑器 字体大小事件
        /// </summary>
        private async void MainWindow_EventScreenPointsChanged()
        {
            await AppSetting.Instance.SaveSetting();
        }

        private void SubBookmark_Popup(object? sender, EventArgs e)
        {
            bool remove = false;

            foreach (var item in subBookmark.ItemLinks.ToArray())
            {
                if (remove)
                {
                    subBookmark.ItemLinks.Remove(item);
                }
                if (item.ActualContent != null)
                {
                    if (item.ActualContent.ToString() == AppSetting.Instance.GetIlogger().GetStr("mainWin_bar_Main_subItem_BookMark_BookMarkStore"))//书签商店
                    {
                        remove = true;
                    }
                }
            }
            subBookmark.ItemLinks.Add(new BarItemSeparator());
            var source = AppSetting.Instance.BookMarkGroup.Trees.Values.FirstOrDefault().Children;
            var orderedKvs = source.OrderBy(x => x.Value.Sort).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in orderedKvs)
            {
                if (item.Value.IsFile)
                {
                    subBookmark.ItemLinks.Add(new BarButtonItem
                    {
                        Content = item.Key,
                        Glyph = Res.Instance.TreeFiles.Script_16x,
                        Command = new DelegateCommand(() => AppCore.ViewModelBase.RootDocument.BookMarkOpenDocument(item.Value.FilePath))
                    });
                }
                else
                {
                    var sub = new BarSubItem
                    {
                        Content = item.Key,
                        Glyph = Res.Instance.TreeFiles.FolderClosed,
                    };
                    subBookmark.ItemLinks.Add(sub);
                    if (item.Value.HaveChildren())
                    {
                        AddBookMarkChildren(item.Value.Children, sub);
                    }
                }
            }
        }

        private void AddBookMarkChildren(IDictionary<string, BookMarkDto> chi, BarSubItem source)
        {
            var orderedKvs = chi.OrderBy(x => x.Value.Sort).ToDictionary(x => x.Key, x => x.Value);
            foreach (var item in orderedKvs)
            {
                if (item.Value.IsFile)
                {
                    source.ItemLinks.Add(new BarButtonItem
                    {
                        Content = item.Key,
                        Glyph = Res.Instance.TreeFiles.Script_16x,
                        Command = new DelegateCommand(() => AppCore.ViewModelBase.RootDocument.BookMarkOpenDocument(item.Value.FilePath))
                    });
                }
                else
                {
                    var sub = new BarSubItem
                    {
                        Content = item.Key,
                        Glyph = Res.Instance.TreeFiles.FolderClosed,
                    };
                    source.ItemLinks.Add(sub);
                    if (item.Value.HaveChildren())
                    {
                        AddBookMarkChildren(item.Value.Children, sub);
                    }
                }
            }
        }

        /// <summary>
        /// 文件菜单打开时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SubFile_Popup(object? sender, EventArgs e)
        {
            bool remove = false;
            foreach (var item in subFile.ItemLinks.ToArray())
            {
                if (remove)
                {
                    subFile.ItemLinks.Remove(item);
                }
                if (item.ActualContent != null)
                {
                    if (item.ActualContent.ToString() == AppCore.Logger.GetStr("mainWin_bar_Main_subItem_ClearPvfPackOpenLogs"))//清除最近打开的文件
                    {
                        remove = true;
                    }
                }
            }
            subFile.ItemLinks.Add(new BarItemSeparator());
            foreach (var item in subPvfOpenLog.ItemLinks)
            {
                subFile.ItemLinks.Add(item);
            }
            //foreach (var item in AppSetting.Instance.PathConfig.PvfOpenLog)
            //{
            //    subFile.ItemLinks.Add(new BarButtonItem
            //    {
            //        Content = item.Key,
            //        Command= new DelegateCommand<string>(it=> AppCore.ViewModelBase.BarsVm.OnOpenPvfFile(item.Key))
            //    });
            //}
        }

        public static string ApplicationID
        {
            get { return "FunWithNotifications_19_1"; }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                if (AppCore.Logger.ShowDialog(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExitApp"), AppSetting.Instance.AppName)) != MessageResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }
            SaveDockLayout();
            try
            {
                WebApiServer.Instance.Stop();
            }
            catch (Exception)
            {
            }
            App.OnExit();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (!IsLoadede)
            {
                IsLoadede = true;
                AppSetting.Instance.EditConfig.InitFoldingGuideLineBurshs(this);
                LoadDockLayout();
                MainWindow_ContentRendered(null, null);
            }
        }

        private async void SaveDockLayout()
        {
            try
            {
                //return;
                using (var memStream = new MemoryStream())
                {
                    DemoDockContainer.SaveLayoutToStream(memStream);
                    memStream.Seek(0, System.IO.SeekOrigin.Begin);
                    var bytes = Utools.BytesHelper.StreamToBytes(memStream);
                    var str = Utools.BytesHelper.BytesToString(bytes);
                    await System.IO.File.WriteAllTextAsync(AppSetting.LayoutSavePath, Utools.StrHelper.TextEncrypt(str, AppSetting.ConfigPwd));
                    //AppSetting.Instance.DockLayout = Utools.BytesHelper.StreamToBytes(memStream);
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_SaveLayoutError"), ex.Message));
            }
        }

        private async void LoadDockLayout()
        {
            try
            {
                var version = Application.ResourceAssembly.GetName().Version.ToString(); ;
                if (version != AppSetting.Instance.Version)
                {
                    AppSetting.Instance.Version = version;
                    try
                    {
                        if (File.Exists(AppSetting.LayoutSavePath))
                        {
                            System.IO.File.Delete(AppSetting.LayoutSavePath);
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                if (System.IO.File.Exists(AppSetting.LayoutSavePath))
                {
                    try
                    {
                        var text = await System.IO.File.ReadAllTextAsync(AppSetting.LayoutSavePath);
                        var memStream = Utools.BytesHelper.BytesToStream(Utools.BytesHelper.StringToBytes(Utools.StrHelper.TextDecrypt(text, AppSetting.ConfigPwd)));
                        memStream.Seek(0, System.IO.SeekOrigin.Begin);
                        DemoDockContainer.RestoreLayoutFromStream(memStream);
                    }
                    catch (Exception)
                    {
                    }
                }
                //return;
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LoadLayoutError"), ex.Message));
            }
        }

        /// <summary>
        /// 是否显示水平滚动条 被修改后提示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BarCheckItem_CheckedChanged(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            //在窗体首次启动时不提示！
            if (IsLoadede)
            {
                var logger = AppSetting.Instance.GetIlogger();
                logger?.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ModifySuccess"), AppSetting.Instance.AppName));
            }
        }

        /// <summary>
        /// DOCK右键菜单弹出前事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DemoDockContainer_ShowingMenu(object sender, DevExpress.Xpf.Docking.Base.ShowingMenuEventArgs e)
        {
            //e.Menu.Customizations.Clear();
            StringBuilder stringBuilder = new StringBuilder();
            BarButtonItem 除此以外全部关闭 = null;
            BarButtonItem 隐藏 = null;
            BarButtonItem 自动隐藏 = null;
            foreach (var ss in e.Menu.Items.ToArray())
            {
                if (ss is BarButtonItem)
                {
                    var btn = ss as BarButtonItem;
                    switch (btn.Content)
                    {
                        case "Dock":
                            btn.Content = AppSetting.Instance.GetIlogger().GetStr("mess_Document_ContextMenu_Name_Dock");//停靠
                            break;

                        case "Float":
                            btn.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_Float");//浮动
                            if (AppSetting.Instance.PvfDocumentOptions.CaptionNotAllowMenuItemNameIsFloat)
                            {
                                btn.IsVisible = false;
                            }
                            break;

                        case "Auto Hide":
                            btn.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_AutoHide");//自动隐藏
                            自动隐藏 = btn;
                            break;

                        case "Hide":
                            btn.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_Hide");//隐藏

                            隐藏 = btn;
                            break;

                        case "Close":
                            btn.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_Hide");//隐藏

                            隐藏 = btn;
                            break;

                        case "Close all but this":
                            btn.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_CloseAllExceptThis");//除此以外全部关闭
                            除此以外全部关闭 = btn;
                            除此以外全部关闭.Command = null;
                            除此以外全部关闭.ItemClick -= 除此以外全部关闭_ItemClick;

                            除此以外全部关闭.ItemClick += 除此以外全部关闭_ItemClick;
                            break;

                        case "Pin Tab":
                            btn.IsVisible = false;
                            break;

                        case "New horizontal tab group":
                            btn.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_NewVerticalDocumentGroup");//新建垂直文档组
                            if (AppSetting.Instance.PvfDocumentOptions.CaptionShowNotAllowItemNewHorizontalTabGroup)
                            {
                                btn.IsVisible = false;
                            }
                            break;

                        case "New vertical tab group":
                            btn.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_NewHorizontalDocumentGroup");//新建水平文档组

                            if (AppSetting.Instance.PvfDocumentOptions.CaptionNotAllowMenuItemNewVerticalTabGroup)
                            {
                                btn.IsVisible = false;
                            }
                            break;

                        case "Move to previous tab group":
                            btn.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_MoveToMainDocumentGroup");//移动至主文档组
                            break;

                        default:
                            break;
                    }
                }
            }

            if (除此以外全部关闭 != null)
            {
                var items = e.Menu.Items;
                if (隐藏 != null)
                {
                    items.Remove(隐藏);
                    隐藏.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_Close");//关闭
                    隐藏.KeyGesture = new KeyGesture(Key.W, ModifierKeys.Control);
                }
                items.Remove(除此以外全部关闭);

                BarButtonItem 关闭右侧文档 = new BarButtonItem
                {
                    Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_CloseRightDocuments")//关闭右侧文档
                };
                关闭右侧文档.ItemClick -= 关闭右侧文档_ItemClick;
                关闭右侧文档.ItemClick += 关闭右侧文档_ItemClick;

                BarButtonItem 关闭左侧文档 = new BarButtonItem
                {
                    Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_CloseLeftDocuments")//关闭左侧文档
                };
                关闭左侧文档.ItemClick -= 关闭左侧文档_ItemClick;
                关闭左侧文档.ItemClick += 关闭左侧文档_ItemClick;
                BarButtonItem 关闭所有文档 = new BarButtonItem
                {
                    Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_Document_ContextMenu_Name_CloseAllDocuments"),//关闭所有文档
                    Glyph = Res.Instance.ClearWindowContent
                };
                关闭所有文档.ItemClick -= 关闭所有文档_ItemClick;
                关闭所有文档.ItemClick += 关闭所有文档_ItemClick;

                items.Add(关闭所有文档);
                items.Add(new BarItemSeparator());
                if (隐藏 != null)
                {
                    items.Insert(0, 隐藏);
                }
                items.Insert(1, 除此以外全部关闭);
                items.Insert(2, new BarItemSeparator());

                items.Insert(3, 关闭右侧文档);
                items.Insert(4, 关闭左侧文档);

                if (自动隐藏 != null)
                {
                    items.Remove(自动隐藏);
                }
            }
        }

        private void 除此以外全部关闭_ItemClick(object sender, ItemClickEventArgs e)
        {
            //获取当前具有焦点的
            var r = AppCore.ViewModelBase.RootDocument.Documents.Where(it => it.IsActive);
            var currentFilePath = r.FirstOrDefault().DocumentPath;
            Dictionary<string, DocumentBase> documents = new();
            foreach (var item in AppCore.ViewModelBase.RootDocument.Documents.ToArray())
            {
                if (item.DocumentPath != currentFilePath)
                {
                    documents.Add(item.DocumentPath, item);
                }
            }

            if (documents != null && documents.Count > 0)
            {
                var files = documents.Values.Where(it => it is PvfFileDocument doc && doc.TextIsChanged).Select(it => ((PvfFileDocument)it).FullPath);
                if (files.Any())
                {
                    var diaoogResult = AppCore.ShowDialogStringListViewModelResult(new Views.Dialogs.DialogStringListViewModel(files, AppSetting.Instance.GetIlogger()?.GetStr("mess_ExistUnsavedFile"), AppSetting.Instance.GetIlogger()?.GetStr("common_Save"), AppSetting.Instance.GetIlogger()?.GetStr("common_NotSave"), AppSetting.Instance.GetIlogger()?.GetStr("common_Cancel")));
                    if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Cancel)
                    {
                        return;
                    }
                    if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Yes)
                    {
                        foreach (PvfFileDocument item in documents.Values.Where(it => it is PvfFileDocument doc && doc.TextIsChanged))
                        {
                            item.OnSave();
                        }
                    }
                }
            }
            AppCore.IsSaveAllDocument = true;
            foreach (var item in documents)
            {
                AppCore.ViewModelBase.RootDocument.RemoveDocument(item.Key, false);
            }
            AppCore.IsSaveAllDocument = false;
        }

        private void 关闭所有文档_ItemClick(object sender, ItemClickEventArgs e)
        {
            var files = AppCore.ViewModelBase.RootDocument.GetNotSaveFiles();
            if (files != null && files.Count > 0)
            {
                var diaoogResult = AppCore.ShowDialogStringListViewModelResult(new Views.Dialogs.DialogStringListViewModel(files, AppSetting.Instance.GetIlogger()?.GetStr("mess_ExistUnsavedFile"), AppSetting.Instance.GetIlogger()?.GetStr("common_Save"), AppSetting.Instance.GetIlogger()?.GetStr("common_NotSave"), AppSetting.Instance.GetIlogger()?.GetStr("common_Cancel")));
                if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Cancel)
                {
                    return;
                }
                if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Yes)
                {
                    AppCore.ViewModelBase.RootDocument.SaveAllDocument();
                }
            }

            AppCore.ViewModelBase.RootDocument.Clear();
        }

        private void 关闭右侧文档_ItemClick(object sender, ItemClickEventArgs e)
        {
            var items = this.DocumentHost.Items;
            bool del = false;

            Dictionary<string, DocumentBase> documents = new Dictionary<string, DocumentBase>();
            foreach (var item in items.ToArray())
            {
                if (del)
                {
                    var data = (item as DocumentPanel).Content as DocumentBase;
                    documents.Add(data.DocumentPath, data);
                }
                if (item.IsActive)
                {
                    del = true;
                }
            }
            if (documents.Values.Where(it => it is PvfFileDocument docu && docu.TextIsChanged).Any())
            {
                var fileDocuments = documents.Values.Where(it => it is PvfFileDocument docu && docu.TextIsChanged).Select(it => ((PvfFileDocument)it));
                var diaoogResult = AppCore.ShowDialogStringListViewModelResult(
                    new Views.Dialogs.DialogStringListViewModel(fileDocuments.Select(it => it.FullPath)
                    , AppSetting.Instance.GetIlogger()?.GetStr("mess_ExistUnsavedFile"), AppSetting.Instance.GetIlogger()?.GetStr("common_Save"), AppSetting.Instance.GetIlogger()?.GetStr("common_NotSave"), AppSetting.Instance.GetIlogger()?.GetStr("common_Cancel")));
                if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Cancel)
                {
                    return;
                }
                if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Yes)
                {
                    foreach (var item in fileDocuments)
                    {
                        item.OnSave();
                    }
                }
            }
            AppCore.IsSaveAllDocument = true;
            foreach (var item in documents)
            {
                AppCore.ViewModelBase.RootDocument.RemoveDocument(item.Key, false);
            }
            AppCore.IsSaveAllDocument = false;
        }

        private void 关闭左侧文档_ItemClick(object sender, ItemClickEventArgs e)
        {
            var items = this.DocumentHost.Items;

            bool del = false;
            var list = items.ToList();
            list.Reverse();
            Dictionary<string, DocumentBase> documents = new Dictionary<string, DocumentBase>();
            foreach (var item in list)
            {
                if (del)
                {
                    var data = (item as DocumentPanel).Content as DocumentBase;
                    documents.Add(data.DocumentPath, data);
                }
                if (item.IsActive)
                {
                    del = true;
                }
            }
            if (documents.Values.Where(it => it is PvfFileDocument docu && docu.TextIsChanged).Any())
            {
                var fileDocuments = documents.Values.Where(it => it is PvfFileDocument docu && docu.TextIsChanged).Select(it => ((PvfFileDocument)it));
                var diaoogResult = AppCore.ShowDialogStringListViewModelResult(
                    new Views.Dialogs.DialogStringListViewModel(fileDocuments.Select(it => it.FullPath)
                    , AppSetting.Instance.GetIlogger()?.GetStr("mess_ExistUnsavedFile"), AppSetting.Instance.GetIlogger()?.GetStr("common_Save"), AppSetting.Instance.GetIlogger()?.GetStr("common_NotSave"), AppSetting.Instance.GetIlogger()?.GetStr("common_Cancel")));
                if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Cancel)
                {
                    return;
                }
                if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Yes)
                {
                    foreach (var item in fileDocuments)
                    {
                        item.OnSave();
                    }
                }
            }
            AppCore.IsSaveAllDocument = true;
            foreach (var item in documents)
            {
                AppCore.ViewModelBase.RootDocument.RemoveDocument(item.Key, false);
            }
            AppCore.IsSaveAllDocument = false;
        }

        //重置窗口布局
        private async void BarButtonItem_ItemClick_1(object sender, ItemClickEventArgs e)
        {
            try
            {
                if (AppCore.ViewModelBase.RootDocument.Documents.Any())
                {
                    if (AppCore.Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_ResetWindowLayout")) != MessageResult.Yes)
                    {
                        return;
                    }
                    AppCore.ViewModelBase.RootDocument.Documents.Clear();
                }
                await System.IO.File.WriteAllBytesAsync(AppSetting.LayoutSavePath, Models.Options.Resource1.pvfUtilityLayout);

                var text = await System.IO.File.ReadAllTextAsync(AppSetting.LayoutSavePath);
                var memStream = Utools.BytesHelper.BytesToStream(Utools.BytesHelper.StringToBytes(Utools.StrHelper.TextDecrypt(text, AppSetting.ConfigPwd)));
                memStream.Seek(0, System.IO.SeekOrigin.Begin);
                DemoDockContainer.RestoreLayoutFromStream(memStream);
                //打开起始页
                AppCore.ViewModelBase.RootDocument.AddControl(ViewModels.DocumentFolder.Enums.PvfFileDocumentType.起始页);
                this.SaveDockLayout();
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ResetWindowLayoutError"), ex.Message));
            }
        }

        private void SearchPvfTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != System.Windows.Input.Key.Enter)
            {
                var input = (ButtonEdit)sender;
                if (!string.IsNullOrEmpty(input.SelectedText) && input.SelectedText.Contains("\r\n") && input.SelectedText == input.Text)
                {
                    input.Text = string.Empty;
                }
            }
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            //如果没有继承 DocumentBase 的话，就不处理了
            if (!(e.Item.DataContext is PvfCode.ViewModels.DocumentFolder.DocumentBase))
            {
                if (e.Item is DevExpress.Xpf.Docking.FloatGroup)
                {
                    var list = new List<BaseLayoutItem>();
                    GetAllItems(e.Item, list);
                    foreach (var item in list)
                    {
                        if (!(item.DataContext is PvfCode.ViewModels.DocumentFolder.DocumentBase))
                        {
                            e.Cancel = true;
                        }
                    }
                }
                else if (e.Item is DevExpress.Xpf.Docking.LayoutPanel layoutPanel)
                {
                    if (!(layoutPanel.Content is ViewImportFilesPanel))
                    {
                        e.Cancel = true;
                    }
                }
                else
                {
                    e.Cancel = true;
                }
                return;
            }
        }

        /// <summary>
        /// 获取浮动面板的 子项目
        /// </summary>
        /// <param name="item"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public List<BaseLayoutItem> GetAllItems(BaseLayoutItem item, List<BaseLayoutItem> list)
        {
            if (item is LayoutGroup group)
                foreach (var child in group.Items)
                    GetAllItems(child, list);
            else
                list.Add(item);

            return list;
        }

        private void BarButtonItem_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //this.DragMove();
            //e.Handled = true;
        }

        //打开PVF所在目录
        private void SimpleButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppCore.ViewModelBase.PVF.PvfIsOpen && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                try
                {
                    Utools.FileHelper.OpenFolderAndSelectFile(AppCore.ViewModelBase.PVF.PvfPackFilePath);
                }
                catch (Exception ex)
                {
                    AppCore.ShowMsg(ex.Message, true);
                }
            }
        }
    }

    [Guid("E343F8F2-CA68-4BF4-BB54-EEA4B3AC4A31"), ComVisible(true)]
    public class MyNotificationActivator : ToastNotificationActivator
    {
        public override void OnActivate(string arguments, Dictionary<string, string> data)
        {
            MessageBox.Show("Activate it!");
        }
    }
}