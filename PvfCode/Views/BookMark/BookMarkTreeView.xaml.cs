using DevExpress.Xpf.Grid;
using PvfCode.ViewModels.BookMarkEdit;
using System.Windows;

namespace PvfCode.Views.BookMark
{
    /// <summary>
    /// BookMarkTreeView.xaml 的交互逻辑
    /// </summary>
    public partial class BookMarkTreeView : TreeListControl
    {
        public BookMarkTreeView()
        {
            InitializeComponent();
        }

        private void BookMarkTreeView_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void BarButtonItem_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            this.treeListView.ExpandAllNodes();
        }

        private void BarButtonItem_ItemClick_1(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            this.treeListView.CollapseAllNodes();
        }
    }
}