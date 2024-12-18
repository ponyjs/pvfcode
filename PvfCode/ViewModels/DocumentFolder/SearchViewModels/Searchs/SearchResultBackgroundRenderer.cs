using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Rendering;
using System;

using System.Linq;
using System.Windows.Media;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs
{
    /// <summary>
    /// 搜索结果背景渲染器
    /// </summary>
    internal class SearchResultBackgroundRenderer : IBackgroundRenderer
    {
        private TextSegmentCollection<SearchResult> currentResults = new TextSegmentCollection<SearchResult>();

        /// <summary>
        /// 当前搜索结果
        /// </summary>
        public TextSegmentCollection<SearchResult> CurrentResults
        {
            get { return currentResults; }
        }

        public KnownLayer Layer
        {
            get
            {
                // draw behind selection
                return KnownLayer.Selection;
            }
        }

        public SearchResultBackgroundRenderer()
        {
            MarkerBrush = Brushes.LightGreen;
            MarkerPen = null;
            MarkerCornerRadius = 3.0;
        }

        public Brush MarkerBrush { get; set; }
        public Pen MarkerPen { get; set; }
        public double MarkerCornerRadius { get; set; }

        public void Draw(TextView textView, DrawingContext drawingContext)
        {
            if (textView == null)
                throw new ArgumentNullException("textView");
            if (drawingContext == null)
                throw new ArgumentNullException("drawingContext");

            if (currentResults == null || !textView.VisualLinesValid)
                return;

            var visualLines = textView.VisualLines;
            if (visualLines.Count == 0)
                return;

            int viewStart = visualLines.First().FirstDocumentLine.Offset;
            int viewEnd = visualLines.Last().LastDocumentLine.EndOffset;
            MarkerBrush = (SolidColorBrush)textView.FindResource("SearchResultMarkerBrush");

            Brush markerBrush = MarkerBrush;

            Pen markerPen = MarkerPen;
            double markerCornerRadius = MarkerCornerRadius;
            double markerPenThickness = markerPen != null ? markerPen.Thickness : 0;

            foreach (SearchResult result in currentResults.FindOverlappingSegments(viewStart, viewEnd - viewStart))
            {
                BackgroundGeometryBuilder geoBuilder = new BackgroundGeometryBuilder();
                geoBuilder.AlignToWholePixels = true;
                geoBuilder.BorderThickness = markerPenThickness;
                geoBuilder.CornerRadius = markerCornerRadius;
                geoBuilder.AddSegment(textView, result);
                Geometry geometry = geoBuilder.CreateGeometry();
                if (geometry != null)
                {
                    drawingContext.DrawGeometry(markerBrush, markerPen, geometry);
                }
            }
        }

        public void Clear()
        {
            this.currentResults = null;
            currentResults = new TextSegmentCollection<SearchResult>();
        }
    }
}