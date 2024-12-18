using DevExpress.Xpf.Core;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.BatchOperation
{
    /// <summary>
    /// Interaction logic for BatchOperationView.xaml
    /// </summary>
    public partial class BatchOperationView : ThemedWindow
    {
        public BatchOperationView()
        {
            this.DataContext = new BatchOperationViewModel();
            InitializeComponent();
            //double h = SystemParameters.PrimaryScreenHeight;
            //double w = SystemParameters.PrimaryScreenWidth;
            //this.Height = h * 0.45;
            //this.Width = w * 0.45;
        }

        public BatchOperationViewModel GetVm()
        {
            return this.DataContext as BatchOperationViewModel;
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            var vm = this.GetVm();
            if (vm.RecordingLoading)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseStopRecordMacro"));
                e.Cancel = true;
            }
            else
            {
                App.Current.MainWindow.Activate();
            }
        }

        private void ButtonInfo_Click(object sender, RoutedEventArgs e)
        {
            comboBoxEditFileTypesString.EditValue = null;
        }
    }
}