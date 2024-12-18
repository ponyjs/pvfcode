using ICSharpCode.AvalonEdit.Document;
using System;
using System.Collections.Generic;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs
{
    /// <summary>
    /// 搜索算法 基本接口
    /// </summary>
    public interface ISearchStrategy : IEquatable<ISearchStrategy>
    {
        /// <summary>
        /// 查找给定ITextSource和给定范围中的所有匹配项。
        /// </summary>
        /// <remarks>
        /// 这个方法必须是线程安全实现的。
        /// 结果中的所有段必须在给定的范围内，并且必须按顺序返回
        /// (例如，如果返回两个结果，第一个结果的EndOffset必须小于或等于第二个结果的StartOffset)。
        /// </remarks>
        IEnumerable<ISearchResult> FindAll(ITextSource document, int offset, int length);

        /// <summary>
        /// 在给定的ITextSource和给定的范围中查找下一个匹配项。
        /// </summary>
        /// <remarks>这个方法必须是线程安全实现的。</remarks>
        ISearchResult FindNext(ITextSource document, int offset, int length);

        /// <summary>
        /// 替换全部 返回替换数量
        /// </summary>
        /// <param name="document"></param>
        /// <param name="replaceText"></param>
        int ReplaceAll(IDocument document, SearchConfig config);

        string ReplaceNext(IDocument document, int startOffset, int length, string findKeyword, string replaceText, bool useRegularExpression);
    }
}