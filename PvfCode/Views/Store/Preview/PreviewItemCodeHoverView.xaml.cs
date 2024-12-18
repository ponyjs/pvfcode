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
using PvfCode.ViewModels.Store.Preview;

namespace PvfCode.Views.Store.Preview
{
    /// <summary>
    /// 预览代码智能提示数据
    /// </summary>
    public partial class PreviewItemCodeHoverView : ThemedWindow
    {
        public PreviewItemCodeHoverView(string text)
        {
            this.DataContext = new PreviewItemCodeHoverViewViewModel(text);
            InitializeComponent();
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.Width = w * 0.45;
            this.Height = h * 0.6;
        }

        private void ThemedWindow_Closed(object sender, EventArgs e)
        {
            App.Current.MainWindow.Activate();
        }
    }
}