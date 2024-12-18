using DevExpress.Xpf.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for ViewRenameNode.xaml
    /// </summary>
    public partial class ViewRenameNode : ThemedWindow
    {
        public ViewRenameNode(KeyValuePair<string, PvfTreeFileBase> treeFileDic)
        {
            var vm = new ViewRenameNodeViewModel(treeFileDic, this.Close);
            this.DataContext = vm;
            InitializeComponent();
        }

        private void ViewRenameNode_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            this.Dispatcher.Invoke(new Action(() =>
            {
                this.editBox.input.Focus();
            }));
            var val = this.editBox.input.Text;
            if (string.IsNullOrEmpty(val)) return;
            if (string.IsNullOrEmpty(System.IO.Path.GetExtension(val)))
            {
                this.editBox.input.Select(0, val.Length);
            }
            else
            {
                var name = System.IO.Path.GetFileNameWithoutExtension(val);
                if (string.IsNullOrEmpty(name)) return;
                //this.editBox.input.SelectedText = name;
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    this.editBox.input.Select(0, name.Length);
                }));
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }
    }
}