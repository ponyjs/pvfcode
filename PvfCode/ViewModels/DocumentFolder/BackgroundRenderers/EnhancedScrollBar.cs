using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.ViewModels.DocumentFolder.TextMarker;

namespace PvfCode.ViewModels.DocumentFolder.BackgroundRenderers
{
    /// <summary>
    /// Scrollbar that shows markers.
    /// </summary>
    [TextEditorService]
    public class EnhancedScrollBar : IDisposable
    {
        private readonly TextEditor editor;
        private readonly TextMarkerService textMarkerService;

        //readonly IChangeWatcher changeWatcher;
        private TrackAdorner trackAdorner;

        public EnhancedScrollBar(TextEditor editor, TextMarkerService textMarkerService)
        {
            if (editor == null)
                throw new ArgumentNullException("editor");
            this.editor = editor;
            this.textMarkerService = textMarkerService;
            //this.changeWatcher = changeWatcher;

            editor.Loaded += editor_Loaded;
            if (editor.IsLoaded)
            {
                editor_Loaded(null, null);
            }
        }

        public void Dispose()
        {
            editor.Loaded -= editor_Loaded;
            if (trackAdorner != null)
            {
                trackAdorner.Remove();
                trackAdorner = null;
            }
        }

        #region Initialize UI

        private bool isUIInitialized;

        private void editor_Loaded(object sender, RoutedEventArgs e)
        {
            if (isUIInitialized)
                return;
            isUIInitialized = true;
            editor.ApplyTemplate();
            var scrollViewer = (ScrollViewer)editor.Template.FindName("PART_ScrollViewer", editor);
            if (scrollViewer == null)
                return;
            scrollViewer.ApplyTemplate();
            var vScrollBar = (ScrollBar)scrollViewer.Template.FindName("PART_VerticalScrollBar", scrollViewer);
            if (vScrollBar == null)
                return;
            Track track = (Track)vScrollBar.Template.FindName("PART_Track", vScrollBar);
            if (track == null)
                return;
            Grid grid = VisualTreeHelper.GetParent(track) as Grid;
            if (grid == null)
                return;
            var layer = AdornerLayer.GetAdornerLayer(grid);
            if (layer == null)
                return;
            trackAdorner = new TrackAdorner(this, grid);
            layer.Add(trackAdorner);
        }

        #endregion Initialize UI

        private static Brush GetBrush(Color markerColor)
        {
            markerColor = System.Windows.Media.Colors.Red;
            SolidColorBrush brush = new SolidColorBrush(markerColor);
            brush.Freeze();
            return brush;
        }

        #region TrackAdorner

        private sealed class TrackAdorner : Adorner
        {
            #region TriangleGeometry

            private static readonly StreamGeometry triangleGeometry = CreateTriangleGeometry();

            private static StreamGeometry CreateTriangleGeometry()
            {
                var triangleGeometry = new StreamGeometry();
                using (var ctx = triangleGeometry.Open())
                {
                    const double triangleSize = 6.5;
                    const double right = (triangleSize * 0.866) / 2;
                    const double left = -right;
                    ctx.BeginFigure(new Point(left, triangleSize / 2), true, true);
                    ctx.LineTo(new Point(left, -triangleSize / 2), true, false);
                    ctx.LineTo(new Point(right, 0), true, false);
                }
                triangleGeometry.Freeze();
                return triangleGeometry;
            }

            #endregion TriangleGeometry

            private readonly TextEditor editor;
            private readonly TextMarkerService textMarkerService;

            public TrackAdorner(EnhancedScrollBar enhanchedScrollBar, Grid trackGrid)
                : base(trackGrid)
            {
                this.editor = enhanchedScrollBar.editor;
                this.textMarkerService = enhanchedScrollBar.textMarkerService;

                this.Cursor = Cursors.Hand;
                this.ToolTip = string.Empty;

                textMarkerService.RedrawRequested += RedrawRequested;
                editor.TextArea.TextView.VisualLinesChanged += VisualLinesChanged;
            }

            public void Remove()
            {
                textMarkerService.RedrawRequested -= RedrawRequested;
                editor.TextArea.TextView.VisualLinesChanged -= VisualLinesChanged;

                var layer = AdornerLayer.GetAdornerLayer(AdornedElement);
                if (layer != null)
                    layer.Remove(this);
            }

            private void RedrawRequested(object sender, EventArgs e)
            {
                InvalidateVisual();
            }

            private void VisualLinesChanged(object sender, EventArgs e)
            {
                InvalidateVisual();
            }

            protected override void OnRender(DrawingContext drawingContext)
            {
                var renderSize = this.RenderSize;
                var document = editor.Document;
                var textView = editor.TextArea.TextView;
                double documentHeight = textView.DocumentHeight;
                foreach (var marker in textMarkerService.TextMarkers)
                {
                    var s = marker.MarkerTypes;
                    if (!IsVisibleInAdorner(marker))
                        continue;
                    var location = document.GetLocation(marker.StartOffset);
                    double visualTop = textView.GetVisualTopByDocumentLine(location.Line);
                    double renderPos = visualTop / documentHeight * renderSize.Height;
                    var brush = GetBrush(marker.MarkerColor);
                    bool isLineOrCircle = false;
                    if ((marker.MarkerTypes & (TextMarkerTypes.LineInScrollBar)) != 0)
                    {
                        drawingContext.DrawRectangle(brush, null, new Rect(3, renderPos - 1, renderSize.Width - 6, 2));
                        isLineOrCircle = true;
                    }
                    if ((marker.MarkerTypes & (TextMarkerTypes.CircleInScrollBar)) != 0)
                    {
                        const double radius = 3;
                        drawingContext.DrawEllipse(brush, null, new Point(renderSize.Width / 2, renderPos), radius, radius);
                        isLineOrCircle = true;
                    }
                    if (!isLineOrCircle)
                    {
                        var translateTransform = new TranslateTransform(6, renderPos);
                        translateTransform.Freeze();
                        drawingContext.PushTransform(translateTransform);

                        if ((marker.MarkerTypes & (TextMarkerTypes.ScrollBarLeftTriangle)) != 0)
                        {
                            var scaleTransform = new ScaleTransform(-1, 1);
                            scaleTransform.Freeze();
                            drawingContext.PushTransform(scaleTransform);
                            drawingContext.DrawGeometry(brush, null, triangleGeometry);
                            drawingContext.Pop();
                        }
                        if ((marker.MarkerTypes & (TextMarkerTypes.ScrollBarRightTriangle)) != 0)
                        {
                            drawingContext.DrawGeometry(brush, null, triangleGeometry);
                        }
                        drawingContext.Pop();
                    }
                }
            }

            private bool IsVisibleInAdorner(ITextMarker marker)
            {
                return (marker.MarkerTypes & (TextMarkerTypes.ScrollBarLeftTriangle | TextMarkerTypes.ScrollBarRightTriangle | TextMarkerTypes.LineInScrollBar | TextMarkerTypes.CircleInScrollBar)) != 0;
            }

            protected override void OnMouseDown(MouseButtonEventArgs e)
            {
                base.OnMouseDown(e);
                var marker = FindNextMarker(e.GetPosition(this));
                if (marker != null)
                {
                    var location = editor.Document.GetLocation(marker.StartOffset);
                    //Use JumpTo() if possible

                    editor.ScrollTo(location.Line, location.Column);
                    e.Handled = true;
                }
            }

            private ITextMarker FindNextMarker(Point mousePos)
            {
                var renderSize = this.RenderSize;
                var document = editor.Document;
                var textView = editor.TextArea.TextView;
                double documentHeight = textView.DocumentHeight;

                ITextMarker bestMarker = null;
                double bestDistance = double.PositiveInfinity;
                foreach (var marker in textMarkerService.TextMarkers)
                {
                    if (!IsVisibleInAdorner(marker))
                        continue;
                    var location = document.GetLocation(marker.StartOffset);
                    double visualTop = textView.GetVisualTopByDocumentLine(location.Line);
                    double renderPos = visualTop / documentHeight * renderSize.Height;

                    double distance = Math.Abs(renderPos - mousePos.Y);
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        bestMarker = marker;
                    }
                }
                return bestMarker;
            }

            protected override void OnToolTipOpening(ToolTipEventArgs e)
            {
                base.OnToolTipOpening(e);
                var marker = FindNextMarker(Mouse.GetPosition(this));
                if (marker != null && marker.ToolTip != null)
                {
                    this.ToolTip = marker.ToolTip;
                }
                else
                {
                    // prevent tooltip from opening
                    e.Handled = true;
                }
            }
        }

        #endregion TrackAdorner
    }
}