using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Windows.Shapes;

namespace PvfCode.ViewModels.DocumentFolder.AniNpkLineElement
{
    /// <summary>
    /// ani 的Npk 提示
    /// </summary>
    public class AniNpkElementGenerator : VisualLineElementGenerator, IDisposable
    {
        private readonly IHighlighter CurrenHighlighter;
        private const string SectionName = "String";
        private const string Extension = ".img";

        // 缓存高亮结果，避免重复调用
        private int _cachedLineNumber = -1;
        private HighlightedLine _cachedHighlightLine = null;

        public AniNpkElementGenerator(IHighlighter currenHighlighter)
        {
            CurrenHighlighter = currenHighlighter;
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
            _cachedHighlightLine = this.CurrenHighlighter.HighlightLine(lineNumber);
            return _cachedHighlightLine;
        }

        public override VisualLineElement ConstructElement(int offset)
        {
            var line = CurrentContext.Document.GetLineByOffset(offset);
            if (CurrentContext.TextView.GetLineIsCollapsed(line.LineNumber)) return null;//如果该行已经折叠 则不要绘制
            var higLine = GetHighlightLine(line.LineNumber);

            if (higLine != null && higLine.Sections != null && higLine.Sections.Count > 0)
            {
                var section = higLine.Sections[higLine.Sections.Count - 1];
                if (section.Color.Name == SectionName)
                {
                    string text = CurrentContext.Document.GetText(section).Replace("`", string.Empty);
                    if (System.IO.Path.GetExtension(text).ToLower() == Extension && offset == line.EndOffset)
                    {
                        var nextLine = line.NextLine;
                        if (nextLine != null)
                        {
                            // 下一行不使用缓存，因为是不同的行
                            var nextHigLine = CurrenHighlighter.HighlightLine(nextLine.LineNumber);
                            if (nextHigLine != null && nextHigLine.Sections != null && nextHigLine.Sections.Count == 1)
                            {
                                var nexeSection = nextHigLine.Sections[0];
                                if (nexeSection.Color.Name == "Digits")
                                {
                                    int index = int.TryParse(CurrentContext.Document.GetText(nexeSection), out int val) ? val : -1;
                                    return new InlineObjectElement(0, new ImgRightVirtualLineView(new KeyValuePair<string, int>(text, index)));
                                }
                            }
                        }
                    }
                }
            }
            return null;
        }

        public override int GetFirstInterestedOffset(int startOffset)
        {
            if (CurrentContext.TextView.GetLineIsCollapsed(CurrentContext.VisualLine.LastDocumentLine.LineNumber)) return -1;//如果该行已经折叠 则不要绘制

            Check(startOffset, out int offset);
            return offset;
        }

        private bool Check(int startOffset, out int offset)
        {
            DocumentLine endLine = CurrentContext.VisualLine.LastDocumentLine;

            if (endLine.Length > 0)
            {
                var higLine = GetHighlightLine(endLine.LineNumber);

                if (higLine != null && higLine.Sections != null && higLine.Sections.Count > 0)
                {
                    var section = higLine.Sections[higLine.Sections.Count - 1];
                    if (section.Color.Name == SectionName)
                    {
                        string text = CurrentContext.Document.GetText(section).Replace("`", string.Empty);
                        if (System.IO.Path.GetExtension(text).ToLower() == Extension)
                        {
                            offset = endLine.Offset + endLine.Length;
                            return true;
                        }
                    }
                }
            }
            offset = -1;
            return false;
        }

        public void Dispose()
        {
        }
    }
}