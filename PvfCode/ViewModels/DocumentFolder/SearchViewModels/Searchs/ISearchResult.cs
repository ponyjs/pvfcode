using ICSharpCode.AvalonEdit.Document;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs
{
    /// <summary>
    /// 表示搜索结果
    /// </summary>
    public interface ISearchResult : ISegment
    {
        /// <summary>
        /// 将替换字符串的部分替换为匹配中的部分。
        /// </summary>
        string ReplaceWith(string replacement);
    }
}