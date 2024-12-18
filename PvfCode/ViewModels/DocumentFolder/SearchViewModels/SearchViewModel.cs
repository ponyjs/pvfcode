using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Editors;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.Controls.TextEditorFolder;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels.Enums;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs;
using System;
using System.Linq;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels
{
    public class SearchViewModel : ViewModelBase, IDisposable
    {
        private TextEditorBase Editor { get; set; }

        private TextArea textArea
        { get { return Editor.TextArea; } }

        private TextDocument currentDocument
        { get { return Editor.Document; } }

        private SearchResultBackgroundRenderer renderer { get; set; }
        private ISearchStrategy strategy;

        public SearchConfig Config
        {
            get { return GetProperty(() => Config); }
            set { SetProperty(() => Config, value, Config_EventDelegateConfigChanged); }
        }

        /// <summary>
        /// 在替换工作中 禁止查找
        /// </summary>
        private bool InTheReplaceWork { get; set; }

        /// <summary>
        /// 是否在工作中
        /// </summary>
        /// <returns></returns>
        public bool InTheWork()
        {
            return InTheReplaceWork;
        }

        /// <summary>
        /// 是否存在搜索结果
        /// </summary>
        public bool ExistFind
        {
            get
            {
                if (Config.SourceType != SourceType.所有打开的文档)
                {
                    return renderer == null || renderer.CurrentResults == null || renderer.CurrentResults.Count == 0 ? false : true;
                }
                return true;
            }
        }

        public Action SetFindKeywordFocused { get; set; }

        /// <summary>
        /// 当前搜索服务所属文档
        /// </summary>
        private readonly string FilePath;

        public SearchViewModel(TextEditorBase editor, string filePath)
        {
            this.FilePath = filePath;
            this.Editor = editor;
            Config = new();
            renderer = new SearchResultBackgroundRenderer();
            if (currentDocument != null)
                currentDocument.TextChanged += textArea_Document_TextChanged;
            textArea.DocumentChanged += textArea_DocumentChanged;
            this.Config.EventDelegateConfigChanged += Config_EventDelegateConfigChanged;

            editor.TextArea.TextView.BackgroundRenderers.Add(renderer);
        }

        private void Config_EventDelegateConfigChanged()
        {
            ValidateSearchText();
        }

        private bool _Visibility;

        /// <summary>
        /// 搜索面板可见状态改变事件
        /// </summary>
        public event SearchPanelVisibilityChanged EventSearchPanelVisibilityChanged;

        /// <summary>
        /// 搜索框是否显示
        /// </summary>
        public bool Visibility
        {
            get
            {
                return _Visibility;
            }
            set
            {
                _Visibility = value;
                this.RaisePropertyChanged(nameof(Visibility));
                //在不可见时清除搜索结果
                if (!value)
                {
                    renderer.CurrentResults.Clear();
                }
                EventSearchPanelVisibilityChanged?.Invoke(value);
            }
        }

        private bool _ShowReplacePanel;

        /// <summary>
        /// 显示替换框
        /// </summary>
        public bool ShowReplacePanel
        {
            get { return _ShowReplacePanel; }
            set { _ShowReplacePanel = value; this.RaisePropertyChanged(nameof(ShowReplacePanel)); }
        }

        /// <summary>
        /// 搜索结果数量
        /// </summary>
        public int SearchResultCount
        {
            get
            {
                this.RaisePropertyChanged(nameof(ExistFind));
                if (this.renderer == null || renderer.CurrentResults == null || renderer.CurrentResults.Count == 0)
                {
                    return 0;
                }

                return this.renderer.CurrentResults.Count;
            }
        }

        [Command]
        public void OnShowSearchPanel(bool visibility)
        {
            try
            {
                Visibility = visibility;
                if (Visibility)
                {
                    var selectedText = this.Editor.SelectedText;
                    if (selectedText != null && selectedText.Length < 2000)
                    {
                        this.Config.FindKeyword = selectedText;
                    }
                    ValidateSearchText();
                    SetFindKeywordFocused?.Invoke();
                }
                else
                {
                    this.renderer.Clear();
                    textArea.TextView.InvalidateLayer(KnownLayer.Background);
                    AppCore.ViewModelBase.RootDocument.DocumentsSearchManager.Clear();
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.OnShowSearchPanel");
            }
        }

        [Command]
        public void OnShowReplacePanel()
        {
            try
            {
                Visibility = true;
                ShowReplacePanel = true;
                var selectedText = this.Editor.SelectedText;
                if (selectedText != null && selectedText.Length < 2000)
                {
                    this.Config.ReplaceKeyword = selectedText;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.OnShowSearchPanel");
            }
        }

        /// <summary>
        /// 禁止更新 全局搜索服务配置
        /// </summary>
        private bool BanUpdateAllSearchServiceConfig { get; set; }

        /// <summary>
        /// 全局搜索服务 显示搜索框
        /// </summary>
        /// <param name="config"></param>
        /// <param name="showReplacePanel"></param>
        public void ShowSearchPanel(SearchConfig config, bool showReplacePanel)
        {
            try
            {
                BanUpdateAllSearchServiceConfig = true;
                this.Visibility = true;
                this.Config.EventDelegateConfigChanged -= Config_EventDelegateConfigChanged;

                this.Config = Utools.ObjectConversion.JsonToObject<SearchConfig>(Utools.ObjectConversion.ToJson(config));
                this.Config.EventDelegateConfigChanged += Config_EventDelegateConfigChanged;
                if (showReplacePanel)
                {
                    this.ShowReplacePanel = showReplacePanel;
                }
                else
                {
                    SetFindKeywordFocused?.Invoke();
                }
                BanUpdateAllSearchServiceConfig = false;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.ShowSearchPanel");
            }
        }

        /// <summary>
        /// 为输入框添加换行符
        /// </summary>
        [Command]
        public void OnAppedLine(bool isReplace)
        {
            if (isReplace)
            {
                this.Config.ReplaceKeyword += "\r\n";
            }
            else
            {
                this.Config.FindKeyword += "\r\n";
            }
        }

        /// <summary>
        /// 查找
        /// </summary>
        [Command]
        public void OnFindMain()
        {
            try
            {
                AddSearchKeywordLog();
                switch (this.Config.SearchType)
                {
                    case SearchType.Next:
                        FindNext();
                        break;

                    case SearchType.Previous:
                        FindPrevious();
                        break;

                    case SearchType.All:
                        if (this.Config.SourceType == SourceType.所有打开的文档)
                        {
                            AppCore.ViewModelBase.RootDocument.DocumentsSearchManager.FindAll();
                        }
                        else
                        {
                            if (this.renderer.CurrentResults.Any())
                            {
                                AppCore.ViewModelBase.RootDocument.DocumentsSearchManager.AllSearchResultViewModel.AddResult(this.FilePath, this.renderer.CurrentResults);
                            }
                            else
                            {
                                AppCore.ViewModelBase.RootDocument.DocumentsSearchManager.AllSearchResultViewModel.Tree = null;
                            }
                        }
                        break;

                    default:
                        break;
                }
                switch (this.Config.SearchType)
                {
                    case SearchType.Next:

                    case SearchType.Previous:
                        if (Config.SourceType != SourceType.所有打开的文档)
                        {
                            if (!this.renderer.CurrentResults.Any())
                            {
                                if (AppSetting.Instance.EditConfig.SearchPanelFindNotFoundAllowMessageBox)
                                {
                                    AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotFindSearchResult"), Config.FindKeyword));
                                }
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.OnFindMain");
            }
        }

        private void AddSearchKeywordLog()
        {
            try
            {
                if (AppCore.EditorSearchKeywordLog.Contains(this.Config.FindKeyword))
                {
                    AppCore.EditorSearchKeywordLog.Remove(this.Config.FindKeyword);
                }
                if (AppCore.EditorSearchKeywordLog.Count >= 20)
                {
                    AppCore.EditorSearchKeywordLog.RemoveAt(AppCore.EditorSearchKeywordLog.Count - 1);
                }
                AppCore.EditorSearchKeywordLog.Insert(0, this.Config.FindKeyword);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.AddSearchKeywordLog");
            }
        }

        private void AddReplaceKeywordLog()
        {
            try
            {
                AddSearchKeywordLog();//在替换式应记录查找关键字！
                if (AppCore.EditorReplaceKeywordLog.Contains(this.Config.ReplaceKeyword))
                {
                    AppCore.EditorReplaceKeywordLog.Remove(this.Config.ReplaceKeyword);
                }
                if (AppCore.EditorReplaceKeywordLog.Count >= 20)
                {
                    AppCore.EditorReplaceKeywordLog.RemoveAt(AppCore.EditorReplaceKeywordLog.Count - 1);
                }
                AppCore.EditorReplaceKeywordLog.Insert(0, this.Config.ReplaceKeyword);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.AddSearchKeywordLog");
            }
        }

        /// <summary>
        /// 查找
        /// </summary>
        [Command]
        public void OnFind(SearchType searchType)
        {
            this.Config.SearchType = searchType;
            OnFindMain();
        }

        /// <summary>
        /// 查找下一个
        /// </summary>
        private void FindNext()
        {
            try
            {
                if (FindKeyWordIsNull()) return;
                switch (this.Config.SourceType)
                {
                    case SourceType.当前块:
                        break;

                    case SourceType.当前文档:
                        SearchResult result = renderer.CurrentResults.FindFirstSegmentWithStartAfter(textArea.Caret.Offset + 1);
                        if (result == null)
                            result = renderer.CurrentResults.FirstSegment;
                        if (result != null)
                        {
                            SelectResult(result);
                        }
                        break;

                    case SourceType.所有打开的文档:
                        AppCore.ViewModelBase.RootDocument.DocumentsSearchManager.FindNext(this.FilePath, false);
                        break;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.FindNext");
            }
        }

        /// <summary>
        /// 查找上一个
        /// </summary>
        private void FindPrevious()
        {
            try
            {
                switch (Config.SourceType)
                {
                    case SourceType.当前块:
                        break;

                    case SourceType.当前文档:
                        if (FindKeyWordIsNull()) return;
                        SearchResult result = renderer.CurrentResults.FindFirstSegmentWithStartAfter(textArea.Caret.Offset);
                        if (result != null)
                            result = renderer.CurrentResults.GetPreviousSegment(result);
                        if (result == null)
                            result = renderer.CurrentResults.LastSegment;
                        if (result != null)
                        {
                            SelectResult(result);
                        }
                        break;

                    case SourceType.所有打开的文档:
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_GlobalSearchUpNotSupport")); return;
                        //AppCore.ViewModelBase.RootDocument.DocumentsSearchManager.FindNext(this.FilePath);

                        break;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.FindPrevious");
            }
        }

        private bool FindKeyWordIsNull()
        {
            return string.IsNullOrEmpty(this.Config.FindKeyword);
        }

        [Command]
        public void OnReplace(bool isReplaceAll)
        {
            try
            {
                AddReplaceKeywordLog();
                if (Config.SourceType != SourceType.所有打开的文档)
                {
                    if (!this.renderer.CurrentResults.Any())
                    {
                        AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotFindSearchResult"), Config.FindKeyword));
                        return;
                    }
                }

                if (isReplaceAll)
                {
                    ReplaceAll();
                }
                else
                {
                    if (this.Config.SourceType == SourceType.所有打开的文档)
                    {
                        AppCore.ViewModelBase.RootDocument.DocumentsSearchManager.FindNext(this.FilePath, true);
                    }
                    else
                    {
                        SearchResult result = renderer.CurrentResults.FindFirstSegmentWithStartAfter(textArea.Caret.Offset);
                        if (result == null)
                        {
                            result = renderer.CurrentResults.FirstSegment;
                        }

                        if (result != null)
                        {
                            string newText = strategy.ReplaceNext(this.currentDocument, result.StartOffset, result.Length, Config.FindKeyword, Config.ReplaceKeyword, Config.RegularExpression);
                            if (!string.IsNullOrEmpty(newText))
                            {
                                result.Length = newText.Length;

                                SelectResult(result);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.OnReplace");
            }
        }

        public bool IsPopupOpen
        {
            get { return GetProperty(() => IsPopupOpen); }
            set { SetProperty(() => IsPopupOpen, value); }
        }

        private void ReplaceAll()
        {
            try
            {
                if (this.Config.SourceType == SourceType.当前文档)
                {
                    int replaceCount = this.SearchResultCount;
                    textArea.TextView.InvalidateLayer(KnownLayer.Selection);
                    this.InTheReplaceWork = true;
                    this.Editor.BeginChange();
                    var document = Editor.Document;
                    strategy.ReplaceAll(document, Config);
                    Editor.EndChange();
                    this.InTheReplaceWork = false;
                    ValidateSearchText();
                    AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ReplaceSuccessCount"), replaceCount));
                }
                else if (this.Config.SourceType == SourceType.所有打开的文档)
                {
                    AppCore.ViewModelBase.RootDocument.DocumentsSearchManager.ReplaceAll();
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.ReplaceAll");
            }
        }

        private void textArea_Document_TextChanged(object? sender, EventArgs e)
        {
            if (!this.InTheWork())
            {
                ValidateSearchText();
                //DoSearch(false);
            }
        }

        private void textArea_DocumentChanged(object? sender, EventArgs e)
        {
            if (currentDocument != null)
                currentDocument.TextChanged -= textArea_Document_TextChanged;

            if (currentDocument != null)
            {
                currentDocument.TextChanged += textArea_Document_TextChanged;
                if (!this.InTheWork())
                    DoSearch(false);
            }
        }

        /// <summary>
        /// 验证并重置搜索
        /// </summary>
        private void ValidateSearchText()
        {
            try
            {
                if (this.Config.SourceType == SourceType.所有打开的文档)
                {
                    //更新全局搜索服务
                    if (!BanUpdateAllSearchServiceConfig)
                    {
                        AppCore.ViewModelBase.RootDocument.DocumentsSearchManager.RefSetData(this.Config, this.FilePath);
                    }
                }

                //替换工作中 禁止查找
                if (InTheReplaceWork)
                {
                    return;
                }

                textArea.TextView.InvalidateLayer(KnownLayer.Background);
                if (renderer != null)
                {
                    this.renderer.Clear();
                }
                this.RaisePropertyChanged(nameof(this.SearchResultCount));

                if (this.FindKeyWordIsNull())
                {
                    return;
                }

                UpdateSearch();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.ValidateSearchText");
            }
        }

        private async void UpdateSearch()
        {
            // 只要有结果就重新设置
            // 如果没有找到结果，则“no matches found”消息不应该闪烁。
            // 如果结果被发现的下一次运行，消息将隐藏在DoSearch…
            if (renderer.CurrentResults.Any())
            {
                //messageView.IsOpen = false;
            }
            try
            {
                var StrategyData = await SearchStrategyFactory.Create(this.Config);
                if (StrategyData.IsError)
                {
                    AppCore.ShowMsg(StrategyData.Msg);
                    return;
                }
                else
                {
                    strategy = StrategyData.Data;
                }

                //strategy = SearchStrategyFactory.Create(this.Config);
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error(ex.Message);
                this.IsPopupOpen = true;
                strategy = null;
                return;
            }

            DoSearch(true);
        }

        private void DoSearch(bool changeSelection)
        {
            try
            {
                if (!Visibility)
                {
                    this.RaisePropertyChanged(nameof(ExistFind));
                    return;
                }
                renderer.CurrentResults.Clear();

                if (!string.IsNullOrEmpty(Config.FindKeyword))
                {
                    int offset = textArea.Caret.Offset;
                    if (changeSelection)
                    {
                        textArea.ClearSelection();
                    }
                    // We cast from ISearchResult to SearchResult; this is safe because we always use the built-in strategy
                    foreach (SearchResult result in strategy.FindAll(textArea.Document, 0, textArea.Document.TextLength))
                    {
                        if (changeSelection && result.StartOffset >= offset)
                        {
                            //这里未能解决 暂时智能注释掉了
                            //在打开搜索框时 智能提示无法正常工作
                            if (!this.Editor.CodeCompletionIsOpen)
                            {
                                //SelectResult(result);
                            }

                            changeSelection = false;
                        }
                        renderer.CurrentResults.Add(result);
                    }
                    if (!renderer.CurrentResults.Any())
                    {
                        //待处理
                        //messageView.IsOpen = true;
                        //messageView.Content = Localization.NoMatchesFoundText;
                        //messageView.PlacementTarget = searchTextBox;
                    }
                }

                textArea.TextView.InvalidateLayer(KnownLayer.Selection);
                this.RaisePropertyChanged(nameof(SearchResultCount));
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "SearchViewModel.DoSearch");
            }
        }

        public bool SelectResult(ISearchResult result)
        {
            try
            {
                textArea.Caret.Offset = result.Offset;
                textArea.Selection = Selection.Create(textArea, result.Offset, result.EndOffset);
                textArea.Caret.BringCaretToView();
                // show caret even if the editor does not have the Keyboard Focus
                textArea.Caret.Show();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool ImmediatePopup
        {
            get { return GetProperty(() => ImmediatePopup); }
            set { SetProperty(() => ImmediatePopup, value); }
        }

        public void FindKeywordText_QuerySubmitted(object sender, AutoSuggestEditQuerySubmittedEventArgs e)
        {
            lock (this)
            {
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
                    if (this.Config.NameConvertCode)
                    {
                        control.ItemsSource = pvf.Strtable.SearchPanelGetKeywords(keyword);
                    }
                }

                if (control.ItemsSource == null)
                {
                    ImmediatePopup = false;
                }
                else
                {
                    ImmediatePopup = true;
                }
            }
        }

        public void Dispose()
        {
            currentDocument.TextChanged -= textArea_Document_TextChanged;
            textArea.DocumentChanged -= textArea_DocumentChanged;
            this.Config.EventDelegateConfigChanged -= Config_EventDelegateConfigChanged;
            this.renderer.CurrentResults.Clear();
        }
    }

    /// <summary>
    /// 搜索面板可见装填改变事件
    /// </summary>
    /// <param name="visibility"></param>
    public delegate void SearchPanelVisibilityChanged(bool visibility);
}