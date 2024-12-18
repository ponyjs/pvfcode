using DevExpress.Xpf.Core;
using PvfCode.ViewModels.SearchPvf;
using System;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views
{
    /// <summary>
    /// Interaction logic for WindowItemCodeSearch.xaml
    /// </summary>
    public partial class WindowItemCodeSearch : ThemedWindow
    {
        public WindowItemCodeSearch()
        {
            this.DataContext = new WindowItemCodeSearchViewModel();
            InitializeComponent();

            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.Height = h * 0.6;
            this.Width = w * 0.6;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }

        public void GridControl_SelectionChanged(object sender)
        {
        }
    }
}