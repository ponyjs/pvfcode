using DevExpress.Xpf.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;

namespace PvfCode.NPK.Studio
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            //解决.NetCore缺失编码的问题
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            ApplicationThemeHelper.ApplicationThemeName = "VS2019Dark";
            //ThemeSwitcher.Instance.SwitchTheme("VS2019Dark");
            var win = new MainWindow();

            App.Current.MainWindow = win;
            this.MainWindow = win;
            win.Show();
        }
    }
}