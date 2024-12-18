using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Rendering;
using System;
using System.Windows.Media;

namespace PvfCode.ViewModels.DocumentFolder.OffsetColorizers
{
    /// <summary>
    /// 标记同音词
    /// </summary>
    public class MarkSameWord : DocumentColorizingTransformer
    {
        private  string _selectedText;

   
        public void SetSelectedText(string text)
        {
            this._selectedText = text;
        }
        protected override void ColorizeLine(DocumentLine line)
        {
            if (string.IsNullOrEmpty(_selectedText))
            {
                return;
            }

            SolidColorBrush brush = (SolidColorBrush)App.Current.FindResource("EditorSelectionBrush");

            int lineStartOffset = line.Offset;
            string text = CurrentContext.Document.GetText(line);
            int start = 0;
            int index;

            while ((index = text.IndexOf(_selectedText, start, StringComparison.Ordinal)) >= 0)
            {
                ChangeLinePart(
                  lineStartOffset + index, // startOffset
                  lineStartOffset + index + _selectedText.Length, // endOffset
                  element => element.TextRunProperties.SetBackgroundBrush(brush));
                start = index + 1; // search for next occurrence
            }
        }
    }
}