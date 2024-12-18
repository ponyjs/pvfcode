using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using PvfCode.ViewModels.Description.ViewTabComment;

namespace PvfCode.Views.DescriptionViews
{
    /// <summary>
    /// Interaction logic for ViewTabComment.xaml
    /// </summary>
    public partial class ViewTabComment : ThemedWindow
    {
        public ViewTabComment()
        {
            ViewTabCommentViewModel vm = new ViewTabCommentViewModel(this.Close);
            this.DataContext = vm;
            InitializeComponent();
            //vm.autoSuggestEdit = this.textKeyword;
            //double h = SystemParameters.PrimaryScreenHeight;
            //double w = SystemParameters.PrimaryScreenWidth;
            //this.Height = h * 0.4;
            //this.Width = w * 0.5;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            App.Current.MainWindow.Activate();
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }
    }
}