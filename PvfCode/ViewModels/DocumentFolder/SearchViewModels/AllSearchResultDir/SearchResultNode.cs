using PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs;
using Utools;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels.AllSearchResultDir
{
    public class SearchResultNode
    {
        public SearchResultNode(ISearchResult searchResult, string text, int lineNumber, int column)
        {
            this.SearchResult = searchResult;
            this.Text = text;
            this.LineNumber = lineNumber;
            this.Column = column;
        }
        public string Text { get; set; }
        /// <summary>
        /// 行
        /// </summary>
        public int LineNumber { get; set; }
        /// <summary>
        /// 列
        /// </summary>
        public int Column { get; set; }
        public ISearchResult SearchResult { get; set; }

        private ObservableConcurrentDictionaryEx<string, SearchResultNode> _Children;

        /// <summary>
        /// 子节点
        /// </summary>
        public ObservableConcurrentDictionaryEx<string, SearchResultNode> Children
        {
            get
            {
                if (_Children == null) _Children = new();
                return _Children;
            }
            set { _Children = value; }
        }

    }
}