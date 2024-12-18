using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DevExpress.Xpf.Core;

namespace PvfCode.Views.BookMark
{
    /// <summary>
    /// 下载书签选项 是合并还是覆盖
    /// </summary>
    public partial class WinDownLoadBookMarkOptions : ThemedWindow
    {
        public WinDownLoadBookMarkOptions()
        {
            InitializeComponent();
        }

        private void btnok_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = this.mergeRadio.IsChecked;
        }
    }
}