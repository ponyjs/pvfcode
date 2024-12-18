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
using DevExpress.Xpf.Core;
using PvfCode.ViewModels.SearchPvf.SearchName;

namespace PvfCode.Views.SearchPvf.SearchName
{
    /// <summary>
    /// Interaction logic for WindowSearchItemName.xaml
    /// </summary>
    public partial class WindowSearchItemName : ThemedWindow
    {
        /// <summary>
        /// 名称搜索器 构造函数
        /// </summary>
        public WindowSearchItemName()
        {
            this.DataContext = new SearchNameViewModel<ItemNameSearchResultBase>();
            InitializeComponent();
        }

        /// <summary>
        /// 代码选择器
        /// </summary>
        /// <param name="title"></param>
        /// <param name="showGroupPanel"></param>
        /// <param name="pathNames"></param>
        /// <param name="initItems"></param>
        public WindowSearchItemName(string title, bool showGroupPanel, IEnumerable<string>? pathNames = null, bool initItems = false)
        {
            this.DataContext = new SearchNameViewModel<ItemNameSearchResultBase>(title, showGroupPanel, pathNames, initItems);
            InitializeComponent();
            this.Width = 400;
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }

        public int? ItemCode
        {
            get
            {
                var vm = (SearchNameViewModel<ItemNameSearchResultBase>)this.DataContext;
                if (vm.SelectedItem == null)
                {
                    return null;
                }
                return vm.SelectedItem.ItemCode;
            }
        }

        public IEnumerable<int> ItemCodes()
        {
            var vm = (SearchNameViewModel<ItemNameSearchResultBase>)this.DataContext;
            if ((vm.SelectedItems == null || vm.SelectedItems.Count == 0) && !vm.GroupItems.Any())
            {
                return new List<int>();
            }
            IEnumerable<ItemNameSearchResultBase> items = null;
            if (vm.GroupItems.Any())
            {
                items = vm.GroupItems;
            }
            else
            {
                items = vm.SelectedItems;
            }
            return items.Where(it => it.ItemCode != null).Select(it => it.ItemCode.Value);
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            App.Current.MainWindow.Activate();
        }
    }
}