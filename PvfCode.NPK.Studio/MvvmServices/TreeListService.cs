using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Grid;
using System.Linq;


namespace PvfCode.NPK.Studio.MvvmServices
{
    /// <summary>
    /// 文件资源管理器 Service
    /// </summary>
    public class TreeListService : ServiceBase, ITreeListService
    {
        private TreeListControl TreeList
        { get { return (TreeListControl)AssociatedObject; } }

        public TreeListNode ContentToNode(object row)
        {
            return TreeList.View.GetNodeByContent(row);
        }

        /// <summary>
        /// 展开所有节点
        /// </summary>
        public void ExpandAllNodes()
        {
            this.TreeList.View.ExpandAllNodes();
        }

        public void ExtractNode(TreeListNode node)
        {
            TreeList.Dispatcher.BeginInvoke(() =>
            {
                node.IsExpanded = true;
            });
        }

        public void ExtractNode(object content)
        {
            TreeList.Dispatcher.BeginInvoke(() =>
            {

                var node = this.ContentToNode(content);
                if (node != null)
                {
                    node.IsExpanded = true;
                }
            });
        }

        public TreeListNode? FirstOrDefaultNode()
        {
            TreeListNode? re = null;
            this.Dispatcher.Invoke(() =>
            {
                if (this.TreeList.View.Nodes == null)
                {
                    re = null;
                }
                else
                {
                    re = this.TreeList.View.Nodes.FirstOrDefault();
                }
            });
            return re;
        }

        public void SetFocusableNode(TreeListNode node)
        {
            if (this.TreeList.View != null)
            {
                TreeList.UnselectAll();//先取消全选 再设定焦点节点 否则 GoToNode后 UI还会显示旧的节点
                TreeList.View.FocusedNode = node;
                TreeList.CurrentItem = node.Content;
            }
        }

        public void SetFocusableNode(object content)
        {
            this.TreeList.Dispatcher.BeginInvoke(() =>
            {
                TreeList.UnselectAll();//先取消全选 再设定焦点节点 否则 GoToNode后 UI还会显示旧的节点

                var node = this.ContentToNode(content);
                if (node != null)
                {
                    TreeList.View.FocusedNode = node;
                    TreeList.CurrentItem = node.Content;
                    TreeList.SelectItem (node);
                }
            });
        }

        /// <summary>
        /// 取消全选
        /// </summary>
        public void UnselectAll()
        {
            TreeList.UnselectAll();
        }
    }

    public interface ITreeListService
    {
        /// <summary>
        /// 使用行内容获取TreeListNode
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        public TreeListNode ContentToNode(object row);

        /// <summary>
        /// 展开所有节点
        /// </summary>
        public void ExpandAllNodes();

        public void SetFocusableNode(TreeListNode node);
        public void SetFocusableNode(object content);
        /// <summary>
        /// 获取第一个或默认节点
        /// </summary>
        public TreeListNode? FirstOrDefaultNode();

        /// <summary>
        /// 取消全选
        /// </summary>
        public void UnselectAll();
       
        public void ExtractNode(TreeListNode node);
        public void ExtractNode(object content);
    }
}