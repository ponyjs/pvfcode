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

            // 获取搜索的节点集合（如果是展开的文件夹则优先搜索子节点）
            var (searchNodes, currentIndex, isChildSearch) = GetSearchNodes(focusedNode);
            if (searchNodes == null || !searchNodes.Any())
            {
                return;
            }

            var vm = this.GetVm();
            var nodesList = searchNodes.ToList();

            // 从当前节点的下一个开始搜索（循环搜索）
            TreeListNode foundNode = null;

            // 第一轮：从当前节点之后开始搜索
            for (int i = currentIndex + 1; i < nodesList.Count; i++)
            {
                if (IsNodeMatch(nodesList[i], searchKey))
                {
                    foundNode = nodesList[i];
                    break;
                }
            }

            // 第二轮：如果没找到，从头开始搜索到当前节点
            if (foundNode == null)
            {
                for (int i = 0; i <= currentIndex; i++)
                {
                    if (IsNodeMatch(nodesList[i], searchKey))
                    {
                        // 如果只有一个字符且找到的是当前节点，跳过（避免卡在原地）
                        if (searchKey.Length == 1 && i == currentIndex)
                        {
                            continue;
                        }
                        foundNode = nodesList[i];
                        break;
                    }
                }
            }

            // 第三轮：如果是在子节点中搜索但没找到，回到父层级的同级节点继续搜索
            if (foundNode == null && isChildSearch)
            {
                var (parentSiblings, parentIndex, _) = GetParentSiblingNodes(focusedNode);
                if (parentSiblings != null && parentSiblings.Any())
                {
                    var parentList = parentSiblings.ToList();
                    // 从父节点的下一个开始搜索
                    for (int i = parentIndex + 1; i < parentList.Count; i++)
                    {
                        if (IsNodeMatch(parentList[i], searchKey))
                        {
                            foundNode = parentList[i];
                            break;
                        }
                    }
                    // 如果还没找到，从头开始搜索
                    if (foundNode == null)
                    {
                        for (int i = 0; i <= parentIndex; i++)
                        {
                            if (IsNodeMatch(parentList[i], searchKey))
                            {
                                foundNode = parentList[i];
                                break;
                            }
                        }
                    }
                }
            }

            // 定位到找到的节点
            if (foundNode != null)
            {
                var content = ToRow(foundNode.Content);
                vm.GoToNode(content.Value.FullPath);
            }
        }

        /// <summary>
        /// 获取搜索的节点集合
        /// 如果当前节点是已展开的文件夹，则返回子节点集合
        /// 否则返回同级节点集合
        /// </summary>
        /// <returns>(节点集合, 当前索引, 是否是子节点搜索)</returns>
        private (IEnumerable<TreeListNode> nodes, int startIndex, bool isChildSearch) GetSearchNodes(TreeListNode node)
        {
            if (node == null)
            {
                return (null, -1, false);
            }

            // 判断当前节点是否是已展开的文件夹
            var content = ToRow(node.Content);
            if (!content.Value.IsFile && node.IsExpanded && node.Nodes != null && node.Nodes.Any())
            {
                // 是已展开的文件夹，在子节点中搜索，从第一个开始（索引-1表示从头开始）
                return (node.Nodes, -1, true);
            }

            // 否则返回同级节点集合
            IEnumerable<TreeListNode> siblingNodes;
            if (node.ParentNode != null)
            {
                siblingNodes = node.ParentNode.Nodes;
            }
            else
            {
                siblingNodes = this.View.Nodes;
            }

            var nodesList = siblingNodes.ToList();
            var currentIndex = nodesList.IndexOf(node);
            return (siblingNodes, currentIndex, false);
        }

        /// <summary>
        /// 获取父层级的同级节点集合
        /// </summary>
        private (IEnumerable<TreeListNode> nodes, int parentIndex, bool found) GetParentSiblingNodes(TreeListNode node)
        {
            if (node == null)
            {
                return (null, -1, false);
            }

            // 获取父节点的同级节点
            IEnumerable<TreeListNode> siblingNodes;
            if (node.ParentNode != null)
            {
                siblingNodes = node.ParentNode.Nodes;
            }
            else
            {
                siblingNodes = this.View.Nodes;
            }

            var nodesList = siblingNodes.ToList();
            var currentIndex = nodesList.IndexOf(node);
            return (siblingNodes, currentIndex, true);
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