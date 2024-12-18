using DevExpress.Xpf.Core;
using PvfCode.ViewModels.TreeFolder;
using System.ComponentModel;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for ViewEditTreeComment.xaml
    /// </summary>
    public partial class ViewEditTreeComment : ThemedWindow
    {
        public ViewEditTreeComment(PvfTreeFileBase treeFile)
        {
            this.DataContext = new ViewEditTreeCommentViewModel(treeFile, this.Close);
            InitializeComponent();
     
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }

    }
}