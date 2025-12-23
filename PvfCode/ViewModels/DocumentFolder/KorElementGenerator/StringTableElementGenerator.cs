using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;

using System;

namespace PvfCode.ViewModels.DocumentFolder.KorElementGenerator
{
    internal class StringTableElementGenerator : VisualLineElementGenerator, IDisposable
    {
        private readonly DocumentHighlighter Hig;

        private const string SectionFlag = "Section";
        private const string StringFlag = "String";

        // 缓存高亮结果，避免重复调用
        private int _cachedLineNumber = -1;
        private HighlightedLine _cachedHighlightLine = null;

        public StringTableElementGenerator(DocumentHighlighter hig)
        {
            Hig = hig;
        }

        /// <summary>
        /// 获取高亮行，带缓存
        /// </summary>
        private HighlightedLine GetHighlightLine(int lineNumber)
        {
            if (_cachedLineNumber == lineNumber && _cachedHighlightLine != null)
            {
                return _cachedHighlightLine;
            }

            _cachedLineNumber = lineNumber;
            _cachedHighlightLine = this.Hig.HighlightLine(lineNumber);
            return _cachedHighlightLine;
        }

        public override VisualLineElement ConstructElement(int offset)
        {
            var document = this.CurrentContext.Document;
            DocumentLine endLine = CurrentContext.VisualLine.LastDocumentLine;
            if (endLine.Length > 0)
            {
                var higLine = GetHighlightLine(endLine.LineNumber);
                if (higLine == null || higLine.Sections == null || higLine.Sections.Count != 2)
                {
                    return null;
                }
                if (higLine.Sections[0].Color.Name == SectionFlag)
                {
                    var str = document.GetText(higLine.Sections[0]);
                    if (str.Length > 2)
                    {
                        var index = int.TryParse(str.Substring(1, str.Length - 2), out int result) ? result : -1;
                        return new InlineObjectElement(0, new StringQuote(document.GetText(higLine.Sections[1]), index, SourceType.StringTable));
                    }
                }
            }

            return null;
        }

        public override int GetFirstInterestedOffset(int startOffset)
        {
            if (!AppSetting.Instance.EditConfig.OpenKorStrQuote) return -1;

            DocumentLine endLine = CurrentContext.VisualLine.LastDocumentLine;
            if (endLine.Length > 0)
            {
                var higLine = GetHighlightLine(endLine.LineNumber);
                if (higLine == null || higLine.Sections == null || higLine.Sections.Count != 2)
                {
                    return -1;
                }
                if (higLine.Sections[0].Color.Name == SectionFlag && higLine.Sections[1].Color.Name == StringFlag)
                {
                    return endLine.Offset + endLine.Length;
                }
            }
            return -1;
        }

        public void Dispose()
        {
        }
    }
}