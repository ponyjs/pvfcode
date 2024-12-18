using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;

using Microsoft.WindowsAPICodePack.Dialogs;
using PvfCode.Services.SearchModel;
using PvfCode.ViewModels.SearchPvf;
using PvfCode.ViewModels.TreeFolder;
using PvfCode.Views.SearchPvf;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Utools;

namespace PvfCode.ViewModels
{
    /// <summary>
    /// 搜索结果 ViewModel
    /// </summary>
    public class SearchResultTreeViewModel : ViewModelBase
    {
        /// <summary>
        /// 搜索视图  ViewModel
        /// </summary>
        public ViewSearchPvfViewModel SearchUiViewModel { get; set; }

        /// <summary>
        /// 搜索结果数据 使用并发可观察字典储存！！！ 方便前端双向绑定
        /// </summary>
        public ConcurrentObservableDictionary<string, SearchResultGroup> SearchReusltData
        {
            get { return GetProperty(() => SearchReusltData); }
            set { SetProperty(() => SearchReusltData, value); }
        }

        /// <summary>
        /// 搜索结果数量
        /// </summary>
        public int ResultCount
        {
            get { return GetProperty(() => ResultCount); }
            set { SetProperty(() => ResultCount, value); }
        }

        public string SelectedItem
        {
            get
            {
                return GetProperty(() => SelectedItem);
            }
            set
            {
                SetProperty(() => SelectedItem, value,
                 CreateTreeList);
            }
        }

        /// <summary>
        /// 获取选中的文件列表
        /// </summary>
        /// <returns></returns>
        public PooledList<string> GetSelectedFileList()
        {
            if (this.SelectedItem == null)
                return new();
            return this.SearchReusltData[this.SelectedItem].FileList;
        }

        public PooledList<string> GetFileList(string key)
        {
            if (!SearchReusltData.ContainsKey(key))
            {
                return new PooledList<string>();
            }
            if (SearchReusltData.TryGetValue(key, out var fileList))
            {
                return fileList.FileList;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 树列表ViewModel
        /// </summary>
        public PvfTreeViewModel TreeViewModel { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public SearchResultTreeViewModel()
        {
            SearchUiViewModel = new();
            SearchReusltData = new();
            TreeViewModel = new(TreeFolder.TreeViewType.SearchResult);
            SearchReusltData.Add("未命名", new SearchResultGroup());
            this.SelectedItem = SearchReusltData.Keys[0];

            this.TreeViewModel.RemoveSelectedItemsEvent += TreeViewModel_RemoveSelectedItemsEvent; ;
        }

        /// <summary>
        /// 添加搜索结果
        /// </summary>
        /// <param name="fileList"></param>
        /// <param name="key"></param>
        public void AddSearchResult(PooledList<string> fileList, string? key = null)
        {
            if (key == null)
            {
                key = this.SearchUiViewModel.Config.GetKey();
            }

            if (key == "未命名")
            {
                SearchReusltData[key].FileList = fileList;
            }
            else
            {
                RemoveSearchResult(key);
                SearchReusltData.Add(key, new SearchResultGroup
                {
                    Config = this.SearchUiViewModel.Config,
                    FileList = fileList
                });
            }
            if (this.SelectedItem == key)
            {
                CreateTreeList();
                //如果选中项目 和新添加的一样 则需要直接创建树 因为不会触发 选择事件
            }
            else
            {
                this.SelectedItem = key;
                this.TreeViewModel.GoToFirstOrDefault();
            }
        }
        public async Task AddSearchToCurrent(PooledList<string> fileList)
        {
            SearchReusltData[AppCore.ViewModelBase.SearchResultViewModel.SelectedItem].FileList.AddRange(fileList);
            await TreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(fileList));
        }
        /// <summary>
        /// 打开新建搜索集视图
        /// </summary>
        [Command]
        public void OnShowAddNewSearchResultView()
        {
            WindowAddNewSearchResult windowAddNewSearchResult = new WindowAddNewSearchResult()
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            if (windowAddNewSearchResult.ShowDialog().Value)
            {
                var key = windowAddNewSearchResult.input.Text;
                this.AddSearchResult(new PooledList<string>(), key);
            }
        }

        /// <summary>
        /// 创建树
        /// </summary>
        private async void CreateTreeList()
        {
            this.TreeViewModel.TreeGroupData.Trees = null;
            if (SelectedItem == null)
            {
                return;
            }
            if (!SearchReusltData.ContainsKey(SelectedItem))
            {
                return;
            }
            var item = this.SearchReusltData[this.SelectedItem];

            this.TreeViewModel.TreeGroupData.Trees = await new TreeGroup(TreeViewType.SelectFolder).CreateTrees(new PooledList<string>(item.FileList));
            //this.TreeViewModel.TreeGroupData.Trees.NotifyObserversOfChange();
            ResultCount = item.FileList.Count;
            if (TreeViewModel.TreeGroupData.FileCount < 5000)
            {
                App.Current.Dispatcher.BeginInvoke(() =>
                {
                    this.TreeViewModel.Service.ExpandAllNodes();
                });
            }
            this.TreeViewModel.GoToFirstOrDefault();
        }

        /// <summary>
        /// 获取当前选中的 查找视图结果标题
        /// </summary>
        /// <returns></returns>
        public string GetCurrentTitle()
        {
            return this.SelectedItem;
        }

        /// <summary>
        /// 移除选中搜索结果
        /// </summary>
        [Command]
        public void RemoveSelectedSearchResult()
        {
            if (this.SelectedItem != null)
            {
                var keys = this.SearchReusltData.Keys;
                this.TreeViewModel.TreeGroupData.Trees = null;
                if (keys[0] == SelectedItem)
                {
                    this.SearchReusltData[this.SelectedItem].Clear();
                }
                else
                {
                    this.SearchReusltData.Remove(this.SelectedItem);
                }

                this.SelectedItem = this.SearchReusltData.Keys[0];
            }
        }

        /// <summary>
        /// 移除指定搜索结果
        /// </summary>
        /// <param name="key"></param>
        public void RemoveSearchResult(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                if (!this.SearchReusltData.ContainsKey(key))
                {
                    return;
                }
            }
            this.SearchReusltData[key].Clear();
            this.SearchReusltData.Remove(key);
        }

        [Command]
        public async void Clear(bool isUi = false)
        {
            SelectedItem = null;
            SearchReusltData.Clear();
            this.SearchUiViewModel.Clear();
            SearchReusltData = new ConcurrentObservableDictionary<string, SearchResultGroup>();

            TreeViewModel.Clear();
            TreeViewModel.TreeGroupData.Trees = new();
            SearchReusltData = null;
            SearchReusltData = new ConcurrentObservableDictionary<string, SearchResultGroup>();
            SearchReusltData.Add("未命名", new SearchResultGroup());
            this.SelectedItem = "未命名";
            if (isUi)
            {
                //Task.Run(Test);
                //GC.Collect();
                //GC.WaitForPendingFinalizers();
                //GC.Collect();

                await Task.Run(() => Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess()));
                await Task.Run(GC.Collect);
            }
        }

        [Command]
        public void ExtractAll()
        {
            if (this.SelectedItem == null)
            {
                return;
            }
            var files = this.GetFileList(SelectedItem);

            AppCore.ViewModelBase.BarsVm.OnExtractFiles(files.ToList());
        }

        /// <summary>
        /// 预定指定的搜索
        /// </summary>
        /// <param name="key"></param>
        public void TheSpecifiedFind(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                this.SearchUiViewModel.SelectedSourceItem = key;
                this.SearchUiViewModel.Config.SourceType = SearchSourceType.InSearchResultFind;
            }
            else
            {
                this.SearchUiViewModel.Config.SourceType = SearchSourceType.AllFiles;
            }
        }

        [Command]
        public void OpenSearchUI()
        {
            AppCore.ViewModelBase.OnSearchPvf(this.SelectedItem);
        }

        /// <summary>
        /// 当前搜索结果导出为txt文本
        /// </summary>
        [Command]
        public async void OnExportToTextFile()
        {
            try
            {
                if (string.IsNullOrEmpty(this.SelectedItem))
                {
                    return;
                }
                var fileList = this.GetFileList(this.SelectedItem);
                if (fileList == null || fileList.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileCanBeExportToTxt")); return;
                }
                var filter = $"{AppSetting.Instance.GetIlogger()?.GetStr("mess_TextName")} (*.txt)|*.txt";
                Microsoft.Win32.SaveFileDialog openFileDialog = new Microsoft.Win32.SaveFileDialog()
                {
                    Filter = filter,
                    FileName = $"{SelectedItem}.txt"
                };
                var openResult = openFileDialog.ShowDialog();
                if (openResult.HasValue && openResult.Value)
                {
                    await System.IO.File.WriteAllTextAsync(openFileDialog.FileName, fileList.ListToString("\r\n"));
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExportToTxtError"), ex.Message), true, null, true);
            }
        }

        /// <summary>
        /// 从txt文本导入搜索结果s
        /// </summary>
        [Command]
        public async void OnTxtImportFileList()
        {
            try
            {
                var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
                {
                    Title = AppSetting.Instance.GetIlogger().GetStr("mess_SelectFileToImport"),
                    IsFolderPicker = false,
                    Multiselect = false,
                    AllowPropertyEditing = true,
                    EnsurePathExists = true,
                    EnsureValidNames = true,
                };
                dialog.Multiselect = false;
                dialog.Filters.Add(new CommonFileDialogFilter(AppSetting.Instance.GetIlogger()?.GetStr("mess_TextName"), ".txt"));
                if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
                {
                    string text = await System.IO.File.ReadAllTextAsync(dialog.FileName);
                    if (string.IsNullOrEmpty(text))
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_TxtContentIsEmpty"));
                        return;
                    }

                    var fileList = TextToFileList(text);
                    if (fileList == null || fileList.Count == 0)
                    {
                        return;
                    }

                    var fileName = System.IO.Path.GetFileNameWithoutExtension(dialog.FileName);

                    this.AddSearchResult(fileList, fileName);
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportFromTxtError"), ex.Message), true, null, true);
            }
        }

        private PooledList<string> TextToFileList(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            PooledSet<string> fileList = new PooledSet<string>();
            foreach (var item in text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries))
            {
                fileList.Add(item);
            }
            return new PooledList<string>(fileList);
        }

        #region Event

        /// <summary>
        /// 搜索结果移除文件后 从搜索结果删除
        /// </summary>
        /// <param name="selectedRow"></param>
        private void TreeViewModel_RemoveSelectedItemsEvent(PooledSet<string> fileList)
        {
            if (!string.IsNullOrEmpty(SelectedItem))
            {
                if (fileList != null && fileList.Count > 0)
                {
                    if (this.SearchReusltData.TryGetValue(SelectedItem, out var value))
                    {
                        foreach (var item in fileList)
                        {
                            value.FileList.Remove(item);
                        }
                    }
                }
            }
        }

        ~SearchResultTreeViewModel()
        {
            this.TreeViewModel.RemoveSelectedItemsEvent -= TreeViewModel_RemoveSelectedItemsEvent;
        }

        #endregion Event
    }
}