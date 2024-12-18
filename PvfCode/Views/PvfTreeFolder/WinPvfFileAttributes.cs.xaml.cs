using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for WinPvfFileAttributes.xaml
    /// </summary>
    public partial class WinPvfFileAttributes : ThemedWindow
    {
        public WinPvfFileAttributes(PvfTreeFileBase treeFilefile)
        {
            this.DataContext = new WinPvfFileAttributesViewModel(treeFilefile);
            InitializeComponent();

            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            //this.Height = h * 0.25;
            //this.Width = w * 0.25;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            App.Current.MainWindow.Activate();
        }
    }

    public class WinPvfFileAttributesViewModel : ViewModelBase
    {
        public PvfTreeFileBase TreeFile { get; set; }

        public PvfFile? File { get; set; }

        public ImageSource Img
        {
            get { return GetProperty(() => Img); }
            set { SetProperty(() => Img, value); }
        }

        public string FileType { get; set; }
        public string FileSize { get; set; }
        public string FolderInfo { get; set; }

        public WinPvfFileAttributesViewModel(PvfTreeFileBase treeFilefile)
        {
            TreeFile = treeFilefile;

            this.File = treeFilefile.File;
            if (TreeFile.IsFile)
            {
                FileType = File?.FileType.ToString();
                this.FileSize = Utools.FileHelper.CountSize(Convert.ToInt64(File?.DataLen));
            }
            else
            {
                FileType = AppSetting.Instance.GetIlogger().GetStr("mess_Folder");
                var fileList = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.GetFolderChildren(TreeFile);
                var files = AppCore.ViewModelBase.PVF.GetFiles(fileList);
                if (files != null && files.Count > 0)
                {
                    this.FileSize = Utools.FileHelper.CountSize(Convert.ToInt64(files.Sum(it => it.DataLen)));
                }
                var treeGroup = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData;
                FolderInfo = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileCountAndFolderCount"), fileList.Count, treeGroup.GetFolderChildrenFolderCount(treeFilefile));
            }
        }

        [Command]
        public async void Loaded()
        {
            Img = await TreeFile.GetIcon();
        }
    }
}