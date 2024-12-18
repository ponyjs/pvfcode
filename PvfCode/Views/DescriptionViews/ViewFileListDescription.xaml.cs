using DevExpress.Xpf.Core;
using PvfCode.ViewModels.Description.FileListDescription;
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

namespace PvfCode.Views.DescriptionViews
{
    /// <summary>
    /// 文件资源管理器注释UI
    /// </summary>
    public partial class ViewFileListDescription : ThemedWindow
    {
        public ViewFileListDescription()
        {
            FileListDescriptionViewModel vm = new FileListDescriptionViewModel(this.Close);
            this.DataContext = vm;
            InitializeComponent();
            //double h = SystemParameters.PrimaryScreenHeight;
            //double w = SystemParameters.PrimaryScreenWidth;
            //this.Height = h * 0.4;
            //this.Width = w * 0.4;
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            App.Current.MainWindow.Activate();
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}