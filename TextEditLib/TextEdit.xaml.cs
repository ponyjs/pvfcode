namespace TextEditLib
{
    using ICSharpCode.AvalonEdit;
    using PvfCode;
    using PvfCode.Models.Pvf.Enums;
    using System;
    using System.Collections.Generic;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;
    using System.Windows.Media;
    using TextEditLib.Extensions;

    /// <summary>
    /// Implements an AvalonEdit control textedit control with extensions.
    /// </summary>
    public class TextEdit : TextEditor, IDisposable
    {
        ~TextEdit()
        {
           
        }
        private bool IsLoaded { get; set; } = false;



        public EncodingType PvfEncodingType
        {
            get { return (EncodingType)GetValue(PvfEncodingTypeProperty); }
            set { SetValue(PvfEncodingTypeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for PvfEncodingType.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PvfEncodingTypeProperty =
            DependencyProperty.Register("PvfEncodingType", typeof(EncodingType), typeof(TextEdit), new PropertyMetadata(AppSetting.Instance.PvfConfig.DefaultEncoding));




        public Brush CaretBrush
        {
            get { return (Brush)GetValue(CaretBrushProperty); }
            set { SetValue(CaretBrushProperty, value); }
        }

        // Using a DependencyProperty as the backing store for CaretBrush.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CaretBrushProperty =
            DependencyProperty.Register("CaretBrush", typeof(Brush), typeof(TextEdit), new PropertyMetadata(null, CaretBrushPropertyChanged));


        private static void CaretBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TextEdit textEdit = (TextEdit)d;
            if (textEdit != null)
            {
                textEdit.TextArea.Caret.CaretBrush =(Brush) e.NewValue;
            }
        }


        /// <summary>
        /// 垂直滚动条可见状态
        /// </summary>
        public Visibility VerticalScrollBarVisibilityEx
        {
            get { return (Visibility)GetValue(VerticalScrollBarVisibilityExProperty); }
            set { SetValue(VerticalScrollBarVisibilityExProperty, value); }
        }



        // Using a DependencyProperty as the backing store for VerticalScrollBarVisibilityEx.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty VerticalScrollBarVisibilityExProperty =
            DependencyProperty.Register("VerticalScrollBarVisibilityEx", typeof(Visibility), typeof(TextEdit), new PropertyMetadata(Visibility.Visible));

        /// <summary>
        /// 垂直滚动条是否可见
        /// </summary>
        public ScrollBarVisibility VerticalScrollBarVisibilityBase
        {
            get { return (ScrollBarVisibility)GetValue(VerticalScrollBarVisibilityBaseProperty); }
            set { SetValue(VerticalScrollBarVisibilityBaseProperty, value); }
        }

        // Using a DependencyProperty as the backing store for VerticalScrollBarVisibilityBase.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty VerticalScrollBarVisibilityBaseProperty =
            DependencyProperty.Register("VerticalScrollBarVisibilityBase", typeof(ScrollBarVisibility), typeof(TextEdit), new PropertyMetadata(ScrollBarVisibility.Auto));

        /// <summary>
        /// 设置滚动条可见性
        /// </summary>
        /// <param name="scrollViewer"></param>
        private void SetVerScrollVisibility(ScrollViewer? scrollViewer)
        {
            try
            {
                if (VerticalScrollBarVisibilityBase == ScrollBarVisibility.Auto)
                {
                    if (scrollViewer == null)
                    {
                        scrollViewer = FindVisualChild2<ScrollViewer>(this);
                    }
                    if (scrollViewer == null)
                    {
                        this.VerticalScrollBarVisibilityEx = Visibility.Collapsed;
                    }
                    else
                    {
                        this.VerticalScrollBarVisibilityEx = scrollViewer.ComputedVerticalScrollBarVisibility;
                    }
                }
                else
                {
                    switch (VerticalScrollBarVisibilityBase)
                    {
                        case ScrollBarVisibility.Disabled:
                        case ScrollBarVisibility.Hidden:
                            this.VerticalScrollBarVisibilityEx = Visibility.Collapsed;
                            break;

                        case ScrollBarVisibility.Visible:
                            this.VerticalScrollBarVisibilityEx = Visibility.Visible;
                            break;
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// 获取内部滚动条
        /// </summary>
        public ScrollViewer GetScrollViewer
        {
            get
            {
                return FindVisualChild2<ScrollViewer>(this);
            }
        }

        //获取内部  ScrollViewer方法
        public static T FindVisualChild2<T>(DependencyObject obj) where T : DependencyObject
        {
            try
            {
                if (obj != null)
                {
                    for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
                    {
                        DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                        if (child != null && child is T)
                        {
                            return (T)child;
                        }
                        T childItem = FindVisualChild2<T>(child);
                        if (childItem != null) return childItem;
                    }
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 文本显示区域 Margin
        /// </summary>
        public Thickness ContentMargin
        {
            get
            {
                return (Thickness)GetValue(ContentMarginProperty);
            }
            set { SetValue(ContentMarginProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ContentMargin.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ContentMarginProperty =
            DependencyProperty.Register("ContentMargin", typeof(Thickness), typeof(TextEdit), new PropertyMetadata(new Thickness(0, 0, 0, 0)));

        /// <summary>
        /// 编辑器类型
        /// </summary>
        public TextEditorType EditorType
        {
            get { return (TextEditorType)GetValue(EditorTypeProperty); }
            set { SetValue(EditorTypeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for EditorType.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty EditorTypeProperty =
            DependencyProperty.Register("EditorType", typeof(TextEditorType), typeof(TextEdit), new PropertyMetadata(TextEditorType.Editor));

        public int CaretOffsetEx
        {
            get { return (int)GetValue(CaretOffsetExProperty); }
            set
            {
                SetValue(CaretOffsetExProperty, value);
            }
        }

        // Using a DependencyProperty as the backing store for CaretOffsetEx.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CaretOffsetExProperty =
            DependencyProperty.Register("CaretOffsetEx", typeof(int), typeof(TextEdit), new PropertyMetadata(0, new PropertyChangedCallback(TotalPropertyChanged)));

        private static void TotalPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TextEdit textEdit = (TextEdit)d;
            if (textEdit != null)
            {
                //输出框在加入内容后
                //移动光标到最后一行
                if (textEdit.EditorType == TextEditorType.OutPut)
                {
                    textEdit.ScrollToEnd();
                }
            }
        }

        /// <summary>
        /// 显示空格
        /// </summary>
        public bool ShowSpaces
        {
            get { return (bool)GetValue(ShowSpacesProperty); }
            set { SetValue(ShowSpacesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ShowSpaces.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ShowSpacesProperty =
            DependencyProperty.Register("ShowSpaces", typeof(bool), typeof(TextEdit), new PropertyMetadata(false, new PropertyChangedCallback(ShowSpacesChanged)));

        private static void ShowSpacesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as TextEdit;
            if (control != null)
            {
                control.TextArea.Options.ShowSpaces = (bool)e.NewValue;
            }
        }

        /// <summary>
        /// 显示tabs
        /// </summary>
        public bool ShowTabs
        {
            get { return (bool)GetValue(ShowTabsProperty); }
            set { SetValue(ShowTabsProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ShowTabs.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ShowTabsProperty =
            DependencyProperty.Register("ShowTabs", typeof(bool), typeof(TextEdit), new PropertyMetadata(false, new PropertyChangedCallback(ShowTabsChanged)));

        private static void ShowTabsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as TextEdit;
            if (control != null)
                control.Options.ShowTabs = (bool)e.NewValue;
        }

        /// <summary>
        /// 显示行尾
        /// </summary>
        public bool ShowEndOfLine
        {
            get { return (bool)GetValue(ShowEndOfLineProperty); }
            set { SetValue(ShowEndOfLineProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ShowEndOfLine.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ShowEndOfLineProperty =
            DependencyProperty.Register("ShowEndOfLine", typeof(bool), typeof(TextEdit), new PropertyMetadata(false, new PropertyChangedCallback(ShowEndOfLineChanged)));

        private static void ShowEndOfLineChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as TextEdit;
            if (control != null)
                control.Options.ShowEndOfLine = (bool)e.NewValue;
        }

        /// <summary>
        /// 启用文本拖放
        /// </summary>
        public bool EnableTextDragDrop
        {
            get
            {
                return (bool)GetValue(EnableTextDragDropProperty);
            }
            set { SetValue(EnableTextDragDropProperty, value); }
        }

        // Using a DependencyProperty as the backing store for EnableTextDragDrop.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty EnableTextDragDropProperty =
            DependencyProperty.Register("EnableTextDragDrop", typeof(bool), typeof(TextEdit), new PropertyMetadata(true, new PropertyChangedCallback(EnableTextDragDropChanged)));

        private static void EnableTextDragDropChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as TextEdit;
            if (control != null)
                control.Options.EnableTextDragDrop = (bool)e.NewValue;
        }

        /// <summary>
        /// 选中文本启用虚拟空间
        /// </summary>
        public bool EnableVirtualSpace
        {
            get { return (bool)GetValue(EnableVirtualSpaceProperty); }
            set { SetValue(EnableVirtualSpaceProperty, value); }
        }

        // Using a DependencyProperty as the backing store for EnableVirtualSpace.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty EnableVirtualSpaceProperty =
            DependencyProperty.Register("EnableVirtualSpace", typeof(bool), typeof(TextEdit), new PropertyMetadata(false, new PropertyChangedCallback(EnableVirtualSpaceChanged)));

        private static void EnableVirtualSpaceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as TextEdit;
            if (control != null)
                control.Options.EnableVirtualSpace = (bool)e.NewValue;
        }

        /// <summary>
        /// 编辑器 滚动控件绑定
        /// </summary>
        public UnitComboLib.ViewModels.IUnitViewModel SizeUnitLabel
        {
            get { return (UnitComboLib.ViewModels.IUnitViewModel)GetValue(SizeUnitLabelProperty); }
            set { SetValue(SizeUnitLabelProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SizeUnitLabel.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SizeUnitLabelProperty =
            DependencyProperty.Register("SizeUnitLabel", typeof(UnitComboLib.ViewModels.IUnitViewModel), typeof(TextEdit), new PropertyMetadata(null));

        #region fields

        #region EditorCurrentLine Highlighting Colors

        private static readonly DependencyProperty EditorCurrentLineBackgroundProperty =
            DependencyProperty.Register("EditorCurrentLineBackground",
                                         typeof(Brush),
                                         typeof(TextEdit),
                                         new UIPropertyMetadata(new SolidColorBrush(Colors.Transparent)));

        public static readonly DependencyProperty EditorCurrentLineBorderProperty =
            DependencyProperty.Register("EditorCurrentLineBorder", typeof(Brush),
                typeof(TextEdit), new PropertyMetadata(new SolidColorBrush(
                    Color.FromArgb(0x60, SystemColors.HighlightBrush.Color.R,
                                         SystemColors.HighlightBrush.Color.G,
                                         SystemColors.HighlightBrush.Color.B))));

        public static readonly DependencyProperty EditorCurrentLineBorderThicknessProperty =
            DependencyProperty.Register("EditorCurrentLineBorderThickness", typeof(double),
                typeof(TextEdit), new PropertyMetadata(2.0d));

        public int Line
        {
            get { return (int)GetValue(LineProperty); }
            set { SetValue(LineProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Line.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty LineProperty =
            DependencyProperty.Register("Line", typeof(int), typeof(TextEdit), new PropertyMetadata(0));

        public int Column
        {
            get { return (int)GetValue(ColumnProperty); }
            set { SetValue(ColumnProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Column.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ColumnProperty =
            DependencyProperty.Register("Column", typeof(int), typeof(TextEdit), new PropertyMetadata(0));

        public int LineTextLight
        {
            get { return (int)GetValue(LineTextLightProperty); }
            set { SetValue(LineTextLightProperty, value); }
        }

        // Using a DependencyProperty as the backing store for LineTextLight.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty LineTextLightProperty =
            DependencyProperty.Register("LineTextLight", typeof(int), typeof(TextEdit), new PropertyMetadata(0));

        #endregion EditorCurrentLine Highlighting Colors

        #endregion fields

        #region ctors

        /// <summary>
        /// Static class constructor
        /// </summary>
        static TextEdit()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TextEdit),
                new FrameworkPropertyMetadata(typeof(TextEdit)));
        }

        /// <summary>
        /// Class constructor
        /// </summary>
        public TextEdit()
        {
            //修复复制粘贴到excel会保留高亮的问题
            DataObject.AddSettingDataHandler(this, onTextViewSettingDataHandler);

            this.Loaded += TextEdit_Loaded;
        }

        public void onTextViewSettingDataHandler(object sender, DataObjectSettingDataEventArgs e)
        {
            //  e.CancelCommand();

            var textView = (sender as TextEditor).TextArea.TextView;
            if (textView != null && e.Format == DataFormats.Html)
            {
                e.CancelCommand();
            }
        }

        private void TextEdit_Unloaded(object sender, RoutedEventArgs e)
        {
            //Loaded -= TextEdit_Loaded;
            Unloaded -= TextEdit_Unloaded;

            // Detach mouse wheel CTRL-key zoom support
            this.PreviewMouseWheel -= textEditor_PreviewMouseWheel;
            this.TextArea.Caret.PositionChanged -= Caret_PositionChanged;
        }

        #endregion ctors

        #region properties

        #region EditorCurrentLine Highlighting Colors

        /// <summary>
        /// Style the background color of the current editor line
        /// </summary>
        public Brush EditorCurrentLineBackground
        {
            get { return (Brush)GetValue(EditorCurrentLineBackgroundProperty); }
            set { SetValue(EditorCurrentLineBackgroundProperty, value); }
        }

        public Brush EditorCurrentLineBorder
        {
            get { return (Brush)GetValue(EditorCurrentLineBorderProperty); }
            set { SetValue(EditorCurrentLineBorderProperty, value); }
        }

        public double EditorCurrentLineBorderThickness
        {
            get { return (double)GetValue(EditorCurrentLineBorderThicknessProperty); }
            set { SetValue(EditorCurrentLineBorderThicknessProperty, value); }
        }

        #endregion EditorCurrentLine Highlighting Colors

        #endregion properties

        #region methods

        /// <summary>
        /// 启动时 设置 参数
        /// </summary>
        private void LoadedSetOptions()
        {
            this.Options.ShowTabs = this.ShowTabs;
            this.Options.ShowSpaces = this.ShowSpaces;
            this.Options.EnableTextDragDrop = this.EnableTextDragDrop;
            this.Options.EnableVirtualSpace = this.EnableVirtualSpace;
            this.Options.ShowEndOfLine = this.ShowEndOfLine;
        }

        /// <summary>
        /// Method is invoked when the control is loaded for the first time.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextEdit_Loaded(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded)
            {
                IsLoaded = true;
                LoadedSetOptions();
            }

            AdjustCurrentLineBackground();
            this.PreviewMouseWheel += textEditor_PreviewMouseWheel;
            this.TextArea.Caret.PositionChanged += Caret_PositionChanged;
            Unloaded += TextEdit_Unloaded;
            var bar = this.GetScrollViewer;
            if (bar != null)
            {
                bar.ScrollChanged += Bar_ScrollChanged;
            }
            SetVerScrollVisibility(null);
        }

        private void Bar_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            SetVerScrollVisibility((ScrollViewer)sender);
        }

        public static T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            if (obj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                    if (child != null && child is T)
                    {
                        return (T)child;
                    }
                    T childItem = FindVisualChild<T>(child);
                    if (childItem != null) return childItem;
                }
            }
            return null;
        }

        /// <summary>
        /// 编辑器插入符号更改位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="System.NotImplementedException"></exception>
        private void Caret_PositionChanged(object sender, System.EventArgs e)
        {
            if (this.TextArea != null)
            {
                this.Column = this.TextArea.Caret.Column;
                this.Line = this.TextArea.Caret.Line;
                if (this.Document != null)
                {
                    LineTextLight = this.Document.GetLineByNumber(this.Line).Length;
                }
            }
            else
            {
                this.Column = 0;
                this.Line = 0;
                LineTextLight = 0;
            }
        }

        /// <summary>
        /// Reset the <seealso cref="SolidColorBrush"/> to be used for highlighting the current editor line.
        /// </summary>
        private void AdjustCurrentLineBackground()
        {
            HighlightCurrentLineBackgroundRenderer oldRenderer = null;

            // Make sure there is only one of this type of background renderer
            // Otherwise, we might keep adding and WPF keeps drawing them on top of each other
            foreach (var item in this.TextArea.TextView.BackgroundRenderers)
            {
                if (item != null)
                {
                    if (item is HighlightCurrentLineBackgroundRenderer)
                    {
                        oldRenderer = item as HighlightCurrentLineBackgroundRenderer;
                    }
                }
            }

            if (oldRenderer != null)
                this.TextArea.TextView.BackgroundRenderers.Remove(oldRenderer);

            this.TextArea.TextView.BackgroundRenderers.Add(new HighlightCurrentLineBackgroundRenderer(this));
        }

        /// <summary>
        /// 文本编辑器按下鼠标左键 并滚轮
        /// is also holding down the CTRL Key and adjust the current font size if so.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textEditor_PreviewMouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                double fontSize = this.FontSize + e.Delta / 25.0;

                if (fontSize < 6)
                    this.FontSize = 6;
                else
                {
                    if (fontSize > 200)
                        this.FontSize = 200;
                    else
                        this.FontSize = fontSize;
                }

                e.Handled = true;
            }
        }

        public void Dispose()
        {
            var bar = this.GetScrollViewer;
            if (bar != null)
            {
                bar.ScrollChanged -= Bar_ScrollChanged;
            }
            Unloaded -= TextEdit_Unloaded;
            this.PreviewMouseWheel -= textEditor_PreviewMouseWheel;
            this.TextArea.Caret.PositionChanged -= Caret_PositionChanged;
            this.Loaded -= TextEdit_Loaded;
            DataObject.RemoveSettingDataHandler(this, onTextViewSettingDataHandler);
        }

        #endregion methods
    }
}