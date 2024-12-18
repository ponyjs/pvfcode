using DevExpress.Xpf.Core;
using System.ComponentModel;

namespace PvfCode.Views.UserViews
{
    /// <summary>
    /// Interaction logic for WindowLogin.xaml
    /// </summary>
    public partial class WindowLogin : ThemedWindow
    {
        public WindowLogin()
        {
            AppCore.ViewModelBase.LoginViewModel.Close = this.Close;
            this.DataContext = AppCore.ViewModelBase.LoginViewModel;
            InitializeComponent();
        }

        private void WindowLogin_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            AppCore.ViewModelBase.LoginViewModel.Loaded(this);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }
    }
}