using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Dot;
using PvfCode.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.Store.Preview
{
    /// <summary>
    /// 预览文件资源管理器 ViewModel
    /// </summary>
    public class PreviewFileListCommentViewModel : ViewModelBase
    {
        public PvfTreeViewModel TreeViewModel { get; set; }

        private readonly Dictionary<string, TreelistCommentRes> Source;

        public PreviewFileListCommentViewModel(Dictionary<string, TreelistCommentRes> source)
        {
            TreeViewModel = new PvfTreeViewModel(PvfCode.ViewModels.TreeFolder.TreeViewType.FileListDescription);
            this.Source = source;
        }

        [Command]
        public async void Loaded()
        {
            await TreeViewModel.TreeGroupData.CreateFileListDescriptionTrees(Source.Keys, Source);
        }

        [Command]
        public void Closed()
        {
            App.Current.MainWindow.Activate();
        }
    }
}