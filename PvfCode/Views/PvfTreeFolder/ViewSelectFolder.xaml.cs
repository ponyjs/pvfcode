using DevExpress.Xpf.Core;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for ViewSelectFolder.xaml
    /// </summary>
    public partial class ViewSelectFolder : ThemedWindow
    {
        public ViewSelectFolder()
        {
            this.DataContext = new ViewSelectFolderViewModel(this.Close);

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