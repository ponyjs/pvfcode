using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Bars.Native;
using Microsoft.WindowsAPICodePack.Dialogs;
using Nito.AsyncEx;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.Enums;
using PvfCode.Models.Pvf.ImportModels;
using PvfCode.Services.PvfFileModel.etc;
using PvfCode.ViewModels.Diff;
using PvfCode.Views;
using PvfCode.Views.AniDesigner;
using PvfCode.Views.BatchOperation;
using PvfCode.Views.BookMark;
using PvfCode.Views.CloudBackup;
using PvfCode.Views.DescriptionViews;
using PvfCode.Views.Diff;
using PvfCode.Views.GameImagesExtract;
using PvfCode.Views.ImportViews;
using PvfCode.Views.independent_drop;
using PvfCode.Views.LstTools;
using PvfCode.Views.Macro;
using PvfCode.Views.NpcShopEditor;
using PvfCode.Views.Dialogs;
using PvfCode.Views.SearchPvf.SearchName;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml;
using Views.Tools.ConvertChinaPvfFiles;

namespace PvfCode.ViewModels.Bars
{
    /// <summary>
    /// 顶部菜单
    /// </summary>
    public class BarViewModel : ViewModelBase
    {
        public ImageSource ThemeDarkImageSource
        {
            get
            {
                var converter = new ThemePaletteGlyphConverter();
                return (ImageSource)converter.Convert(ThemeType.VS2019Dark.ToString(), null, null, CultureInfo.CurrentCulture);
            }
        }

        public ImageSource ThemeLightImageSource
        {
            get
            {
                var converter = new ThemePaletteGlyphConverter();
                return (ImageSource)converter.Convert(ThemeType.VS2019Light.ToString(), null, null, CultureInfo.CurrentCulture);
            }
        }

        public ImageSource ThemeBlueImageSource
        {
            get
            {
                var converter = new ThemePaletteGlyphConverter();
                return (ImageSource)converter.Convert(ThemeType.VS2019Blue.ToString(), null, null, CultureInfo.CurrentCulture);
            }
        }

        public BarViewModel()
        {
            this.SelectedTheme = AppSetting.Instance.NowThemeType;
        }

        [Command]
        public void OnOpenGameImagesExtractTool()
        {
            new WindowGameImageExtract()
            {
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                //Owner = App.Current.MainWindow
            }.Show();
        }

        [Command]
        public void OnOpenChatGPTDocument()
        {
            AppCore.ViewModelBase.RootDocument.AddControl(DocumentFolder.Enums.PvfFileDocumentType.chatGPT);
        }

        [Command]
        public void OnOpenNpcShopEditor()
        {
            WinNpcShopEditor winNpcShopEditor = new WinNpcShopEditor()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            winNpcShopEditor.Show();
        }

        /// <summary>
        /// 打开ANI设计器
        /// </summary>
        [Command]
        public void OnOpenWindowAniDesigner()
        {
            new WindowAniDesigner()
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            }.Show();
        }

        /// <summary>
        /// 打开云备份视窗
        /// </summary>

        [Command]
        public void OnOpenCloudBackupView()
        {
            WinCloudBackup winCloudBackup = new WinCloudBackup()
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Owner = App.Current.MainWindow
            };
            winCloudBackup.ShowDialog();
        }

        [Command]
        public void OnOpenGMTool()
        {
            Views.GMTool.GMToolMain win = new Views.GMTool.GMToolMain();
            win.Show();
        }

        /// <summary>
        /// 转换 70plusPVF内容
        /// </summary>
        [Command]
        public void OnConvertChinaPlusPvf()
        {
            ViewConvertChinaPvfFiles viewConvertChinaPvfFiles = new ViewConvertChinaPvfFiles()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            viewConvertChinaPvfFiles.Show();
        }

        /// <summary>
        /// 打开根目录
        /// </summary>
        [Command]
        public void OnOpenPvfUtilityRootDir()
        {
            Utools.FileHelper.OpenFolderAndSelectFile(AppSetting.AppBasePath);
        }

        /// <summary>
        /// 打开独立掉落编辑器
        /// </summary>
        [Command]
        public void OnOpenViewIndependent_drop()
        {
            ViewIndependent_drop viewIndependent_Drop = new ViewIndependent_drop()
            {
                Owner = AppSetting.Instance.ChildWindowAttachmentMainWindow ? App.Current.MainWindow : null,
                WindowStartupLocation = AppSetting.Instance.ChildWindowAttachmentMainWindow ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
            };
            viewIndependent_Drop.Show();
        }

        #region 注释菜单

        /// <summary>
        /// 打开文件资源管理器注释
        /// </summary>
        [Command]
        public void OnOpenViewFileListDescription()
        {
            ViewFileListDescription win = new ViewFileListDescription();
            win.Owner = App.Current.MainWindow;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.Show();
        }

        [Command]
        public void OnOpenViewTabComment()
        {
            ViewTabComment win = new ViewTabComment()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        #endregion 注释菜单

        /// <summary>
        /// 打开商店
        /// </summary>
        /// <param name="storeType"></param>
        [Command]
        public void OpenStore(StoreType storeType)
        {
            AppCore.ViewModelBase.RootDocument.OpenStoreListView(storeType);
        }

        public ThemeType SelectedTheme
        {
            get
            {
                return GetProperty(() => SelectedTheme);
            }
            set
            {
                SetProperty(() => SelectedTheme, value);
                OnThemeChanged(value);
            }
        }

        /// <summary>
        /// 主题被改变事件
        /// </summary>
        /// <param name="themeType"></param>
        public async void OnThemeChanged(ThemeType themeType)
        {
            DevExpress.Xpf.Core.ApplicationThemeHelper.ApplicationThemeName = themeType.ToString();
            AppSetting.Instance.NowThemeType = themeType;
            ThemeSwitcher.Instance.SwitchTheme(themeType);
            ServiceCloud.Instance.DoNotify(nameof(ServiceCloud.IsLogin));
            await AppSetting.Instance.SaveSetting();
        }

        //名称搜索器
        [Command]
        public void OnOpenWindowItemNameSearch()
        {
            //AppCore.ShowMsg("即将实现");
            new WindowSearchItemName()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            }.Show();
        }

        [Command]
        public void OnOpenDocumentIndex()
        {
            AppCore.ViewModelBase.RootDocument.AddControl(DocumentFolder.Enums.PvfFileDocumentType.起始页);
        }

        /// <summary>
        /// 打开书签商店
        /// </summary>
        [Command]
        public void OnOpenBookMarkStore()
        {
            AppCore.ViewModelBase.RootDocument.AddControl(DocumentFolder.Enums.PvfFileDocumentType.书签商店);
        }

        /// <summary>
        /// 打开PVF差异比较器
        /// </summary>
        [Command]
        public void OnOpenPvfDiffTool()
        {
            AppCore.ViewModelBase.RootDocument.AddControl(DocumentFolder.Enums.PvfFileDocumentType.PVF差异比较器);
        }

        /// <summary>
        /// 打开Lst管理器
        /// </summary>
        [Command]
        public void OnOpenLstTools(string filePath)
        {
            new WinLstTools
            {
                Owner = AppSetting.Instance.ChildWindowAttachmentMainWindow ? App.Current.MainWindow : null,
                WindowStartupLocation = AppSetting.Instance.ChildWindowAttachmentMainWindow ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
            }.Show();
        }

        //打开代码搜索器

        [Command]
        public void OnOpenWindowItemCodeSearch()
        {
            if (AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                WindowItemCodeSearch win = new WindowItemCodeSearch
                {
                    Owner = AppSetting.Instance.ChildWindowAttachmentMainWindow ? App.Current.MainWindow : null,
                    WindowStartupLocation = AppSetting.Instance.ChildWindowAttachmentMainWindow ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
                };
                win.Show();
            }
            else
            {
                AppCore.ShowMsg(AppCore.Logger.GetStr("mess_PleaseLoadPvfPackFirst"), true);
            }
        }

        /// <summary>
        /// 打开NPK搜索器
        /// </summary>
        [Command]
        public void OnOpenNpkSearchPanel()
        {
            new WinFindNpk()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ShowInTaskbar = false
            }.Show();
            //AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_OpenNpkSearcher"));
        }

        /// <summary>
        /// 打开宏管理器
        /// </summary>

        [Command]
        public void OnOpenMacroTool()
        {
            WindowMacroTool win = new WindowMacroTool(false)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        /// <summary>
        /// 打开宏商店
        /// </summary>
        [Command]
        public void OnOpenWindowMacroStore()
        {
            AppCore.ViewModelBase.RootDocument.AddControl(DocumentFolder.Enums.PvfFileDocumentType.宏商店);
            //            DocumentPanel panel = AppCore.MainWin.DemoDockContainer.DockController.AddDocumentPanel(
            //AppCore.MainWin.DocumentHost, new Uri(@"Views/Macro/ViewMacroStore.xaml", UriKind.Relative));
            //            panel.Caption = "宏商店";
            //            panel.IsActive = true;
            //            AppCore.MainWin.DocumentHost.IsActive = true;
        }

        #region 差异比较器

        private WinNewDiffEditor DiffWindow { get; set; }
        public bool DiffIsOpen { get; set; }
        public WinNewDiffViewModel WindowDiffViewModel { get; set; }

        [Command]
        public void OnOpenDiffWindow()
        {
            OpenDiffWindow(true, null);
        }

        public void OpenDiffWindow(bool isLeft, DiffSource source)
        {
            if (!Utools.WindowsEx.CheckIsInsertMicrosoftEdgeRuntime())
            {
                ShowInsertMicrosoftEdgeRuntimeWindow();
                return;
            }
            if (DiffIsOpen)
            {
                DiffWindow.Activate();
            }
            else
            {
                WindowDiffViewModel = new WinNewDiffViewModel();
                DiffWindow = new WinNewDiffEditor(WindowDiffViewModel)
                {
                    Owner = App.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                };
                DiffWindow.Show();
                DiffIsOpen = true;
            }
            if (source == null)
            {
                return;
            }
            if (isLeft)
            {
                WindowDiffViewModel.LeftSource = source;
            }
            else
            {
                WindowDiffViewModel.RightSource = source;
            }

            WindowDiffViewModel.RefEditor();
        }

        /// <summary>
        /// 打开差异比较器
        /// </summary>
        /// <param name="leftSource"></param>
        /// <param name="rightSource"></param>
        public void OpenDiffWindow(DiffSource leftSource, DiffSource rightSource)
        {
            if (!Utools.WindowsEx.CheckIsInsertMicrosoftEdgeRuntime())
            {
                ShowInsertMicrosoftEdgeRuntimeWindow();
                return;
            }
            if (DiffIsOpen)
            {
                DiffWindow.Activate();
            }
            else
            {
                WindowDiffViewModel = new WinNewDiffViewModel();
                DiffWindow = new WinNewDiffEditor(WindowDiffViewModel)
                {
                    Owner = App.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                };
                DiffWindow.Show();
                DiffIsOpen = true;
            }
            WindowDiffViewModel.LeftSource = leftSource;
            WindowDiffViewModel.RightSource = rightSource;
            WindowDiffViewModel.RefEditor();
        }

        /// <summary>
        /// 加载安装Edge运行时页面
        /// </summary>
        private void ShowInsertMicrosoftEdgeRuntimeWindow()
        {
            WindowInsertMicrosoftEdgeRuntime win = new WindowInsertMicrosoftEdgeRuntime()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            win.ShowDialog();
        }

        #endregion 差异比较器

        /// <summary>
        /// 打开窗体 编辑PVF头部信息
        /// </summary>
        [Command]
        public void OnEditPvfHeaderInfo()
        {
            var win = new WindowPvfFileHeaderEdit()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        /// <summary>
        /// 打开全局设置页面
        /// </summary>
        [Command]
        public void OnOpenPublicSettingWindow()
        {
            WindowPublicSetting win = new WindowPublicSetting
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        //打开书签编辑器
        [Command]
        public void OnOpenBookMarkEdit()
        {
            BookMarkEditView edit = new(false)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            edit.Show();
        }

        #region 文件

        /// <summary>
        /// 关联PVF封包
        /// </summary>
        [Command]
        public void OnAssociate_pvfPack()
        {
        }

        /// <summary>
        /// 发布
        /// </summary>
        [Command]
        public void OnPvfRelease()
        {
            AppCore.ViewModelBase.RootDocument.AddControl(DocumentFolder.Enums.PvfFileDocumentType.发布);
        }

        //新建空白PVF
        [Command]
        public async void OnAddNewEmptyPvfFile()
        {
            var filter = $"{AppSetting.Instance.GetIlogger()?.GetStr("SavePvfPackFileDialogFilterName")} (*.pvf)|*.pvf";

            Microsoft.Win32.SaveFileDialog openFileDialog = new Microsoft.Win32.SaveFileDialog()
            {
                Filter = filter,
                FileName = "NewScript.pvf",
                Title = AppSetting.Instance.GetIlogger()?.GetStr("SaveNewPvfPackFileDialogSelectDirTitle")
            };
            var openResult = openFileDialog.ShowDialog(App.Current.MainWindow);
            if (openResult.HasValue && openResult.Value)
            {
                var pvf = AppCore.ViewModelBase.PVF;
                pvf.AddNewEmptyPvfFile();
                await AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(pvf.FileList.Keys));
                AppCore.Logger.Success(AppSetting.Instance.GetIlogger()?.GetStr("mess_NewPvfPackSuccess"));
                pvf.PvfPackFilePath = openFileDialog.FileName;
                this.SavePvfFile(openFileDialog.FileName);
            }
        }

        /// <summary>
        /// 批处理
        /// </summary>
        [Command]
        public void BatchOperation()
        {
            var win = new BatchOperationView
            {
                Owner = AppSetting.Instance.ChildWindowAttachmentMainWindow ? App.Current.MainWindow : null,
                WindowStartupLocation = AppSetting.Instance.ChildWindowAttachmentMainWindow ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
            };
            win.Show();
        }

        [Command]
        public async void OnRefTreeList()
        {
            AppCore.ViewModelBase.PvfFileTreeViewModel.Clear();
            //GC.Collect();

            //WindowsEx.ClearMemorySilent("PvfCode");
            await RefFileTree();
        }

        public void ApiRefTree()
        {
            OnRefTreeList();
        }

        [Command]
        public async void OnClosePvfFile()
        {
            var fileNmae = System.IO.Path.GetFileName(AppCore.ViewModelBase.PVF.PvfPackFilePath);
            if (AppCore.Logger.ShowDialog(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CloseCurrentPvfPackDialog"), fileNmae)) == MessageResult.Yes)
            {
                await AppCore.ViewModelBase.Clear();
            }
        }

        /// <summary>
        /// 打开PVF
        /// </summary>
        /// <param name="filePath"></param>
        [Command]
        public async void OnOpenPvfFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                var defaultPath = "";
                int logCount = AppSetting.Instance.PathConfig.PvfOpenLog.Count;
                if (logCount > 0)
                {
                    defaultPath = System.IO.Path.GetDirectoryName(AppSetting.Instance.PathConfig.PvfOpenLog.Keys[logCount - 1]);
                }
                var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
                {
                    Title = AppSetting.Instance.GetIlogger()?.GetStr("OpenPvfPackFileDialogFilterName"),
                    IsFolderPicker = false,
                    Multiselect = false,
                    AllowPropertyEditing = true,
                    EnsurePathExists = true,
                    EnsureValidNames = true,

                    InitialDirectory = defaultPath
                };

                dialog.Filters.Add(new CommonFileDialogFilter(AppSetting.Instance.GetIlogger()?.GetStr("OpenPvfPackFileDialogFilterName"), ".pvf"));

                if (dialog.ShowDialog() == Microsoft.WindowsAPICodePack.Dialogs.CommonFileDialogResult.Ok)
                {
                    filePath = dialog.FileName;
                }
                else
                {
                    return;
                }
            }
            else
            {
                if (AppCore.ViewModelBase.PVF.PvfIsOpen)
                {
                    if (AppCore.Logger.ShowDialog(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LoadPvfPackDialog"), filePath)) != MessageResult.Yes)
                    {
                        return;
                    }
                    await AppCore.ViewModelBase.Clear();
                }
            }
            if (!System.IO.File.Exists(filePath))
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath), true);
                if (AppSetting.Instance.PathConfig.PvfOpenLog.ContainsKey(filePath))
                {
                    AppSetting.Instance.PathConfig.PvfOpenLog.Remove(filePath);
                }
                return;
            }

            var currentVersionName = AppSetting.Instance.PvfConfig.DefaultVersionType.ToString();
            var dlg = new DialogSelectPvfVersion(currentVersionName);
            dlg.Owner = App.Current.MainWindow;
            if (dlg.ShowDialog() != true)
            {
                return;
            }
            bool loadAllFiles = dlg.LoadAllFiles;
            if (Enum.TryParse<PvfCode.Models.Pvf.Enums.PvfVersionType>(dlg.SelectedVersionName, out var selectedVersion))
            {
                AppCore.ViewModelBase.PVF.VersionType = selectedVersion;
            }

            AppCore.Logger.Warning(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_PvfPackLoading"), filePath));
            bool isOpen = await Task.Run(() => AppCore.ViewModelBase.PVF.OpenPvfPack(filePath, AppCore.ViewModelBase.MainProgress, loadAllFiles));
            //await Task.Run(() => Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess()));

            if (!isOpen)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotOpenPvfPack"), true);
                return;
            }

            AppCore.ViewModelBase.PVF.PvfIsOpen = true;//这里一定要放在生成树的前面！！！
            await RefFileTree();

            AppSetting.Instance.PathConfig.AddPvfOpenLog(filePath);

            if (isOpen)
            {
                //首次打开 备份一次PVF
                if (AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.AutoTheBackupPvfIsOpen)
                {
                    await Task.Run(() => AppCore.ViewModelBase.PVF.SavePvfPack(AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.CreateFilePath(AppCore.ViewModelBase.PVF), false, null));
                }
                await AppSetting.Instance.SaveSetting();
            }
            if (!string.IsNullOrEmpty(AppSetting.Instance.ImagePacks2Options.ImagePacks2Path))
            {
                if (ImagePack2Service.Instance.Count == 0)
                {
                    await Task.Run(AppCore.ViewModelBase.ImagePacks2ViewModel.LoadImagePacks2);
                }
            }
            _ = AppCore.ClearMemory();
            //await Task.Run(() => Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess()));
        }

        private readonly AsyncLock RefFileTreeLock = new AsyncLock();
        /// <summary>
        /// 刷新文件树
        /// </summary>

        private async Task RefFileTree()
        {
            using (await RefFileTreeLock.LockAsync())
            {
                await AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(AppCore.ViewModelBase.PVF.FileList.Keys));
            }
        }

        /// <summary>
        /// 封装PVF
        /// </summary>
        /// <param name="filePath"></param>
        [Command]
        public void OnSavePvfFile(string filePath)
        {
            if (AppSetting.Instance.PvfConfig.SavePvfPackShowDialog)
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    filePath = AppCore.ViewModelBase.PVF.PvfPackFilePath;
                }
                if (AppCore.Logger.ShowDialog(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SavePvfPackShowDialog"), filePath)) != MessageResult.Yes)
                {
                    return;
                }
            }
            SavePvfFile(filePath);
        }

        /// <summary>
        /// 另存为
        /// </summary>
        /// <param name="filePath"></param>
        [Command]
        public void OnSavePvfFileAs()
        {
            var filter = $"{AppSetting.Instance.GetIlogger()?.GetStr("SavePvfPackFileDialogFilterName")} (*.pvf)|*.pvf";

            Microsoft.Win32.SaveFileDialog openFileDialog = new Microsoft.Win32.SaveFileDialog()
            {
                Filter = filter,
                FileName = System.IO.Path.GetFileName(AppCore.ViewModelBase.PVF.PvfPackFilePath),
                CheckFileExists = false,
            };

            var openResult = openFileDialog.ShowDialog();
            if (openResult.HasValue && openResult.Value)
            {
                this.SavePvfFile(openFileDialog.FileName);
            }
        }

        private async void SavePvfFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = AppCore.ViewModelBase.PVF.PvfPackFilePath;
            }
            if (AppCore.ViewModelBase.RootDocument.CheckNotSavedDocumentIsAny())
            {
                var files = AppCore.ViewModelBase.RootDocument.GetNotSaveFiles();

                var diaoogResult = AppCore.ShowDialogStringListViewModelResult(new Views.Dialogs.DialogStringListViewModel(files, AppSetting.Instance.GetIlogger()?.GetStr("mess_ExistUnsavedFileDialogTitle"), "是", "否", "取消"));
                if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Yes)
                {
                    AppCore.ViewModelBase.RootDocument.SaveAllDocument();
                }
                if (diaoogResult == Views.Dialogs.DialogStringListViewModelResult.Cancel)
                {
                    return;
                }
                //AppCore.Logger.ShowDialog("存在未保存的文件")
            }
            var savePvfStatus = await Task.Run(() => AppCore.ViewModelBase.PVF.SavePvfPack(filePath, false, AppCore.ViewModelBase.MainProgress, false));
            if (!savePvfStatus.IsError)
            {
                AppCore.Logger.Debug(AppSetting.Instance.GetIlogger()?.GetStr("mess_SavePvfPackSuccess") + filePath);
            }
            else
            {
                AppCore.ShowMsg(savePvfStatus.Msg, true);
                AppCore.Logger.Error(savePvfStatus.Msg);
            }
        }

        public async void ShowImportFiles(string tarGetPath = "", HashSet<ImportFileItem> importFiles = null)
        {
            //var document = AppCore.ViewModelBase.RootDocument.GetDocument(PvfFileDocumentType.导入文件.ToString());
            //if (document != null && document is ViewImportFilesViewModel docu)
            //{
            //    docu.IsActive = true;
            //}
            //else
            //{
            //    docu = (ViewImportFilesViewModel)AppCore.ViewModelBase.RootDocument.AddControl(PvfFileDocumentType.导入文件);
            //}
            ViewImportFilesViewModel docu = new ViewImportFilesViewModel();
            PvfCode.Views.ImportViews.ViewImportFilesPanel panel = new ViewImportFilesPanel();
            panel.DataContext = docu;
            var dockService = AppCore.ViewModelBase.DockLayoutManagerService;
            var floatPanel = dockService.AddFloatPanel(panel, AppCore.Logger.GetStr("WinImportFile_Title"));
            floatPanel.MinWidth = 700;
            dockService.SetFloatPanelAutoHeight(floatPanel, SizeToContent.Height);
            dockService.SetFloatPanelCenter(floatPanel);
            AppSetting.Instance.PvfConfig.ImportConfig.TargetPath = tarGetPath;
            if (importFiles != null)
            {
                await docu.TreeViewModel.TreeGroupData.ImportFilesCreateTrees(importFiles, AppSetting.Instance.PvfConfig.ImportConfig.TargetPath);
            }
        }

        /// <summary>
        /// 导入文件
        /// </summary>
        [Command]
        public void OnImportFiles()
        {
            this.ShowImportFiles("");
        }

        /// <summary>
        /// 提取文件
        /// </summary>
        [Command]
        public void OnExtractFiles(IEnumerable<string> targetFiles = null)
        {
            var win = new ViewExtractFiles(targetFiles)
            {
                Owner = AppSetting.Instance.ChildWindowAttachmentMainWindow ? App.Current.MainWindow : null,
                WindowStartupLocation = AppSetting.Instance.ChildWindowAttachmentMainWindow ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
            };
            win.Show();
        }

        /// <summary>
        /// 退出
        /// </summary>
        [Command]
        public void OnExit()
        {
            App.OnExit();
        }

        /// <summary>
        /// 导航
        /// </summary>
        /// <param name="isLeft"></param>
        [Command]
        public void OnNavigation(bool isLeft)
        {
            AppCore.Logger.Success(isLeft.ToString());
        }

        /// <summary>
        /// 在文件夹中定位已打开的PVF文件
        /// </summary>
        [Command]
        public void OnDiskOpenPvfFile()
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

        /// <summary>
        /// 导入旧版的 Comment.xml注释
        /// </summary>
        [Command]
        public void OnImportCommentXmlFile()
        {
            var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
            {
                Title = "导入旧版的Comment.xml",
                IsFolderPicker = false,
                Multiselect = false,
                AllowPropertyEditing = true,
                EnsurePathExists = true,
                EnsureValidNames = true,
            };

            dialog.Filters.Add(new CommonFileDialogFilter("旧版的Comment.xml文件", "*.xml"));
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                LoadCommentXmlFile(dialog.FileName);
            }
        }

        //打开当前PVF文件所在的文件夹支持拖动
        [Command]
        public void OnDiskOpenPvfFileMouseLeftButtonDown()
        {
            App.Current.MainWindow?.DragMove();
        }

        private async void LoadCommentXmlFile(string filePath)
        {
            try
            {
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.Load(filePath);
                if (xmlDocument.DocumentElement == null) return;
                var t = xmlDocument.DocumentElement.SelectSingleNode("/root")?.ChildNodes;
                foreach (var item in t)
                {
                    var xe = (XmlElement)item;
                    await ServiceCloud.Instance.SaveTreelistComment(new Dot.TreelistCommentRes
                    {
                        Comment = xe.GetAttribute("Text"),
                        FilePath = xe.GetAttribute("FileName"),
                        Create = DateTime.Now,
                    });
                }
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportFileSuccess"));
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg("您的旧版Comment.xml有误 无法导入！", true);
            }
        }

        #endregion 文件

        #region 关于

        [Command]
        public void OnAbout()
        {
            WindowAbout win = new WindowAbout()
            {
                Owner = App.Current.MainWindow
            };

            win.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        [Command]
        public void OnVisitTheOfficialWebsite()
        {
            //访问官方网站
        }

        #endregion 关于

        [Command]
        public void OnOpenPublicSetting(string key)
        {
            WindowPublicSetting win = new WindowPublicSetting(key)
            {
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = App.Current.MainWindow
            };
            win.Show();
        }

        [Command]
        public void OnOpenWorlddropTool()
        {
            Views.Tools.WorlddropTool win = new Views.Tools.WorlddropTool
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            win.Show();
        }

        [Command]
        public void OnOpenWinShopManager()
        {
            Views.Tools.ShopManager.WinShopManager win = new Views.Tools.ShopManager.WinShopManager
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            win.Show();
        }

        private const string TitleBookFilePath = "etc/titlebook.etc";

        [Command]//提取称号簿 任务代码列表
        public void OnExtractTitleBookQstCodeList()
        {
            var pvf = AppCore.ViewModelBase.PVF;
            var bookFile = pvf.GetFile(TitleBookFilePath);
            if (bookFile == null)
                throw new Exception("称号簿文件不存在");
            var model = new TitleBook(bookFile, pvf);
            var qstCodeList = model.ExtractQstCodeList();
            AppCore.CopyString(string.Join(",", qstCodeList));
            AppCore.Logger.Success("已复制到剪贴板 Count："+ qstCodeList.Count);

        }

        [Command] //提取称号簿 称号代码列表
        public void OnExtractTitleBookTitleEquCoode()
        {
            var pvf = AppCore.ViewModelBase.PVF;
            var bookFile = pvf.GetFile(TitleBookFilePath);
            if (bookFile == null)
                throw new Exception("称号簿文件不存在");
            var model = new TitleBook(bookFile, pvf);
            var qstCodeList = model.ExtractTitleEquCodeList();
            AppCore.CopyString(string.Join(",", qstCodeList));
            AppCore.Logger.Success("已复制到剪贴板 Count：" + qstCodeList.Count);
        }
    }
}
