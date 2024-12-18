using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace PvfCode.ViewModels.DocumentFolder
{
    /// <summary>
    /// 编辑器扩展类
    /// </summary>
    internal static class TextEditorExtension
    {
        public static Point TransformFromDevice(this Point point, Visual visual)
        {
            Matrix matrix = PresentationSource.FromVisual(visual).CompositionTarget.TransformFromDevice;
            return matrix.Transform(point);
        }
        /// <summary>
        /// 注释 高亮名称
        /// </summary>
        private const string CommentHightName = "Comment";

        /// <summary>
        /// 获取插入符号所在行
        /// </summary>
        /// <param name="editor"></param>
        /// <returns></returns>
        internal static DocumentLine GetCaretDocumentLine(this TextEditLib.TextEdit editor)
        {
            int offset = editor.CaretOffset;
            return editor.Document.GetLineByOffset(offset);
        }
        internal static int GetCurrentLineStartOffset(this TextEditLib.TextEdit editor)
        {
            var line = GetCaretDocumentLine(editor);
            if (line == null) return 0;
            return line.Offset;
        }
        /// <summary>
        /// 获取插入符号所在行的 所有高亮节点
        /// </summary>
        /// <param name="editor"></param>
        /// <returns></returns>
        public static IList<HighlightedSection> GetCarteHighlightedSections(this TextEditLib.TextEdit editor)
        {
            List<HighlightedSection> sections = new List<HighlightedSection>();
            var line = GetCaretDocumentLine(editor);
            if (line == null) return sections;

            IHighlighter highlighter = (IHighlighter)editor.TextArea.GetService(typeof(IHighlighter));
            var highlightLine = highlighter.HighlightLine(line.LineNumber);
            if (highlightLine == null) return sections;
            return highlightLine.Sections;
        }

        public static bool IsInComment(this TextEditLib.TextEdit editor, int line, int column)
        {
            IHighlighter highlighter = (IHighlighter)editor.TextArea.GetService(typeof(IHighlighter));
            if (highlighter == null)
                return false;
            int off = editor.Document.GetOffset(line, column);
            HighlightedLine result = highlighter.HighlightLine(editor.Document.GetLineByNumber(line).LineNumber);
            return result.Sections.Any(s => s.Offset <= off && s.Offset + s.Length >= off && s.Color.Name == "Comment");
        }
    }
}