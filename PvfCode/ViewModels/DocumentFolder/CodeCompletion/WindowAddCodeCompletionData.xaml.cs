using DevExpress.Xpf.Core;
using PvfCode.Models.CodeCompletionModels;
using System.Windows;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    /// <summary>
    /// 添加智能提示窗口
    /// </summary>
    public partial class WindowAddCodeCompletionData : ThemedWindow
    {
        public WindowAddCodeCompletionData(CodeCompletionData data = null, bool isAdd = true)
        {
            this.DataContext = new WindowAddCodeCompletionDataViewModel(this.Close, data, isAdd);
            InitializeComponent();
            this.Closing += WindowAddCodeCompletionData_Closing;
        }

        private void WindowAddCodeCompletionData_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}