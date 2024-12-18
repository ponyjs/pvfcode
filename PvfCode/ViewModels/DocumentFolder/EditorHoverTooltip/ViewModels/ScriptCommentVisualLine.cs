using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.ViewModels.DocumentFolder.LinkFolder;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using System.Windows;
using System.Windows.Media.TextFormatting;

namespace PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip.CommentHoverTooltip
{
    public class ScriptCommentVisualLine : VisualLineText
    {
        public bool MouseIsOver = false;

        /// <summary>
        /// 创建具有指定长度的可视行文本元素.
        /// It uses the <see cref="ITextRunConstructionContext.VisualLine"/> and its
        /// <see cref="VisualLineElement.RelativeTextOffset"/> to find the actual text string.
        /// </summary>
        public ScriptCommentVisualLine(VisualLine parentVisualLine, int length) : base(parentVisualLine, length)
        {
        }

        //public override TextRun CreateTextRun(int startVisualColumn, ITextRunConstructionContext context)
        //{
        //    try
        //    {
        //        this.ParentVisualLine.TextLines[0].

        //        ////AppCore.Logger.Error(MouseIsOver.ToString());
        //        //if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && context.TextView.IsMouseOver)
        //        //{
        //        //    if (context.TextView.LinkTextUnderline)
        //        //        this.TextRunProperties.SetTextDecorations(TextDecorations.Underline);
        //        //    //this.TextRunProperties.SetBackgroundBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.FilePath);
        //        //    //return base.CreateTextRun(startVisualColumn, context);
        //        //}
        //        //else
        //        //{
        //        //    if (context.TextView.LinkTextUnderline)
        //        //        this.TextRunProperties.SetTextDecorations(null);
        //        //    //return base.CreateTextRun(startVisualColumn, context);
        //        //}

        //        return base.CreateTextRun(startVisualColumn, context);
        //    }
        //    catch (Exception ex)
        //    {
        //        AppCore.Logger.ErrorUploadDialog(ex, "VisualLineReferenceText2.CreateTextRun");
        //        return null;
        //    }
        //}

        public override void OnQueryCursor(QueryCursorEventArgs e)
        {
            try
            {
                var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
                if (isCtrl)
                {
                    //if (context.TextView.LinkTextUnderline)

                    e.Cursor = Cursors.Hand;
                }
                else
                {
                    e.Cursor = Cursors.IBeam;
                }
                TextRunProperties.SetTextDecorations(TextDecorations.OverLine);

                //var seg = this.GetSegment();
                //((TextView)e.Source).Redraw(seg.StartOffset, seg.Length, redrawPriority: System.Windows.Threading.DispatcherPriority.Input);
                e.Handled = true;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "VisualLineReferenceText2.OnQueryCursor");
            }
        }

        /// <summary>
        /// 重绘
        /// </summary>
        public void Redraw(TextView view)
        {
            var seg = GetSegment();

            view.Redraw(seg.StartOffset, seg.Length, redrawPriority: System.Windows.Threading.DispatcherPriority.Input);
        }

        public override void OnPreviewUp(MouseButtonEventArgs e)
        {
            TextRunProperties.SetTextDecorations(TextDecorations.OverLine);
            //e.Handled = true;

            //this.FilePathLinkGoToDocument?.Invoke(this.GetSegment());
        }

        public override void OnMouseHoverStopped(MouseEventArgs e)
        {
            TextRunProperties.SetTextDecorations(TextDecorations.OverLine);
            e.Handled = true;

            //this.TextRunProperties.SetTextDecorations(TextDecorations.OverLine);
            //base.OnMouseHoverStopped(e);
            //MouseIsOver = true;
            //AppCore.Logger.Error("rr");
            //var seg = this.GetSegment();

            //((TextView)e.Source).Redraw(seg.StartOffset, seg.Length, redrawPriority: System.Windows.Threading.DispatcherPriority.Loaded);
        }

        private string GetFilePath()
        {
            return ParentVisualLine.Document.GetText(GetSegment());
        }
    }
}