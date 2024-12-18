using DevExpress.Xpf.Core;
using System.Windows;

namespace PvfCode.Views.Macro
{
    /// <summary>
    /// Interaction logic for WindowEditMarcoName.xaml
    /// </summary>
    public partial class WindowEditMarcoName : ThemedWindow
    {
        public WindowEditMarcoName(string title, string dirName)
        {
            InitializeComponent();
            this.Title = title;
            this.Input.Value = dirName;
        }

        private void WindowEditMarcoName_Loaded(object sender, RoutedEventArgs e)
        {
            this.Input.input.Focus();
            if (Input.Value != null)
            {
                this.Input.input.SelectAll();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(this.Input.Value))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputFolderName")); return;
            }
            this.DialogResult = true;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}