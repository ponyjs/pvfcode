using ICSharpCode.AvalonEdit.Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
using System.Windows;
using System.Windows.Media.TextFormatting;

namespace ViewModels.DocumentFolder.ErrorMarker.lst
{
    /// <summary>
    /// lst代码错误标记 若行格式不正确也可使用它来标记！
    /// </summary>
    internal class lstItemCode : VisualLineText
    {
        private readonly ErrorType ErrorType;

        public lstItemCode(ErrorType errorType, VisualLine parentVisualLine, int length) : base(parentVisualLine, length)
        {
            this.ErrorType = errorType;
        }

        public override TextRun CreateTextRun(int startVisualColumn, ITextRunConstructionContext context)
        {
            //创建一个波浪标记 代表此代码为重复！
            var geometry = new StreamGeometry();
            using (var context2 = geometry.Open())
            {
                context2.BeginFigure(new Point(0.0, 1), false, false);
                context2.PolyLineTo(new[] {
                    new Point(1.5, 0),
                    new Point(3, 3),
                    new Point(4.5, 1.5),
                    new Point(6, 0),
                    new Point(7.5, 3),
                    new Point(9, 1.5)
                }, true, true);
            }
            var brushPattern = new GeometryDrawing
            {
                Pen = new System.Windows.Media.Pen(System.Windows.Media.Brushes.Red, 1),
                Geometry = geometry
            };
            var brush = new DrawingBrush(brushPattern)
            {
                TileMode = TileMode.Tile,
                Viewport = new Rect(0, 0, 9, 4),
                ViewportUnits = BrushMappingMode.Absolute,
                Viewbox = new Rect(0, 0, 9, 4),
                ViewboxUnits = BrushMappingMode.Absolute,
                Stretch = Stretch.Fill
            };
            var pen = new Pen(brush, 3.0);
            TextDecorationCollection tdc = new TextDecorationCollection();
            TextDecoration td = new TextDecoration()
            {
                Pen = pen
            };
            tdc.Add(td);
            this.TextRunProperties.SetTextDecorations(tdc);
            return base.CreateTextRun(startVisualColumn, context);
        }
    }
}