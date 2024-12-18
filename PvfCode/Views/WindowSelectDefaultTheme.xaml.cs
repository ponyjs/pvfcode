using DevExpress.Xpf.Core;

namespace PvfCode.Views
{
    /// <summary>
    /// Interaction logic for WindowSelectDefaultTheme.xaml
    /// </summary>
    public partial class WindowSelectDefaultTheme : ThemedWindow
    {
        public WindowSelectDefaultTheme()
        {
            InitializeComponent();
        }

        private void ThemedWindow_Closed(object sender, System.EventArgs e)
        {
            App.Current.MainWindow.Activate();
        }
    }
}