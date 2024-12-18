using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace PvfCode.ViewModels.DocumentFolder.BackgroundRenderers
{
    public class ErrorMarkerService : IBackgroundRenderer, IVisualLineTransformer
    {
        private readonly TextEditorBase Editor;
        private const string PathFlag = "FilePath";

        public ErrorMarkerService(TextEditorBase textEditorBase)
        {
            Editor = textEditorBase;
        }

        public KnownLayer Layer
        {
            get { return KnownLayer.Selection; }
        }

        public void Draw(TextView textView, DrawingContext drawingContext)
        {
            return;
            var visualLines = textView.VisualLines;
            if (visualLines.Count == 0) return;
            var StartLine = visualLines.FirstOrDefault().FirstDocumentLine;
            if (StartLine == null) return;
            int endLineNumber = visualLines.Last().LastDocumentLine.LineNumber;
            var hig = this.Editor.GetDocumentHighlighter;

            while (StartLine != null)
            {
                if (StartLine.Length == 0)
                {
                    StartLine = StartLine.NextLine;
                    if (StartLine == null || StartLine.LineNumber >= endLineNumber)
                    {
                        break;
                    }
                    continue;
                }
                var higLine = hig.HighlightLine(StartLine.LineNumber);
                if (higLine == null || higLine.Sections == null || higLine.Sections.Count == 0)
                {
                    StartLine = StartLine.NextLine;
                    if (StartLine == null || StartLine.LineNumber >= endLineNumber)
                    {
                        break;
                    }
                    continue;
                }
                foreach (var item in higLine.Sections)
                {
                    if (item.Color.Name == PathFlag)
                    {
                        //绘制
                        foreach (Rect r in BackgroundGeometryBuilder.GetRectsForSegment(textView, item))
                        {
                            Point startPoint = r.BottomLeft;
                            Point endPoint = r.BottomRight;
                            var color = AppSetting.Instance.ToColor("#FF001E");
                            var usedPen = new Pen(color, 1);
                            usedPen.Freeze();
                            const double offset = 2.5;

                            int count = Math.Max((int)((endPoint.X - startPoint.X) / offset) + 1, 4);

                            var geometry = new StreamGeometry();

                            using (StreamGeometryContext ctx = geometry.Open())
                            {
                                ctx.BeginFigure(startPoint, false, false);
                                ctx.PolyLineTo(CreatePoints(startPoint, endPoint, offset, count).ToArray(), true, false);
                            }

                            geometry.Freeze();

                            drawingContext.DrawGeometry(Brushes.Transparent, usedPen, geometry);
                            break;
                        }
                    }
                }

                StartLine = StartLine.NextLine;
                if (StartLine == null || StartLine.LineNumber >= endLineNumber)
                {
                    break;
                }
            }
            var rg = 1;
        }

        private IEnumerable<Point> CreatePoints(Point start, Point end, double offset, int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return new Point(start.X + (i * offset), start.Y - ((i + 1) % 2 == 0 ? offset : 0));
            }
        }

        public void Transform(ITextRunConstructionContext context, IList<VisualLineElement> elements)
        {
        }
    }
}