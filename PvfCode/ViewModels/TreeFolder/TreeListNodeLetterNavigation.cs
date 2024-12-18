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
        private readonly IDictionary<string, PvfTreeFileBase> Trees;
        private KeyValuePair<string, PvfTreeFileBase> CurrentItem;
        private readonly TreeListNode CurrentNode;
        private readonly List<TreeListNode> RootNodes;
        private readonly char InputText;

        public TreeListNodeLetterNavigation(IDictionary<string, PvfTreeFileBase> trees, char inputText, TreeListNode currentNode)
        {
            Trees = trees;

            InputText = inputText;
            this.CurrentNode = currentNode;
        }

        /// <summary>
        /// 导航
        /// </summary>
        public TreeListNode Navigation()
        {
            var currentRow = ToRow(this.CurrentNode.Content);

            if (NodeIsFile(CurrentNode))
            {
                var nodes = GetCurrentLevelNodes(CurrentNode);
                var index = nodes.Key.IndexOf(CurrentNode);

                if (index == nodes.Key.Count - 1)//该Node=最后一行 证明无搜索结果 跳转到父节点继续查找
                {
                    if (CurrentNode.ParentNode == null)
                    {
                        //没有父节点从起始节点开始查找 直到回到当前节点
                    }
                }
                else
                {
                    var findIndex = FindNext(nodes, index);
                    if (findIndex != -1)
                    {
                        return nodes.Key[findIndex];
                    }
                    //当前级查找不到 返回到父节点
                    var ParentNode = FindParentSource(CurrentNode);
                    if (ParentNode == null)
                    {
                        return null;
                    }
                    else
                    {
                        nodes = GetCurrentLevelNodes(ParentNode);
                        findIndex = FindNext(nodes);
                    }
                }
            }
            else
            {
            }
            return null;
        }

        /// <summary>
        /// 向下查找
        /// </summary>
        /// <param name="source"></param>
        /// <param name="startIndex"></param>
        /// <returns></returns>
        private int FindNext(KeyValuePair<List<TreeListNode>, IDictionary<string, PvfTreeFileBase>> source, int startIndex = 0)
        {
            var result = source.Value.ToList().FindIndex(startIndex, it => it.Key[0] == this.InputText);
            return result;
        }

        /// <summary>
        /// 从当前节点返回到父节点开始向下获取可以查找的节点
        /// </summary>
        /// <returns></returns>
        private TreeListNode FindParentSource(TreeListNode node)
        {
            if (node.ParentNode == null)
            {
                return null;
            }
            var temp = node;

            while (true)
            {
                var nodeTemp = temp.ParentNode;

                var nextNode = nodeTemp.NextNode(RootNodes);
                if (nextNode == null)
                {
                    return FindParentSource(nodeTemp);
                    //再次查找上级节点
                }
                else
                {
                    return nextNode;
                }
            }
        }

        private KeyValuePair<List<TreeListNode>, IDictionary<string, PvfTreeFileBase>> GetCurrentLevelNodes(TreeListNode node)
        {
            return new KeyValuePair<List<TreeListNode>, IDictionary<string, PvfTreeFileBase>>(node.ParentNode.Nodes.ToList(), ToRow(node.Content).Value.Children);
            //return node.ParentNode.Nodes.ToList();
        }

        private KeyValuePair<string, PvfTreeFileBase> ToRow(object boj)
        {
            return (KeyValuePair<string, PvfTreeFileBase>)boj;
        }

        private bool NodeIsFile(TreeListNode node)
        {
            return ToRow(node.Content).Value.IsFile;
        }
    }

    internal static class NodeHelper
    {
        public static TreeListNode NextNode(this TreeListNode node, List<TreeListNode> rootNodes)
        {
            if (node.ParentNode == null)
            {
                int index = rootNodes.IndexOf(node);
                if (index == rootNodes.Count - 1)
                {
                    return null;
                }
                else
                {
                    return rootNodes[index + 1];
                }
            }
            else
            {
                int index = node.ParentNode.Nodes.IndexOf(node);
                if (index == node.ParentNode.Nodes.Count - 1)
                {
                    return null;
                }
                else
                {
                    return rootNodes[index + 1];
                }
            }
        }
    }
}