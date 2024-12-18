using DevExpress.Xpf.Core;
using PvfCode.ViewModels.Login;
using System;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.UserViews
{
    /// <summary>
    /// Interaction logic for WindowEditUserInfo.xaml
    /// </summary>
    public partial class WindowEditUserInfo : ThemedWindow
    {
        public WindowEditUserInfo()
        {
            this.DataContext = new WindowEditUserInfoViewModel(this.Close);
            InitializeComponent();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}