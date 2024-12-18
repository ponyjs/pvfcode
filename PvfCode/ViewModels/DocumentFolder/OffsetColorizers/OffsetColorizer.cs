using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.AvalonEdit.Rendering;
using System.Windows.Media;

//文档 https://stackoverflow.com/questions/11893962/avalonedit-how-to-programmatically-change-background-of-a-text
namespace PvfCode.ViewModels.DocumentFolder.OffsetColorizers
{
    public class ColorizeAvalonEditDiffLines2 : ICSharpCode.AvalonEdit.Rendering.DocumentColorizingTransformer
    {
        //private const string LeftColor = "#3c0000";
        //private const string RightColor = "#15352c";

        private readonly SolidColorBrush BackBrush;

        /// <summary>
        /// 另一个文档
        /// </summary>
        private readonly TextDocument OtherDocument;

        private TextArea _textArea;

        /// <summary>
        /// 是否仅比较行
        /// </summary>
        private readonly bool UseDiffLine;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="otherDocument"></param>
        public ColorizeAvalonEditDiffLines2(TextDocument otherDocument, bool isLeft, bool useDiffLine, SolidColorBrush leftBackBrush, SolidColorBrush rightBackBrush)
        {
            //this._textArea = textArea;
            this.OtherDocument = otherDocument;

            BackBrush = isLeft ? leftBackBrush : rightBackBrush;
            this.UseDiffLine = useDiffLine;
        }

        protected override void ColorizeLine(ICSharpCode.AvalonEdit.Document.DocumentLine line)
        {
            if (UseDiffLine)
            {
                DiffLine(line);
            }
            else
            {
                DiffAll(line);
            }
        }

        /// <summary>
        /// 差异比较 行
        /// </summary>
        /// <param name="line"></param>
        private void DiffLine(ICSharpCode.AvalonEdit.Document.DocumentLine line)
        {
            int lineNumber = line.LineNumber;
            string text = CurrentContext.Document.GetText(line);

            if (OtherDocument.Lines.Count >= lineNumber)
            {
                var otherText = OtherDocument.GetText(OtherDocument.GetLineByNumber(lineNumber));
                if (text != otherText)
                {
                    SetColor(text, line);
                }
            }
            else
            {
                SetColor(text, line);
            }
        }

        /// <summary>
        /// 差异比较 精确
        /// </summary>
        /// <param name="line"></param>
        private void DiffAll(ICSharpCode.AvalonEdit.Document.DocumentLine line)
        {
            int lineNumber = line.LineNumber;
            string text = CurrentContext.Document.GetText(line);

            var otherLines = this.OtherDocument.Lines;
            var otherLineCount = otherLines.Count;

            if (otherLineCount >= lineNumber)
            {
                var otherText = OtherDocument.GetText(OtherDocument.GetLineByNumber(lineNumber));
                if (text != otherText)
                {
                    SetColor(text, line, otherText);
                }
            }
            else if (otherLineCount < lineNumber)
            {
                SetColor(text, line);
            }
        }

        private void SetColor(string text, DocumentLine line, string otherText)
        {
            int lineStartOffset = line.Offset;
            if (line.Length == 0)
            {
                return;
            }
            if (string.IsNullOrEmpty(otherText))
            {
                base.ChangeLinePart(lineStartOffset,
                lineStartOffset + text.Length, ApplyChanges);
                return;
            }
            int textLength = text.Length;
            int otherTextLength = otherText.Length - 1;
            int startOffset = line.Offset;
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (i > otherTextLength)
                {
                    base.ChangeLinePart(startOffset, startOffset + 1, ApplyChanges);
                }
                else
                {
                    var l = text[i]; var r = otherText[i];
                    if (l != r)
                    {
                        base.ChangeLinePart(startOffset, startOffset + 1, ApplyChanges);
                    }
                }
                startOffset++;
            }
        }

        private void SetColor(string text, DocumentLine line)
        {
            if (line.Length == 0)
            {
                return;
            }
            int startOffset = line.Offset;
            //base.CurrentContext.VisualLine.dr
            base.ChangeLinePart(startOffset,
                   startOffset + line.Length, ApplyChanges);
        }

        private void ApplyChanges(VisualLineElement element)
        {
            //element.TextRunProperties.SetBackgroundBrush(BackBrush);
            element.BackgroundBrush = BackBrush;
        }
    }
}