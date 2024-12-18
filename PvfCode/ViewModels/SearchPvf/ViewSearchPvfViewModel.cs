using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Editors;
using ICSharpCode.AvalonEdit.Highlighting;

using PvfCode.Models.Macro;
using PvfCode.Services.SearchModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using Utools;
using static Microsoft.WindowsAPICodePack.PortableDevices.Guids.CommandSystem;

namespace PvfCode.ViewModels.SearchPvf
{
    public class ViewSearchPvfViewModel : ViewModelBase, IDisposable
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

        public Action CloseAction;

        /// <summary>
        /// 关键字搜索记录
        /// </summary>
        public ObservableCollection<string> KeywordLog
        {
            get { return GetProperty(() => KeywordLog); }
            set { SetProperty(() => KeywordLog, value); }
        }

        /// <summary>
        /// 文件夹搜索记录
        /// </summary>
        public ObservableCollection<string> FolderLog
        {
            get { return GetProperty(() => FolderLog); }
            set { SetProperty(() => FolderLog, value); }
        }

        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition Highlighting
        {
            get { return GetProperty(() => Highlighting); }
            set { SetProperty(() => Highlighting, value); }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ViewSearchPvfViewModel()
        {
            Config = new();
            FolderLog = new();
            KeywordLog = new();
            MainWindowSearchConfig = new SearchConfig()
            {
                Type = SearchType.Strings
            };
            ThemeSwitcher.Instance.PvfCodeThemeChangedEvent += Instance_PvfCodeThemeChangedEvent;
            SetHighlighting();
        }

        /// <summary>
        /// 主题改变 切换语法 达到更换Theme的目的
        /// </summary>
        private void Instance_PvfCodeThemeChangedEvent()
        {
            SetHighlighting();
        }

        /// <summary>
        /// 设置高亮语法
        /// </summary>
        private void SetHighlighting()
        {
            Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
        }

        public void Clear()
        {
            this.Config.ReSet();
            KeywordLog.Clear();
            FolderLog.Clear();
        }

        public SearchConfig Config { get; set; }
        public SearchConfig MainWindowSearchConfig { get; set; }

        /// <summary>
        /// 选中的搜索结果
        /// </summary>
        public string SelectedSourceItem
        {
            get { return GetProperty(() => SelectedSourceItem); }
            set { SetProperty(() => SelectedSourceItem, value); }
        }

        [Command]
        public void OnSelectedFolder()
        {
            var dir = AppCore.SelectPvfFolderPath();
            if (dir != null)
            {
                this.Config.SearchFolder = dir;
            }
        }

        [Command]
        public void OnCancel()
        {
            this.CloseAction();
        }

        [Command]
        public void ReSet()
        {
            this.Config.ReSet();
        }

        public void Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (this.RecordingLoading)
            {
                e.Cancel = true;
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseStopRecordMacro"), true);
            }
        }

        public bool ImmediatePopup
        {
            get { return GetProperty(() => ImmediatePopup); }
            set { SetProperty(() => ImmediatePopup, value); }
        }

        public void textKeyword_QuerySubmitted(object sender, DevExpress.Xpf.Editors.AutoSuggestEditQuerySubmittedEventArgs e)
        {
            lock (this)
            {
                try
                {
                    //return;
                    bool isSearch = false;
                    var control = ((AutoSuggestEdit)sender);
                    control.ItemsSource = null;
                    var pvf = AppCore.ViewModelBase.PVF;

                    if (string.IsNullOrEmpty(e.Text))
                    {
                        isSearch = false;
                    }
                    else
                    {
                        var keyword = AppSetting.Instance.PvfConfig.DefaultEncoding == Models.Pvf.Enums.EncodingType.TW ? Utools.ChineseHelper.ToTraditional(e.Text) : e.Text;
                        IEnumerable<string> items = null;
                        switch (this.Config.Type)
                        {
                            case SearchType.Strings:
                                if (AppSetting.Instance.PublicSearchServiceOptions.OpenStringAndSectionCompletion)
                                {
                                    items = pvf.Strtable.SearchPanelGetKeywords(keyword);
                                }

                                break;

                            case SearchType.FileName:
                                if (AppSetting.Instance.PublicSearchServiceOptions.OpenFilePathCompletion)
                                {
                                    items = AppCore.ViewModelBase.PVF.FileList.Keys
              .Where(x => Regex.IsMatch(x, Regex.Escape(keyword), RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace))
            .Take(AppSetting.Instance.PublicSearchServiceOptions.TakeNumber);
                                }
                                break;

                            case SearchType.Name:
                                if (AppSetting.Instance.PublicSearchServiceOptions.OpenNameCompletion)
                                {
                                    items = pvf.Strtable.SearchPanelGetKeywords(keyword);
                                }
                                break;
                        }

                        control.ItemsSource = items;
                    }

                    if (isSearch = false || control.ItemsSource == null)
                    {
                        ImmediatePopup = false;
                        control.ItemsSource = this.KeywordLog;
                    }
                    else
                    {
                        ImmediatePopup = true;
                    }
                }
                catch (Exception ex)
                {
                    AppCore.ShowMsg(ex.Message, true);
                }
            }
        }

        [Command]
        public async void OnStart(bool isEnterKey)
        {
            try
            {
                if (isEnterKey && AppSetting.Instance.PublicSearchServiceOptions.DisableEnterShortcutsSearch)//是否禁用回车键
                {
                    return;
                }

                if (Config.SourceType != SearchSourceType.AllFiles)
                {
                    if (SelectedSourceItem == null)
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectSearchResult"));
                        return;
                    }
                    var list = AppCore.ViewModelBase.SearchResultViewModel?.GetFileList(SelectedSourceItem);

                    if (list == null || list.Count == 0)
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("选中的搜索结果中没有可搜索的文件"), true);
                        return;
                    }
                    Config.SearchResult = list.ToHashSet();
                }

                if (Config.Type == SearchType.ScriptContent)
                {
                    if (Config.Trait)
                    {
                        if (string.IsNullOrEmpty(Config.ScriptContentStart))
                        {
                            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputStartFeature")); return;
                        }
                        if (string.IsNullOrEmpty(Config.ScriptContentStop))
                        {
                            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputEndFeature")); return;
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(Config.ScriptContent))
                        {
                            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputSearchKey")); return;
                        }
                    }
                }
                if (Config.Type == SearchType.Num)
                {
                    if (Config.Keyword.Contains("."))
                    {
                        if (!float.TryParse(Config.Keyword, out float var))
                        {
                            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputCorrectFloat"), true); return;
                        }
                        else
                        {
                            if (!int.TryParse(Config.Keyword, out int val))
                            {
                                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputCorrectInt"), true); return;
                            }
                        }
                    }
                }

                Config.IsUseLikeSearchPath = string.IsNullOrEmpty(Config.SearchFolder);
                var service = new Services.SearchModel.SearchService(this.Config, AppCore.ViewModelBase.PVF);
                if (!RecordingLoading)//没有录制宏 允许关闭搜索视图
                {
                    this.CloseAction?.Invoke();
                }

                AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.Loading = true;

                var searRe = await Task.Run(service.Search);

                if (searRe.IsError)
                {
                    AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.Loading = false;
                    AppCore.ShowMsg(searRe.Msg, true);
                    return;
                }

                if (this.Config.Type != SearchType.ScriptContent)
                {
                    AddLog(this.KeywordLog, Config.Keyword);
                    if (!this.Config.IsUseLikeSearchPath)
                    {
                        AddLog(this.FolderLog, Config.SearchFolder);
                    }
                }
                AppCore.ViewModelBase.SearchResultViewModel?.AddSearchResult(searRe.Data.ToPooledList());
                AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.Loading = false;
                //searRe.Data.Dispose();
                //正在录制宏
                if (RecordingLoading)
                {
                    MacroSourceList.Add(this.Config.CloneData());
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SearchError_OnStart"), ex.Message, ex.Source, ex.StackTrace));
            }
        }

        [Command]
        public async void OnMainWindowSearch()
        {
            AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.Loading = true;
            MainWindowSearchConfig.IsUseLikeSearchPath = string.IsNullOrEmpty(MainWindowSearchConfig.SearchFolder);

            var service = new Services.SearchModel.SearchService(this.MainWindowSearchConfig, AppCore.ViewModelBase.PVF);

            var searRe = await Task.Run(service.Search);

            if (searRe.IsError)
            {
                AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.Loading = false;
                AppCore.ShowMsg(searRe.Msg, true);
                return;
            }

            if (this.MainWindowSearchConfig.Type != SearchType.ScriptContent)
            {
                AddLog(this.KeywordLog, MainWindowSearchConfig.Keyword);
                if (!this.MainWindowSearchConfig.IsUseLikeSearchPath)
                {
                    AddLog(this.FolderLog, MainWindowSearchConfig.SearchFolder);
                }
            }
            AppCore.ViewModelBase.SearchResultViewModel?.AddSearchResult(searRe.Data.ToPooledList(), MainWindowSearchConfig.Keyword);
            AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.Loading = false;
        }

        /// <summary>
        /// 宏执行搜索任务
        /// </summary>
        /// <param name="row"></param>
        public async Task MacroSearchTask(KeyValuePair<string, MacroData> row)
        {
            List<SearchConfig> searchConfigs = Utools.ObjectConversion.JsonToObject<List<SearchConfig>>(row.Value.Data.ToString());
            HashSet<string> fileList = new();
            foreach (var config in searchConfigs)
            {
                if (config.SourceType != SearchSourceType.AllFiles)
                {
                    if (fileList.Count == 0)
                    {
                        break;
                    }
                    config.SearchResult = fileList;
                }
                var service = new Services.SearchModel.SearchService(config, AppCore.ViewModelBase.PVF);
                var searRe = await Task.Run(service.Search);
                if (searRe.IsError)
                {
                    AppCore.Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExecuteSearchMacro"));
                }
                else
                {
                    if (config.SourceType == SearchSourceType.AllFiles)
                    {
                        fileList.AddRange(searRe.Data.ToArray());
                    }
                    else
                    {
                        fileList = searRe.Data;
                    }
                }
            }
            AppCore.ViewModelBase.SearchResultViewModel?.AddSearchResult(fileList.ToPooledList(), row.Key);
        }

        /// <summary>
        /// 录制到的宏
        /// </summary>
        private List<SearchConfig>? MacroSourceList { get; set; }

        /// <summary>
        /// 设置宏录制状态
        /// </summary>
        [Command]
        public async void SetRecordingLoading(bool isLoading)
        {
            if (isLoading)
            {
                MacroSourceList = new();
            }
            else
            {
                if (RecordingLoading)
                {
                    if (MacroSourceList != null && MacroSourceList.Count > 0)
                    {
                        MacroData newData = new MacroData();
                        newData.SetData(MacroSourceList);
                        newData.MacroType = Dot.Desktop.Enums.MacroType.全局搜索;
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

        private void AddLog(ObservableCollection<string> logs, string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return;

            if (logs.Contains(keyword))
            {
                logs.Remove(keyword);
            }
            logs.Add(keyword);
            if (logs.Count > 20)
            {
                logs.RemoveAt(0);
            }
        }

        public void Dispose()
        {
            ThemeSwitcher.Instance.PvfCodeThemeChangedEvent -= Instance_PvfCodeThemeChangedEvent;
        }
    }
}