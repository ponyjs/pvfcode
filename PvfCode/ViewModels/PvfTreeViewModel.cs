using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;
using DevExpress.Xpf.Core.FilteringUI;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.TreeList;
using GMTool.Dot.QueryModel;
using GMTool.Dot.QueryModel.Enums;
using GMTool.Dot.taiwan_cain_2nd;
using GMTool.Services;
using GMTool.SqlModel.Enums;
using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCode.MVVMServices;
using PvfCode.ViewModels.BookMarkEdit;
using PvfCode.ViewModels.Diff;
using PvfCode.ViewModels.DocumentFolder.Enums;
using PvfCode.ViewModels.TreeFolder;
using PvfCode.ViewModels.TreeFolder.Enums;
using PvfCode.Views.BatchOperation;
using PvfCode.Views.BookMark;
using PvfCode.Views.ImportViews;
using PvfCode.Views.LstTools;
using PvfCode.Views.PvfTreeFolder;
using pvfUtility.WebApi.Dto.Res;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Utools;
using static PvfCode.ViewModels.PvfDiffTool.DiffEvents;

namespace PvfCode.ViewModels
{
    public class PvfTreeViewModel : ViewModelBase
    {
        public ITreeListService Service
        { get { return this.GetService<ITreeListService>(); } }

        public string ExtractDefaultPath
        {
            get
            {
                return AppSetting.Instance.PvfConfig.ExtractConfig.TargetPath;
            }
        }

        /// <summary>
        /// 文件资源管理器 当前选中的节点路径
        /// </summary>
        public string CurrentSelectedTreePath
        {
            get { return GetProperty(() => CurrentSelectedTreePath); }
            set { SetProperty(() => CurrentSelectedTreePath, value); }
        }

        public List<string> SearchComboBoxItems
        {
            get
            {
                return new() { "asdf" };
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="files"></param>
        public delegate void DelegateDropFile(IEnumerable<string> files);

        /// <summary>
        /// 拖放文件事件
        /// </summary>
        public event DelegateDropFile EventDropFile;

        /// <summary>
        /// 主节点 内容
        /// </summary>
        public DataTemplate TreeColumnDataTemplate { get; set; }

        /// <summary>
        /// 树节点 行样式
        /// </summary>
        public Style FileListRowStyle { get; set; }

        public TreeViewType TreeType { get; set; }

        /// <summary>
        /// PVFTree容器
        /// </summary>
        public TreeGroup TreeGroupData { get; set; }

        /// <summary>
        /// 显示选择矩形 启动后默认TRUE
        /// </summary>
        public bool ShowSelectionRectangle
        {
            get { return GetProperty(() => ShowSelectionRectangle); }
            set { SetProperty(() => ShowSelectionRectangle, value); }
        }

        //public void UpdateFileCount()
        //{
        //    RaisePropertyChanged(() => FileCount);
        //}

        ///// <summary>
        ///// 用行内容获取 TreeListNode 实现
        ///// 注：若没有展开子节点 则返回NULL
        ///// </summary>
        //internal ContentToNodeDelegate ContentToNode { get; set; }

        #region 选择行被更改事件

        public delegate void SelectedRowChangedDelegate(KeyValuePair<string, PvfTreeFileBase> selectedRow);

        /// <summary>
        /// 选择行被更改事件
        /// </summary>
        public event SelectedRowChangedDelegate SelectedRowChangedEvent;

        #endregion 选择行被更改事件

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="treeType"></param>
        public PvfTreeViewModel(TreeViewType treeType)
        {
            ShowSelectionRectangle = true;
            SearchKeyword = string.Empty;
            TreeType = treeType;
            this.TreeGroupData = new TreeGroup(treeType);
            SelectedNodesBindBase = new();
            //初始化主节点内容
            if (TreeType == TreeViewType.SearchResult)
            {
                TreeColumnDataTemplate = (DataTemplate)(App.Current.MainWindow.FindResource("SearchResultPvfFileTreeColumnTemplate"));
                //行样式
                this.FileListRowStyle = (Style)(App.Current.MainWindow.FindResource("FileListTreeRowStyle"));
            }
            else if (TreeType == TreeViewType.ImportFiles)
            {
                TreeColumnDataTemplate = (DataTemplate)(App.Current.MainWindow.FindResource("ImportPvfFileColumnTemplate"));
                this.FileListRowStyle = (Style)(App.Current.MainWindow.FindResource("FileListTreeRowStyle"));
            }
            else if (TreeType == TreeViewType.PvfDiffLeft || treeType == TreeViewType.PvfDiffRight)
            {
                TreeColumnDataTemplate = (DataTemplate)(App.Current.MainWindow.FindResource("PvfDiffTreeColumnTemplate"));
                //行样式
                this.FileListRowStyle = (Style)(App.Current.MainWindow.FindResource("DiffTreeRowStyle"));
            }
            else
            {
                TreeColumnDataTemplate = (DataTemplate)(App.Current.MainWindow.FindResource("PvfFileTreeColumnTemplate"));
                //行样式
                this.FileListRowStyle = (Style)(App.Current.MainWindow.FindResource("FileListTreeRowStyle"));
            }
            switch (this.TreeType)
            {
                case TreeViewType.FileList:
                case TreeViewType.FileListDescription:
                    SearchPanelVisibility = true;
                    break;

                default:
                    break;
            }
        }

        public void Clear()
        {
            if (SelectedNodesBindBase != null)
            {
                this.SelectedNodesBindBase.Clear();
            }
            this.TreeGroupData.Clear();
            this.CurrentSelectedTreePath = string.Empty;
        }

        #region 选中数据

        /// <summary>
        /// 当前可见状态下的数据
        /// </summary>
        public List<KeyValuePair<string, PvfTreeFileBase>> VisibleItems { get; set; }

        private PvfTreeFileBase SelectedNode
        {
            get
            {
                return SelectedNodeBindgBase == null ? null : SelectedNodeBindgBase.Value.Value;
            }
        }

        public KeyValuePair<string, PvfTreeFileBase>? SelectedNodeBindgBase
        {
            get { return GetProperty(() => SelectedNodeBindgBase); }
            set { SetProperty(() => SelectedNodeBindgBase, value, SelectedChanged); }
        }

        /// <summary>
        /// 视觉焦点行被更改
        /// </summary>
        private void SelectedChanged()
        {
            if (SelectedNodeBindgBase != null)
            {
                SelectedRowChangedEvent?.Invoke(this.SelectedNodeBindgBase.Value);
                CurrentSelectedTreePath = SelectedNodeBindgBase.Value.Value.FullPath;
            }
            else
            {
                CurrentSelectedTreePath = string.Empty;
            }
        }

        public ObservableCollection<KeyValuePair<string, PvfTreeFileBase>> SelectedNodesBindBase
        {
            get { return GetProperty(() => SelectedNodesBindBase); }
            set { SetProperty(() => SelectedNodesBindBase, value); }
        }

        /// <summary>
        /// 获取选中的 文件集合
        /// </summary>
        /// <returns></returns>
        public PooledSet<string> GetSelectedFilePaths(GetTreeType type)
        {
            if (!IsSelectedNodes)
            {
                return null;
            }
            return this.TreeGroupData.SelectedNodesToFilePaths(SelectedNodesBindBase, type);
        }

        /// <summary>
        /// 多选是否有
        /// </summary>
        public bool IsSelectedNodes
        {
            get { return SelectedNodesBindBase != null && SelectedNodesBindBase.Count > 0; }
        }

        #endregion 选中数据

        #region 节点被鼠标双击

        /// <summary>
        /// 节点被鼠标双击
        /// </summary>
        /// <param name="nodeClickArgs"></param>
        [Command]
        public void NodeDoubleClick(NodeClickArgs nodeClickArgs)
        {
            //try
            //{
            var row = (KeyValuePair<string, PvfTreeFileBase>)nodeClickArgs.Item;
            var treeFile = (row).Value;
            EventNodeDoubleClick?.Invoke(row);
            if (treeFile.IsFile)
            {
                switch (this.TreeType)
                {
                    case TreeViewType.ImportFiles:
                        OpenDocumentFromDisk(treeFile);
                        break;

                    case TreeViewType.PvfDiffRight:
                    case TreeViewType.PvfDiffLeft:

                        //使用文档差异比较器打开文件
                        break;

                    default:
                        if (AppCore.ViewModelBase.PVF.PvfIsOpen)
                        {
                            OpenDoucment(treeFile);
                        }

                        break;
                }
            }
            else
            {
                var node = Service.ContentToNode(nodeClickArgs.Item);
                if (node != null)
                {
                    node.IsExpanded = !node.IsExpanded;
                }
            }
            //}
            //catch (Exception ex)
            //{
            //    AppCore.Logger.ErrorUploadDialog(ex, "文件资源管理器-节点双击");
            //}
        }

        public delegate void NodeDoubleClickDelegate(KeyValuePair<string, PvfTreeFileBase> row);

        /// <summary>
        /// 节点被双击事件
        /// </summary>
        public event NodeDoubleClickDelegate EventNodeDoubleClick;

        #endregion 节点被鼠标双击

        public delegate void DelegateOpenDocument(PvfTreeFileBase treeFile);

        /// <summary>
        /// 本地文档打开通知
        /// </summary>
        public event DelegateOpenDocument EventOpenDocumenting;

        /// <summary>
        /// 打开本地文档
        /// </summary>
        private void OpenDocumentFromDisk(PvfTreeFileBase treeFile)
        {
            if (EventOpenDocumenting != null)
            {
                EventOpenDocumenting.Invoke(treeFile);
            }
        }

        private void OpenDoucment(PvfTreeFileBase treeFile)
        {
            //try
            //{
            var file = AppCore.ViewModelBase.PVF.GetFile(treeFile.FullPath);
            if (file == null)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), treeFile.FullPath), true);
                return;
            }
            AppCore.ViewModelBase.RootDocument.AddDocument(file);
            //如果是搜索结果双击 则给文件管理器定位相同节点
            if (this.TreeType == TreeViewType.SearchResult)
            {
                var vm = AppCore.ViewModelBase.PvfFileTreeViewModel;

                vm.GoToNode(vm.TreeGroupData.FilePathGetTreeNode(treeFile.FullPath));
            }
            //}
            //catch (Exception ex)
            //{
            //    AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OpenDoucment");
            //}
        }

        /// <summary>
        /// 收起所有节点
        /// </summary>
        [Command]
        public void OnCollapseAllNodes(bool iscollapse)
        {
            if (iscollapse)
            {
            }
            else
            {
                this.Service.ExpandAllNodes();
            }
        }

        /// <summary>
        /// 删除选中节点文件
        /// </summary>
        [Command]
        public void OnDeleteSelectedNodes()
        {
            try
            {
                if (!this.IsSelectedNodes)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile"), true);
                    return;
                }
                var pvf = AppCore.ViewModelBase.PVF;

                var filePaths = this.TreeGroupData.SelectedNodesToFilePaths(this.SelectedNodesBindBase, GetTreeType.File);
                if (AppCore.Logger.ShowDialog(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ConfirmDeleteSelectedFile"), filePaths.Count)) != MessageResult.Yes)
                {
                    return;
                }
                //是查找面板删除文件 从文件资源管理器一并删除
                if (this.TreeType == TreeViewType.SearchResult)
                {
                    //这里提供删除的源就不能包含文件夹了 只能提供被删除的文件集合
                    AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.DeleteTreeNode(this.TreeGroupData.SelectedNodesToFilePaths(this.SelectedNodesBindBase, GetTreeType.File));
                }
                //关闭已打开的文档
                AppCore.ViewModelBase.RootDocument.RemoveDocuments(filePaths);

                //从PVF删除
                pvf.DeleteFiles(filePaths);

                //从树列表删除
                this.TreeGroupData.DeleteTreeNodes(this.SelectedNodesBindBase);
                this.TreeGroupData.UpdateFileCount();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnDeleteSelectedNodes");
            }
        }

        /// <summary>
        /// 移除节点
        /// </summary>
        [Command]
        public void OnRemoveSelectedNodes()
        {
            if (!this.IsSelectedNodes)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile"), true);
                return;
            }
            if (AppCore.Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_ConfirmRemoveSelectedNode")) == MessageResult.Yes)
            {
                RemoveSelectedNodes();
            }
        }

        /// <summary>
        /// 移除选中节点通知委托
        /// </summary>
        /// <param name="fileList"></param>
        public delegate void RemoveSelectedItemsDelegate(PooledSet<string> fileList);

        /// <summary>
        /// 移除选中节点 通知事件
        /// </summary>
        public event RemoveSelectedItemsDelegate RemoveSelectedItemsEvent;

        /// <summary>
        /// 移除选中节点 无提示
        /// </summary>
        public void RemoveSelectedNodes()
        {
            try
            {
                //如果是搜索结果文件资源管理器 则需要从查找结果移除！
                if (this.TreeType == TreeViewType.SearchResult && RemoveSelectedItemsEvent != null)
                {
                    RemoveSelectedItemsEvent.Invoke(this.GetSelectedFilePaths(GetTreeType.File));
                }
                //从树列表删除
                this.TreeGroupData.DeleteTreeNodes(this.SelectedNodesBindBase);
                this.TreeGroupData.UpdateFileCount();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.RemoveSelectedNodes");
            }
        }

        /// <summary>
        /// 删除节点后选中文件
        /// </summary>
        private void DeleteNodeChangedSelectNode()
        {
            if (this.SelectedNodesBindBase.Count == 1)
            {
                var node = this.Service.ContentToNode(this.SelectedNodeBindgBase.Value);
                if (node != null)
                {
                }
            }
        }

        /// <summary>
        /// 重命名节点
        /// </summary>
        [Command]
        public void OnRenameNode()
        {
            if (SelectedNode == null)
            {
                return;
            }
            var win = new ViewRenameNode(this.SelectedNodeBindgBase.Value)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        /// <summary>
        /// 批量重命名
        /// </summary>
        [Command]
        public void OnViewReNmaeNodes()
        {
            if (!this.IsSelectedNodes) return;
            var fileList = this.TreeGroupData.SelectedNodesToFilePaths(this.SelectedNodesBindBase, GetTreeType.File);

            ViewReNmaeNodes viewReNmaeNodes = new ViewReNmaeNodes(new PooledList<string>(fileList))
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            viewReNmaeNodes.Show();
        }

        /// <summary>
        /// 编辑注释
        /// </summary>
        [Command]
        public void OnEditComment()
        {
            if (this.SelectedNode == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFileToEditComment"));
                return;
            }
            new ViewEditTreeComment(this.SelectedNode)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            }.Show();
        }

        [Command]
        public void OnGoToFile()
        {
            ViewOpenPvfFileDocument win = new ViewOpenPvfFileDocument()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        public event DiffExtractSelectedDelegate EventDiffExtractSelected;

        /// <summary>
        /// 提取选中文件列表
        /// </summary>
        /// <param name="type">0=提取... 1=提取到PVF当前打开的目录 2=提取为7ZIP</param>
        [Command]
        public async void OnExtractSelectedsFiles(int type)
        {
            try
            {
                if (!this.IsSelectedNodes)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFileToExtract"), true);
                    return;
                }
                var files = this.GetSelectedFilePaths(GetTreeType.File);
                if (files == null || files.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileToExtract"), true);

                    return;
                }
                if (type == 1)
                {
                    //克隆一份 避免原有配置被更改
                    var config = AppSetting.Instance.PvfConfig.ExtractConfig.CloneData();
                    config.ExtractTo7zip = false;
                    config.TargetPath = AppCore.ViewModelBase.PVF.PvfPackDefaultExtractDir;

                    config.SourceFiles = files.ToHashSet();
                    await AppCore.ViewModelBase.PVF.ExtractFiles(config);
                }
                else if (type == 2)
                {
                    AppSetting.Instance.PvfConfig.ExtractConfig.ExtractTo7zip = true;
                }
                if (type != 1)
                {
                    if (this.TreeType == TreeViewType.PvfDiffLeft || this.TreeType == TreeViewType.PvfDiffRight)
                    {
                        EventDiffExtractSelected?.Invoke(TreeType, files);
                    }
                    else
                    {
                        AppCore.ViewModelBase.BarsVm.OnExtractFiles(files);
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnExtractSelectedsFiles");
            }
        }

        //提取为lst
        [Command]
        public async void OnExtractToLstItems()
        {
            try
            {
                if (!this.IsSelectedNodes)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile"), true); return;
                }
                var paths = this.GetSelectedFilePaths(GetTreeType.File);
                if (paths == null || paths.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile"), true); return;
                }
                var files = AppCore.ViewModelBase.PVF.GetFiles(paths);
                if (files == null || files.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileToExtractToLst"), true); return;
                }

                string codes = PvfCode.Services.ServiceItemCodeTable.FilesToLstItemsToString(AppCore.ViewModelBase.PVF, files, out int count);
                if (string.IsNullOrEmpty(codes))
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileToExtractToLst"), true);
                    return;
                }
                AppCore.CopyString(codes);
                string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExtractedLstCount"), count);
                AppCore.Logger.Success(msg);
                await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel<string>(AppSetting.Instance.AppName, msg, Res.Instance.VisualStudioBlendLogo2015Pre_16x, AppSetting.Instance.GetIlogger()?.GetStr("mess_ViewDetails"), new DelegateCommand<string>(it => AppCore.ShowExtractLstWindow(codes))));
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnExtractSelectedsFiles");
            }
        }

        /// <summary>
        /// 转到文件资源管理器
        /// </summary>
        [Command]
        public void OnGoTreeNode()
        {
            if (this.SelectedNode == null)
            {
                return;
            }
            AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(SelectedNode.FullPath);
        }

        /// <summary>
        /// 导入文件
        /// </summary>
        /// <param name="isSelectPath"></param>
        [Command]
        public async void OnImportFiles(bool isSelectPath)
        {
            try
            {
                string? tarGetPath = "";
                var tree = this.SelectedNode;
                if (tree == null)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile"));
                    return;
                }
                if (tree.IsFile)
                {
                    tarGetPath = System.IO.Path.GetDirectoryName(tree.FullPath)?.Replace('\\', '/');
                }
                else
                {
                    tarGetPath = tree.FullPath;
                }

                if (!isSelectPath)
                {
                    AppCore.ViewModelBase.BarsVm.ShowImportFiles(tarGetPath);
                }
                else
                {
                    //选择文件导入

                    var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
                    {
                        Title = AppSetting.Instance.GetIlogger().GetStr("mess_SelectFileToImport"),
                        IsFolderPicker = false,
                        Multiselect = true,
                        AllowPropertyEditing = true,
                        EnsurePathExists = true,
                        EnsureValidNames = true,
                    };
                    if (dialog.ShowDialog() == Microsoft.WindowsAPICodePack.Dialogs.CommonFileDialogResult.Ok)
                    {
                        var files = dialog.FileNames;
                        AppSetting.Instance.PvfConfig.ImportConfig.TargetPath = tarGetPath;

                        await AppSetting.Instance.PvfConfig.ImportConfig.DiskFileListToImportItems(files.ToList());

                        var sources = AppSetting.Instance.PvfConfig.ImportConfig.SourceFiles;
                        if (sources == null || sources.Count == 0)
                        {
                            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileToImport"), true); return;
                        }

                        var diskFiles = files.ToList();
                        var souceRoot = diskFiles[0].Remove(diskFiles[0].LastIndexOf('\\'));
                        string mess = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportConfirm"), souceRoot, sources.Count, tarGetPath);

                        ImportFilesOptionsDialog messDialog = new ImportFilesOptionsDialog(mess)
                        {
                            WindowStartupLocation = WindowStartupLocation.CenterScreen
                        };
                        var messStatus = messDialog.ShowDialog();
                        if (messStatus != null && messStatus.Value)
                        {
                            if (messDialog.ChangedOptions)//更改选项
                            {
                                AppCore.ViewModelBase.BarsVm.ShowImportFiles(tarGetPath, sources);
                                //win.Show();
                                ////然后更新树
                                //var vm = (ViewImportFilesViewModel)win.DataContext;
                                //await vm.TreeViewModel.TreeGroupData.ImportFilesCreateTrees(AppSetting.Instance.PvfConfig.ImportConfig.SourceFiles, AppSetting.Instance.PvfConfig.ImportConfig.TargetPath);
                            }
                            else//直接导入
                            {
                                await AppCore.ViewModelBase.PVF.ImportFiles(AppSetting.Instance.PvfConfig.ImportConfig, false);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnImportFiles");
            }
        }

        /// <summary>
        /// 打开差异比较器
        /// </summary>
        /// <param name="isLeft"></param>
        [Command]
        public void OnOpenDiffWindow(bool isLeft)
        {
            try
            {
                var row = this.SelectedNode;
                if (row == null)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile")); return;
                }
                if (!row.IsFile)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFileNotFolder")); return;
                }
                DiffSource source = null;
                switch (this.TreeType)
                {
                    case TreeViewType.FileList:
                    case TreeViewType.SearchResult:
                    case TreeViewType.ExtractFiles:
                        source = new DiffSource(AppCore.ViewModelBase.PVF, row.FullPath);
                        break;

                    case TreeViewType.ImportFiles:
                        var rowimport = (PvfTreeFileImport)row;
                        if (rowimport.ImportItem.IndexForm7zip != null)
                        {
                            //怎么才能拿到7Z文件路径
                            //导入Model固定吧

                            if (AppCore.ViewModelBase.RootDocument.GetDocument(PvfFileDocumentType.导入文件.ToString()) is ViewImportFilesViewModel doc)
                            {
                                var importVm = doc;
                                var zipPath = importVm.FilePathFrom7zip;
                                source = new DiffSource(rowimport.ImportItem.FullPath, zipPath);
                            }
                        }
                        else
                        {
                            source = new DiffSource(rowimport.ImportItem.FullPath);
                        }
                        break;
                }
                AppCore.ViewModelBase.BarsVm.OpenDiffWindow(isLeft, source);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnOpenDiffWindow");
            }
        }

        /// <summary>
        /// 获取选中文件的代码
        /// </summary>
        [Command]
        public async void OnGetSelectedFileItemCode()
        {
            try
            {
                if (!this.IsSelectedNodes)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile")); return;
                }
                var fileList = this.TreeGroupData.SelectedNodesToFilePaths(this.SelectedNodesBindBase, GetTreeType.File);
                if (fileList.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileToGetCode"));
                    return;
                }

                var codes = AppCore.ViewModelBase.PVF.GetItemCodes(fileList).ToList();
                if (AppSetting.Instance.TreeSetting.GetItemCodeSort)//如果用户需要对代码进行排序
                {
                    codes.Sort();
                }

                AppCore.CopyString(string.Join('\t', codes));
                string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_GetCodeSuccess"), codes.Count);
                AppCore.Logger.Success(msg);
                await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, msg, Res.Instance.VisualStudioBlendLogo2015Pre_16x));
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnGetSelectedFileItemCode");
            }
        }

        //获取选中文件的代码和名称
        [Command]
        public async void OnGetSelectedFileItemNameAndItemCode()
        {
            try
            {
                if (!this.IsSelectedNodes)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile")); return;
                }

                var fileList = this.TreeGroupData.SelectedNodesToFilePaths(this.SelectedNodesBindBase, GetTreeType.File);
                if (fileList.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileToGetCode"));
                    return;
                }
                int count = 0;
                var items = AppCore.ViewModelBase.PVF.GetItemCodeAndItemNames(fileList, out count);

                AppCore.CopyString(string.Join('\t', items));
                string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_GetNameAndCodeSuccess"), count);
                AppCore.Logger.Success(msg);
                await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, msg, Res.Instance.VisualStudioBlendLogo2015Pre_16x));
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnGetSelectedFileItemNameAndItemCode");
            }
        }

        //获取路径 代码
        [Command]
        public async void OnGetSelectedFileFullPathndItemCode()
        {
            try
            {
                if (!this.IsSelectedNodes)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile")); return;
                }
                var fileList = this.TreeGroupData.SelectedNodesToFilePaths(this.SelectedNodesBindBase, GetTreeType.File);
                if (fileList.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileToGetCode"));
                    return;
                }
                var files = AppCore.ViewModelBase.PVF.GetFiles(fileList);
                StringBuilder bui = new StringBuilder();
                int count = 0;
                foreach (var item in files)
                {
                    if (item.ItemCode != null)
                    {
                        bui.AppendLine($"{item.FileName}\t{item.ItemCode}");
                        count++;
                    }
                }
                AppCore.CopyString(string.Join('\t', bui));
                string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_GetPathAndNameSuccess"), count);
                AppCore.Logger.Success(msg);
                await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, msg, Res.Instance.VisualStudioBlendLogo2015Pre_16x));
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnGetSelectedFileFullPathndItemCode");
            }
        }

        [Command]
        public void OnAddBookMark()
        {
            try
            {
                if (this.SelectedNode == null)
                {
                    return;
                }
                var filePath = this.SelectedNode.FullPath;

                var itemName = AppCore.ViewModelBase.PVF.GetItemName(filePath);
                if (string.IsNullOrEmpty(itemName))
                {
                    itemName = AppSetting.Instance.GetIlogger()?.GetStr("NewBookMarkFileName");
                }

                EditBookmarkView win = new EditBookmarkView(
                    new KeyValuePair<string, BookMarkDto>(itemName, new BookMarkDto { IsFile = true, FilePath = filePath }), true)
                {
                    Owner = App.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };
                if (win.ShowDialog().Value)
                {
                    var row = win.Row;
                    //选择保存目录
                    BookMarkEditView edit = new(true)
                    {
                        Owner = App.Current.MainWindow,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner
                    };
                    edit.ShowDialog();
                    var vm = (BookMarkEditViewViewModel)edit.DataContext;
                    if (vm.TreeGetSource != null)
                    {
                        AppSetting.Instance.BookMarkGroup.AddNode(row.Key, row.Value, vm.TreeGetSource);
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnAddBookMark");
            }
        }

        /// <summary>
        /// 批处理
        /// </summary>
        [Command]
        public void OnBatchOperation()
        {
            try
            {
                var files = this.GetSelectedFilePaths(GetTreeType.File);
                if (files == null || files.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile"));
                    return;
                }
                var win = new BatchOperationView
                {
                    Owner = AppSetting.Instance.ChildWindowAttachmentMainWindow ? App.Current.MainWindow : null,
                    WindowStartupLocation = AppSetting.Instance.ChildWindowAttachmentMainWindow ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
                };
                win.Show();
                win.GetVm().AddFiles(files);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnBatchOperation");
            }
        }

        /// <summary>
        /// 新建空白文件
        /// </summary>
        [Command]
        public async void OnAddNewPvfFile()
        {
            try
            {
                ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> source = null;
                string? rootPath;
                //获取根目录
                if (this.SelectedNode == null)
                {
                    return;
                }

                if (this.SelectedNode.IsFile)
                {
                    if (SelectedNode.Level == 0)//是根节点 则直接使用跟节点集合
                    {
                        source = this.TreeGroupData.Trees;
                        rootPath = null;
                    }
                    else
                    {
                        //获取付节点 的子目录
                        var parRow = GetParentNodeContent(this.SelectedNodeBindgBase.Value);
                        if (parRow == null)
                        {
                            AppCore.Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_CurrentNodeHasNoParent"));
                            return;
                        }
                        source = parRow.Value.Value.Children;
                        rootPath = parRow.Value.Value.FullPath;
                    }
                }
                else
                {
                    source = this.SelectedNode.Children;
                    rootPath = this.SelectedNode.FullPath;
                }
                WinAddNewPvfFile win = new(rootPath)
                {
                    Owner = App.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };
                if (win.ShowDialog().Value)
                {
                    var newFilePath = win.FullPpath.ToLower();

                    PvfFile file = new PvfFile();
                    file.FileName = newFilePath;
                    file.FileEntity.Type = file.GetFileType;
                    if (AppCore.ViewModelBase.PVF.FileAny(file.FileName))
                    {
                        AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileAlreadyExists_2"), file.FileName));
                        return;
                    }
                    bool regLst = win.NewFileRegLstFile;
                    AppCore.ViewModelBase.PVF.InitFileEntity(file);
                    AppCore.ViewModelBase.PVF.FileList.Add(file.FileName, file);
               
                    if (regLst)
                    {
                        //注册到lst
                        var regStatus = AppCore.ViewModelBase.PVF.RegLst(newFilePath);
                        if (regStatus.IsError)
                        {
                            AppCore.Logger.Error(regStatus.Msg);
                        }
                    }

                    await this.TreeGroupData.CreateTrees(new PooledList<string>() { newFilePath });
                    await Task.Delay(1);
                    AppCore.ViewModelBase.RootDocument.AddDocument(file.FileName, true);

                    //this.GoToNode(newFilePath);
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnAddNewPvfFile");
            }
        }

        /// <summary>
        /// 新建文件夹
        /// </summary>
        [Command]
        public void OnAddNewFolder(KeyValuePair<string, PvfTreeFileBase> row)
        {
            KeyValuePair<string, PvfTreeFileBase>? source = null;
            if (row.Value.IsFile)
            {
                if (row.Value.Level == 0)
                {
                    //在根目录新建文件夹
                    //source设定为空则表示在根节点新建
                }
                else
                {
                    //获取父节点 然后在父节点内新建文件夹
                    var node = this.Service.ContentToNode(row);
                    source = this.ToRow(node.ParentNode.Content);
                }
            }
            else
            {
                source = row;
            }
            ViewAddNewFolder win = new ViewAddNewFolder(source) { Owner = App.Current.MainWindow, WindowStartupLocation = WindowStartupLocation.CenterOwner };
            win.Show();
        }

        [Command]
        public void OnCopyFiles(int type)
        {
            switch (type)
            {
                case 0://剪切
                    ShearFiles();
                    break;

                case 1://复制
                    CopyFiles();
                    break;

                case 2://粘贴
                    PastFilese();
                    break;
            }
        }

        /// <summary>
        /// 选中文件添加到查找视图
        /// </summary>
        [Command]
        public async void OnSelectedItemsAddToSearchResultPanel()
        {
            try
            {
                if (this.IsSelectedNodes)
                {
                    var files = this.GetSelectedFilePaths(GetTreeType.File);
                    AppCore.ViewModelBase.SearchResultViewModel.SearchReusltData[AppCore.ViewModelBase.SearchResultViewModel.SelectedItem].FileList.AddRange(files);
                    await AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(files));
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnSelectedItemsAddToSearchResultPanel");
            }
        }

        //打开lst管理器
        [Command]
        public void OnOpenLstTools()
        {
            try
            {
                if (this.SelectedNode == null)
                {
                    return;
                }
                var filePath = this.SelectedNode.FullPath;

                KeyValuePair<string, string>? selecteditem = null;
                foreach (var item in AppCore.ViewModelBase.PVF.ListFileTable.LstFilePaths)
                {
                    if (item.Value == filePath)
                    {
                        selecteditem = item;
                        break;
                    }
                }

                new WinLstTools(selecteditem)
                {
                    Owner = AppSetting.Instance.ChildWindowAttachmentMainWindow ? App.Current.MainWindow : null,
                    WindowStartupLocation = AppSetting.Instance.ChildWindowAttachmentMainWindow ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
                }.Show();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.OnOpenLstTools");
            }
        }

        [Command]
        public void OnOpenViewFileAttributes()
        {
            if (this.SelectedNode == null)
            {
                return;
            }
            new WinPvfFileAttributes(this.SelectedNode)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            }.Show();
        }

        /// <summary>
        /// 剪切文件
        /// </summary>
        private async void ShearFiles()
        {
            if (!this.IsSelectedNodes)
            {
                return;
            }
            try
            {
                await TreeFileCopyHelper.Instance.ClearOlCutStatus();
                var loading = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_Cutting"), App.Current.MainWindow);
                loading.Show();
                await TreeFileCopyHelper.Instance.Add(SelectedNodesBindBase, TreeFileCopyStatus.剪切, this.TreeType);
                loading.Close();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.ShearFiles");
            }
        }

        /// <summary>
        /// 复制文件
        /// </summary>
        private async void CopyFiles()
        {
            if (!this.IsSelectedNodes)
            {
                return;
            }
            try
            {
                await TreeFileCopyHelper.Instance.ClearOlCutStatus();
                var loading = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_Copying"), App.Current.MainWindow);
                loading.Show();
                await TreeFileCopyHelper.Instance.Add(SelectedNodesBindBase, TreeFileCopyStatus.复制, this.TreeType);
                loading.Close();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.CopyFiles");
            }
        }

        private void PastFilese()
        {
            try
            {
                string? rootPath;
                //获取根目录
                if (this.SelectedNode == null)
                {
                    return;
                }

                if (this.SelectedNode.IsFile)
                {
                    if (SelectedNode.Level == 0)//是根节点 则直接使用跟节点集合
                    {
                        rootPath = null;
                    }
                    else
                    {
                        //获取付节点 的子目录
                        var parRow = GetParentNodeContent(this.SelectedNodeBindgBase.Value);
                        if (parRow == null)
                        {
                            AppCore.Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_CurrentNodeHasNoParent"));
                            return;
                        }
                        rootPath = parRow.Value.Value.FullPath;
                    }
                }
                else
                {
                    rootPath = this.SelectedNode.FullPath;
                }
                //目标路径
                TreeFileCopyHelper.Instance.OnPaste(rootPath);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.PastFilese");
            }
        }

        #region 查找第一个或默认节点

        #endregion 查找第一个或默认节点

        /// <summary>
        /// 转到第一个或默认节点
        /// </summary>
        public void GoToFirstOrDefault()
        {
            if (this.TreeGroupData.Trees != null && this.TreeGroupData.Trees.Any())
            {
                var node = this.Service.FirstOrDefaultNode();
                if (node != null)
                {
                    GoToNode(this.ToRow(node.Content));
                }
            }
        }

        public void GoToNode(string filePath, bool showError = true)
        {
            try
            {
                if (filePath == null) return;
                var source = this.TreeGroupData.ShowSearchResulTrees ? this.TreeGroupData._SearchResultTrees : this.TreeGroupData._Trees;
                var rowData = this.TreeGroupData.FilePathGetTreeNode(filePath, source);
                if (rowData == null)
                {
                    //if (showError)
                    //{
                    //    AppCore.ShowMsg("该节点不存在：" + filePath, true);
                    //}
                    return;
                }
                GoToNode(rowData);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.GoToNode");
            }
        }

        public KeyValuePair<string, PvfTreeFileBase>? GetParentNodeContent(KeyValuePair<string, PvfTreeFileBase> nowRow)
        {
            var node = this.Service.ContentToNode(nowRow).ParentNode;
            if (node == null)
            {
                return null;
            }
            return (KeyValuePair<string, PvfTreeFileBase>)node.Content;
        }

        public delegate void SetFocuNode(TreeListNode node);

        /// <summary>
        /// 定位指定节点
        /// </summary>
        /// <param name="row"></param>
        public void GoToNode(KeyValuePair<string, PvfTreeFileBase>? row)
        {
            if (row == null) return;

            App.Current.Dispatcher.BeginInvoke(new Action(async () =>
            {
                var node = this.Service.ContentToNode(row.Value);
                this.SelectedNodesBindBase = null;
                this.SelectedNodesBindBase = new ObservableCollection<KeyValuePair<string, PvfTreeFileBase>>();
                if (node == null)
                {
                    ExpandedNode(row.Value.Value.FullPath);
                    node = this.Service.ContentToNode(row.Value);
                }
                //注 所没有展开子节点则无法给予焦点 所以需要先展开

                //务必先执行UI
                this.Service.SetFocusableNode(node);
                this.SelectedNodeBindgBase = row;
                this.SelectedNodesBindBase.Add(row.Value);
            }));
        }

        /// <summary>
        /// 展开指定节点
        /// </summary>
        /// <param name="filePath"></param>
        private void ExpandedNode(string filePath)
        {
            List<KeyValuePair<string, PvfTreeFileBase>> pathArr = new();
            var arr = filePath.Split('/');
            string fileName = null;
            for (int i = 0; i < arr.Length; i++)
            {
                if (i == 0)
                {
                    fileName = arr[i];
                }
                else
                {
                    fileName += "/" + arr[i];
                }
                var content = this.TreeGroupData.FilePathGetTreeNode(fileName);
                if (content != null)
                {
                    pathArr.Add(content.Value);
                }
            }

            foreach (var item in pathArr)
            {
                if (!item.Value.IsFile)
                {
                    var node = this.Service.ContentToNode(item);
                    if (node != null)
                    {
                        node.IsExpanded = true;
                        //node.IsChecked = true;
                    }
                }
            }
        }

        /// <summary>
        /// 触发拖放文件通知
        /// </summary>
        /// <param name="files"></param>
        public void OnEventDropFile(IEnumerable<string> files)
        {
            switch (this.TreeType)
            {
                case TreeViewType.FileList:
                    if (files != null && System.IO.Path.GetExtension(files.ToList()[0]).ToLower() == ".pvf")
                    {
                        AppCore.ViewModelBase.BarsVm.OnOpenPvfFile(files.ToList()[0]);
                    }
                    break;

                case TreeViewType.SearchResult:
                    break;

                default:
                    EventDropFile?.Invoke(files);
                    break;
            }
        }

        #region 滚动条自定义注释

        /// <summary>
        /// 滚动条自定义注释
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void TreeListView_ScrollBarCustomRowAnnotation(object sender, ScrollBarCustomRowAnnotationEventArgs e)
        {
            if (ForbidVerticalScrollBarAnnotation) return;

            switch (this.TreeType)
            {
                case TreeViewType.PvfDiffLeft:
                case TreeViewType.PvfDiffRight:
                    DiffScrollBarCustomRowAnnotation(e);
                    break;
            }
        }

        /// <summary>
        /// 禁用垂直滚动条注释
        /// </summary>
        public bool ForbidVerticalScrollBarAnnotation
        {
            get { return GetProperty(() => ForbidVerticalScrollBarAnnotation); }
            set { SetProperty(() => ForbidVerticalScrollBarAnnotation, value); }
        }

        /// <summary>
        /// 差异比较器 滚动条自定义注释
        /// </summary>
        private void DiffScrollBarCustomRowAnnotation(ScrollBarCustomRowAnnotationEventArgs e)
        {
            try
            {
                var row = (KeyValuePair<string, PvfTreeFileBase>)e.Row;
                var value = (PvfTreeFileDiff)row.Value;
                if (value.Diffs != null && value.Diffs.Count > 0)
                {
                    SolidColorBrush brush;
                    DevExpress.Xpf.Grid.ScrollBarAnnotationAlignment scrollBarAnnotationAlignment = DevExpress.Xpf.Grid.ScrollBarAnnotationAlignment.Left;
                    if (value.Diffs.Contains(Models.Pvf.PvfFileDiffModels.Enums.PvfFileDiffType.FilePath))
                    {
                        brush = (SolidColorBrush)App.Current.TryFindResource("TreeDiffScrollBarCustomRowAnnotationBrush");

                        scrollBarAnnotationAlignment = ScrollBarAnnotationAlignment.Right;
                    }
                    else
                    {
                        brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#b9d7ac"));
                    }

                    e.ScrollBarAnnotationInfo = new DevExpress.Xpf.Grid.ScrollBarAnnotationInfo()
                    {
                        Alignment = scrollBarAnnotationAlignment,
                        Brush = brush,
                        MinHeight = 0.5,
                        Width = 6,
                    };
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfTreeViewModel.DiffScrollBarCustomRowAnnotation");
            }
        }

        #endregion 滚动条自定义注释

        /// <summary>
        /// 展开时刷新 滚动条注释
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void NodeExpanded(object sender, TreeListNodeEventArgs e)
        {
            return;
            var treeListView = sender as TreeListView;
            if (treeListView == null)
            {
                return;
            }
            //这太耗费性能
  ((ITableView)treeListView).ScrollBarAnnotationsManager.ScrollBarAnnotationGeneration();
        }

        #region 文件资源管理器 搜索功能

        /// <summary>
        /// 文件资源管理器搜索关键字
        /// </summary>
        public string SearchKeyword
        {
            get { return GetProperty(() => SearchKeyword); }
            set { SetProperty(() => SearchKeyword, value, SearchkeywordChanged); }
        }

        /// <summary>
        /// 文件资源管理器是否可见 若不可见 需清空搜索结果
        /// </summary>
        public bool SearchPanelVisibility
        {
            get { return GetProperty(() => SearchPanelVisibility); }
            set { SetProperty(() => SearchPanelVisibility, value, SearchPanelVisibilityChanged); }
        }

        private void SearchPanelVisibilityChanged()
        {
            if (!this.SearchPanelVisibility)
            {
                this.TreeGroupData.ClearSearchResult();
            }
        }

        /// <summary>
        /// 搜索类型枚举集合
        /// </summary>
        public List<TreeFileListSearchType> SearchTreeTypes
        {
            get
            {
                return Utools.EnumberHelper.EnumToEnumList<TreeFileListSearchType>();
            }
        }

        /// <summary>
        /// 文件资源管理器搜索关键字已更改事件
        /// </summary>
        private void SearchkeywordChanged()
        {
            if (this.TreeGroupData != null)
            {
                if (string.IsNullOrEmpty(this.SearchKeyword))
                {
                    this.TreeGroupData.ClearSearchResult();
                }
                else
                {
                    this.TreeGroupData._SearchResultTrees = null;
                    this.TreeGroupData.ShowSearchResulTrees = false;
                    this.TreeGroupData.DoNotify(nameof(this.TreeGroupData.Trees));
                }
            }
        }

        /// <summary>
        /// 搜索树
        /// </summary>
        [Command]
        public void OnSearchTreeFileList()
        {
            SearchTreeFileList();
        }

        private async void SearchTreeFileList()
        {
            string keyWord = this.SearchKeyword;
            if (string.IsNullOrEmpty(keyWord))
            {
                return;
            }

            this.TreeGroupData.Loading = true;
            TreeGroupData._SearchResultTrees = null;
            TreeGroupData._SearchResultTrees = new ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>();
            var result = await Task.Run(() => this.TreeGroupData.SearchFileList(keyWord));

            this.TreeGroupData.Loading = false;
            if (result > 0)
            {
                this.GoToFirstOrDefault();
            }
        }

        [Command]
        public void ClearSearchKeyword()
        {
            this.SearchKeyword = string.Empty;
        }

        [Command]
        public void OnShowSearchPanel(bool vis)
        {
            this.SearchPanelVisibility = !this.SearchPanelVisibility;

            this.SearchPanelVisibility = vis;
        }

        #endregion 文件资源管理器 搜索功能

        /// <summary>
        /// WEBAPI导入文件
        /// </summary>
        public async Task<bool> WebApiImportFile(System.IO.Stream stream, string filePath)
        {
            filePath = filePath.ToLower();
            var pvf = AppCore.ViewModelBase.PVF;

            if (pvf.FileAny(filePath))
            {
                return pvf.ImportUpdateFile(pvf.GetFile(filePath), stream, filePath, true, true, false);
            }
            else
            {
                PvfFile file = new PvfFile(filePath);
                if (pvf.ImportNewFile(filePath, stream, true, true, false))
                {
                    await App.Current.Dispatcher.Invoke(async () =>
                        {
                            await this.TreeGroupData.CreateTrees(new PooledList<string>() { filePath });
                        });
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 批量导入文件 返回未成功导入的文件集合
        /// </summary>
        /// <param name="resList"></param>
        /// <returns></returns>
        public async Task<ResultData<IEnumerable<string>>> WebApiImportFiles(IEnumerable<ImportFileRes> fileDataList)
        {
            ResultData<IEnumerable<string>> result = new();
            var pvf = AppCore.ViewModelBase.PVF;
            try
            {
                List<string> errorList = new List<string>();
                if (!pvf.PvfIsOpen)
                {
                    result.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_PleaseLoadPvfPackFirst");
                    return result;
                }
                if (fileDataList == null || !fileDataList.Any())
                {
                    result.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_ImportListCannotBeEmpty");
                    return result;
                }
                List<string> createTreeFileList = new List<string>();
                foreach (var item in fileDataList)
                {
                    var stream = Utools.BytesHelper.StringToStream(item.FileContent);
                    if (pvf.FileAny(item.FilePath))
                    {
                        if (!pvf.ImportUpdateFile(pvf.GetFile(item.FilePath), stream, item.FilePath, true, true, false))
                        {
                            errorList.Add(item.FilePath);
                        }
                    }
                    else
                    {
                        if (pvf.ImportNewFile(item.FilePath, stream, true, true, false))
                        {
                            createTreeFileList.Add(item.FilePath);
                        }
                        else
                        {
                            errorList.Add(item.FilePath);
                        }
                    }
                }
                result.Data = errorList;
                if (createTreeFileList.Count > 0)
                {
                    await App.Current.Dispatcher.Invoke(async () =>
                    {
                        await this.TreeGroupData.CreateTrees(new PooledList<string>(createTreeFileList));
                    });
                }
            }
            catch (Exception ex)
            {
                result.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BatchImportError"), ex.Message);
            }
            return result;
        }

        private KeyValuePair<string, PvfTreeFileBase>? ToRow(object obj)
        {
            if (obj == null)
            {
                return null;
            }
            return (KeyValuePair<string, PvfTreeFileBase>)(obj);
        }

        #region 拖拽

        public async void TreeList_Drop(object sender, DragEventArgs e)
        {
            var fileData = e.Data.GetData(DataFormats.FileDrop);
            if (fileData != null)
            {
                var arr = ((string[])e.Data.GetData(DataFormats.FileDrop));
                //PvfTreeViewModel vm = (PvfTreeViewModel)this.DataContext;
                this.OnEventDropFile(arr);
            }
            else
            {
                var dropData = (string)e.Data.GetData(typeof(string));
                if (dropData != null && dropData == TreeListDropGroup.DropKey && TreeListDropGroup.Instance.Source != this.TreeType)
                {
                    switch (this.TreeType)
                    {
                        //case TreeViewType.FileList:
                        case TreeViewType.SearchResult:
                        case TreeViewType.ExtractFiles:
                        case TreeViewType.BatchOperation:
                            if (TreeListDropGroup.Instance.Source != this.TreeType)
                            {
                                var fileList = TreeListDropGroup.Instance.GetFilePaths();
                                TreeListDropGroup.Instance.Success = true;

                                await this.TreeGroupData.CreateTrees(fileList.ToPooledList());
                                fileList.Dispose();
                            }
                            break;
                    }
                }
            }
        }

        public void TreeListView_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //return;
            //if (this.SelectedNode!= null)
            //{
            //    AppCore.Logger.Error(SelectedNode.FileName);
            //}
            var dragSource = (TreeListView)sender;
            if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                TreeListDropGroup.Instance.SourceViewModel = this;
                TreeListDropGroup.Instance.Source = TreeType;
                TreeListDropGroup.Instance.Items = SelectedNodesBindBase;

                //使用字符串投放是为了方便文本编辑器！
                //DragDrop.AddDragOverHandler(dragSource, ellipse_DragOver);
                //DragDrop.AddDropHandler(dragSource, ellipse_DragOver);
                var re = DragDrop.DoDragDrop(dragSource, TreeListDropGroup.DropKey, DragDropEffects.Copy);

                //解决因拖拽问题无法正常选择
                //判断是否拖拽成功 如果否则处理选中
                if (!TreeListDropGroup.Instance.Success && this.SelectedNode != null)
                {
                    var node = this.Service.ContentToNode(this.SelectedNodeBindgBase);
                    if (node != null)
                    {
                        //node.IsChecked = !node.IsChecked;
                        if (!SelectedNodesBindBase.Contains(this.SelectedNodeBindgBase.Value))
                        {
                            this.SelectedNodesBindBase.Add(this.SelectedNodeBindgBase.Value);
                        }
                        else
                        {
                            this.SelectedNodesBindBase.Remove(this.SelectedNodeBindgBase.Value);
                        }
                    }
                }
                TreeListDropGroup.Clear();
                //AppCore.Logger.Error("dropOver");
                //AppCore.Logger.Error(re.ToString());
            }
            else if ((Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
            {
                //暂未实现
                //string[] paths = new string[] { "J:\\360MoveData\\Users\\Administrator\\Desktop\\新建文件夹\\新建 文本文档 (3).txt" };

                //var data = new DataObject(DataFormats.FileDrop, paths);
                //var s = DragDrop.DoDragDrop(dragSource, data,
                //                      DragDropEffects.Copy);
                ////如果投放成功 我怎么才能拿到投放目标的路径？

                //AppCore.Logger.Error(s.ToString());
                //var rr = data.GetData(DataFormats.FileDrop);

                //AppCore.Logger.Error(Utools.ObjectConversion.ToJson(rr));
            }
        }

        /// <summary>
        /// 鼠标键向上
        /// </summary>
        public void TreeListView_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            //if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            //{
            //    //解决因拖拽问题无法正常选择
            //    if (this.SelectedNode != null)
            //    {
            //        var node = this.ContentToNode(this.SelectedNodeBindgBase);
            //        if (node != null)
            //        {
            //            node.IsChecked = !node.IsChecked;
            //        }
            //    }
            //}
        }

        private void columnKey_MouseDown(object sender, MouseButtonEventArgs e)
        {
        }

        #endregion 拖拽

        #region 生成

        /// <summary>
        /// 生成商城礼包
        /// </summary>
        [Command]
        public void OnCreateShopPackage()
        {
            var files = this.GetSelectedFilePaths(GetTreeType.File);
            if (files == null || !files.Any()) return;

            CreateShopItem createShopItem = new CreateShopItem(files.ToList())
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            createShopItem.Show();
        }

        #endregion 生成

        /// <summary>
        /// 转到文档
        /// </summary>
        /// <param name="filePath"></param>
        [Command]
        public void OnGoToDocument(string filePath)
        {
            if (AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                AppCore.ViewModelBase.RootDocument.AddDocument(filePath, true);
            }
            else
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseLoadPvfPackFirst"));
            }
        }

        [Command]
        public void CustomColumnSort(NodeSortArgs args)
        {
            //args.FirstValue
            //var s = args;
            //if (args.FieldName == "Day")
            //{
            //    int dayIndex1 = GetDayIndex(args.FirstValue);
            //    int dayIndex2 = GetDayIndex(args.SecondValue);
            //    args.Result = dayIndex1.CompareTo(dayIndex2);
            //}
        }

        [Command]
        public async void OnSendPostal()
        {
            if (!this.IsSelectedNodes)
            {
                AppCore.ShowMsg("请先选中要发送的物品");
                return;
            }

            var source = GetSendPostalSource();
            if (source.IsError)
            {
                AppCore.ShowMsg(source.Msg); return;
            }
            await Task.Run(async () =>
              {
                  var service = new DnfSqlService(AppSetting.Instance.GameOptions.GameServerOptions.GetDb());
                  var characList = await service.FindCharac(new FindUserDto()
                  {
                      FindUserType = FindUserType.OnLineCharac,
                  });
                  if (characList == null || characList.Count == 0)
                  {
                      AppCore.ShowMsg("没有在线角色无法发送");

                      return;
                  }
                  var result = await service.SendPostal(characList, source.Data, AppSetting.Instance.GMToolOptions.PostalSendTitle, AppSetting.Instance.GMToolOptions.PostalSendText);
                  AppCore.Logger.Warning("邮件发送回调：" + result.Data);
              });
        }

        private ResultData<List<PostalSendRes>> GetSendPostalSource()
        {
            ResultData<List<PostalSendRes>> re = new();
            var source = this.SelectedNodesBindBase
                 .Where(it => it.Value.File != null)
                 .Where(it => it.Value.File.ItemCode != null)
                 .Where(it => it.Value.File.FileType == PvfFileType.equ || it.Value.File.FileType == PvfFileType.stk).Select(it => it.Value.File);
            if (source == null)
            {
                re.Msg = "没有可以发送到游戏邮件的物品";
                return re;
            }
            var pvf = AppCore.ViewModelBase.PVF;
            List<PostalSendRes> resItems = new List<PostalSendRes>();
            foreach (var item in source)
            {
                var res = new PostalSendRes()
                {
                    item_id = item.ItemCode.Value,
                    IsEqu = item.FileType == PvfFileType.equ,
                    ItemName = pvf.GetItemName(item),
                    add_info = 1
                };

                SetPostalType(res, item, pvf);
                resItems.Add(res);
            }
            if (resItems.Count == 0)
            {
                re.Msg = "没有可以发送到游戏邮件的物品";
                return re;
            }
            re.Data = resItems;
            return re;
        }

        private void SetPostalType(PostalSendRes postal, PvfFile file, PvfGroup pvf)
        {
            if (postal.IsEqu != null && postal.IsEqu.Value)
            {
                switch (file.GetEquType(pvf))
                {
                    case Models.Pvf.Enums.EquTypeDefault.Default:
                        postal.PostalType = PostalType.普通邮件;
                        break;

                    case Models.Pvf.Enums.EquTypeDefault.Avatar:
                        postal.PostalType = PostalType.时装邮件;
                        break;

                    case Models.Pvf.Enums.EquTypeDefault.Pet:
                    case Models.Pvf.Enums.EquTypeDefault.PetEqu:
                        postal.PostalType = PostalType.宠物;
                        break;

                    case Models.Pvf.Enums.EquTypeDefault.PetEgg:
                        postal.PostalType = PostalType.宠物蛋;
                        break;
                }
            }
            postal.Init();
        }
    }
}