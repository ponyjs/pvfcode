using DevExpress.Xpf.Editors;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace PvfCode.Controls.TextEditorFolder
{
    /// <summary>
    /// SearchPanel.xaml 的交互逻辑
    /// </summary>
    public partial class SearchPanel : UserControl
    {
        public SearchPanel()
        {
            InitializeComponent();
        }

        private void TextBoxPlus_PastingEvent(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string pastingText = (string)e.DataObject.GetData(typeof(string));
                if (!string.IsNullOrEmpty(pastingText))
                {
                    if (pastingText.Contains("\r\n"))
                    {
                        if (sender is AutoSuggestEdit)
                        {
                            var input = (AutoSuggestEdit)sender;

                            if (input.SelectionLength > 0)
                            {
                                var vm = (SearchViewModel)this.DataContext;
                                if (input.Name == "findKeywordText")
                                {
                                    vm.Config.FindKeyword = ReplaceAt(vm.Config.FindKeyword, input.SelectionStart, input.SelectionLength, pastingText);
                                }
                                else
                                {
                                    vm.Config.ReplaceKeyword = ReplaceAt(vm.Config.ReplaceKeyword, input.SelectionStart, input.SelectionLength, pastingText);
                                }
                            }
                            else
                            {
                                input.Text = input.Text.Insert(input.CaretIndex, pastingText);
                            }

                            e.CancelCommand();
                        }
                    }
                }
            }
        }

        public static string ReplaceAt(string str, int index, int length, string replace)
        {
            return string.Create(str.Length - length + replace.Length, (str, index, length, replace),
                (span, state) =>
                {
                    state.str.AsSpan().Slice(0, state.index).CopyTo(span);
                    state.replace.AsSpan().CopyTo(span.Slice(state.index));
                    state.str.AsSpan().Slice(state.index + state.length).CopyTo(span.Slice(state.index + state.replace.Length));
                });
        }

        private void SearchPanel_Loaded(object sender, RoutedEventArgs e)
        {
            var vm = (SearchViewModel)this.DataContext;
            if (vm == null)
            {
                return;
            }
            vm.SetFindKeywordFocused = SetFindKeywordFocused;
            DataObject.AddPastingHandler(findKeywordText, TextBoxPlus_PastingEvent);
            DataObject.AddPastingHandler(replaceKeywordTextBox, TextBoxPlus_PastingEvent);
        }

        private void SetFindKeywordFocused()
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                //this.Focus();
                this.findKeywordText.Focus();
            }));
        }

        //查找输入框回车按下
        private void ComboBoxEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control))
            {
                var vm = (SearchViewModel)this.DataContext;
                if (!string.IsNullOrEmpty(vm.Config.FindKeyword))
                {
                    //AppCore.Logger.Error(vm.Config.FindKeyword[vm.Config.FindKeyword.Length-1].ToString());
                }
                vm.OnFindMain();
                e.Handled = true;
            }
        }

        //替换输入框回车按下
        private void ComboBoxEdit_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control))
            {
                var vm = (SearchViewModel)this.DataContext;
                vm.OnReplace(false);
                e.Handled = true;
            }
        }

        public double MaxWidthValue
        {
            get { return (double)GetValue(MaxWidthValueProperty); }
            set { SetValue(MaxWidthValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MaxWidthValue.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MaxWidthValueProperty =
            DependencyProperty.Register("MaxWidthValue", typeof(double), typeof(SearchPanel), new PropertyMetadata(0.0d));

        /// <summary>
        /// 调整大小
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Thumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            var c = this.gridMain;
            var thumb = sender as FrameworkElement;
            double left, right, width;
            if (thumb.HorizontalAlignment == HorizontalAlignment.Left)
            {
                right = c.Margin.Right;
                left = c.Margin.Left + e.HorizontalChange;
                width = (double.IsNaN(c.Width) ? c.ActualWidth : c.Width) - e.HorizontalChange;
                if (width > this.MaxWidthValue - 32)
                {
                    width = MaxWidthValue - 32;
                }
                if (width < 300)
                {
                    width = 300;
                }
                //AppCore.Logger.Success($"Width:{width} | max：{this.MaxWidthValue}");
                if (thumb.HorizontalAlignment != HorizontalAlignment.Center && thumb.HorizontalAlignment != HorizontalAlignment.Stretch)
                {
                    if (width >= 0)
                    {
                        //c.Margin = new Thickness(left, c.Margin.Top, right, c.Margin.Bottom);
                        c.Width = width;
                        //AppCore.Logger.Success(width.ToString());
                    }
                }
            }
        }

        private void searchControl_Unloaded(object sender, RoutedEventArgs e)
        {
            DataObject.RemovePastingHandler(findKeywordText, TextBoxPlus_PastingEvent);
            DataObject.RemovePastingHandler(replaceKeywordTextBox, TextBoxPlus_PastingEvent);
        }
        //解决输入框多行时全选使用中文输入法崩溃的问题
        private void findKeywordText_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != System.Windows.Input.Key.Enter)
            {
                var input = (AutoSuggestEdit)sender;
                if (!string.IsNullOrEmpty(input.SelectedText) && input.SelectedText.Contains("\r\n") && input.SelectedText == input.Text)
                {

                    input.Text = string.Empty;
                }
            }
        }
    }
}