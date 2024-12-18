using DevExpress.Xpf.Core;
using System.Windows;

namespace PvfCode.Views.ImportViews
{
    /// <summary>
    /// Interaction logic for ImportFilesOptionsDialog.xaml
    /// </summary>
    public partial class ImportFilesOptionsDialog : ThemedWindow
    {
        public ImportFilesOptionsDialog(string message)
        {
            InitializeComponent();
            this.TextMessage.Text = message;
        }

        internal bool ChangedOptions = false;

        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private void BtnChangedOptions_Click(object sender, RoutedEventArgs e)
        {
            ChangedOptions = true;
            this.DialogResult = true;
        }
    }
}