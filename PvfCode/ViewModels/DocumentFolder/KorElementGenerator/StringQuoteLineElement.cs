using ICSharpCode.AvalonEdit.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace PvfCode.ViewModels.DocumentFolder.KorElementGenerator
{
    /// <summary>
    /// 折叠缩略信息
    /// </summary>
    public sealed class StringQuoteLineElement : FormattedTextElement
    {
        internal Brush textBrush;

        public StringQuoteLineElement(TextLine text, int documentLength) : base(text, documentLength)
        {
        }

        public override TextRun CreateTextRun(int startVisualColumn, ITextRunConstructionContext context)
        {
            return new StringQuoteLineTextRun(this, this.TextRunProperties) { textBrush = textBrush };
        }

        public override void OnMouseDown(MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1 && e.ChangedButton == MouseButton.Left)
            {
                e.Handled = true;
            }
            else
            {
                base.OnMouseDown(e);
            }
        }

        //可以在这里绘制tooltip代码缩略图
        public override void OnQueryCursor(QueryCursorEventArgs e)
        {
            e.Cursor = Cursors.Hand;
            e.Handled = true;
        }
    }

    internal sealed class StringQuoteLineTextRun : FormattedTextRun
    {
        internal Brush textBrush;

        public StringQuoteLineTextRun(FormattedTextElement element, TextRunProperties properties)
            : base(element, properties)
        {
        
        }

        public override void Draw(DrawingContext drawingContext, Point origin, bool rightToLeft, bool sideways)
        {
            origin.X += 20;
            //var metrics = Format(double.PositiveInfinity);
            //Rect r = new Rect(origin.X, origin.Y - metrics.Baseline, metrics.Width, metrics.Height);
            //drawingContext.DrawRectangle(null, new Pen(textBrush, 1), r);
            base.Draw(drawingContext, origin, rightToLeft, sideways);
        }
    }
}