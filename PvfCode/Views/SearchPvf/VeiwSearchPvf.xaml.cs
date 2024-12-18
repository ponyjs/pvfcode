using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors;
using PvfCode.ViewModels;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.SearchPvf
{
    /// <summary>
    /// Interaction logic for VeiwSearchPvf.xaml
    /// </summary>
    public partial class VeiwSearchPvf : ThemedWindow
    {
        public VeiwSearchPvf()
        {
            this.DataContext = AppCore.ViewModelBase.SearchResultViewModel;
            AppCore.ViewModelBase.SearchResultViewModel.SearchUiViewModel.CloseAction = this.Close;
            InitializeComponent();
        }

        private void VeiwSearchPvf_Loaded(object sender, RoutedEventArgs e)
        {
            var vm = (SearchResultTreeViewModel)this.DataContext;
            if (vm.SearchUiViewModel.Config.Type != Services.SearchModel.SearchType.ScriptContent)
            {
                this.Dispatcher.Invoke(() =>
                {
                    textKeyword.Focus();
                });
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }

        private void ButtonInfo_Click(object sender, RoutedEventArgs e)
        {
            this.comboBoxEditFileTypesString.EditValue = null;
        }

        //解决全选后使用中文输入法崩溃的问题
        private void textKeyword_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != System.Windows.Input.Key.Enter)
            {
                var input = (AutoSuggestEdit)sender;
                if (!string.IsNullOrEmpty(input.SelectedText) && input.SelectedText.Contains("\r\n") && input.SelectedText == input.Text)
                {

                    input.Text = string.Empty;
                }
            }
        }
    }
}