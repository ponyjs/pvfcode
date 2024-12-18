using DevExpress.Xpf.Core;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for ViewSelectTreeFiles.xaml
    /// </summary>
    public partial class ViewSelectTreeFiles : ThemedWindow
    {
        internal ViewSelectTreeFilesViewModel VM;

        public ViewSelectTreeFiles(ViewModels.TreeFolder.TreeViewType sourceType)
        {
            VM = new ViewSelectTreeFilesViewModel(sourceType, this.Close);
            this.DataContext = VM;
            InitializeComponent();

            //double h = SystemParameters.PrimaryScreenHeight;
            //double w = SystemParameters.PrimaryScreenWidth;
            //this.Height = h * 0.4;
            //this.Width = w * 0.25;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }
    }
}