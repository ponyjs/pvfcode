using DevExpress.Xpf.Grid;
using PvfCode.ViewModels;
using System;
using System.Windows;
using static PvfCode.ViewModels.PvfTreeViewModel;
using System.Linq;
using System.Windows.Input;
using System.Collections.Generic;
using System.Windows.Controls;
using DevExpress.Xpf.Docking.Platform;

namespace PvfCode.Controls
{
    /// <summary>
    /// Interaction logic for PvfTreeView.xaml
    /// </summary>
    public partial class PvfTreeView : TreeListControl
    {
        public PvfTreeView()
        {
            InitializeComponent();
        }

        private void PvfTreeView_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
        }

        private void TreeListControl_Drop(object sender, DragEventArgs e)
        {
            try
            {
                //var arr = ((string[])e.Data.GetData(DataFormats.FileDrop));
                //PvfTreeViewModel vm = (PvfTreeViewModel)this.DataContext;
                //vm.OnEventDropFile(arr);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ShowMsg(ex.Message, true, null, true);
            }
        }

        #region 字母索引快速定位

        /// <summary>
        /// 记录上次输入的字符和时间，用于连续输入
        /// </summary>
        private string _lastInputText = string.Empty;
        private DateTime _lastInputTime = DateTime.MinValue;
        private const int InputResetTimeMs = 1000; // 超过1秒重置输入

        private void treeListView_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            // 保留原有逻辑，用于其他键盘处理
        }

        /// <summary>
        /// 字母索引快速定位 - 在当前层级中查找以输入字符开头的项目
        /// 支持连续输入不同字符进行更精确的匹配
        /// 重复按同一字母则循环跳转到下一个匹配项
        /// </summary>
        /// <param name="inputText">输入的字符</param>
        /// <param name="focusedNode">当前焦点节点</param>
        private void LettersNavigation(string inputText, TreeListNode focusedNode)
        {
            if (string.IsNullOrEmpty(inputText) || focusedNode == null)
            {
                return;
            }

            var now = DateTime.Now;
            var inputLower = inputText.ToLower();
            bool isRepeatSameChar = false;

            // 判断是否在规定时间内重复按同一个字符
            if ((now - _lastInputTime).TotalMilliseconds < InputResetTimeMs)
            {
                // 检查是否是重复按同一个字符（用于循环查找）
                if (_lastInputText.Length == 1 && _lastInputText == inputLower)
                {
                    // 重复按同一字母，进行循环查找，不累加
                    isRepeatSameChar = true;
                }
                else if (_lastInputText.Length > 0 && _lastInputText[_lastInputText.Length - 1].ToString() == inputLower
                    && _lastInputText.All(c => c.ToString() == inputLower))
                {
                    // 连续多次按同一字母，进行循环查找
                    isRepeatSameChar = true;
                }
                else
                {
                    // 输入不同字符，累加进行精确匹配
                    _lastInputText += inputLower;
                }
            }
            else
            {
                // 超时重置
                _lastInputText = inputLower;
            }
            _lastInputTime = now;

            var searchKey = isRepeatSameChar ? inputLower : _lastInputText;

            // 深度优先按显示顺序循环搜索，可覆盖兄弟及其子节点
            var rootNodes = ResolveRootNodes(focusedNode);
            var vm = this.GetVm();

            var foundNode = DepthFirstFindNext(focusedNode, rootNodes, searchKey);

            if (foundNode != null)
            {
                var content = ToRow(foundNode.Content);
                vm.GoToNode(content.Value.FullPath);
            }
        }

        /// <summary>
        /// 深度优先查找下一个匹配节点，按显示顺序循环
        /// </summary>
        private TreeListNode DepthFirstFindNext(TreeListNode startNode, List<TreeListNode> rootNodes, string searchKey)
        {
            if (startNode == null || rootNodes == null || rootNodes.Count == 0)
            {
                return null;
            }

            var start = startNode;
            var next = GetNextNode(startNode, rootNodes);

            while (next != null && next != start)
            {
                if (IsNodeMatch(next, searchKey))
                {
                    return next;
                }
                next = GetNextNode(next, rootNodes);
            }

            return null;
        }

        private TreeListNode GetNextNode(TreeListNode node, List<TreeListNode> rootNodes)
        {
            if (node == null)
            {
                return null;
            }

            // 下钻子节点
            if (node.Nodes != null && node.Nodes.Count > 0)
            {
                return node.Nodes[0];
            }

            // 找到下一个兄弟，或者向上回溯找父节点的兄弟
            var current = node;
            while (current != null)
            {
                var nextSibling = GetNextSibling(current, rootNodes);
                if (nextSibling != null)
                {
                    return nextSibling;
                }
                current = current.ParentNode;
            }

            // 回绕到根层第一个
            return rootNodes.FirstOrDefault();
        }

        private TreeListNode GetNextSibling(TreeListNode node, List<TreeListNode> rootNodes)
        {
            // 统一为 List 以避免 TreeListNodeCollection 与 List 的条件表达式类型不一致
            var siblings = node.ParentNode != null
                ? node.ParentNode.Nodes.Cast<TreeListNode>().ToList()
                : rootNodes;
            if (siblings == null || siblings.Count == 0)
            {
                return null;
            }

            var index = siblings.IndexOf(node);
            if (index >= 0 && index < siblings.Count - 1)
            {
                return siblings[index + 1];
            }

            return null;
        }

        private List<TreeListNode> ResolveRootNodes(TreeListNode node)
        {
            if (node == null)
            {
                return new List<TreeListNode>();
            }

            var root = node;
            while (root.ParentNode != null)
            {
                root = root.ParentNode;
            }

            var siblingsAtRoot = root.ParentNode?.Nodes;
            if (siblingsAtRoot != null && siblingsAtRoot.Count > 0)
            {
                return siblingsAtRoot.Cast<TreeListNode>().ToList();
            }

            return this.View.Nodes?.Cast<TreeListNode>().ToList() ?? new List<TreeListNode>();
        }

        /// <summary>
        /// 检查节点是否匹配搜索关键字
        /// </summary>
        private bool IsNodeMatch(TreeListNode node, string searchKey)
        {
            if (node?.Content == null)
            {
                return false;
            }

            var content = ToRow(node.Content);
            var key = content.Key?.ToLower() ?? string.Empty;

            return key.StartsWith(searchKey);
        }

        #endregion 字母索引快速定位

        private IDictionary<string, PvfTreeFileBase> GetTrees()
        {
            var vm = (PvfTreeViewModel)this.DataContext;
            return vm.TreeGroupData.Trees;
        }

        private PvfTreeViewModel GetVm()
        {
            return (PvfTreeViewModel)this.DataContext;
        }

        /// <summary>
        /// 自定义排序
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void View_CustomColumnSort(object sender, DevExpress.Xpf.Grid.TreeList.TreeListCustomColumnSortEventArgs e)
        {
            var tree1 = (KeyValuePair<string, PvfTreeFileBase>)e.Node1.Content;
            var tree2 = (KeyValuePair<string, PvfTreeFileBase>)e.Node2.Content;
            //var fileName1 = tree1.Value.FileName;
            //var fileName2 = tree2.Value.FileName;
            //排序要求优先让文件夹在最前面 IsFile=true 文件 IsFile=false 代表文件夹
            //然后如果是文件则安文件名来排序 请帮我实现 非常感谢！
            if (tree1.Value.IsFile != tree2.Value.IsFile)
            {
                e.Result = tree1.Value.IsFile ? 1 : -1;
                e.Handled = true;
            }
        }

        private void treeListView_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            bool isCtrl = ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control);
            if (!isCtrl)
            {
                var focuNode = this.View.FocusedNode;
                LettersNavigation(e.Text, focuNode);
            }
        }

        private KeyValuePair<string, PvfTreeFileBase> ToRow(object obj)
        {
            return (KeyValuePair<string, PvfTreeFileBase>)obj;
        }
    }
}
