using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.Models.BatchOperation;
using PvfCode.Models.BatchOperation.Enums;
using PvfCode.Models.Macro;
using PvfCode.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace PvfCode.Views.BatchOperation
{
    public class BatchOperationViewModel : ViewModelBase
    {
        /// <summary>
        /// 宏 录制状态
        /// </summary>
        public bool RecordingLoading
        {
            get
            {
                return GetProperty(() => RecordingLoading);
            }
            set
            {
                SetProperty(() => RecordingLoading, value);
            }
        }

        public IHighlightingDefinition Highlighting { get; set; }

        public BatchOperationConfig Config { get; set; }
        public PvfTreeViewModel TreeViewModel { get; set; }

        /// <summary>
        /// 批处理源 是选中还是所有
        /// </summary>
        public TreeFilesSourceType FilesSourceType

        {
            get { return GetProperty(() => FilesSourceType); }
            set { SetProperty(() => FilesSourceType, value); }
        }

        public List<TreeFilesSourceType> TreeFilesSourceTypeList
        {
            get
            {
                return new List<TreeFilesSourceType>()
                { TreeFilesSourceType.所有待处理文件, TreeFilesSourceType.选中文件 };
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public BatchOperationViewModel()
        {
            this.Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
            Config = new BatchOperationConfig();
            this.TreeViewModel = new PvfTreeViewModel(ViewModels.TreeFolder.TreeViewType.BatchOperation);
        }

        /// <summary>
        /// 添加要处理的文件
        /// </summary>
        /// <param name="fileList"></param>
        public async void AddFiles(IEnumerable<string> fileList)
        {
            if (fileList != null)
            {
                await this.TreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(fileList));
            }
        }

        [Command]
        public async void SelectedFiles(bool isSearchResult)
        {
            var files = AppCore.SelectPvfFileList(isSearchResult ? ViewModels.TreeFolder.TreeViewType.SearchResult : ViewModels.TreeFolder.TreeViewType.FileList);
            if (files != null)
            {
                await this.TreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(files));
            }
        }

        [Command]
        public void OnClearAllFilesCommand()
        {
            this.TreeViewModel.Clear();
        }

        [Command]
        public async void OnStart()
        {
            switch (Config.BatchOperationType)
            {
                case BatchOperationType.DefaultFindReplace:
                    if (string.IsNullOrEmpty(Config.FindKeyword))
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputSearchContent")); return;
                    }
                    break;

                case BatchOperationType.TraitFindReplce:
                    if (string.IsNullOrEmpty(Config.FindStartKeyword))
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputSearchContent")); return;
                    }
                    break;

                case BatchOperationType.AddContent:
                    if (string.IsNullOrEmpty(Config.AddContent))
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputAppendContent")); return;
                    }
                    break;

                case BatchOperationType.DeleteSection:
                    if (string.IsNullOrEmpty(Config.DeleteSectionKeyword))
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputTag")); return;
                    }
                    if (Config.HasEndSection)
                    {
                        var hasSetctionStatus = Config.HasSection();
                        if (hasSetctionStatus.IsError)
                        {
                            AppCore.ShowMsg(hasSetctionStatus.Msg); return;
                        }
                    }
                    break;

                default:
                    break;
            }

            var fileList = GetSourceFiles();
            if (fileList == null) return;

            this.Config.SourceFiles = fileList.ToHashSet();
            this.TreeViewModel.TreeGroupData.Loading = true;

            var status = await AppCore.ViewModelBase.PVF.BatchOperation(Config, AppCore.ShowBatchOperationDetailsCommand);
            if (status.IsError)
            {
                AppCore.ShowMsg(status.Msg, true);
            }
            else
            {
                ///宏录制中
                if (this.RecordingLoading)
                {
                    var newData = this.Config.CloneData();
                    //录制宏时 是否保留待处理文件
                    if (MacroRecordingKeepFiles)
                    {
                        newData.SourceFiles = fileList.ToHashSet();
                    }
                    else
                    {
                        newData.SourceFiles = null;
                    }
                    //Utools.ObjectConversion.ToJson(newData);
                    MacroSourceList.Add(newData);
                }
                if (status.Data != null && status.Data.Any())
                {
                    //更新这些文件的 文件资源管理器
                    var successList = status.Data;
                    var rows = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.FilePathGetTreeNode(successList);
                    UpdateRows(rows);
                    rows = AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.FilePathGetTreeNode(successList);
                    UpdateRows(rows);
                    rows = this.TreeViewModel.TreeGroupData.FilePathGetTreeNode(successList);
                    UpdateRows(rows);
                }
            }

            this.TreeViewModel.TreeGroupData.Loading = false;
        }

        private void UpdateRows(List<KeyValuePair<string, PvfTreeFileBase>> rows)
        {
            if (rows != null)
            {
                foreach (var item in rows)
                {
                    item.Value.FileNameDoNotify();
                }
            }
        }

        /// <summary>
        /// 选择宏
        /// </summary>
        [Command]
        public async void SelectedMacro(KeyValuePair<string, MacroData> row)
        {
            var fileList = GetSourceFiles();
            if (fileList == null)
            {
                return;
            }
            if (AppCore.Logger.ShowDialog(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExecuteMacroForWaitFile"),row.Key) ) == MessageResult.Yes)
            {
                //var loaidng = AppCore.CreateLoading($"宏：【{row.Key}】执行中", Win);
                this.TreeViewModel.TreeGroupData.Loading = true;
                var list = row.Value.GetBatchOperationMacro();
                foreach (var item in list)
                {
                    item.SourceFiles = fileList.ToHashSet();
                }
                var status = await AppCore.ViewModelBase.PVF.BatchOperation(list, AppCore.ShowBatchOperationDetailsCommand);
                if (status.IsError)
                {
                    AppCore.ShowMsg(status.Msg, true);
                }
                this.TreeViewModel.TreeGroupData.Loading = false;
            }
        }

        /// <summary>
        /// 获取要进行批处理的文件 若返回Null则返回
        /// </summary>
        /// <returns></returns>
        private IEnumerable<string> GetSourceFiles()
        {
            if (this.TreeViewModel.TreeGroupData.Trees == null || !this.TreeViewModel.TreeGroupData.Trees.Any())
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseAddFileToBatchProcess"));
                return null;
            }
            if (this.FilesSourceType == TreeFilesSourceType.所有待处理文件)
            {
                var files = this.TreeViewModel.TreeGroupData.GetAllFilePaths();
                if (files == null || files.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseAddFileToBatchProcess"));
                    return null;
                }
                return files;
            }
            else
            {
                var files = TreeViewModel.GetSelectedFilePaths(ViewModels.TreeFolder.GetTreeType.File);
                if (files == null || files.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFileToBatchProcess"));
                    return null;
                }
                return files;
            }
        }

        /// <summary>
        /// 录制到的宏
        /// </summary>
        private List<BatchOperationConfig>? MacroSourceList { get; set; }

        /// <summary>
        /// 录制宏时保留文件
        /// </summary>
        private bool MacroRecordingKeepFiles { get; set; }

        /// <summary>
        /// 设置宏录制状态
        /// </summary>
        [Command]
        public async void SetRecordingLoading(bool isLoading)
        {
            if (isLoading)
            {
                MacroSourceList = new();
                //var win = new WinBatchOperatRecordingMacroOptions()
                //{
                //    Owner = App.Current.MainWindow,
                //    WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen
                //};
                //MacroRecordingKeepFiles = win.ShowDialog().Value;
                MacroRecordingKeepFiles = false;
            }
            else
            {
                if (RecordingLoading)
                {
                    if (MacroSourceList != null && MacroSourceList.Count > 0)
                    {
                        MacroData newData = new MacroData();
                        newData.SetData(MacroSourceList);
                        newData.MacroType = Dot.Desktop.Enums.MacroType.批量处理;
                        await AppCore.SaveMacroData(newData, AppSetting.Instance.GetIlogger()?.GetStr("mess_NewMacro"), App.Current.MainWindow);
                    }
                }
                else
                {
                }
                //MacroSourceList = null;
            }

            this.RecordingLoading = isLoading;
        }
    }
}