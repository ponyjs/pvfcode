using ICSharpCode.AvalonEdit;

using ICSharpCode.AvalonEdit.Document;

using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;
using ICSharpCode.AvalonEdit.Utils;
using PvfCode.Dot.Desktop.Enums;

using PvfCode.ViewModels.DocumentFolder.BackgroundRenderers;
using PvfCode.ViewModels.DocumentFolder.CodeCompletion;

using PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip.CommentHoverTooltip;
using PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip.ItemCodeHoverTooltip;
using PvfCode.ViewModels.DocumentFolder.Foldings;
using PvfCode.ViewModels.DocumentFolder.Foldings.FoldingEnitys;
using PvfCode.ViewModels.DocumentFolder.LinkFolder;
using PvfCode.ViewModels.DocumentFolder.OffsetColorizers;
using PvfCode.ViewModels.DocumentFolder.VisualLineElementGenerators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace PvfCode.Controls.TextEditorFolder
{
    /// <summary>
    /// TextEditorBase.xaml 的交互逻辑
    /// </summary>
    public partial class TextEditorBase : TextEditLib.TextEdit
    {
        /// <summary>
        /// 智能提示是否打开
        /// </summary>
        public bool CodeCompletionIsOpen { get; set; }

        /// <summary>
        /// lst文件 注释生成器
        /// </summary>
        private LstFilePathElementGenerator LstFilePathElementGenerator { get; set; }

        private ScriptCodeCompletionBase ScriptCodeCompletion { get; set; }

        private readonly DispatcherTimer _scrollIdleTimer;

        public TextEditorBase()
        {
            InitializeComponent();

            _scrollIdleTimer = new DispatcherTimer(DispatcherPriority.Background, this.Dispatcher)
            {
                Interval = TimeSpan.FromMilliseconds(140)
            };
            _scrollIdleTimer.Tick += ScrollIdleTimer_Tick;

            this.Encoding = System.Text.Encoding.GetEncoding((int)AppSetting.Instance.PvfConfig.DefaultEncoding);
            TextArea.TextView.ElementGenerators.Add(new TruncateLongLines());//超长文本省略

            this.Loaded += TextEditorBase_Loaded;
            this.Unloaded += TextEditorBase_Unloaded;

            this.TextArea.TextView.MouseHoverStopped += TextView_MouseHoverStopped;
        }

        /// <summary>
        /// 指定OffSet处 是否为指定高亮
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool OffSetIsHiglig(HighlightingType type, int offset)
        {
            try
            {
                var line = this.Document.GetLineByOffset(offset);
                HighlightedLine result = this.GetDocumentHighlighter.HighlightLine(line.LineNumber);
                return result.Sections.Any(
                       s => s.Offset <= offset && s.Offset + s.Length >= offset
                            && s.Color.Name == type.ToString());
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.OffSetIsHiglig");
                return false;
            }
        }

        /// <summary>
        /// 指定OffSet处 是否为指定高亮
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool OffSetIsHiglig(HighlightingType type, IEnumerable<HighlightedSection> sections, int offset)
        {
            try
            {
                if (sections == null)
                {
                    return false;
                }
                return sections.Any(
                       s => s.Offset <= offset && s.Offset + s.Length >= offset
                            && s.Color.Name == type.ToString());
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.OffSetIsHiglig");
                return false;
            }
        }

        /// <summary>
        /// 获取高亮节点
        /// </summary>
        /// <returns></returns>
        public HighlightedSection GetHigSection(HighlightingType type, int offset)
        {
            try
            {
                var line = this.Document.GetLineByOffset(offset);
                HighlightedLine result = this.GetDocumentHighlighter.HighlightLine(line.LineNumber);
                return result.Sections.FirstOrDefault(
                       s => s.Offset <= offset && s.Offset + s.Length >= offset
                            && s.Color.Name == type.ToString());
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.GetHigSection");
                return null;
            }
        }

        /// <summary>
        /// 获取高亮节点并返回 当前行所在 Index
        /// </summary>
        /// <param name="type"></param>
        /// <param name="offset"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public HighlightedSection GetHigSectionAndIndex(HighlightingType type, DocumentLine line, int offset, out int index)
        {
            try
            {
                //var line = this.Document.GetLineByOffset(offset);
                HighlightedLine? result = this.GetDocumentHighlighter?.HighlightLine(line.LineNumber);
                if (result == null)
                {
                    index = -1;
                    return null;
                }
                int num = 0;
                HighlightedSection section = null;
                foreach (var s in result.Sections)
                {
                    if (s.Offset <= offset && s.Offset + s.Length >= offset
                            && s.Color.Name == type.ToString())
                    {
                        section = s;
                        break;
                    }
                    num++;
                }
                index = num;
                return section;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.GetHigSectionAndIndex");
                index = -1;
                return null;
            }
        }

        /// <summary>
        /// 获取指定偏移的所有高亮
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        public IEnumerable<HighlightedSection> GetHigSections(int offset)
        {
            try
            {
                if (offset < 0 || offset > this.Document.TextLength)
                {
                    return new List<HighlightedSection>();
                }
                var line = this.Document.GetLineByOffset(offset);
                return this.GetDocumentHighlighter.HighlightLine(line.LineNumber).Sections;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.GetHigSections");
                return null;
            }
        }

        public IEnumerable<HighlightedSection> GetHigSectionsByLineNumber(int lineNumber)
        {
            try
            {
                return this.GetDocumentHighlighter.HighlightLine(lineNumber).Sections;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.GetHigSectionsByLineNumber");

                return null;
            }
        }

        /// <summary>
        /// 获取当前鼠标所在的Offset
        /// </summary>
        public int? GetMouseOffset()
        {
            try
            {
                TextViewPosition? position = GetPositionFromMousePosition();
                if (position == null)
                    return null;

                int offset = this.Document.GetOffset(position.Value.Location);
                return offset;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.GetMouseOffset");
                return null;
            }
        }

        private void TextView_MouseHoverStopped(object sender, MouseEventArgs e)
        {
            //if (referenceElementGenerator.References == null)
            //{
            //    referenceElementGenerator.References = new TextSegmentCollection<ReferenceSegment>();
            //}
            //referenceElementGenerator.References.Clear();
            //foreach (var item in this.TextArea.TextView.ElementGenerators.ToArray())
            //{
            //    if (item is ReferenceElementGenerator)
            //    {
            //        this.TextArea.TextView.ElementGenerators.Remove(item);
            //    }
            //}
        }

        internal TextViewPosition? GetPositionFromMousePosition()
        {
            try
            {
                var position = this.TextArea.TextView.GetPosition(Mouse.GetPosition(this.TextArea.TextView) + this.TextArea.TextView.ScrollOffset);
                if (position == null)
                    return null;
                var lineLength = this.Document.GetLineByNumber(position.Value.Line).Length + 1;
                if (position.Value.Column == lineLength)
                    return null;
                return position;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.GetMouseOffset");
                return null;
            }
        }

        private bool IsLoaded = false;

        private bool ScrollBarEventIsLoaded { get; set; }

        private ViewModels.DocumentFolder.EditorHoverTooltip.EditorHoverTooltip? HoverTooltip;

        private async void TextEditorBase_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                //return;
                if (!IsLoaded)
                {
                    IsLoaded = true;

                    if (this.Document != null)
                    {
                        this.Document.TextChanged += TextEditorBase_TextChanged;
                    }

                    #region 差异比较器

                    if (this.EditorType == TextEditLib.TextEditorType.Diff)
                    {
                        this.TextArea.Caret.PositionChanged += Caret_PositionChanged;
                    }

                    #endregion 差异比较器

                    #region 创建lst 名称提示

                    if (this.PvfFile != null && this.FileType == PvfFileType.lst)
                    {
                        //并非所有LST都需要使用此功能
                        if (!AppSetting.Instance.EditConfig.NotUseFileListTooltip.Contains(this.PvfFile.FileName))
                        {
                            LstFilePathElementGenerator = new LstFilePathElementGenerator(this, this.GetDocumentHighlighter, this.PvfFile);
                            this.TextArea.TextView.ElementGenerators.Add(LstFilePathElementGenerator);
                        }
                    }

                    #endregion 创建lst 名称提示

                    //代码智能补全
                    if (this.AllowCompletion && FileType != null)
                    {
                        switch (FileType.Value)
                        {
                            case PvfFileType.nut:
                                ScriptCodeCompletion = new NutCodeCompletion(this, this.FileType);

                                break;

                            case PvfFileType.lst:
                            case PvfFileType.str:
                            case PvfFileType.kor:
                            case PvfFileType.bin:
                                break;

                            default:
                                ScriptCodeCompletion = new ScriptCodeCompletion(this, this.FileType);

                                break;
                        }
                    }

                    //创建 HoverTooltip
                    switch (FileType)
                    {
                        case PvfFileType.bin:
                        case PvfFileType.str:
                        case PvfFileType.txt:
                            break;

                        default:
                            if (this.PvfFile != null && this.PvfFile.FileName != "stringtable.bin" || (PvfFile != null && FileType == PvfFileType.lst && AppSetting.Instance.PvfConfig.LstFileUseScriptFile.Contains(this.PvfFile.FileName)))
                            {
                                //新的TOOLTIP
                                HoverTooltip = new ViewModels.DocumentFolder.EditorHoverTooltip.EditorHoverTooltip(this, this.PvfFile);
                            }
                            break;
                    }

                    if (this.AllowFolding)
                    {
                        InitFoldings();
                        //这里稍微有点影响效率
                        _ = UpdateFolding();
                    }
                }
                if (!ScrollBarEventIsLoaded)
                {
                    var bar = this.GetScrollViewer;
                    if (bar != null)
                    {
                        IsLoadBar_ScrollChanged = true;
                        bar.ScrollChanged += Bar_ScrollChanged;
                        ScrollBarEventIsLoaded = true;
                    }

                    //SetVerScrollVisibility(null);
                }

                await LoadFodingTimer();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.TextEditorBase_Loaded");
            }
        }

        /// <summary>
        /// 编辑器选择项被改变
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void TextArea_SelectionChanged(object? sender, EventArgs e)
        {
            //return;
        }

        public async void Test()
        {
            //得到可见区域
            var view = this.TextArea.TextView;
            TextViewPosition? start = view.GetPosition(new Point(0, 0) + view.ScrollOffset);
            TextViewPosition? end = view.GetPosition(new Point(view.ActualWidth, view.ActualHeight) + view.ScrollOffset);
            int startOffset = start != null ? this.Document.GetOffset(start.Value.Location) : this.Document.TextLength;
            int endOffset = end != null ? this.Document.GetOffset(end.Value.Location) : this.Document.TextLength;
            int startLine = this.Document.GetLineByOffset(startOffset).LineNumber;
            int endLine = this.Document.GetLineByOffset(endOffset).LineNumber;
            AppCore.Logger.Error($"{startLine}|{endLine}");
        }

        /// <summary>
        /// 获取可见区域偏移
        /// </summary>
        /// <returns></returns>
        public TextSegment? GetVisibleOffset()
        {
            try
            {
                var view = this.TextArea.TextView;
                TextViewPosition? start = view.GetPosition(new Point(0, 0) + view.ScrollOffset);
                TextViewPosition? end = view.GetPosition(new Point(view.ActualWidth, view.ActualHeight) + view.ScrollOffset);
                int startOffset = start != null ? this.Document.GetOffset(start.Value.Location) : this.Document.TextLength;
                int endOffset = end != null ? this.Document.GetOffset(end.Value.Location) : this.Document.TextLength;
                if (endOffset <= startOffset)
                {
                    return null;
                }
                return new TextSegment()
                {
                    StartOffset = startOffset,
                    EndOffset = endOffset,
                    Length = endOffset - startOffset
                };
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditorBase.GetVisibleOffset");
                return null;
            }
        }

        /// <summary>
        /// 编辑器已卸载 或已切换
        /// </summary>
        /// <param name="sender"></param>
        public void TextEditorBase_Unloaded(object sender, RoutedEventArgs e)
        {
            UnloadedFoldingTimer();
        }

        private Point GetPopupPosition(MouseEventArgs mouseArgs)
        {
            Point mousePos = mouseArgs.GetPosition(this);
            Point positionInPixels;
            // align Popup with line bottom
            TextViewPosition? logicalPos = this.GetPositionFromPoint(mousePos);
            if (logicalPos.HasValue)
            {
                var textView = this.TextArea.TextView;
                positionInPixels =
                    textView.PointToScreen(
                        textView.GetVisualPosition(logicalPos.Value, VisualYPosition.LineBottom) - textView.ScrollOffset);
                positionInPixels.X -= 4;
            }
            else
            {
                positionInPixels = PointToScreen(mousePos + new Vector(-4, 6));
            }
            // use device independent units, because Popup Left/Top are in independent units
            return positionInPixels.TransformFromDevice(this);
        }

        #region 折叠管理器

        /// <summary>
        /// 折叠定时器
        /// </summary>
        private PeriodicTimer UpdateFoldingTimer;

        /// <summary>
        /// 折叠定时器销毁锁
        /// </summary>
        private object LockUnloaded = new object();

        public FoldingStrategyBase FoldingStrategyBaseHelper;

        /// <summary>
        /// 初始化折叠
        /// </summary>
        private void InitFoldings()
        {
            try
            {
                if (this.FileType == null) return;

                switch (this.FileType.Value)
                {
                    case PvfFileType.bin:

                    case PvfFileType.lst:

                    case PvfFileType.str:

                    case PvfFileType.kor:

                    case PvfFileType.txt:
                        return;
                }
                FoldingStrategyBaseHelper = new FoldingStrategyBase(this, this.FileType);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEdtiroBase.InitFoldings");
            }
        }

        /// <summary>
        /// 允许更新折叠 在文档初始化时  在文档内容更改后
        /// </summary>
        public bool AllowUpdateFolding { get; set; } = true;

        private delegate Task UpdateFoldingDelegate();

        /// <summary>
        /// 定时器 执行 负责 重构折叠
        /// </summary>
        /// <returns></returns>
        private async Task PeriodicUpdateFolding()
        {
            int errId = 0;
            try
            {
                if (UpdateFoldingTimer != null)
                {
                    try
                    {
                        //UpdateFoldingTimer还是有可能为NULL 所以这里使用Try
                        while (UpdateFoldingTimer != null && await this.UpdateFoldingTimer.WaitForNextTickAsync())
                        {
                            errId = 0;
                            if (this.IsActive && AllowUpdateFolding)
                            {
                                errId = 1;
                                await UpdateFolding();
                                errId = 2;
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, $"折叠定时任务 ErrId:{errId}");
            }
        }

        /// <summary>
        /// 更新折叠策略
        /// </summary>
        public async Task UpdateFolding()
        {
            try
            {
                if (!this.AllowFolding)
                {
                    return;
                }
                AllowUpdateFolding = false;
                //更新折叠还有BUG
                if (FoldingStrategyBaseHelper is null)
                {
                    AllowUpdateFolding = false;

                    return;
                }
                await FoldingStrategyBaseHelper?.UpdateFoldings();

                AllowUpdateFolding = false;
            }
            catch (Exception ex)
            {
                AllowUpdateFolding = false;
                AppCore.Logger.ErrorUploadDialog(ex, "更新折叠策略");
            }
        }

        /// <summary>
        /// 获取高亮管理器
        /// </summary>
        public DocumentHighlighter GetDocumentHighlighter
        {
            get
            {
                try
                {
                    if (this.SyntaxHighlighting == null)
                    {
                        return null;
                    }
                    return new DocumentHighlighter(this.Document, this.SyntaxHighlighting);
                }
                catch (Exception ex)
                {
                    AppCore.Logger.ErrorUploadDialog(ex, "TextEditor.GetDocumentHighlighter");
                    return null;
                }
            }
        }

        /// <summary>
        /// 卸载折叠定时器
        /// </summary>
        private void UnloadedFoldingTimer()
        {
            lock (LockUnloaded)
            {
                if (UpdateFoldingTimer != null)
                {
                    try
                    {
                        UpdateFoldingTimer?.Dispose();
                        UpdateFoldingTimer = null;
                    }
                    catch (Exception ex)
                    {
                        AppCore.Logger.ErrorUploadDialog(ex, "TextEditor.UnloadedFoldingTimer");
                    }
                }
            }
        }

        /// <summary>
        /// 加载折叠定时器
        /// </summary>
        private async Task LoadFodingTimer()
        {
            if (UpdateFoldingTimer == null)
            {
                UpdateFoldingTimer = new PeriodicTimer(TimeSpan.FromSeconds(3));
                await PeriodicUpdateFolding();
            }
        }

        #endregion 折叠管理器

        public bool TextIsChanged
        {
            get { return (bool)GetValue(TextIsChangedProperty); }
            set { SetValue(TextIsChangedProperty, value); }
        }

        // Using a DependencyProperty as the backing store for TextIsChanged.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TextIsChangedProperty =
            DependencyProperty.Register("TextIsChanged", typeof(bool), typeof(TextEditorBase), new PropertyMetadata(false, new PropertyChangedCallback(TextIsChangedChangedTo)));

        private static void TextIsChangedChangedTo(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (TextEditorBase)d;
            if (control == null) return;
            if ((bool)e.NewValue)
            {
                control.AllowUpdateFolding = true;
            }
        }

        private void TextEditorBase_TextChanged(object? sender, EventArgs e)
        {
            TextIsChanged = true;
            AllowUpdateFolding = true;
        }

        /// <summary>
        /// 光标位置发生改变
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Caret_PositionChanged(object? sender, EventArgs e)
        {
            if (this.TextArea != null)
            {
                FocusCaretLine = this.TextArea.Caret.Line;
            }
        }

        #region 差异比较器

        /// <summary>
        /// 允许智能提示
        /// </summary>
        public bool AllowCompletion
        {
            get { return (bool)GetValue(AllowCompletionProperty); }
            set { SetValue(AllowCompletionProperty, value); }
        }

        // Using a DependencyProperty as the backing store for AllowCompletion.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty AllowCompletionProperty =
            DependencyProperty.Register("AllowCompletion", typeof(bool), typeof(TextEditorBase), new PropertyMetadata(false));

        /// <summary>
        /// 允许折叠
        /// </summary>
        public bool AllowFolding
        {
            get
            {
                return (bool)GetValue(AllowFoldingProperty);
            }
            set
            {
                SetValue(AllowFoldingProperty, value);
            }
        }

        // Using a DependencyProperty as the backing store for AllowFolding.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty AllowFoldingProperty =
            DependencyProperty.Register("AllowFolding", typeof(bool), typeof(TextEditorBase), new PropertyMetadata(true));

        /// <summary>
        /// 光标所在行
        /// </summary>
        public int FocusCaretLine
        {
            get { return (int)GetValue(FocusCaretProperty); }
            set { SetValue(FocusCaretProperty, value); }
        }

        // Using a DependencyProperty as the backing store for FocusCaret.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty FocusCaretProperty =
            DependencyProperty.Register("FocusCaretLine", typeof(int), typeof(TextEditorBase), new PropertyMetadata(0, new PropertyChangedCallback(FocusCaretLineChanged)));

        private static void FocusCaretLineChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (TextEditorBase)d;
            if (control == null) return;

            if (e.NewValue != null)
            {
                int value = (int)e.NewValue;
                control.TextArea.Caret.Line = value;
            }
        }

        private bool IsLoadBar_ScrollChanged = false;
        private const double ScrollOffsetChangeThreshold = 0.1d;

        public bool IsScrolling { get; private set; }

        public event EventHandler ScrollIdle;

        /// <summary>
        /// 滚动条改变事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bar_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            try
            {
                var bar = GetScrollViewer;
                if (this.EditorType == TextEditLib.TextEditorType.Diff || this.EditorType == TextEditLib.TextEditorType.Editor)
                {
                    if (Math.Abs(e.VerticalChange) > ScrollOffsetChangeThreshold)
                    {
                        MarkScrolling();
                    }

                    UpdateScrollBindingValues(bar);
                }
                if (!IsLoadBar_ScrollChanged)
                {
                    //IsLoadBar_ScrollChanged = true;
                    //bar.ScrollChanged += Bar_ScrollChanged;
                }
                ScrollViewer = bar;

                //SetVerScrollVisibility(bar);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "滚动条改变事件：Bar_ScrollChanged");
            }
        }

        private void MarkScrolling()
        {
            IsScrolling = true;
            _scrollIdleTimer.Stop();
            _scrollIdleTimer.Start();
        }

        private void ScrollIdleTimer_Tick(object sender, EventArgs e)
        {
            _scrollIdleTimer.Stop();
            if (!IsScrolling)
            {
                return;
            }

            IsScrolling = false;
            ScrollIdle?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateScrollBindingValues(ScrollViewer bar)
        {
            if (bar == null)
            {
                return;
            }

            SetDoubleValueIfChanged(MaxNumExProperty, bar.ScrollableHeight);
            SetDoubleValueIfChanged(ViewportSizeExProperty, bar.ViewportHeight);
            SetDoubleValueIfChanged(VerticalOffsetExProperty, this.VerticalOffset);
        }

        private void SetDoubleValueIfChanged(DependencyProperty property, double value)
        {
            if (Math.Abs((double)GetValue(property) - value) <= ScrollOffsetChangeThreshold)
            {
                return;
            }

            SetValue(property, value);
        }

        /// <summary>
        /// 自定义双向绑定垂直滚动条
        /// </summary>
        public double VerticalOffsetEx
        {
            get { return this.VerticalOffset; }
            set { SetValue(VerticalOffsetExProperty, value); }
        }

        // Using a DependencyProperty as the backing store for VerticalOffsetEx.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty VerticalOffsetExProperty =
            DependencyProperty.Register("VerticalOffsetEx", typeof(double), typeof(TextEditorBase), new PropertyMetadata(0.0d, new PropertyChangedCallback(VerticalOffsetExChanged)));

        private static void VerticalOffsetExChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (TextEditorBase)d;
            if (control == null) return;

            if (e.NewValue != null)
            {
                double value = (double)e.NewValue;
                if (Math.Abs(control.VerticalOffset - value) <= ScrollOffsetChangeThreshold)
                {
                    return;
                }

                control.ScrollToVerticalOffset(value);
            }
        }

        /// <summary>
        /// 滚动条最大值
        /// </summary>
        public double MaxNumEx
        {
            get { return (double)GetValue(MaxNumExProperty); }
            set { SetValue(MaxNumExProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MaxNumEx.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MaxNumExProperty =
            DependencyProperty.Register("MaxNumEx", typeof(double), typeof(TextEditorBase), new PropertyMetadata(0.0d));

        /// <summary>
        /// 滚动条 Size
        /// </summary>
        public double ViewportSizeEx
        {
            get { return (double)GetValue(ViewportSizeExProperty); }
            set { SetValue(ViewportSizeExProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ViewportSizeEx.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ViewportSizeExProperty =
            DependencyProperty.Register("ViewportSizeEx", typeof(double), typeof(TextEditorBase), new PropertyMetadata(0.0d));

        /// <summary>
        /// 当前滚动条
        /// </summary>
        public ScrollViewer ScrollViewer
        {
            get { return (ScrollViewer)GetValue(ScrollViewerProperty); }
            set { SetValue(ScrollViewerProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ScrollViewer.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ScrollViewerProperty =
            DependencyProperty.Register("ScrollViewer", typeof(ScrollViewer), typeof(TextEditorBase), new PropertyMetadata(null));

        #endregion 差异比较器

        public bool IsActive
        {
            get { return (bool)GetValue(IsActiveProperty); }
            set { SetValue(IsActiveProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsActive.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register("IsActive", typeof(bool), typeof(TextEditorBase), new PropertyMetadata(false, ActiveChanged));

        private static void ActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (TextEditorBase)d;
            if (control == null) return;
            //control.IsActiveChanged?.Invoke(Convert.ToBoolean(e.NewValue));
            if (!Convert.ToBoolean(e.NewValue))
            {
                //关闭智能翻译

                //关闭智能提示
                if (control.ScriptCodeCompletion != null)
                {
                    control.ScriptCodeCompletion.CloseWindow();
                }
            }
        }

        //public delegate void IsActiveChangedDelegate(bool isActive);

        //public event IsActiveChangedDelegate IsActiveChanged;

        public PvfFileType? FileType
        {
            get { return (PvfFileType?)GetValue(FileTypeProperty); }
            set { SetValue(FileTypeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for FileType.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty FileTypeProperty =
            DependencyProperty.Register("FileType", typeof(PvfFileType?), typeof(TextEditorBase), new PropertyMetadata(null));

        public PvfFile PvfFile
        {
            get { return (PvfFile)GetValue(PvfFileProperty); }
            set { SetValue(PvfFileProperty, value); }
        }

        // Using a DependencyProperty as the backing store for PvfFile.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PvfFileProperty =
            DependencyProperty.Register("PvfFile", typeof(PvfFile), typeof(TextEditorBase), new PropertyMetadata(null));

        public void Dispose2()
        {
            try
            {
                var bar = GetScrollViewer;
                bar.ScrollChanged -= Bar_ScrollChanged;
                this.TextArea.TextView.MouseHoverStopped -= TextView_MouseHoverStopped;
                this.TextArea.Caret.PositionChanged += Caret_PositionChanged;

                this.Loaded -= this.TextEditorBase_Loaded;
                this.Unloaded -= this.TextEditorBase_Unloaded;
                this.Document.TextChanged -= TextEditorBase_TextChanged;

                this.TextArea.SelectionChanged -= TextArea_SelectionChanged;
                _scrollIdleTimer.Stop();
                _scrollIdleTimer.Tick -= ScrollIdleTimer_Tick;
                ScrollIdle = null;
                UnloadedFoldingTimer();
                FoldingStrategyBaseHelper?.Dispose();
                ScriptCodeCompletion?.Dispose();

                HoverTooltip?.Dispose();
                TextArea.TextView.ElementGenerators?.Clear();
                this.TextArea.TextView.BackgroundRenderers.Clear();
                this.Dispose();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "TextEditor.Dispose2");
            }
        }
    }
}
