using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;

using Microsoft.WindowsAPICodePack.Dialogs;
using PvfCode.Models.Pvf.PvfFileDiffModels.Enums;
using PvfCode.ViewModels.Diff;
using PvfCode.ViewModels.DocumentFolder;
using PvfCode.ViewModels.DocumentFolder.Enums;
using PvfCode.ViewModels.PvfDiffTool.Enums;
using PvfCode.Views;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using Utools;

namespace PvfCode.ViewModels.PvfDiffTool
{
    /// <summary>
    ///PVF差异比较器 ViewModel
    /// </summary>
    public class PvfDiffToolViewModel : DocumentBase
    {
        /// <summary>
        /// 工作中能
        /// </summary>
        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 当前被比较的PVF
        /// </summary>
        public PvfGroup Pvf { get; set; }

        public PvfTreeViewModel TreeViewModelLeft { get; set; }
        public PvfTreeViewModel TreeViewModelRight { get; set; }

        /// <summary>
        /// 选择同步
        /// </summary>
        public bool SelectedSynchronization
        {
            get { return GetProperty(() => SelectedSynchronization); }
            set { SetProperty(() => SelectedSynchronization, value); }
        }

        /// <summary>
        /// 禁用垂直滚动条高亮
        /// </summary>
        public bool ForbidVerticalScrollBarAnnotation
        {
            get { return GetProperty(() => ForbidVerticalScrollBarAnnotation); }
            set { SetProperty(() => ForbidVerticalScrollBarAnnotation, value, ForbidVerticalScrollBarAnnotationChanged); }
        }

        private void ForbidVerticalScrollBarAnnotationChanged()
        {
            TreeViewModelLeft.ForbidVerticalScrollBarAnnotation = ForbidVerticalScrollBarAnnotation;
            TreeViewModelRight.ForbidVerticalScrollBarAnnotation = ForbidVerticalScrollBarAnnotation;
        }

        /// <summary>
        /// 差异比较器显示模式
        /// </summary>
        public PvfDiffTreeShowFilesType PvfDiffTreeShowFilesType
        {
            get { return GetProperty(() => PvfDiffTreeShowFilesType); }
            set { SetProperty(() => PvfDiffTreeShowFilesType, value, PvfDiffTreeShowFilesTypeSelectedChanged); }
        }

        private async void PvfDiffTreeShowFilesTypeSelectedChanged()
        {
            this.IsLoading = true;
            var win = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_Loading"), App.Current.MainWindow);
            win.Show();
            await this.RefTreeList();
            win.Close();
            this.IsLoading = false;
        }

        public List<PvfDiffTreeShowFilesType> PvfDiffTreeShowFilesTypeslist { get; set; }

        /// <summary>
        /// 左侧差异数量 差异数仅显示当前位置的文件资源管理器内的
        /// </summary>
        public int LeftDiffCount
        {
            get { return GetProperty(() => LeftDiffCount); }
            set { SetProperty(() => LeftDiffCount, value); }
        }

        /// <summary>
        /// 右侧差异数量 差异数仅显示当前位置的文件资源管理器内的
        /// </summary>
        public int RightDiffCount
        {
            get { return GetProperty(() => RightDiffCount); }
            set { SetProperty(() => RightDiffCount, value); }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PvfDiffToolViewModel() : base(AppSetting.Instance.GetIlogger()?.GetStr("DocumentName_PvfDiff"))
        {
            this.DocumentType = PvfFileDocumentType.PVF差异比较器;
            Pvf = new PvfGroup();
            TreeViewModelLeft = new PvfTreeViewModel(TreeFolder.TreeViewType.PvfDiffLeft);
            TreeViewModelLeft.SelectedRowChangedEvent += TreeViewModelLeft_SelectedRowChangedEvent;
            TreeViewModelLeft.EventNodeDoubleClick += TreeViewModelLeft_EventNodeDoubleClick;
            TreeViewModelLeft.EventDiffExtractSelected += TreeViewModelLeft_EventDiffExtractSelected;
            TreeViewModelRight = new PvfTreeViewModel(TreeFolder.TreeViewType.PvfDiffRight);
            TreeViewModelRight.EventNodeDoubleClick += TreeViewModelRight_EventNodeDoubleClick;
            TreeViewModelRight.SelectedRowChangedEvent += TreeViewModelRight_SelectedRowChangedEvent;
            TreeViewModelRight.EventDiffExtractSelected += TreeViewModelLeft_EventDiffExtractSelected;

            this.PvfDiffTreeShowFilesType = PvfDiffTreeShowFilesType.所有文件;
            PvfDiffTreeShowFilesTypeslist = new List<PvfDiffTreeShowFilesType>();

            foreach (var item in Utools.EnumberHelper.EnumToList<PvfDiffTreeShowFilesType>())
            {
                PvfDiffTreeShowFilesTypeslist.Add((PvfDiffTreeShowFilesType)item.EnumValue);
            }
            AppCore.Logger.Warning(AppSetting.Instance.GetIlogger()?.GetStr("PvfDiff_ToolTip1"));
            AppCore.Logger.Warning(AppSetting.Instance.GetIlogger()?.GetStr("PvfDiff_ToolTip2"));
            AppCore.Logger.Warning(AppSetting.Instance.GetIlogger()?.GetStr("PvfDiff_ToolTip3"));
        }

        /// <summary>
        /// 请求提取
        /// </summary>
        /// <param name="treeViewType"></param>
        /// <param name="fileList"></param>
        private void TreeViewModelLeft_EventDiffExtractSelected(TreeFolder.TreeViewType treeViewType, IEnumerable<string> fileList)
        {
            //拿到提取目标PVF
            var pvf = treeViewType == TreeFolder.TreeViewType.PvfDiffLeft ? AppCore.ViewModelBase.PVF : this.Pvf;
            //载入提取页面
            ViewExtractFiles win = new ViewExtractFiles(pvf, fileList)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        /// <summary>
        /// 右侧文件资源管理器被双击
        /// </summary>
        /// <param name="row"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void TreeViewModelRight_EventNodeDoubleClick(KeyValuePair<string, PvfTreeFileBase> row)
        {
            if (!row.Value.IsFile)
            {
                return;
            }
            //查找左侧是否有一样的文件
            DiffSource leftSource = null;
            if (AppCore.ViewModelBase.PVF.FileAny(row.Value.FullPath))
            {
                leftSource = new DiffSource(AppCore.ViewModelBase.PVF, row.Value.FullPath);
            }
            DiffSource rightSource = new DiffSource(this.Pvf, row.Value.FullPath);
            AppCore.ViewModelBase.BarsVm.OpenDiffWindow(leftSource, rightSource);
        }

        //左侧文件资源管理器被双击
        private void TreeViewModelLeft_EventNodeDoubleClick(KeyValuePair<string, PvfTreeFileBase> row)
        {
            if (!row.Value.IsFile)
            {
                return;
            }
            //查找右侧是否有一样的文件
            DiffSource rightSource = null;
            if (Pvf.FileAny(row.Value.FullPath))
            {
                rightSource = new DiffSource(Pvf, row.Value.FullPath);
            }
            DiffSource leftSource = new DiffSource(AppCore.ViewModelBase.PVF, row.Value.FullPath);
            AppCore.ViewModelBase.BarsVm.OpenDiffWindow(leftSource, rightSource);
        }

        /// <summary>
        /// 左侧文件资源管理器 焦点行被更改事件
        /// </summary>
        /// <param name="selectedRow"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void TreeViewModelLeft_SelectedRowChangedEvent(KeyValuePair<string, PvfTreeFileBase> selectedRow)
        {
            if (!SelectedSynchronization)
            {
                return;
            }
            //查找右侧树是否有一样的文件 如果有则选中
            if (this.TreeViewModelRight.TreeGroupData.Any(selectedRow.Value.FullPath))
            {
                TreeViewModelRight.GoToNode(selectedRow.Value.FullPath, false);
            }
        }

        /// <summary>
        /// 右侧文件资源管理器 焦点行被更改事件
        /// </summary>
        /// <param name="selectedRow"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void TreeViewModelRight_SelectedRowChangedEvent(KeyValuePair<string, PvfTreeFileBase> selectedRow)
        {
            if (!SelectedSynchronization)
            {
                return;
            }
            //查找左侧树是否有一样的文件 如果有则选中
            if (this.TreeViewModelLeft.TreeGroupData.Any(selectedRow.Value.FullPath))
            {
                TreeViewModelLeft.GoToNode(selectedRow.Value.FullPath, false);
            }
        }

        [Command]
        public async void OnOpenPvf(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
                {
                    Title = AppSetting.Instance.GetIlogger().GetStr("OpenPvfPackDialog_Title"),
                    IsFolderPicker = false,
                    Multiselect = false,
                    AllowPropertyEditing = true,
                    EnsurePathExists = true,
                    EnsureValidNames = true,
                };

                dialog.Filters.Add(new CommonFileDialogFilter(AppSetting.Instance.GetIlogger()?.GetStr("SavePvfPackFileDialogFilterName"), ".pvf"));

                if (dialog.ShowDialog() == Microsoft.WindowsAPICodePack.Dialogs.CommonFileDialogResult.Ok)
                {
                    filePath = dialog.FileName;
                }
                else
                {
                    return;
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
            var dlg = new Views.Dialogs.DialogSelectPvfVersion(currentVersionName);
            dlg.Owner = App.Current.MainWindow;
            if (dlg.ShowDialog() != true)
            {
                return;
            }
            bool loadAllFiles = dlg.LoadAllFiles;
            if (Enum.TryParse<PvfCode.Models.Pvf.Enums.PvfVersionType>(dlg.SelectedVersionName, out var selectedVersion))
            {
                this.Pvf.VersionType = selectedVersion;
            }
            if (!await Task.Run(() => this.Pvf.OpenPvfPack(filePath, AppCore.ViewModelBase.MainProgress, loadAllFiles)))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotOpenPvfPack"), true);
            }
            else
            {
                this.Pvf.PvfIsOpen = true;
            }
        }

        /// <summary>
        /// 开始差异比较命令
        /// </summary>
        [Command]
        public async void OnStartPvfDiff()
        {
            if (!AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseLoadGlobalPvfPackFirst")); return;
            }
            var win = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_PvfDiffing"), App.Current.MainWindow);
            win.Show();
            await Task.Run(StartPvfDiff);
            await RefTreeList();
            win.Close();
            //leftFileList.Except
        }

        /// <summary>
        /// 刷新树
        /// </summary>
        private async Task RefTreeList()
        {
            if (!this.Pvf.PvfIsOpen) return;
            this.TreeViewModelLeft.Clear();
            this.TreeViewModelRight.Clear();
            IDictionary<string, List<PvfFileDiffType>?> treeFilesLeft = null;
            IDictionary<string, List<PvfFileDiffType>?> treeFilesRight = null;
            await Task.Run(() =>
            {
                treeFilesLeft = CombineFileList(true);
                treeFilesRight = CombineFileList(false);
                TreeViewModelLeft.ForbidVerticalScrollBarAnnotation = this.LeftDiffCount > 20000;
                TreeViewModelRight.ForbidVerticalScrollBarAnnotation = this.RightDiffCount > 20000;
            });

            await this.TreeViewModelLeft.TreeGroupData.DiffCreateTrees(treeFilesLeft, TreeFolder.TreeViewType.PvfDiffLeft);
            await this.TreeViewModelRight.TreeGroupData.DiffCreateTrees(treeFilesRight, TreeFolder.TreeViewType.PvfDiffRight);
        }

        /// <summary>
        /// 左侧路径差异
        /// </summary>
        private Dictionary<string, List<PvfFileDiffType>?>? LeftDiffFileList { get; set; }

        /// <summary>
        /// 右侧路径差异
        /// </summary>
        private Dictionary<string, List<PvfFileDiffType>?>? RightDiffFileList { get; set; }

        /// <summary>
        /// 文件内容差异的列表
        /// </summary>
        private ConcurrentDictionary<string, List<PvfFileDiffType>?>? FileContentDiffFileList { get; set; }

        /// <summary>
        /// 开始比较
        /// </summary>
        /// <returns></returns>
        private Task StartPvfDiff()
        {
            IsLoading = true;
            LeftDiffFileList = new();
            RightDiffFileList = new();
            FileContentDiffFileList = new();
            var leftFileList = AppCore.ViewModelBase.PVF.FileList.Keys.DefaultIfEmpty();

            var rightFileList = this.Pvf.FileList.Keys;
            var intersectFiles = leftFileList.Intersect(rightFileList); //取得两个pvf共同拥有的文件

            #region 文件差异

            var leftFileListDiff = leftFileList.Except(intersectFiles);
            var rightFileListDiff = rightFileList.Except(intersectFiles);

            foreach (var item in leftFileListDiff.ToHashSet())
            {
                LeftDiffFileList.Add(item, new List<PvfFileDiffType> { PvfFileDiffType.FilePath });
            }
            foreach (var item in rightFileListDiff.ToHashSet())
            {
                RightDiffFileList.Add(item, new List<PvfFileDiffType> { PvfFileDiffType.FilePath });
            }

            #endregion 文件差异

            var leftPvf = AppCore.ViewModelBase.PVF;
            //文件内容 代码差异
            Parallel.ForEach(intersectFiles.ToHashSet(), item =>
            {
                if (leftPvf.FileContentDiff(leftPvf.FileList[item], this.Pvf, this.Pvf.FileList[item], out var val))
                {
                    FileContentDiffFileList.TryAdd(item, val);
                }
            });

            IsLoading = false;
            return Task.CompletedTask;
        }

        /// <summary>
        /// 合成文件
        /// </summary>
        private IDictionary<string, List<PvfFileDiffType>?> CombineFileList(bool isLeftTree)
        {
            if (LeftDiffFileList == null)
            {
                return null;
            }
            var allFileList = isLeftTree ? AppCore.ViewModelBase.PVF.FileList.Keys : this.Pvf.FileList.Keys;

            ConcurrentDictionary<string, List<PvfFileDiffType>?> fileList = new();
            //要刷新哪些树
            switch (this.PvfDiffTreeShowFilesType)
            {
                case PvfDiffTreeShowFilesType.路径差异:
                    fileList.AddRange(isLeftTree ? this.LeftDiffFileList : this.RightDiffFileList);
                    if (isLeftTree)
                    {
                        this.LeftDiffCount = fileList.Count;
                    }
                    else
                    {
                        RightDiffCount = fileList.Count; ;
                    }

                    break;

                case PvfDiffTreeShowFilesType.文件内容差异:
                    fileList.AddRange(FileContentDiffFileList);
                    if (isLeftTree)
                    {
                        this.LeftDiffCount = fileList.Count;
                    }
                    else
                    {
                        RightDiffCount = fileList.Count; ;
                    }
                    break;

                case PvfDiffTreeShowFilesType.路径差异和文件差异:
                    fileList.AddRange(isLeftTree ? this.LeftDiffFileList : this.RightDiffFileList);
                    fileList.AddRange(FileContentDiffFileList);
                    if (isLeftTree)
                    {
                        this.LeftDiffCount = fileList.Count;
                    }
                    else
                    {
                        RightDiffCount = fileList.Count; ;
                    }
                    break;

                case PvfDiffTreeShowFilesType.所有文件:
                    fileList.AddRange(isLeftTree ? this.LeftDiffFileList : this.RightDiffFileList);
                    fileList.AddRange(FileContentDiffFileList);
                    if (isLeftTree)
                    {
                        this.LeftDiffCount = fileList.Count;
                    }
                    else
                    {
                        RightDiffCount = fileList.Count; ;
                    }
                    foreach (var item in allFileList)
                    {
                        if (!fileList.ContainsKey(item))
                        {
                            fileList.TryAdd(item, null);
                        }
                    }
                    break;
            }

            return fileList;
        }

        //提取选中文件
        [Command]
        public void OnExtract(bool isLeft)
        {
            //拿到选中的文件
            IEnumerable<string> fileList = isLeft ? this.TreeViewModelLeft.GetSelectedFilePaths(TreeFolder.GetTreeType.File) :
                this.TreeViewModelRight.GetSelectedFilePaths(TreeFolder.GetTreeType.File);
            if (fileList == null || !fileList.Any())
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFileFirst"), true);
                return;
            }
            //拿到提取目标PVF
            var pvf = isLeft ? AppCore.ViewModelBase.PVF : this.Pvf;
            //载入提取页面
            ViewExtractFiles win = new ViewExtractFiles(pvf, fileList)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            win.Show();
        }

        /// <summary>
        /// 重置
        /// </summary>
        [Command]
        public async void Clear(bool showDialog = true)
        {
            IsLoading = true;
            Window win = null;
            if (showDialog)
            {
                win = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_CleaningGarbage"), App.Current.MainWindow);
                win.Show();
            }
            FileContentDiffFileList = null;
            LeftDiffFileList = null;
            RightDiffFileList = null;
            this.Pvf.Clear();
            TreeViewModelLeft.Clear();

            this.TreeViewModelRight.Clear();
            await Task.Run(ClearMemorySilent);
            if (showDialog)
            {
                win?.Close();
            }
            IsLoading = false;
        }

        [Command]
        public void OnGotoFilePath(bool isLeft)
        {
            var source = isLeft ? AppCore.ViewModelBase.PVF : this.Pvf;
            if (source != null && source.PvfIsOpen)
            {
                Utools.FileHelper.OpenFolderAndSelectFile(source.PvfPackFilePath);
            }
        }

        //保存封包
        [Command]
        public async void SavePvfPack(bool isLeft)
        {
            var source = isLeft ? AppCore.ViewModelBase.PVF : this.Pvf;
            await SavePvfPack(source.PvfPackFilePath, source);
        }

        private async Task SavePvfPack(string filePath, PvfGroup pvf)
        {
            var result = await Task.Run(() => pvf.SavePvfPack(filePath, false, AppCore.ViewModelBase.MainProgress));
            if (result.IsError)
            {
                AppCore.ShowMsg(result.Msg);
            }
        }

        [Command]
        public async void SaveAsPvfPack(object[] obj)
        {
            bool isLeft = Convert.ToBoolean(obj[1]);

            var filter = $"{AppSetting.Instance.GetIlogger()?.GetStr("SavePvfPackFileDialogFilterName")} (*.pvf)|*.pvf";
            var source = isLeft ? AppCore.ViewModelBase.PVF : this.Pvf;
            Microsoft.Win32.SaveFileDialog openFileDialog = new Microsoft.Win32.SaveFileDialog()
            {
                Filter = filter,
                FileName = System.IO.Path.GetFileName(source.PvfPackFilePath),
                CheckFileExists = false,
            };

            var openResult = openFileDialog.ShowDialog(App.Current.MainWindow);
            if (openResult.HasValue && openResult.Value)
            {
                await this.SavePvfPack(openFileDialog.FileName, source);
            }
        }

        /// <summary>
        /// 清理内存
        /// </summary>
        /// <returns></returns>
        private Task ClearMemorySilent()
        {
            Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess());
            return Task.CompletedTask;
        }

        [Command]//同步时装礼包 宠物 称号的 name
        public void ConverterPvfDiffShowMode()
        {
            var leftPvf = AppCore.ViewModelBase.PVF;
            var stackFiles = leftPvf.GetFiles("stackable");
            List<PvfFile> files = new List<PvfFile>();
            foreach (var fileName in stackFiles)
            {
                var file = leftPvf.GetFile(fileName);
                if (!file.GetStackableType(leftPvf, out var type) || type != Models.Pvf.Enums.Stackable.StackableType.消耗品_点卷礼包_0)
                    continue;
                var itemName = leftPvf.GetItemName(file);
                //判断是否包含汉字
                if (!string.IsNullOrEmpty(itemName) && ContainsChinese(itemName))
                    continue;
                files.Add(file);
            }
            //然后去左侧文件列表匹配是否有相同的
            foreach (var item in files)
            {
                var rightItemName = this.Pvf.GetItemName(item.FileName);
                if (!string.IsNullOrEmpty(rightItemName) && ContainsChinese(rightItemName))
                {
                    //同步到左侧
                    var fileText = leftPvf.GetFileText(item);
                    if (!string.IsNullOrEmpty(fileText))
                    {
                        //判断是否有 [name]如果有 更新 否则 追加
                        if (fileText.Contains("[name]"))
                        {
                            fileText = Regex.Replace(fileText, @"(?<=\[name\]\s*`).*?(?=`)", rightItemName);
                            
                        }
                        else
                        {
                            fileText= fileText.Insert(0, $"[name]\r\n{rightItemName}\r\n");
                        }
                        leftPvf.SaveFileText(item, fileText);
                    }
                }
            }

            //处理时装 宠物 宠物蛋 称号
            var equFilePaths = leftPvf.GetFiles("equipment");
            List<PvfFile> equFiles = new List<PvfFile>();
            foreach (var filePath in equFilePaths)
            {
                var file = leftPvf.GetFile(filePath);
                if (file.GetEquipmentType(leftPvf, out var type))
                {
                    switch (type.Value)
                    {
                        case Models.Pvf.Enums.EquipmentType.称号:
                        case Models.Pvf.Enums.EquipmentType.宠物:
                        case Models.Pvf.Enums.EquipmentType.宠物蛋:
                   

                        case Models.Pvf.Enums.EquipmentType.光环装扮:
                   
                        case Models.Pvf.Enums.EquipmentType.皮肤装扮:
                 
                        case Models.Pvf.Enums.EquipmentType.腰部装扮:
                   
                        case Models.Pvf.Enums.EquipmentType.帽子装扮:
                     
                        case Models.Pvf.Enums.EquipmentType.上衣装扮:
                     
                        case Models.Pvf.Enums.EquipmentType.脸部装扮:
                      
                        case Models.Pvf.Enums.EquipmentType.头部装扮:
                    
                        case Models.Pvf.Enums.EquipmentType.胸部装扮:
                     
                        case Models.Pvf.Enums.EquipmentType.下装装扮:
                      
                        case Models.Pvf.Enums.EquipmentType.鞋装扮:
                            var itemName = leftPvf.GetItemName(file);
                            if (!string.IsNullOrEmpty(itemName) && !ContainsChinese(itemName))
                            {
                                equFiles.Add(file);
                            }
                        
                            break;
             
                    }
                }
            }

            foreach (var file in equFiles)
            {
                var rightItemName = this.Pvf.GetItemName(file.FileName);
                if (!string.IsNullOrEmpty(rightItemName) && ContainsChinese(rightItemName))
                {
                    var fileText = leftPvf.GetFileText(file);
                    if (!string.IsNullOrEmpty(fileText))
                    {
                        //判断是否有 [name]如果有 更新 否则 追加
                        if (fileText.Contains("[name]"))
                        {
                            fileText = Regex.Replace(fileText, @"(?<=\[name\]\s*`).*?(?=`)", rightItemName);
                             leftPvf.SaveFileText(file, fileText);
                        }
                        else
                        {
                            fileText =  fileText.Insert(0, $"[name]\r\n{rightItemName}\r\n");
                        }
                        leftPvf.SaveFileText(file, fileText);
                    }
                }
            }
        }

        private static bool ContainsChinese(string input)
        {
            return Regex.IsMatch(input, @"\p{IsCJKUnifiedIdeographs}");
        }

        public override void Dispose()
        {
            Clear(false);
            TreeViewModelLeft.SelectedRowChangedEvent -= TreeViewModelLeft_SelectedRowChangedEvent;
            TreeViewModelLeft.EventNodeDoubleClick -= TreeViewModelLeft_EventNodeDoubleClick;
            TreeViewModelLeft.EventDiffExtractSelected += TreeViewModelLeft_EventDiffExtractSelected;
            TreeViewModelRight.EventNodeDoubleClick -= TreeViewModelRight_EventNodeDoubleClick;
            TreeViewModelRight.SelectedRowChangedEvent -= TreeViewModelRight_SelectedRowChangedEvent;
            TreeViewModelRight.EventDiffExtractSelected -= TreeViewModelLeft_EventDiffExtractSelected;

            //GC.Collect();
            //GC.WaitForPendingFinalizers();
            //GC.Collect();
        }

        ~PvfDiffToolViewModel()
        {
            Dispose();
        }
    }
}
