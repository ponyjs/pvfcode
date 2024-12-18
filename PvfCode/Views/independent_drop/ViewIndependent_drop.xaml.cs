using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DevExpress.Xpf.Core;
using PvfCode.ViewModels.independent_drop;

namespace PvfCode.Views.independent_drop
{
    /// <summary>
    /// 独立掉落 视图
    /// </summary>
    public partial class ViewIndependent_drop : ThemedWindow
    {
        public ViewIndependent_drop()
        {
            Independent_drop_ViewModel vm = new Independent_drop_ViewModel(this.Close);
            this.DataContext = vm;
            InitializeComponent();
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.Width = w * 0.6;
            this.Height = h * 0.6;
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            App.Current.MainWindow?.Activate();

            var vm = (Independent_drop_ViewModel)this.DataContext;
            vm.Dispose();
            vm = null;
            this.DataContext = null;
            GC.Collect(2, mode: GCCollectionMode.Optimized);
            //Marshal.FreeHGlobal
            //await Task.Run(() => Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess()));
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }
    }
}