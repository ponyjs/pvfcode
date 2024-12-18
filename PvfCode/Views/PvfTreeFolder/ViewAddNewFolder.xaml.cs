using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Native;
using DevExpress.Xpf.Core;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for ViewAddNewFolder.xaml
    /// </summary>
    public partial class ViewAddNewFolder : ThemedWindow
    {
        public ViewAddNewFolder(KeyValuePair<string, PvfTreeFileBase>? keyValuePair)
        {
            this.DataContext = new ViewAddNewFolderViewModel(keyValuePair);
            InitializeComponent();
        }

        private void win_Loaded(object sender, RoutedEventArgs e)
        {
            textInput.Dispatcher.BeginInvoke(() =>
            {
                textInput.Focus();
            });
        }
    }

    public class ViewAddNewFolderViewModel : ViewModelBase
    {
        /// <summary>
        /// 消息弹窗服务
        /// </summary>
        protected virtual IMessageBoxService MessageBoxService
        { get { return GetService<IMessageBoxService>(ServiceSearchMode.PreferParents); } }

        private readonly KeyValuePair<string, PvfTreeFileBase>? Source;
        public bool IsRoot { get; set; }
        public string ParentFolderName { get; set; }

        public string FolderName
        {
            get { return GetProperty(() => FolderName); }
            set { SetProperty(() => FolderName, value); }
        }

        public ViewAddNewFolderViewModel(KeyValuePair<string, PvfTreeFileBase>? source)
        {
            IsRoot = source == null;
            Source = source;
            if (source != null)
            {
                ParentFolderName = source.Value.Value.FullPath + "/";
            }
        }

        [Command]
        public async void OnOK(Window win)
        {
            if (!string.IsNullOrEmpty(System.IO.Path.GetExtension(this.FolderName)))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_FolderCannotContainExtension"), true);
                return;
            }
            string newFolderName = (ParentFolderName + FolderName).ToLower();
            if (AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.Any(newFolderName))
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FolderAlreadyExists"), newFolderName), true);
                return;
            }

            await AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.CreateTreesFolder(new Collections.Pooled.PooledList<string>() { newFolderName });
            var node = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.FilePathGetTreeNode(newFolderName);
            AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(node);
            win.Close();
        }

        [Command]
        public void OnCancel(Window win)
        {
            win.Close();
        }
    }
}