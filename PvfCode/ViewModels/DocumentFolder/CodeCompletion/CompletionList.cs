using ICSharpCode.AvalonEdit.Utils;
using PvfCode.Models.CodeCompletionModels;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Utools;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    /// <summary>
    /// The listbox used inside the CompletionWindow, contains CompletionListBox.
    /// </summary>
    public class CompletionList : Control
    {
        static CompletionList()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(CompletionList),
                                                     new FrameworkPropertyMetadata(typeof(CompletionList)));
        }

        private bool isFiltering { get; set; } = true;

        /// <summary>
        /// 如果为真，则CompletionList被过滤以只显示匹配的条目。还支持按子字符串搜索。
        /// 如果为false，启用旧的行为:不过滤，通过string.StartsWith搜索。
        /// </summary>
        public bool IsFiltering
        {
            get { return isFiltering; }
            set { isFiltering = value; }
        }

        /// <summary>
        /// Dependency property for <see cref="EmptyTemplate" />.
        /// </summary>
        public static readonly DependencyProperty EmptyTemplateProperty =
            DependencyProperty.Register("EmptyTemplate", typeof(ControlTemplate), typeof(CompletionList),
                                        new FrameworkPropertyMetadata());

        /// <summary>
        /// Content of EmptyTemplate will be shown when CompletionList contains no items.
        /// If EmptyTemplate is null, nothing will be shown.
        /// </summary>
        public ControlTemplate EmptyTemplate
        {
            get { return (ControlTemplate)GetValue(EmptyTemplateProperty); }
            set { SetValue(EmptyTemplateProperty, value); }
        }

        /// <summary>
        /// Is raised when the completion list indicates that the user has chosen
        /// an entry to be completed.
        /// </summary>
        public event EventHandler InsertionRequested;

        /// <summary>
        /// 请求关闭代码完成窗口
        /// </summary>
        public event EventHandler CloseCompletionWindow;

        /// <summary>
        /// Raises the InsertionRequested event.
        /// </summary>
        public void RequestInsertion(EventArgs e)
        {
            if (InsertionRequested != null)
                InsertionRequested(this, e);
        }

        private CompletionListBox listBox;

        /// <inheritdoc/>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            try
            {
                listBox = GetTemplateChild("PART_ListBox") as CompletionListBox;
                if (listBox != null)
                {
                    listBox.ItemsSource = CompletionData;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.OnApplyTemplate");
            }
        }

        /// <summary>
        /// Gets the list box.
        /// </summary>
        public CompletionListBox ListBox
        {
            get
            {
                if (listBox == null)
                    ApplyTemplate();
                return listBox;
            }
        }

        /// <summary>
        /// Gets the scroll viewer used in this list box.
        /// </summary>
        public ScrollViewer ScrollViewer
        {
            get { return listBox != null ? listBox.scrollViewer : null; }
        }

        public ObservableCollection<CodeCompletionData> CompletionData { get; set; } = new ObservableCollection<CodeCompletionData>();

        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!e.Handled)
            {
                HandleKey(e);
            }
        }

        /// <summary>
        /// Handles a key press. Used to let the completion list handle key presses while the
        /// focus is still on the text editor.
        /// </summary>
        public void HandleKey(KeyEventArgs e)
        {
            if (listBox == null)
                return;
            try
            {
                // We have to do some key handling manually, because the default doesn't work with
                // our simulated events.
                // Also, the default PageUp/PageDown implementation changes the focus, so we avoid it.
                switch (e.Key)
                {
                    case Key.Down:
                        e.Handled = true;
                        listBox.SelectIndex(listBox.SelectedIndex + 1);
                        break;

                    case Key.Up:
                        e.Handled = true;
                        listBox.SelectIndex(listBox.SelectedIndex - 1);
                        break;

                    case Key.PageDown:
                        e.Handled = true;
                        listBox.SelectIndex(listBox.SelectedIndex + listBox.VisibleItemCount);
                        break;

                    case Key.PageUp:
                        e.Handled = true;
                        listBox.SelectIndex(listBox.SelectedIndex - listBox.VisibleItemCount);
                        break;

                    case Key.Home:
                        e.Handled = true;
                        listBox.SelectIndex(0);
                        break;

                    case Key.End:
                        e.Handled = true;
                        listBox.SelectIndex(listBox.Items.Count - 1);
                        break;

                    case Key.Tab:
                    case Key.Enter:
                        e.Handled = true;
                        RequestInsertion(e);
                        break;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.HandleKey");
            }
        }

        /// <inheritdoc/>
        protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            try
            {
                if (e.ChangedButton == MouseButton.Left)
                {
                    // only process double clicks on the ListBoxItems, not on the scroll bar
                    if (ExtensionMethods.VisualAncestorsAndSelf(e.OriginalSource as DependencyObject).TakeWhile(obj => obj != this).Any(obj => obj is ListBoxItem))
                    {
                        e.Handled = true;
                        RequestInsertion(e);
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.OnMouseDoubleClick");
            }
        }

        /// <summary>
        /// Gets/Sets the selected item.
        /// </summary>
        /// <remarks>
        /// The setter of this property does not scroll to the selected item.
        /// You might want to also call <see cref="ScrollIntoView"/>.
        /// </remarks>
        public CodeCompletionData SelectedItem
        {
            get
            {
                return (listBox != null ? listBox.SelectedItem : null) as CodeCompletionData;
            }
            set
            {
                if (listBox == null && value != null)
                    ApplyTemplate();
                if (listBox != null) // may still be null if ApplyTemplate fails, or if listBox and value both are null
                    listBox.SelectedItem = value;
            }
        }

        /// <summary>
        /// Scrolls the specified item into view.
        /// </summary>
        public void ScrollIntoView(CodeCompletionData item)
        {
            try
            {
                if (listBox == null)
                    ApplyTemplate();
                if (listBox != null)
                    listBox.ScrollIntoView(item);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.ScrollIntoView");
            }
        }

        /// <summary>
        /// Occurs when the SelectedItem property changes.
        /// </summary>
        public event SelectionChangedEventHandler SelectionChanged
        {
            add { AddHandler(Selector.SelectionChangedEvent, value); }
            remove { RemoveHandler(Selector.SelectionChangedEvent, value); }
        }

        // SelectItem gets called twice for every typed character (once from FormatLine), this helps execute SelectItem only once
        private string currentText;

        private ObservableCollection<CodeCompletionData> currentList;

        /// <summary>
        /// Selects the best match, and filter the items if turned on using <see cref="IsFiltering" />.
        /// </summary>
        public void SelectItem(string text)
        {
            try
            {

                if (text == currentText)
                    return;
                if (listBox == null)
                    ApplyTemplate();

                if (this.IsFiltering)
                {
                    SelectItemFiltering2(text);
                }
                else
                {

                    SelectItemWithStart(text);
                }
                currentText = text;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.SelectItem");
            }
        }

        private void SelectItemFiltering2(string query)
        {
            try
            {

                // 如果用户刚刚多输入了一个字符，不要过滤所有数据，只过滤我们已经显示的数据
                var listToFilter = (this.currentList != null && (!string.IsNullOrEmpty(this.currentText)) && (!string.IsNullOrEmpty(query)) &&
                                    query.StartsWith(this.currentText, StringComparison.Ordinal)) ?
                    this.currentList : this.CompletionData;

                var matchingItems =
                    from item in listToFilter
                    let quality = GetMatchQuality(item.Text, query)
                    where quality > 0
                    select new { Item = item, Quality = quality };

                //查找最相似的
                CodeCompletionData suggestedItem;
                var similarity = EnumerableMethodSimilarityExtension.Similarity(matchingItems, it => it.Item.Text, query);
                if (similarity == null || similarity.SimilarityTargetList == null || !similarity.SimilarityTargetList.Any())
                {
                    this.CloseCompletionWindow?.Invoke(this, null);
                    suggestedItem = listBox.SelectedIndex != -1 ? (CodeCompletionData)(listBox.Items[listBox.SelectedIndex]) : null;
                }
                else
                {
                    suggestedItem = similarity.SimilarityTargetList.FirstOrDefault().Item;
                }

                var listBoxItems = new ObservableCollection<CodeCompletionData>();
                int bestIndex = -1;
                int bestQuality = -1;
                double bestPriority = 0;
                int i = 0;
                foreach (var matchingItem in matchingItems)
                {
                    double priority = matchingItem.Item == suggestedItem ? double.PositiveInfinity : matchingItem.Item.Priority;
                    int quality = matchingItem.Quality;
                    if (quality > bestQuality || (quality == bestQuality && (priority > bestPriority)))
                    {
                        bestIndex = i;
                        bestPriority = priority;
                        bestQuality = quality;
                    }
                    listBoxItems.Add(matchingItem.Item);
                    i++;
                }
                this.currentList = listBoxItems;
                listBox.ItemsSource = listBoxItems;
                SelectIndexCentered(bestIndex);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.SelectItemFiltering2");
            }
        }

        /// <summary>
        /// 筛选CompletionList条目以只显示那些匹配给定查询的条目，并选择最佳匹配。
        /// </summary>
        private void SelectItemFiltering(string query)
        {
            // 如果用户刚刚多输入了一个字符，不要过滤所有数据，只过滤我们已经显示的数据
            var listToFilter = (this.currentList != null && (!string.IsNullOrEmpty(this.currentText)) && (!string.IsNullOrEmpty(query)) &&
                                query.StartsWith(this.currentText, StringComparison.Ordinal)) ?
                this.currentList : this.CompletionData;

            var matchingItems =
                from item in listToFilter
                let quality = GetMatchQuality(item.Text, query)
                where quality > 0
                select new { Item = item, Quality = quality };

            // e.g. "DateTimeKind k = (*cc here suggests DateTimeKind*)"

            CodeCompletionData suggestedItem = listBox.SelectedIndex != -1 ? (CodeCompletionData)(listBox.Items[listBox.SelectedIndex]) : null;

            var listBoxItems = new ObservableCollection<CodeCompletionData>();
            int bestIndex = -1;
            int bestQuality = -1;
            double bestPriority = 0;
            int i = 0;
            foreach (var matchingItem in matchingItems)
            {
                double priority = matchingItem.Item == suggestedItem ? double.PositiveInfinity : matchingItem.Item.Priority;
                int quality = matchingItem.Quality;
                if (quality > bestQuality || (quality == bestQuality && (priority > bestPriority)))
                {
                    bestIndex = i;
                    bestPriority = priority;
                    bestQuality = quality;
                }
                listBoxItems.Add(matchingItem.Item);
                i++;
            }
            this.currentList = listBoxItems;
            listBox.ItemsSource = listBoxItems;
            SelectIndexCentered(bestIndex);
        }

        /// <summary>
        /// 选择以指定查询开始的项。
        /// </summary>
        private void SelectItemWithStart(string query)
        {
            if (string.IsNullOrEmpty(query))
                return;
            try
            {
                int suggestedIndex = listBox.SelectedIndex;

                int bestIndex = -1;
                int bestQuality = -1;
                double bestPriority = 0;
                for (int i = 0; i < CompletionData.Count; ++i)
                {
                    int quality = GetMatchQuality(CompletionData[i].Text, query);
                    if (quality < 0)
                        continue;

                    double priority = CompletionData[i].Priority;
                    bool useThisItem;
                    if (bestQuality < quality)
                    {
                        useThisItem = true;
                    }
                    else
                    {
                        if (bestIndex == suggestedIndex)
                        {
                            useThisItem = false;
                        }
                        else if (i == suggestedIndex)
                        {
                            // prefer recommendedItem, regardless of its priority
                            useThisItem = bestQuality == quality;
                        }
                        else
                        {
                            useThisItem = bestQuality == quality && bestPriority < priority;
                        }
                    }
                    if (useThisItem)
                    {
                        bestIndex = i;
                        bestPriority = priority;
                        bestQuality = quality;
                    }
                }
                SelectIndexCentered(bestIndex);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.SelectItemWithStart");
            }
        }

        private void SelectIndexCentered(int bestIndex)
        {
            try
            {
                if (bestIndex < 0)
                {
                    listBox.ClearSelection();
                }
                else
                {
                    int firstItem = listBox.FirstVisibleItem;
                    if (bestIndex < firstItem || firstItem + listBox.VisibleItemCount <= bestIndex)
                    {
                        // CenterViewOn does nothing as CompletionListBox.ScrollViewer is null
                        listBox.CenterViewOn(bestIndex);
                        listBox.SelectIndex(bestIndex);
                    }
                    else
                    {
                        listBox.SelectIndex(bestIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.SelectIndexCentered");
            }
        }

        private int GetMatchQuality(string itemText, string query)
        {
            try
            {
                if (itemText == null)
                    throw new ArgumentNullException("itemText", "ICompletionData.Text returned null");

                // Qualities:
                //  	8 = full match case sensitive
                // 		7 = full match
                // 		6 = match start case sensitive
                //		5 = match start
                //		4 = match CamelCase when length of query is 1 or 2 characters
                // 		3 = match substring case sensitive
                //		2 = match substring
                //		1 = match CamelCase
                //		-1 = no match
                if (query == itemText)
                    return 8;
                if (string.Equals(itemText, query, StringComparison.InvariantCultureIgnoreCase))
                    return 7;

                if (itemText.StartsWith(query, StringComparison.InvariantCulture))
                    return 6;
                if (itemText.StartsWith(query, StringComparison.InvariantCultureIgnoreCase))
                    return 5;

                bool? camelCaseMatch = null;
                if (query.Length <= 2)
                {
                    camelCaseMatch = CamelCaseMatch(itemText, query);
                    if (camelCaseMatch == true) return 4;
                }

                // search by substring, if filtering (i.e. new behavior) turned on
                if (IsFiltering)
                {
                    if (itemText.IndexOf(query, StringComparison.InvariantCulture) >= 0)
                        return 3;
                    if (itemText.IndexOf(query, StringComparison.InvariantCultureIgnoreCase) >= 0)
                        return 2;
                }

                if (!camelCaseMatch.HasValue)
                    camelCaseMatch = CamelCaseMatch(itemText, query);
                if (camelCaseMatch == true)
                    return 1;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.GetMatchQuality");
            }

            return -1;
        }

        private static bool CamelCaseMatch(string text, string query)
        {
            try
            {
                // We take the first letter of the text regardless of whether or not it's upper case so we match
                // against camelCase text as well as PascalCase text ("cct" matches "camelCaseText")
                var theFirstLetterOfEachWord = text.Take(1).Concat(text.Skip(1).Where(char.IsUpper));

                int i = 0;
                foreach (var letter in theFirstLetterOfEachWord)
                {
                    if (i > query.Length - 1)
                        return true;    // return true here for CamelCase partial match ("CQ" matches "CodeQualityAnalysis")
                    if (char.ToUpperInvariant(query[i]) != char.ToUpperInvariant(letter))
                        return false;
                    i++;
                }
                if (i >= query.Length)
                    return true;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "CompletionList.CamelCaseMatch");
            }

            return false;
        }
    }
}