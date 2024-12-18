using PvfCode;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Controls.TextEditorFolder.PreviewControls
{
    /// <summary>
    /// Ani预览组件
    /// </summary>
    public partial class TextEditorPreviewAni : UserControl
    {
        public TextEditorPreviewAni()
        {
            InitializeComponent();
        }

        public double MaxWidthValue
        {
            get { return (double)GetValue(MaxWidthValueProperty); }
            set { SetValue(MaxWidthValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MaxWidthValue.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MaxWidthValueProperty =
            DependencyProperty.Register("MaxWidthValue", typeof(double), typeof(TextEditorPreviewAni), new PropertyMetadata(0.0d));

        public double MaxHeightValue
        {
            get { return (double)GetValue(MaxHeightValueProperty); }
            set { SetValue(MaxHeightValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MaxHeightValue.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MaxHeightValueProperty =
            DependencyProperty.Register("MaxHeightValue", typeof(double), typeof(TextEditorPreviewAni), new PropertyMetadata(0.0d));

        private void Thumb_DragDelta(object sender, System.Windows.Controls.Primitives.DragDeltaEventArgs e)
        {
            //gridMain.Width += e.HorizontalChange;
            //gridMain.Height += e.VerticalChange;

            ////double yadjust = gridMain.Height + e.VerticalChange;
            ////double xadjust = gridMain.Width + e.HorizontalChange;
            ////if ((xadjust >= 0) && (yadjust >= 0))
            ////{
            ////    gridMain.Width = xadjust;
            ////    gridMain.Height = yadjust;
            ////    //Canvas.SetLeft(myThumb, Canvas.GetLeft(myThumb) +
            ////    //                        e.HorizontalChange);
            ////    //Canvas.SetTop(myThumb, Canvas.GetTop(myThumb) +
            ////    //                        e.VerticalChange);
            ////    //changes.Text = "Size: " +
            ////    //                myCanvasStretch.Width.ToString() +
            ////    //                 ", " +
            ////    //                myCanvasStretch.Height.ToString();
            ////}
            //return;
            var c = this.gridMain;
            var thumb = sender as FrameworkElement;
            double width;
            double height;

            if (thumb.HorizontalAlignment == HorizontalAlignment.Left)
            {
                width = (double.IsNaN(c.Width) ? c.ActualWidth : c.Width) - e.HorizontalChange;
                if (width > this.MaxWidthValue - 32)
                {
                    width = MaxWidthValue - 32;
                }
                if (width < 200)
                {
                    width = 200;
                }
                //AppCore.Logger.Success($"Width:{width} | max：{this.MaxWidthValue}");
                if (thumb.HorizontalAlignment != HorizontalAlignment.Center && thumb.HorizontalAlignment != HorizontalAlignment.Stretch)
                {
                    if (width >= 0)
                    {
                        //c.Margin = new Thickness(left, c.Margin.Top, right, c.Margin.Bottom);
                        AppSetting.Instance.EditConfig.PreviewAniPanelWidht = width;
                        //c.Width = width;
                        //AppCore.Logger.Success(width.ToString());
                    }
                }

                height = (double.IsNaN(c.Height) ? c.ActualHeight : c.Height) - e.VerticalChange;
                if (height > this.MaxHeightValue - 32)
                {
                    height = MaxHeightValue - 32;
                }
                if (height < 200)
                {
                    height = 200;
                }
                //AppCore.Logger.Success($"Width:{width} | max：{this.MaxWidthValue}");
                if (thumb.VerticalAlignment != VerticalAlignment.Center && thumb.VerticalAlignment != VerticalAlignment.Stretch)
                {
                    if (height >= 0)
                    {
                        AppSetting.Instance.EditConfig.PreviewAniPanelHeight = height;
                        //c.Height = height;
                        //AppCore.Logger.Success(width.ToString());
                    }
                }
                //
            }
        }

        private async void Thumb_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            await AppSetting.Instance.SaveSetting();
        }
    }
}