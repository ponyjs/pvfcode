using DevExpress.Xpf.Grid;

using System.Collections.Generic;
using System.Linq;

namespace PvfCode.ViewModels.TreeFolder
{
    /// <summary>
    /// 字母导航
    /// </summary>
    internal class TreeListNodeLetterNavigation
    {
        private readonly TreeListNode CurrentNode;
        private readonly List<TreeListNode> RootNodes;
        private readonly char InputText;

        public TreeListNodeLetterNavigation(IDictionary<string, PvfTreeFileBase> trees, char inputText, TreeListNode currentNode, List<TreeListNode> rootNodes = null)
        {
            InputText = char.ToUpperInvariant(inputText);
            CurrentNode = currentNode;
            RootNodes = rootNodes ?? ResolveRootNodes(currentNode);
        }

        /// <summary>
        /// 导航
        /// </summary>
        public TreeListNode Navigation()
        {
            if (CurrentNode == null || !RootNodes.Any())
            {
                return null;
            }

            var start = CurrentNode;
            var next = GetNextNode(CurrentNode);

            while (next != null && next != start)
            {
                if (NodeMatches(next))
                {
                    return next;
                }
                next = GetNextNode(next);
            }

            return null;
        }

        /// <summary>
        /// 按树的显示顺序获取下一个节点（深度优先，子优先，子节点耗尽后回到父节点的兄弟）
        /// </summary>
        private TreeListNode GetNextNode(TreeListNode node)
        {
            if (node == null)
            {
                return null;
            }

            // 先尝试下钻
            if (node.Nodes != null && node.Nodes.Count > 0)
            {
                return node.Nodes[0];
            }

            // 没有子节点，寻找下一个兄弟；如果兄弟也没有，逐层向上找父的下一个兄弟
            var current = node;
            while (current != null)
            {
                var nextSibling = GetNextSibling(current);
                if (nextSibling != null)
                {
                    return nextSibling;
                }
                current = current.ParentNode;
            }

            // 回到根，从头开始（避免死循环由调用方控制）
            return RootNodes.FirstOrDefault();
        }

        private TreeListNode GetNextSibling(TreeListNode node)
        {
            var siblings = GetSiblings(node);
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

        private IList<TreeListNode> GetSiblings(TreeListNode node)
        {
            if (node?.ParentNode != null)
            {
                return node.ParentNode.Nodes;
            }

            return RootNodes;
        }

        private KeyValuePair<string, PvfTreeFileBase> ToRow(object boj)
        {
            return (KeyValuePair<string, PvfTreeFileBase>)boj;
        }

        private bool NodeMatches(TreeListNode node)
        {
            var row = ToRow(node.Content);
            if (string.IsNullOrEmpty(row.Key))
            {
                return false;
            }

            return char.ToUpperInvariant(row.Key[0]) == InputText;
        }

        private List<TreeListNode> ResolveRootNodes(TreeListNode node)
        {
            var root = node;
            while (root != null && root.ParentNode != null)
            {
                root = root.ParentNode;
            }

            // 尝试获取根节点所在层的所有节点，避免只能在单个根下导航
            var siblingsAtRoot = root?.ParentNode?.Nodes;
            if (siblingsAtRoot != null && siblingsAtRoot.Count > 0)
            {
                return siblingsAtRoot.ToList();
            }

            return root == null ? new List<TreeListNode>() : new List<TreeListNode> { root };
        }
    }
}
