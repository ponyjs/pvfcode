using ICSharpCode.AvalonEdit.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace PvfCode.ViewModels.DocumentFolder.BackgroundRenderers
{
    /// <summary>
    /// 差异比较器 背景着色
    /// </summary>
    internal class DiffBackGroundRenderer : IBackgroundRenderer
    {
        //private readonly TextEditor Editor;
        public IEnumerable<int> DiffLineNumbers { get; set; }

        public DiffBackGroundRenderer()
        {
            DiffLineNumbers = new List<int>();
            //this.Editor = editor;
        }

        public KnownLayer Layer
        {
            get { return KnownLayer.Selection; }
        }

        public void Draw(TextView textView, DrawingContext drawingContext)
        {
            if (textView == null) return;
            if (this.DiffLineNumbers == null) return;

            var document = textView.Document;
            int lineNumberMax = document.LineCount;
            if (lineNumberMax <= 0)
            {
                return;
            }
            int masx = this.DiffLineNumbers.Count();
            var brush = new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0xFF));
            foreach (var line in document.Lines)
            {
                int lineNumber = line.LineNumber;
                if (this.DiffLineNumbers.Contains(lineNumber))
                {
                    if (!string.IsNullOrEmpty(document.GetText(line)))
                    {
                        brush.Freeze();
                        //var point = document.GetLocation(line.Offset);
                        //TextViewPosition startViewPos = new TextViewPosition(point);
                        //Point foldStartPos = textView.GetVisualPosition(startViewPos, VisualYPosition.LineBottom);
                        //drawingContext.DrawRectangle(brush, null, new Rect(foldStartPos, new Size(textView.ActualWidth, 21.6)));
                        foreach (var rect in BackgroundGeometryBuilder.GetRectsForSegment(textView, line))
                        {
                            brush.Freeze();

                            drawingContext.DrawRectangle(brush, null,
                     new Rect(rect.Location, new Size(textView.ActualWidth, rect.Height)));
                        }
                    }
                }
            }
        }
    }
}