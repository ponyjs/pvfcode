using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Document;

using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.ViewModels.DocumentFolder.Foldings.FoldingEnitys;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

using System.Windows.Media;

namespace PvfCode.ViewModels.DocumentFolder.BackgroundRenderers
{
    //参考文档 https://stackoverflow.com/questions/63022892/avalonedit-getting-visual-position-for-ibackgroundrenderer
    /// <summary>
    /// 折叠参考线
    /// </summary>
    public class FoldingGuideLines : IBackgroundRenderer
    {
        private readonly FoldingManager FoldingManager;

        public delegate TextSegment? GetVisibleOffsetDelegate();

        /// <summary>
        /// 获取可见偏移
        /// </summary>
        public GetVisibleOffsetDelegate GetVisibleOffset;

        public FoldingGuideLines(FoldingManager foldingManager, GetVisibleOffsetDelegate getVisibleOffsetDelegate)
        {
            FoldingManager = foldingManager;
            this.GetVisibleOffset = getVisibleOffsetDelegate;
        }

        public KnownLayer Layer
        {
            get
            {
                // draw behind selection
                return KnownLayer.Selection;
            }
        }

        public void Draw(TextView textView, DrawingContext drawingContext)
        {
            if (!AppSetting.Instance.EditConfig.UseFoldingGuideLines) return;
            if (FoldingManager == null) return;
            if (FoldingManager.foldings == null) return;
            if (!FoldingManager.foldings.Any()) return;
            if (textView == null) return;
            if (drawingContext == null) return;
            if (!textView.VisualLinesValid) { return; }

            try
            {
                ReadOnlyCollection<VisualLine> visualLines = textView.VisualLines;
                if (visualLines.Count == 0) { return; }

                //仅绘制当前可见区域！以此来提高性能
                //var source = GetSource(visualLines);
                //if (source == null)
                //{
                //    return;
                //}
                int viewStart = visualLines.First().FirstDocumentLine.Offset;
                int viewEnd = visualLines.Last().LastDocumentLine.EndOffset;
                var source2 = this.FoldingManager.foldings.FindOverlappingSegments(viewStart, viewEnd - viewStart);
                if (source2 == null) { return; }
                foreach (FoldingSection fold in source2.Where(it => !it.IsFolded))
                {
                    #region 修复此问题 折叠引导线错误.Draw

                    if (fold.StartOffset < 0 || fold.StartOffset > textView.Document.TextLength)
                    {
                        continue;
                    }
                    if (fold.EndOffset < 0 || fold.EndOffset > textView.Document.TextLength)
                    {
                        continue;
                    }

                    #endregion 修复此问题 折叠引导线错误.Draw

                    DocumentLine startLine = textView.Document.GetLineByOffset(fold.StartOffset);
                    ISegment whitespace = TextUtilities.GetLeadingWhitespace(textView.Document, startLine);

                    ////if (whitespace.Length == 0) { continue; } 第一行不折叠

                    DocumentLine endLine = textView.Document.GetLineByOffset(fold.EndOffset);

                    TextLocation foldStart = textView.Document.GetLocation(whitespace.EndOffset);
                    TextLocation foldEnd = textView.Document.GetLocation(textView.Document.GetOffset(endLine.LineNumber, foldStart.Column));

                    TextViewPosition startViewPos = new TextViewPosition(foldStart);
                    TextViewPosition endViewPos = new TextViewPosition(foldEnd);

                    Point foldStartPos = textView.GetVisualPosition(startViewPos, VisualYPosition.LineBottom);
                    Point foldEndPos = textView.GetVisualPosition(endViewPos, VisualYPosition.LineMiddle);

                    foldStartPos -= textView.ScrollOffset;
                    foldEndPos -= textView.ScrollOffset;
                    //foldEndPos.Y -= 3;

                    //foldStartPos.X += 3;

                    Brush brush = AppSetting.Instance.EditConfig.GetFoldingGuideLineBrush(whitespace.Length);
                    //brush.Freeze();
                    Pen dashPen = new Pen()
                    {
                        DashStyle = new DashStyle()
                        {
                            Dashes = new DoubleCollection() { 0, 2 },
                        },
                        //Thickness = ActualHeight / 2,
                        Brush = brush,
                        Thickness = 1
                    };

                    dashPen.Freeze();
                    // New point created to avoid issues with nested folds causing slanted lines

                    drawingContext.DrawLine(dashPen, foldStartPos, new Point(foldStartPos.X, foldEndPos.Y));
                    //break;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "折叠引导线错误.Draw");
            }
        }

        private IEnumerable<FoldingSection> GetSource(ReadOnlyCollection<VisualLine> visualLines)
        {
            try
            {
                int viewStart = visualLines.First().FirstDocumentLine.Offset;
                int viewEnd = visualLines.Last().LastDocumentLine.EndOffset;
                //有一个问题 如果某个折叠段在可见范围内但未折叠会被绘制 这会影响性能！

                return FoldingManager.AllFoldings.
                   Where(f => !f.IsFolded && (f.StartOffset >= viewStart && f.StartOffset <= viewEnd ||

                   (f.EndOffset >= viewStart && f.StartOffset <= viewEnd))

                   );
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "FoldingGuideLines.GetSource");
                return null;
            }
        }
    }
}