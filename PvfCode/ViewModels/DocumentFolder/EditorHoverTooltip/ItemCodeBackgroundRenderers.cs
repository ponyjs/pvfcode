using ICSharpCode.AvalonEdit.Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip.ItemCodeHoverTooltip
{
    /// <summary>
    /// 物品代码背景渲染
    /// </summary>
    public class ItemCodeBackgroundRenderers : IBackgroundRenderer
    {
        /// <summary>
        /// 代码文本段
        /// </summary>
        public ICSharpCode.AvalonEdit.Document.TextSegment? ItemTextSegment { get; set; }

        public KnownLayer Layer
        {
            get { return KnownLayer.Selection; }
        }

        public void Draw(TextView textView, DrawingContext drawingContext)
        {
            if (ItemTextSegment == null)
            {
                return;
            }
            var brush = new SolidColorBrush(Color.FromArgb(0x40, 0, 0, 0xFF));
            brush.Freeze();
            //var point = document.GetLocation(line.Offset);
            //TextViewPosition startViewPos = new TextViewPosition(point);
            //Point foldStartPos = textView.GetVisualPosition(startViewPos, VisualYPosition.LineBottom);
            //drawingContext.DrawRectangle(brush, null, new Rect(foldStartPos, new Size(textView.ActualWidth, 21.6)));
            foreach (var rect in BackgroundGeometryBuilder.GetRectsForSegment(textView, ItemTextSegment))
            {
                brush.Freeze();

                drawingContext.DrawRectangle(brush, null,
         new Rect(rect.Location, new Size(rect.Width, rect.Height)));
            }
        }
    }
}