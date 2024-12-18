using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DevExpress.Xpf.Core;

namespace PvfCode.Views.Store
{
    /// <summary>
    /// 商店下载选项
    /// </summary>
    public partial class StoreDownLoadOptions : ThemedWindow
    {
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public StoreDownLoadOptions(string content1, string content2)
        {
            InitializeComponent();

            this.check1.Content = content1;
            this.check2.Content = content2;
            check1.IsChecked = true;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();

            this.DialogResult = check1.IsChecked;
        }

        private void ButtonOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = check1.IsChecked;
        }

        private void ThemedWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) & ~WS_SYSMENU);
        }
    }
}