using DevExpress.Data;
using DevExpress.Xpf.Core.Native;
using DevExpress.XtraSpreadsheet.Model;
using System;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace PvfCode.Controls.TextEditorFolder
{
    /// <summary>
    /// DocumentTextEditor.xaml 的交互逻辑
    /// </summary>
    public partial class DocumentTextEditor : UserControl
    {
        public DocumentTextEditor()
        {
            InitializeComponent();

            //gridScrollMap.Children.Add(this.editor);
            //this.Unloaded += DocumentTextEditor_Unloaded;
            //this.Loaded += DocumentTextEditor_Loaded;

            //this.editor.LostFocus += Editor_LostFocus;
        }

        //private void Editor_LostFocus(object sender, System.Windows.RoutedEventArgs e)
        //{
        //    //失去焦点 关闭一些应该关闭的东东
        //    AppCore.Logger.Error("focu");
        //}

        private void BarButtonItem_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            this.editor.Test();
        }

        private void overviewZoomRectThumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            //this.editor.TextArea.TextView.VisualLines
            //this.editor.GetDocumentHighlighter.HighlightLine
            //
            // Update the position of the overview rect as the user drags it around.
            ////
            //double newContentOffsetX = Math.Min(Math.Max(0.0, Canvas.GetLeft(overviewZoomRectThumb) + e.HorizontalChange), DataModel.Instance.ContentWidth - DataModel.Instance.ContentViewportWidth);
            //Canvas.SetLeft(overviewZoomRectThumb, newContentOffsetX);

            //double newContentOffsetY = Math.Min(Math.Max(0.0, Canvas.GetTop(overviewZoomRectThumb) + e.VerticalChange), DataModel.Instance.ContentHeight - DataModel.Instance.ContentViewportHeight);
            //Canvas.SetTop(overviewZoomRectThumb, newContentOffsetY);
        }

        public int TopToolBarTextBoxWidth { get; set; }

        private void BarSplitButtonItem_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            //AppCore.Logger.Error(this.filePathRootBar.ItemMinWidth.ToString());
        }
    }
}