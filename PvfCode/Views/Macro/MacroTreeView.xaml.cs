using DevExpress.Xpf.Grid;
using System.Windows;

namespace PvfCode.Views.Macro
{
    /// <summary>
    /// MacroTreeView.xaml 的交互逻辑
    /// </summary>
    public partial class MacroTreeView : TreeListControl
    {
        public MacroTreeView()
        {
            InitializeComponent();
            this.Loaded += BookMarkTreeView_Loaded;
        }

        private void BookMarkTreeView_Loaded(object sender, RoutedEventArgs e)
        {
            this.treeListView.ExpandAllNodes();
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