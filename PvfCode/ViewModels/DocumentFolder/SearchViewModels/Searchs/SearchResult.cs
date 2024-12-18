using ICSharpCode.AvalonEdit.Document;
using System.Text.RegularExpressions;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs
{
    public class SearchResult : TextSegment, ISearchResult
    {
        public Match Data { get; set; }

        public string ReplaceWith(string replacement)
        {
            return Data.Result(replacement);
        }
    }
}