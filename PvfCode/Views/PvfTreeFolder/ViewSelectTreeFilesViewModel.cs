using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.ViewModels;
using System;
using System.Windows;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// 选择PVF文件
    /// </summary>
    public class ViewSelectTreeFilesViewModel : ViewModelBase
    {
        public bool IsLoading
        {
            get
            {
                return GetProperty(() => IsLoading);
            }
            set
            {
                SetProperty(() => IsLoading, value);
            }
        }

        public ViewModels.TreeFolder.TreeViewType SourceType { get; set; }

        public Visibility SearchPanelComboBoxVisibility
        {
            get
            {
                return SourceType == ViewModels.TreeFolder.TreeViewType.SearchResult ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        /// <summary>
        /// 消息弹窗服务
        /// </summary>

        protected virtual IMessageBoxService MessageBoxService
        { get { return GetService<IMessageBoxService>(ServiceSearchMode.PreferParents); ; } }

        public string SearchResultSelectedItem
        {
            get { return GetProperty(() => SearchResultSelectedItem); }
            set { SetProperty(() => SearchResultSelectedItem, value, SearchResultSelectedItemChanged); }
        }

        private async void SearchResultSelectedItemChanged()
        {
            if (string.IsNullOrEmpty(SearchResultSelectedItem))
            {
                return;
            }
            this.TreeViewModel.TreeGroupData.Trees = null;
            IsLoading = true;
            var files = AppCore.ViewModelBase.SearchResultViewModel.GetFileList(SearchResultSelectedItem);
            await this.TreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(files));
            IsLoading = false;
        }

        public PvfTreeViewModel TreeViewModel { get; set; }
        private readonly Action Close;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="source">目标</param>
        public ViewSelectTreeFilesViewModel(ViewModels.TreeFolder.TreeViewType sourceType, Action close)
        {
            this.SourceType = sourceType;
            this.Close = close;
            TreeViewModel = new PvfTreeViewModel(ViewModels.TreeFolder.TreeViewType.SelectFiles);
            if (sourceType == ViewModels.TreeFolder.TreeViewType.FileList)
            {
                TreeViewModel.TreeGroupData.Trees = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.GetTrees();
            }
            else
            {
                this.SearchResultSelectedItem = AppCore.ViewModelBase.SearchResultViewModel.SelectedItem;
            }
        }

        [Command]
        public void Cancel()
        {
            this.Close();
        }

        public bool IsOk { get; set; }

        [Command]
        public void OnYes()
        {
            if (!this.TreeViewModel.IsSelectedNodes)
            {
                AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFile_2"), true); return;
            }
            this.IsOk = true;
            this.Close();
        }
    }
}