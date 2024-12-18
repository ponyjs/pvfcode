using DevExpress.Xpf.Core;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.AvalonEdit.Rendering;
using ICSharpCode.AvalonEdit.Utils;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    /// <summary>
    /// 完成窗口的基类。处理将窗口定位在插入符号处。
    /// </summary>
    public class CompletionWindowBase : ThemedWindow
    {
        internal CodeCompletionToolTip toolTip { get; set; } = new();

        static CompletionWindowBase()
        {
            WindowStyleProperty.OverrideMetadata(typeof(CompletionWindowBase), new FrameworkPropertyMetadata(WindowStyle.None));
            ShowActivatedProperty.OverrideMetadata(typeof(CompletionWindowBase), new FrameworkPropertyMetadata(Boxes.False));
            ShowInTaskbarProperty.OverrideMetadata(typeof(CompletionWindowBase), new FrameworkPropertyMetadata(Boxes.False));
        }

        /// <summary>
        /// 获取父TextArea。
        /// </summary>
        public TextArea TextArea { get; private set; }

        /// <summary>
        /// 父窗口
        /// </summary>
        public Window parentWindow;

        private TextDocument document;
        private readonly TextEditorBase EditorBase;

        /// <summary>
        /// 获取/设置完成窗口处于打开状态的文本范围的开始。
        /// 此文本部分用于确定用于通过键入在完成列表中选择条目的文本。
        /// </summary>
        public int StartOffset { get; set; }

        /// <summary>
        /// 获取/设置完成窗口处于打开状态的文本范围的结束。
        /// 此文本部分用于确定用于通过键入在完成列表中选择条目的文本。
        /// </summary>
        public int EndOffset { get; set; }

        /// <summary>
        /// 获取窗口是否在当前行的上方打开。
        /// </summary>
        protected bool IsUp { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CompletionWindowBase(TextEditorBase editorBase, TextArea textArea, int startOffSet, int endOffset)
        {
            try
            {
                if (textArea == null)
                    throw new ArgumentNullException("textArea");
                this.TextArea = textArea;
                this.EditorBase = editorBase;
                parentWindow = Window.GetWindow(textArea);
                this.Owner = parentWindow;
                this.AddHandler(MouseUpEvent, new MouseButtonEventHandler(OnMouseUp), true);
                this.Padding = new Thickness(0, 0, 0, 0);

                //开始文本定位于高亮节点的起点

                this.StartOffset = startOffSet;
                this.EndOffset = endOffset;
                //StartOffset = EndOffset = this.TextArea.Caret.Offset;

                this.BorderThickness = new Thickness(0, 0, 0, 0);
                AttachEvents();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionWindowBase.CompletionWindowBase");
            }
        }

        #region Event Handlers

        /// <summary>
        /// 加载事件
        /// </summary>
        private void AttachEvents()
        {
            try
            {
                document = this.TextArea.Document;
                if (document != null)
                {
                    document.Changing += TextArea_Document_Changing;
                }
                // LostKeyboardFocus seems to be more reliable than PreviewLostKeyboardFocus - see SD-1729
                this.TextArea.LostKeyboardFocus += TextAreaLostFocus;
                this.toolTip.editor.TextArea.LostKeyboardFocus += TextAreaLostFocus;
                //((this.toolTip.nickNamePar.ContentTemplate.LoadContent() as Grid).Children[1] as TextBox).LostKeyboardFocus += TextAreaLostFocus;
                //(this.toolTip.share.ContentTemplate.LoadContent() as CheckBox).LostKeyboardFocus += TextAreaLostFocus;

                //((this.toolTip.nickNamePar.ContentTemplate.LoadContent() as Grid).Children[1] as TextBox).LostKeyboardFocus+=

                this.TextArea.TextView.ScrollOffsetChanged += TextViewScrollOffsetChanged;
                this.TextArea.DocumentChanged += TextAreaDocumentChanged;
                if (parentWindow != null)
                {
                    parentWindow.LocationChanged += parentWindow_LocationChanged;
                }

                // close previous completion windows of same type
                foreach (InputHandler x in this.TextArea.StackedInputHandlers.OfType<InputHandler>())
                {
                    if (x.window.GetType() == this.GetType())
                        this.TextArea.PopStackedInputHandler(x);
                }

                myInputHandler = new InputHandler(this);
                this.TextArea.PushStackedInputHandler(myInputHandler);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionWindowBase.AttachEvents");
            }
        }

        /// <summary>
        /// 卸载事件
        /// </summary>
        protected virtual void DetachEvents()
        {
            try
            {
                if (document != null)
                {
                    document.Changing -= TextArea_Document_Changing;
                }
                this.TextArea.LostKeyboardFocus -= TextAreaLostFocus;
                this.toolTip.editor.TextArea.LostKeyboardFocus -= TextAreaLostFocus;
                //(this.toolTip.share.ContentTemplate.LoadContent() as CheckBox).LostKeyboardFocus -= TextAreaLostFocus;
                //((this.toolTip.nickNamePar.ContentTemplate.LoadContent() as Grid).Children[1] as TextBox).LostKeyboardFocus -= TextAreaLostFocus;
                this.TextArea.TextView.ScrollOffsetChanged -= TextViewScrollOffsetChanged;
                this.TextArea.DocumentChanged -= TextAreaDocumentChanged;
                if (parentWindow != null)
                {
                    parentWindow.LocationChanged -= parentWindow_LocationChanged;
                }
                this.TextArea.PopStackedInputHandler(myInputHandler);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionWindowBase.DetachEvents");
            }
        }

        #region InputHandler

        private InputHandler myInputHandler;

        /// <summary>
        /// 一个虚拟输入处理程序(只调用默认输入处理程序)。
        ///这用于确保在任何其他输入处理程序时关闭完成窗口
        /// 变得活跃。
        /// </summary>
        private sealed class InputHandler : TextAreaStackedInputHandler
        {
            internal readonly CompletionWindowBase window;

            public InputHandler(CompletionWindowBase window)
                : base(window.TextArea)
            {
                Debug.Assert(window != null);
                this.window = window;
            }

            public override void Detach()
            {
                base.Detach();
                window.Close();
            }

            private const Key KeyDeadCharProcessed = (Key)0xac; // Key.DeadCharProcessed; // new in .NET 4

            public override void OnPreviewKeyDown(KeyEventArgs e)
            {
                // prevents crash when typing deadchar while CC window is open
                if (e.Key == KeyDeadCharProcessed)
                    return;
                e.Handled = RaiseEventPair(window, PreviewKeyDownEvent, KeyDownEvent,
                                           new KeyEventArgs(e.KeyboardDevice, e.InputSource, e.Timestamp, e.Key));
            }

            public override void OnPreviewKeyUp(KeyEventArgs e)
            {
                if (e.Key == KeyDeadCharProcessed)
                    return;
                e.Handled = RaiseEventPair(window, PreviewKeyUpEvent, KeyUpEvent,
                                           new KeyEventArgs(e.KeyboardDevice, e.InputSource, e.Timestamp, e.Key));
            }
        }

        #endregion InputHandler

        /// <summary>
        /// 文本视图 滚动偏移 已更改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextViewScrollOffsetChanged(object? sender, EventArgs e)
        {
            try
            {
                // Workaround for crash #1580 (reproduction steps unknown):
                // NullReferenceException in System.Windows.Window.CreateSourceWindow()
                if (!sourceIsInitialized)
                    return;

                IScrollInfo scrollInfo = this.TextArea.TextView;
                Rect visibleRect = new Rect(scrollInfo.HorizontalOffset, scrollInfo.VerticalOffset, scrollInfo.ViewportWidth, scrollInfo.ViewportHeight);
                // close completion window when the user scrolls so far that the anchor position is leaving the visible area
                if (visibleRect.Contains(visualLocation) || visibleRect.Contains(visualLocationTop))
                    UpdatePosition();
                else
                    Close();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionWindowBase.TextViewScrollOffsetChanged");
            }
        }

        /// <summary>
        /// 文本区域文档已更改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextAreaDocumentChanged(object? sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// 文本区域失去焦点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextAreaLostFocus(object? sender, RoutedEventArgs e)
        {
            try
            {
                //应先判断鼠标是否在 TooTip内部
                //AppCore.Logger.Error(toolTip.editor.TextArea.IsMouseOver.ToString());

                //var checkIsOver = (this.toolTip.share.ContentTemplate.LoadContent() as CheckBox).Focusable;

                var editorIsOver = toolTip.editor.TextArea.Focusable;

                if (!editorIsOver)
                {
                    Dispatcher.BeginInvoke(new Action(CloseIfFocusLost), DispatcherPriority.Background);
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionWindowBase.TextAreaLostFocus");
            }
        }

        /// <summary>
        /// 父窗口位置已更改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void parentWindow_LocationChanged(object? sender, EventArgs e)
        {
            UpdatePosition();
        }

        /// <summary>
        /// 停用时
        /// </summary>
        /// <param name="e"></param>
        protected override void OnDeactivated(EventArgs e)
        {
            base.OnDeactivated(e);
            Dispatcher.BeginInvoke(new Action(CloseIfFocusLost), DispatcherPriority.Background);
        }

        #endregion Event Handlers

        /// <summary>
        /// 引发WPF控件的隧道/冒泡事件对。
        /// </summary>
        /// <param name="target">触发事件的WPF控件。</param>
        /// <param name="previewEvent">隧道事件。</param>
        /// <param name="event">冒泡事件。</param>
        /// <param name="args">使用的事件参数。</param>
        /// <returns>The <see cref="RoutedEventArgs.Handled"/> 事件参数的值。</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate")]
        protected static bool RaiseEventPair(UIElement target, RoutedEvent previewEvent, RoutedEvent @event, RoutedEventArgs args)
        {
            try
            {
                if (target == null)
                    throw new ArgumentNullException("target");
                if (previewEvent == null)
                    throw new ArgumentNullException("previewEvent");
                if (@event == null)
                    throw new ArgumentNullException("event");
                if (args == null)
                    throw new ArgumentNullException("args");
                args.RoutedEvent = previewEvent;
                target.RaiseEvent(args);
                args.RoutedEvent = @event;
                target.RaiseEvent(args);
                return args.Handled;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionWindowBase.RaiseEventPair");
                return false;
            }
        }

        /// <summary>
        /// 鼠标按下 向上时 特殊处理程序:handledEventsToo
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            ActivateParentWindow();
        }

        /// <summary>
        /// 激活父窗口。
        /// </summary>
        protected virtual void ActivateParentWindow()
        {
            if (parentWindow != null)
                parentWindow.Activate();
        }

        /// <summary>
        /// 如果失去焦点则关闭
        /// </summary>
        private void CloseIfFocusLost()
        {
            if (CloseOnFocusLost)
            {
                //Debug.WriteLine("CloseIfFocusLost: this.IsActive=" + this.IsActive + " IsTextAreaFocused=" + IsTextAreaFocused);

                if (!this.IsActive && !IsTextAreaFocused)
                {
                    Close();
                }
            }
        }

        /// <summary>
        /// 获取在文本编辑器失去焦点时是否应自动关闭完成窗口。
        /// </summary>
        protected virtual bool CloseOnFocusLost
        {
            get { return true; }
        }

        /// <summary>
        /// 文本区域是否聚焦
        /// </summary>
        private bool IsTextAreaFocused
        {
            get
            {
                if (parentWindow != null && !parentWindow.IsActive)
                    return false;
                return this.TextArea.IsKeyboardFocused;
            }
        }

        /// <summary>
        /// 源已初始化
        /// </summary>
        private bool sourceIsInitialized;

        /// <summary>
        /// 在源初始化时
        /// </summary>
        /// <param name="e"></param>
        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            if (document != null && this.StartOffset != this.TextArea.Caret.Offset)
            {
                SetPosition(new TextViewPosition(document.GetLocation(this.StartOffset)));
            }
            else
            {
                SetPosition(this.TextArea.Caret.Position);
            }
            sourceIsInitialized = true;
        }

        /// <summary>
        /// 窗体关闭时
        /// </summary>
        /// <param name="e"></param>
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            DetachEvents();
        }

        /// <summary>
        /// 键盘按下
        /// </summary>
        /// <param name="e"></param>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!e.Handled && e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        /// <summary>
        /// 可视位置顶部
        /// </summary>

        private Point visualLocation, visualLocationTop;

        /// <summary>
        /// 将完成窗口定位到指定位置。
        /// </summary>
        protected void SetPosition(TextViewPosition position)
        {
            TextView textView = this.TextArea.TextView;

            visualLocation = textView.GetVisualPosition(position, VisualYPosition.LineBottom);
            visualLocationTop = textView.GetVisualPosition(position, VisualYPosition.LineTop);
            UpdatePosition();
        }

        /// <summary>
        /// 基于父TextView位置和屏幕工作区更新CompletionWindow的位置。
        /// 它确保CompletionWindow在屏幕上是完全可见的。
        /// </summary>
        protected void UpdatePosition()
        {
            TextView textView = this.TextArea.TextView;
            if (PresentationSource.FromVisual(textView) == null)
                return;

            // PointToScreen returns device dependent units (physical pixels)
            Point location = textView.PointToScreen(visualLocation - textView.ScrollOffset);
            Point locationTop = textView.PointToScreen(visualLocationTop - textView.ScrollOffset);

            // Let's use device dependent units for everything
            Size completionWindowSize = new Size(this.ActualWidth, this.ActualHeight).TransformToDevice(textView);
            Rect bounds = new Rect(location, completionWindowSize);
            Rect workingScreen = System.Windows.Forms.Screen.GetWorkingArea(location.ToSystemDrawing()).ToWpf();
            if (!workingScreen.Contains(bounds))
            {
                if (bounds.Left < workingScreen.Left)
                {
                    bounds.X = workingScreen.Left;
                }
                else if (bounds.Right > workingScreen.Right)
                {
                    bounds.X = workingScreen.Right - bounds.Width;
                }
                if (bounds.Bottom > workingScreen.Bottom)
                {
                    bounds.Y = locationTop.Y - bounds.Height;
                    IsUp = true;
                }
                else
                {
                    IsUp = false;
                }
                if (bounds.Y < workingScreen.Top)
                {
                    bounds.Y = workingScreen.Top;
                }
            }
            // Convert the window bounds to device independent units
            bounds = bounds.TransformFromDevice(textView);
            this.Left = bounds.X;
            this.Top = bounds.Y;
        }

        /// <summary>
        /// 渲染大小已更改时
        /// </summary>
        /// <param name="sizeInfo"></param>
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            if (sizeInfo.HeightChanged && IsUp)
            {
                this.Top += sizeInfo.PreviousSize.Height - sizeInfo.NewSize.Height;
            }
        }

        /// <summary>
        /// 获取/设置补全窗口是否应期望在起始偏移量处插入文本，
        /// 不是进入补全区域，而是在补全区域之前。
        /// </summary>
        /// <remarks>此属性只允许一次插入，将其重置为false
        /// 当插入发生时.</remarks>
        public bool ExpectInsertionBeforeStart { get; set; }

        /// <summary>
        /// 文档已更改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextArea_Document_Changing(object? sender, DocumentChangeEventArgs e)
        {
            try
            {
                if (e.Offset + e.RemovalLength == this.StartOffset && e.RemovalLength > 0 || (e.Offset == this.StartOffset))
                {
                    Close(); // removal immediately in front of completion segment: close the window
                             // this is necessary when pressing backspace after dot-completion
                }
                if (e.Offset == StartOffset && e.RemovalLength == 0 && ExpectInsertionBeforeStart)
                {
                    StartOffset = e.GetNewOffset(StartOffset, AnchorMovementType.AfterInsertion);
                    this.ExpectInsertionBeforeStart = false;
                }
                else
                {
                    StartOffset = e.GetNewOffset(StartOffset, AnchorMovementType.BeforeInsertion);
                }
                EndOffset = e.GetNewOffset(EndOffset, AnchorMovementType.AfterInsertion);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionWindowBase.TextArea_Document_Changing");
            }
        }
    }
}