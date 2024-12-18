using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace ViewModels.DocumentFolder.OffsetColorizers
{
    /// <summary>
    /// 超链接 移入效果
    /// </summary>
    public class LinkHoverStyle : ICSharpCode.AvalonEdit.Rendering.DocumentColorizingTransformer
    {
        public readonly TextSegment TextSeg;

        public LinkHoverStyle(TextSegment textSeg)
        {
            TextSeg = textSeg;
        }

        protected override void ColorizeLine(DocumentLine line)
        {
            if (line.Offset <= this.TextSeg.StartOffset && line.EndOffset >= TextSeg.EndOffset)
            {
                base.ChangeLinePart(TextSeg.StartOffset,
                       TextSeg.EndOffset, ApplyChanges);
            }
        }

        private void ApplyChanges(VisualLineElement element)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#5191c5"));
            brush.Freeze();
            //element.TextRunProperties.SetBackgroundBrush(BackBrush);
            element.TextRunProperties.SetForegroundBrush(brush);
            element.TextRunProperties.SetTextDecorations(TextDecorations.Underline);
        }
    }
}