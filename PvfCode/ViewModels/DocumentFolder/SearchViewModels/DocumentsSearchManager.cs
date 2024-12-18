using DevExpress.Mvvm;

using PvfCode.ViewModels.DocumentFolder.Enums;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels.AllSearchResultDir;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs;
using System;
using System.Collections.Generic;
using System.Linq;
using Utools;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels
{
    /// <summary>
    /// 文档组 搜索替换管理器
    /// </summary>
    public class DocumentsSearchManager : ViewModelBase
    {
        public AllSearchResultViewModel AllSearchResultViewModel
        {
            get { return GetProperty(() => AllSearchResultViewModel); }

            set { SetProperty(() => AllSearchResultViewModel, value); }
        }

        public SearchConfig Config;
        public ISearchStrategy Strategy;
        private List<SearchResult> SearchResultList;

        private IDictionary<string, PvfFileDocument> Documents
        {
            get
            {
                return AppCore.ViewModelBase.RootDocument.Documents.Where(it => it is PvfFileDocument).ToDictionary(it => ((PvfFileDocument)it).FullPath, it => (PvfFileDocument)it);
                //return AppCore.ViewModelBase.RootDocument.Documents;
            }
        }

        public DocumentsSearchManager()
        {
            AllSearchResultViewModel = new AllSearchResultViewModel();
            SearchResultList = new List<SearchResult>();
        }

        /// <summary>
        /// 工作中
        /// </summary>
        private bool IsWork { get; set; }

        private bool IsClear = false;

        public void Clear()
        {
            IsWork = false;
            this.Strategy = null;
            this.StartFile = null;
            this.StartOffSet = null;
            this.NowFile = null;
            this.NowOffset = 0;
            IsClear = true;
            this.AllSearchResultViewModel.Clear();
        }

        /// <summary>
        /// 刷新数据
        /// </summary>
        public void RefSetData(SearchConfig config, string filePath)
        {
            if (this.StartFile != filePath || IsClear)
            {
                IsClear = false;
                this.StartFile = filePath;
                this.StartOffSet = null;
                this.NowFile = null;
                this.NowOffset = 0;
            }
            this.Config = config;

            if (!IsWork)
            {
            }
        }

        /// <summary>
        /// 替换所有
        /// </summary>
        public async void ReplaceAll()
        {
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
                    Strategy = StrategyData.Data;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error(ex.Message);
            }

            if (Strategy == null || Config == null)
            {
                AppCore.Logger.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_FindParamError"), true);
                return;
            }
            IsWork = true;
            int successCount = 0;
            foreach (var document in Documents.Values)
            {
                if (document.DocumentType == PvfFileDocumentType.PVF文档)
                {
                    var textDocument = document.Document;
                    if (Strategy.FindNext(textDocument, 0, textDocument.TextLength) != null)
                    {
                        successCount += Strategy.ReplaceAll(textDocument, Config);
                    }
                }
            }
            if (successCount == 0)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotFindSearchResult"), Config.FindKeyword));
            }
            else
            {
                AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ReplaceSuccessCount"), successCount));
            }
            IsWork = false;
        }

        private int? StartOffSet { get; set; }
        private string StartFile { get; set; }

        private ISearchResult NowResult { get; set; }
        private int NowOffset { get; set; }
        private string NowFile { get; set; }

        private PvfFileDocument GetPvfDocument(string fielPath)
        {
            this.Documents.TryGetValue(fielPath, out var document);
            return document;
        }

        public async void FindNext(string nowFile, bool replace)
        {
            //Strategy = SearchStrategyFactory.Create(this.Config);

            var StrategyData = await SearchStrategyFactory.Create(this.Config);
            if (StrategyData.IsError)
            {
                AppCore.ShowMsg(StrategyData.Msg);
                return;
            }
            else
            {
                Strategy = StrategyData.Data;
            }

            if (!CheckAllDocumentSearchReasultExist())
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotFindSearchResult"), Config.FindKeyword));
                return;
            }
            if (StartOffSet == null)//第一次搜索
            {
                TheFirstTimeFind(nowFile, replace);
            }
            else
            {
                var pvfFileDocument = this.GetPvfDocument(nowFile);
                FindNext(pvfFileDocument, replace);
            }
        }

        private int FindNext(PvfFileDocument pvfFileDocument, bool replace)
        {
            var editorNowOffSet = pvfFileDocument.GetEditor().TextArea.Caret.Offset;
            if (editorNowOffSet > NowOffset)
            {
                this.NowOffset = pvfFileDocument.GetEditor().TextArea.Caret.Offset;
            }

            var searchResult = this.Strategy.FindNext(pvfFileDocument.Document, NowOffset, pvfFileDocument.Document.TextLength);
            if (searchResult == null)
            {
                var nextDoument = NextPvfFileDocument(pvfFileDocument.FullPath);

                nextDoument.GetEditor().TextArea.Caret.Offset = 0;

                this.NowOffset = nextDoument.GetEditor().TextArea.Caret.Offset;
                return FindNext(nextDoument, replace);
            }
            pvfFileDocument.SearchPanel.SelectResult(searchResult);
            pvfFileDocument.IsActive = true;
            this.NowOffset = searchResult.EndOffset;
            this.NowFile = pvfFileDocument.FullPath;
            pvfFileDocument.SearchPanel.ShowSearchPanel(this.Config, replace);

            if (replace)
            {
                var editor = pvfFileDocument.GetEditor();
                string newText = Strategy.ReplaceNext(editor.Document, searchResult.Offset, searchResult.Length, Config.FindKeyword, Config.ReplaceKeyword, Config.RegularExpression);
                if (!string.IsNullOrEmpty(newText))
                {
                    editor.Select(searchResult.Offset, newText.Length);
                }
            }
            if (StartFile == pvfFileDocument.FullPath && StartOffSet != null && StartOffSet == searchResult.EndOffset)
            {
                StartOffSet = null;
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotFindSearchResult_PleaseSearchAgain2"));
            }
            else
            {
                if (StartOffSet == null)
                {
                    StartOffSet = searchResult.EndOffset;
                    this.StartFile = pvfFileDocument.FullPath;
                }
            }

            return searchResult.EndOffset;
        }

        /// <summary>
        /// 第一次搜索
        /// </summary>
        /// <returns></returns>
        private void TheFirstTimeFind(string filePath, bool replace)
        {
            var pvfFileDocument = GetPvfDocument(filePath);
            if (pvfFileDocument == null) return;

            //第一次搜索时应从当前行的起点开始搜索 所以 先获取当前行的起始便宜
            var editor = pvfFileDocument.GetEditor();
            //如果当前选中区域 是要查找的字符串 则跳到下一个搜索
            var selectedText = editor.SelectedText;
            if (selectedText != null && selectedText == this.Config.FindKeyword)
            {
                NowFile = filePath;
                this.StartOffSet = editor.SelectionStart + editor.SelectionLength;
                this.NowOffset = StartOffSet.Value;
                this.StartFile = filePath;
                if (replace)
                {
                    var document = pvfFileDocument.Document;
                    var selectStartOffset = editor.SelectionStart;
                    string newText = this.Strategy.ReplaceNext(document, editor.SelectionStart, editor.SelectionStart + editor.SelectionLength, Config.FindKeyword, Config.ReplaceKeyword, Config.RegularExpression);
                    if (!string.IsNullOrEmpty(newText))
                    {
                        editor.Select(selectStartOffset, newText.Length);
                    }
                    return;
                }
            }
            else
            {
                this.NowOffset = editor.GetCurrentLineStartOffset();
            }

            FindNext(pvfFileDocument, replace);
        }

        /// <summary>
        /// 检查所有文档 是否有搜索结果
        /// </summary>
        /// <returns></returns>
        private bool CheckAllDocumentSearchReasultExist()
        {
            foreach (var item in this.Documents.Values)
            {
                if (item.DocumentType == PvfFileDocumentType.PVF文档)
                {
                    if (this.Strategy.FindNext(item.Document, 0, item.Document.TextLength) != null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 跳转到下一个文档 用于从 起始偏移开始查找 如果没有找到 则返回第一个文档
        /// </summary>
        /// <param name="nowFilePath"></param>
        /// <returns></returns>
        private PvfFileDocument NextPvfFileDocument(string nowFilePath)
        {
            bool isFind = false;

            if (Config.SearchType == Enums.SearchType.Next)
            {
                foreach (var item in this.Documents.Values)
                {
                    if (isFind)
                    {
                        return item;
                    }
                    if (item.FullPath == nowFilePath)
                    {
                        isFind = true;
                    }
                }
                return Documents.Values.FirstOrDefault();
            }
            else
            {
                //上一个
                var list = Documents.Values.ToList();
                list.Reverse();
                foreach (var item in list)
                {
                    if (isFind)
                    {
                        return item;
                    }
                    if (item.FullPath == nowFilePath)
                    {
                        isFind = true;
                    }
                }
                return list.FirstOrDefault();
            }
        }

        public async void FindAll()
        {
            CreateSearchResultTree treeGroup = new CreateSearchResultTree();
            var StrategyData = await SearchStrategyFactory.Create(this.Config);
            if (StrategyData.IsError)
            {
                AppCore.ShowMsg(StrategyData.Msg);
                return;
            }
            else
            {
                Strategy = StrategyData.Data;
            }
            int num = 0;
            foreach (var item in this.Documents)
            {
                if (item.Value.DocumentType == PvfFileDocumentType.PVF文档)
                {
                    var searchResult = Strategy.FindAll(item.Value.Document, 0, item.Value.Document.TextLength);

                    if (searchResult != null && searchResult.Any())
                    {
                        num += searchResult.Count();
                        treeGroup.Create(item.Key, searchResult);
                    }
                }
            }
            this.AllSearchResultViewModel.Tree = treeGroup.Tree;
            this.AllSearchResultViewModel.IsActive = true;
            string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_AllOpendDocumentFindResultCount"), num);
            await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, msg, Res.Instance.VisualStudioBlendLogo2015Pre_16x));
        }

        internal class CreateSearchResultTree
        {
            public ObservableConcurrentDictionaryEx<string, SearchResultNode> _Tree;

            public ObservableConcurrentDictionaryEx<string, SearchResultNode> Tree
            {
                get
                {
                    return
                      _Tree;
                }
                set
                {
                    _Tree = value;
                }
            }

            public void Create(string filePath, IEnumerable<ISearchResult> searchResult)
            {
                if (Tree == null)
                {
                    Tree = new ObservableConcurrentDictionaryEx<string, SearchResultNode>();
                }
                var trees = Tree;

                var documentBse = AppCore.ViewModelBase.RootDocument.GetDocument(filePath);
                if (!(documentBse is PvfFileDocument pvfFileDocument))
                {
                    return;
                }
                var document = pvfFileDocument.Document;
                if (trees.TryGetValue(filePath, out var value))
                {
                    var source = value.Children;
                    foreach (var item in searchResult)
                    {
                        var key = item.Offset.ToString();
                        if (!source.ContainsKey(key))
                        {
                            var line = document.GetLineByOffset(item.Offset);
                            int startOffset = line.Offset;
                            int column = 0;
                            if (startOffset < item.Offset)
                            {
                                column = item.Offset - startOffset;
                            }
                            source.Add(key, new SearchResultNode(item, document.GetText(line), line.LineNumber, column));
                        }
                    }
                }
                else
                {
                    trees.AddTry(filePath, new SearchResultNode(null, null, 0, 0));
                    var node = trees[filePath];
                    var source = node.Children;
                    foreach (var item in searchResult)
                    {
                        var key = item.Offset.ToString();
                        if (!source.ContainsKey(key))
                        {
                            var line = document.GetLineByOffset(item.Offset);
                            int startOffset = line.Offset;
                            int column = 0;
                            if (startOffset < item.Offset)
                            {
                                column = item.Offset - startOffset;
                            }
                            source.Add(key, new SearchResultNode(item, document.GetText(line), line.LineNumber, column));
                        }
                    }
                }
            }
        }
    }
}