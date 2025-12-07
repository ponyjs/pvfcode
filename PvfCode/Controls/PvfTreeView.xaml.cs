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

        private void treeListView_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            // 保留原有逻辑，用于其他键盘处理
        }

        /// <summary>
        /// 字母索引快速定位 - 在当前层级中查找以输入字符开头的项目
        /// 单字母匹配，重复按同一字母循环跳转到下一个匹配项
        /// </summary>
        /// <param name="inputText">输入的字符</param>
        /// <param name="focusedNode">当前焦点节点</param>
        private void LettersNavigation(string inputText, TreeListNode focusedNode)
        {
            if (string.IsNullOrWhiteSpace(inputText) || focusedNode == null)
            {
                return;
            }

            var searchKey = inputText.Substring(0, 1).ToLower();

            // 获取当前层级的节点集合
            var siblingNodes = GetSiblingNodes(focusedNode);
            if (siblingNodes == null || !siblingNodes.Any())
            {
                return;
            }

            var vm = this.GetVm();
            var nodesList = siblingNodes.ToList();
            var currentIndex = nodesList.IndexOf(focusedNode);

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

            // 第二轮：如果没找到，从头开始搜索到当前节点（包含当前节点，用于单字符重复按键切换）
            if (foundNode == null)
            {
                for (int i = 0; i <= currentIndex; i++)
                {
                    if (IsNodeMatch(nodesList[i], searchKey))
                    {
                        // 如果找到的是当前节点，跳过（避免卡在原地）
                        if (i == currentIndex)
                        {
                            continue;
                        }
                        foundNode = nodesList[i];
                        break;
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
        /// 获取同级节点集合
        /// </summary>
        private IEnumerable<TreeListNode> GetSiblingNodes(TreeListNode node)
        {
            if (node == null)
            {
                return null;
            }

            // 如果有父节点，返回父节点的子节点集合
            if (node.ParentNode != null)
            {
                return node.ParentNode.Nodes;
            }

            // 否则返回根节点集合
            return this.View.Nodes;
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
