using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Collections.Pooled;
using DevExpress.Xpf.Core;
using PvfCode.ViewModels.TreeFolder;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for ViewReNmaeNodes.xaml
    /// </summary>
    public partial class ViewReNmaeNodes : ThemedWindow
    {
        public ViewReNmaeNodes(PooledList<string> fileList)
        {
            this.DataContext = new ViewReNmaeNodesViewMode(fileList);
            InitializeComponent();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            App.Current.MainWindow.Activate();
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
            if (tree1.Value.IsFile != tree2.Value.IsFile)
            {
                e.Result = tree1.Value.IsFile ? 1 : -1;
                e.Handled = true;
            }
        }

        private void treeListView_RowDoubleClick(object sender, DevExpress.Xpf.Grid.RowDoubleClickEventArgs e)
        {
            if (this.tree.View.FocusedNode != null)
            {
                this.tree.View.FocusedNode.IsExpanded = !this.tree.View.FocusedNode.IsExpanded;
            }
            var s = e;
        }
    }
}