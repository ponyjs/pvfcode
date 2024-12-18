using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DevExpress.Office.Utils;
using DevExpress.Xpf.Core;
using PvfCode.ViewModels.independent_drop;
using PvfCode.ViewModels.independent_drop.DropList;
using PvfCode.ViewModels.SearchPvf.SearchName;

namespace PvfCode.Views.independent_drop
{
    /// <summary>
    /// Interaction logic for ViewDropSelectItemCodes.xaml
    /// </summary>
    public partial class ViewDropSelectItemCodes : ThemedWindow
    {
        public ViewDropSelectItemCodes()
        {
            this.DataContext = new ViewDropSelectItemCodesViewModel();
            InitializeComponent();
        }

        public IEnumerable<ListItem> GetSelectedItmes()
        {
            var vm = (ViewDropSelectItemCodesViewModel)this.DataContext;

            if ((vm.SelectedItems == null || vm.SelectedItems.Count == 0) && !vm.GroupItems.Any())
            {
                return new List<ListItem>();
            }
            IEnumerable<ListItem>? items = null;
            if (vm.GroupItems.Any())
            {
                items = ToData(vm.GroupItems);
            }
            else
            {
                foreach (var item in vm.SelectedItems.ToArray())
                {
                    item.DropWeight = vm.DropWeight;
                }
                items = ToData(vm.SelectedItems);
            }
            return items.Where(it => it.ItemCode != null);
        }

        private IEnumerable<ListItem> ToData(IEnumerable<ListItemSelect> list)
        {
            List<ListItem> target = new List<ListItem>();
            foreach (var item in list)
            {
                target.Add(new ListItem()
                {
                    DropWeight = item.DropWeight,
                    ItemCode = item.ItemCode
                });
            }
            return target;
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }
    }
}