using DevExpress.Xpf.Core;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for ViewOpenPvfFileDocument.xaml
    /// </summary>
    public partial class ViewOpenPvfFileDocument : ThemedWindow
    {
        public ViewOpenPvfFileDocument()
        {
            InitializeComponent();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }

        private void ViewOpenPvfFileDocument_Loaded(object sender, RoutedEventArgs e)
        {
            editBox.input.Focus();
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            string filePath = this.editBox.Value;
            if (!string.IsNullOrEmpty(filePath))
            {
                filePath = filePath.Trim().ToLower();
                if (!AppCore.ViewModelBase.PVF.FileAny(filePath))
                {
                    AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath), true);
                    return;
                }
                AppCore.ViewModelBase.RootDocument.AddDocument(filePath, CheckGoToNode.IsChecked.Value);
                this.Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void CheckGoToNode_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BtnOk_Click(null, null);
            }
        }
    }
}