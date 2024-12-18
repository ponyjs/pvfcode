using PvfCode.ServiceTool.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace PvfCode.ServiceTool
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.DataContext = new MainWindowViewModel();
            InitializeComponent();
        }

        private void datagrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var vm = (MainWindowViewModel)this.DataContext;
            vm.Selecttheview();
        }
    }
}