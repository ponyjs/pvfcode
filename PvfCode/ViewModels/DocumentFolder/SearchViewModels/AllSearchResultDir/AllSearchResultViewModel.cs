using DevExpress.Mvvm;
using DevExpress.Xpf.Grid;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs;
using PvfCode.ViewModels.TreeFolder;
using System.Collections;
using System.Collections.Generic;
using Utools;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels.AllSearchResultDir
{
    /// <summary>
    /// 文档搜索 全部 的结果 ViewModel
    /// </summary>
    public class AllSearchResultViewModel : ViewModelBase
    {
        public string Test { get; set; } = "asdf";

        public bool IsActive
        {
            get { return GetProperty(() => IsActive); }

            set { SetProperty(() => IsActive, value); }
        }

        public delegate TreeListNode ContentToNode(object obj);

        public ContentToNode ContentToNodeMethods { get; set; }

        public void Clear()
        {
            this.Tree?.Clear();
        }

        public AllSearchResultViewModel()
        {
            ChildNodesSelector = new PVfTreeChildrenSelector(GetChildItemsInFolder);
        }

        public ObservableConcurrentDictionaryEx<string, SearchResultNode> _Tree;

        public ObservableConcurrentDictionaryEx<string, SearchResultNode> Tree
        {
            get
            {
                return _Tree;
            }
            set
            {
                _Tree = value;
                this.RaisePropertyChanged(nameof(Tree));
            }
        }

        public KeyValuePair<string, SearchResultNode>? FocusRow
        {
            get { return GetProperty(() => FocusRow); }
            set { SetProperty(() => FocusRow, value, FocusRowChanged); }
        }

        private void FocusRowChanged()
        {
            if (FocusRow == null)
            {
                return;
            }
            var node = ContentToNodeMethods(FocusRow);
            if (node != null)
            {
                if (node.ParentNode == null)
                {
                    return;
                }
                var document = AppCore.ViewModelBase.RootDocument.GetDocument(((KeyValuePair<string, SearchResultNode>)node.ParentNode.Content).Key);
                if (document != null && document is PvfFileDocument doc)
                {
                    document.IsActive = true;
                    if (!doc.SearchPanel.SelectResult(FocusRow.Value.Value.SearchResult))
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotFindSearchResult_PleaseSearchAgain"));
                    }
                }
            }
        }

        public PVfTreeChildrenSelector ChildNodesSelector { get; set; }

        private IEnumerable GetChildItemsInFolder(object obj)
        {
            if (obj == null) return null;
            KeyValuePair<string, SearchResultNode> item = (KeyValuePair<string, SearchResultNode>)obj;

            return item.Value.Children;
        }

        public void AddResult(string filePath, IEnumerable<ISearchResult> searchResult)
        {
            Tree = null;

            var trees = new ObservableConcurrentDictionaryEx<string, SearchResultNode>();
            var pvfFileDocument = AppCore.ViewModelBase.RootDocument.GetDocument(filePath);
            if (!(pvfFileDocument is PvfFileDocument doc))
            {
                return;
            }
            var document = doc.Document;
            var editor = doc.GetEditor();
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
            this.Tree = trees;
            this.Tree.NotifyObserversOfChange();

            this.IsActive = true;
        }
    }
}