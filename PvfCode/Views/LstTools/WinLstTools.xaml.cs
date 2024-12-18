using DevExpress.Xpf.Core;
using PvfCode.ViewModels.LstTools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.LstTools
{
    /// <summary>
    /// Interaction logic for WinLstTools.xaml
    /// </summary>
    public partial class WinLstTools : WindowBase
    {
        public WinLstTools(KeyValuePair<string, string>? selectedItem = null)
        {
            this.DataContext = new WinLstToolsViewModel(selectedItem);
            InitializeComponent();

            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.Width = w * 0.5;
            this.Height = h * 0.65;
        }

        private void WinLstTools_Loaded(object sender, RoutedEventArgs e)
        {
            ((WinLstToolsViewModel)this.DataContext).Loaded();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            App.Current.MainWindow.Activate();
        }
    }
}