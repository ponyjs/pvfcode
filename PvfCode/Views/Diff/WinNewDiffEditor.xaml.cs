using DevExpress.Xpf.Core;
using PvfCode.ViewModels.Diff;
using System;
using System.Security.Cryptography;
using System.Windows;

namespace PvfCode.Views.Diff
{
    /// <summary>
    /// 差异比较器
    /// </summary>
    public partial class WinNewDiffEditor : WindowBase
    {
        public WinNewDiffEditor(WinNewDiffViewModel? winNewDiffViewModel = null)
        {
            if (winNewDiffViewModel == null)
            {
                winNewDiffViewModel = new WinNewDiffViewModel();
            }
            this.DataContext = winNewDiffViewModel;
            InitializeComponent();
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            var mainWin = App.Current.MainWindow;
            this.Height = mainWin.Height * 0.8;
            this.Width = mainWin.Width * 0.8;
        }

        protected override void OnClosed(EventArgs e)
        {
            var vm = (WinNewDiffViewModel)this.DataContext;
            vm?.Dispose();
            AppCore.ViewModelBase.BarsVm.DiffIsOpen = false;
            App.Current.MainWindow.Activate();
        }

        private void WinNewDiffEditor_StateChanged(object? sender, EventArgs e)
        {
            App.Current.Dispatcher.BeginInvoke(() =>
            {
                leftGrid.Width = this.ActualWidth / 2 - 18;
            });
        }

        private void WinNewDiffEditor_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            leftGrid.Width = this.Width / 2 - 18;
        }
    }
}