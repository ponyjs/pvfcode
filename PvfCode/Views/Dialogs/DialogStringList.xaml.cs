using DevExpress.Mvvm;
using DevExpress.Xpf.Core;
using System.Collections.Generic;
using System.Windows;

namespace PvfCode.Views.Dialogs
{
    /// <summary>
    /// Interaction logic for DialogStringList.xaml
    /// </summary>
    public partial class DialogStringList : ThemedWindow
    {
        public List<string> StringList { get; set; }
        public DialogStringListViewModelResult Result { get; set; }

        public DialogStringList(DialogStringListViewModel vm)
        {
            Result = DialogStringListViewModelResult.Cancel;
            this.DataContext = vm;
            InitializeComponent();
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.MaxHeight = h*0.6;
            this.MaxWidth = w*0.8;

        }

        private void BtnYes_Click(object sender, RoutedEventArgs e)
        {
            Result = DialogStringListViewModelResult.Yes;
            this.Close();
        }

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            Result = DialogStringListViewModelResult.No;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Result = DialogStringListViewModelResult.Cancel;
            this.Close();
        }
    }

    public class DialogStringListViewModel : ViewModelBase
    {
        public DialogStringListViewModel(IEnumerable<string> stringList, string message, string yseTitle, string noTitle, string cancelTitle)
        {
            StringList = stringList;
            this.Message = message;
            YseTitle = yseTitle;
            NoTitle = noTitle;
            CancelTitle = cancelTitle;
        }

        public string Message { get; set; }

        public IEnumerable<string> StringList
        {
            get { return GetProperty(() => StringList); }
            set { SetProperty(() => StringList, value); }
        }

        public string YseTitle { get; set; }

        public string NoTitle { get; set; }

        public string CancelTitle { get; set; }
    }

    public enum DialogStringListViewModelResult
    {
        Yes,
        No,
        Cancel
    }
}