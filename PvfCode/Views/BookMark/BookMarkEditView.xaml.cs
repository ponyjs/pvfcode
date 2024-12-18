using DevExpress.Xpf.Core;
using PvfCode.Dot.Desktop;
using PvfCode.ViewModels.BookMarkEdit;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.BookMark
{
    /// <summary>
    /// Interaction logic for BookMarkEditView.xaml
    /// </summary>
    public partial class BookMarkEditView : ThemedWindow
    {
        public BookMarkEditView(bool isTreeList, bool isPreview = false, BookMarkGroupDto previewSource = null)
        {
            BookMarkEditViewViewModel vm = new(this.Close, isTreeList, isPreview, previewSource);
            this.DataContext = vm;
            InitializeComponent();
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            //this.Height = h * 0.5;
            //this.Width = w * 0.3;

            if (isPreview)
            {
                shareGroup.Visibility = Visibility.Collapsed;
                toolBar.Visibility = Visibility.Collapsed;
            }
        }

        private void BookMarkEditView_Loaded(object sender, RoutedEventArgs e)
        {
            var vm = (BookMarkEditViewViewModel)this.DataContext;
            vm.Loaded();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            var vm = (BookMarkEditViewViewModel)this.DataContext;
            if (vm.IsUpdate)
            {
                if (AppCore.Logger.ShowDialog("当前修改的书签尚未保存，您确定要放弃修改并退出吗？") != DevExpress.Mvvm.MessageResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }
            App.Current.MainWindow.Activate();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}