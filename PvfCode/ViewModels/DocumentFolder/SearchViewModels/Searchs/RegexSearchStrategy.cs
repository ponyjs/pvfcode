using ICSharpCode.AvalonEdit.Document;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Documents;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs
{
    /// <summary>
    /// 正则表达式搜索策略
    /// </summary>
    public class RegexSearchStrategy : ISearchStrategy
    {
        private readonly Regex searchPattern;
        private readonly bool matchWholeWords;

        public RegexSearchStrategy(Regex searchPattern, bool matchWholeWords)
        {
            if (searchPattern == null)
                throw new ArgumentNullException("searchPattern");
            this.searchPattern = searchPattern;
            this.matchWholeWords = matchWholeWords;
        }

        public IEnumerable<ISearchResult> FindAll(ITextSource document, int offset, int length)
        {
            int endOffset = offset + length;

            foreach (Match result in searchPattern.Matches(document.Text))
            {
                int resultEndOffset = result.Length + result.Index;
                if (offset > result.Index || endOffset < resultEndOffset)
                    continue;
                if (matchWholeWords && (!IsWordBorder(document, result.Index) || !IsWordBorder(document, resultEndOffset)))
                    continue;
                yield return new SearchResult { StartOffset = result.Index, Length = result.Length, Data = result };
            }
        }

        private static bool IsWordBorder(ITextSource document, int offset)
        {
            return TextUtilities.GetNextCaretPosition(document, offset - 1, LogicalDirection.Forward, CaretPositioningMode.WordBorder) == offset;
        }

        public ISearchResult FindNext(ITextSource document, int offset, int length)
        {
            return FindAll(document, offset, length).FirstOrDefault();
        }

        public bool Equals(ISearchStrategy other)
        {
            var strategy = other as RegexSearchStrategy;
            return strategy != null &&
                strategy.searchPattern.ToString() == searchPattern.ToString() &&
                strategy.searchPattern.Options == searchPattern.Options &&
                strategy.searchPattern.RightToLeft == searchPattern.RightToLeft;
        }

        public int ReplaceAll(IDocument document, SearchConfig config)
        {
            int replaceCount = 0;
            if (string.IsNullOrEmpty(document.Text))
            {
                return replaceCount;
            }
            int offset = 0;
            string replaceText = Transform(config.ReplaceKeyword);

            foreach (Match match in searchPattern.Matches(document.Text))
            {
                replaceCount++;
                if (config.RegularExpression)
                {
                    string newText = searchPattern.Replace(match.Value, Transform( config.ReplaceKeyword));
                    document.Replace(offset + match.Index, match.Length, newText);
                    offset += newText.Length - match.Length;
                }
                else
                {
                    document.Replace(offset + match.Index, match.Length, replaceText);
                    offset += replaceText.Length - match.Length;
                }
            }
            return replaceCount;
        }

        public string ReplaceNext(IDocument document, int startOffset, int length, string findKeyWord, string replaceText, bool useRegularExpression)
        {
            if (useRegularExpression)
            {
                string text = document.GetText(startOffset, length);
                //Regex reg = new Regex(findKeyWord);
                string newText = searchPattern.Replace(text, Transform( replaceText));
                document.Replace(startOffset, length, newText);
                return newText;
            }
            else
            {
                replaceText = Transform(replaceText);
                document.Replace(startOffset, length, replaceText);
                return replaceText;
            }
        }

        public static string Transform(string data)
        {
            var result = data;
            const char nullChar = (char)0;
            const char cr = (char)13;
            const char lf = (char)10;
            const char tab = (char)9;

            result = result.Replace("\\r\\n", Environment.NewLine);
            result = result.Replace("\\r", cr.ToString());
            result = result.Replace("\\n", lf.ToString());
            result = result.Replace("\\t", tab.ToString());
            result = result.Replace("\\0", nullChar.ToString());

            return result;
        }
    }
}