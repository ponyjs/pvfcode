using DevExpress.Xpf.Grid;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels.AllSearchResultDir;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.Controls.TextEditorFolder
{
    /// <summary>
    /// AllSearchResultView.xaml 的交互逻辑
    /// </summary>
    public partial class AllSearchResultView : UserControl
    {
        public AllSearchResultView()
        {
            InitializeComponent();
            this.Loaded += AllSearchResultView_Loaded;
        }

        private void AllSearchResultView_Loaded(object sender, RoutedEventArgs e)
        {
            var vm = (AllSearchResultViewModel)this.DataContext;
            if (vm == null)
            {
                return;
            }

            vm.ContentToNodeMethods = ContentToNode;
        }

        /// <summary>
        /// 用行内容 获取节点
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private TreeListNode ContentToNode(object obj)
        {
            return this.treeList.View.GetNodeByContent(obj);
        }

        private void BarButtonItem_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            var vm = (AllSearchResultViewModel)this.DataContext;

            vm?.Clear();
        }
    }
}