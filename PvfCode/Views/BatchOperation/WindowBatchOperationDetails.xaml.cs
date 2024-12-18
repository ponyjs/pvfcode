using DevExpress.Xpf.Core;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.BatchOperation
{
    /// <summary>
    /// Interaction logic for WindowBatchOperationDetails.xaml
    /// </summary>
    public partial class WindowBatchOperationDetails : ThemedWindow
    {
        public WindowBatchOperationDetails(IEnumerable<string> successFiles, IEnumerable<string> errorFiles)
        {
            this.DataContext = new WindowBatchOperationDetailsViewModel(successFiles, errorFiles);
            InitializeComponent();
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.Height = h * 0.8;
            this.Width = w * 0.5;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            var vm = (WindowBatchOperationDetailsViewModel)this.DataContext;
            vm.Clear();
            this.DataContext = null;
            App.Current.MainWindow.Activate();
        }

        private void WindowBatchOperationDetails_Loaded(object sender, RoutedEventArgs e)
        {
            var vm = (WindowBatchOperationDetailsViewModel)this.DataContext;
            vm.Loaded();
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }
    }
}