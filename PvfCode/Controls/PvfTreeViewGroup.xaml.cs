using PvfCode.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.Controls
{
    /// <summary>
    /// PvfTreeViewGroup.xaml 的交互逻辑
    /// </summary>
    public partial class PvfTreeViewGroup : UserControl
    {
        public PvfTreeViewGroup()
        {
            InitializeComponent();
            //this.Loaded += PvfTreeViewGroup_Loaded;
        }

        private void PvfTreeViewGroup_Loaded(object sender, RoutedEventArgs e)
        {
            PvfTreeViewModel vm = (PvfTreeViewModel)this.DataContext;
            if (vm == null) return;

            //文件資源管理器不顯示關閉搜索面板按鈕
            if (vm.TreeType == ViewModels.TreeFolder.TreeViewType.FileList)
            {
                ToolBarCloseSearchPane.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// 树是否允许拖放
        /// </summary>
        public bool TreeAllowDrop
        {
            get { return (bool)GetValue(TreeAllowDropProperty); }
            set { SetValue(TreeAllowDropProperty, value); }
        }

        // Using a DependencyProperty as the backing store for TreeAllowDrop.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TreeAllowDropProperty =
            DependencyProperty.Register("TreeAllowDrop", typeof(bool), typeof(PvfTreeViewGroup), new PropertyMetadata(false));
    }
}