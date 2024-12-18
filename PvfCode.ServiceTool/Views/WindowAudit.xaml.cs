using PvfCode.ServiceTool.ViewModels;
using PvfCodeApi.Models.Desktop;
using System.Collections.Generic;
using System.Windows;

namespace PvfCode.ServiceTool.Views
{
    /// <summary>
    /// WindowAudit.xaml 的交互逻辑
    /// </summary>
    public partial class WindowAudit : Window
    {
        public WindowAudit(IEnumerable<OlPvfComment> datas)
        {
            this.DataContext = new WindowAuditViewModel(datas, this.Close);
            InitializeComponent();
            this.Closing += WindowAudit_Closing;
        }

        private void WindowAudit_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            var vm = (WindowAuditViewModel)this.DataContext;
            if (vm.IsUpdate)
            {
                MessageBox.Show("当前有未保存！");
                e.Cancel = true;
            }
        }
    }
}