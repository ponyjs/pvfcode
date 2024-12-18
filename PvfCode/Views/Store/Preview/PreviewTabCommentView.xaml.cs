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
using PvfCode.Dot.Desktop;
using PvfCode.ViewModels.Store.Preview;

namespace PvfCode.Views.Store.Preview
{
    /// <summary>
    /// 预览 标签注释
    /// </summary>
    public partial class PreviewTabCommentView : ThemedWindow
    {
        public PreviewTabCommentView(List<PvfCommentDto> items)
        {
            this.DataContext = new PreviewTabCommentViewViewModel(items);
            InitializeComponent();
            //double h = SystemParameters.PrimaryScreenHeight;
            //double w = SystemParameters.PrimaryScreenWidth;
            //this.Width = w * 0.45;
            //MaxHeight = h * 0.6;
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void ThemedWindow_Closed(object sender, EventArgs e)
        {
            App.Current.MainWindow.Activate();
        }
    }
}