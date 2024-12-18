using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    /// <summary>
    /// Interaction logic for WindowCompletion.xaml
    /// </summary>
    public partial class WindowCompletion : CompletionWindowBase
    {
        //private readonly CompletionList completionList = new();
        private readonly TextEditorBase EditorBase;

        /// <summary>
        /// 获取此完成窗口中使用的完成列表。
        /// </summary>
        public CompletionList CompletionList
        {
            get { return completionList; }
        }

        private readonly PvfFileType? FileType;

        /// <summary>
        /// 构造函数 创建新的代码完成窗口
        /// </summary>
        public WindowCompletion(TextEditorBase editorBase, TextArea textArea, PvfFileType? pvfFileType, int startOffSet, int endOffset) : base(editorBase, textArea, startOffSet, endOffset)
        {
            try
            {
                this.EditorBase = editorBase;
                this.FileType = pvfFileType;
                InitializeComponent();
                // keep height automatic
                this.CloseAutomatically = true;
                this.SizeToContent = SizeToContent.WidthAndHeight;
                this.MaxHeight = 250;
                this.MinHeight = 15;
                this.MinWidth = 300;
                toolTip.PlacementTarget = this;
                toolTip.Placement = PlacementMode.Right;

                AttachEvents();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.WindowCompletion");
            }
        }

        private void ToolTip_Closed(object? sender, EventArgs e)
        {
            if (this.toolTip != null)
            {
                this.toolTip.DataContext = null;
            }
            App.Current.MainWindow.Activate();
        }

        #region ToolTip handling

        /// <summary>
        /// 完成列表选择已更改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CompletionList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    if (toolTip == null)
                    {
                        return;
                    }
                    toolTip.IsOpen = false;

                    var item = completionList.SelectedItem;
                    if (item == null)
                        return;
                    var listBox = this.completionList.ListBox;
                    var listBoxItem = listBox.ItemContainerGenerator.ContainerFromItem(listBox.SelectedItem) as ListBoxItem;

                    if (listBoxItem != null)
                    {
                        var point = GetListBoxSelectItemPoint();
                        toolTip.HorizontalOffset = point.X - 2;
                        toolTip.VerticalOffset = point.Y;
                    }

                    var vm = new CodeCompletionToolTipViewModel(item, this.FileType);
                    toolTip.DataContext = vm;
                    toolTip.IsOpen = true;
                    vm.Loaded(null);
                }
                catch (Exception ex)
                {
                    AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.CompletionList_SelectionChanged");
                }
            });
        }

        /// <summary>
        /// 获取 ListBoxSelectItem偏移
        /// </summary>
        /// <returns></returns>
        private Point GetListBoxSelectItemPoint()
        {
            var listBox = this.completionList.ListBox;
            var selectedItemContainer = listBox.ItemContainerGenerator.ContainerFromItem(listBox.SelectedItem) as UIElement;

            var pointOnSelectedItem = new Point(); // top-left corner
            var s = new Point();
            var pointOnScreen = selectedItemContainer.PointToScreen(s);
            var pointRelativeToWindow = selectedItemContainer.TranslatePoint(pointOnSelectedItem, this);

            return pointRelativeToWindow;
        }

        #endregion ToolTip handling

        /// <summary>
        /// 请求插入完成列表
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CompletionList_InsertionRequested(object? sender, EventArgs e)
        {
            try
            {
                Close();
                // The window must close before Complete() is called.
                // If the Complete callback pushes stacked input handlers, we don't want to pop those when the CC window closes.
                var item = completionList.SelectedItem;
                if (item != null)
                {
                    item.Complete(this.EditorBase, this.TextArea, new AnchorSegment(this.TextArea.Document, this.StartOffset, this.EndOffset - this.StartOffset), e);

                    //判断当前
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.CompletionList_InsertionRequested");
            }
        }

        /// <summary>
        /// 加载事件
        /// </summary>
        private void AttachEvents()
        {
            try
            {
                this.completionList.InsertionRequested += CompletionList_InsertionRequested;
                this.completionList.SelectionChanged += CompletionList_SelectionChanged;
                CompletionList.CloseCompletionWindow += CompletionList_CloseCompletionWindow;
                this.TextArea.Caret.PositionChanged += CaretPositionChanged;
                this.TextArea.MouseWheel += TextArea_MouseWheel;
                this.TextArea.PreviewTextInput += TextArea_PreviewTextInput;
                this.StateChanged += WindowCompletion_StateChanged;
                this.parentWindow.StateChanged += WindowCompletion_StateChanged;
                this.parentWindow.Deactivated += WindowCompletion_Deactivated;
                toolTip.Closed += ToolTip_Closed;
                completionList.Loaded += WindowCompletion_Loaded;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.AttachEvents");
            }
        }

        private void CompletionList_CloseCompletionWindow(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void WindowCompletion_Deactivated(object? sender, EventArgs e)
        {
            if (toolTip != null)
            {
                toolTip.IsOpen = false;
            }
        }

        private void WindowCompletion_StateChanged(object? sender, EventArgs e)
        {
            try
            {
                if (this.WindowState == WindowState.Minimized || parentWindow.WindowState == WindowState.Minimized)
                {
                    //this.Close();
                    if (toolTip != null)
                    {
                        toolTip.IsOpen = false;
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.WindowCompletion_StateChanged");
            }
        }

        /// <summary>
        /// 卸载事件
        /// </summary>
        protected override void DetachEvents()
        {
            this.completionList.InsertionRequested -= CompletionList_InsertionRequested;
            this.completionList.SelectionChanged -= CompletionList_SelectionChanged;
            this.TextArea.Caret.PositionChanged -= CaretPositionChanged;
            this.TextArea.MouseWheel -= TextArea_MouseWheel;
            this.TextArea.PreviewTextInput -= TextArea_PreviewTextInput;
            toolTip.Closed -= ToolTip_Closed;
            this.StateChanged -= WindowCompletion_StateChanged;
            this.parentWindow.StateChanged -= WindowCompletion_StateChanged;
            toolTip.Closed -= ToolTip_Closed;
            completionList.Loaded -= WindowCompletion_Loaded;
            CompletionList.CloseCompletionWindow -= CompletionList_CloseCompletionWindow;
            base.DetachEvents();
        }

        /// <summary>
        /// 关闭时
        /// </summary>
        /// <param name="e"></param>
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (toolTip != null)
            {
                toolTip.IsOpen = false;
                toolTip = null;
            }
        }

        /// <summary>
        /// 键盘按下时
        /// </summary>
        /// <param name="e"></param>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!e.Handled)
            {
                completionList?.HandleKey(e);
            }
        }

        /// <summary>
        /// 预览文本输入
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextArea_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            try
            {
                e.Handled = RaiseEventPair(this, PreviewTextInputEvent, TextInputEvent,
                                    new TextCompositionEventArgs(e.Device, e.TextComposition));
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// 文本区域鼠标滚轮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextArea_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = RaiseEventPair(GetScrollEventTarget(),
                                       PreviewMouseWheelEvent, MouseWheelEvent,
                                       new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta));
        }

        /// <summary>
        /// 获取滚动事件目标
        /// </summary>
        /// <returns></returns>
        private UIElement GetScrollEventTarget()
        {
            if (completionList == null)
                return this;
            return completionList.ScrollViewer ?? completionList.ListBox ?? (UIElement)completionList;
        }

        /// <summary>
        /// 获取/设置是否自动关闭完成窗口。
        /// 默认值为true。
        /// </summary>
        public bool CloseAutomatically { get; set; }

        /// <summary>
        /// 关闭对焦丢失
        /// </summary>
        protected override bool CloseOnFocusLost
        {
            get { return this.CloseAutomatically; }
        }

        /// <summary>
        /// 设置此标志后，如果插入符号移动到
        ///允许范围的开始。这在Ctrl+Space和“键入时完成”中很有用，
        /// 但不包括点补全。
        /// 如果closeautomatic为false则无效。
        /// </summary>
        public bool CloseWhenCaretAtBeginning { get; set; }

        /// <summary>
        /// 插入符号位置已更改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CaretPositionChanged(object? sender, EventArgs e)
        {
            try
            {
                int offset = this.TextArea.Caret.Offset;
                if (offset == this.StartOffset)
                {
                    if (CloseAutomatically && CloseWhenCaretAtBeginning)
                    {
                        Close();
                    }
                    else
                    {
                        completionList.SelectItem(string.Empty);
                    }
                    return;
                }
                if (offset < this.StartOffset || offset > this.EndOffset)
                {
                    if (CloseAutomatically)
                    {
                        Close();
                    }
                }
                else
                {
                    TextDocument document = this.TextArea.Document;
                    if (document != null)
                    {
                        var text = document.GetText(this.StartOffset, offset - this.StartOffset);
                        if (string.IsNullOrEmpty(text))
                        {
                            Close();
                        }
                        else
                        {
                            completionList.SelectItem(document.GetText(this.StartOffset, offset - this.StartOffset));
                        }
                    }
                }
            }
            catch (Exception )
            {
                //这个错误可以忽略
                //AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.CaretPositionChanged");
            }
        }

        private void WindowCompletion_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                TextDocument document = this.TextArea.Document;
                if (StartOffset<= 0 || StartOffset > document.TextLength || this.EndOffset < 0 || this.EndOffset > document.TextLength)
                {
                    return;
                }
                var text = document.GetText(this.StartOffset, this.EndOffset - this.StartOffset);
                if (!string.IsNullOrEmpty(text))
                {
                    completionList?.SelectItem(text);
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.WindowCompletion_Loaded");
            }
        }

        /// <summary>
        /// 添加智能提示数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAddCompletionData_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            try
            {
                var newData = Models.CodeCompletionModels.CodeCompletionData.Create(this.FileType.Value);
                WindowAddCodeCompletionData window = new WindowAddCodeCompletionData(newData, true)
                {
                    Owner = App.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                };
                window.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.BtnAddCompletionData_ItemClick");
            }
        }

        /// <summary>
        /// 删除当前选中智能提示数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void BtnDeleteAddCompletionData_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            try
            {
                var item = completionList.SelectedItem;
                if (item == null)
                    return;
                if (AppSetting.Instance.EditConfig.DeleteCompletionData(item))
                {
                    await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, "删除成功", Res.Instance.VisualStudioBlendLogo2015Pre_16x));
                    this.Close();
                }
                else
                {
                    AppCore.ShowMsg("你只能删除自己添加的数据 公开共享的数据无权删除！");
                    //this.Close();
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.BtnDeleteAddCompletionData_ItemClick");
            }
        }

        /// <summary>
        /// 编辑选中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnEditCompletionData_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            try
            {
                var item = completionList.SelectedItem;
                if (item == null)
                    return;
                WindowAddCodeCompletionData window = new WindowAddCodeCompletionData(item, false)
                {
                    Owner = App.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                };
                window.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowCompletion.BtnEditCompletionData_ItemClick");
            }
        }
    }
}